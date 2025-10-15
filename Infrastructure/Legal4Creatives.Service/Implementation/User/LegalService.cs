using Evince.Utility;
using Legal4Creatives.Data.Entity;
using Legal4Creatives.Model.User;
using Legal4Creatives.Service.Contract.User;
using Legal4Creatives.Service.Helper;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Legal4Creatives.Service.Implementation.User
{
    /// <summary>
    /// User Legal la carte service 
    /// Created By:- Pranjal Chaudhari
    /// </summary>
    public class LegalService : BaseService, ILegalService
    {
        #region || *** Private Variables *** ||
        private readonly LCContext _lCContext;
        #endregion

        #region || *** CTOR *** ||
        public LegalService(LCContext lCContext, IHttpContextAccessor httpContextAccesor) : base(httpContextAccesor)
        {
            _lCContext = lCContext;
        }
        #endregion

        #region || *** Methods *** ||
        /// <summary>
        /// Gets the service details list
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns></returns>
        public ResponseData<CarteServiceDetailModel> GetServiceDetailList(string userId)
        {
            var response = new ResponseData<CarteServiceDetailModel>();
            response.Data = new CarteServiceDetailModel();
            try
            {
                var serviceDetails = _lCContext.Services.Include(x => x.Industry).Where(x => x.Status == (short)Status.Active)
                    .Select(x => new CarteServiceDataModel()
                    {
                        Id = x.Id,
                        IndustryId = x.IndustryId,
                        ServiceName = x.ServiceName,
                        IndustryName = x.Industry.IndustryName,
                        Price = x.Price,
                        ServiceDescription = x.ServiceDescription,
                        IsServiceSelected = false,
                        IndustryDisplayOrder = x.Industry.DisplayOrder,
                        IsPaidService = x.IsPaidService,
                        AlternatePriceText = x.AlternatePriceText
                    }).OrderBy(x => x.IndustryDisplayOrder).ToList();

                // if user is authenticated then fetech purchased service list and if count is there then set is service purchased value to true
                if (!string.IsNullOrEmpty(userId))
                {
                    var userPurchasedServices = _lCContext.UserServicePurchaseDetails.Where(x => x.UserId == userId)
                        .Select(x => x.ServiceId).ToList();
                    if (userPurchasedServices.Count > 0)
                    {
                        foreach (var item in userPurchasedServices)
                        {
                            foreach (var services in serviceDetails)
                            {
                                if (services.Id == item)
                                {
                                    services.IsServiceAlreadyPurchased = true;
                                }
                            }
                        }
                    }
                }
                // authenticated service records fetch and match end here

                response.Data.CarteServiceDetailList = serviceDetails;
                response.Status = true;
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
