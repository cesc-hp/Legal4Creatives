using Evince.Utility;
using Legal4Creatives.Data.Entity;
using Legal4Creatives.Model.User;
using Legal4Creatives.Service.Contract.User;
using Legal4Creatives.Service.Helper;
using Microsoft.AspNetCore.Http;
using System;
using System.Threading.Tasks;

namespace Legal4Creatives.Service.Implementation.User
{
    /// <summary>
    /// User Form Service 
    /// Created By:- Pranjal Chaudhari
    /// </summary>
    public class UserFormService : BaseService, IUserFormService
    {
        #region || *** Private Variables *** ||
        private readonly LCContext _lCContext;
        #endregion

        #region || *** CTOR *** ||
        public UserFormService(LCContext lCContext, IHttpContextAccessor httpContextAccesor
            ) : base(httpContextAccesor)
        {
            _lCContext = lCContext;
        }
        #endregion

        #region || *** Methods *** ||

        /// <summary>
        /// Submit user business formation LLC Form
        /// </summary>
        /// <returns></returns>
        public ResponseData<bool> BusinessFormationFormSubmit(BusinessFormationModel model)
        {
            var response = new ResponseData<bool>();
            try
            {
                if (model != null)
                {
                    var businessFormData = new BusinessFormationLlcformSubmitUserDetails()
                    {
                        Id = Guid.NewGuid().ToString(),
                        UserId = model.UserId,
                        UserServicePurchaseId = model.UserServicePurchaseId,
                        Llcname = model.Llcname,
                        Llcidentifier = model.LLCidentifier,
                        IsaStreetAddress = model.IsaStreetAddress,
                        IsaCity = model.IsaCity,
                        IsaState = model.IsaState,
                        IsaZipPostalCode = model.IsaZipPostalCode,
                        ImaStreetAddress = model.ImaStreetAddress,
                        ImaCity = model.ImaCity,
                        ImaState = model.ImaState,
                        ImaZipPostalCode = model.ImaZipPostalCode,
                        TypeOfServiceProcess = model.LLCTypeOfProcess,
                        IndividualFirstLastName = model.IndividualFirstLastName,
                        IndividualStreetAddress = model.IndividualStreetAddress,
                        IndividualCity = model.IndividualCity,
                        IndividualState = model.IndividualState,
                        IndividualZipPostalCode = model.IndividualZipPostalCode,
                        AgentInformation = model.AgentInformation,
                        LlcmanagementStructure = model.LLCmanagementStructure,
                        OrganizerName = model.OrganizerName,
                        OrganizerEmail = model.OrganizerEmail,
                        OrganizerReEnterEmail = model.OrganizerReEnterEmail,
                        IsFutureFileDateSelect = model.LLCIsFutureFileDateSelect,
                        FutureFileDate = model.LLCFutureFileDate,
                        Status = (short)Status.Completed,
                        CreatedBy = model.UserId,
                        UpdatedBy = model.UserId,
                        CreatedOn = DateTime.UtcNow,
                        UpdatedOn = DateTime.UtcNow
                    };
                    _lCContext.BusinessFormationLlcformSubmitUserDetails.Add(businessFormData);
                    _lCContext.SaveChanges();
                    response.Status = true;
                    response.Data = true;
                }
            }
            catch (Exception ex)
            {
                response.Status = false;
                response.Message = ex.Message;
            }
            return response;
        }

        /// <summary>
        /// Submit user corporation form
        /// </summary>
        /// <returns></returns>
        public ResponseData<bool> CorporationFormSubmit(CorporationModel model)
        {
            var response = new ResponseData<bool>();
            try
            {
                if (model != null)
                {
                    var corporationData = new CorporationFormSubmitUserDetails()
                    {
                        Id = Guid.NewGuid().ToString(),
                        UserId = model.UserId,
                        UserServicePurchasedId = model.UserServicePurchasedId,
                        IsCorporationStatementConfirmed = model.IsCorporationStatementConfirmed,
                        CorporationName = model.CorporationName,
                        IsaStreetAddress = model.IsaStreetAddress,
                        IsaCity = model.IsaCity,
                        IsaCountry = model.IsaCountry,
                        ImaStreetAddress = model.ImaStreetAddress,
                        ImaCity = model.ImaCity,
                        ImaCountry = model.ImaCountry,
                        TypeOfServiceProcess = model.TypeOfServiceProcess,
                        IndividualFirstLastName = model.IndividualFirstLastName,
                        IndividualStreetAddress = model.IndividualStreetAddress,
                        IndividualCity = model.IndividualCity,
                        IndividualState = model.IndividualState,
                        IndividualZipPostalCode = model.IndividualZipPostalCode,
                        AgentInformation = model.AgentInformation,
                        TotalNumberOfShares = model.TotalNumberOfShares,
                        FillingDateSelection = model.FillingDateSelection,
                        FutureFileDate = model.CorporationFutureFileDate,
                        Status = (short)Status.Completed,
                        CreatedBy = model.UserId,
                        UpdatedBy = model.UserId,
                        CreatedOn = DateTime.UtcNow,
                        UpdatedOn = DateTime.UtcNow
                    };
                    _lCContext.CorporationFormSubmitUserDetails.Add(corporationData);
                    _lCContext.SaveChanges();
                    response.Status = true;
                    response.Data = true;
                }
            }
            catch (Exception ex)
            {
                response.Status = false;
                response.Message = ex.Message;
            }
            return response;
        }

        /// <summary>
        /// Submit user copy right registration application form
        /// </summary>
        /// <returns></returns>
        public async Task<ResponseData<bool>> CopyRightRegistrationApplicationSubmit(CopyRightRegistrationModel model)
        {
            var response = new ResponseData<bool>();
            try
            {
                var copyRightFormData = new CopyRightRegistrationApplicationSubmitUserDetails()
                {
                    Id = Guid.NewGuid().ToString(),
                    UserId = model.UserId,
                    UserServicePurchasedId = model.UserServicePurchasedId,
                    TitleOfWork = model.TitleOfWork,
                    PreviousOrAlternateTitle = model.PreviousOrAlternateTitle,
                    NatureOfWork = model.NatureOfWork,
                    IsAuthorWorkMadeForHire = model.IsAuthorWorkMadeForHire,
                    CopyRightAuthorDob = model.LLCCopyRightAuthorDob,
                    CopyRightAuthorDod = model.CopyRightAuthorDod,
                    CitizenshipOrDomicile = model.CitizenshipOrDomicile,
                    NatureOfAuthorship = model.NatureOfAuthorship,
                    CreationWorkYear = model.CreationWorkYear,
                    DateOfPublication = model.LLCDateOfPublication,
                    CcAddress = model.CcAddress,
                    CcPhone = model.CcPhone,
                    CcEmail = model.CcEmail,
                    RegistrationOfWork = model.RegistrationOfWork,
                    WorkVersion = model.WorkVersion,
                    AdditionalNotes = model.AdditionalNotes,
                    SubmitWorkFilePath = model.SubmitWorkFilePath,
                    PrintName = model.PrintName,
                    Signature = model.Signature,
                    Date = model.LLCDate,
                    Status = (short)Status.Completed,
                    CreatedBy = model.UserId,
                    UpdatedBy = model.UserId,
                    CreatedOn = DateTime.UtcNow,
                    UpdatedOn = DateTime.UtcNow
                };
                await _lCContext.CopyRightRegistrationApplicationSubmitUserDetails.AddAsync(copyRightFormData);
                await _lCContext.SaveChangesAsync();
                response.Status = true;
                response.Data = true;
            }
            catch (Exception ex)
            {
                response.Message = ex.Message;
                response.Status = false;
            }
            return response;
        }

        /// <summary>
        /// Submit user trade mark registration application form
        /// </summary>
        /// <returns></returns>
        public async Task<ResponseData<bool>> TradeMarkRegistrationFormSubmit(TradeMarkModel model)
        {
            var response = new ResponseData<bool>();
            try
            {
                var tradeMarkData = new TradeMarkFormSubmitUserDetails() 
                {
                    Id = Guid.NewGuid().ToString(),
                    UserId = model.UserId,
                    UserServicePurchasedId = model.UserServicePurchasedId,
                    TypeOfTradeMark = model.TypeOfTradeMark,
                    ContactPersonName = model.ContactPersonName,
                    Address = model.Address,
                    TelePhone = model.TelePhone,
                    Email = model.Email,
                    OwnerOfTheTradeMark = model.OwnerOfTheTradeMark,
                    IndividualSoleProprietor = model.IndividualSoleProprietor,
                    IndividualName = model.IndividualName,
                    IndividualBusinessName = model.IndividualBusinessName,
                    IndividualAddress = model.IndividualAddress,
                    PartnershipName = model.PartnershipName,
                    PartnerShipStateOrganized = model.PartnerShipStateOrganized,
                    PartnershipAddress = model.PartnershipAddress,
                    PartnershipGeneralPartner = model.PartnershipGeneralPartner,
                    GeneralPartnerStateOrganized = model.GeneralPartnerStateOrganized,
                    NameOfPersonAuthorizedToApplication = model.NameOfPersonAuthorizedToApplication,
                    PartnershipTitle = model.PartnershipTitle,
                    CllcCompanyName = model.CllcCompanyName,
                    CllcStateOrganized = model.CllcStateOrganized,
                    CllcAddress = model.CllcAddress,
                    CllcRegisteredAgent = model.CllcRegisteredAgent,
                    CllcPersonName = model.CllcPersonName,
                    CllcTitle = model.CllcTitle,
                    DescribeTheMark = model.DescribeTheMark,
                    DesignMarkLogoFilePath = model.DesignMarkLogoFilePath,
                    IncludeColorAsMark = model.IncludeColorAsMark,
                    FirstDateCommerce = model.TradeMarkFirstDateCommerce,
                    FirstDateAnywhere = model.TradeMarkFirstDateAnywhere,
                    EstimatedDate = model.TradeMarkEstimatedDate,
                    IsAnyFedralApplications = model.IsAnyFedralApplications,
                    FedralApplicationInformation = model.FedralApplicationInformation,
                    PrintName = model.PrintName,
                    Signature = model.Signature,
                    Date = model.TradeMarkDate,
                    Status = (short)Status.Completed,
                    CreatedBy = model.UserId,
                    UpdatedBy = model.UserId,
                    CreatedOn = DateTime.UtcNow,
                    UpdatedOn = DateTime.UtcNow
                };
                await _lCContext.TradeMarkFormSubmitUserDetails.AddAsync(tradeMarkData);
                await _lCContext.SaveChangesAsync();
                response.Status = true;
                response.Data = true;
            }
            catch (Exception ex)
            {
                response.Message = ex.Message;
                response.Status = false;
            }
            return response;
        }
        #endregion
    }
}
