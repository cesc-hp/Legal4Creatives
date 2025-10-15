using Evince.Utility;
using Legal4Creatives.Model.Common;
using Legal4Creatives.Model.User;
using System.Collections.Generic;

namespace Legal4Creatives.Service.Contract.Common
{   /// <summary>
    /// Common Service Interface
    /// Created By:- Pranjal Chaudhari
    /// </summary>
    public interface ICommonService
    {
        /// <summary>
        /// Gets the auto load state list
        /// </summary>
        /// <param name="stateName">The dt parameter.</param>
        /// <returns>State list</returns>
        ResponseDataList<string> autoLoadState(string stateName);

        /// <summary>
        /// Gets the auto load City list
        /// </summary>
        /// <param name="cityName" name="stateName">The dt parameter.</param>
        /// <returns>city list</returns>
        ResponseDataList<string> autoLoadCity(string cityName, string stateName);

        /// <summary>
        /// Is state city exist check
        /// </summary>
        /// <param name="state" name="city">The dt parameter.</param>
        /// <returns>Boolean value if state city exist</returns>
        ResponseData<bool> IsStateCityExist(string state, string city);

        /// <summary>
        /// Is city belongs to the state check
        /// </summary>
        /// <param name="stateName" name="cityName">The dt parameter.</param>
        /// <returns>Boolean value if city belongs to state or not</returns>
        ResponseData<bool> IsCityBelongsToState(string stateName, string cityName);

        /// <summary>
        /// Get Subscription Servies Details
        /// /// </summary>
        ResponseData<SubscriptionServicesModel> GetSubscriptionServices(string subscriptionId);

        /// <summary>
        /// Update subscription service data Subscription Servies Details
        /// /// </summary>
        ResponseData<bool> UpdateSubscriptionServiceData(SubscriptionServicesModel model);

        /// <summary>
        /// Get subscription list with detail
        /// /// </summary>
        ResponseData<List<GetSubscriptionDetailListModel>> GetSubscriptionDetailList();

        ResponseData<bool> IsUserHasAnyActiveSubscription(string userId);

        ResponseData<bool> CheckEmailExists(string email, string userId);

        ResponseData<bool> IsUserHasAnyServicePurchased(string userId);

        /// <summary>
        /// Get subscription Description detail
        /// /// </summary>
        ResponseData<GetServiceDescriptionModel> GetServiceDescription(string serviceId);

        ResponseData<bool> AddFreeServiceToUser(FreeServiceAddModel model);

        ResponseData<bool> CheckUserServicePurchaseStatus(string userId, string userServicePurchaseId);
        ResponseData<List<CarteServiceDataModel>> GetServiceDetailList(List<string> serviceIds);
    }
}