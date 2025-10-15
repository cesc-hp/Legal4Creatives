using System;

namespace Legal4Creatives.Model
{  /// <summary>
   /// Base Model Class
   /// </summary>
    public class BaseModel
    {
        public short Status { get; set; }
        public string CreatedBy { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public DateTime? UpdatedOn { get; set; }
    }
}
