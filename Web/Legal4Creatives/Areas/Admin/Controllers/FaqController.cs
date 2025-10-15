using Evince.DataTable;
using Evince.Utility;
using Legal4Creatives.Areas.Admin.Models;
using Legal4Creatives.Filter;
using Legal4Creatives.Model;
using Legal4Creatives.Model.Admin;
using Legal4Creatives.Service.Contract.Admin;
using Legal4Creatives.Service.Helper;
using Microsoft.AspNetCore.Mvc;
using System;
using Vereyon.Web;

namespace Legal4Creatives.Areas.Admin.Controllers
{
    /// <summary>
    /// Faq Controller Admin 
    /// </summary>
    /// Created By:- Pranjal Chaudhari

    [Area(AreaConstants.AdminArea)]
    [CustomAuthorize]
    public class FaqController : BaseController
    {

        #region || *** Private Variable *** ||
        private readonly IFlashMessage _flashMessage;
        private readonly IFaqService _faqService;
        #endregion

        #region || *** CTOR *** ||
        public FaqController(IFlashMessage flashMessage, IFaqService faqService)
        {
            _flashMessage = flashMessage;
            _faqService = faqService;

        }
        #endregion

        #region || *** Methods *** ||
        public IActionResult Index()
        {
            BindViewBag();
            return View();
        }

        /// <summary>
        /// Gets the Faq list.
        /// </summary>
        /// <param name="param">The parameter.</param>
        [HttpPost]
        public IActionResult GetList(DTParameters param)
        {
            var result = _faqService.GetList(param);
            return result.Status ? Json(result.Data) : Json(result);
        }

        /// <summary>
        /// Provide screen for Faq create
        /// </summary>
        /// <returns></returns>

        public IActionResult Add()
        {
            BindViewBag();
            ViewBag.Title = "Add";
            var viewModel = new FaqViewModel
            {
                DisplayOrder = _faqService.GetLastDisplayOrder().Data
            };

            return View(viewModel);
        }

        /// <summary>
        /// Handle Faq creation process
        /// </summary>
        /// <param name="viewModel"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add(FaqViewModel viewModel)
        {
            if (string.IsNullOrEmpty(viewModel.Id))
                ViewBag.Title = "Add";
            else
                ViewBag.Title = "Edit";

            if (!ModelState.IsValid)
            {
                BindViewBag();
                return View(viewModel);
            }

            var model = viewModel.ToType<AdminFaqModel>();
            var response = _faqService.Upsert(model);
            if (response.Status)
            {
                _flashMessage.Info(string.Format(string.IsNullOrEmpty(viewModel.Id) ? Messages.Inserted : Messages.Updated, "FAQ"));
                return RedirectToAction(nameof(Index));
            }
            _flashMessage.Danger(response.Message);
            BindViewBag();
            return View(viewModel);
        }


        /// <summary>
        /// Provide screen for Faq edit
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public IActionResult Edit(string id)
        {
            ViewBag.Title = "Edit";
            BindViewBag();
            var result = _faqService.GetById(id);
            if (result != null)
            {
                var model = result.Data.ToType<FaqViewModel>();
                return View("Add", model);
            }
            return View("Add");
        }


        /// <summary>
        /// Delete Faq of specified id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>       
        public IActionResult Delete(string id)
        {
            var response = _faqService.Delete(id);
            if (response.Status)
            {
                response.Status = true;
                response.Message = response.Message;
                _flashMessage.Info(string.Format(Messages.Deleted,"FAQ"));
            }
            else
            {
                response.Status = false;
                response.Message = response.Message;
                _flashMessage.Danger(Messages.Error);
            }

            return Json(response);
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


        // Base Model Property Setter Generic Way from Controller
        // Created by:- Pranjal Chaudhari
        private T BasePropertySetterFunc<T>(T TModel, string userId) where T : BaseModel
        {
            TModel.UpdatedOn = DateTime.UtcNow;
            TModel.CreatedOn = DateTime.UtcNow;
            TModel.CreatedBy = userId;
            TModel.UpdatedBy = userId;
            return TModel;
        }

        #endregion

    }
}
