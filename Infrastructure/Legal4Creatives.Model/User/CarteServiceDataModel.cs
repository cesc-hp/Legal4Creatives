using System.Collections.Generic;

namespace Legal4Creatives.Model.User
{
    public class CarteServiceDataModel
    {
        public string Id { get; set; }
        public string IndustryId { get; set; }
        public string ServiceName { get; set; }
        public int Price { get; set; }
        public string ServiceDescription { get; set; }
        public string IndustryName { get; set; }
        public bool IsServiceSelected { get; set; }

        // property to set service already purchased or not check bool for authenticated users
        public bool IsServiceAlreadyPurchased { get; set; }
        // display order for industries
        public int IndustryDisplayOrder { get; set; }
        public short IsPaidService { get; set; }
        public string AlternatePriceText { get; set; }
    }

    public class CarteServiceDetailModel
    {
        public List<CarteServiceDataModel> CarteServiceDetailList { get; set; }
    }


}
