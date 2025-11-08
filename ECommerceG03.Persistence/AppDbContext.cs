using Microsoft.EntityFrameworkCore;
using ECommerceG03.Core.Domain;

namespace ECommerceG03.Persistence
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Product> Products { get; set; } = null!;
        public DbSet<ProductType> ProductTypes { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<ProductType>().HasData(
                new ProductType { Id = 1, Name = "Electronics" },
                new ProductType { Id = 2, Name = "Books" }
            );

            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1, Name = "Keyboard", Description = "Mechanical keyboard", Price = 79.99m, TypeId = 1 },
                new Product { Id = 2, Name = "C# In Depth", Description = "Book about C#", Price = 39.99m, TypeId = 2 }
            );
        }
    }
}
