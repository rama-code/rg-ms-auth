namespace rg.ms.auth.Data
{
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Design;
    using Microsoft.Extensions.Configuration;
    using System.IO;

    namespace rg.ms.auth.Data
    {
        public class AuthDbContextFactory : IDesignTimeDbContextFactory<AuthDbContext>
        {
            public AuthDbContext CreateDbContext(string[] args)
            {
                var config = new ConfigurationBuilder()
                    .SetBasePath(Directory.GetCurrentDirectory())
                    .AddJsonFile("appsettings.json") // atau appsettings.Development.json
                    .Build();

                var optionsBuilder = new DbContextOptionsBuilder<AuthDbContext>();
                optionsBuilder.UseSqlServer(config.GetConnectionString("Default"));

                return new AuthDbContext(optionsBuilder.Options, null!); // null untuk ITenantContext
            }
        }
    }

}
