using System;

namespace Legal4Creatives.Model.Admin
{
   public class AdminSubscriptionModel : BaseModel
    {
        public Guid? Id { get; set; }

        public string ProductId { get; set; }

        public string PriceId { get; set; }

        public string SubscriptionName { get; set; }
        public string RecurringInterval { get; set; }
        public int Amount { get; set; }
        public string Currency { get; set; }
        public string Description { get; set; }
    }
}
