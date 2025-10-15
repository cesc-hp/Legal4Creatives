using System;
using System.Collections.Generic;

namespace Legal4Creatives.Data.Entity
{
    public partial class CopyRightRegistrationApplicationSubmitUserDetails
    {
        public string Id { get; set; }
        public string UserId { get; set; }
        public string UserServicePurchasedId { get; set; }
        public string TitleOfWork { get; set; }
        public string PreviousOrAlternateTitle { get; set; }
        public short NatureOfWork { get; set; }
        public short IsAuthorWorkMadeForHire { get; set; }
        public DateTime? CopyRightAuthorDob { get; set; }
        public string CopyRightAuthorDod { get; set; }
        public string CitizenshipOrDomicile { get; set; }
        public string NatureOfAuthorship { get; set; }
        public string CreationWorkYear { get; set; }
        public DateTime? DateOfPublication { get; set; }
        public string CcAddress { get; set; }
        public string CcPhone { get; set; }
        public string CcEmail { get; set; }
        public short RegistrationOfWork { get; set; }
        public short WorkVersion { get; set; }
        public string AdditionalNotes { get; set; }
        public string SubmitWorkFilePath { get; set; }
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
