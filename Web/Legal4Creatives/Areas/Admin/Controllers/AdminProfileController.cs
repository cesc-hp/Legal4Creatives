using Evince.FileUploader;
using Evince.Utility;
using Legal4Creatives.Areas.Admin.Models;
using Legal4Creatives.Filter;
using Legal4Creatives.Model.Admin;
using Legal4Creatives.Model.Identity;
using Legal4Creatives.Service.Contract.Admin;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System;
using System.Threading.Tasks;
using Vereyon.Web;

namespace Legal4Creatives.Areas.Admin.Controllers
{
    /// <summary>
    /// Admin Profile Controller
    /// </summary>
    /// Created By:- Pranjal Chaudhari
    [Area(AreaConstants.AdminArea)]
    [CustomAuthorize]
    public class AdminProfileController : BaseController
    {
        #region || *** Private Variables *** ||
        private readonly IFlashMessage _flashMessage;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IFileUploader _fileUploader;
        private readonly FileStorageSettings _fileStorageSettings;
        private readonly IAdminProfileService _adminProfileService;

        #endregion

        #region || *** CTOR *** ||
        public AdminProfileController(IFlashMessage flashMessage, UserManager<ApplicationUser> userManager,
            IFileUploader fileUploader,
            IAdminProfileService adminProfileService,
            IOptions<FileStorageSettings> fileStorageSettings)
        {
            _flashMessage = flashMessage;
            _userManager = userManager;
            _fileUploader = fileUploader;
            _adminProfileService = adminProfileService;
            _fileStorageSettings = fileStorageSettings.Value;
        }

        #endregion


        #region || *** Methods *** ||

        /// <summary>
        /// Admin Side Change Password Screen
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public IActionResult ChangePassword()
        {
            ViewBag.Title = "Change Password";
            return View();
        }

        /// <summary>
        /// Change password Handler
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel viewModel)
        {
            if (viewModel != null)
            {
                viewModel.UserId = UserId;
                var user = await _userManager.FindByIdAsync(viewModel.UserId);
                if (user == null)
                {
                    _flashMessage.Danger(string.Format(Messages.Error));
                }
                var changePasswordResult = await _userManager.ChangePasswordAsync(user, viewModel.OldPassword, viewModel.NewPassword);
                if (!changePasswordResult.Succeeded)
                {
                    foreach (var error in changePasswordResult.Errors)
                    {
                        _flashMessage.Info(string.Format(error.Description));
                    }
                }
                else
                {
                    _flashMessage.Info(string.Format(Messages.ChangePassword));
                    return RedirectToAction(nameof(ChangePassword));
                }
            }
            else
            {
                ViewBag.Title = "Change Password";
                _flashMessage.Danger(string.Format(Messages.Error));
            }
            return View(viewModel);
        }

        /// <summary>
        /// Get Admin user profile
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> AdminUserProfile()
        {
            ViewBag.Title = "Admin User Profile";
            var result = await _adminProfileService.GetById(UserId);
            if (!string.IsNullOrEmpty(result.Data.ProfileImage))
            {
                result.Data.ProfileImage = _fileUploader.GetFileUrl(result.Data.ProfileImage);
            }
            if (result != null)
            {
                var viewModel = result.Data.ToType<AdminProfileViewModel>();
                return View(viewModel);
            }
            return View();
        }


        /// <summary>
        /// Update admin user profile
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AdminUserProfile(AdminProfileViewModel viewModel)
        {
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

            var response = await _adminProfileService.UpsertAdminUserProfile(model);
            if (response.Status)
            {
                _flashMessage.Info(string.Format(Messages.Updated, "Profile"));
                return RedirectToAction(nameof(AdminUserProfile));
            }
            ViewBag.Title = "Admin User Profile";
            _flashMessage.Danger(response.Message);
            return View(viewModel);
        }



        [HttpGet]
        public async Task<IActionResult> RemovePhoto(string id)
        {
            var response = await _adminProfileService.RemoveProfilePhoto(id);
            return Json(response.Status);
        }


        #endregion

    }
}
