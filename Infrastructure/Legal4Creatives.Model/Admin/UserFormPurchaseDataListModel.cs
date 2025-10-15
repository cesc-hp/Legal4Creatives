using System;

namespace Legal4Creatives.Model.Admin
{
    public class UserFormPurchaseDataListModel
    {
        public string UserServicePurchaseId { get; set; }
        public string UserId { get; set; }
        public string UserEmail { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string ServiceName { get; set; }
        public string ServiceDetailURL { get; set; }
        public string FormMethodName { get; set; }
    }

    public class FormApplicationDataListModel {

        public string Id { get; set; }
        public string UserServicePurchaseId { get; set; }
        public string UserId { get; set; }
        public string UserEmail { get; set; }
        public string ServiceName { get; set; }
        public string ApplicationStatus { get; set; }
        public string SubmittedOn { get; set; }
    }

}
