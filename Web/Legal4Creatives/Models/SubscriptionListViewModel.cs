using System.ComponentModel.DataAnnotations.Schema;

namespace Legal4Creatives.Models
{
    public class SubscriptionListViewModel
    {
        public string SubscriptionId { get; set; }
        public string SubsriptionName { get; set; }
        public int Amount { get; set; }

        public string NumberOfPhoneCalls { get; set; }
        public int NumberOfMins { get; set; }
        public int NumberOfContractReview { get; set; }
    }
}
