using Evince.Utility;
using Legal4Creatives.Model.User;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Legal4Creatives.Service.Contract.User
{
    /// <summary>
    /// User Subscription Service Interface
    /// </summary>
    public interface IUserSubscriptionService
    {
        /// <summary>
        /// Get User Subscription Details
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns></returns>
        Task<ResponseData<UserSubscriptionDetailsModel>> GetUserSubscriptionDetails(string id);

        /// <summary>
        /// cancel user current subscription
        /// </summary>
        /// <param name="userSubscriptionDetailId">The identifier.</param>
        /// <returns>bool</returns>
        ResponseData<bool> CancelUserSubscription(string userSubscriptionDetailId);

        /// <summary>
        /// Get User Subscription Details and current plan/ if not authenticate then only subscriptions list
        /// </summary>
        ResponseData<SubscriptionDataListModel> GetSubscriptionDetailsListWithUserCurrentPlan(string userId);


        /// <summary>
        /// Update database on user subscription created
        /// </summary>
        ResponseData<bool> UpdateDataBaseOnUserSubscriptionCreated(string stripeCustomerId, string stripeSubscriptionId, string priceId, Dictionary<string, string> meta);

        /// <summary>
        /// Update database on user subscription created
        /// </summary>
        ResponseData<bool> UpdateDatabaseIfSubscriptionCancelDueToStripeOrByUser(string stripeCustomerId, string stripeSubscriptionId);

        ResponseData<bool> CancelIncompleteSubscriptionSubscription(string stripeSubscriptionId);


    }
}
