using Microsoft.EntityFrameworkCore;
using NavtechAssessment.Infrastructure.Models;

namespace NavtechAssessment.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<EntityConfiguration> EntityConfigurations { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<EntityConfiguration>()
                .HasIndex(e => new { e.EntityName, e.FieldName })
                .IsUnique();
        }
    }
}