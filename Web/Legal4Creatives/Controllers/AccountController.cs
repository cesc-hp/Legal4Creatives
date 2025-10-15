using Evince.Utility;
using Legal4Creatives.Model.Identity;
using Legal4Creatives.Models;
using Legal4Creatives.Service.Contract.User;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Options;
using System;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Legal4Creatives.Controllers
{
    /// <summary>
    /// Account Controller User Side 
    /// Created By:- Pranjal Chaudhari
    /// </summary>
    /// <seealso cref="Microsoft.AspNetCore.Mvc.Controller" />
    public class AccountController : Controller
    {
        #region || *** Private Variables *** ||
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IWorkFlowEmailUserService _workFlowEmailUserService;
        private readonly AppSettings _appSettings;
        #endregion


        #region || *** CTOR *** ||
        public AccountController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager,
            IWorkFlowEmailUserService workFlowEmailUserService, IOptions<AppSettings> appSettings)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _workFlowEmailUserService = workFlowEmailUserService;
            _appSettings = appSettings.Value;
        }
        #endregion

        #region || *** Account Methods *** ||
        /// <summary>
        /// Logins the specified return URL.
        /// </summary>
        /// <param name="returnUrl">The return URL.</param>
        /// <returns></returns>
        [HttpGet]
        public IActionResult Login(string returnUrl = null)
        {
            LoginViewModel viewModel = new LoginViewModel();
            ViewData["ReturnUrl"] = returnUrl;
            ViewData["Title"] = "Login";
            return View(viewModel);
        }

        /// <summary>
        /// Logins the specified model.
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
                    ModelState.AddModelError(string.Empty, "Please enter a valid email address");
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
                if (!role.Contains(Legal4CreativesRoles.User))
                {
                    ModelState.AddModelError(string.Empty, "Access denied");
                    return View(model);
                }

                if (user.Status != (sbyte)Status.Active)
                {
                    ModelState.AddModelError(string.Empty, "User account deactivated");
                    return View(model);
                }

                // render email not confirm error if user's email is not confirmed by checking EmailConfirmed Property
                // we are also checking user password and login detail by CheckPassword method to avoid brut force attacks
                if (user != null && !user.EmailConfirmed && (await _userManager.CheckPasswordAsync(user, model.Password)))
                {
                    ModelState.AddModelError(string.Empty, "Email not Confirmed");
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
        [Route(RoutingHelpers.ForgotPassword)]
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
        [Route(RoutingHelpers.ForgotPassword)]
        [AllowAnonymous]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
        {
            if (ModelState.IsValid)
            {
                if (User.Identity.IsAuthenticated)
                {
                    return RedirectToAction(nameof(HomeController.Index), "Home");
                }
                model.Email = model.Email.Trim();
                var user = await _userManager.FindByEmailAsync(model.Email);
                if (user == null)
                {
                    return RedirectToAction(nameof(ForgotPasswordConfirmation));
                }
                var role = await _userManager.GetRolesAsync(user);
                if (!role.Contains(Legal4CreativesRoles.User))
                {
                    ModelState.AddModelError(string.Empty, "Requested email must have User Access");
                    return View(model);
                }
                var code = await _userManager.GeneratePasswordResetTokenAsync(user);
                //var callbackUrl = $"{_appSettings.SiteURL}{RoutingHelpers.ResetPassword}?code={code}&email={model.Email}";
                var callbackUrl = Url.Action(action: "ResetPassword", controller: "Account",
                    values: new { code, model.Email },
                    protocol: Request.Scheme);
                await _workFlowEmailUserService.SendMailForgotPassword(model.Email, user.FirstName + " " + user.LastName, callbackUrl);
                return RedirectToAction(nameof(ForgotPasswordConfirmation));
            }

            // If we got this far, something failed, redisplay form
            return View(model);
        }

        /// <summary>
        /// Resets the password.
        /// </summary>
        /// <param name="code">The code.</param>
        /// <param name="email">The email.</param>
        /// <returns></returns>
        /// <exception cref="ApplicationException">A code must be supplied for password reset.</exception>
        [HttpGet]
        [Route(RoutingHelpers.ResetPassword)]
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
        [Route(RoutingHelpers.ResetPassword)]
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
                return RedirectToAction("ResetPasswordConfirmation", "Account");
            }

            var result = await _userManager.ResetPasswordAsync(user, model.Code, model.Password);
            if (result.Succeeded)
            {
                return RedirectToAction("ResetPasswordConfirmation", "Account");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
            return View(model);
        }


        /// <summary>
        /// Resets the password confirmation Screen
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route(RoutingHelpers.ResetPasswordConfirmation)]
        [AllowAnonymous]
        public IActionResult ResetPasswordConfirmation()
        {
            ViewData["Title"] = "ResetPassword Confirmation";
            return View();
        }



        /// <summary>
        /// Forgot Password Confirmation Page
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route(RoutingHelpers.ForgotPasswordConfirmation)]
        [AllowAnonymous]
        public IActionResult ForgotPasswordConfirmation()
        {
            ViewData["Title"] = "ForgotPassword Confirmation";
            return View();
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

        /// <summary>
        /// Logouts this instance.
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction(nameof(HomeController.Index), "Home");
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
                return RedirectToAction(nameof(HomeController.Index), "Home");
            }
        }

        #endregion

        #region || *** External Authentication Google *** ||
        /// <summary>
        /// External Authentication Google Sign in
        /// Created By:- Pranjal Chaudhari
        /// </summary>
        /// <returns>Challenge Result</returns>
        [AllowAnonymous]
        [HttpPost]
        public IActionResult ExternalLoginGoogle(string returnUrl, string externalLoginprovider = "Google")
        {

            // now we will create the redirect url which redirects the user back after succesull authentication from google
            var redirectUrl = Url.Action("ExternalLoginCallBackForGoogle", "Account", new { ReturnUrl = returnUrl });
            // now we will use method configureexternal authentication property which is used to configure the external login provider that is google here
            var properties = _signInManager.ConfigureExternalAuthenticationProperties(externalLoginprovider, redirectUrl);
            // Now we will return this Challenge Result this challenge result will take the external login providerdetails and their properties
            // here it takes google provider details and its configured properties 
            // and finally this challenge result will redirect the user to the external login provider sign in page that is Google sign in page
            // and after sign and success user has returned to the application via redirecturl and external callback function.
            return new ChallengeResult(externalLoginprovider, properties);
        }

        /// <summary>
        /// External Authentication Google Sign in call back
        /// Created By:- Pranjal Chaudhari
        /// </summary>
        /// <returns>Sign in user via Google OAuth2.0 </returns>

        [AllowAnonymous]
        [Route("[action]")]
        public async Task<IActionResult> ExternalLoginCallBackForGoogle(string returnUrl, string remoteError = null)
        {
            // check whether returnurl is null or not, if null then set to home url otherwise retain the return url
            returnUrl = returnUrl ?? Url.Content("~/");
            // return if there is a remote error
            if (remoteError != null)
            {
                string error = "Error from External Provider  = " + remoteError;
                ModelState.AddModelError("", error);
                return View("Login", new LoginViewModel());
            }
            // now we fetch the Information we get from External login using sign in manager method
            var info = await _signInManager.GetExternalLoginInfoAsync();
            if (info == null)
            {
                ModelState.AddModelError("", "Error while getting information from external provider");
                return View("Login", new LoginViewModel());
            }
            // Now if we got the user info from external login provider then we can sign in the user 
            // using sign in manager method ExternalLoginSignInAsync we will pass login provider, provider key and property for cookie and TwoFactoreAuth
            var signInResult = await _signInManager.ExternalLoginSignInAsync(info.LoginProvider, info.ProviderKey, false, true);
            // Note that ExternalLoginSignInAsycn method will only return the succedded only if the user data with login provider details
            // is available into the AspNet User Logins table if it is not there then it will not succedded and we will have to 
            // insert the user into that table by taking the data from the external login info provider.
            if (signInResult.Succeeded)
            {
                return RedirectToLocal(returnUrl);
            }
            else
            {
                // we will get the email from external provider email claim
                var email = info.Principal.FindFirstValue(ClaimTypes.Email);
                if (email != null)
                {
                    // we will find the user based on email but user manager find the user by email into the AspNet Users table
                    // but it may possible that user is not available into the Aspnet users table then in that case we have to first 
                    // create the user into the Aspnet user table
                    var user = await _userManager.FindByEmailAsync(email);
                    if (user == null)
                    {
                        // create user if user is not found into the aspnetuser table
                        // get user detail based on external provder claims
                        user = new ApplicationUser()
                        {
                            UserName = info.Principal.FindFirstValue(ClaimTypes.Email),
                            Email = info.Principal.FindFirstValue(ClaimTypes.Email),
                            FirstName = info.Principal.FindFirstValue(ClaimTypes.GivenName),
                            LastName = info.Principal.FindFirstValue(ClaimTypes.Surname),
                            // setting Email Confirmed to True as The user is already authenticated/Authorized from Google
                            EmailConfirmed = true,
                            // setting status to user account to active if sign in from Google OAuth 2.0
                            Status = (sbyte)Status.Active,
                            IsTermsAccepted = true,
                            Country = CountryConstant.USCountry
                        };
                        // create the user in aspnet user table
                        var checkUser = await _userManager.CreateAsync(user);
                        // add user to the role USER if created successfully
                        if(checkUser != null)
                        {
                            await _userManager.AddToRoleAsync(user, Legal4CreativesRoles.User);
                        }
                        if (checkUser.Succeeded)
                        {
                            // if user created successfully send welcome email first time
                            var siteLoginURL = "account/login";
                           await _workFlowEmailUserService.SendUserWelcomeEmail(user.Email, user.FirstName + " " + user.LastName, siteLoginURL);

                        }
                    }
                    // after user is created if not found or user is found then we will use the usermanager method
                    // Addlogin this method will use to insert the user data and add external login provider data into the AspNet User Logins table
                    await _userManager.AddLoginAsync(user, info);
                    // and after inserting user data to the AspNet user logins table sign in manager will sign in the user into the system
                    // and when the same user came to next time login using external login the user data has been found into the 
                    // asp net users login table and it will be signed in by signin manager method ExternalLoginSignInAsync and all the steps above 
                    // will not necessary again. but for everynew user external signin method will return failed until it can't find the 
                    // user data and login provider data into the AspNetUser Logins table
                    await _signInManager.SignInAsync(user, isPersistent: false);
                    return RedirectToLocal(returnUrl);
                }
                else
                {
                    ModelState.AddModelError("", "Email not found from External Login provider");
                }
            }
            return View("Login", new LoginViewModel());
        }

        #endregion

    }
}
