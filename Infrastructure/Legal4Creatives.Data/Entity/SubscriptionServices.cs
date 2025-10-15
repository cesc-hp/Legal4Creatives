using System;
using System.Collections.Generic;

namespace Legal4Creatives.Data.Entity
{
    public partial class SubscriptionServices
    {
        public string Id { get; set; }
        public string SubscriptionId { get; set; }
        public string NumberOfPhoneCalls { get; set; }
        public int NumberOfContractReview { get; set; }
        public int NumberOfMins { get; set; }

        public virtual Subscription Subscription { get; set; }
    }
}
