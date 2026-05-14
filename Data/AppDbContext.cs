using Demoexam_API.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace Demoexam_API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {}

        public DbSet<VendingMachine> VendingMachines { get; set; }
        public DbSet<Goodie> Goodies { get; set; }
        public DbSet<Sale> Sales { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Maintenance> Maintenances { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Sale>()
                .HasOne(s => s.VendingMachine)
                .WithMany()
                .HasForeignKey(s => s.MachineId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Sale>()
                .HasOne(s => s.Goodie)
                .WithMany()
                .HasForeignKey(s => s.ProductId)
                .OnDelete(DeleteBehavior.Cascade);
            // Настройка связи Maintenance → VendingMachine и User
            modelBuilder.Entity<Maintenance>()
                .HasOne(m => m.VendingMachine)
                .WithMany()
                .HasForeignKey(m => m.MachineId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Maintenance>()
                .HasOne(m => m.User)
                .WithMany()
                .HasForeignKey(m => m.DoneByUser)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}