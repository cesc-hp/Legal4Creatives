using System;

namespace Legal4Creatives.Areas.Admin.Models
{
    public class FormDataListViewModel
    {
        public string Id { get; set; }
        public string UserServicePurchaseId { get; set; }
        public string UserId { get; set; }
        public string UserEmail { get; set; }
        public string ServiceName { get; set; }
        public string ApplicationStatus { get; set; }
        public string SubmittedOn { get; set; }
    }
}
