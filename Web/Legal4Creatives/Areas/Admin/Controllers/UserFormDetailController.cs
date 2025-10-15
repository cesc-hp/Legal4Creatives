using Evince.DataTable;
using Evince.FileUploader;
using Evince.Utility;
using Legal4Creatives.Areas.Admin.Models;
using Legal4Creatives.Filter;
using Legal4Creatives.Service.Contract.Admin;
using Legal4Creatives.Service.Helper;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Vereyon.Web;

namespace Legal4Creatives.Areas.Admin.Controllers
{
    /// <summary>
    /// User Template and Form Service Details Controller Admin 
    /// </summary>
    /// Created By:- Pranjal Chaudhari
    [Area(AreaConstants.AdminArea)]
    [CustomAuthorize]
    public class UserFormDetailController : BaseController
    {
        #region || *** Private Variables *** ||
        private readonly IUserFormTemplateDetailService _userFormTemplateDetailService;
        private readonly IFlashMessage _flashMessage;
        private readonly IFileUploader _fileUploader;
        #endregion


        #region || *** CTOR *** ||
        public UserFormDetailController(IUserFormTemplateDetailService userFormTemplateDetailService, IFlashMessage flashMessage,
            IFileUploader fileUploader)
        {
            _fileUploader = fileUploader;
            _userFormTemplateDetailService = userFormTemplateDetailService;
            _flashMessage = flashMessage;
        }
        #endregion
        
        
        #region || *** Methods *** ||
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Gets the Template service purchase list.
        /// </summary>
        /// <param name="param">The parameter.</param>
        [HttpPost]
        public IActionResult GetFormPurchaseList(DTParameters param)
        {
            var result = _userFormTemplateDetailService.GetFormPurchaseList(param);
            return result.Status ? Json(result.Data) : Json(result);
        }


        [HttpGet]
        public IActionResult UserBusinessFormationList(string userId, string userServicePurchaseId)
        {
            ViewBag.Title = "User LLC Submitted Applications";
            var response = _userFormTemplateDetailService.GetBusinessFormationList(userId, userServicePurchaseId);
            if (response.Data != null)
            {
                var model = response.Data.ToType<List<FormDataListViewModel>>();
                return View(model);
            }
            else
            {
                _flashMessage.Info("No LLC Applications Submitted Yet by User");
                return RedirectToAction(nameof(UserFormDetailController.Index));
            }
        }

        [HttpGet]
        public IActionResult BusinessFormationDetail(string id)
        {
            ViewBag.Title = "User LLC Submitted Application Detail";
            var response = _userFormTemplateDetailService.GetBusinessFormationUserDetail(id);
            var viewModel = response.Data.ToType<BusinessFormationUserDataViewModel>();
            if(viewModel.IsFutureFileDateSelect == (short)FutureFileDateSelect.Yes)
            {
               viewModel.LLCFutureFileDateString  = viewModel.FutureFileDate?.ToString("MMMM dd, yyyy");
            }
            if(viewModel.TypeOfServiceProcess == (short)ServiceProcess.Individual)
            {
                viewModel.TypeOfProcess = "Individual";
            }
            else
            {
                viewModel.TypeOfProcess = "California Registered Corporate Agent (1505)";
            }
            viewModel.CreatedOnDateString = viewModel.CreatedOn?.ToString("MMMM dd, yyyy");
            ViewBag.LLCIdentifier = Helper.LLCIdentifier();
            ViewBag.FutureFileDateSelectionList = Helper.FutureFileDateSelection();
            ViewBag.LLCManagementStructureList = Helper.LLCManagementStructureList();
            return View(viewModel);
        }


        [HttpGet]
        public IActionResult CorporationFormationDetail(string id)
        {
            ViewBag.DateFillingSelectionList = Helper.DateFillingSelectionList();
            ViewBag.Title = "User Corporation Formation Application Details";
            var response = _userFormTemplateDetailService.GetCorporationFormationUserDetail(id);
            var viewModel = response.Data.ToType<CorporationFormationUserDetailViewModel>();
            if(viewModel.IsCorporationStatementConfirmed == (short)IsUserConfirmCorporationStatement.Yes)
            {
                viewModel.IsStatementConfirmed = "Yes, User has Confirmed Purpose Statement";
            }

            if (viewModel.FillingDateSelection == (short)FutureFileDateSelect.Yes)
            {
                viewModel.CorporationFutureFileDate = viewModel.FutureFileDate?.ToString("MMMM dd, yyyy");
            }
            if (viewModel.TypeOfServiceProcess == (short)ServiceProcess.Individual)
            {
                viewModel.CorportationTypeOfServiceProcess = "Individual";
            }
            else
            {
                viewModel.CorportationTypeOfServiceProcess = "California Registered Corporate Agent (1505)";
            }
            viewModel.CreatedOnDateString = viewModel.CreatedOn?.ToString("MMMM dd, yyyy");
            return View(viewModel);
        }

        [HttpGet]
        public IActionResult CopyRightRegistrationDetail(string id)
        {
            ViewBag.Title = "User CopyRight Registration Application Details";
            var response = _userFormTemplateDetailService.GetCopyRightRegisterUserDetail(id);
            var viewModel = response.Data.ToType<CopyRightRegistrationDetailViewModel>();
            
            viewModel.LLCDateOfPublication  = viewModel.DateOfPublication?.ToString("MMMM dd, yyyy");
            viewModel.LLCCopyRightAuthorDob = viewModel.CopyRightAuthorDob?.ToString("MMMM dd, yyyy");
            viewModel.LLCDate = viewModel.Date?.ToString("MMMM dd, yyyy");
            viewModel.CreatedOnDateString = viewModel.CreatedOn?.ToString("MMMM dd, yyyy");

            if (!string.IsNullOrEmpty(viewModel.SubmitWorkFilePath))
            {
                ViewBag.SubmitWorkFile = _fileUploader.GetFileUrl(viewModel.SubmitWorkFilePath);
            }
            ViewBag.NatureOfWorkList = Helper.NatureOfWorkSelectList();
            ViewBag.WorkMadeForHireList = Helper.WorkMadeForHireSelectList();
            ViewBag.RegistrationWorkList = Helper.RegistrationOfWorkSelectList();
            ViewBag.WorkVersionList = Helper.WorkVersionSelectList();

            return View(viewModel);
        }


        [HttpGet]
        public IActionResult TradeMarkDetails(string id)
        {
            ViewBag.Title = "User Trademark Application Details";
            var response = _userFormTemplateDetailService.GetTradeMarkDetail(id);
            var viewModel = response.Data.ToType<TradeMarkDetailViewModel>();

            viewModel.TradeMarkFirstDateCommerce = viewModel.FirstDateCommerce?.ToString("MMMM dd, yyyy");
            viewModel.TradeMarkFirstDateAnywhere = viewModel.FirstDateAnywhere?.ToString("MMMM dd, yyyy");
            viewModel.TradeMarkEstimatedDate = viewModel.EstimatedDate?.ToString("MMMM dd, yyyy");
            viewModel.TradeMarkDate= viewModel.Date?.ToString("MMMM dd, yyyy");
            viewModel.CreatedOnDateString = viewModel.CreatedOn?.ToString("MMMM dd, yyyy");

            if (!string.IsNullOrEmpty(viewModel.DesignMarkLogoFilePath))
            {
                ViewBag.DesignMarkFile = _fileUploader.GetFileUrl(viewModel.DesignMarkLogoFilePath);
            }
            ViewBag.TradeMarkTypeList = Helper.TradeMarkTypeList();
            ViewBag.OwnerOfTradeMarkList = Helper.OwnerOfTradeMarkList();
            ViewBag.IncludeColorAsMarkList = Helper.IncludeColorAsMarkList();
            ViewBag.FedralApplicationList = Helper.FedralApplicationList();
            return View(viewModel);
        }

        [HttpGet]
        public IActionResult UserCorporationList(string userId, string userServicePurchaseId)
        {
            ViewBag.Title = "User Corporation Formation Submitted Applications";
            var response = _userFormTemplateDetailService.GetUserCorporationList(userId, userServicePurchaseId);
            if (response.Data != null)
            {
                var model = response.Data.ToType<List<FormDataListViewModel>>();
                return View(model);
            }
            else
            {
                _flashMessage.Info("No Corporation Formation Form Submitted Yet by User");
                return RedirectToAction(nameof(UserFormDetailController.Index));
            }
        }


        [HttpGet]
        public IActionResult UserCopyRightList(string userId, string userServicePurchaseId)
        {
            ViewBag.Title = "User CopyRight Registration Submitted Applications";
            var response = _userFormTemplateDetailService.GetUserCopyRegistrationList(userId, userServicePurchaseId);
            if (response.Data != null)
            {
                var model = response.Data.ToType<List<FormDataListViewModel>>();
                return View(model);
            }
            else
            {
                _flashMessage.Info("No CopyRight Registration Form Submitted Yet by User");
                return RedirectToAction(nameof(UserFormDetailController.Index));
            }
        }


        [HttpGet]
        public IActionResult UserTradeMarkList(string userId, string userServicePurchaseId)
        {
            ViewBag.Title = "User TradeMark Submitted Applications";
            var response = _userFormTemplateDetailService.GetUserTradeMarkList(userId, userServicePurchaseId);
            if (response.Data != null)
            {
                var model = response.Data.ToType<List<FormDataListViewModel>>();
                return View(model);
            }
            else
            {
                _flashMessage.Info("No Trademark Form Submitted Yet by User");
                return RedirectToAction(nameof(UserFormDetailController.Index));
            }
        }



        #endregion
    }
}
