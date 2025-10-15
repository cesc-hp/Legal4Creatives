using System;

namespace Legal4Creatives.Models
{
    /// <summary>
    /// CMS View Model
    /// </summary>
    public class CmsViewModel
    {
        public string Title { get; set; }
        public string Key { get; set; }
        public string Content { get; set; }
        public string MetaKeyword { get; set; }
        public string MetaDescription { get; set; }
        public string LastUpdatedDateString { get; set; }

    }
}
