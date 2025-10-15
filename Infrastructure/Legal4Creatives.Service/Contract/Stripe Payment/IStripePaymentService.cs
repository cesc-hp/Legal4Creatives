using Evince.Utility;
using Legal4Creatives.Model.Stripe_Payment;
using System;

namespace Legal4Creatives.Service.Contract.Stripe_Payment
{
    /// <summary>
    /// Stripe Payment Service Interface
    /// Created By:- Pranjal Chaudhari
    /// </summary>
    public interface IStripePaymentService
    {
        /// <summary>
        /// Get User Next Subscription Payment Date
        /// Created By:- Pranjal Chaudhari
        /// </summary>
        ResponseData<DateTime> GetUserNextSubscriptionPaymentDate(string userStripeSubscriptionId);

        /// <summary>
        /// Cancel user subscription from strip
        /// Created By:- Pranjal Chaudhari
        /// </summary>
        ResponseData<string> CancelUserSubsriptionFromStrip(string userStripeSubscriptionId);

        /// <summary>
        /// Cancel User Incompleted or payment failed at subscription creation phase
        /// also de attached failed transaction card
        /// Created By:- Pranjal Chaudhari
        /// </summary>
        ResponseData<string> CancelUserSubsriptionFromStripIfPaymentFailedOrIncomplete(string userStripeSubscriptionId);

        /// <summary>
        /// Make Payment Service Side
        /// Created By:- Pranjal Chaudhari
        /// </summary>
        ResponseData<bool> MakePaymentForService(ServiceMakePaymentModel model);

        /// <summary>
        /// Make Payment Service Side
        /// Created By:- Pranjal Chaudhari
        /// </summary>
        ResponseData<string> CreateStripeCustomerId(string email, string userId);

        /// <summary>
        /// Create User Subscribtion plan/service
        /// Created By:- Pranjal Chaudhari
        /// </summary>
        ResponseData<bool> CreateUserSubscriptionService(SubscriptionServicePaymentModel model);

        ResponseData<PromoCodePaymentModel> GetPromoCodeDetails(string promocode,decimal totalprice);

        ResponseData<PromoCodePaymentModel> GetSubscriptionPromoCodeDetails(string productId,string promocode, decimal totalprice);


    }
}
