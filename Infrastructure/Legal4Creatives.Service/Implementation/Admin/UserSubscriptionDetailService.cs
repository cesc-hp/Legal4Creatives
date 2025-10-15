using Evince.DataTable;
using Evince.Utility;
using Legal4Creatives.Data.Entity;
using Legal4Creatives.Model.Admin;
using Legal4Creatives.Service.Contract.Admin;
using Legal4Creatives.Service.Helper;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace Legal4Creatives.Service.Implementation.Admin
{
    public class UserSubscriptionDetailService : BaseService, IUserSubscriptionDetailService
    {
        #region || *** Private Variables *** ||
        private readonly LCContext _lCContext;
        #endregion

        #region || *** CTOR *** ||
        public UserSubscriptionDetailService(LCContext lCContext, IHttpContextAccessor httpContextAccesor) : base(httpContextAccesor)
        {
            _lCContext = lCContext;
        }
        #endregion

        #region || *** Methods *** ||
        /// <summary>
        /// Gets the subscription list.
        /// </summary>
        /// <param name="dtParam">The dt parameter.</param>
        /// <returns></returns>
        public ResponseData<DataTableList<AdminUserSubscriptionDetailModel>> GetList(DTParameters dtParam)
        {
            var response = new ResponseData<DataTableList<AdminUserSubscriptionDetailModel>>();
            try
            {
                var _data = _lCContext.UserSubscriptionDetails.Include(x => x.Subscription).Include(y => y.User).AsQueryable();
                int totalRecordsCount = _data.Count(); 
                if (dtParam.Columns != null)
                {
                    var sbUserEmail = dtParam.Columns.FirstOrDefault(x => x.Name == nameof(AdminUserSubscriptionDetailModel.UserEmail))?.Search?.Value;
                    var sbSubscriptionName = dtParam.Columns.FirstOrDefault(x => x.Name == nameof(AdminUserSubscriptionDetailModel.SubscriptionName))?.Search?.Value;
                    var sbStatus = dtParam.Columns.FirstOrDefault(x => x.Name == nameof(AdminUserSubscriptionDetailModel.SubscriptionStatus))?.Search?.Value;

                    if (!string.IsNullOrEmpty(sbSubscriptionName))
                        _data = _data.Where(r => r.Subscription.SubscriptionName.Contains(sbSubscriptionName));
                    if (!string.IsNullOrEmpty(sbUserEmail))
                        _data = _data.Where(r => r.User.Email.Contains(sbUserEmail));

                    if (!string.IsNullOrEmpty(sbStatus))
                    {
                        _data = _data.Where(r => r.SubscriptionStatus == Convert.ToInt32(sbStatus));
                    }
                }
                int searchCount = _data.Count();
                var querySelector = _data.Select(x => new AdminUserSubscriptionDetailModel
                {
                    Id = new Guid(x.Id),
                    SubscriptionName = x.Subscription.SubscriptionName,
                    UserEmail = x.User.Email,
                    SubscriptionStatus = x.SubscriptionStatus
                });

                querySelector = FieldSortingUtility.EntitySortByDatatableParam(querySelector, dtParam, FieldSortingUtility.UserSubscriptionFieldSort);

                var result = querySelector.GetPaged(dtParam.PageIndex == 0 ? 1 : dtParam.PageIndex + 1, dtParam.Length);

                response.Data = new DataTableList<AdminUserSubscriptionDetailModel>()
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
        public ResponseData<AdminUserSubscriptionDetailModel> GetById(string id)
        {
            var response = new ResponseData<AdminUserSubscriptionDetailModel>();
            try
            {
                var data = _lCContext.UserSubscriptionDetails.Include(x => x.Subscription).Include(y => y.User)
                           .Where(x => x.Id == id).FirstOrDefault();
                if (data != null)
                {
                    var modelData = new AdminUserSubscriptionDetailModel()
                    {
                        Id = Guid.Parse(data.Id),
                        StripeUserSubscribeId = data.StripeUserSubscribeId,
                        SubscriptionId = data.SubscriptionId,
                        SubscriptionName = data.Subscription.SubscriptionName,
                        UserEmail = data.User.Email,
                        SubscriptionStatus = data.SubscriptionStatus,
                        UserId = data.UserId,
                        SubscriptionStartDate = data.SubscriptionStartDate,
                        SubscriptionEndDate = data.SubscriptionEndDate,
                        RecurringInterval = data.Subscription.RecurringInterval,
                        SubscriptionAmount = data.Subscription.Amount,
                        Discount = data.DiscountPrice ?? 0,
                        PromoCode = data.PromoCode
                    };
                    response.Data = modelData;
                    response.Status = true;
                    response.Message = Messages.Success;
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
