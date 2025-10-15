using System;

namespace Legal4Creatives.Model.Admin
{
    public class AdminUserSubscriptionDetailModel : BaseModel
    {
        public Guid? Id { get; set; }
        public string SubscriptionId { get; set; }
        public string StripeUserSubscribeId { get; set; }
        public string UserId { get; set; }
        public DateTime SubscriptionStartDate { get; set; }
        public DateTime? SubscriptionEndDate { get; set; }
        public short SubscriptionStatus { get; set; }
        public string UserEmail { get; set; }
        public string SubscriptionName { get; set; }
        public string RecurringInterval { get; set; }
        public string PromoCode { get; set; }
        public decimal SubscriptionAmount { get; set; }
        public decimal Discount { get; set; }
    }
}
