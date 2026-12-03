using Microsoft.EntityFrameworkCore.Design;
using Microsoft.EntityFrameworkCore;
using PatientMicroService.Classes;
using System.Data;

namespace PatientMicroService.Referential
{


    // Use of a factory to create the Db context
    public class PatientMSReferentialFactory : IDesignTimeDbContextFactory<PatientMSReferential>
    {
        public PatientMSReferential CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<PatientMSReferential>();
            optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=PatientMSReferential;Trusted_Connection=True;MultipleActiveResultSets=true");
            return new PatientMSReferential(optionsBuilder.Options);
        }

    }

    public class PatientMSReferential : DbContext
    {
        private IDbConnection? DbConnection { get; }
        // Connect with the new database created to store all objects excepted Identity.
        public PatientMSReferential(DbContextOptions<PatientMSReferential> options)
            : base(options)
        {

        }

        // Define tables to build.
        public virtual DbSet<Patient> Patients { get; set; }


        // If optionsBuilder is not setup, then configure it.
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(DbConnection?.ConnectionString, providerOptions => providerOptions.EnableRetryOnFailure());
            }

        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<Patient>()
                .ToTable("Patients")
                .HasKey(p => p.PatientId);            
        }

    }
}