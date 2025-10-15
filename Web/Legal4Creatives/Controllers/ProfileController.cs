using Evince.FileUploader;
using Evince.Utility;
using Legal4Creatives.Filter;
using Legal4Creatives.Model.User;
using Legal4Creatives.Models;
using Legal4Creatives.Service.Contract.Common;
using Legal4Creatives.Service.Contract.User;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System;
using System.Threading.Tasks;
using Vereyon.Web;

namespace Legal4Creatives.Controllers
{
    /// <summary>
    /// User Profile Controller
    /// </summary>
    /// Created By:- Pranjal Chaudhari
    [CustomAuthorize]
    public class ProfileController : BaseController
    {
        #region || *** Private Variables *** ||
        private readonly IFileUploader _fileUploader;
        private readonly IUserProfileService _userProfileService;
        private readonly FileStorageSettings _fileStorageSettings;
        private readonly ICommonService _commonService;
        private readonly IFlashMessage _flashMessage;
        private readonly IUserSubscriptionService _userSubscriptionService;
        #endregion

        #region || *** CTOR *** ||
        public ProfileController(IUserProfileService userProfileService, IFileUploader fileUploader,
             IOptions<FileStorageSettings> fileStorageSettings, ICommonService commonService, IFlashMessage flashMessage,
             IUserSubscriptionService userSubscriptionService)
        {
            _userProfileService = userProfileService;
            _fileUploader = fileUploader;
            _fileStorageSettings = fileStorageSettings.Value;
            _commonService = commonService;
            _flashMessage = flashMessage;
            _userSubscriptionService = userSubscriptionService;
        }
        #endregion

        #region || *** Methods *** ||

        [HttpGet]
        [Route(RoutingHelpers.Profile)]
        public IActionResult Index()
        {
            var userProfileData = _userProfileService.GetById(UserId).Result;
            var viewModel = new UserProfileViewModel();
            if (userProfileData != null)
            {
                viewModel = userProfileData.Data.ToType<UserProfileViewModel>();
                if (!string.IsNullOrEmpty(userProfileData.Data.ProfileImage))
                {
                    viewModel.ProfileImage = _fileUploader.GetFileUrl(userProfileData.Data.ProfileImage);
                }
            }
            ViewBag.IsUserSubscribed = viewModel.IsUserSubscribed;
            ViewBag.IsUserHasService = viewModel.IsUserHasAnyServicePurchased;

            return View(viewModel);
        }



        [HttpPost]
        public IActionResult UserSubscriptionDetails()
        {
            var subscriptionViewData = new UserSubscriptionDetailsViewModel();
            var userSubscriptionData = _userSubscriptionService.GetUserSubscriptionDetails(UserId).Result;
            if (userSubscriptionData.Status)
            {
                subscriptionViewData = userSubscriptionData.Data.ToType<UserSubscriptionDetailsViewModel>();
                subscriptionViewData.NextPaymentDateString = subscriptionViewData.SubscriptionNextPaymentDate.ToString("MMMM dd, yyyy");
            }
            return Json(subscriptionViewData);
        }

        // auto complete state Load 
        [HttpPost]
        public JsonResult AutoLoadState(string stateName)
        {
            var stateData = _commonService.autoLoadState(stateName);
            return Json(stateData.Data);
        }

        // auto complete state city
        [HttpPost]
        public JsonResult AutoLoadCity(string cityName, string stateName)
        {
            var cityData = _commonService.autoLoadCity(cityName, stateName);
            return Json(cityData.Data);
        }

        [HttpPost]
        [Route(RoutingHelpers.Profile)]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(UserProfileViewModel viewModel)
        {
            ViewBag.IsUserSubscribed = viewModel.IsUserSubscribed;
            ViewBag.IsUserHasService = viewModel.IsUserHasAnyServicePurchased;
            // check State and City Exist
            var isStateCityExist = _commonService.IsStateCityExist(viewModel.State, viewModel.City);
            if (!isStateCityExist.Data)
            {
                if (isStateCityExist.Message == StateCityErrorMessages.StateNotExist)
                {
                    ModelState.AddModelError("State", isStateCityExist.Message);
                }
                else if (isStateCityExist.Message == StateCityErrorMessages.CityNotExist)
                {
                    ModelState.AddModelError("City", isStateCityExist.Message);
                }
                else
                {
                    ModelState.AddModelError("City", StateCityErrorMessages.CityNotExist);
                    ModelState.AddModelError("State", StateCityErrorMessages.StateNotExist);
                }
                return View(viewModel);
            }
            else
            {
                // check if city belongs to the provided state or not
                var isCityBelongsToState = _commonService.IsCityBelongsToState(viewModel.State, viewModel.City);
                if (isCityBelongsToState.Data == false)
                {
                    ModelState.AddModelError("City", StateCityErrorMessages.StateCityNotBelong);
                    ModelState.AddModelError("State", StateCityErrorMessages.StateCityNotBelong);
                    return View(viewModel);
                }
            }

            if (!string.IsNullOrEmpty(viewModel.Id))
            {
                ModelState.Remove("Password");
                ModelState.Remove("ConfirmPassword");
                ModelState.Remove("Image");
            }
            if (string.IsNullOrWhiteSpace(viewModel.PhoneNumber))
            {
                ModelState.AddModelError("PhoneNumber", StateCityErrorMessages.PhoneNumberNull);
            }
            else
            {
                viewModel.PhoneNumber = viewModel.PhoneNumber.Trim();
            }

            if (!ModelState.IsValid)
            {
                return View(viewModel);
            }

            var model = viewModel.ToType<UserProfileModel>();

            if (viewModel.Image != null)
            {
                var fileresponse = await _fileUploader.UploadAsync(viewModel.Image, _fileStorageSettings.UserProfile_Storage);
                model.ProfileImage = fileresponse.Data.Path + "/" + fileresponse.Data.FileName;
            }
            else
            {
                if (viewModel.ProfileImage != null)
                {
                    // fetch the URI Local Path and substring first two forward characters to got raw path
                    Uri siteURI = new Uri(viewModel.ProfileImage);
                    model.ProfileImage = siteURI.LocalPath.Substring(2);
                }
            }
            var response = _userProfileService.UpsertProfile(model);
            if (response.Status)
            {
                return RedirectToAction(nameof(Index));
            }
            return View(viewModel);
        }

        [HttpPost]
        public IActionResult CancelUserSubscription(string userSubscriptionDetailId)
        {
            if (!string.IsNullOrEmpty(userSubscriptionDetailId))
            {
                var cancelUserSubscription = _userSubscriptionService.CancelUserSubscription(userSubscriptionDetailId);
                return Json(cancelUserSubscription);
            }
            return RedirectToAction(nameof(ProfileController.Index));
        }


        public IActionResult CheckExistingEmail(string email)
        {
            var response = _commonService.CheckEmailExists(email, UserId);
            return Json(response.Data);
        }


        [HttpPost]
        public IActionResult UserMyServicesDetail()
        {
            var userServicesData = _userProfileService.GetUserMyServicesDetails(UserId);
            if (userServicesData.Status)
            {
                var response = userServicesData.Data.ToType<UserMyServicesViewModel>();
                foreach (var data in response.userMyServiceDetailsList)
                {
                    if (data.IsTemplateBasedService)
                    {
                        if (!string.IsNullOrEmpty(data.TemplatePath))
                        {
                            data.TemplatePath = _fileUploader.GetFileUrl(data.TemplatePath);
                            data.ServiceLabel = ServiceLabel.DownloadTemplate;
                        }
                        else
                        {
                            // update service label if service has call schedular enable to true
                            if (data.IsCallSchedulingEnableForService)
                            {
                                data.ServiceLabel = ServiceLabel.ScheduleCall;
                            }
                            else
                            { // if template path is not available & service has no call schedule enable then do this
                                data.TemplatePath = "javascript:void(0);";
                                data.ServiceLabel = ServiceLabel.NoTemplateOrForm;
                            }
                        }
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(data.FormMethodName))
                        {
                            data.FormMethodName = FormControllerConsts.ServiceFormController + "/" + data.FormMethodName + "?userId=" + UserId + "&userServicePurchaseId=" + data.UserServicePurchaseId;
                        }
                        data.ServiceLabel = ServiceLabel.FillForm;
                    }

                   
                    if (!string.IsNullOrEmpty(data.ReadThisPath))
                    {
                        data.ReadThisPath = _fileUploader.GetFileUrl(data.ReadThisPath);
                        data.ReadThisLabel = ServiceLabel.ReadThisLabel;
                    }
                    else
                    {
                        data.ReadThisLabel = ServiceLabel.NoTemplateOrForm;
                        data.ReadThisPath = "javascript:void(0);";
                    }
                }
                return Json(response.userMyServiceDetailsList);
            }
            return RedirectToAction(nameof(ProfileController.Index), "Profile");
        }

        #endregion
    }
}
