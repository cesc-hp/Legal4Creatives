using System;
using System.Collections.Generic;

namespace Legal4Creatives.Data.Entity
{
    public partial class PaymentTransaction
    {
        public string Id { get; set; }
        public string PaymentIntentId { get; set; }
        public string UserId { get; set; }
        public decimal AmoundPaid { get; set; }
        public string PaymentType { get; set; }
        public string PaymentStatus { get; set; }
        public short Status { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime UpdatedOn { get; set; }
        public string PromoCode { get; set; }
        public decimal? Discount { get; set; }

        public virtual AspNetUsers User { get; set; }
    }
}
