using System;
using System.Collections.Generic;

namespace Legal4Creatives.Data.Entity
{
    public partial class Country
    {
        public Country()
        {
            State = new HashSet<State>();
        }

        public int CountryId { get; set; }
        public string CountryName { get; set; }
        public string CountryCodeTwoLetterIso { get; set; }
        public string CountryCodeThreeLetterIso { get; set; }
        public short Status { get; set; }
        public DateTime? CreatedOn { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public string CreatedBy { get; set; }
        public string UpdatedBy { get; set; }

        public virtual ICollection<State> State { get; set; }
    }
}
