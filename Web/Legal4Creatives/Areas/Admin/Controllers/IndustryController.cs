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
    /// Service Controller Admin 
    /// </summary>
    /// Created By:- Pranjal Chaudhari
    [Area(AreaConstants.AdminArea)]
    [CustomAuthorize]
    public class IndustryController : BaseController
    {
        #region || *** Private Variables *** ||
        private readonly IAdminIndustryService _adminIndustryService;
        private readonly IFlashMessage _flashMessage;
        #endregion

        #region || *** CTOR *** ||
        public IndustryController(IAdminIndustryService adminIndustryService, IFlashMessage flashMessage)
        {
            _adminIndustryService = adminIndustryService;
            _flashMessage = flashMessage;
        }
        #endregion

        #region || *** Methods *** ||
        public IActionResult Index()
        {
            BindViewBag();
            return View();
        }


        /// <summary>
        /// Gets the Industry list.
        /// </summary>
        /// <param name="param">The parameter.</param>
        [HttpPost]
        public IActionResult GetList(DTParameters param)
        {
            var result = _adminIndustryService.GetList(param);
            return result.Status ? Json(result.Data) : Json(result);
        }


        /// <summary>
        /// Add New CMS.
        /// </summary>
        public IActionResult Add()
        {
            BindViewBag();
            ViewBag.Title = "Add";
            var viewModel = new AdminIndustryViewModel
            {
                DisplayOrder = _adminIndustryService.GetLastDisplayOrder().Data
            };
            return View(viewModel);
        }

        /// <summary>
        /// Add New CMS handler.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add(AdminIndustryViewModel viewModel)
        {
            ViewBag.Title = (string.IsNullOrEmpty(viewModel.Id)) ? "Add" : "Edit";
            BindViewBag();
            if (!ModelState.IsValid)
                return View(viewModel);

            var model = viewModel.ToType<AdminIndustryModel>();
            var response = _adminIndustryService.Upsert(model);
            if (response.Status)
            {
                _flashMessage.Info(string.Format(string.IsNullOrEmpty(viewModel.Id) ? Messages.Inserted : Messages.Updated, "Industry"));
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
            var result = _adminIndustryService.GetById(id);
            if (result != null)
            {
                var model = result.Data.ToType<AdminIndustryViewModel>();
                return View("Add", model);
            }
            return View("Add");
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
