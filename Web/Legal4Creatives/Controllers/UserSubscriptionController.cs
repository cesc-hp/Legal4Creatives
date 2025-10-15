using Evince.Utility;
using Legal4Creatives.Model.Common;
using Legal4Creatives.Model.Stripe_Payment;
using Legal4Creatives.Models;
using Legal4Creatives.Service.Contract.Common;
using Legal4Creatives.Service.Contract.Stripe_Payment;
using Legal4Creatives.Service.Contract.User;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

namespace Legal4Creatives.Controllers
{
    /// <summary>
    /// User Subscription Controller
    /// </summary>
    /// Created By:- Pranjal Chaudhari
    public class UserSubscriptionController : BaseController
    {
        #region || *** Private Variables *** ||
        private readonly ILegalService _legalService;
        private readonly IUserSubscriptionService _userSubscriptionService;
        private readonly IStripePaymentService _stripePaymentService;
        private readonly IWorkFlowEmailUserService _workFlowEmailUserService;
        private readonly ICommonService _commonService;
        #endregion


        #region || *** CTOR *** ||
        public UserSubscriptionController(ILegalService legalService, IUserSubscriptionService userSubscriptionService,
            IStripePaymentService stripePaymentService, IWorkFlowEmailUserService workFlowEmailUserService,
            ICommonService commonService)
        {
            _legalService = legalService;
            _stripePaymentService = stripePaymentService;
            _userSubscriptionService = userSubscriptionService;
            _workFlowEmailUserService = workFlowEmailUserService;
            _commonService = commonService;
        }
        #endregion


        #region || *** Methods *** ||

        [Route(RoutingHelpers.Subscription)]
        public IActionResult Index()
        {
            // get user subscription details and service details.
            string userId = string.Empty;
            // get services detail list industry wise
            if (User.Identity.IsAuthenticated)
            {
                userId = UserId;
            }
            else
            {
                userId = null;
            }
            var serviceDetailsList = _legalService.GetServiceDetailList(userId);
            // get subscription details of user
            var subscriptionData = _userSubscriptionService.GetSubscriptionDetailsListWithUserCurrentPlan(userId);

            var serviceViewModel = serviceDetailsList.Data.CarteServiceDetailList.ToType<List<CarteServiceViewModel>>();
            var susbcriptionViewModel = subscriptionData.Data.ToType<SubscriptionDataListViewModel>();
            var viewModel = new UserSubscriptionServiceViewModel()
            {
                CarteServiceDetailList = serviceViewModel,
                subscriptionDataListViewModel = susbcriptionViewModel
            };
            if (!string.IsNullOrEmpty(viewModel.subscriptionDataListViewModel.CurrentUserSubscriptionPlanName))
            {
                ViewBag.CurrentSubscriptionPlanName = viewModel.subscriptionDataListViewModel.CurrentUserSubscriptionPlanName;
            }
            else
            {
                ViewBag.CurrentSubscriptionPlanName = "false";
            }
            return View(viewModel);
        }


        [HttpPost]
        [Route(RoutingHelpers.SubscriptionServiceCheckout)]
        [ValidateAntiForgeryToken]
        public IActionResult SubscriptionServiceCheckout(UserSubscriptionServiceViewModel model)
        {
            if (User.Identity.IsAuthenticated)
            {
                var viewModel = new SubscriptionServicesPaymentSummaryViewModel();
                viewModel.ProductId = model.ProductId;
                if (!string.IsNullOrEmpty(model.UserSelectedSubscriptionPlanName))
                {
                    if (model.UserSelectedSubscriptionPlanName != model.UserCurrentSubscriptionPlanNameIfAvailable)
                    {
                        // subscription feilds here
                        viewModel.SelectedSubscription = model.UserSelectedSubscriptionPlanName;
                        viewModel.SelectedSubscriptionPrice = model.SubscriptionPrice;
                    }
                }
                // services check fields here
                // fetch records which are selected and not purchased
                var selectedServiceDetailRecords = model.CarteServiceDetailList.Where(x => x.IsServiceSelected == true).ToList();
                // check if all the record selected are free service or not, if free then redirect to new order summary page
                // only by pass payment if free service is selected only
                if (selectedServiceDetailRecords.Count > 0)
                {
                    // means user has not selected any subscription plan and dont have any exisitng subscription plan
                    if ((model.UserSelectedSubscriptionPlanName == null && model.UserCurrentSubscriptionPlanNameIfAvailable == "false") || (model.UserSelectedSubscriptionPlanName == null && model.UserCurrentSubscriptionPlanNameIfAvailable != "false"))
                    {
                        var isAllSelectedServicesAreFreeService = selectedServiceDetailRecords.All(x => x.IsPaidService == (short)IsPaidService.False);
                        // if all selected records are free service 
                        if (isAllSelectedServicesAreFreeService)
                        {
                            var freeServiceModel = new FreeServiceAddModel()
                            {
                                UserId = UserId,
                                SelectedServiceIds = selectedServiceDetailRecords.Select(x => x.Id).ToList()
                            };
                            var response = _commonService.AddFreeServiceToUser(freeServiceModel);
                            if (response.Status)
                            {
                                return RedirectToAction(nameof(UserServiceController.ThankYou), "UserService");
                            }
                        }
                    }
                }

                foreach (var data in selectedServiceDetailRecords)
                {
                    viewModel.TotalPrice = viewModel.TotalPrice + data.Price;
                }
                viewModel.SelectedServiceRecords = selectedServiceDetailRecords;
                return View(viewModel);
            }
            else
            {
                return RedirectToAction(nameof(AccountController.Login), "Account", new { returnUrl = RoutingHelpers.Index });
            }
        }


        [HttpPost]
        public IActionResult MakeSubscriptionServicePayment(SubscriptionServicePaymentViewModel model)
        {
            if (model != null)
            {
                model.UserId = UserId;
                var payModel = model.ToType<SubscriptionServicePaymentModel>();
                var response = _stripePaymentService.CreateUserSubscriptionService(payModel);
                if (response.Status)
                {
                    if (response.Message == "Service Payment done successfully" 
                        || response.Message == "Subscription Plan created and Service Payment done successfully" 
                        || response.Message == "Your service payment has been processed" 
                        || response.Message == "Subscription Plan created and your service payment has been processed"
                        || response.Message == "Subscription plan changed successfully and your payment has been processed" )
                    {
                        // if true send user service purchase mail
                        _workFlowEmailUserService.SendUserServicePurchaseMail(model.SelectedServiceIds, model.UserId, model.IsServicePromoCodeApplied, model.ServicePromoCode, model.ServiceDiscountPrice);
                    }
                    return Json(response);
                }
                else
                {
                    return Json(response);
                }
            }
            return View();
        }

        #endregion


        [HttpPost]
        public IActionResult ApplySubscriptionPromoCode(string productId, string promoCode, decimal totalPrice)
        {
            var responseData = new ResponseData<SubscriptionServicesPaymentSummaryViewModel>();
            var model = new SubscriptionServicesPaymentSummaryViewModel();
            var promoCodeDetails = _stripePaymentService.GetSubscriptionPromoCodeDetails(productId, promoCode, totalPrice);
            if (promoCodeDetails.Status && promoCodeDetails.Data!=null)
            {
                model.IsPromoCodeApplied = promoCodeDetails.Data.IsPromoCodeApplied;
                model.ProductId = productId;
                model.SelectedSubscriptionPrice = totalPrice - promoCodeDetails.Data.DiscountPrice;
                model.SubscriptionDiscount = promoCodeDetails.Data.DiscountPrice;
                model.SubscriptionPromoCodeId = promoCodeDetails.Data.PromoCodeId;
                model.SubscriptionCouponCodeId = promoCodeDetails.Data.CouponId;
                responseData.Status = true;
            }
            else
            {
                model.IsPromoCodeApplied = false;
                model.SelectedSubscriptionPrice = totalPrice;
                responseData.Status = false;
            }
            responseData.Data = model;
            responseData.Message = promoCodeDetails.Message;
            return Json(responseData);
        }

        [HttpPost]
        public IActionResult ApplyServicePromoCode(string promoCode, decimal totalPrice)
        {
            var responseData = new ResponseData<SubscriptionServicesPaymentSummaryViewModel>();
            var model = new SubscriptionServicesPaymentSummaryViewModel();
            var promoCodeDetails = _stripePaymentService.GetPromoCodeDetails(promoCode, totalPrice);
            if (promoCodeDetails.Status && promoCodeDetails.Data != null)
            {
                model.IsPromoCodeApplied = promoCodeDetails.Data.IsPromoCodeApplied;
                model.TotalPrice = totalPrice - promoCodeDetails.Data.DiscountPrice;
                model.ServiceDiscountPrice = promoCodeDetails.Data.DiscountPrice;
                responseData.Status = true;
            }
            else
            {
                model.IsPromoCodeApplied = false;
                model.TotalPrice = totalPrice;
                model.ServiceDiscountPrice = 0;
                responseData.Status = false;
            }
            responseData.Data = model;
            responseData.Message = promoCodeDetails.Message;
            return Json(responseData);
        }

    }
}
