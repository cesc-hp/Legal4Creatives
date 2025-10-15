using Evince.DataTable;
using Evince.Utility;
using Legal4Creatives.Data.Entity;
using Legal4Creatives.Model.Admin;
using Legal4Creatives.Service.Contract.Admin;
using Legal4Creatives.Service.Helper;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Legal4Creatives.Service.Implementation.Admin
{
    public class UserFormTemplateDetailService : BaseService, IUserFormTemplateDetailService
    {
        #region || *** Private Variables *** ||
        private readonly LCContext _lCContext;
        #endregion

        #region || *** CTOR *** ||
        public UserFormTemplateDetailService(LCContext lCContext, IHttpContextAccessor httpContextAccesor) : base(httpContextAccesor)
        {
            _lCContext = lCContext;
        }
        #endregion

        #region || *** Methods *** ||
        /// <summary>
        /// Gets the template purchase service list.
        /// </summary>
        /// <param name="dtParam">The dt parameter.</param>
        /// <returns></returns>
        public ResponseData<DataTableList<UserTemplatePurchaseDataModel>> GetList(DTParameters dtParam)
        {
            var response = new ResponseData<DataTableList<UserTemplatePurchaseDataModel>>();
            try
            {
                var _data = _lCContext.UserServicePurchaseDetails.Include(x => x.Service).Include(x => x.User)
                    .Where(x => x.Service.IsTemplateBasedService == (short)IsTemplateBasedService.True).AsQueryable();
                int totalRecordsCount = _data.Count();

                if (dtParam.Columns != null)
                {
                    var sbEmail = dtParam.Columns.FirstOrDefault(x => x.Name == nameof(UserTemplatePurchaseDataModel.UserEmail))?.Search?.Value;
                    var sbFirstName = dtParam.Columns.FirstOrDefault(x => x.Name == nameof(UserTemplatePurchaseDataModel.FirstName))?.Search?.Value;
                    var sbLastName = dtParam.Columns.FirstOrDefault(x => x.Name == nameof(UserTemplatePurchaseDataModel.LastName))?.Search?.Value;
                    var sbServiceName = dtParam.Columns.FirstOrDefault(x => x.Name == nameof(UserTemplatePurchaseDataModel.ServiceName))?.Search?.Value;

                    if (!string.IsNullOrEmpty(sbEmail))
                        _data = _data.Where(r => r.User.Email.Contains(sbEmail));
                    if (!string.IsNullOrEmpty(sbFirstName))
                        _data = _data.Where(r => r.User.FirstName.Contains(sbFirstName));
                    if (!string.IsNullOrEmpty(sbLastName))
                        _data = _data.Where(r => r.User.LastName.Contains(sbLastName));
                    if (!string.IsNullOrEmpty(sbServiceName))
                        _data = _data.Where(r => r.Service.ServiceName.Contains(sbServiceName));

                }

                int searchCount = _data.Count();
                var querySelector = _data.Select(x => new UserTemplatePurchaseDataModel
                {
                    UserEmail = x.User.Email,
                    FirstName = x.User.FirstName,
                    LastName = x.User.LastName,
                    ServiceName = x.Service.ServiceName
                });

                querySelector = FieldSortingUtility.EntitySortByDatatableParam(querySelector, dtParam, FieldSortingUtility.UserTemplateDataFieldSort);

                var result = querySelector.GetPaged(dtParam.PageIndex == 0 ? 1 : dtParam.PageIndex + 1, dtParam.Length);

                response.Data = new DataTableList<UserTemplatePurchaseDataModel>()
                {
                    draw = dtParam.Draw,
                    recordsFiltered = result.RowCount,
                    recordsTotal = result.RowCount,
                    data = result.Results.AsEnumerable()
                };
                response.Status = true;
                response.Message = Messages.Success;
            }
            catch (Exception ex)
            {
                response.Status = false;
                response.Message = ex.Message;
            }
            return response;
        }


        /// <summary>
        /// Gets the form purchase service list.
        /// </summary>
        /// <param name="dtParam">The dt parameter.</param>
        /// <returns></returns>
        public ResponseData<DataTableList<UserFormPurchaseDataListModel>> GetFormPurchaseList(DTParameters dtParam)
        {
            var response = new ResponseData<DataTableList<UserFormPurchaseDataListModel>>();
            try
            {
                var _data = _lCContext.UserServicePurchaseDetails.Include(x => x.Service).Include(x => x.User)
                  .Where(x => x.Service.IsFormBasedService == (short)IsFormBasedService.True).AsQueryable();
                int totalRecordsCount = _data.Count();

                if (dtParam.Columns != null)
                {
                    var sbEmail = dtParam.Columns.FirstOrDefault(x => x.Name == nameof(UserFormPurchaseDataListModel.UserEmail))?.Search?.Value;
                    var sbFirstName = dtParam.Columns.FirstOrDefault(x => x.Name == nameof(UserFormPurchaseDataListModel.FirstName))?.Search?.Value;
                    var sbLastName = dtParam.Columns.FirstOrDefault(x => x.Name == nameof(UserFormPurchaseDataListModel.LastName))?.Search?.Value;
                    var sbServiceName = dtParam.Columns.FirstOrDefault(x => x.Name == nameof(UserFormPurchaseDataListModel.ServiceName))?.Search?.Value;

                    if (!string.IsNullOrEmpty(sbEmail))
                        _data = _data.Where(r => r.User.Email.Contains(sbEmail));
                    if (!string.IsNullOrEmpty(sbFirstName))
                        _data = _data.Where(r => r.User.FirstName.Contains(sbFirstName));
                    if (!string.IsNullOrEmpty(sbLastName))
                        _data = _data.Where(r => r.User.LastName.Contains(sbLastName));
                    if (!string.IsNullOrEmpty(sbServiceName))
                        _data = _data.Where(r => r.Service.ServiceName.Contains(sbServiceName));

                }

                int searchCount = _data.Count();
                var querySelector = _data.Select(x => new UserFormPurchaseDataListModel
                {
                    UserId = x.User.Id,
                    UserServicePurchaseId = x.Id,
                    UserEmail = x.User.Email,
                    FirstName = x.User.FirstName,
                    LastName = x.User.LastName,
                    ServiceName = x.Service.ServiceName,
                    FormMethodName = x.Service.FormMethodName
                });



                querySelector = FieldSortingUtility.EntitySortByDatatableParam(querySelector, dtParam, FieldSortingUtility.UserFormDataFieldSort);

                var result = querySelector.GetPaged(dtParam.PageIndex == 0 ? 1 : dtParam.PageIndex + 1, dtParam.Length);

                response.Data = new DataTableList<UserFormPurchaseDataListModel>()
                {
                    draw = dtParam.Draw,
                    recordsFiltered = result.RowCount,
                    recordsTotal = result.RowCount,
                    data = result.Results.AsEnumerable()
                };

                // set detail url
                foreach (var item in response.Data.data)
                {
                    if (item.FormMethodName == FormServiceMethodNames.BusinessFormation)
                    {
                        item.ServiceDetailURL = "userFormDetail/UserBusinessFormationList?userId=" + item.UserId + "&userServicePurchaseId=" + item.UserServicePurchaseId;
                    }
                    else if (item.FormMethodName == FormServiceMethodNames.Corporation)
                    {
                        item.ServiceDetailURL = "userFormDetail/UserCorporationList?userId=" + item.UserId + "&userServicePurchaseId=" + item.UserServicePurchaseId;
                    }
                    else if (item.FormMethodName == FormServiceMethodNames.TradeMarkRegistration)
                    {
                        item.ServiceDetailURL = "userFormDetail/UserTradeMarkList?userId=" + item.UserId + "&userServicePurchaseId=" + item.UserServicePurchaseId;
                    }
                    else if (item.FormMethodName == FormServiceMethodNames.CopyRightRegistrationApplication)
                    {
                        item.ServiceDetailURL = "userFormDetail/UserCopyRightList?userId=" + item.UserId + "&userServicePurchaseId=" + item.UserServicePurchaseId;
                    }
                }

                response.Status = true;
                response.Message = Messages.Success;
            }
            catch (Exception ex)
            {
                response.Status = false;
                response.Message = ex.Message;
            }
            return response;
        }


        public ResponseData<List<FormApplicationDataListModel>> GetBusinessFormationList(string userId, string userServicePurchaseId)
        {
            var response = new ResponseData<List<FormApplicationDataListModel>>();
            try
            {
                var businessDataList = new List<FormApplicationDataListModel>();
                var businessData = _lCContext.BusinessFormationLlcformSubmitUserDetails.Include(x => x.User).Include(x => x.UserServicePurchase).ThenInclude(x => x.Service)
                    .Where(x => x.UserId == userId && x.UserServicePurchaseId == userServicePurchaseId).ToList();
                foreach (var item in businessData)
                {
                    var businessDataItem = new FormApplicationDataListModel();
                    businessDataItem.Id = item.Id;
                    businessDataItem.UserId = item.UserId;
                    businessDataItem.UserServicePurchaseId = item.UserServicePurchaseId;
                    businessDataItem.UserEmail = item.User.Email;
                    businessDataItem.ServiceName = item.UserServicePurchase.Service.ServiceName;
                    businessDataItem.ApplicationStatus = "Submitted";
                    businessDataItem.SubmittedOn = item.CreatedOn?.ToString("MMMM dd, yyyy");

                    businessDataList.Add(businessDataItem);
                }

                if (businessData.Count > 0)
                {
                    response.Data = businessDataList;
                    response.Status = true;
                }
                else
                {
                    response.Status = false;
                }
            }
            catch (Exception ex)
            {
                response.Status = false;
                response.Message = ex.Message;
            }
            return response;
        }


        public ResponseData<List<FormApplicationDataListModel>> GetUserCorporationList(string userId, string userServicePurchaseId)
        {
            var response = new ResponseData<List<FormApplicationDataListModel>>();
            try
            {
                var formDataList = new List<FormApplicationDataListModel>();
                var formData = _lCContext.CorporationFormSubmitUserDetails.Include(x => x.User).Include(x => x.UserServicePurchased).ThenInclude(x => x.Service)
                    .Where(x => x.UserId == userId && x.UserServicePurchasedId == userServicePurchaseId).ToList();
                foreach (var item in formData)
                {
                    var FormDataItem = new FormApplicationDataListModel();
                    FormDataItem.Id = item.Id;
                    FormDataItem.UserId = item.UserId;
                    FormDataItem.UserServicePurchaseId = item.UserServicePurchasedId;
                    FormDataItem.UserEmail = item.User.Email;
                    FormDataItem.ServiceName = item.UserServicePurchased.Service.ServiceName;
                    FormDataItem.ApplicationStatus = "Submitted";
                    FormDataItem.SubmittedOn = item.CreatedOn?.ToString("MMMM dd, yyyy");

                    formDataList.Add(FormDataItem);
                }

                if (formData.Count > 0)
                {
                    response.Data = formDataList;
                    response.Status = true;
                }
                else
                {
                    response.Status = false;
                }
            }
            catch (Exception ex)
            {
                response.Status = false;
                response.Message = ex.Message;
            }
            return response;
        }

        public ResponseData<List<FormApplicationDataListModel>> GetUserCopyRegistrationList(string userId, string userServicePurchaseId)
        {
            var response = new ResponseData<List<FormApplicationDataListModel>>();
            try
            {
                var formDataList = new List<FormApplicationDataListModel>();
                var formData = _lCContext.CopyRightRegistrationApplicationSubmitUserDetails.Include(x => x.User).Include(x => x.UserServicePurchased).ThenInclude(x => x.Service)
                    .Where(x => x.UserId == userId && x.UserServicePurchasedId == userServicePurchaseId).ToList();
                foreach (var item in formData)
                {
                    var FormDataItem = new FormApplicationDataListModel();
                    FormDataItem.Id = item.Id;
                    FormDataItem.UserId = item.UserId;
                    FormDataItem.UserServicePurchaseId = item.UserServicePurchasedId;
                    FormDataItem.UserEmail = item.User.Email;
                    FormDataItem.ServiceName = item.UserServicePurchased.Service.ServiceName;
                    FormDataItem.ApplicationStatus = "Submitted";
                    FormDataItem.SubmittedOn = item.CreatedOn?.ToString("MMMM dd, yyyy");

                    formDataList.Add(FormDataItem);
                }

                if (formData.Count > 0)
                {
                    response.Data = formDataList;
                    response.Status = true;
                }
                else
                {
                    response.Status = false;
                }
            }
            catch (Exception ex)
            {
                response.Status = false;
                response.Message = ex.Message;
            }
            return response;
        }

        public ResponseData<List<FormApplicationDataListModel>> GetUserTradeMarkList(string userId, string userServicePurchaseId)
        {
            var response = new ResponseData<List<FormApplicationDataListModel>>();
            try
            {
                var formDataList = new List<FormApplicationDataListModel>();
                var formData = _lCContext.TradeMarkFormSubmitUserDetails.Include(x => x.User).Include(x => x.UserServicePurchased).ThenInclude(x => x.Service)
                    .Where(x => x.UserId == userId && x.UserServicePurchasedId == userServicePurchaseId).ToList();
                foreach (var item in formData)
                {
                    var FormDataItem = new FormApplicationDataListModel();
                    FormDataItem.Id = item.Id;
                    FormDataItem.UserId = item.UserId;
                    FormDataItem.UserServicePurchaseId = item.UserServicePurchasedId;
                    FormDataItem.UserEmail = item.User.Email;
                    FormDataItem.ServiceName = item.UserServicePurchased.Service.ServiceName;
                    FormDataItem.ApplicationStatus = "Submitted";
                    FormDataItem.SubmittedOn = item.CreatedOn?.ToString("MMMM dd, yyyy");

                    formDataList.Add(FormDataItem);
                }

                if (formData.Count > 0)
                {
                    response.Data = formDataList;
                    response.Status = true;
                }
                else
                {
                    response.Status = false;
                }
            }
            catch (Exception ex)
            {
                response.Status = false;
                response.Message = ex.Message;
            }
            return response;
        }



        public ResponseData<AdminUserBusinessFormationDataModel> GetBusinessFormationUserDetail(string id)
        {
            var response = new ResponseData<AdminUserBusinessFormationDataModel>();
            try
            {
                var entityData = _lCContext.BusinessFormationLlcformSubmitUserDetails.Where(x => x.Id == id).FirstOrDefault();
                if (entityData != null)
                {
                    response.Data = entityData.ToType<AdminUserBusinessFormationDataModel>();
                    response.Status = true;
                    response.Message = "Data Success";
                }
                else
                {
                    response.Status = false;
                }
            }
            catch (Exception ex)
            {
                response.Status = false;
                response.Message = ex.Message;
            }
            return response;
        }

        public ResponseData<CorporationFormationDetailModel> GetCorporationFormationUserDetail(string id)
        {
            var response = new ResponseData<CorporationFormationDetailModel>();
            try
            {
                var entityData = _lCContext.CorporationFormSubmitUserDetails.Where(x => x.Id == id).FirstOrDefault();
                if (entityData != null)
                {
                    response.Data = entityData.ToType<CorporationFormationDetailModel>();
                    response.Status = true;
                    response.Message = "Data Success";
                }
                else
                {
                    response.Status = false;
                }
            }
            catch (Exception ex)
            {
                response.Status = false;
                response.Message = ex.Message;
            }
            return response;
        }

        public ResponseData<CopyRightRegistrationDetailModel> GetCopyRightRegisterUserDetail(string id)
        {
            var response = new ResponseData<CopyRightRegistrationDetailModel>();
            try
            {
                var entityData = _lCContext.CopyRightRegistrationApplicationSubmitUserDetails.Where(x => x.Id == id).FirstOrDefault();
                if (entityData != null)
                {
                    response.Data = entityData.ToType<CopyRightRegistrationDetailModel>();
                    response.Status = true;
                    response.Message = "Data Success";
                }
                else
                {
                    response.Status = false;
                }
            }
            catch (Exception ex)
            {
                response.Status = false;
                response.Message = ex.Message;
            }
            return response;
        }

        public ResponseData<TradeMarkDetailModel> GetTradeMarkDetail(string id)
        {
            var response = new ResponseData<TradeMarkDetailModel>();
            try
            {
                var entityData = _lCContext.TradeMarkFormSubmitUserDetails.Where(x => x.Id == id).FirstOrDefault();
                if (entityData != null)
                {
                    response.Data = entityData.ToType<TradeMarkDetailModel>();
                    response.Status = true;
                    response.Message = "Data Success";
                }
                else
                {
                    response.Status = false;
                }
            }
            catch (Exception ex)
            {
                response.Status = false;
                response.Message = ex.Message;
            }
            return response;
        }
        #endregion
    }
}
