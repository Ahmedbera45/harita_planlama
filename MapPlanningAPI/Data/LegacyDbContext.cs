using MapPlanningAPI.Entities;
using Microsoft.EntityFrameworkCore;

namespace MapPlanningAPI.Data
{
    // Simulating Db-First approach for legacy data
    public class LegacyDbContext : DbContext
    {
        public LegacyDbContext(DbContextOptions<LegacyDbContext> options) : base(options)
        {
            // Constructor dependency injection handled by framework
        }

        public DbSet<Parcel> Parcels { get; set; }
        // public DbSet<Deed> Deeds { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Ensure Read-Only behavior and NoTracking as requested
            optionsBuilder.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Map to existing legacy tables
            modelBuilder.Entity<Parcel>().ToTable("parseller");
        }

        // Prevent saving changes to this context
        public override int SaveChanges()
        {
            throw new InvalidOperationException("LegacyDbContext is read-only.");
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            throw new InvalidOperationException("LegacyDbContext is read-only.");
        }
    }
}
