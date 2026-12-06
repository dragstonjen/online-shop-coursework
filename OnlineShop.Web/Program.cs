using Microsoft.EntityFrameworkCore;
using OnlineShop.Web.Models;

var builder = WebApplication.CreateBuilder(args);

var connStr = builder.Configuration.GetConnectionString("OnlineShopConnection")
    ?? @"Server=.\SQLEXPRESS;Database=OnlineShop_Drahoi_TCR31;Trusted_Connection=True;TrustServerCertificate=True;";

builder.Services.AddDbContext<OnlineShopDbContext>(opt => opt.UseSqlServer(connStr));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new()
    {
        Title = "ІС «Онлайн-магазин» — Курсова робота (Варіант 2, Драгой Є. І., ТЦР-31)",
        Version = "v1",
        Description = "Повнофункціональна інформаційна система онлайн-магазину електроніки на базі ASP.NET Core 8, Entity Framework Core ORM та MS SQL Server 2022. Підтримує CRUD над 7 сутностями та 7 інформаційно-пошукових і зведених запитів."
    });
});

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();
app.UseSwagger();
app.UseSwaggerUI();

// ============================================================================
// 1. CRUD ОПЕРАЦІЇ НАД ОСНОВНИМИ СУТНОСТЯМИ ПРЕДМЕТНОЇ ОБЛАСТІ (7 СУТНОСТЕЙ)
// ============================================================================

var crud = app.MapGroup("/api").WithTags("CRUD операції над сутностями БД");

// --- Categories CRUD ---
crud.MapGet("/categories", async (OnlineShopDbContext db) =>
    await db.Categories.AsNoTracking().OrderBy(c => c.CategoryId).ToListAsync());

crud.MapPost("/categories", async (Category input, OnlineShopDbContext db) =>
{
    db.Categories.Add(input);
    await db.SaveChangesAsync();
    return Results.Created($"/api/categories/{input.CategoryId}", input);
});

crud.MapPut("/categories/{id:int}", async (int id, Category input, OnlineShopDbContext db) =>
{
    var entity = await db.Categories.FindAsync(id);
    if (entity is null) return Results.NotFound();
    entity.CategoryName = input.CategoryName;
    entity.Slug = input.Slug;
    entity.Description = input.Description;
    await db.SaveChangesAsync();
    return Results.Ok(entity);
});

crud.MapDelete("/categories/{id:int}", async (int id, OnlineShopDbContext db) =>
{
    var entity = await db.Categories.FindAsync(id);
    if (entity is null) return Results.NotFound();
    db.Categories.Remove(entity);
    await db.SaveChangesAsync();
    return Results.NoContent();
});

// --- Brands CRUD ---
crud.MapGet("/brands", async (OnlineShopDbContext db) =>
    await db.Brands.AsNoTracking().OrderBy(b => b.BrandId).ToListAsync());

crud.MapPost("/brands", async (Brand input, OnlineShopDbContext db) =>
{
    db.Brands.Add(input);
    await db.SaveChangesAsync();
    return Results.Created($"/api/brands/{input.BrandId}", input);
});

crud.MapPut("/brands/{id:int}", async (int id, Brand input, OnlineShopDbContext db) =>
{
    var entity = await db.Brands.FindAsync(id);
    if (entity is null) return Results.NotFound();
    entity.BrandName = input.BrandName;
    entity.Country = input.Country;
    entity.Website = input.Website;
    await db.SaveChangesAsync();
    return Results.Ok(entity);
});

crud.MapDelete("/brands/{id:int}", async (int id, OnlineShopDbContext db) =>
{
    var entity = await db.Brands.FindAsync(id);
    if (entity is null) return Results.NotFound();
    db.Brands.Remove(entity);
    await db.SaveChangesAsync();
    return Results.NoContent();
});

// --- Products CRUD ---
crud.MapGet("/products", async (OnlineShopDbContext db) =>
    await db.Products.AsNoTracking()
        .Include(p => p.Category)
        .Include(p => p.Brand)
        .Include(p => p.Specs)
        .OrderBy(p => p.ProductId)
        .ToListAsync());

crud.MapGet("/products/{id:int}", async (int id, OnlineShopDbContext db) =>
{
    var prod = await db.Products.AsNoTracking()
        .Include(p => p.Category)
        .Include(p => p.Brand)
        .Include(p => p.Specs)
        .FirstOrDefaultAsync(p => p.ProductId == id);
    return prod is null ? Results.NotFound() : Results.Ok(prod);
});

crud.MapPost("/products", async (ProductUpsertDto dto, OnlineShopDbContext db) =>
{
    var entity = new Product
    {
        SKU = dto.SKU,
        ProductName = dto.ProductName,
        CategoryId = dto.CategoryId,
        BrandId = dto.BrandId,
        UnitPrice = dto.UnitPrice,
        StockQuantity = dto.StockQuantity,
        WarrantyMonths = dto.WarrantyMonths,
        IsActive = true
    };
    db.Products.Add(entity);
    await db.SaveChangesAsync();
    return Results.Created($"/api/products/{entity.ProductId}", entity);
});

crud.MapPut("/products/{id:int}", async (int id, ProductUpsertDto dto, OnlineShopDbContext db) =>
{
    var entity = await db.Products.FindAsync(id);
    if (entity is null) return Results.NotFound();
    entity.SKU = dto.SKU;
    entity.ProductName = dto.ProductName;
    entity.CategoryId = dto.CategoryId;
    entity.BrandId = dto.BrandId;
    entity.UnitPrice = dto.UnitPrice;
    entity.StockQuantity = dto.StockQuantity;
    entity.WarrantyMonths = dto.WarrantyMonths;
    await db.SaveChangesAsync();
    return Results.Ok(entity);
});

crud.MapDelete("/products/{id:int}", async (int id, OnlineShopDbContext db) =>
{
    var entity = await db.Products.FindAsync(id);
    if (entity is null) return Results.NotFound();
    db.Products.Remove(entity);
    await db.SaveChangesAsync();
    return Results.NoContent();
});

// --- Customers CRUD ---
crud.MapGet("/customers", async (OnlineShopDbContext db) =>
    await db.Customers.AsNoTracking().OrderBy(c => c.CustomerId).ToListAsync());

crud.MapPost("/customers", async (Customer input, OnlineShopDbContext db) =>
{
    input.RegisteredAt = DateTime.Now;
    db.Customers.Add(input);
    await db.SaveChangesAsync();
    return Results.Created($"/api/customers/{input.CustomerId}", input);
});

crud.MapPut("/customers/{id:int}", async (int id, Customer input, OnlineShopDbContext db) =>
{
    var entity = await db.Customers.FindAsync(id);
    if (entity is null) return Results.NotFound();
    entity.FullName = input.FullName;
    entity.Email = input.Email;
    entity.Phone = input.Phone;
    entity.City = input.City;
    await db.SaveChangesAsync();
    return Results.Ok(entity);
});

crud.MapDelete("/customers/{id:int}", async (int id, OnlineShopDbContext db) =>
{
    var entity = await db.Customers.FindAsync(id);
    if (entity is null) return Results.NotFound();
    db.Customers.Remove(entity);
    await db.SaveChangesAsync();
    return Results.NoContent();
});

// --- Orders CRUD ---
crud.MapGet("/orders", async (OnlineShopDbContext db) =>
    await db.Orders.AsNoTracking()
        .Include(o => o.Customer)
        .Include(o => o.Items).ThenInclude(i => i.Product)
        .OrderByDescending(o => o.OrderDate)
        .ToListAsync());

crud.MapPost("/orders", async (CreateOrderDto dto, OnlineShopDbContext db) =>
{
    var product = await db.Products.FindAsync(dto.ProductId);
    if (product is null) return Results.BadRequest("Товар не знайдено.");

    decimal total = Math.Round(product.UnitPrice * dto.Quantity, 2);
    var order = new Order
    {
        OrderNumber = $"ORD-{DateTime.Now:yyyyMMdd-HHmmss}",
        CustomerId = dto.CustomerId,
        OrderDate = DateTime.Now,
        Status = "Нове",
        PaymentMethod = dto.PaymentMethod,
        DeliveryAddress = dto.DeliveryAddress,
        TotalAmount = total,
        Items =
        {
            new OrderItem
            {
                ProductId = product.ProductId,
                Quantity = dto.Quantity,
                UnitPrice = product.UnitPrice,
                DiscountPercent = 0m
            }
        }
    };
    db.Orders.Add(order);
    await db.SaveChangesAsync();
    return Results.Created($"/api/orders/{order.OrderId}", order);
});

crud.MapPut("/orders/{id:int}/status", async (int id, UpdateOrderStatusDto dto, OnlineShopDbContext db) =>
{
    var order = await db.Orders.FindAsync(id);
    if (order is null) return Results.NotFound();
    order.Status = dto.Status;
    await db.SaveChangesAsync();
    return Results.Ok(order);
});

crud.MapDelete("/orders/{id:int}", async (int id, OnlineShopDbContext db) =>
{
    var order = await db.Orders.FindAsync(id);
    if (order is null) return Results.NotFound();
    db.Orders.Remove(order);
    await db.SaveChangesAsync();
    return Results.NoContent();
});

// --- Reviews CRUD ---
crud.MapGet("/reviews", async (OnlineShopDbContext db) =>
    await db.Reviews.AsNoTracking()
        .Include(r => r.Product)
        .Include(r => r.Customer)
        .OrderByDescending(r => r.CreatedAt)
        .Select(r => new
        {
            r.ReviewId,
            r.ProductId,
            ProductName = r.Product != null ? r.Product.ProductName : "",
            r.CustomerId,
            CustomerName = r.Customer != null ? r.Customer.FullName : "Анонім",
            r.Rating,
            r.Comment,
            r.CreatedAt
        })
        .ToListAsync());

crud.MapPost("/reviews", async (CreateReviewDto dto, OnlineShopDbContext db) =>
{
    var rev = new Review
    {
        ProductId = dto.ProductId,
        CustomerId = dto.CustomerId,
        Rating = dto.Rating,
        Comment = dto.Comment,
        CreatedAt = DateTime.Now
    };
    db.Reviews.Add(rev);
    await db.SaveChangesAsync();
    return Results.Created($"/api/reviews/{rev.ReviewId}", rev);
});

crud.MapDelete("/reviews/{id:int}", async (int id, OnlineShopDbContext db) =>
{
    var rev = await db.Reviews.FindAsync(id);
    if (rev is null) return Results.NotFound();
    db.Reviews.Remove(rev);
    await db.SaveChangesAsync();
    return Results.NoContent();
});

// ============================================================================
// 2. ІНФОРМАЦІЙНО-ПОШУКОВІ ТА АНАЛІТИЧНІ ЗАПИТИ (7 ЗАПИТІВ: ПОШУК, АГРЕГАЦІЯ, PIVOT)
// ============================================================================

var queries = app.MapGroup("/api/queries").WithTags("Інформаційно-пошукові та аналітичні запити");

// Запит 1: Багатокритеріальний пошук і фільтрація каталогу товарів
queries.MapGet("/search-products", async (
    string? keyword,
    int? categoryId,
    int? brandId,
    decimal? minPrice,
    decimal? maxPrice,
    bool? inStockOnly,
    OnlineShopDbContext db) =>
{
    var q = db.Products.AsNoTracking()
        .Include(p => p.Category)
        .Include(p => p.Brand)
        .AsQueryable();

    if (!string.IsNullOrWhiteSpace(keyword))
        q = q.Where(p => p.ProductName.Contains(keyword) || p.SKU.Contains(keyword));
    if (categoryId.HasValue && categoryId.Value > 0)
        q = q.Where(p => p.CategoryId == categoryId.Value);
    if (brandId.HasValue && brandId.Value > 0)
        q = q.Where(p => p.BrandId == brandId.Value);
    if (minPrice.HasValue)
        q = q.Where(p => p.UnitPrice >= minPrice.Value);
    if (maxPrice.HasValue)
        q = q.Where(p => p.UnitPrice <= maxPrice.Value);
    if (inStockOnly == true)
        q = q.Where(p => p.StockQuantity > 0);

    var items = await q.OrderByDescending(p => p.UnitPrice)
        .Select(p => new
        {
            p.ProductId,
            p.SKU,
            p.ProductName,
            CategoryName = p.Category != null ? p.Category.CategoryName : "",
            BrandName = p.Brand != null ? p.Brand.BrandName : "Без бренду",
            p.UnitPrice,
            p.StockQuantity,
            p.WarrantyMonths,
            SpecsSummary = string.Join(" · ", p.Specs.OrderBy(s => s.SpecId).Take(3).Select(s => s.SpecName + ": " + s.SpecValue)),
            AvgRating = p.Reviews.Any() ? Math.Round(p.Reviews.Average(r => (double)r.Rating), 2) : (double?)null
        })
        .ToListAsync();

    return Results.Ok(items);
}).WithSummary("Запит 1: Багатокритеріальний пошук та фільтрація товарів каталогу");

// Запит 2: Агрегація доходів, кількості проданих одиниць і середньої ціни по категоріях
queries.MapGet("/category-revenue", async (OnlineShopDbContext db) =>
{
    var stats = await db.Categories.AsNoTracking()
        .Select(c => new
        {
            c.CategoryId,
            c.CategoryName,
            ProductsInCatalog = c.Products.Count(),
            TotalStockUnits = c.Products.Sum(p => (int?)p.StockQuantity) ?? 0,
            UnitsSold = c.Products.SelectMany(p => p.OrderItems).Sum(oi => (int?)oi.Quantity) ?? 0,
            TotalRevenue = c.Products.SelectMany(p => p.OrderItems)
                .Sum(oi => (decimal?)(oi.Quantity * oi.UnitPrice * (1m - oi.DiscountPercent / 100m))) ?? 0m,
            AvgCatalogPrice = Math.Round(c.Products.Average(p => (decimal?)p.UnitPrice) ?? 0m, 2)
        })
        .OrderByDescending(x => x.TotalRevenue)
        .ToListAsync();

    return Results.Ok(stats);
}).WithSummary("Запит 2: Агрегація продажів, складських залишків та доходів за категоріями");

// Запит 3: Зведена таблиця (PIVOT) виручки за містами клієнтів та способами оплати
queries.MapGet("/pivot-city-payment", async (OnlineShopDbContext db) =>
{
    var raw = await db.Orders.AsNoTracking()
        .Include(o => o.Customer)
        .GroupBy(o => o.Customer!.City)
        .Select(g => new
        {
            City = g.Key,
            OrdersCount = g.Count(),
            CardAmount = g.Where(o => o.PaymentMethod == "Картка").Sum(o => (decimal?)o.TotalAmount) ?? 0m,
            CodAmount = g.Where(o => o.PaymentMethod == "Післяплата").Sum(o => (decimal?)o.TotalAmount) ?? 0m,
            BankTransferAmount = g.Where(o => o.PaymentMethod == "Безготівковий").Sum(o => (decimal?)o.TotalAmount) ?? 0m,
            TotalAmount = g.Sum(o => o.TotalAmount)
        })
        .OrderByDescending(x => x.TotalAmount)
        .ToListAsync();

    return Results.Ok(raw);
}).WithSummary("Запит 3 (PIVOT): Зведена матриця виручки за містами у розрізі способів оплати");

// Запит 4: Рейтинг клієнтів за обсягом покупок (RFM-аналітика)
queries.MapGet("/top-customers", async (OnlineShopDbContext db) =>
{
    var list = await db.Customers.AsNoTracking()
        .Select(c => new
        {
            c.CustomerId,
            c.FullName,
            c.City,
            c.Email,
            OrdersCount = c.Orders.Count(),
            TotalSpent = c.Orders.Sum(o => (decimal?)o.TotalAmount) ?? 0m,
            LastOrderDate = c.Orders.Max(o => (DateTime?)o.OrderDate),
            ReviewsWritten = c.Reviews.Count()
        })
        .OrderByDescending(x => x.TotalSpent)
        .ToListAsync();

    return Results.Ok(list);
}).WithSummary("Запит 4: Рейтинговий аналіз покупців за сумою покупок та активністю");

// Запит 5: Аналіз репутації брендів і рейтингу товарів за відгуками
queries.MapGet("/brand-ratings", async (OnlineShopDbContext db) =>
{
    var brands = await db.Brands.AsNoTracking()
        .Select(b => new
        {
            b.BrandId,
            b.BrandName,
            b.Country,
            ModelsCount = b.Products.Count(),
            UnitsSold = b.Products.SelectMany(p => p.OrderItems).Sum(oi => (int?)oi.Quantity) ?? 0,
            ReviewsCount = b.Products.SelectMany(p => p.Reviews).Count(),
            AvgRating = b.Products.SelectMany(p => p.Reviews).Any()
                ? Math.Round(b.Products.SelectMany(p => p.Reviews).Average(r => (double)r.Rating), 2)
                : (double?)null
        })
        .OrderByDescending(x => x.UnitsSold)
        .ToListAsync();

    return Results.Ok(brands);
}).WithSummary("Запит 5: Аналіз брендів за продажами та середньою оцінкою клієнтів");

// Запит 6: Контроль критичних складських залишків та оцінка вартості складу
queries.MapGet("/low-stock", async (int? maxStock, OnlineShopDbContext db) =>
{
    int threshold = maxStock ?? 15;
    var items = await db.Products.AsNoTracking()
        .Include(p => p.Category)
        .Include(p => p.Brand)
        .Where(p => p.StockQuantity <= threshold)
        .OrderBy(p => p.StockQuantity)
        .Select(p => new
        {
            p.ProductId,
            p.SKU,
            p.ProductName,
            CategoryName = p.Category != null ? p.Category.CategoryName : "",
            BrandName = p.Brand != null ? p.Brand.BrandName : "",
            p.StockQuantity,
            p.UnitPrice,
            InventoryValue = p.StockQuantity * p.UnitPrice
        })
        .ToListAsync();

    return Results.Ok(new { Threshold = threshold, Items = items });
}).WithSummary("Запит 6: Контроль дефіцитних позицій складу (StockQuantity <= поріг)");

// Запит 7: Зведені KPI-показники інформаційної системи для панелі управління
queries.MapGet("/dashboard-summary", async (OnlineShopDbContext db) =>
{
    return Results.Ok(new
    {
        TotalProducts = await db.Products.CountAsync(),
        TotalCategories = await db.Categories.CountAsync(),
        TotalBrands = await db.Brands.CountAsync(),
        TotalCustomers = await db.Customers.CountAsync(),
        TotalOrders = await db.Orders.CountAsync(),
        TotalRevenue = await db.Orders.SumAsync(o => (decimal?)o.TotalAmount) ?? 0m,
        TotalInventoryValue = await db.Products.SumAsync(p => (decimal?)(p.UnitPrice * p.StockQuantity)) ?? 0m,
        AvgRating = Math.Round(await db.Reviews.AverageAsync(r => (double?)r.Rating) ?? 0.0, 2)
    });
}).WithSummary("Запит 7: Головні операційні KPI-показники онлайн-магазину");

app.Run();

public sealed record ProductUpsertDto(string SKU, string ProductName, int CategoryId, int? BrandId, decimal UnitPrice, int StockQuantity, int WarrantyMonths);
public sealed record CreateOrderDto(int CustomerId, int ProductId, int Quantity, string PaymentMethod, string DeliveryAddress);
public sealed record UpdateOrderStatusDto(string Status);
public sealed record CreateReviewDto(int ProductId, int? CustomerId, byte Rating, string? Comment);
