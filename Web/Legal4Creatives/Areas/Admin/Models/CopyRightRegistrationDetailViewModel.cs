using System;

namespace Legal4Creatives.Areas.Admin.Models
{
    public class CopyRightRegistrationDetailViewModel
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
        public string LLCCopyRightAuthorDob { get; set; }
        public string LLCDateOfPublication { get; set; }
        public string LLCDate { get; set; }
        public string CreatedOnDateString { get; set; }
        public DateTime? CreatedOn { get; set; }
    }
}
