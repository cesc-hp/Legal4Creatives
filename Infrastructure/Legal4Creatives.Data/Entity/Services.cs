using System;
using System.Collections.Generic;

namespace Legal4Creatives.Data.Entity
{
    public partial class Services
    {
        public Services()
        {
            UserServicePurchaseDetails = new HashSet<UserServicePurchaseDetails>();
        }

        public string Id { get; set; }
        public string IndustryId { get; set; }
        public string ServiceName { get; set; }
        public int Price { get; set; }
        public string ServiceDescription { get; set; }
        public short IsFormBasedService { get; set; }
        public short IsTemplateBasedService { get; set; }
        public string FormMethodName { get; set; }
        public string TemplatePath { get; set; }
        public short Status { get; set; }
        public string CreatedBy { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
        public short IsPaidService { get; set; }
        public string ReadThisDocumentPath { get; set; }
        public string AlternatePriceText { get; set; }
        public short? IsCallSchedulingEnableForService { get; set; }

        public virtual Industry Industry { get; set; }
        public virtual ICollection<UserServicePurchaseDetails> UserServicePurchaseDetails { get; set; }
    }
}
