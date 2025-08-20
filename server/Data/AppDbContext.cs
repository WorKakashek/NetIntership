using Microsoft.EntityFrameworkCore;
using Server.Models;

namespace Server.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Package> Packages => Set<Package>();
        public DbSet<StatusHistory> StatusHistories => Set<StatusHistory>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Package>()
                .HasMany(p => p.History)
                .WithOne(h => h.Package!)
                .HasForeignKey(h => h.PackageId);

            base.OnModelCreating(modelBuilder);
        }
    }

    public class SeedData
    {
        private readonly AppDbContext _db;
        public SeedData(AppDbContext db) => _db = db;

        public void Seed()
        {
            if (_db.Packages.Any()) return;




            _db.SaveChanges();
        }
    }
}