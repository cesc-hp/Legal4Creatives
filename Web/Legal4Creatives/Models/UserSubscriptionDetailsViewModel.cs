using System;

namespace Legal4Creatives.Models
{
    public class UserSubscriptionDetailsViewModel
    {
        public string UserSubscriptionDetailId { get; set; }
        public string UserId { get; set; }
        public string SubscriptionName { get; set; }
        public string StripeUserSubscriptionId { get; set; }
        public int NumberOfMins { get; set; }
        public int NumberOfContractReview { get; set; }
        public string NumberOfPhoneCalls { get; set; }
        public decimal Amount { get; set; }
        public DateTime SubscriptionNextPaymentDate { get; set; }
        public string Description { get; set; }
        public string NextPaymentDateString { get; set; }
    }
}
