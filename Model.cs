using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;

public class OnlineShopContext : DbContext
{
    public DbSet<User> Users { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<ShoppingCart> ShoppingCarts { get; set; }
    public DbSet<CartItem> CartItems { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }

    public string DbPath { get; }

    public OnlineShopContext()
    {
        DbPath = @"C:\Users\Lenovo\AppData\Local\Microsoft\Microsoft SQL Server Local DB\Instances\MSSQLLocalDB\OnlineShop.mdf";

        // Asigură-te că folderul există pentru fișierul SQLite
        var folder = System.IO.Path.GetDirectoryName(DbPath);
        if (!System.IO.Directory.Exists(folder))
        {
            System.IO.Directory.CreateDirectory(folder);
        }
    }

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        options.UseSqlServer($@"Server=(localdb)\mssqllocaldb;AttachDbFilename={DbPath};Database=OnlineShop;Trusted_Connection=True;");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(150);

            // Populam tabelul de utilizatori cu cateva date initiale
            entity.HasData(
                new User { Id = 1, Name = "Alice Smith", Email = "alice.smith@example.com" },
                new User { Id = 2, Name = "Bob Johnson", Email = "bob.j@example.com" },
                new User { Id = 3, Name = "Diana Prince", Email = "diana.p@example.com" }
            );
        });

        // Model configurations
        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Price).HasColumnType("decimal(18,2)");

            // Populam catalogul de produse
            entity.HasData(
                new Product { Id = 1, Name = "Laptop Dell XPS 15", Price = 8500.00m },
                new Product { Id = 2, Name = "Monitor LG 27 inch 4K", Price = 1350.50m },
                new Product { Id = 3, Name = "Tastatură Mecanică Keychron", Price = 450.00m },
                new Product { Id = 4, Name = "Mouse Logitech MX Master 3", Price = 490.00m },
                new Product { Id = 5, Name = "Căști Sony WH-1000XM5", Price = 1600.00m },
                new Product { Id = 6, Name = "Căști In-Ear Apple AirPods Pro", Price = 1250.00m }
            );
        });

        modelBuilder.Entity<CartItem>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasOne(e => e.Product).WithMany().HasForeignKey(e => e.ProductId);
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.TotalAmount).HasColumnType("decimal(18,2)");
        });

        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasOne(e => e.Product).WithMany().HasForeignKey(e => e.ProductId);
            entity.Property(e => e.UnitPrice).HasColumnType("decimal(18,2)");
        });
    }
}