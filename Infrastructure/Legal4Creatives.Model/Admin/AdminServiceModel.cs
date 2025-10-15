namespace Legal4Creatives.Model.Admin
{
    public class AdminServiceModel : BaseModel
    {
        public string Id { get; set; }
        public string IndustryId { get; set; }
        public string ServiceName { get; set; }
        public int Price { get; set; }
        public string ServiceDescription { get; set; }
        public short IsPaidService { get; set; }
    }
}
