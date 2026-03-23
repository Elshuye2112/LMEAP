using LMSEAPSYSTEM.Interfaces;
using LMSEAPSYSTEM.Models.ApplicationContext;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace LMSEAPSYSTEM.Factory
{
    public class LMSEAPDbContextFactory:IDesignTimeDbContextFactory<LMSEAPDbContext>
    {
        public LMSEAPDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<LMSEAPDbContext>();

            optionsBuilder.UseSqlServer("Server=HQITPROGLAP049;Database=LMSEAPSystemDb;TrustServerCertificate=True;Encrypt=false;User Id=sa;Password=zxc@123");

            // Provide a fake CurrentUserService for design-time
            return new LMSEAPDbContext(optionsBuilder.Options, new DesignTimeCurrentUserService());
        }
    }

    // Dummy implementation for migrations
    public class DesignTimeCurrentUserService : ICurrentUserService
    {
        public string UserId => "Migration";
        public string IpAddress => "127.0.0.1";
    }

}
