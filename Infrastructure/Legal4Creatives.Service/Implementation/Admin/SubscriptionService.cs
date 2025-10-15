using Evince.DataTable;
using Evince.Utility;
using Legal4Creatives.Data.Entity;
using Legal4Creatives.Model.Admin;
using Legal4Creatives.Service.Contract.Admin;
using Legal4Creatives.Service.Helper;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using Stripe;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Legal4Creatives.Service.Implementation.Admin
{
    public class SubscriptionService : BaseService, ISubscriptionService
    {
        #region || *** Private Variables *** ||
        private readonly LCContext _lCContext;
        private readonly StripeSettings _stripeSettings;
        #endregion

        #region || *** CTOR *** ||
        public SubscriptionService(LCContext lCContext, IHttpContextAccessor httpContextAccesor
            , IOptionsSnapshot<StripeSettings> stripeSettings) : base(httpContextAccesor)
        {
            _lCContext = lCContext;
            _stripeSettings = stripeSettings.Value;
        }
        #endregion

        #region || *** Methods *** ||
        /// <summary>
        /// Gets the subscription list.
        /// </summary>
        /// <param name="dtParam">The dt parameter.</param>
        /// <returns></returns>
        public ResponseData<DataTableList<AdminSubscriptionModel>> GetList(DTParameters dtParam)
        {
            var response = new ResponseData<DataTableList<AdminSubscriptionModel>>();
            try
            {
                var _data = _lCContext.Subscription.AsQueryable();
                int totalRecordsCount = _data.Count();
                if (dtParam.Columns != null)
                {
                    var sbSubscriptionName = dtParam.Columns.FirstOrDefault(x => x.Name == nameof(AdminSubscriptionModel.SubscriptionName))?.Search?.Value;
                    var sbRecurringInterval = dtParam.Columns.FirstOrDefault(x => x.Name == nameof(AdminSubscriptionModel.RecurringInterval))?.Search?.Value;
                    var sbAmount = dtParam.Columns.FirstOrDefault(x => x.Name == nameof(AdminSubscriptionModel.Amount))?.Search?.Value;
                    var sbCurrency = dtParam.Columns.FirstOrDefault(x => x.Name == nameof(AdminSubscriptionModel.Currency))?.Search?.Value;
                    var sbStatus = dtParam.Columns.FirstOrDefault(x => x.Name == nameof(AdminSubscriptionModel.Status))?.Search?.Value;

                    if (!string.IsNullOrEmpty(sbSubscriptionName))
                        _data = _data.Where(r => r.SubscriptionName.Contains(sbSubscriptionName));
                    if (!string.IsNullOrEmpty(sbRecurringInterval))
                        _data = _data.Where(r => r.RecurringInterval.Contains(sbRecurringInterval));
                    if (!string.IsNullOrEmpty(sbAmount))
                        _data = _data.Where(r => r.Amount == Convert.ToInt32(sbAmount));
                    if (!string.IsNullOrEmpty(sbCurrency))
                        _data = _data.Where(r => r.Currency.Contains(sbCurrency));

                    if (!string.IsNullOrEmpty(sbStatus))
                    {
                        _data = _data.Where(r => r.Status == Convert.ToInt32(sbStatus));
                    }
                }
                int searchCount = _data.Count();
                var querySelector = _data.Select(x => new AdminSubscriptionModel
                {
                    Id = new Guid(x.Id),
                    SubscriptionName = x.SubscriptionName,
                    RecurringInterval = x.RecurringInterval,
                    Amount = x.Amount,
                    Currency = x.Currency,
                    Status = x.Status
                });

                querySelector = FieldSortingUtility.EntitySortByDatatableParam(querySelector, dtParam, FieldSortingUtility.SubscriptionFieldSort);

                var result = querySelector.GetPaged(dtParam.PageIndex == 0 ? 1 : dtParam.PageIndex + 1, dtParam.Length);

                response.Data = new DataTableList<AdminSubscriptionModel>()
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
        public ResponseData<AdminSubscriptionModel> GetById(string id)
        {
            var response = new ResponseData<AdminSubscriptionModel>();
            try
            {
                var data = _lCContext.Subscription.Where(x => x.Id == id).FirstOrDefault();
                var entity = data.ToType<AdminSubscriptionModel>();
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
        /// Update the specified model.
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns></returns>
        public ResponseData<bool> Update(AdminSubscriptionModel model)
        {
            // get Stripe Api key
            StripeConfiguration.ApiKey = _stripeSettings.SecretKey;
            var response = new ResponseData<bool>();
            try
            {
                var data = _lCContext.Subscription.Where(x => x.Id == model.Id.ToString()).FirstOrDefault();
                if (data != null)
                {
                    // set base value
                    SetBaseValue(model, model.Id.ToString());
                    if (data.SubscriptionName != model.SubscriptionName)
                    {
                        // stripe code to update Product name if changed
                        var productOptions = new ProductUpdateOptions
                        {
                            Name = model.SubscriptionName
                        };
                        var service = new ProductService();
                        service.Update(model.ProductId, productOptions);
                    }
                    data.SubscriptionName = model.SubscriptionName;
                    // admin cant update the subscription status
                    //data.Status = model.Status;
                    data.Description = model.Description;
                    _lCContext.Update(data);
                    _lCContext.SaveChanges();
                    response.Status = true;
                    response.Data = true;
                }
                else
                {
                    response.Status = false;
                    response.Data = false;
                }
            }
            catch (Exception ex)
            {
                response.Data = false;
                response.Status = false;
                response.Message = ex.Message;
            }
            return response;
        }

        #endregion

    }
}
