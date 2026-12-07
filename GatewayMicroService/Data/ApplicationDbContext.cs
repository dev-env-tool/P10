using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using System.Data;

namespace GatewayMicroService.Data
{
    public class ApplicationDbContext : IdentityDbContext<IdentityUser>
    {
        private IDbConnection DbConnection { get; }
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options, IConfiguration config) :
            base(options)
        {
            DbConnection = new SqlConnection(config.GetConnectionString("GatewayMicroServiceIdentity"));
        }

        public ApplicationDbContext(DbContextOptions options, ConfigurationBuilder configuration) : base(options)
        {
            Configuration = configuration;
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(DbConnection.ConnectionString, providerOptions => providerOptions.EnableRetryOnFailure());
            }
        }

        public override DbSet<IdentityUser> Users { get; set; }
        public ConfigurationBuilder Configuration { get; }
    }
}
