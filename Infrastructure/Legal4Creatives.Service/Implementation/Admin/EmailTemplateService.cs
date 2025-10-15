using Evince.DataTable;
using Evince.Utility;
using Legal4Creatives.Data.Entity;
using Legal4Creatives.Model.Admin;
using Legal4Creatives.Service.Contract.Admin;
using Legal4Creatives.Service.Helper;
using Microsoft.AspNetCore.Http;
using System;
using System.Linq;

namespace Legal4Creatives.Service.Implementation.Admin
{
    public class EmailTemplateService : BaseService, IEmailTemplateService
    {
        #region || *** Private Variables *** ||
        private readonly LCContext _lCContext;

        #endregion


        #region || *** CTOR *** ||
        public EmailTemplateService(LCContext lCContext, IHttpContextAccessor httpContextAccesor) : base(httpContextAccesor)
        {
            _lCContext = lCContext;
        }
        #endregion


        #region || *** Methods *** ||

        /// <summary>
        /// Gets the list.
        /// </summary>
        /// <param name="dtParam">The dt parameter.</param>
        /// <returns></returns>
        public ResponseData<DataTableList<AdminEmailTemplateModel>> GetList(DTParameters dtParam)
        {
            var response = new ResponseData<DataTableList<AdminEmailTemplateModel>>();
            try
            {
                var _data = _lCContext.EmailTemplate.AsQueryable();
                int totalRecordsCount = _data.Count();
                if (dtParam.Columns != null)
                {
                    var sbKey = dtParam.Columns.FirstOrDefault(x => x.Name == nameof(AdminEmailTemplateModel.Key))?.Search?.Value;
                    var sbTitle = dtParam.Columns.FirstOrDefault(x => x.Name == nameof(AdminEmailTemplateModel.Title))?.Search?.Value;
                    var sbSubject = dtParam.Columns.FirstOrDefault(x => x.Name == nameof(AdminEmailTemplateModel.Subject))?.Search?.Value;
                    var sbFromEmail = dtParam.Columns.FirstOrDefault(x => x.Name == nameof(AdminEmailTemplateModel.FromEmail))?.Search?.Value;
                    var sbFromName = dtParam.Columns.FirstOrDefault(x => x.Name == nameof(AdminEmailTemplateModel.FromName))?.Search?.Value;
                    var sbStatus = dtParam.Columns.FirstOrDefault(x => x.Name == nameof(AdminEmailTemplateModel.Status))?.Search?.Value;

                    if (!string.IsNullOrEmpty(sbKey))
                        _data = _data.Where(r => r.Key.Contains(sbKey));
                    if (!string.IsNullOrEmpty(sbTitle))
                        _data = _data.Where(r => r.Title.Contains(sbTitle));
                    if (!string.IsNullOrEmpty(sbSubject))
                        _data = _data.Where(r => r.Subject.Contains(sbSubject));
                    if (!string.IsNullOrEmpty(sbFromEmail))
                        _data = _data.Where(r => r.FromEmail.Contains(sbFromEmail));
                    if (!string.IsNullOrEmpty(sbFromName))
                        _data = _data.Where(r => r.FromName.Contains(sbFromName));

                    if (!string.IsNullOrEmpty(sbStatus))
                    {
                        _data = _data.Where(r => r.Status == Convert.ToInt32(sbStatus));
                    }
                }

                int searchCount = _data.Count();
                var querySelector = _data.Select(x => new AdminEmailTemplateModel
                {
                    Id = new Guid(x.Id),
                    Key = x.Key,
                    Title = x.Title,
                    FromEmail = x.FromEmail,
                    FromName = x.FromName,
                    Subject = x.Subject,
                    Status = x.Status
                });

                querySelector = FieldSortingUtility.EntitySortByDatatableParam(querySelector, dtParam, FieldSortingUtility.EmailTemplateFieldSort);

                var result = querySelector.GetPaged(dtParam.PageIndex == 0 ? 1 : dtParam.PageIndex + 1, dtParam.Length);

                response.Data = new DataTableList<AdminEmailTemplateModel>()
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
        /// Get Email Template by identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns></returns>
        public ResponseData<AdminEmailTemplateModel> GetById(string id)
        {
            var response = new ResponseData<AdminEmailTemplateModel>();
            try
            {
                var _data = _lCContext.EmailTemplate.Where(x => x.Id == id).FirstOrDefault();
                var entity = _data.ToType<AdminEmailTemplateModel>();
                response.Data = entity;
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
        /// Upserts the specified model.
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns></returns>
        public ResponseData<AdminEmailTemplateModel> Upsert(AdminEmailTemplateModel model)
        {
            var response = new ResponseData<AdminEmailTemplateModel>();
            try
            {
                if (!IsExist(model.Key, model.Id.ToString()).Status)
                {
                    SetBaseValue(model, model.Id.ToString());

                    //update
                    if (model.Id != Guid.Empty && !string.IsNullOrEmpty(model.Id.ToString()))
                    {
                        var _oldData = _lCContext.EmailTemplate.Where(x => x.Id == model.Id.ToString()).FirstOrDefault();

                        if (_oldData != null)
                        {
                            _oldData.Key = model.Key;
                            _oldData.Title = model.Title;
                            _oldData.Subject = model.Subject;
                            _oldData.FromEmail = model.FromEmail;
                            _oldData.FromName = model.FromName;
                            _oldData.Body = model.Body;
                            // not let admin to inactive system email templates
                            // _oldData.Status = model.Status;
                            _oldData.UpdatedBy = model.UpdatedBy;
                            _oldData.UpdatedOn = DateTime.UtcNow;
                            _lCContext.Update(_oldData);
                            _lCContext.SaveChanges();
                            response.Data = _oldData.ToType<AdminEmailTemplateModel>();
                        }
                    }
                    else //insert
                    {
                        // Convert model to entity object
                        var entity = model.ToType<EmailTemplate>();
                        entity.Id = Guid.NewGuid().ToString();

                        _lCContext.Add(entity);
                        _lCContext.SaveChanges();

                        response.Data = entity.ToType<AdminEmailTemplateModel>();
                    }
                    response.Status = true;
                    response.Message = Messages.Success;
                }
                else
                {
                    response.Status = false;
                    response.Message = string.Format(Messages.AlreadyExist, model.Key);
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
        /// Get Data by key.
        /// </summary>
        /// <param name="key">email template key</param>
        /// <returns></returns>
        public ResponseData<AdminEmailTemplateModel> GetByKey(string key)
        {
            var response = new ResponseData<AdminEmailTemplateModel>();
            try
            {
                var _data = _lCContext.EmailTemplate.Where(x => x.Key == key && x.Status == (byte)Status.Active).FirstOrDefault();
                var entity = _data.ToType<AdminEmailTemplateModel>();
                response.Data = entity;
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


        #endregion

        #region || ***  Private Methods *** ||

        private ResponseStatus IsExist(string key, string id)
        {
            var response = new ResponseStatus();
            if (!string.IsNullOrEmpty(id) && id != Guid.Empty.ToString())
            {
                response.Status = _lCContext.EmailTemplate.Any(x => x.Key.Equals(key) && x.Id != id && x.Status != Convert.ToByte(Status.Deleted));
                response.Message = response.Status ? Messages.Success : Messages.Error;
            }
            else
            {
                response.Status = _lCContext.EmailTemplate.Any(x => x.Key.Equals(key) && x.Status != Convert.ToByte(Status.Deleted));
                response.Message = response.Status ? Messages.Success : Messages.Error;
            }
            return response;
        }
        #endregion

    }
}
