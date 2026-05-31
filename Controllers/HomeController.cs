using System.Diagnostics;
using FinishedGoodsSalesApp.Data;
using Microsoft.AspNetCore.Mvc;
using FinishedGoodsSalesApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace FinishedGoodsSalesApp.Controllers;

[Authorize]
public class HomeController : Controller
{
    private readonly AppDbContext _db;

    public HomeController(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        ViewBag.ProductsCount = await _db.Products.CountAsync();
        ViewBag.CustomersCount = await _db.Customers.CountAsync();
        ViewBag.SalesCount = await _db.Sales.CountAsync();
        ViewBag.TotalRevenue = await _db.Sales
            .Select(sale => sale.Items.Sum(item => item.LineTotal) * (1 - sale.DiscountPercent / 100m))
            .DefaultIfEmpty()
            .SumAsync();

        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
