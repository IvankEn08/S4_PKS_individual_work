using System.Text.Json;
using System.Text.Encodings.Web;
using FinishedGoodsSalesApp.Data;
using FinishedGoodsSalesApp.Models;
using FinishedGoodsSalesApp.Models.ViewModels;
using FinishedGoodsSalesApp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace FinishedGoodsSalesApp.Controllers;

[Authorize]
public class JsonExchangeController : Controller
{
    private readonly AppDbContext _db;

    public JsonExchangeController(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index(JsonExchangeViewModel model)
    {
        await FillListsAsync(model.CustomerId, model.ProductId);
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Export(JsonExchangeViewModel model)
    {
        var query = _db.Sales
            .AsNoTracking()
            .Include(sale => sale.Customer)
            .Include(sale => sale.Items)
            .ThenInclude(item => item.Product)
            .AsQueryable();

        if (model.StartDate.HasValue)
        {
            query = query.Where(sale => sale.SaleDate >= model.StartDate.Value.Date);
        }

        if (model.EndDate.HasValue)
        {
            var nextDate = model.EndDate.Value.Date.AddDays(1);
            query = query.Where(sale => sale.SaleDate < nextDate);
        }

        if (model.CustomerId.HasValue)
        {
            query = query.Where(sale => sale.CustomerId == model.CustomerId.Value);
        }

        if (model.ProductId.HasValue)
        {
            query = query.Where(sale => sale.Items.Any(item => item.ProductId == model.ProductId.Value));
        }

        if (model.IsWholesaleSale.HasValue)
        {
            query = query.Where(sale => sale.IsWholesaleSale == model.IsWholesaleSale.Value);
        }

        var sales = await query
            .OrderBy(sale => sale.Customer!.Name)
            .ThenBy(sale => sale.SaleDate)
            .ToListAsync();

        var document = new SalesExportDocument
        {
            ExportedAt = DateTime.UtcNow,
            Filters = new SalesExportFilters
            {
                StartDate = model.StartDate,
                EndDate = model.EndDate,
                CustomerId = model.CustomerId,
                ProductId = model.ProductId,
                IsWholesaleSale = model.IsWholesaleSale
            },
            Customers = sales
                .GroupBy(sale => sale.Customer!)
                .Select(group => new CustomerExportDto
                {
                    CustomerCode = group.Key.Id,
                    Name = group.Key.Name,
                    Phone = group.Key.Phone,
                    ContactPerson = group.Key.ContactPerson,
                    Address = group.Key.Address,
                    Sales = group.Select(sale => new SaleExportDto
                    {
                        SaleCode = sale.Id,
                        SaleDate = sale.SaleDate,
                        IsWholesaleSale = sale.IsWholesaleSale,
                        DiscountPercent = sale.DiscountPercent,
                        Subtotal = sale.Subtotal,
                        DiscountAmount = sale.DiscountAmount,
                        TotalAmount = sale.TotalAmount,
                        Items = sale.Items
                            .OrderBy(item => item.Product!.Name)
                            .Select(item => new SaleItemExportDto
                            {
                                ProductCode = item.Product!.Id,
                                ProductName = item.Product.Name,
                                WholesalePrice = item.Product.WholesalePrice,
                                RetailPrice = item.Product.RetailPrice,
                                Description = item.Product.Description,
                                Quantity = item.Quantity,
                                UnitPrice = item.UnitPrice,
                                LineTotal = item.LineTotal
                            })
                            .ToList()
                    }).ToList()
                })
                .ToList()
        };

        var options = new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };
        var json = JsonSerializer.Serialize(document, options);
        var fileName = $"sales-export-{DateTime.Now:yyyyMMdd-HHmmss}.json";
        return File(System.Text.Encoding.UTF8.GetBytes(json), "application/json; charset=utf-8", fileName);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Import(IFormFile? jsonFile)
    {
        if (jsonFile is null || jsonFile.Length == 0)
        {
            TempData["Error"] = "Выберите JSON-файл для импорта.";
            return RedirectToAction(nameof(Index));
        }

        SalesExportDocument? document;
        try
        {
            await using var stream = jsonFile.OpenReadStream();
            document = await JsonSerializer.DeserializeAsync<SalesExportDocument>(
                stream,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }
        catch (JsonException)
        {
            TempData["Error"] = "Файл не соответствует ожидаемой структуре JSON.";
            return RedirectToAction(nameof(Index));
        }

        if (document is null)
        {
            TempData["Error"] = "Не удалось прочитать JSON-файл.";
            return RedirectToAction(nameof(Index));
        }

        await using var transaction = await _db.Database.BeginTransactionAsync();
        var importedSales = 0;

        foreach (var customerDto in document.Customers)
        {
            var customer = await _db.Customers
                .FirstOrDefaultAsync(item => item.Phone == customerDto.Phone || item.Name == customerDto.Name);

            if (customer is null)
            {
                customer = new Customer
                {
                    Name = customerDto.Name,
                    Phone = customerDto.Phone,
                    ContactPerson = customerDto.ContactPerson,
                    Address = customerDto.Address
                };
                _db.Customers.Add(customer);
            }
            else
            {
                customer.Name = customerDto.Name;
                customer.Phone = customerDto.Phone;
                customer.ContactPerson = customerDto.ContactPerson;
                customer.Address = customerDto.Address;
            }

            await _db.SaveChangesAsync();

            foreach (var saleDto in customerDto.Sales)
            {
                var sale = new Sale
                {
                    CustomerId = customer.Id,
                    SaleDate = saleDto.SaleDate.Date,
                    IsWholesaleSale = saleDto.IsWholesaleSale
                };

                foreach (var itemDto in saleDto.Items)
                {
                    var product = await _db.Products.FirstOrDefaultAsync(item => item.Name == itemDto.ProductName);
                    if (product is null)
                    {
                        product = new Product
                        {
                            Name = itemDto.ProductName,
                            WholesalePrice = itemDto.WholesalePrice,
                            RetailPrice = itemDto.RetailPrice,
                            Description = itemDto.Description
                        };
                        _db.Products.Add(product);
                        await _db.SaveChangesAsync();
                    }
                    else
                    {
                        product.WholesalePrice = itemDto.WholesalePrice;
                        product.RetailPrice = itemDto.RetailPrice;
                        product.Description = itemDto.Description;
                    }

                    var unitPrice = SalePricingService.GetUnitPrice(product, sale.IsWholesaleSale);
                    sale.Items.Add(new SaleItem
                    {
                        ProductId = product.Id,
                        Quantity = itemDto.Quantity,
                        UnitPrice = unitPrice,
                        LineTotal = unitPrice * itemDto.Quantity
                    });
                }

                if (sale.Items.Count > 0)
                {
                    var rules = await _db.DiscountRules.AsNoTracking().ToListAsync();
                    sale.DiscountPercent = SalePricingService.CalculateDiscountPercent(rules, sale.TotalQuantity, sale.Subtotal);
                    _db.Sales.Add(sale);
                    importedSales++;
                }
            }
        }

        await _db.SaveChangesAsync();
        await transaction.CommitAsync();

        TempData["Message"] = $"Импортировано сделок: {importedSales}.";
        return RedirectToAction(nameof(Index));
    }

    private async Task FillListsAsync(int? customerId, int? productId)
    {
        ViewBag.Customers = new SelectList(
            await _db.Customers.OrderBy(customer => customer.Name).ToListAsync(),
            "Id",
            "Name",
            customerId);
        ViewBag.Products = new SelectList(
            await _db.Products.OrderBy(product => product.Name).ToListAsync(),
            "Id",
            "Name",
            productId);
    }
}
