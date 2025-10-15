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
    /// User Service Controller
    /// </summary>
    /// Created By:- Pranjal Chaudhari
    public class UserServiceController : BaseController
    {
        #region || *** Private Variables *** ||
        private readonly ILegalService _legalService;
        private readonly IStripePaymentService _stripePaymentService;
        private readonly IWorkFlowEmailUserService _workFlowEmailUserService;
        private readonly ICommonService _commonService;
        #endregion


        #region || *** CTOR *** ||
        public UserServiceController(ILegalService legalService, IStripePaymentService stripePaymentService,
            IWorkFlowEmailUserService workFlowEmailUserService, ICommonService commonService)
        {
            _legalService = legalService;
            _stripePaymentService = stripePaymentService;
            _workFlowEmailUserService = workFlowEmailUserService;
            _commonService = commonService;
        }
        #endregion

        #region || *** Methods *** ||
        
        [Route(RoutingHelpers.Index)]
        public IActionResult Index()
        {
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
            var data = _legalService.GetServiceDetailList(userId);
            var viewModel = data.Data.ToType<UserServiceViewModel>();
            return View(viewModel);
        }



        [HttpGet]
        public IActionResult GetServiceDescription(string serviceId)
        {
            if (!string.IsNullOrEmpty(serviceId))
            {
                var response = _commonService.GetServiceDescription(serviceId);
                if (response.Status)
                {
                    var viewModel = response.Data.ToType<GetServiceDescriptionViewModel>();
                    return View(viewModel);
                }
                else
                {
                    return RedirectToAction(nameof(UserServiceController.Index), "UserService");
                }
            }
            else
            {
                return RedirectToAction(nameof(UserServiceController.Index), "UserService");
            }
        }


        [HttpPost]
        [Route(RoutingHelpers.ServiceCheckout)]
        [ValidateAntiForgeryToken]
        public IActionResult ServiceCheckout(UserServiceViewModel model)
        {
            if (User.Identity.IsAuthenticated)
            {
                if (model != null)
                {
                    var summaryRecords = new ServicePaymentSummaryViewModel();
                    // fetch records which are selected and not purchased
                    var selectedServiceDetailRecords = model.CarteServiceDetailList.Where(x => x.IsServiceSelected == true).ToList();
                    // check if all the record selected are free service or not, if free then redirect to new order summary page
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
                    foreach (var data in selectedServiceDetailRecords)
                    {
                        summaryRecords.TotalPrice +=  data.Price;
                    }
                    summaryRecords.SelectedServiceRecords = selectedServiceDetailRecords;
                    return View(summaryRecords);
                }
                else
                {
                    return RedirectToAction(nameof(UserServiceController.Index), "UserService");
                }
            }
            else
            {
                return RedirectToAction(nameof(AccountController.Login), "Account", new { returnUrl = RoutingHelpers.Index });
            }
           
        }
        #endregion


        [HttpPost]
        public IActionResult MakeServicePayment(ServicePaymentModel model)
        {
            if(model != null)
            {
                model.UserId = UserId;
                var paymentModel = model.ToType<ServiceMakePaymentModel>();
                var response = _stripePaymentService.MakePaymentForService(paymentModel);
                if (response.Status)
                {
                    // if true send user service purchase mail
                    _workFlowEmailUserService.SendUserServicePurchaseMail(model.SelectedServiceIds, model.UserId,model.IsPromoCodeApplied,model.PromoCode,model.DiscountPrice);
                }
                return Json(response);
            }
            return View();
        }


        [HttpGet]
        [Route(RoutingHelpers.ThankYou)]
        public IActionResult ThankYou()
        {
            if (User.Identity.IsAuthenticated)
            {
                return View();
            }
            else
            {
                return RedirectToAction(nameof(AccountController.Login), "Account", new { returnUrl = RoutingHelpers.Index });
            }
        }


        [HttpPost]
        public IActionResult ApplyPromoCode(List<string> serviceIds, string promoCode, decimal totalPrice)
        {

            var data = _commonService.GetServiceDetailList(serviceIds);
            var modelList = data.Data.ToType<List<CarteServiceViewModel>>();
            var model = new ServicePaymentSummaryViewModel();
            model.SelectedServiceRecords = modelList;
            var promoCodeDetails = _stripePaymentService.GetPromoCodeDetails(promoCode,totalPrice);
            if (promoCodeDetails.Status) 
            { 
                model.DiscountPrice = promoCodeDetails.Data.DiscountPrice;
                model.TotalPrice = totalPrice - model.DiscountPrice;
                model.IsPromoCodeApplied = true;
            }
            else
            {
                model.TotalPrice = totalPrice;
            }
            model.PromoCode = promoCode;
            ModelState.AddModelError("PromoCode", promoCodeDetails.Message);
            // if promo code has not applied
            return PartialView("_OrderSummary", model);
        }

    }
}
