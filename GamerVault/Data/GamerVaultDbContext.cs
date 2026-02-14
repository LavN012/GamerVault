using Microsoft.EntityFrameworkCore;
using GamerVault.Models;

namespace GamerVault.Data
{
    public class GamerVaultDbContext : DbContext
    {
        public GamerVaultDbContext(DbContextOptions<GamerVaultDbContext> options) : base(options)
        {
        }

        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Product> Product { get; set; } // Using Product model

        public DbSet<PasswordResetToken> PasswordResetTokens { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Product>()
                .Property(p => p.Price)
                .HasColumnType("decimal(18,2)"); // Specifies the column type in SQL Server
        }


    }
}
