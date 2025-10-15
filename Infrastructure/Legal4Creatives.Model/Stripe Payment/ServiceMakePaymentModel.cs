using System.Collections.Generic;

namespace Legal4Creatives.Model.Stripe_Payment
{
    public class ServiceMakePaymentModel
    {
        public string SourceToken { get; set; }
        public List<string> SelectedServiceIds { get; set; }
        public decimal TotalPrice { get; set; }
        public decimal? DiscountPrice { get; set; }
        public string PromoCode { get; set; }
        public bool IsPromoCodeApplied { get; set; }
        public string UserId { get; set; }
        public string StripeCustomerId { get; set; }
    }
}
