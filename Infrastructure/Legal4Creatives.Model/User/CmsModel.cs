using System;

namespace Legal4Creatives.Model.User
{
    /// <summary>
    /// CMS model Class
    /// </summary>
    public class CmsModel : BaseModel
    {
        public Guid? Id { get; set; }
        public string Title { get; set; }
        public string Key { get; set; }
        public string Content { get; set; }
        public string MetaKeyword { get; set; }
        public string MetaDescription { get; set; }

    }
}
