using Evince.Utility;
using Legal4Creatives.Model.Identity;
using Legal4Creatives.Model.User;
using Legal4Creatives.Models;
using Legal4Creatives.Service.Contract.Common;
using Legal4Creatives.Service.Contract.User;
using Legal4Creatives.Service.Helper;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Options;
using System.Text;
using Vereyon.Web;

namespace Legal4Creatives.Controllers
{
    /// <summary>
    /// User Sign up Controller application Users registration
    /// </summary>
    /// Created By:- Pranjal Chaudhari
    public class RegistrationController : Controller
    {

        #region || *** Private Variables *** ||
        private readonly ICommonService _commonService;
        private readonly IFlashMessage _flashMessage;
        private readonly IUserRegistrationService _userRegistrationService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IWorkFlowEmailUserService _workFlowEmailUserService;
        private readonly AppSettings _appSettings;
        #endregion


        #region || *** CTOR *** ||
        public RegistrationController(ICommonService commonService, IFlashMessage flashMessage,
            IUserRegistrationService userRegistrationService, UserManager<ApplicationUser> userManager,
             IWorkFlowEmailUserService workFlowEmailUserService, IOptions<AppSettings> appSettings)
        {
            _commonService = commonService;
            _flashMessage = flashMessage;
            _userRegistrationService = userRegistrationService;
            _userManager = userManager;
            _workFlowEmailUserService = workFlowEmailUserService;
            _appSettings = appSettings.Value;
        }
        #endregion


        #region || *** Methods *** ||
        [HttpGet]
        [Route(RoutingHelpers.SignUp)]
        public IActionResult SignUp()
        {
            BindViewBag();
            return View();
        }



        [HttpPost]
        [Route(RoutingHelpers.SignUp)]
        [ValidateAntiForgeryToken]
        public IActionResult SignUp(SignUpViewModel viewModel)
        {
            // check State and City Exist
            var isStateCityExist = _commonService.IsStateCityExist(viewModel.State, viewModel.City);
            
            if (!isStateCityExist.Data)
            {
                BindViewBag();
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
                    BindViewBag();
                    ModelState.AddModelError("City", StateCityErrorMessages.StateCityNotBelong);
                    ModelState.AddModelError("State", StateCityErrorMessages.StateCityNotBelong);
                    return View(viewModel);
                }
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

            var model = viewModel.ToType<UserSignUpModel>();


            var response = _userRegistrationService.Signup(model);
            if (response.Status)
            {
                // send user email confirmation link
                var user = _userManager.FindByEmailAsync(model.Email).Result;
                var code = _userManager.GenerateEmailConfirmationTokenAsync(user).Result;

                code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));
                var callbackUrl = $"{_appSettings.SiteURL}{RoutingHelpers.ConfirmEmail}?code={code}&userId={response.Data.Id}";

                _workFlowEmailUserService.SendEmailConfirmationLink(model.Email, user.FirstName + " " + user.LastName, callbackUrl);
                return RedirectToAction(nameof(SignUpComplete));
            }
            else
            {
                ModelState.AddModelError("", response.Message);
            }

            BindViewBag();
            return View(viewModel);
        }


        [HttpGet]
        [Route(RoutingHelpers.SignUpComplete)]
        public IActionResult SignUpComplete()
        {
            return View();
        }


        [HttpGet]
        [Route(RoutingHelpers.ConfirmEmail)]
        public IActionResult ConfirmEmail(string code = null, string userId = null)
        {
            if (userId == null || code == null)
                return RedirectToAction("Login", "Account");
            var user = _userManager.FindByIdAsync(userId).Result;
            code = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(code));

            // Confirm email check
            if (user != null)
            {
                var result = _userManager.ConfirmEmailAsync(user, code).Result;
                if (result.Succeeded)
                {
                    // change user account status to active if email is confirmed
                    _userRegistrationService.ActivateUserAccount(userId);
                    // send user welcome email 
                    var siteLoginURL = "account/login";
                     _workFlowEmailUserService.SendUserWelcomeEmail(user.Email, user.FirstName + " " + user.LastName, siteLoginURL);

                    return RedirectToAction("EmailConfirmed", "Registration");
                }
                else
                {
                    return RedirectToAction("AccountConfirmationLinkExpired", "Registration");
                }
            }
            else
            {
                return RedirectToAction("Login", "Account");
            }
        }


        [HttpGet]
        [Route(RoutingHelpers.EmailConfirmed)]
        public IActionResult EmailConfirmed()
        {
            return View();
        }


        [HttpGet]
        [Route(RoutingHelpers.AccountConfirmationLinkExpired)]
        public IActionResult AccountConfirmationLinkExpired()
        {
            return View();
        }

        [HttpGet]
        [Route(RoutingHelpers.ResetAccountActivationLink)]
        public IActionResult ResetAccountActivationLink(string email)
        {
            if (!string.IsNullOrEmpty(email))
            {
                // send user email confirmation link
                var user = _userManager.FindByEmailAsync(email).Result;
                if(user != null)
                {
                    var code = _userManager.GenerateEmailConfirmationTokenAsync(user).Result;

                    code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));
                    var callbackUrl = $"{_appSettings.SiteURL}{RoutingHelpers.ConfirmEmail}?code={code}&userId={user.Id}";

                    _workFlowEmailUserService.SendEmailConfirmationLink(email, user.FirstName + " " + user.LastName, callbackUrl);
                    return RedirectToAction(nameof(SignUpComplete));
                }
                else
                {
                    return RedirectToAction(nameof(EmailNotFound));
                }

            }
            else
            {
                return RedirectToAction(nameof(EmailNotFound));
            }
        }


        [HttpGet]
        [Route(RoutingHelpers.EmailNotFound)]
        public IActionResult EmailNotFound()
        {
            return View();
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

        public IActionResult CheckExistingEmail(string email)
        {
            var response = _commonService.CheckEmailExists(email, null);
            return Json(response.Data);
        }

        #endregion

        #region || *** Private Methods *** ||
        /// <summary>
        /// Bind the view parameters other then view model propertise
        /// </summary>
        private void BindViewBag()
        {
            ViewBag.StatusList = Helper.GetStatus();
        }
        #endregion
    }
}
