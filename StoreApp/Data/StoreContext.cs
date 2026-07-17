using Microsoft.EntityFrameworkCore;
using StoreApp.Models;

namespace StoreApp.Data;

public class StoreContext : DbContext
{
    public StoreContext(DbContextOptions<StoreContext> options) : base(options) { }

    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Electronics" },
            new Category { Id = 2, Name = "Books" },
            new Category { Id = 3, Name = "Home & Kitchen" }
        );

        modelBuilder.Entity<Product>().HasData(
            new Product { Id = 1, Name = "Wireless Mouse", Price = 25.99m, CategoryId = 1 },
            new Product { Id = 2, Name = "Mechanical Keyboard", Price = 89.99m, CategoryId = 1 },
            new Product { Id = 3, Name = "USB-C Hub", Price = 45.50m, CategoryId = 1 },
            new Product { Id = 4, Name = "The Pragmatic Programmer", Price = 42.00m, CategoryId = 2 },
            new Product { Id = 5, Name = "Clean Code", Price = 38.50m, CategoryId = 2 },
            new Product { Id = 6, Name = "Design Patterns", Price = 55.00m, CategoryId = 2 },
            new Product { Id = 7, Name = "Coffee Maker", Price = 64.99m, CategoryId = 3 },
            new Product { Id = 8, Name = "Blender", Price = 39.99m, CategoryId = 3 }
        );

        modelBuilder.Entity<Customer>().HasData(
            new Customer { Id = 1, Name = "Alice Johnson", Email = "alice@example.com" },
            new Customer { Id = 2, Name = "Bob Smith", Email = "bob@example.com" },
            new Customer { Id = 3, Name = "Carla Diaz", Email = "carla@example.com" },
            new Customer { Id = 4, Name = "David Lee", Email = "david@example.com" }
        );

        modelBuilder.Entity<Order>().HasData(
            new Order { Id = 1, CustomerId = 1, OrderDate = new DateTime(2026, 1, 15) },
            new Order { Id = 2, CustomerId = 1, OrderDate = new DateTime(2026, 3, 2) },
            new Order { Id = 3, CustomerId = 2, OrderDate = new DateTime(2026, 2, 10) },
            new Order { Id = 4, CustomerId = 3, OrderDate = new DateTime(2026, 2, 20) },
            new Order { Id = 5, CustomerId = 4, OrderDate = new DateTime(2026, 3, 5) },
            new Order { Id = 6, CustomerId = 2, OrderDate = new DateTime(2026, 3, 10) }
        );

        modelBuilder.Entity<OrderItem>().HasData(
            new OrderItem { Id = 1, OrderId = 1, ProductId = 1, Quantity = 2, UnitPrice = 25.99m },
            new OrderItem { Id = 2, OrderId = 1, ProductId = 4, Quantity = 1, UnitPrice = 42.00m },
            new OrderItem { Id = 3, OrderId = 2, ProductId = 2, Quantity = 1, UnitPrice = 89.99m },
            new OrderItem { Id = 4, OrderId = 3, ProductId = 7, Quantity = 1, UnitPrice = 64.99m },
            new OrderItem { Id = 5, OrderId = 3, ProductId = 8, Quantity = 1, UnitPrice = 39.99m },
            new OrderItem { Id = 6, OrderId = 4, ProductId = 5, Quantity = 2, UnitPrice = 38.50m },
            new OrderItem { Id = 7, OrderId = 4, ProductId = 6, Quantity = 1, UnitPrice = 55.00m },
            new OrderItem { Id = 8, OrderId = 6, ProductId = 3, Quantity = 2, UnitPrice = 45.50m },
            new OrderItem { Id = 9, OrderId = 5, ProductId = 1, Quantity = 1, UnitPrice = 25.99m }
        );
    }
}
