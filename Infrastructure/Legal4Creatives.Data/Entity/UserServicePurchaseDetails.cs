using System;
using System.Collections.Generic;

namespace Legal4Creatives.Data.Entity
{
    public partial class UserServicePurchaseDetails
    {
        public UserServicePurchaseDetails()
        {
            BusinessFormationLlcformSubmitUserDetails = new HashSet<BusinessFormationLlcformSubmitUserDetails>();
            CopyRightRegistrationApplicationSubmitUserDetails = new HashSet<CopyRightRegistrationApplicationSubmitUserDetails>();
            CorporationFormSubmitUserDetails = new HashSet<CorporationFormSubmitUserDetails>();
            TradeMarkFormSubmitUserDetails = new HashSet<TradeMarkFormSubmitUserDetails>();
        }

        public string Id { get; set; }
        public string UserId { get; set; }
        public string ServiceId { get; set; }
        public short Status { get; set; }
        public string CreatedBy { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }

        public virtual Services Service { get; set; }
        public virtual AspNetUsers User { get; set; }
        public virtual ICollection<BusinessFormationLlcformSubmitUserDetails> BusinessFormationLlcformSubmitUserDetails { get; set; }
        public virtual ICollection<CopyRightRegistrationApplicationSubmitUserDetails> CopyRightRegistrationApplicationSubmitUserDetails { get; set; }
        public virtual ICollection<CorporationFormSubmitUserDetails> CorporationFormSubmitUserDetails { get; set; }
        public virtual ICollection<TradeMarkFormSubmitUserDetails> TradeMarkFormSubmitUserDetails { get; set; }
    }
}
