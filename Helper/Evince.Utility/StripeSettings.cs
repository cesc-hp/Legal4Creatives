namespace Evince.Utility
{
    /// <summary>
    /// Stripe Settings Class used to fetch stripe API keys and config settings if any
    /// Created By- Pranjal Chaudhari
    /// </summary>
    public class StripeSettings
    {
        // Always use secret key at server side methods service repo methods
        // Never expose secret key on client side pages or JS
        public string SecretKey { get; set; }

        // Use publishable keys at client side pages and JS. mainly use for card details fetch or 3D secure
        public string PublishableKey { get; set; }

        public string WebhookSecret { get; set; }

    }
}
