using FinishedGoodsSalesApp.Models;
using Microsoft.EntityFrameworkCore;

namespace FinishedGoodsSalesApp.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<AppUser> Users => Set<AppUser>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Sale> Sales => Set<Sale>();
    public DbSet<SaleItem> SaleItems => Set<SaleItem>();
    public DbSet<DiscountRule> DiscountRules => Set<DiscountRule>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<AppUser>()
            .HasIndex(user => user.UserName)
            .IsUnique();

        modelBuilder.Entity<Product>()
            .HasIndex(product => product.Name)
            .IsUnique();

        modelBuilder.Entity<Customer>()
            .HasIndex(customer => customer.Phone);

        modelBuilder.Entity<Product>()
            .Property(product => product.WholesalePrice)
            .HasPrecision(12, 2);

        modelBuilder.Entity<Product>()
            .Property(product => product.RetailPrice)
            .HasPrecision(12, 2);

        modelBuilder.Entity<Sale>()
            .Property(sale => sale.SaleDate)
            .HasColumnType("date");

        modelBuilder.Entity<Sale>()
            .Property(sale => sale.DiscountPercent)
            .HasPrecision(5, 2);

        modelBuilder.Entity<SaleItem>()
            .Property(item => item.UnitPrice)
            .HasPrecision(12, 2);

        modelBuilder.Entity<SaleItem>()
            .Property(item => item.LineTotal)
            .HasPrecision(12, 2);

        modelBuilder.Entity<DiscountRule>()
            .Property(rule => rule.MinAmount)
            .HasPrecision(12, 2);

        modelBuilder.Entity<DiscountRule>()
            .Property(rule => rule.DiscountPercent)
            .HasPrecision(5, 2);

        modelBuilder.Entity<Sale>()
            .HasOne(sale => sale.Customer)
            .WithMany(customer => customer.Sales)
            .HasForeignKey(sale => sale.CustomerId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<SaleItem>()
            .HasOne(item => item.Sale)
            .WithMany(sale => sale.Items)
            .HasForeignKey(item => item.SaleId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<SaleItem>()
            .HasOne(item => item.Product)
            .WithMany(product => product.SaleItems)
            .HasForeignKey(item => item.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
