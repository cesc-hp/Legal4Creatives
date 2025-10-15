using System;
using System.Collections.Generic;

namespace Legal4Creatives.Data.Entity
{
    public partial class TradeMarkFormSubmitUserDetails
    {
        public string Id { get; set; }
        public string UserId { get; set; }
        public string UserServicePurchasedId { get; set; }
        public short TypeOfTradeMark { get; set; }
        public string ContactPersonName { get; set; }
        public string Address { get; set; }
        public string TelePhone { get; set; }
        public string Email { get; set; }
        public short OwnerOfTheTradeMark { get; set; }
        public string IndividualSoleProprietor { get; set; }
        public string IndividualName { get; set; }
        public string IndividualBusinessName { get; set; }
        public string IndividualAddress { get; set; }
        public string PartnershipName { get; set; }
        public string PartnerShipStateOrganized { get; set; }
        public string PartnershipAddress { get; set; }
        public string PartnershipGeneralPartner { get; set; }
        public string GeneralPartnerStateOrganized { get; set; }
        public string NameOfPersonAuthorizedToApplication { get; set; }
        public string PartnershipTitle { get; set; }
        public string CllcCompanyName { get; set; }
        public string CllcStateOrganized { get; set; }
        public string CllcAddress { get; set; }
        public string CllcRegisteredAgent { get; set; }
        public string CllcPersonName { get; set; }
        public string CllcTitle { get; set; }
        public string DescribeTheMark { get; set; }
        public string DesignMarkLogoFilePath { get; set; }
        public short IncludeColorAsMark { get; set; }
        public DateTime? FirstDateCommerce { get; set; }
        public DateTime? FirstDateAnywhere { get; set; }
        public DateTime? EstimatedDate { get; set; }
        public short IsAnyFedralApplications { get; set; }
        public string FedralApplicationInformation { get; set; }
        public string PrintName { get; set; }
        public string Signature { get; set; }
        public DateTime? Date { get; set; }
        public short Status { get; set; }
        public string CreatedBy { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public DateTime? UpdatedOn { get; set; }

        public virtual AspNetUsers User { get; set; }
        public virtual UserServicePurchaseDetails UserServicePurchased { get; set; }
    }
}
