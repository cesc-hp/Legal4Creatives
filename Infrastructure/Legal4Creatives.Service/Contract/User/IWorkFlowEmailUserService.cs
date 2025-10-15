using System.Collections.Generic;
using System.Threading.Tasks;

namespace Legal4Creatives.Service.Contract.User
{
   public interface IWorkFlowEmailUserService
    {
        /// <summary>
        /// Sends the mail forgot password.
        /// </summary>
        /// <param name="email">The email.</param>
        /// <param name="username">The username.</param>
        /// <param name="forgotPasswordUrl">The forgot password URL.</param>
        Task SendMailForgotPassword(string email, string username, string forgotPasswordUrl);


        /// <summary>
        /// Sends the mail forgot password.
        /// </summary>
        /// <param name="email">The email.</param>
        /// <param name="username">The username.</param>
        /// <param name="confirmationCallbackURL">The forgot password URL.</param>
        Task SendEmailConfirmationLink(string email, string username, string confirmationCallbackURL);

        /// <summary>
        /// Sends user welcome email.
        /// </summary>
        /// <param name="email">The email.</param>
        /// <param name="username">The username.</param>
        /// <param name="confirmationCallbackURL">The forgot password URL.</param>
        Task SendUserWelcomeEmail(string email, string username, string siteloginURL);


        Task SendUserServicePurchaseMail(List<string> purchasedServiceIds, string userId, bool IsPromoCodeApplied, string promoCode, decimal discountAmount);

        Task SendUserSubscriptionPurchaseMail(string email, string userName, string subscriptionName, decimal price, decimal discount, string promoCode);

        Task SendUserSubscriptionCancelAcknowledgementMail(string email, string userName, string subscriptionName);
    }
}
