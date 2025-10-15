using System;

namespace Legal4Creatives.Areas.Admin.Models
{
    public class BusinessFormationUserDataViewModel
    {
        public string Id { get; set; }
        public string UserId { get; set; }
        public string UserServicePurchaseId { get; set; }
        public string Llcname { get; set; }
        public string IsaStreetAddress { get; set; }
        public string IsaCity { get; set; }
        public string IsaState { get; set; }
        public string IsaZipPostalCode { get; set; }
        public string ImaStreetAddress { get; set; }
        public string ImaCity { get; set; }
        public string ImaState { get; set; }
        public string ImaZipPostalCode { get; set; }
        public string IndividualFirstLastName { get; set; }
        public string IndividualStreetAddress { get; set; }
        public string IndividualCity { get; set; }
        public string IndividualState { get; set; }
        public string IndividualZipPostalCode { get; set; }
        public string AgentInformation { get; set; }
        public string OrganizerName { get; set; }
        public string OrganizerEmail { get; set; }
        public string OrganizerReEnterEmail { get; set; }
        public DateTime? FutureFileDate { get; set; }
        public string LLCFutureFileDateString { get; set; }

        public short LLCidentifier { get; set; }
        public short LLCmanagementStructure { get; set; }
        public string TypeOfProcess { get; set; }
        public short TypeOfServiceProcess { get; set; }
        public short IsFutureFileDateSelect { get; set; }
        public DateTime? CreatedOn { get; set; }
        public string  CreatedOnDateString { get; set; }
    }
}
