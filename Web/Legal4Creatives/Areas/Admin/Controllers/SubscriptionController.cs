using Evince.DataTable;
using Evince.Utility;
using Legal4Creatives.Areas.Admin.Models;
using Legal4Creatives.Filter;
using Legal4Creatives.Model.Admin;
using Legal4Creatives.Model.Common;
using Legal4Creatives.Service.Contract.Admin;
using Legal4Creatives.Service.Contract.Common;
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
    public class SubscriptionController : BaseController
    {
        #region || *** Private Variables *** ||
        private readonly IFlashMessage _flashMessage;
        private readonly ISubscriptionService _subscriptionService;
        private readonly ICommonService _commonService;
        #endregion

        #region || *** CTOR *** ||
        public SubscriptionController(IFlashMessage flashMessage, ISubscriptionService subscriptionService,
            ICommonService commonService)
        {
            _flashMessage = flashMessage;
            _subscriptionService = subscriptionService;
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
        /// Gets the Subscriptions list.
        /// </summary>
        /// <param name="param">The parameter.</param>
        [HttpPost]
        public IActionResult GetList(DTParameters param)
        {
            var result = _subscriptionService.GetList(param);
            return result.Status ? Json(result.Data) : Json(result);
        }

        /// <summary>
        /// Provide Screen for subscription edit
        /// </summary>
        /// <returns></returns>
        public IActionResult Edit(string id)
        {
            BindViewBag();
            ViewBag.Title = "Edit";
            var result = _subscriptionService.GetById(id);
            if (result != null)
            {
                var model = result.Data.ToType<SubscriptionViewModel>();
                return View(model);
            }
            return View();
        }

        /// <summary>
        /// View Subscription Servies/features
        /// </summary>
        /// <returns></returns>
        public IActionResult ViewSubscriptionServices(string subscriptionId)
        {
            var subscriptionServicesdata = _commonService.GetSubscriptionServices(subscriptionId);
            var viewModel = subscriptionServicesdata.Data.ToType<SubscriptionServicesViewModel>();
            return View(viewModel);
        }

        /// <summary>
        /// Update subscription services contract/calls data
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public IActionResult UpdateSubscriptionServices(SubscriptionServicesViewModel model)
        {
            var domainModel = model.ToType<SubscriptionServicesModel>();
            var dataUpdate = _commonService.UpdateSubscriptionServiceData(domainModel);
            if (dataUpdate.Status) {
                return RedirectToAction("Index");
            }
            else
            {
                return RedirectToAction("Index");
            }
        }

        /// <summary>
        /// Update Subscription
        /// </summary>
        /// <returns></returns>

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Update(SubscriptionViewModel model)
        {
            BindViewBag();
            if (!ModelState.IsValid)
                return View("Edit",model);

            var modelData = model.ToType<AdminSubscriptionModel>();
            var response = _subscriptionService.Update(modelData);
            if (response.Status)
            {
                _flashMessage.Info(string.Format(Messages.Updated, "Subscription"));
                return RedirectToAction(nameof(Index));
            }
            _flashMessage.Danger(response.Message);
            return View(model);
        }
        #endregion

        #region || *** Private Method *** ||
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