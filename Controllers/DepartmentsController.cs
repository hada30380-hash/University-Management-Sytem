using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using University_Management.Data;
using University_Management.Models;
using University_Management.ViewModels;


namespace UniversityApp.Controllers;

public class DepartmentsController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index(string? search, int page = 1)
    {
        IQueryable<Department> query = db.Department;
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(d => d.DepartmentName.Contains(search));
        ViewData["Search"] = search;
        return View(await PagedList<Department>.CreateAsync(query.OrderBy(d => d.DepartmentName), page));
    }

    [Authorize(Roles = "Admin,Staff")]
    public IActionResult Create() => View(new Department());

    [Authorize(Roles = "Admin,Staff")]
    public async Task<IActionResult> Edit(int id)
    {
        var item = await db.Department.FindAsync(id);
        return item is null ? NotFound() : View(item);
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Admin,Staff")]
    public Task<IActionResult> Create(Department model)
    {
        model.DepartmentId = 0;
        return Save(model);
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Admin,Staff")]
    public async Task<IActionResult> Edit(int id, Department model)
    {
        return id == model.DepartmentId ? await Save(model) : NotFound();
    }

    // Shared by Create and Edit. An id of 0 means a new record.
    private async Task<IActionResult> Save(Department model)
    {
        if (!ModelState.IsValid) return View(model.DepartmentId == 0 ? "Create" : "Edit", model);

        if (model.DepartmentId == 0)
        {
            db.Department.Add(model);
        }
        else
        {
            var item = await db.Department.FindAsync(model.DepartmentId);
            if (item is null) return NotFound();
            db.Entry(item).CurrentValues.SetValues(model);
        }
        await db.SaveChangesAsync();
        TempData["Success"] = "Department saved.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Details(int id)
    {
        var item = await db.Department.FindAsync(id);
        return item is null ? NotFound() : View(item);
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await db.Department.FindAsync(id);
        return item is null ? NotFound() : View(item);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken, Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var item = await db.Department.FindAsync(id);
        if (item is null) return NotFound();

        if (await db.Teacher.AnyAsync(t => t.DepartmentId == id) ||
            await db.Student.AnyAsync(s => s.DepartmentId == id) ||
            await db.Courses.AnyAsync(c => c.DepartmentId == id))
        {
            TempData["Error"] = "This department still has teachers, students or courses.";
        }
        else
        {
            db.Department.Remove(item);
            await db.SaveChangesAsync();
            TempData["Success"] = "Department deleted.";
        }
        return RedirectToAction(nameof(Index));
    }
}
