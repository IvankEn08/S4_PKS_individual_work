using FinishedGoodsSalesApp.Data;
using FinishedGoodsSalesApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinishedGoodsSalesApp.Controllers;

[Authorize]
public class DiscountRulesController : Controller
{
    private readonly AppDbContext _db;

    public DiscountRulesController(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var rules = await _db.DiscountRules
            .OrderBy(rule => rule.MinQuantity)
            .ThenBy(rule => rule.MinAmount)
            .ToListAsync();

        return View(rules);
    }

    public IActionResult Create()
    {
        return View(new DiscountRule());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(DiscountRule rule)
    {
        if (!ModelState.IsValid)
        {
            return View(rule);
        }

        _db.DiscountRules.Add(rule);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var rule = await _db.DiscountRules.FindAsync(id);
        return rule is null ? NotFound() : View(rule);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, DiscountRule rule)
    {
        if (id != rule.Id)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(rule);
        }

        _db.DiscountRules.Update(rule);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = AppRoles.Admin)]
    public async Task<IActionResult> Delete(int id)
    {
        var rule = await _db.DiscountRules.FindAsync(id);
        return rule is null ? NotFound() : View(rule);
    }

    [HttpPost, ActionName("Delete")]
    [Authorize(Roles = AppRoles.Admin)]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var rule = await _db.DiscountRules.FindAsync(id);
        if (rule is not null)
        {
            _db.DiscountRules.Remove(rule);
            await _db.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }
}
