using FinishedGoodsSalesApp.Data;
using FinishedGoodsSalesApp.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace FinishedGoodsSalesApp.Controllers;

[Authorize]
public class QueriesController : Controller
{
    private readonly AppDbContext _db;

    public QueriesController(AppDbContext db)
    {
        _db = db;
    }

    public IActionResult Index()
    {
        return View();
    }

    public async Task<IActionResult> SalesByPeriod(SalesByPeriodViewModel model)
    {
        await FillCustomerListAsync(model.CustomerId);

        var query = ApplyDateRange(_db.Sales.AsNoTracking(), model.StartDate, model.EndDate);
        if (model.CustomerId.HasValue)
        {
            query = query.Where(sale => sale.CustomerId == model.CustomerId.Value);
        }

        model.Results = await query
            .OrderByDescending(sale => sale.SaleDate)
            .Select(sale => new SaleListRow
            {
                Id = sale.Id,
                SaleDate = sale.SaleDate,
                CustomerName = sale.Customer!.Name,
                IsWholesaleSale = sale.IsWholesaleSale,
                TotalQuantity = sale.Items.Sum(item => item.Quantity),
                Subtotal = sale.Items.Sum(item => item.LineTotal),
                DiscountPercent = sale.DiscountPercent,
                TotalAmount = sale.Items.Sum(item => item.LineTotal) * (1 - sale.DiscountPercent / 100m)
            })
            .ToListAsync();

        return View(model);
    }

    public async Task<IActionResult> ProductRevenue(ProductRevenueViewModel model)
    {
        await FillProductListAsync(model.ProductId);

        var query = _db.SaleItems.AsNoTracking();
        query = ApplyDateRange(query, model.StartDate, model.EndDate);

        if (model.ProductId.HasValue)
        {
            query = query.Where(item => item.ProductId == model.ProductId.Value);
        }

        model.Results = await query
            .GroupBy(item => item.Product!.Name)
            .Select(group => new ProductRevenueRow
            {
                ProductName = group.Key,
                Quantity = group.Sum(item => item.Quantity),
                Revenue = group.Sum(item => item.LineTotal * (1 - item.Sale!.DiscountPercent / 100m))
            })
            .OrderByDescending(row => row.Revenue)
            .ToListAsync();

        return View(model);
    }

    public async Task<IActionResult> CustomersByProduct(CustomersByProductViewModel model)
    {
        await FillProductListAsync(model.ProductId);

        var query = _db.SaleItems.AsNoTracking();
        query = ApplyDateRange(query, model.StartDate, model.EndDate);

        if (model.ProductId.HasValue)
        {
            query = query.Where(item => item.ProductId == model.ProductId.Value);
        }

        model.Results = await query
            .GroupBy(item => new
            {
                item.Sale!.Customer!.Name,
                item.Sale.Customer.Phone,
                ProductName = item.Product!.Name
            })
            .Select(group => new CustomerProductRow
            {
                CustomerName = group.Key.Name,
                Phone = group.Key.Phone,
                ProductName = group.Key.ProductName,
                Quantity = group.Sum(item => item.Quantity),
                LastSaleDate = group.Max(item => item.Sale!.SaleDate)
            })
            .OrderBy(row => row.CustomerName)
            .ThenBy(row => row.ProductName)
            .ToListAsync();

        return View(model);
    }

    public async Task<IActionResult> DiscountUsage(DiscountUsageViewModel model)
    {
        var query = ApplyDateRange(_db.Sales.AsNoTracking(), model.StartDate, model.EndDate)
            .Where(sale => sale.DiscountPercent > 0);

        if (model.MinDiscountPercent.HasValue)
        {
            query = query.Where(sale => sale.DiscountPercent >= model.MinDiscountPercent.Value);
        }

        model.Results = await query
            .OrderByDescending(sale => sale.SaleDate)
            .Select(sale => new DiscountUsageRow
            {
                SaleId = sale.Id,
                SaleDate = sale.SaleDate,
                CustomerName = sale.Customer!.Name,
                DiscountPercent = sale.DiscountPercent,
                DiscountAmount = sale.Items.Sum(item => item.LineTotal) * sale.DiscountPercent / 100m,
                TotalAmount = sale.Items.Sum(item => item.LineTotal) * (1 - sale.DiscountPercent / 100m)
            })
            .ToListAsync();

        return View(model);
    }

    public async Task<IActionResult> CustomerTotals(CustomerTotalsViewModel model)
    {
        var query = ApplyDateRange(_db.Sales.AsNoTracking(), model.StartDate, model.EndDate);

        var results = query
            .GroupBy(sale => new { sale.Customer!.Name, sale.Customer.Phone })
            .Select(group => new CustomerTotalRow
            {
                CustomerName = group.Key.Name,
                Phone = group.Key.Phone,
                SalesCount = group.Count(),
                Quantity = group.SelectMany(sale => sale.Items).Sum(item => item.Quantity),
                TotalAmount = group.Sum(sale => sale.Items.Sum(item => item.LineTotal) * (1 - sale.DiscountPercent / 100m))
            });

        if (model.MinAmount.HasValue)
        {
            results = results.Where(row => row.TotalAmount >= model.MinAmount.Value);
        }

        model.Results = await results
            .OrderByDescending(row => row.TotalAmount)
            .ToListAsync();

        return View(model);
    }

    private async Task FillCustomerListAsync(int? selectedId)
    {
        var customers = await _db.Customers
            .OrderBy(customer => customer.Name)
            .ToListAsync();

        ViewBag.Customers = new SelectList(customers, "Id", "Name", selectedId);
    }

    private async Task FillProductListAsync(int? selectedId)
    {
        var products = await _db.Products
            .OrderBy(product => product.Name)
            .ToListAsync();

        ViewBag.Products = new SelectList(products, "Id", "Name", selectedId);
    }

    private static IQueryable<Models.Sale> ApplyDateRange(
        IQueryable<Models.Sale> query,
        DateTime? startDate,
        DateTime? endDate)
    {
        if (startDate.HasValue)
        {
            query = query.Where(sale => sale.SaleDate >= startDate.Value.Date);
        }

        if (endDate.HasValue)
        {
            var nextDate = endDate.Value.Date.AddDays(1);
            query = query.Where(sale => sale.SaleDate < nextDate);
        }

        return query;
    }

    private static IQueryable<Models.SaleItem> ApplyDateRange(
        IQueryable<Models.SaleItem> query,
        DateTime? startDate,
        DateTime? endDate)
    {
        if (startDate.HasValue)
        {
            query = query.Where(item => item.Sale!.SaleDate >= startDate.Value.Date);
        }

        if (endDate.HasValue)
        {
            var nextDate = endDate.Value.Date.AddDays(1);
            query = query.Where(item => item.Sale!.SaleDate < nextDate);
        }

        return query;
    }
}
