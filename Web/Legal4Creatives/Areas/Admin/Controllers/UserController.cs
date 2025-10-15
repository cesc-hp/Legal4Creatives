using Evince.DataTable;
using Evince.FileUploader;
using Evince.Utility;
using Legal4Creatives.Areas.Admin.Models;
using Legal4Creatives.Filter;
using Legal4Creatives.Model.Admin;
using Legal4Creatives.Service.Contract.Admin;
using Legal4Creatives.Service.Contract.Common;
using Legal4Creatives.Service.Helper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System;
using System.Threading.Tasks;
using Vereyon.Web;

namespace Legal4Creatives.Areas.Admin.Controllers
{
    /// <summary>
    /// User Controller Admin for all application Users data 
    /// </summary>
    /// Created By:- Pranjal Chaudhari

    [Area(AreaConstants.AdminArea)]
    [CustomAuthorize]
    public class UserController : Controller
    {

        #region || *** Private Variables *** ||
        private readonly IFlashMessage _flashMessage;
        private readonly IUserService _userService;
        private readonly IFileUploader _fileUploader;
        private readonly FileStorageSettings _fileStorageSettings;
        private readonly ICommonService _commonService;
        #endregion


        #region || *** CTOR *** ||
        public UserController(IFlashMessage flashMessage, IUserService userService, IFileUploader fileUploader,
            IOptions<FileStorageSettings> fileStorageSettings, ICommonService commonService)
        {
            _flashMessage = flashMessage;
            _userService = userService;
            _fileUploader = fileUploader;
            _fileStorageSettings = fileStorageSettings.Value;
            _commonService = commonService;
        }

        #endregion


        #region || *** Methods *** ||
        public IActionResult Index()
        {
            BindViewBag();
            return View();
        }

        /// <summary>
        /// Get list of users
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public IActionResult GetList(DTParameters param)
        {
            var result = _userService.GetList(param);
            return result.Status ? Json(result.Data) : Json(result);
        }

        /// <summary>
        /// Provide screen for User create
        /// </summary>
        public IActionResult Add()
        {
            BindViewBag();
            ViewBag.Title = "Add";
            return View(new UserViewModel());
        }

        /// <summary>
        /// Handle User creation process
        /// </summary>
        /// <param name="viewModel"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(UserViewModel viewModel)
        {
            if (string.IsNullOrEmpty(viewModel.Id))
                ViewBag.Title = "Add";
            else
            {
                ModelState.Remove("Password");
                ModelState.Remove("ConfirmPassword");
                ModelState.Remove("Image");
                ViewBag.Title = "Edit";
            }

            // if model status updated to Inactive then check or subscription or service purchase
            // if purchase any one of them then admin cant deactivate the user
            if (!string.IsNullOrEmpty(viewModel.Id))
            {
                if(viewModel.Status == "2")
                {
                    // check subscrition active
                    var isUserHasAnySubscriptionActive = _commonService.IsUserHasAnyActiveSubscription(viewModel.Id);
                    if (isUserHasAnySubscriptionActive.Data)
                    {
                        BindViewBag();
                        _flashMessage.Danger("Can't InActive User who has active ongoing Subscription");
                        return View(viewModel);
                    }
                    // check user has purchase any service 
                    var isUserHasAnyServicePurchase = _commonService.IsUserHasAnyServicePurchased(viewModel.Id);
                    if (isUserHasAnyServicePurchase.Data)
                    {
                        BindViewBag();
                        _flashMessage.Danger("Can't InActive User who has purchase la carte service");
                        return View(viewModel);
                    }
                }
            }

            // check State and City Exist
            var isStateCityExist = _commonService.IsStateCityExist(viewModel.State, viewModel.City);
            if (!isStateCityExist.Data)
            {
                BindViewBag();
                _flashMessage.Danger(isStateCityExist.Message);
                return View(viewModel);
            }
            else
            {
                // check if city belongs to the provided state or not
                var isCityBelongsToState = _commonService.IsCityBelongsToState(viewModel.State, viewModel.City);
                if (isCityBelongsToState.Data == false)
                {
                    BindViewBag();
                    _flashMessage.Danger(isCityBelongsToState.Message);
                    return View(viewModel);
                }
            }

            if (string.IsNullOrEmpty(viewModel.Id))
                ViewBag.Title = "Add";
            else
            {
                ModelState.Remove("Password");
                ModelState.Remove("ConfirmPassword");
                ModelState.Remove("Image");
                ViewBag.Title = "Edit";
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
                BindViewBag();
                return View(viewModel);
            }

            var model = viewModel.ToType<AdminUserModel>();

            if (viewModel.Image != null)
            {
                var fileresponse = await _fileUploader.UploadAsync(viewModel.Image, _fileStorageSettings.Admin_Storage);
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
            var response = _userService.Upsert(model);
            if (response.Status)
            {
                _flashMessage.Info(string.Format(viewModel.Id == null ? Messages.Inserted : Messages.Updated, "User"));
                return RedirectToAction(nameof(Index));
            }

            if (string.IsNullOrEmpty(viewModel.Id))
                ViewBag.Title = "Add";
            else
                ViewBag.Title = "Edit";
            BindViewBag();
            viewModel.ProfileImage = viewModel.ProfileImagePath;
            _flashMessage.Danger(response.Message);
            return View(viewModel);
        }


        /// <summary>
        /// Provide screen for User Edit
        /// </summary>
        public IActionResult Edit(string id)
        {
            BindViewBag();
            var result = _userService.GetById(id);
            ViewBag.Title = "Edit";
            if (result != null)
            {
                var viewModel = result.Data.ToType<UserViewModel>();
                if (!string.IsNullOrEmpty(result.Data.ProfileImage))
                {
                    viewModel.ProfileImage = _fileUploader.GetFileUrl(result.Data.ProfileImage);
                }
                return View("Add", viewModel);
            }
            return View("Add");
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

        /// <summary>
        /// use to Remove Profile Photo
        /// </summary>
        [HttpPost]
        public IActionResult Removephoto(string userid)
        {
            var response = _userService.RemoveProfilePhoto(userid);
            return Json(response);
        }

        /// <summary>
        /// Delete user of specified id - not in use
        /// </summary>
        /// <param name="id"></param>
        //public IActionResult Delete(string id)
        //{
        //    var response = _userService.Delete(id);
        //    return Json(response);
        //}

        #endregion

        #region || *** Private Methods *** ||
        /// <summary>
        /// Bind the view parameters other then view model propertise
        /// </summary>
        private void BindViewBag()
        {
            ViewBag.StatusList = Helper.GetStatus();
        }

        private bool IsUpperStringCheck(string value)
        {
            // Consider string to be uppercase if it has no lowercase letters.
            for (int i = 0; i < value.Length; i++)
            {
                if (char.IsLower(value[i]))
                {
                    return false;
                }
            }
            return true;
        }

        private bool IsLowerStringCheck(string value)
        {
            // Consider string to be lowercase if it has no uppercase letters.
            for (int i = 0; i < value.Length; i++)
            {
                if (char.IsUpper(value[i]))
                {
                    return false;
                }
            }
            return true;
        }

        #endregion


    }
}
