using System;
using System.Collections.Generic;

namespace Legal4Creatives.Data.Entity
{
    public partial class Industry
    {
        public Industry()
        {
            Services = new HashSet<Services>();
        }

        public string Id { get; set; }
        public string IndustryName { get; set; }
        public short Status { get; set; }
        public string CreatedBy { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
        public int DisplayOrder { get; set; }

        public virtual ICollection<Services> Services { get; set; }
    }
}
