using System;
using System.Collections.Generic;

namespace Legal4Creatives.Data.Entity
{
    public partial class UserSubscriptionDetails
    {
        public string Id { get; set; }
        public string SubscriptionId { get; set; }
        public string StripeUserSubscribeId { get; set; }
        public string UserId { get; set; }
        public DateTime SubscriptionStartDate { get; set; }
        public DateTime? SubscriptionEndDate { get; set; }
        public short SubscriptionStatus { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
        public string UpdatedBy { get; set; }
        public string PromoCode { get; set; }
        public decimal? DiscountPrice { get; set; }

        public virtual Subscription Subscription { get; set; }
        public virtual AspNetUsers User { get; set; }
    }
}
