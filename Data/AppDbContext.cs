using Microsoft.EntityFrameworkCore;
using WarehouseApp.Models;

namespace WarehouseApp.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Product> Products { get; set; } = null!;
    public DbSet<Transaction> Transactions { get; set; } = null!;
    public DbSet<User> Users { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var admin = new User
        {
            Id = 1,
            Username = "admin",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!"),
            FullName = "Администратор",
            Role = "Администратор",
            IsActive = true,
            CreatedAt = DateTime.Now
        };
        modelBuilder.Entity<User>().HasData(admin);

        modelBuilder.Entity<Product>().HasData(
            new Product { Id = 1, SKU = "001", Name = "Ноутбук", Barcode = "460000000001", Category = "Электроника", Price = 45000, Quantity = 10, MinStock = 5, CreatedAt = DateTime.Now },
            new Product { Id = 2, SKU = "002", Name = "Мышь", Barcode = "460000000002", Category = "Периферия", Price = 1500, Quantity = 25, MinStock = 5, CreatedAt = DateTime.Now }
        );
    }
}