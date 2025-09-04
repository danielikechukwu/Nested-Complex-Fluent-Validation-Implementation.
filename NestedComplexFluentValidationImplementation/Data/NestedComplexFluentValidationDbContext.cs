using Microsoft.EntityFrameworkCore;
using NestedComplexFluentValidationImplementation.Models;

namespace NestedComplexFluentValidationImplementation.Data
{
    public class NestedComplexFluentValidationDbContext : DbContext
    {
        public NestedComplexFluentValidationDbContext(DbContextOptions<NestedComplexFluentValidationDbContext> options) : base (options)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configure relationships to avoid multiple cascade paths
            // Order -> Customer: Disable cascade delete to prevent multiple cascade paths

            modelBuilder.Entity<Order>()
                .HasOne(o => o.Customer)
                .WithMany(c => c.Orders)
                .HasForeignKey(o => o.CustomerId)
                .OnDelete(DeleteBehavior.Restrict); // or DeleteBehavior.NoAction

            // Order -> ShippingAddress: Disable cascade delete for this relationship as well
            modelBuilder.Entity<Order>()
                .HasOne(o => o.ShippingAddress)
                .WithMany() // No navigation property on Address since an address can be used by multiple orders (if needed)
                .HasForeignKey(o => o.ShippingAddressId)
                .OnDelete(DeleteBehavior.Restrict); // or DeleteBehavior.NoAction

            // Seed data for Customers
            modelBuilder.Entity<Customer>().HasData(
                new Customer { Id = 1, Name = "Alice Johnson", Email = "alice@example.com" },
                new Customer { Id = 2, Name = "Bob Smith", Email = "bob@example.com" }
            );

            // Seed data for Addresses
            modelBuilder.Entity<Address>().HasData(
                new Address { Id = 1, City = "Springfield", State = "IL", ZipCode = "62704", CustomerId = 1 },
                new Address { Id = 2, City = "Shelbyville", State = "IL", ZipCode = "62565", CustomerId = 2 }
            );

            // Seed data for Products
            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1, Name = "Laptop", Price = 999.99M, Quantity = 10 },
                new Product { Id = 2, Name = "Smartphone", Price = 499.99M, Quantity = 50 },
                new Product { Id = 3, Name = "Headphones", Price = 79.99M, Quantity = 100 }
            );

        }

        public DbSet<Customer> Customers { get; set; }
        public DbSet<Address> Addresses { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }

    }
}
