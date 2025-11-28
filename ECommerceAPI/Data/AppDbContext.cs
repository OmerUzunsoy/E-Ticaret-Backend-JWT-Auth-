using Microsoft.EntityFrameworkCore;
using ECommerceAPI.Models;

namespace ECommerceAPI.Data;

/// <summary>
/// E-Ticaret veritabanı context'i
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }
    
    public DbSet<User> Users { get; set; }
    public DbSet<Product> Products { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        // Kullanıcı adı benzersiz olmalı
        modelBuilder.Entity<User>()
            .HasIndex(u => u.Username)
            .IsUnique();
        
        // Başlangıç verileri (Seed Data)
        // Admin kullanıcısı - Şifre: admin123 (BCrypt hash)
        modelBuilder.Entity<User>().HasData(
            new User 
            { 
                Id = 1, 
                Username = "admin", 
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"),
                Role = "Admin",
                CreatedAt = DateTime.UtcNow
            }
        );
        
        // Örnek ürünler
        modelBuilder.Entity<Product>().HasData(
            new Product { Id = 1, Name = "iPhone 15 Pro", Price = 64999.99m, Stock = 50, CreatedAt = DateTime.UtcNow },
            new Product { Id = 2, Name = "MacBook Air M3", Price = 54999.99m, Stock = 30, CreatedAt = DateTime.UtcNow },
            new Product { Id = 3, Name = "AirPods Pro 2", Price = 9999.99m, Stock = 100, CreatedAt = DateTime.UtcNow },
            new Product { Id = 4, Name = "Apple Watch Series 9", Price = 17999.99m, Stock = 75, CreatedAt = DateTime.UtcNow }
        );
    }
}
