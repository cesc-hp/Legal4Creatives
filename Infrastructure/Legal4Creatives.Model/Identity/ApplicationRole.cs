using Microsoft.AspNetCore.Identity;
using System;

namespace Legal4Creatives.Model.Identity
{
    public class ApplicationRole : IdentityRole
    {
        public string ShortDescription { get; set; }
        public Int16 Status { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
    }
}
