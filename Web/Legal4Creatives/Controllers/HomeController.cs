using Evince.Utility;
using Legal4Creatives.Models;
using Legal4Creatives.Service.Contract.Common;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Diagnostics;

namespace Legal4Creatives.Controllers
{
    /// <summary>
    /// Home Controller
    /// </summary>
    /// Created By:- Pranjal Chaudhari
    public class HomeController : BaseController
    {
        #region || *** Private Variables *** ||
        private readonly ILogger<HomeController> _logger;
        private readonly ICommonService _commonService;
        #endregion

        #region || *** CTOR *** ||
        public HomeController(ILogger<HomeController> logger, ICommonService commonService)
        {
            _logger = logger;
            _commonService = commonService;
        }
        #endregion

        #region || *** Methods *** ||
        public IActionResult Index()
        {
            var subscriptionListModel = _commonService.GetSubscriptionDetailList();
            var viewModel = subscriptionListModel.Data.ToType<List<SubscriptionListViewModel>>();
            return View(viewModel);
        }

        [Route(RoutingHelpers.AboutUs)]
        public IActionResult AboutUs()
        {
            return View();
        }

        public IActionResult LLCForm()
        {
            return View();
        }

        public IActionResult TradeMarkForm()
        {
            return View();
        }

        public IActionResult CopyRightRegistration() {

            return View();
        }

        public IActionResult Error()
        {
            return View();
        }
        public IActionResult SetCookiePolicy()
        {
            CookieHelper.AddSelectedCookieTerm(HttpContext, CookieNameConstants.CoookieAccepted);
            return Ok();
        }
        public IActionResult DeclineCookie()
        {
            CookieHelper.DeclineCookie(HttpContext, CookieNameConstants.CookieDecline);
            return Ok();
        }


        [Route(RoutingHelpers.HowItWorks)]
        public IActionResult HowItWorks()
        {
            return View();
        }
        #endregion
    }
}
