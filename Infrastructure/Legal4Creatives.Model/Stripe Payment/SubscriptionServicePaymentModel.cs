using System.Collections.Generic;

namespace Legal4Creatives.Model.Stripe_Payment
{
    public class SubscriptionServicePaymentModel
    {
        public string SourceToken { get; set; }
        public List<string> SelectedServiceIds { get; set; }
        public string UserId { get; set; }
        public string StripeCustomerId { get; set; }
        public decimal TotalPrice { get; set; }
        public decimal SubscriptionPrice { get; set; }
        public string SelectedSubscriptionName { get; set; }
        public decimal SubscriptionDiscountPrice { get; set; }
        public decimal ServiceDiscountPrice { get; set; }
        public string SubscriptionPromoCode { get; set; }
        public string ServicePromoCode { get; set; }
        public bool IsServicePromoCodeApplied { get; set; }
        public bool IsSubscriptionPromoCodeApplied { get; set; }
        public string SubscriptionCouponCodeId { get; set; }
        public string SubscriptionPromoCodeId { get; set; }
        
    }
}
