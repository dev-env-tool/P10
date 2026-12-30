using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using MongoDB.EntityFrameworkCore.Extensions;
using PatientNoteMicroService.Classes;
using System.Data;
using System.Data.Common;

namespace PatientNoteMicroService.Context
{


    public class PatientNotesMSReferentialFactory : IDesignTimeDbContextFactory<MongoDbContext>
    {
        public MongoDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<MongoDbContext>();
            optionsBuilder.UseMongoDB("mongodb://localhost:27017");
            return new MongoDbContext(optionsBuilder.Options);
        }

    }
    public class MongoDbContext: DbContext
    {
        private IDbConnection? DbConnection { get; }
        public MongoDbContext(DbContextOptions<MongoDbContext> options) : base(options)
        {

        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseMongoDB(DbConnection?.ConnectionString, "PatientNoteDatabase:PatientNoteDB");
            }

        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<PatientNote>().ToCollection("PatientNotes");
        }

        public DbSet<PatientNote> PatientNotes { get; set; }
    }
}
