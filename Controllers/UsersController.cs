using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using University_Management.Data;
using University_Management.Models;
using University_Management.Services;
using University_Management.ViewModels;


namespace University_Management .Controllers;

[Authorize(Roles = "Admin")]
public class UsersController(AppDbContext db, IPasswordHasher<User> hasher, ImageService images) : Controller
{
    private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    public async Task<IActionResult> Index(string? search, int page = 1)
    {
        IQueryable<User> query = db.Users.Include(u => u.Role);
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(u => u.Name.Contains(search) || u.Email.Contains(search));
        ViewData["Search"] = search;
        return View(await PagedList<User>.CreateAsync(query.OrderBy(u => u.Name), page));
    }

    public Task<IActionResult> Create() => FormView(new UserFormViewModel());

    public async Task<IActionResult> Edit(int id)
    {
        var u = await db.Users.FindAsync(id);
        if (u is null) return NotFound();
        return await FormView(new UserFormViewModel
        {
            UserId = u.UserId,
            Name = u.Name,
            Email = u.Email,
            RoleId = u.RoleId,
            Status = u.Status,
            Image = u.Image
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public Task<IActionResult> Create(UserFormViewModel model, IFormFile? photo)
    {
        model.UserId = 0;
        return Save(model, photo);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, UserFormViewModel model, IFormFile? photo)
    {
        return id == model.UserId ? await Save(model, photo) : NotFound();
    }

    // Shared by Create and Edit. An id of 0 means a new record.
    private async Task<IActionResult> Save(UserFormViewModel model, IFormFile? photo)
    {
        var item = model.UserId == 0 ? null : await db.Users.FindAsync(model.UserId);
        if (model.UserId != 0 && item is null) return NotFound();

        var imageError = images.Validate(photo);
        if (imageError is not null) ModelState.AddModelError("photo", imageError);
        if (item is null && string.IsNullOrEmpty(model.Password))
            ModelState.AddModelError(nameof(model.Password), "A password is required for a new user.");
        if (await db.Users.AnyAsync(u => u.Email == model.Email && u.UserId != model.UserId))
            ModelState.AddModelError(nameof(model.Email), "This email is already used.");
        if (item is not null && item.UserId == CurrentUserId && (!model.Status || model.RoleId != item.RoleId))
            ModelState.AddModelError("", "You cannot disable your own account or change your own role.");
        if (!ModelState.IsValid) return await FormView(model);

        var user = item ?? new User { CreatedAt = DateTime.Now };
        var oldImage = user.Image;
        user.Name = model.Name;
        user.Email = model.Email;
        user.RoleId = model.RoleId;
        user.Status = model.Status;
        user.UpdatedAt = DateTime.Now;
        // An empty password on Edit keeps the old one.
        if (!string.IsNullOrEmpty(model.Password)) user.Password = hasher.HashPassword(user, model.Password);
        if (photo is not null) user.Image = await images.SaveAsync(photo, "users");

        if (item is null) db.Users.Add(user);
        await db.SaveChangesAsync();

        if (photo is not null) images.Delete(oldImage, "users");
        TempData["Success"] = "User saved.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Details(int id)
    {
        var item = await db.Users.Include(x => x.Role).FirstOrDefaultAsync(x => x.UserId == id);
        return item is null ? NotFound() : View(item);
    }

    public async Task<IActionResult> Delete(int id)
    {
        var item = await db.Users.Include(x => x.Role).FirstOrDefaultAsync(x => x.UserId == id);
        return item is null ? NotFound() : View(item);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var item = await db.Users.FindAsync(id);
        if (item is null) return NotFound();

        if (id == CurrentUserId)
        {
            TempData["Error"] = "You cannot delete your own account.";
        }
        else
        {
            db.Users.Remove(item);
            await db.SaveChangesAsync();
            images.Delete(item.Image, "users");
            TempData["Success"] = "User deleted.";
        }
        return RedirectToAction(nameof(Index));
    }

    private async Task<IActionResult> FormView(UserFormViewModel model)
    {
        ViewBag.Roles = new SelectList(await db.Roles.OrderBy(r => r.Name).ToListAsync(), "RoleId", "Name");
        return View(model.UserId == 0 ? "Create" : "Edit", model);
    }
}
