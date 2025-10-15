using System.Collections.Generic;

namespace Legal4Creatives.Models
{
    public class UserMyServicesViewModel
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
        public string ImageIconPath { get; set; }
        public string ReadThisPath { get; set; }
        public string ServiceLabel { get; set; }
        public string ReadThisLabel { get; set; }
        public bool IsCallSchedulingEnableForService { get; set; }
    }
}
