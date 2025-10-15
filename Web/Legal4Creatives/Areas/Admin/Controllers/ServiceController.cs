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
    public class ServiceController : Controller
    {
        #region || *** Private Variables *** ||
        private readonly IFlashMessage _flashMessage;
        private readonly IAdminService _adminService;
        #endregion

        #region || *** CTOR *** ||
        public ServiceController(IFlashMessage flashMessage, IAdminService adminService)
        {
            _flashMessage = flashMessage;
            _adminService = adminService;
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
            var result = _adminService.GetList(param);
            return result.Status ? Json(result.Data) : Json(result);
        }

        /// <summary>
        /// Add New CMS.
        /// </summary>
        public IActionResult Add()
        {
            BindViewBag();
            BindIndustries();
            ViewBag.Title = "Add";
            return View(new AdminServiceViewModel());
        }

        /// <summary>
        /// Add New CMS handler.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add(AdminServiceViewModel viewModel)
        {
            ViewBag.Title = (string.IsNullOrEmpty(viewModel.Id)) ? "Add" : "Edit";
            BindViewBag();
            BindIndustries();
            if (!ModelState.IsValid)
                return View(viewModel);

            var model = viewModel.ToType<AdminServiceModel>();
            var response = _adminService.Upsert(model);
            if (response.Status)
            {
                _flashMessage.Info(string.Format(string.IsNullOrEmpty(viewModel.Id) ? Messages.Inserted : Messages.Updated, "Service"));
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
            BindIndustries();
            ViewBag.Title = "Edit";
            var result = _adminService.GetById(id);
            if (result != null)
            {
                var model = result.Data.ToType<AdminServiceViewModel>();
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

        private void BindIndustries()
        {
            ViewBag.IndustryList = _adminService.GetIndustriesList();
        }
        #endregion
    }
}
