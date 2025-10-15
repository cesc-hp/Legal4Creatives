using Microsoft.EntityFrameworkCore;

namespace Legal4Creatives.Data.Helper.Identity
{
    public partial class LCContext : DbContext
    {
        public LCContext(DbContextOptions<LCContext> options) : base(options)
        {

        }
    }
}
