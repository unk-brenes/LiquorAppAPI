using LiquorApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LiquorApp.Infrastructure.Persistence
{
    public class LiquorDbContext : DbContext
    {
        public LiquorDbContext(DbContextOptions<LiquorDbContext> options) : base(options)
        {
        }

        public DbSet<Customer> Customers { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Order> Orders { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed initial data
            modelBuilder.Entity<Customer>().HasData(
                new Customer
                {
                    Id = 1,
                    Name = "Billy",
                    LastName = "Torres",
                    SecondLastName = "Suarez",
                    TotalPurchaseHistory = 500000,
                    LastYearPurchaseAmount = 200000,
                    Last6MonthsPurchaseAmount = 100000
                }
            );

            modelBuilder.Entity<Product>().HasData(
                new Product
                {
                    Id = 1,
                    Price = 1000,
                    StockQuantity = 80,
                    WarehouseId = 1,
                    ArrivalDate = new DateTime(2024, 1, 1),
                    ExpirationDate = new DateTime(2025, 1, 1),
                    LiquorType = LiquorType.Beer
                }
            );
        }
    }
}
