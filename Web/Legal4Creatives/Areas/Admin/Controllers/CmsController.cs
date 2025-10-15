using Evince.DataTable;
using Evince.Utility;
using Legal4Creatives.Areas.Admin.Models;
using Legal4Creatives.Filter;
using Legal4Creatives.Model.Admin;
using Legal4Creatives.Service.Contract.Admin;
using Legal4Creatives.Service.Helper;
using Microsoft.AspNetCore.Mvc;
using Vereyon.Web;

namespace Legal4Creatives.Areas.Admin.Controllers
{
    /// <summary>
    /// CMS Controller Admin 
    /// </summary>
    /// Created By:- Pranjal Chaudhari

    [Area(AreaConstants.AdminArea)]
    [CustomAuthorize]
    public class CmsController : Controller
    {
        #region || *** Private Variables *** ||
        private readonly IFlashMessage _flashMessage;
        private readonly ICmsService _cmsService;
        #endregion


        #region || *** CTOR *** ||
        public CmsController(IFlashMessage flashMessage, ICmsService cmsService)
        {
            _flashMessage = flashMessage;
            _cmsService = cmsService;
        }
        #endregion



        #region || *** Methods *** ||
        public IActionResult Index()
        {
            BindViewBag();
            return View();
        }


        /// <summary>
        /// Gets the CMS list.
        /// </summary>
        /// <param name="param">The parameter.</param>
        [HttpPost]
        public IActionResult GetList(DTParameters param)
        {
            var result = _cmsService.GetList(param);
            return result.Status ? Json(result.Data) : Json(result);
        }

        /// <summary>
        /// Add New CMS.
        /// </summary>
        public IActionResult Add()
        {
                BindViewBag();
                ViewBag.Title = "Add";
                return View(new CmsViewModel());
        }


        /// <summary>
        /// Add New CMS handler.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add(CmsViewModel viewModel)
        {
                ViewBag.Title = (string.IsNullOrEmpty(viewModel.Id)) ? "Add" : "Edit";
                BindViewBag();
                if (!ModelState.IsValid)
                    return View(viewModel);

                var model = viewModel.ToType<AdminCmsModel>();
                var response = _cmsService.Upsert(model);
                if (response.Status)
                {
                    _flashMessage.Info(string.Format(string.IsNullOrEmpty(viewModel.Id) ? Messages.Inserted : Messages.Updated, "Cms"));
                    return RedirectToAction(nameof(Index));
                }
                _flashMessage.Danger(response.Message);
                return View(viewModel);
        }


        /// <summary>
        /// Add New CMS.
        /// </summary>
        public IActionResult Edit(string id)
        {
                BindViewBag();
                ViewBag.Title = "Edit";
                var result = _cmsService.GetById(id);
                if (result != null)
                {
                    var model = result.Data.ToType<CmsViewModel>();
                    return View("Add", model);
                }
                return View("Add");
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
