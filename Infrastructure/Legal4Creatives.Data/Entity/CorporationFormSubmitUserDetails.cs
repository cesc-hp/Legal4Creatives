using System;
using System.Collections.Generic;

namespace Legal4Creatives.Data.Entity
{
    public partial class CorporationFormSubmitUserDetails
    {
        public string Id { get; set; }
        public string UserId { get; set; }
        public string UserServicePurchasedId { get; set; }
        public short IsCorporationStatementConfirmed { get; set; }
        public string CorporationName { get; set; }
        public string IsaCountry { get; set; }
        public string IsaStreetAddress { get; set; }
        public string IsaCity { get; set; }
        public string ImaCountry { get; set; }
        public string ImaStreetAddress { get; set; }
        public string ImaCity { get; set; }
        public short TypeOfServiceProcess { get; set; }
        public string IndividualFirstLastName { get; set; }
        public string IndividualStreetAddress { get; set; }
        public string IndividualCity { get; set; }
        public string IndividualState { get; set; }
        public string IndividualZipPostalCode { get; set; }
        public string AgentInformation { get; set; }
        public int TotalNumberOfShares { get; set; }
        public short FillingDateSelection { get; set; }
        public DateTime? FutureFileDate { get; set; }
        public short Status { get; set; }
        public string CreatedBy { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public DateTime? UpdatedOn { get; set; }

        public virtual AspNetUsers User { get; set; }
        public virtual UserServicePurchaseDetails UserServicePurchased { get; set; }
    }
}
