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
public class SalesController : Controller
{
    private const int FormRowsCount = 6;
    private readonly AppDbContext _db;

    public SalesController(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var rows = await _db.Sales
            .AsNoTracking()
            .Include(sale => sale.Customer)
            .Include(sale => sale.Items)
            .OrderByDescending(sale => sale.SaleDate)
            .ThenByDescending(sale => sale.Id)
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

        return View(rows);
    }

    public async Task<IActionResult> Details(int id)
    {
        var sale = await _db.Sales
            .AsNoTracking()
            .Include(item => item.Customer)
            .Include(item => item.Items)
            .ThenInclude(item => item.Product)
            .FirstOrDefaultAsync(sale => sale.Id == id);

        return sale is null ? NotFound() : View(sale);
    }

    public async Task<IActionResult> Create()
    {
        var model = new SaleFormViewModel();
        EnsureFormRows(model);
        await FillListsAsync();
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SaleFormViewModel model)
    {
        var sale = await BuildSaleAsync(model, null);
        if (!ModelState.IsValid || sale is null)
        {
            EnsureFormRows(model);
            await FillListsAsync(model.CustomerId);
            return View(model);
        }

        _db.Sales.Add(sale);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Details), new { id = sale.Id });
    }

    public async Task<IActionResult> Edit(int id)
    {
        var sale = await _db.Sales
            .AsNoTracking()
            .Include(item => item.Items)
            .FirstOrDefaultAsync(item => item.Id == id);

        if (sale is null)
        {
            return NotFound();
        }

        var model = new SaleFormViewModel
        {
            Id = sale.Id,
            SaleDate = sale.SaleDate,
            CustomerId = sale.CustomerId,
            IsWholesaleSale = sale.IsWholesaleSale,
            Items = sale.Items
                .OrderBy(item => item.Id)
                .Select(item => new SaleItemFormViewModel
                {
                    Id = item.Id,
                    ProductId = item.ProductId,
                    Quantity = item.Quantity
                })
                .ToList()
        };

        EnsureFormRows(model);
        await FillListsAsync(model.CustomerId);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, SaleFormViewModel model)
    {
        if (id != model.Id)
        {
            return NotFound();
        }

        var sale = await _db.Sales
            .Include(item => item.Items)
            .FirstOrDefaultAsync(item => item.Id == id);

        if (sale is null)
        {
            return NotFound();
        }

        var preparedSale = await BuildSaleAsync(model, sale);
        if (!ModelState.IsValid || preparedSale is null)
        {
            EnsureFormRows(model);
            await FillListsAsync(model.CustomerId);
            return View(model);
        }

        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Details), new { id = sale.Id });
    }

    [Authorize(Roles = AppRoles.Admin)]
    public async Task<IActionResult> Delete(int id)
    {
        var sale = await _db.Sales
            .AsNoTracking()
            .Include(item => item.Customer)
            .Include(item => item.Items)
            .ThenInclude(item => item.Product)
            .FirstOrDefaultAsync(item => item.Id == id);

        return sale is null ? NotFound() : View(sale);
    }

    [HttpPost, ActionName("Delete")]
    [Authorize(Roles = AppRoles.Admin)]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var sale = await _db.Sales.FindAsync(id);
        if (sale is not null)
        {
            _db.Sales.Remove(sale);
            await _db.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task FillListsAsync(int? customerId = null)
    {
        var customers = await _db.Customers
            .OrderBy(customer => customer.Name)
            .ToListAsync();
        var products = await _db.Products
            .OrderBy(product => product.Name)
            .ToListAsync();

        ViewBag.Customers = new SelectList(customers, "Id", "Name", customerId);
        ViewBag.Products = new SelectList(products, "Id", "Name");
    }

    private static void EnsureFormRows(SaleFormViewModel model)
    {
        while (model.Items.Count < FormRowsCount)
        {
            model.Items.Add(new SaleItemFormViewModel());
        }
    }

    private async Task<Sale?> BuildSaleAsync(SaleFormViewModel model, Sale? existingSale)
    {
        var selectedItems = model.Items
            .Where(item => item.ProductId.HasValue || item.Quantity.HasValue)
            .ToList();

        if (selectedItems.Count == 0)
        {
            ModelState.AddModelError(string.Empty, "Добавьте хотя бы одну позицию сделки.");
            return null;
        }

        if (selectedItems.Any(item => !item.ProductId.HasValue || item.Quantity is null or <= 0))
        {
            ModelState.AddModelError(string.Empty, "В каждой заполненной позиции выберите товар и укажите положительное количество.");
            return null;
        }

        if (!await _db.Customers.AnyAsync(customer => customer.Id == model.CustomerId))
        {
            ModelState.AddModelError(nameof(model.CustomerId), "Покупатель не найден.");
            return null;
        }

        var productIds = selectedItems.Select(item => item.ProductId!.Value).Distinct().ToList();
        var products = await _db.Products
            .Where(product => productIds.Contains(product.Id))
            .ToDictionaryAsync(product => product.Id);

        if (products.Count != productIds.Count)
        {
            ModelState.AddModelError(string.Empty, "Один из выбранных товаров не найден.");
            return null;
        }

        var sale = existingSale ?? new Sale();
        sale.SaleDate = model.SaleDate.Date;
        sale.CustomerId = model.CustomerId;
        sale.IsWholesaleSale = model.IsWholesaleSale;

        if (existingSale is not null)
        {
            _db.SaleItems.RemoveRange(existingSale.Items);
            existingSale.Items.Clear();
        }

        foreach (var item in selectedItems)
        {
            var product = products[item.ProductId!.Value];
            var unitPrice = SalePricingService.GetUnitPrice(product, model.IsWholesaleSale);
            sale.Items.Add(new SaleItem
            {
                ProductId = product.Id,
                Quantity = item.Quantity!.Value,
                UnitPrice = unitPrice,
                LineTotal = unitPrice * item.Quantity.Value
            });
        }

        var rules = await _db.DiscountRules.AsNoTracking().ToListAsync();
        sale.DiscountPercent = SalePricingService.CalculateDiscountPercent(
            rules,
            sale.TotalQuantity,
            sale.Subtotal);

        return sale;
    }
}
