using System;
using System.Collections.Generic;

namespace Legal4Creatives.Data.Entity
{
    public partial class Logs
    {
        public int Id { get; set; }
        public string TimeStamp { get; set; }
        public string Level { get; set; }
        public string Message { get; set; }
        public string Exception { get; set; }
        public string Properties { get; set; }
        public DateTimeOffset Ts { get; set; }
    }
}
