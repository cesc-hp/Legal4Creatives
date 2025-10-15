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
    /// Email Template Controller Admin 
    /// </summary>
    /// Created By:- Pranjal Chaudhari

    [Area(AreaConstants.AdminArea)]
    [CustomAuthorize]
    public class EmailTemplateController : Controller
    {

        #region || *** Private Variables *** ||
        private readonly IFlashMessage _flashMessage;
        private readonly IEmailTemplateService _emailTemplateService;

        #endregion


        #region || *** CTOR *** ||
        public EmailTemplateController(IFlashMessage flashMessage, IEmailTemplateService emailTemplateService)
        {
            _flashMessage = flashMessage;
            _emailTemplateService = emailTemplateService;
        }
        #endregion



        #region || *** Methods *** ||
        public IActionResult Index()
        {
            BindViewBag();
            return View();
        }

        /// <summary>
        /// Gets the Email Template list.
        /// </summary>
        /// <param name="param">The parameter.</param>
        [HttpPost]
        public IActionResult GetList(DTParameters param)
        {
            var result = _emailTemplateService.GetList(param);
            return result.Status ? Json(result.Data) : Json(result);
        }

        /// <summary>
        /// Provide screen for Email Template create
        /// </summary>
        /// <returns></returns>

        public IActionResult Add()
        {
            BindViewBag();
            ViewBag.Title = "Add";
            return View(new EmailTemplateViewModel());
        }

        /// <summary>
        /// Email Template Create Handler
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add(EmailTemplateViewModel viewModel)
        {
                ViewBag.Title = (string.IsNullOrEmpty(viewModel.Id)) ? "Add" : "Edit";
                BindViewBag();
                if (!ModelState.IsValid)
                    return View(viewModel);

                var model = viewModel.ToType<AdminEmailTemplateModel>();
                var response = _emailTemplateService.Upsert(model);
                if (response.Status)
                {
                    _flashMessage.Info(string.Format(string.IsNullOrEmpty(viewModel.Id) ? Messages.Inserted : Messages.Updated, "Email Template"));
                    return RedirectToAction(nameof(Index));
                }
                _flashMessage.Danger(response.Message);
                return View(viewModel);
        }


        /// <summary>
        /// Provide screen for Email Template Edit
        /// </summary>
        /// <returns></returns>

        public IActionResult Edit(string id)
        {
            BindViewBag();
            ViewBag.Title = "Edit";
            var result = _emailTemplateService.GetById(id);
            if (result != null)
            {
                var model = result.Data.ToType<EmailTemplateViewModel>();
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
