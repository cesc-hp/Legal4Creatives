using Evince.Utility;
using Legal4Creatives.Service.Contract.Stripe_Payment;
using Legal4Creatives.Service.Contract.User;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Stripe;
using System.IO;
using System.Threading.Tasks;

namespace Legal4Creatives.Controllers
{
    /// <summary>
    /// Stripe WebHooks API Controller for receiving Stripe Webhook Event Notifications
    /// </summary>
    /// Created By:- Pranjal Chaudhari
    /// Stripe CLI Web Hook Command to listen Stripe Event Noti - stripe listen --forward-to https://localhost:44336/Values/webhook
    /// Stripe Testing Web hook Listen Stripe Event NOTI URL - http://legal4creatives.evdpl.com/Values/webhook
    [Route("[controller]")]
    [ApiController]
    public class ValuesController : ControllerBase
    {
        #region || *** Private Variables *** ||
        private readonly StripeSettings _stripeSettings;
        private readonly IUserSubscriptionService _userSubscriptionService;
        #endregion

        #region || *** CTOR *** ||
        public ValuesController(IOptionsSnapshot<StripeSettings> stripeSettings, IUserSubscriptionService userSubscriptionService, IStripePaymentService stripePaymentService)
        {
            _stripeSettings = stripeSettings.Value;
            _userSubscriptionService = userSubscriptionService;

        }
        #endregion

        #region || *** Methods *** ||
        [AllowAnonymous]
        [HttpPost("webhook")]
        public async Task<IActionResult> Webhook()
        {
            var json = await new StreamReader(HttpContext.Request.Body).ReadToEndAsync();
            var stripeEvent = EventUtility.ConstructEvent(
                 json,
                 Request.Headers["Stripe-Signature"],
                 _stripeSettings.WebhookSecret
                );
           
            // Handle the event
            // Customer Subscription Created Event, will update DB/send mail if subscription 
            // first payment done successfully and if payment failed subscription 
            // current transaction will be cancelled.
            if(stripeEvent.Type == Events.CustomerSubscriptionCreated)
            {
                var subscriptionCreationData = stripeEvent.Data.Object as Subscription;
                // Send mail to customer if subscription created and add entry in User Subscription detail table
                if(subscriptionCreationData.Status == "active")
                {  // db update will only done if subscription is activated with payment invoice success
                    var response = _userSubscriptionService.UpdateDataBaseOnUserSubscriptionCreated(subscriptionCreationData.CustomerId, subscriptionCreationData.Id, subscriptionCreationData.Items.Data[0].Price.Id,subscriptionCreationData.Metadata);
                }
                else
                {
                    // subscription is not active then incomplete or unpaid subscriptions will be canceled
                    // and the card attached with it also detached from customer.
                    _userSubscriptionService.CancelIncompleteSubscriptionSubscription(subscriptionCreationData.Id);
                }
            }

            // Customer Subscription Deleted Event, if subscription is deleted/cancelled
            // via stripe or from user end while upgrading or canceling the subscription
            // this event will call and send subscription cancel email to user/update database.
            if(stripeEvent.Type == Events.CustomerSubscriptionDeleted)
            {
                // if customer subscription deleted by user then send mail to user and if its auto deleted due to payment failures then send mail and update/check database
                var subscriptionData = stripeEvent.Data.Object as Subscription;
                if(subscriptionData.Status == "canceled")
                {
                    var response = _userSubscriptionService.UpdateDatabaseIfSubscriptionCancelDueToStripeOrByUser(subscriptionData.CustomerId, subscriptionData.Id);
                }
            }
            // Event not in use
            //if (stripeEvent.Type == Events.InvoicePaymentFailed)
            //{
            //    var invoiceData = stripeEvent.Data.Object as Invoice;
            //    if (invoiceData.AttemptCount == 1)
            //    {
            //        // send mail to customer that your payment for subscription has been failed
            //    }
            //    else if (invoiceData.NextPaymentAttempt == null)
            //    {
            //        // cancel the subscription in our database
            //    }
            //}
            return Ok(json);
        }
        #endregion
    }
}
