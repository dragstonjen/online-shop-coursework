using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;

namespace OnlineShop.Web.Models;

[Table("Categories")]
public class Category
{
    [Key, Column("CategoryID")]
    public int CategoryId { get; set; }

    [Required, MaxLength(80)]
    public string CategoryName { get; set; } = string.Empty;

    [Required, MaxLength(80)]
    public string Slug { get; set; } = string.Empty;

    [MaxLength(300)]
    public string? Description { get; set; }

    [JsonIgnore]
    public ICollection<Product> Products { get; set; } = new List<Product>();
}

[Table("Brands")]
public class Brand
{
    [Key, Column("BrandID")]
    public int BrandId { get; set; }

    [Required, MaxLength(80)]
    public string BrandName { get; set; } = string.Empty;

    [Required, MaxLength(60)]
    public string Country { get; set; } = string.Empty;

    [MaxLength(150)]
    public string? Website { get; set; }

    [JsonIgnore]
    public ICollection<Product> Products { get; set; } = new List<Product>();
}

[Table("Customers")]
public class Customer
{
    [Key, Column("CustomerID")]
    public int CustomerId { get; set; }

    [Required, MaxLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required, MaxLength(120)]
    public string Email { get; set; } = string.Empty;

    [Required, MaxLength(20)]
    public string Phone { get; set; } = string.Empty;

    [Required, MaxLength(60)]
    public string City { get; set; } = string.Empty;

    public DateTime RegisteredAt { get; set; } = DateTime.Now;

    [JsonIgnore]
    public ICollection<Order> Orders { get; set; } = new List<Order>();

    [JsonIgnore]
    public ICollection<Review> Reviews { get; set; } = new List<Review>();
}

[Table("Products")]
public class Product
{
    [Key, Column("ProductID")]
    public int ProductId { get; set; }

    [Required, MaxLength(30)]
    public string SKU { get; set; } = string.Empty;

    [Required, MaxLength(150)]
    public string ProductName { get; set; } = string.Empty;

    [Column("CategoryID")]
    public int CategoryId { get; set; }

    [Column("BrandID")]
    public int? BrandId { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal UnitPrice { get; set; }

    public int StockQuantity { get; set; }
    public int WarrantyMonths { get; set; } = 12;
    public bool IsActive { get; set; } = true;

    public Category? Category { get; set; }
    public Brand? Brand { get; set; }
    public ICollection<ProductSpec> Specs { get; set; } = new List<ProductSpec>();

    [JsonIgnore]
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    [JsonIgnore]
    public ICollection<Review> Reviews { get; set; } = new List<Review>();
}

[Table("ProductSpecs")]
public class ProductSpec
{
    [Key, Column("SpecID")]
    public int SpecId { get; set; }

    [Column("ProductID")]
    public int ProductId { get; set; }

    [Required, MaxLength(80)]
    public string SpecName { get; set; } = string.Empty;

    [Required, MaxLength(200)]
    public string SpecValue { get; set; } = string.Empty;

    [JsonIgnore]
    public Product? Product { get; set; }
}

[Table("Orders")]
public class Order
{
    [Key, Column("OrderID")]
    public int OrderId { get; set; }

    [Required, MaxLength(25)]
    public string OrderNumber { get; set; } = string.Empty;

    [Column("CustomerID")]
    public int CustomerId { get; set; }

    public DateTime OrderDate { get; set; } = DateTime.Now;

    [Required, MaxLength(20)]
    public string Status { get; set; } = "Нове";

    [Required, MaxLength(25)]
    public string PaymentMethod { get; set; } = "Картка";

    [Required, MaxLength(200)]
    public string DeliveryAddress { get; set; } = string.Empty;

    [Column(TypeName = "decimal(12,2)")]
    public decimal TotalAmount { get; set; }

    public Customer? Customer { get; set; }
    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
}

[Table("OrderItems")]
public class OrderItem
{
    [Key, Column("OrderItemID")]
    public int OrderItemId { get; set; }

    [Column("OrderID")]
    public int OrderId { get; set; }

    [Column("ProductID")]
    public int ProductId { get; set; }

    public int Quantity { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal UnitPrice { get; set; }

    [Column(TypeName = "decimal(5,2)")]
    public decimal DiscountPercent { get; set; }

    [JsonIgnore]
    public Order? Order { get; set; }
    public Product? Product { get; set; }
}

[Table("Reviews")]
public class Review
{
    [Key, Column("ReviewID")]
    public int ReviewId { get; set; }

    [Column("ProductID")]
    public int ProductId { get; set; }

    [Column("CustomerID")]
    public int? CustomerId { get; set; }

    public byte Rating { get; set; }

    [MaxLength(500)]
    public string? Comment { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public Product? Product { get; set; }
    public Customer? Customer { get; set; }
}

public class OnlineShopDbContext(DbContextOptions<OnlineShopDbContext> options) : DbContext(options)
{
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Brand> Brands => Set<Brand>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<ProductSpec> ProductSpecs => Set<ProductSpec>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<Review> Reviews => Set<Review>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>()
            .HasOne(p => p.Category).WithMany(c => c.Products).HasForeignKey(p => p.CategoryId);
        modelBuilder.Entity<Product>()
            .HasOne(p => p.Brand).WithMany(b => b.Products).HasForeignKey(p => p.BrandId).OnDelete(DeleteBehavior.SetNull);
        modelBuilder.Entity<ProductSpec>()
            .HasOne(s => s.Product).WithMany(p => p.Specs).HasForeignKey(s => s.ProductId).OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<Order>()
            .HasOne(o => o.Customer).WithMany(c => c.Orders).HasForeignKey(o => o.CustomerId);
        modelBuilder.Entity<OrderItem>()
            .HasOne(oi => oi.Order).WithMany(o => o.Items).HasForeignKey(oi => oi.OrderId).OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<OrderItem>()
            .HasOne(oi => oi.Product).WithMany(p => p.OrderItems).HasForeignKey(oi => oi.ProductId);
        modelBuilder.Entity<Review>()
            .HasOne(r => r.Product).WithMany(p => p.Reviews).HasForeignKey(r => r.ProductId).OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<Review>()
            .HasOne(r => r.Customer).WithMany(c => c.Reviews).HasForeignKey(r => r.CustomerId).OnDelete(DeleteBehavior.SetNull);
    }
}
