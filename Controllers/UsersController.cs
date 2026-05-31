using FinishedGoodsSalesApp.Data;
using FinishedGoodsSalesApp.Models;
using FinishedGoodsSalesApp.Models.ViewModels;
using FinishedGoodsSalesApp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace FinishedGoodsSalesApp.Controllers;

[Authorize(Roles = AppRoles.Admin)]
public class UsersController : Controller
{
    private readonly AppDbContext _db;

    public UsersController(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var users = await _db.Users
            .OrderBy(user => user.UserName)
            .ToListAsync();

        return View(users);
    }

    public IActionResult Create()
    {
        FillRoleList();
        return View(new UserFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(UserFormViewModel model)
    {
        if (string.IsNullOrWhiteSpace(model.Password))
        {
            ModelState.AddModelError(nameof(model.Password), "Укажите пароль.");
        }

        if (await _db.Users.AnyAsync(user => user.UserName == model.UserName))
        {
            ModelState.AddModelError(nameof(model.UserName), "Такой логин уже существует.");
        }

        if (!ModelState.IsValid)
        {
            FillRoleList(model.Role);
            return View(model);
        }

        _db.Users.Add(new AppUser
        {
            UserName = model.UserName,
            PasswordHash = PasswordHasher.Hash(model.Password!),
            Role = model.Role,
            CreatedAt = DateTime.UtcNow
        });
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var user = await _db.Users.FindAsync(id);
        if (user is null)
        {
            return NotFound();
        }

        FillRoleList(user.Role);
        return View(new UserFormViewModel
        {
            Id = user.Id,
            UserName = user.UserName,
            Role = user.Role
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, UserFormViewModel model)
    {
        if (id != model.Id)
        {
            return NotFound();
        }

        var user = await _db.Users.FindAsync(id);
        if (user is null)
        {
            return NotFound();
        }

        if (await _db.Users.AnyAsync(item => item.Id != id && item.UserName == model.UserName))
        {
            ModelState.AddModelError(nameof(model.UserName), "Такой логин уже существует.");
        }

        if (!ModelState.IsValid)
        {
            FillRoleList(model.Role);
            return View(model);
        }

        user.UserName = model.UserName;
        user.Role = model.Role;

        if (!string.IsNullOrWhiteSpace(model.Password))
        {
            user.PasswordHash = PasswordHasher.Hash(model.Password);
        }

        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private void FillRoleList(string selectedRole = AppRoles.User)
    {
        ViewBag.Roles = new SelectList(
            new[]
            {
                new { Value = AppRoles.User, Text = AppRoles.DisplayName(AppRoles.User) },
                new { Value = AppRoles.Admin, Text = AppRoles.DisplayName(AppRoles.Admin) }
            },
            "Value",
            "Text",
            selectedRole);
    }
}
