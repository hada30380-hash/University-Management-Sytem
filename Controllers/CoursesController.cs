using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using University_Management.Data;
using University_Management.Models;
using University_Management.ViewModels;

namespace UniversityApp.Controllers;

public class CoursesController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index(string? search, int page = 1)
    {
        IQueryable<Course> query = db.Courses.Include(c => c.Department).Include(c => c.Teacher);
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(c => c.CourseName.Contains(search));
        ViewData["Search"] = search;
        return View(await PagedList<Course>.CreateAsync(query.OrderBy(c => c.CourseName), page));
    }

    [Authorize(Roles = "Admin,Staff")]
    public Task<IActionResult> Create() => FormView(new Course { Credits = 3 });

    [Authorize(Roles = "Admin,Staff")]
    public async Task<IActionResult> Edit(int id)
    {
        var item = await db.Courses.FindAsync(id);
        return item is null ? NotFound() : await FormView(item);
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Admin,Staff")]
    public Task<IActionResult> Create(Course model)
    {
        model.CourseId = 0;
        return Save(model);
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Admin,Staff")]
    public async Task<IActionResult> Edit(int id, Course model)
    {
        return id == model.CourseId ? await Save(model) : NotFound();
    }

    // Shared by Create and Edit. An id of 0 means a new record.
    private async Task<IActionResult> Save(Course model)
    {
        if (!ModelState.IsValid) return await FormView(model);

        if (model.CourseId == 0)
        {
            db.Courses.Add(model);
        }
        else
        {
            var item = await db.Courses.FindAsync(model.CourseId);
            if (item is null) return NotFound();
            db.Entry(item).CurrentValues.SetValues(model);
        }
        await db.SaveChangesAsync();
        TempData["Success"] = "Course saved.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Details(int id)
    {
        var item = await db.Courses.Include(x => x.Department).Include(x => x.Teacher).FirstOrDefaultAsync(x => x.CourseId == id);
        return item is null ? NotFound() : View(item);
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await db.Courses.Include(x => x.Department).Include(x => x.Teacher).FirstOrDefaultAsync(x => x.CourseId == id);
        return item is null ? NotFound() : View(item);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken, Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var item = await db.Courses.FindAsync(id);
        if (item is null) return NotFound();

        if (await db.Payments.AnyAsync(p => p.CourseId == id))
        {
            TempData["Error"] = "This course has payments and cannot be deleted.";
        }
        else
        {
            db.Courses.Remove(item);
            await db.SaveChangesAsync();
            TempData["Success"] = "Course deleted.";
        }
        return RedirectToAction(nameof(Index));
    }

    private async Task<IActionResult> FormView(Course model)
    {
        ViewBag.Departments = new SelectList(
            await db.Department.OrderBy(d => d.DepartmentName).ToListAsync(), "DepartmentId", "DepartmentName");
        ViewBag.Teachers = new SelectList(
            await db.Teacher.OrderBy(t => t.Name).ToListAsync(), "TeacherId", "Name");
        return View(model.CourseId == 0 ? "Create" : "Edit", model);
    }
}
