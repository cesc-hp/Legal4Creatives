using System.Collections.Generic;

namespace Legal4Creatives.Model.User
{
    public class UserMyServicesDetailModel
    {
        public List<UserMyServiceDetailDataModel> userMyServiceDetailsList { get; set; }
    }

    public class UserMyServiceDetailDataModel
    {
        public string UserServicePurchaseId { get; set; }
        public string ServiceId { get; set; }
        public string ServiceName { get; set; }
        public bool IsFormBasedService { get; set; }
        public bool IsTemplateBasedService { get; set; }
        public string FormMethodName { get; set; }
        public string TemplatePath { get; set; }
        public string ReadThisPath { get; set; }
        public bool IsCallSchedulingEnableForService { get; set; }

    }
}
