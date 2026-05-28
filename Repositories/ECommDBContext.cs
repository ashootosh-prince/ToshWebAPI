using Microsoft.EntityFrameworkCore;
using Repositories.EComm.Common;
using Repositories.EComm.DBEntity;


namespace Repositories
{
    public class ECommDBContext : DbContext
    {
        public ECommDBContext(DbContextOptions<ECommDBContext> options) : base(options)
        {
        }
        //public DbSet<Models.Product> Products { get; set; }
        public DbSet<DBSizeMaster> SizeMasters { get; set; }
        public DbSet<DBColorMaster> ColorMaster { get; set; }
        public DbSet<DBResponseInt> ResponseInts { get; set; }
        public DbSet<DBUserTypeMaster> UserTypeMasters { get; set; }
        public DbSet<DBBrandLogoMaster> BrandLogoMaster { get; set; }
        public DbSet<DBCategoryMaster> CategoryMaster { get; set; }
    }
}
