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

    public class CmsService : BaseService, ICmsService
    {
        #region || *** Private Variables *** ||
        private readonly LCContext _lCContext;

        #endregion

        #region || *** CTOR *** ||
        public CmsService(LCContext lCContext, IHttpContextAccessor httpContextAccesor): base(httpContextAccesor)
        {
            _lCContext = lCContext;
        }
        #endregion


        #region || *** Methods *** ||

        /// <summary>
        /// Gets the CMS list.
        /// </summary>
        /// <param name="dtParam">The dt parameter.</param>
        /// <returns></returns>
        public ResponseData<DataTableList<AdminCmsModel>> GetList(DTParameters dtParam)
        {
            var response = new ResponseData<DataTableList<AdminCmsModel>>();
            try
            {
                var _data = _lCContext.Cms.AsQueryable();
                int totalRecordsCount = _data.Count();
                if (dtParam.Columns != null)
                {
                    var sbKey = dtParam.Columns.FirstOrDefault(x => x.Name == nameof(AdminCmsModel.Key))?.Search?.Value;
                    var sbTitle = dtParam.Columns.FirstOrDefault(x => x.Name == nameof(AdminCmsModel.Title))?.Search?.Value;
                    var sbMetaKeyword = dtParam.Columns.FirstOrDefault(x => x.Name == nameof(AdminCmsModel.MetaKeyword))?.Search?.Value;
                    var sbMetaDescription = dtParam.Columns.FirstOrDefault(x => x.Name == nameof(AdminCmsModel.MetaDescription))?.Search?.Value;
                    var sbStatus = dtParam.Columns.FirstOrDefault(x => x.Name == nameof(AdminCmsModel.Status))?.Search?.Value;

                    if (!string.IsNullOrEmpty(sbKey))
                        _data = _data.Where(r => r.Key.Contains(sbKey));
                    if (!string.IsNullOrEmpty(sbTitle))
                        _data = _data.Where(r => r.Title.Contains(sbTitle));
                    if (!string.IsNullOrEmpty(sbMetaKeyword))
                        _data = _data.Where(r => r.MetaKeyword.Contains(sbMetaKeyword));
                    if (!string.IsNullOrEmpty(sbMetaDescription))
                        _data = _data.Where(r => r.MetaDescription.Contains(sbMetaDescription));

                    if (!string.IsNullOrEmpty(sbStatus))
                    {
                        _data = _data.Where(r => r.Status == Convert.ToInt32(sbStatus));
                    }
                }

                int searchCount = _data.Count();
                var querySelector = _data.Select(x => new AdminCmsModel
                {
                    Id = new Guid(x.Id),
                    Key = x.Key,
                    Title = x.Title,
                    MetaKeyword = x.MetaKeyword,
                    Status = x.Status
                });

                querySelector = FieldSortingUtility.EntitySortByDatatableParam(querySelector, dtParam, FieldSortingUtility.CmsFieldSort);

                var result = querySelector.GetPaged(dtParam.PageIndex == 0 ? 1 : dtParam.PageIndex + 1, dtParam.Length);

                response.Data = new DataTableList<AdminCmsModel>()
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
        /// Gets the CMS Details by ID.
        /// </summary>
        /// <returns>CMS Data</returns>

        public ResponseData<AdminCmsModel> GetById(string id)
        {
            var response = new ResponseData<AdminCmsModel>();
            try
            {
                var _data = _lCContext.Cms.Where(x => x.Id == id).FirstOrDefault();
                var entity = _data.ToType<AdminCmsModel>();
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
        public ResponseData<AdminCmsModel> Upsert(AdminCmsModel model)
        {
            var response = new ResponseData<AdminCmsModel>();
            try
            {
                if (!IsExist(model.Key, model.Id.ToString()).Status)
                {
                    SetBaseValue(model, model.Id.ToString());

                    //update
                    if (model.Id != Guid.Empty && !string.IsNullOrEmpty(model.Id.ToString()))
                    {
                        var oldData = _lCContext.Cms.Where(x => x.Id == model.Id.ToString()).FirstOrDefault();

                        if (oldData != null)
                        {
                            oldData.Key = model.Key;
                            oldData.Title = model.Title;
                            oldData.MetaKeyword = model.MetaKeyword;
                            oldData.MetaDescription = model.MetaDescription;
                            oldData.Content = model.Content;
                            // no status update as we can let admin to stop system CMS's
                            //oldData.Status = model.Status;
                            oldData.UpdatedBy = model.UpdatedBy;
                            oldData.UpdatedOn = DateTime.UtcNow;
                            _lCContext.Cms.Update(oldData);
                            _lCContext.SaveChanges();

                            response.Data = oldData.ToType<AdminCmsModel>();
                        }
                    }
                    else //insert
                    {
                        // Convert model to entity object
                        var entity = model.ToType<Cms>();
                        entity.Id = Guid.NewGuid().ToString();
                         _lCContext.Add(entity);
                        _lCContext.SaveChanges();

                        response.Data = entity.ToType<AdminCmsModel>();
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


        #endregion

        #region || ***  Private Methods  *** ||

        private ResponseStatus IsExist(string key, string id)
        {
            var response = new ResponseStatus();

            if (!string.IsNullOrEmpty(id) && id != Guid.Empty.ToString())
            {
                response.Status = _lCContext.Cms.Any(x => x.Key.Equals(key) && x.Id != id && x.Status != Convert.ToByte(Status.Deleted));
                response.Message = response.Status ? Messages.Success : Messages.Error;
            }
            else
            {
                response.Status = _lCContext.Cms.Any(x => x.Key.Equals(key) && x.Status != Convert.ToByte(Status.Deleted));
                response.Message = response.Status ? Messages.Success : Messages.Error;
            }
            return response;
        }
        #endregion

    }
}
