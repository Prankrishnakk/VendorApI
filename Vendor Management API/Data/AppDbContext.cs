using Microsoft.EntityFrameworkCore;
using Vendor_Management_API.Models;

namespace Vendor_Management_API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Vendor> Vendors { get; set; }
        public DbSet<ContactPerson> ContactPersons { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Vendor>()
                .HasMany(v => v.ContactPersons)
                .WithOne(cp => cp.Vendor)
                .HasForeignKey(cp => cp.VendorId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
