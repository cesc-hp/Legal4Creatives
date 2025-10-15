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
    public class AdminIndustryServce: BaseService, IAdminIndustryService
    {
        #region || *** Private Variables *** ||
        private readonly LCContext _lCContext;
        #endregion

        #region || *** CTOR *** ||
        public AdminIndustryServce(LCContext lCContext, IHttpContextAccessor httpContextAccesor) : base(httpContextAccesor)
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
        public ResponseData<DataTableList<AdminIndustryModel>> GetList(DTParameters dtParam)
        {
            var response = new ResponseData<DataTableList<AdminIndustryModel>>();
            try
            {
                var _data = _lCContext.Industry.AsQueryable();
                int totalRecordsCount = _data.Count();
                if (dtParam.Columns != null)
                {
                    var sbName = dtParam.Columns.FirstOrDefault(x => x.Name == nameof(AdminIndustryModel.IndustryName))?.Search?.Value;
                    var sbStatus = dtParam.Columns.FirstOrDefault(x => x.Name == nameof(AdminIndustryModel.Status))?.Search?.Value;

                    if (!string.IsNullOrEmpty(sbName))
                        _data = _data.Where(r => r.IndustryName.Contains(sbName));

                    if (!string.IsNullOrEmpty(sbStatus))
                    {
                        _data = _data.Where(r => r.Status == Convert.ToInt32(sbStatus));
                    }
                }
                int searchCount = _data.Count();
                var querySelector = _data.Select(x => new AdminIndustryModel
                {
                    Id = x.Id,
                    IndustryName = x.IndustryName,
                    Status = x.Status
                });

                querySelector = FieldSortingUtility.EntitySortByDatatableParam(querySelector, dtParam, FieldSortingUtility.IndustryFieldSort);

                var result = querySelector.GetPaged(dtParam.PageIndex == 0 ? 1 : dtParam.PageIndex + 1, dtParam.Length);

                response.Data = new DataTableList<AdminIndustryModel>()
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
        /// Gets the by identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns></returns>
        public ResponseData<AdminIndustryModel> GetById(string id)
        {
            var response = new ResponseData<AdminIndustryModel>();
            try
            {
                var _data = _lCContext.Industry.Where(x => x.Id == id).FirstOrDefault();
                var entity = _data.ToType<AdminIndustryModel>();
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
        public ResponseData<AdminIndustryModel> Upsert(AdminIndustryModel model)
        {
            var response = new ResponseData<AdminIndustryModel>();
            try
            {
                if (!IsExist(model.IndustryName, model.Id).Status)
                {
                    if(!IsDisplayOrderExist(model.DisplayOrder, model.Id?.ToString()).Status)
                    {
                        SetBaseValue(model, model.Id);

                        //update
                        if (!string.IsNullOrEmpty(model.Id))
                        {
                            var oldData = _lCContext.Industry.Where(x => x.Id == model.Id).FirstOrDefault();

                            if (oldData != null)
                            {
                                oldData.IndustryName = model.IndustryName;
                                oldData.Status = (short)Status.Active;
                                oldData.DisplayOrder = model.DisplayOrder;
                                oldData.UpdatedBy = model.UpdatedBy;
                                oldData.UpdatedOn = DateTime.UtcNow;
                                _lCContext.Industry.Update(oldData);
                                _lCContext.SaveChanges();
                                response.Data = oldData.ToType<AdminIndustryModel>();
                            }
                        }
                        else //insert
                        {
                            // Convert model to entity object
                            var entity = model.ToType<Industry>();
                            entity.Id = Guid.NewGuid().ToString();
                            entity.Status = (short)Status.InActive;
                            _lCContext.Add(entity);
                            _lCContext.SaveChanges();

                            response.Data = entity.ToType<AdminIndustryModel>();
                        }
                        response.Status = true;
                        response.Message = Messages.Success;
                    }
                    else
                    {
                        response.Status = false;
                        response.Message = string.Format(Messages.AlreadyExist, "Display Order " + model.DisplayOrder);
                    }

                }
                else
                {
                    response.Status = false;
                    response.Message = string.Format(Messages.AlreadyExist, model.IndustryName);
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
        /// Get display order
        /// </summary>       
        /// <returns></returns>

        public ResponseData<int> GetLastDisplayOrder()
        {
            var response = new ResponseData<int>();
            try
            {

                var maxFaqObject = _lCContext.Industry.Where(x => x.Status != (sbyte)Status.Deleted).ToList().OrderByDescending(item => item.DisplayOrder).First();
                if (maxFaqObject != null)
                {
                    response.Data = Convert.ToInt32(maxFaqObject.DisplayOrder) + 1;
                }
                else
                {
                    response.Data = 0;
                }
                response.Status = true;
                return response;
            }
            catch (Exception)
            {
                response.Status = false;
                response.Data = 0;
                return response;
            }
        }

        #endregion

        #region || ***  Private Methods  *** ||

        private ResponseStatus IsExist(string industryName, string id)
        {
            var response = new ResponseStatus();

            if (!string.IsNullOrEmpty(id))
            {
                response.Status = _lCContext.Industry.Any(x => x.IndustryName.Equals(industryName) && x.Id != id && x.Status != Convert.ToByte(Status.Deleted));
                response.Message = response.Status ? Messages.Success : Messages.Error;
            }
            else
            {
                response.Status = _lCContext.Industry.Any(x => x.IndustryName.Equals(industryName) && x.Status != Convert.ToByte(Status.Deleted));
                response.Message = response.Status ? Messages.Success : Messages.Error;
            }
            return response;
        }

        /// <summary>
        /// Determines whether [is Display ordre exist] [the specifed faq].
        /// </summary>
        /// <returns></returns>
        private ResponseStatus IsDisplayOrderExist(int displayOrder, string faqId)
        {
            var response = new ResponseStatus();
            try
            {
                if (!string.IsNullOrEmpty(faqId) && faqId != Guid.Empty.ToString())
                {
                    response.Status = _lCContext.Industry.Any(x => x.DisplayOrder.Equals(displayOrder) && x.Id != faqId && x.Status != Convert.ToByte(Status.Deleted));
                    response.Message = response.Status ? Messages.Success : Messages.Error;
                }
                else
                {
                    response.Status = _lCContext.Industry.Any(x => x.DisplayOrder.Equals(displayOrder) && x.Status != Convert.ToByte(Status.Deleted));
                    response.Message = response.Status ? Messages.Success : Messages.Error;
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
