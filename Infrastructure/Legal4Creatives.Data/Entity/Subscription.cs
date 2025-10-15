using System;
using System.Collections.Generic;

namespace Legal4Creatives.Data.Entity
{
    public partial class Subscription
    {
        public Subscription()
        {
            SubscriptionServices = new HashSet<SubscriptionServices>();
            UserSubscriptionDetails = new HashSet<UserSubscriptionDetails>();
        }

        public string Id { get; set; }
        public string ProductId { get; set; }
        public string PriceId { get; set; }
        public string SubscriptionName { get; set; }
        public string RecurringInterval { get; set; }
        public int Amount { get; set; }
        public string Currency { get; set; }
        public string Description { get; set; }
        public short Status { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
        public string CreatedBy { get; set; }
        public string UpdatedBy { get; set; }
        public int DisplayOrder { get; set; }

        public virtual ICollection<SubscriptionServices> SubscriptionServices { get; set; }
        public virtual ICollection<UserSubscriptionDetails> UserSubscriptionDetails { get; set; }
    }
}
