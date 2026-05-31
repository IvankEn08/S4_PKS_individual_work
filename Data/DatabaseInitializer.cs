using FinishedGoodsSalesApp.Models;
using FinishedGoodsSalesApp.Services;
using Microsoft.EntityFrameworkCore;

namespace FinishedGoodsSalesApp.Data;

public static class DatabaseInitializer
{
    private static readonly ProductSeed[] ProductSeeds =
    [
        new("Ноутбук офисный", "Наушники", 2900m, 4300m, "Нормально слышно, микрофон не шипит, для доты пойдет."),
        new("Монитор 27 дюймов", "Мышка", 1800m, 2700m, "Не срывает, клики бодрые, рука не устает."),
        new("Клавиатура беспроводная", "Клава", 2400m, 3600m, "Без лишних понтов, печатать и играть удобно."),
        new("МФУ лазерное", "Монитор", 14200m, 18900m, "Картинка приятная, глаза после пары каток не выпадают."),
        new("Сетевой накопитель", "Вебка", 3100m, 4600m, "Созвоны переживет, лицо видно, фон не превращает в кашу.")
    ];

    private static readonly CustomerSeed[] CustomerSeeds =
    [
        new("Альфа Снаб", "Мишаня", "+7 900 111-22-33", "Мишаня", "самовывоз, как договорились"),
        new("Вектор Маркет", "Санёк", "+7 900 222-33-44", "Санёк", "завезти вечером, лучше после работы"),
        new("Склад Плюс", "Серый", "+7 900 333-44-55", "Серый", "адрес скинет перед доставкой")
    ];

    private static readonly DiscountSeed[] DiscountSeeds =
    [
        new("Стартовая скидка", "За пару штук", 2, 5000m, 2m),
        new("Крупная закупка", "Нормально набрал", 5, 15000m, 5.5m),
        new("Партнерская партия", "Опт без вопросов", 10, 60000m, 9m),
        new(null, "Забрал почти все", 20, 150000m, 14m)
    ];

    public static async Task InitializeAsync(AppDbContext db)
    {
        await db.Database.EnsureCreatedAsync();

        await EnsureUsersAsync(db);
        await EnsureProductsAsync(db);
        await EnsureCustomersAsync(db);
        await EnsureDiscountRulesAsync(db);
        await db.SaveChangesAsync();

        if (!await db.Sales.AnyAsync())
        {
            await CreateInitialSalesAsync(db);
        }

        await EnsureSaleForSeryiAsync(db);
        await RefreshSalePricesAndDiscountsAsync(db);
    }

    private static async Task EnsureUsersAsync(AppDbContext db)
    {
        if (await db.Users.AnyAsync())
        {
            return;
        }

        db.Users.AddRange(
            new AppUser
            {
                UserName = "admin",
                PasswordHash = PasswordHasher.Hash("admin123"),
                Role = AppRoles.Admin,
                CreatedAt = DateTime.UtcNow
            },
            new AppUser
            {
                UserName = "user",
                PasswordHash = PasswordHasher.Hash("user123"),
                Role = AppRoles.User,
                CreatedAt = DateTime.UtcNow
            });
    }

    private static async Task EnsureProductsAsync(AppDbContext db)
    {
        var products = await db.Products.OrderBy(product => product.Id).ToListAsync();

        for (var index = 0; index < ProductSeeds.Length; index++)
        {
            var seed = ProductSeeds[index];
            var product = products.FirstOrDefault(item => item.Name == seed.OldName)
                ?? products.FirstOrDefault(item => item.Name == seed.Name)
                ?? (index < products.Count ? products[index] : null);

            if (product is null)
            {
                db.Products.Add(new Product
                {
                    Name = seed.Name,
                    WholesalePrice = seed.WholesalePrice,
                    RetailPrice = seed.RetailPrice,
                    Description = seed.Description
                });
                continue;
            }

            product.Name = seed.Name;
            product.WholesalePrice = seed.WholesalePrice;
            product.RetailPrice = seed.RetailPrice;
            product.Description = seed.Description;
        }
    }

    private static async Task EnsureCustomersAsync(AppDbContext db)
    {
        var customers = await db.Customers.OrderBy(customer => customer.Id).ToListAsync();

        for (var index = 0; index < CustomerSeeds.Length; index++)
        {
            var seed = CustomerSeeds[index];
            var customer = customers.FirstOrDefault(item => item.Name == seed.OldName)
                ?? customers.FirstOrDefault(item => item.Name == seed.Name)
                ?? (index < customers.Count ? customers[index] : null);

            if (customer is null)
            {
                db.Customers.Add(new Customer
                {
                    Name = seed.Name,
                    Phone = seed.Phone,
                    ContactPerson = seed.ContactPerson,
                    Address = seed.Address
                });
                continue;
            }

            customer.Name = seed.Name;
            customer.Phone = seed.Phone;
            customer.ContactPerson = seed.ContactPerson;
            customer.Address = seed.Address;
        }
    }

    private static async Task EnsureDiscountRulesAsync(AppDbContext db)
    {
        var rules = await db.DiscountRules.OrderBy(rule => rule.Id).ToListAsync();

        for (var index = 0; index < DiscountSeeds.Length; index++)
        {
            var seed = DiscountSeeds[index];
            var rule = rules.FirstOrDefault(item => item.Name == seed.OldName)
                ?? rules.FirstOrDefault(item => item.Name == seed.Name)
                ?? (index < rules.Count ? rules[index] : null);

            if (rule is null)
            {
                db.DiscountRules.Add(new DiscountRule
                {
                    Name = seed.Name,
                    MinQuantity = seed.MinQuantity,
                    MinAmount = seed.MinAmount,
                    DiscountPercent = seed.DiscountPercent
                });
                continue;
            }

            rule.Name = seed.Name;
            rule.MinQuantity = seed.MinQuantity;
            rule.MinAmount = seed.MinAmount;
            rule.DiscountPercent = seed.DiscountPercent;
        }
    }

    private static async Task CreateInitialSalesAsync(AppDbContext db)
    {
        var products = await db.Products.OrderBy(product => product.Id).ToListAsync();
        var customers = await db.Customers.OrderBy(customer => customer.Id).ToListAsync();
        var rules = await db.DiscountRules.ToListAsync();

        var firstSale = CreateSale(
            customers[0].Id,
            DateTime.Today.AddDays(-12),
            true,
            rules,
            (products[0], 3),
            (products[1], 6),
            (products[3], 2));

        var secondSale = CreateSale(
            customers[1].Id,
            DateTime.Today.AddDays(-5),
            false,
            rules,
            (products[2], 12),
            (products[4], 1));

        db.Sales.AddRange(firstSale, secondSale);
        await db.SaveChangesAsync();
    }

    private static async Task EnsureSaleForSeryiAsync(AppDbContext db)
    {
        var seryi = await db.Customers.FirstOrDefaultAsync(customer => customer.Name == "Серый");
        if (seryi is null || await db.Sales.AnyAsync(sale => sale.CustomerId == seryi.Id))
        {
            return;
        }

        var products = await db.Products.OrderBy(product => product.Id).ToListAsync();
        var rules = await db.DiscountRules.ToListAsync();

        var sale = CreateSale(
            seryi.Id,
            DateTime.Today.AddDays(-2),
            false,
            rules,
            (products[0], 2),
            (products[2], 1),
            (products[4], 1));

        db.Sales.Add(sale);
        await db.SaveChangesAsync();
    }

    private static async Task RefreshSalePricesAndDiscountsAsync(AppDbContext db)
    {
        var rules = await db.DiscountRules.AsNoTracking().ToListAsync();
        var sales = await db.Sales
            .Include(sale => sale.Items)
            .ThenInclude(item => item.Product)
            .ToListAsync();

        foreach (var sale in sales)
        {
            foreach (var item in sale.Items)
            {
                if (item.Product is null)
                {
                    continue;
                }

                item.UnitPrice = SalePricingService.GetUnitPrice(item.Product, sale.IsWholesaleSale);
                item.LineTotal = item.UnitPrice * item.Quantity;
            }

            sale.DiscountPercent = SalePricingService.CalculateDiscountPercent(
                rules,
                sale.TotalQuantity,
                sale.Subtotal);
        }

        await db.SaveChangesAsync();
    }

    private static Sale CreateSale(
        int customerId,
        DateTime saleDate,
        bool isWholesaleSale,
        IReadOnlyCollection<DiscountRule> rules,
        params (Product Product, int Quantity)[] items)
    {
        var sale = new Sale
        {
            CustomerId = customerId,
            SaleDate = saleDate,
            IsWholesaleSale = isWholesaleSale
        };

        foreach (var (product, quantity) in items)
        {
            var unitPrice = SalePricingService.GetUnitPrice(product, isWholesaleSale);
            sale.Items.Add(new SaleItem
            {
                ProductId = product.Id,
                Quantity = quantity,
                UnitPrice = unitPrice,
                LineTotal = unitPrice * quantity
            });
        }

        sale.DiscountPercent = SalePricingService.CalculateDiscountPercent(
            rules,
            sale.TotalQuantity,
            sale.Subtotal);

        return sale;
    }

    private sealed record ProductSeed(
        string OldName,
        string Name,
        decimal WholesalePrice,
        decimal RetailPrice,
        string Description);

    private sealed record CustomerSeed(
        string OldName,
        string Name,
        string Phone,
        string ContactPerson,
        string Address);

    private sealed record DiscountSeed(
        string? OldName,
        string Name,
        int MinQuantity,
        decimal MinAmount,
        decimal DiscountPercent);
}
