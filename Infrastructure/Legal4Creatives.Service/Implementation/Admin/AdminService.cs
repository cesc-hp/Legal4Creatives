using Evince.DataTable;
using Evince.Utility;
using Legal4Creatives.Data.Entity;
using Legal4Creatives.Model.Admin;
using Legal4Creatives.Service.Contract.Admin;
using Legal4Creatives.Service.Helper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Legal4Creatives.Service.Implementation.Admin
{
    public class AdminService : BaseService, IAdminService
    {
        #region || *** Private Variables *** ||
        private readonly LCContext _lCContext;
        #endregion

        #region || *** CTOR *** ||
        public AdminService(LCContext lCContext, IHttpContextAccessor httpContextAccesor) : base(httpContextAccesor)
        {
            _lCContext = lCContext;
        }
        #endregion

        #region || *** Methods *** ||

        /// <summary>
        /// Gets the service list.
        /// </summary>
        /// <param name="dtParam">The dt parameter.</param>
        /// <returns></returns>
        public ResponseData<DataTableList<AdminServiceModel>> GetList(DTParameters dtParam)
        { 
            var response = new ResponseData<DataTableList<AdminServiceModel>>();
            try
            {
                var _data = _lCContext.Services.AsQueryable();
                int totalRecordsCount = _data.Count();
                if (dtParam.Columns != null)
                {
                    var sbName = dtParam.Columns.FirstOrDefault(x => x.Name == nameof(AdminServiceModel.ServiceName))?.Search?.Value;
                    var sbPrice = dtParam.Columns.FirstOrDefault(x => x.Name == nameof(AdminServiceModel.Price))?.Search?.Value;
                    var sbStatus = dtParam.Columns.FirstOrDefault(x => x.Name == nameof(AdminServiceModel.Status))?.Search?.Value;

                    if (!string.IsNullOrEmpty(sbName))
                        _data = _data.Where(r => r.ServiceName.Contains(sbName));
                    if (!string.IsNullOrEmpty(sbPrice))
                        _data = _data.Where(r => r.Price == Convert.ToInt32(sbPrice));

                    if (!string.IsNullOrEmpty(sbStatus))
                    {
                        _data = _data.Where(r => r.Status == Convert.ToInt32(sbStatus));
                    }
                }
                int searchCount = _data.Count();
                var querySelector = _data.Select(x => new AdminServiceModel
                {
                    Id = x.Id,
                    ServiceName = x.ServiceName,
                    Price = x.Price,
                    Status = x.Status
                });
                querySelector = FieldSortingUtility.EntitySortByDatatableParam(querySelector, dtParam, FieldSortingUtility.ServiceFieldSort);

                var result = querySelector.GetPaged(dtParam.PageIndex == 0 ? 1 : dtParam.PageIndex + 1, dtParam.Length);

                response.Data = new DataTableList<AdminServiceModel>()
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

        public List<SelectListItem> GetIndustriesList()
        {
            var data = _lCContext.Industry.ToList();
            var list = data.Select(x => new SelectListItem()
            {
                Text = x.IndustryName,
                Value = x.Id
            }).ToList();
            return list;
        }


        /// <summary>
        /// Upserts the specified model.
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns></returns>
        public ResponseData<AdminServiceModel> Upsert(AdminServiceModel model)
        {
            var response = new ResponseData<AdminServiceModel>();
            try
            {
                if (!IsExist(model.ServiceName, model.Id).Status)
                {
                    SetBaseValue(model, model.Id);

                    //update
                    if (!string.IsNullOrEmpty(model.Id))
                    {
                        var oldData = _lCContext.Services.Where(x => x.Id == model.Id).FirstOrDefault();

                        if (oldData != null)
                        {
                            oldData.ServiceName = model.ServiceName;
                            oldData.Price = model.Price;
                            oldData.ServiceDescription = model.ServiceDescription;
                            oldData.IndustryId = model.IndustryId;
                            oldData.Status = (short)Status.Active;
                            oldData.UpdatedBy = model.UpdatedBy;
                            oldData.UpdatedOn = DateTime.UtcNow;
                            _lCContext.Services.Update(oldData);
                            _lCContext.SaveChanges();
                            response.Data = oldData.ToType<AdminServiceModel>();
                        }
                    }
                    else //insert
                    {
                        // Convert model to entity object
                        var entity = model.ToType<Services>();
                        entity.Id = Guid.NewGuid().ToString();
                        // setting status and other service to inactive and false as it require development integration not done from admin side
                        entity.Status = (short)Status.InActive;
                        entity.IsFormBasedService = (short)IsFormBasedService.False;
                        entity.IsTemplateBasedService = (short)IsTemplateBasedService.False;
                        _lCContext.Add(entity);
                        _lCContext.SaveChanges();

                        response.Data = entity.ToType<AdminServiceModel>();
                    }
                    response.Status = true;
                    response.Message = Messages.Success;
                }
                else
                {
                    response.Status = false;
                    response.Message = string.Format(Messages.AlreadyExist, model.ServiceName);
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
        /// Gets the by identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns></returns>
        public ResponseData<AdminServiceModel> GetById(string id)
        {
            var response = new ResponseData<AdminServiceModel>();
            try
            {
                var _data = _lCContext.Services.Include(x => x.Industry).Where(x => x.Id == id).FirstOrDefault();
                var entity = _data.ToType<AdminServiceModel>();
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

        #region || ***  Private Methods  *** ||

        private ResponseStatus IsExist(string serviceName, string id)
        {
            var response = new ResponseStatus();

            if (!string.IsNullOrEmpty(id))
            {
                response.Status = _lCContext.Services.Any(x => x.ServiceName.Equals(serviceName) && x.Id != id && x.Status != Convert.ToByte(Status.Deleted));
                response.Message = response.Status ? Messages.Success : Messages.Error;
            }
            else
            {
                response.Status = _lCContext.Services.Any(x => x.ServiceName.Equals(serviceName) && x.Status != Convert.ToByte(Status.Deleted));
                response.Message = response.Status ? Messages.Success : Messages.Error;
            }
            return response;
        }
        #endregion
    }
}
