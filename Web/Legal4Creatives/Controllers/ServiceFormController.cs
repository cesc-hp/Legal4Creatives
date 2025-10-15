using Evince.FileUploader;
using Evince.Utility;
using Legal4Creatives.Filter;
using Legal4Creatives.Model.User;
using Legal4Creatives.Models;
using Legal4Creatives.Service.Contract.Common;
using Legal4Creatives.Service.Contract.User;
using Legal4Creatives.Service.Helper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System;
using System.Globalization;
using System.Threading.Tasks;

namespace Legal4Creatives.Controllers
{
    /// <summary>
    /// Service Form Controller to handle fill up forms
    /// </summary>
    /// Created By:- Pranjal Chaudhari
    [CustomAuthorize]
    public class ServiceFormController : BaseController
    {
        #region || *** Private Variables *** ||
        private readonly ICommonService _commonService;
        private readonly IUserFormService _userFormService;
        private readonly IFileUploader _fileUploader;
        private readonly FileStorageSettings _fileStorageSettings;
        #endregion

        #region || *** CTOR *** ||
        public ServiceFormController(ICommonService commonService, IUserFormService userFormService,
            IFileUploader fileUploader,
            IOptions<FileStorageSettings> fileStorageSettings)
        {
            _commonService = commonService;
            _userFormService = userFormService;
            _fileStorageSettings = fileStorageSettings.Value;
            _fileUploader = fileUploader;
        }
        #endregion

        #region || *** Methods *** ||
        public IActionResult BusinessFormation(string userId, string userServicePurchaseId)
        {
            // check user service purchase status befor form fill
            var response = _commonService.CheckUserServicePurchaseStatus(UserId, userServicePurchaseId);
            if (response.Status)
            {
                ViewBag.UserId = UserId;
                ViewBag.UserServicePurchaseId = userServicePurchaseId;
                ViewBag.LLCIdentifier = Helper.LLCIdentifier();
                ViewBag.FutureFileDateSelectionList = Helper.FutureFileDateSelection();
                ViewBag.LLCManagementStructureList = Helper.LLCManagementStructureList();
                return View(new BusinessFormationViewModel());
            }
            else
            {
                return RedirectToAction(nameof(ProfileController.Index));
            }
        }



        [HttpPost]
        public IActionResult BuisnessPreview(BusinessFormationViewModel model)
        {
            ViewBag.UserId = model.UserId;
            ViewBag.UserServicePurchaseId = model.UserServicePurchaseId;
            ViewBag.LLCIdentifier = Helper.LLCIdentifier();
            ViewBag.FutureFileDateSelectionList = Helper.FutureFileDateSelection();
            ViewBag.LLCManagementStructureList = Helper.LLCManagementStructureList();
            return View(model);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult BusinessFormation(BusinessFormationViewModel model)
        {
            if (model.TypeOfServiceProcess == TypeOfProcess.Individual)
            {
                ModelState.Remove("AgentInformation");
            }
            else
            {
                ModelState.Remove("IndividualFirstLastName");
                ModelState.Remove("IndividualStreetAddress");
                ModelState.Remove("IndividualCity");
                ModelState.Remove("IndividualState");
                ModelState.Remove("IndividualZipPostalCode");
            }
            if (model.LLCIsFutureFileDateSelect == (short)FutureFileDateSelect.No)
            {
                ModelState.Remove("FutureFileDate");
            }
            if (ModelState.IsValid)
            {
                // set process type
                if (!string.IsNullOrEmpty(model.TypeOfServiceProcess))
                {
                    if (model.TypeOfServiceProcess == TypeOfProcess.Individual)
                    {
                        model.LLCTypeOfProcess = (short)ServiceProcess.Individual;
                    }
                    else
                    {
                        model.LLCTypeOfProcess = (short)ServiceProcess.Agent;
                    }
                }
                // convert date to datetime
                if (model.LLCIsFutureFileDateSelect == (short)FutureFileDateSelect.Yes)
                {
                    model.LLCFutureFileDate = USDateConversion(model.FutureFileDate);
                }
                var domainModel = model.ToType<BusinessFormationModel>();
                var response = _userFormService.BusinessFormationFormSubmit(domainModel);
                if (response.Status)
                {
                    return RedirectToAction(nameof(ServiceFormController.ThankYouForSubmit));
                }
            }
            return RedirectToAction("BusinessFormation", "ServiceForm", new { userId = model.UserId, userServicePurchaseId = model.UserServicePurchaseId });
        }



        public IActionResult Corporation(string userId, string userServicePurchaseId)
        {
            // check user service purchase status befor form fill
            var response = _commonService.CheckUserServicePurchaseStatus(UserId, userServicePurchaseId);
            if (response.Status)
            {
                ViewBag.UserId = UserId;
                ViewBag.UserServicePurchaseId = userServicePurchaseId;
                ViewBag.DateFillingSelectionList = Helper.DateFillingSelectionList();
                return View(new CorporationViewModel());
            }
            else
            {
                return RedirectToAction(nameof(ProfileController.Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Corporation(CorporationViewModel model)
        {

            if (model.CorportationTypeOfServiceProcess == TypeOfProcess.Individual)
            {
                ModelState.Remove("AgentInformation");
            }
            else
            {
                ModelState.Remove("IndividualFirstLastName");
                ModelState.Remove("IndividualStreetAddress");
                ModelState.Remove("IndividualCity");
                ModelState.Remove("IndividualState");
                ModelState.Remove("IndividualZipPostalCode");
            }
            if (model.FillingDateSelection == (short)DateFillingSelection.CurrentDate)
            {
                ModelState.Remove("FutureFileDate");
            }

            if (ModelState.IsValid)
            {
                // set process type
                if (!string.IsNullOrEmpty(model.CorportationTypeOfServiceProcess))
                {
                    if (model.CorportationTypeOfServiceProcess == TypeOfProcess.Individual)
                    {
                        model.TypeOfServiceProcess = (short)ServiceProcess.Individual;
                    }
                    else
                    {
                        model.TypeOfServiceProcess = (short)ServiceProcess.Agent;
                    }
                }
                // convert date to datetime
                if (model.FillingDateSelection == (short)DateFillingSelection.FutureDate)
                {
                    model.CorporationFutureFileDate = USDateConversion(model.FutureFileDate);
                }
                var domainModel = model.ToType<CorporationModel>();
                var response = _userFormService.CorporationFormSubmit(domainModel);
                if (response.Status)
                {
                    return RedirectToAction(nameof(ServiceFormController.ThankYouForSubmit));
                }
            }
            return RedirectToAction("Corporation", "ServiceForm", new { userId = model.UserId, userServicePurchaseId = model.UserServicePurchasedId });

        }
        [HttpPost]
        public IActionResult CorporationPreview(CorporationViewModel model)
        {
            ViewBag.UserId = UserId;
            ViewBag.UserServicePurchaseId = model.UserServicePurchasedId;
            ViewBag.DateFillingSelectionList = Helper.DateFillingSelectionList();
            return View(model);
        }

        public IActionResult CopyRightRegistrationApplication(string userId, string userServicePurchaseId)
        {
            // check user service purchase status before form fill
            var response = _commonService.CheckUserServicePurchaseStatus(UserId, userServicePurchaseId);
            if (response.Status)
            {
                ViewBag.UserId = UserId;
                ViewBag.UserServicePurchaseId = userServicePurchaseId;
                ViewBag.NatureOfWorkList = Helper.NatureOfWorkSelectList();
                ViewBag.WorkMadeForHireList = Helper.WorkMadeForHireSelectList();
                ViewBag.RegistrationWorkList = Helper.RegistrationOfWorkSelectList();
                ViewBag.WorkVersionList = Helper.WorkVersionSelectList();
                return View(new CopyRightRegistrationViewModel());
            }
            else
            {
                return RedirectToAction(nameof(ProfileController.Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CopyRightRegistrationApplication(CopyRightRegistrationViewModel model)
        {
            if (string.IsNullOrWhiteSpace(model.CcPhone))
            {
                ModelState.AddModelError("CcPhone", StateCityErrorMessages.PhoneNumberNull);
            }
            else
            {
                model.CcPhone = model.CcPhone.Trim();
            }
            if (ModelState.IsValid)
            {
                // parse dates to the US Date Format
                model.LLCCopyRightAuthorDob = USDateConversion(model.CopyRightAuthorDob);
                model.LLCDateOfPublication = USDateConversion(model.DateOfPublication);
                model.LLCDate = USDateConversion(model.Date);

                // upload file and set file path
                if (model.SubmitOfWorkFile != null)
                {
                    var fileresponse = await _fileUploader.UploadAsync(model.SubmitOfWorkFile, _fileStorageSettings.CopyRightRegistration_WorkSubmit_FileStorage);
                    model.SubmitWorkFilePath = fileresponse.Data.Path + "/" + fileresponse.Data.FileName;
                }

                var domainModel = model.ToType<CopyRightRegistrationModel>();
                var response = await _userFormService.CopyRightRegistrationApplicationSubmit(domainModel);
                if (response.Status)
                {
                    return RedirectToAction(nameof(ServiceFormController.ThankYouForSubmit));
                }
            }
            return RedirectToAction("CopyRightRegistrationApplication", "ServiceForm", new { userId = model.UserId, userServicePurchaseId = model.UserServicePurchasedId });

        }

        [HttpPost]
        public IActionResult CopyRightRegistrationApplicationPreview(CopyRightRegistrationViewModel model)
        {
            ViewBag.UserId = UserId;
            ViewBag.UserServicePurchaseId = model.UserServicePurchasedId;
            ViewBag.NatureOfWorkList = Helper.NatureOfWorkSelectList();
            ViewBag.WorkMadeForHireList = Helper.WorkMadeForHireSelectList();
            ViewBag.RegistrationWorkList = Helper.RegistrationOfWorkSelectList();
            ViewBag.WorkVersionList = Helper.WorkVersionSelectList();
            return View(model);
        }

        public IActionResult TradeMarkRegistration(string userId, string userServicePurchaseId)
        {
            // check user service purchase status befor form fill
            var response = _commonService.CheckUserServicePurchaseStatus(UserId, userServicePurchaseId);
            if (response.Status)
            {
                ViewBag.UserId = UserId;
                ViewBag.UserServicePurchaseId = userServicePurchaseId;
                ViewBag.TradeMarkTypeList = Helper.TradeMarkTypeList();
                ViewBag.OwnerOfTradeMarkList = Helper.OwnerOfTradeMarkList();
                ViewBag.IncludeColorAsMarkList = Helper.IncludeColorAsMarkList();
                ViewBag.FedralApplicationList = Helper.FedralApplicationList();
                return View(new TradeMarkViewModel());
            }
            else
            {
                return RedirectToAction(nameof(ProfileController.Index));
            }
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TradeMarkRegistration(TradeMarkViewModel model)
        {
            if (model.TypeOfTradeMark != (short)TradeMarkTypeEnum.DesignMark)
            {
                // if design mark is not type of trade then remove File upload modelstate
                ModelState.Remove("LogoFile");
            }
            if (string.IsNullOrWhiteSpace(model.TelePhone))
            {
                ModelState.AddModelError("TelePhone", StateCityErrorMessages.PhoneNumberNull);
            }
            else
            {
                model.TelePhone = model.TelePhone.Trim();
            }


            if(model.IsAnyFedralApplications == (short)IsFedralApplication.No)
            {
                ModelState.Remove("FedralApplicationInformation");
            }

            if (ModelState.IsValid)
            {
                // parse date to US Formats
                model.TradeMarkFirstDateAnywhere = USDateConversion(model.FirstDateAnywhere);
                model.TradeMarkFirstDateCommerce = USDateConversion(model.FirstDateCommerce);
                model.TradeMarkEstimatedDate = USDateConversion(model.EstimatedDate);
                model.TradeMarkDate = USDateConversion(model.Date);

                // upload file if logo file available
                if (model.TypeOfTradeMark == (short)TradeMarkTypeEnum.DesignMark)
                {
                    if(model.LogoFile != null)
                    {
                        var fileresponse = await _fileUploader.UploadAsync(model.LogoFile, _fileStorageSettings.TradeMark_UserUpdated_LogoFileStorage);
                        model.DesignMarkLogoFilePath = fileresponse.Data.Path + "/" + fileresponse.Data.FileName;
                    }
                }

                var domainModel = model.ToType<TradeMarkModel>();
                var response = await _userFormService.TradeMarkRegistrationFormSubmit(domainModel);
                if (response.Status)
                {
                    return RedirectToAction(nameof(ServiceFormController.ThankYouForSubmit));
                }
            }
            return RedirectToAction("TradeMarkRegistration", "ServiceForm", new { userId = model.UserId, userServicePurchaseId = model.UserServicePurchasedId });
        }

        [HttpPost]
        public IActionResult TradeMarkRegistrationPreview(TradeMarkViewModel model)
        {
            ViewBag.UserId = UserId;
            ViewBag.UserServicePurchaseId = model.UserServicePurchasedId;
            ViewBag.TradeMarkTypeList = Helper.TradeMarkTypeList();
            ViewBag.OwnerOfTradeMarkList = Helper.OwnerOfTradeMarkList();
            ViewBag.IncludeColorAsMarkList = Helper.IncludeColorAsMarkList();
            ViewBag.FedralApplicationList = Helper.FedralApplicationList();
            return View(model);
        }
        [HttpGet]
        [Route(RoutingHelpers.ThankYouForSubmit)]
        public IActionResult ThankYouForSubmit()
        {
            if (User.Identity.IsAuthenticated)
            {
                return View();
            }
            else
            {
                return RedirectToAction(nameof(AccountController.Login), "Account", new { returnUrl = RoutingHelpers.Index });
            }
        }


        #endregion

        #region || *** Private Method *** ||
        private DateTime? USDateConversion(string date)
        {
            return DateTime.ParseExact(date, "MM/dd/yyyy", CultureInfo.InvariantCulture);
        }

        #endregion

    }
}
