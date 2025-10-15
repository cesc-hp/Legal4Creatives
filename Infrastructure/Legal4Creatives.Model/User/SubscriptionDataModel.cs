using System.Collections.Generic;

namespace Legal4Creatives.Model.User
{
    public class SubscriptionDataModel
    {
        public string SubscriptionId { get; set; }
        public string ProductId { get; set; }
        public int NumberOfMins { get; set; }
        public string NumberOfPhoneCalls { get; set; }
        public int NumberOfContractReview { get; set; }
        public string SubscriptionName { get; set; }
        public bool IsSubscriptionAlreadyPurchased { get; set; }
        public int SubscriptionPrice { get; set; }
    }

    public class SubscriptionDataListModel
    {
        public List<SubscriptionDataModel> subscriptionDataModelList { get; set; }
        public string CurrentUserSubscriptionPlanName { get; set; }
    }
}
