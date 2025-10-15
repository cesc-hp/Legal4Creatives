using System;
using System.Collections.Generic;

namespace Legal4Creatives.Data.Entity
{
    public partial class Cms
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public string Key { get; set; }
        public string Content { get; set; }
        public string MetaKeyword { get; set; }
        public string MetaDescription { get; set; }
        public short Status { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
        public string CreatedBy { get; set; }
        public string UpdatedBy { get; set; }
    }
}
