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
    public class NewsLetterService : BaseService, INewsLetterService
    {
        #region || *** Private Variables *** ||
        private readonly LCContext _lCContext;
        #endregion

        #region || *** CTOR *** ||
        public NewsLetterService(LCContext lCContext, IHttpContextAccessor httpContextAccesor) : base(httpContextAccesor)
        {
            _lCContext = lCContext;
        }
        #endregion

        #region || *** Methods *** ||
        /// <summary>
        /// Gets the faq list.
        /// </summary>
        /// <param name="dtParam">The dt parameter.</param>
        /// <returns></returns>
        public ResponseData<DataTableList<AdminNewsLetterModel>> GetList(DTParameters dtParam)
        {
            var response = new ResponseData<DataTableList<AdminNewsLetterModel>>();
            try
            {
                var newLetterData = _lCContext.NewsLetter.Where(x => x.Status != (sbyte)Status.InActive).AsQueryable();
                int totalRecordsCount = newLetterData.Count();
                if (dtParam.Columns != null)
                {
                    var sbEmailKey = dtParam.Columns.FirstOrDefault(x => x.Name == nameof(AdminNewsLetterModel.Email))?.Search?.Value;
                    var sbStatus = dtParam.Columns.FirstOrDefault(x => x.Name == nameof(AdminNewsLetterModel.Status))?.Search?.Value;

                    if (!string.IsNullOrEmpty(sbEmailKey))
                    {
                        newLetterData = newLetterData.Where(r => r.Email.Contains(sbEmailKey.Trim()));
                    }

                    if (!string.IsNullOrEmpty(sbStatus))
                    {
                        newLetterData = newLetterData.Where(r => r.Status == Convert.ToInt32(sbStatus));
                    }
                }
                int searchCount = newLetterData.Count();
                var querySelector = newLetterData.Select(x => new AdminNewsLetterModel
                {
                    Email = x.Email,
                    Status = x.Status
                });
                querySelector = FieldSortingUtility.EntitySortByDatatableParam(querySelector, dtParam, FieldSortingUtility.NewsLetterFieldSort);
                var result = new PagedResult<AdminNewsLetterModel>();
                if (dtParam.Length != -1)
                {
                    result = querySelector.GetPaged(dtParam.PageIndex == 0 ? 1 : dtParam.PageIndex + 1, dtParam.Length);
                }
                else
                {
                    result = new PagedResult<AdminNewsLetterModel>() { Results = querySelector.ToList() };
                }

                response.Data = new DataTableList<AdminNewsLetterModel>()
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


        #endregion

    }
}
