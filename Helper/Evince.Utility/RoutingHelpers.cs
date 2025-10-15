namespace Evince.Utility
{
    public static class RoutingHelpers
    {
        #region || Sign up Page Helpers || 

        public const string SignUp = "sign-up";
        public const string SignUpComplete = "sign-up-complete";
        public const string ConfirmEmail = "confirm-email";
        public const string EmailConfirmed = "confirmed-successfully";
        public const string AccountConfirmationLinkExpired = "link-expired";
        public const string ResetAccountActivationLink = "reset-account-activation";
        public const string EmailNotFound = "email-not-found";

        #endregion

        #region || Account Pages Helpers ||
        public const string ForgotPassword = "forgot-password";
        public const string ForgotPasswordConfirmation = "forgot-password-confirmation";
        public const string ResetPassword = "reset-password";
        public const string ResetPasswordConfirmation = "reset-password-successful";
        #endregion

        #region || Home Controller Routing Helpers ||
        public const string AboutUs = "about-us";
        public const string HowItWorks = "how-it-works";
        #endregion

        #region || Faq Controller Routing Helpers ||
        public const string FAQ = "faq";
        #endregion

        #region || Contact us Controller Routing Helpers ||
        public const string ContactUs = "contact-us";
        #endregion

        #region || Profile Controller Routing Helpers ||
        public const string Profile = "profile";
        #endregion

        #region || User A la carte service Controller Routing Helpers ||
        public const string Index = "legal-services";
        public const string ServiceCheckout = "service-checkout";
        public const string ThankYou = "thank-you";
        #endregion

        #region || User Subscription Controller Routing Helpers ||
        public const string Subscription = "subscription";
        public const string SubscriptionServiceCheckout = "checkout";
        #endregion

        #region || Form submissions routes ||
        public const string ThankYouForSubmit = "ThankYou";
        #endregion
    }
}
