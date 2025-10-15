using System;
using System.Collections.Generic;

namespace Legal4Creatives.Data.Entity
{
    public partial class EfmigrationsHistory
    {
        public string MigrationId { get; set; }
        public string ProductVersion { get; set; }
    }
}
