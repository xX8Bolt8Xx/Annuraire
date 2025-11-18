using Microsoft.EntityFrameworkCore;
using indiv_wpf.Models;

namespace indiv_wpf.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Site> Sites { get; set; }
        public DbSet<Service> Services { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=wpf_dashboard.db");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>()
                .HasOne(u => u.Site)
                .WithMany(s => s.Users)
                .HasForeignKey(u => u.SiteId);

            modelBuilder.Entity<User>()
                .HasOne(u => u.Service)
                .WithMany(s => s.Users)
                .HasForeignKey(u => u.ServiceId);
        }
    }
}
