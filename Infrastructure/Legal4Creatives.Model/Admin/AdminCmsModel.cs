using System;

namespace Legal4Creatives.Model.Admin
{
    public class AdminCmsModel : BaseModel
    {
        public Guid? Id { get; set; }
        public string Title { get; set; }
        public string Key { get; set; }
        public string Content { get; set; }
        public string MetaKeyword { get; set; }
        public string MetaDescription { get; set; }
    }
}
