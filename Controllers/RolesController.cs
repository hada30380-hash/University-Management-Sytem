using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using University_Management.Data;
using University_Management.Models;
using University_Management.ViewModels;

namespace University_Management.Controllers
{
    [Authorize(Roles = "Admin")]
    public class RolesController(AppDbContext db) : Controller
    {
        // The code checks these two names, so they cannot be renamed or deleted.
        private static bool IsBuiltIn(string name) => name is "Admin" or "Staff";

        public async Task<IActionResult> Index(string? search, int page = 1)
        {
            IQueryable<Role> query = db.Roles;
            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(r => r.Name.Contains(search));
            ViewData["Search"] = search;
            return View(await PagedList<Role>.CreateAsync(query.OrderBy(r => r.Name), page));
        }

        public IActionResult Create() => View(new Role());

        public async Task<IActionResult> Edit(int id)
        {
            var item = await db.Roles.FindAsync(id);
            return item is null ? NotFound() : View(item);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public Task<IActionResult> Create(Role model)
        {
            model.RoleId = 0;
            return Save(model);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Role model)
        {
            return id == model.RoleId ? await Save(model) : NotFound();
        }

        // Shared by Create and Edit. An id of 0 means a new record.
        private async Task<IActionResult> Save(Role model)
        {
            if (await db.Roles.AnyAsync(r => r.Name == model.Name && r.RoleId != model.RoleId))
                ModelState.AddModelError(nameof(model.Name), "This role already exists.");

            var item = model.RoleId == 0 ? null : await db.Roles.FindAsync(model.RoleId);
            if (model.RoleId != 0 && item is null) return NotFound();
            if (item is not null && IsBuiltIn(item.Name) && item.Name != model.Name)
                ModelState.AddModelError(nameof(model.Name), "This role cannot be renamed.");
            if (!ModelState.IsValid) return View(model.RoleId == 0 ? "Create" : "Edit", model);

            model.CreatedAt = item is null ? DateTime.Now : item.CreatedAt;
            model.UpdatedAt = DateTime.Now;
            if (item is null) db.Roles.Add(model);
            else db.Entry(item).CurrentValues.SetValues(model);
            await db.SaveChangesAsync();
            TempData["Success"] = "Role saved.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int id)
        {
            var item = await db.Roles.FindAsync(id);
            return item is null ? NotFound() : View(item);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var item = await db.Roles.FindAsync(id);
            return item is null ? NotFound() : View(item);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var item = await db.Roles.FindAsync(id);
            if (item is null) return NotFound();

            if (IsBuiltIn(item.Name) || await db.Users.AnyAsync(u => u.RoleId == id))
            {
                TempData["Error"] = "This role is built in or still used by a user.";
            }
            else
            {
                db.Roles.Remove(item);
                await db.SaveChangesAsync();
                TempData["Success"] = "Role deleted.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
