using Evince.DataTable;
using Evince.Utility;
using Legal4Creatives.Areas.Admin.Models;
using Legal4Creatives.Filter;
using Legal4Creatives.Service.Contract.Admin;
using Legal4Creatives.Service.Helper;
using Microsoft.AspNetCore.Mvc;
using Vereyon.Web;

namespace Legal4Creatives.Areas.Admin.Controllers
{
    /// <summary>
    /// Subscription Controller Admin 
    /// </summary>
    /// Created By:- Pranjal Chaudhari

    [Area(AreaConstants.AdminArea)]
    [CustomAuthorize]
    public class UserSubscriptionDetailController : Controller
    {

        #region || *** Private Variables *** ||
        private readonly IFlashMessage _flashMessage;
        private readonly IUserSubscriptionDetailService _userSubscriptionDetailService;
        #endregion

        #region || *** CTOR *** ||
        public UserSubscriptionDetailController(IFlashMessage flashMessage,
            IUserSubscriptionDetailService userSubscriptionDetailService)
        {
            _flashMessage = flashMessage;
            _userSubscriptionDetailService = userSubscriptionDetailService;
        }
        #endregion

        #region || *** Methods *** ||
        public IActionResult Index()
        {
            ViewBag.SubscriptionStatusList = Helper.GetSubscriptionStatus();
            return View();
        }

        /// <summary>
        /// Gets the User Subscriptions Detail list.
        /// </summary>
        /// <param name="param">The parameter.</param>
        [HttpPost]
        public IActionResult GetList(DTParameters param)
        {
            var result = _userSubscriptionDetailService.GetList(param);
            return result.Status ? Json(result.Data) : Json(result);
        }

        /// <summary>
        /// Provide Screen for User Subscription Detail View
        /// </summary>
        /// <returns></returns>
        public IActionResult Detail(string id)
        {
            ViewBag.SubscriptionStatusList = Helper.GetSubscriptionStatus();
            ViewBag.Title = "Detail";
            var result = _userSubscriptionDetailService.GetById(id);
            if (result != null)
            {
                var model = result.Data.ToType<UserSubscriptionDetailViewModel>();
                model.SubscriptionStartDateString = model.SubscriptionStartDate.ToString("MMMM dd, yyyy");
                if (model.SubscriptionEndDate != null)
                {
                    model.SubscriptionEndDateString = model.SubscriptionEndDate?.ToString("MMMM dd, yyyy");
                }
                return View(model);
            }
            return View();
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
