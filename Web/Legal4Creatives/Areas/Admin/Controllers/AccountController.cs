using Evince.Utility;
using Legal4Creatives.Areas.Admin.Models;
using Legal4Creatives.Model.Identity;
using Legal4Creatives.Service.Contract.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Legal4Creatives.Areas.Admin.Controllers
{
    /// <summary>
    /// Admin Area Account Controller
    /// Created By:- Pranjal Chaudhari
    /// </summary>
    [Area(AreaConstants.AdminArea)]
    public class AccountController : Controller
    {

        #region || *** Private Variables *** ||

        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IWorkFlowEmailAdminService _workFlowEmailServiceAdmin;

        #endregion

        #region || *** CTOR *** ||

        /// <summary>
        /// Initializes a new instance of the <see cref="AccountController"/> class.
        /// </summary>
        /// <param name="userManager">The user manager.</param>
        /// <param name="signInManager">The sign in manager.</param>
        public AccountController(
           UserManager<ApplicationUser> userManager,
           SignInManager<ApplicationUser> signInManager,
           IWorkFlowEmailAdminService workFlowEmailServiceAdmin)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _workFlowEmailServiceAdmin = workFlowEmailServiceAdmin;
        }


        #endregion

        #region || *** Methods *** ||

        /// <summary>
        /// Login screen of project.
        /// </summary>
        /// <param name="returnUrl">The return URL.</param>
        /// <returns></returns>
        [HttpGet]
        public IActionResult Login(string returnUrl = null)
        {
            LoginViewModel viewModel = new LoginViewModel();
            viewModel.Email = Request.Cookies["Username"];
            viewModel.Password = Request.Cookies["Password"];
            ViewData["ReturnUrl"] = returnUrl;
            ViewData["Title"] = "Login";

            return View();
        }


        /// <summary>
        /// Logins details post method for verification and redirection
        /// </summary>
        /// <param name="model">The model.</param>
        /// <param name="returnUrl">The return URL.</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model, string returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            if (ModelState.IsValid)
            {
                var user = await _userManager.FindByEmailAsync(model.Email);
                if (user == null)
                {
                    ModelState.AddModelError(string.Empty, "Invalid login attempt");
                    return View(model);
                }
                var role = await _userManager.GetRolesAsync(user);
                // This doesn't count login failures towards account lockout
                // To enable password failures to trigger account lockout, set lockoutOnFailure: true
                if (role.Count() == 0)
                {
                    ModelState.AddModelError(string.Empty, "Invalid user");
                    return View(model);
                }
                if (!role.Contains(Legal4CreativesRoles.Admin))
                {
                    ModelState.AddModelError(string.Empty, "Access denied");
                    return View(model);
                }

                if (user.Status != (sbyte)Status.Active)
                {
                    ModelState.AddModelError(string.Empty, "User account deactivated");
                    return View(model);
                }

                var result = await _signInManager.PasswordSignInAsync(model.Email, model.Password, model.RememberMe, lockoutOnFailure: false);

                if (result.Succeeded)
                {
                    if (model.RememberMe)
                    {
                        CookieOptions option = new CookieOptions();
                        option.Expires = DateTime.Now.AddDays(30);
                        Response.Cookies.Append("Username", model.Email, option);
                        Response.Cookies.Append("Password", model.Password, option);
                    }
                    else
                    {
                        Response.Cookies.Delete("Username");
                        Response.Cookies.Delete("Password");

                    }
                    return RedirectToLocal(returnUrl);
                }
                if (result.IsLockedOut)
                {
                    return RedirectToAction(nameof(Lockout));
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Invalid login attempt");
                    return View(model);
                }

            }
            return View(model);
        }


        /// <summary>
        /// Forgots Password Screen
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [AllowAnonymous]
        public IActionResult ForgotPassword()
        {
            ViewData["Title"] = "ForgotPassword";
            return View();
        }

        /// <summary>
        /// Forgots Password Handler and Two step auth confirmation link mail and token handler
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
        {
            if (ModelState.IsValid)
            {
                if (User.Identity.IsAuthenticated)
                {
                    return RedirectToAction(nameof(DashboardController.Index), "Dashboard");
                }
                model.Email = model.Email.Trim();
                var user = await _userManager.FindByEmailAsync(model.Email);
                if (user == null)
                {
                    return RedirectToAction(nameof(ForgotPasswordConfirmation),"Account", new { Area = AreaConstants.AdminArea });
                }
                var role = await _userManager.GetRolesAsync(user);
                if (!role.Contains(Legal4CreativesRoles.Admin))
                {
                    ModelState.AddModelError(string.Empty, "Requested email must have admin access");
                    return View(model);
                }
                var code = await _userManager.GeneratePasswordResetTokenAsync(user);
                var callbackUrl = Url.Action(action: "ResetPassword", controller: "Account", 
                    values: new { Area = AreaConstants.AdminArea, code, model.Email },
                    protocol: Request.Scheme);
                await _workFlowEmailServiceAdmin.SendMailForgotPassword(model.Email, user.FirstName + " " + user.LastName, callbackUrl);
                return RedirectToAction(nameof(ForgotPasswordConfirmation),"Account", new { Area = AreaConstants.AdminArea});
            }

            // If we got this far, something failed, redisplay form
            return View(model);
        }

        /// <summary>
        /// Forgot Password Confirmation Page
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [AllowAnonymous]
        public IActionResult ForgotPasswordConfirmation()
        {
            ViewData["Title"] = "ForgotPassword Confirmation";
            return View();
        }

        /// <summary>
        /// Resets the password.
        /// </summary>
        /// <param name="code">The code.</param>
        /// <param name="email">The email.</param>
        /// <returns></returns>
        /// <exception cref="ApplicationException">A code must be supplied for password reset.</exception>
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> ResetPassword(string code = null, string email = null)
        {
            var user = await _userManager.FindByEmailAsync(email);

            if (!await _userManager.VerifyUserTokenAsync(user, _userManager.Options.Tokens.PasswordResetTokenProvider, "ResetPassword", code))
            {
                return View("ResetLinkExpired");
            }
            if (code == null)
            {
                throw new ApplicationException("A code must be supplied for password reset");
            }
            var model = new ResetPasswordViewModel { Code = code, Email = email };
            return View(model);
        }


        /// <summary>
        /// Resets the password Handler
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
            {
                // Don't reveal that the user does not exist
                return RedirectToAction("ResetPasswordConfirmation", "Account", new { Area = AreaConstants.AdminArea });
            }

            var result = await _userManager.ResetPasswordAsync(user, model.Code, model.Password);
            if (result.Succeeded)
            {
                return RedirectToAction("ResetPasswordConfirmation", "Account", new { Area = AreaConstants.AdminArea });
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
            return View(model);
            //

        }

        /// <summary>
        /// Resets the password confirmation Screen
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [AllowAnonymous]
        public IActionResult ResetPasswordConfirmation()
        {
            ViewData["Title"] = "ResetPassword Confirmation";
            return View();
        }


      
        /// <summary>
        /// Logouts this instance.
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction(nameof(AccountController.Login), "Account");
        }


        /// <summary>
        /// Lockouts this instance.
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Lockout()
        {
            return View();
        }


        #endregion

        #region || *** Private Methods *** ||
        /// <summary>
        /// Redirects to local.
        /// </summary>
        /// <param name="returnUrl">The return URL.</param>
        /// <returns></returns>
        private IActionResult RedirectToLocal(string returnUrl)
        {
            if (Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }
            else
            {
                return RedirectToAction(nameof(DashboardController.Index), "Dashboard");
            }
        }
        #endregion

    }
}
