using System.Collections.Generic;

namespace Legal4Creatives.Models
{
    public class UserSubscriptionServiceViewModel
    {
        public List<CarteServiceViewModel> CarteServiceDetailList { get; set; }
        public SubscriptionDataListViewModel subscriptionDataListViewModel { get; set; }
        public string ProductId { get; set; }
        public string UserSelectedSubscriptionPlanName { get; set; }
        public string UserCurrentSubscriptionPlanNameIfAvailable { get; set; }
        public int SubscriptionPrice { get; set; }
    }

    public class UserSubscriptionServiceDataGetModel
    {
        public List<CarteServiceViewModel> CarteServiceDetailList { get; set; }
        public string UserSelectedSubscriptionPlanName { get; set; }
        public string UserCurrentSubscriptionPlanNameIfAvailable { get; set; }
        public int SubscriptionPrice { get; set; }
    }

    public class SubscriptionDataListViewModel
    {
        public List<SubscriptionDataViewModel> subscriptionDataModelList { get; set; }
        public string CurrentUserSubscriptionPlanName { get; set; }
    }

    public class SubscriptionDataViewModel
    {
        public string ProductId { get; set; }
        public string SubscriptionId { get; set; }
        public string NumberOfPhoneCalls { get; set; }
        public int NumberOfMins { get; set; }
        public int NumberOfContractReview { get; set; }
        public string SubscriptionName { get; set; }
        public bool IsSubscriptionAlreadyPurchased { get; set; }
        public int SubscriptionPrice { get; set; }
    }
}
