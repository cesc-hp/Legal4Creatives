using System;
using System.Collections.Generic;
using System.Text;

namespace Legal4Creatives.Model.Stripe_Payment
{
    public class PromoCodePaymentModel
    {
        public decimal DiscountPrice { get; set; }
        public decimal TotalPrice { get; set; }
        public bool IsPromoCodeApplied { get; set; }
        public string PromoCodeId { get; set; }
        public string CouponId { get; set; }
        public string ProductId { get; set; }

    }
    
}
