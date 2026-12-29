using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using University_Management.Data;
using University_Management.Models;
using University_Management.Services;
using University_Management.ViewModels;


namespace University_Management.Controllers;

public class StudentsController(AppDbContext db, ImageService images) : Controller
{
    public async Task<IActionResult> Index(string? search, int page = 1)
    {
        IQueryable<Student> query = db.Student.Include(s => s.Department);
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(s => s.Name.Contains(search) || s.Phone!.Contains(search));
        ViewData["Search"] = search;
        return View(await PagedList<Student>.CreateAsync(query.OrderBy(s => s.Name), page));
    }

    [Authorize(Roles = "Admin,Staff")]
    public Task<IActionResult> Create() => FormView(new Student());

    [Authorize(Roles = "Admin,Staff")]
    public async Task<IActionResult> Edit(int id)
    {
        var item = await db.Student.FindAsync(id);
        return item is null ? NotFound() : await FormView(item);
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Admin,Staff")]
    public Task<IActionResult> Create(Student model, IFormFile? photo)
    {
        model.StudentId = 0;
        return Save(model, photo);
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Admin,Staff")]
    public async Task<IActionResult> Edit(int id, Student model, IFormFile? photo)
    {
        return id == model.StudentId ? await Save(model, photo) : NotFound();
    }

    // Shared by Create and Edit. An id of 0 means a new record.
    private async Task<IActionResult> Save(Student model, IFormFile? photo)
    {
        var imageError = images.Validate(photo);
        if (imageError is not null) ModelState.AddModelError("photo", imageError);
        if (!ModelState.IsValid) return await FormView(model);

        var item = model.StudentId == 0 ? null : await db.Student.FindAsync(model.StudentId);
        if (model.StudentId != 0 && item is null) return NotFound();

        var oldImage = item?.Image;
        model.Image = photo is null ? oldImage : await images.SaveAsync(photo, "students");

        if (item is null) db.Student.Add(model);
        else db.Entry(item).CurrentValues.SetValues(model);
        await db.SaveChangesAsync();

        if (photo is not null) images.Delete(oldImage, "students");
        TempData["Success"] = "Student saved.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Details(int id)
    {
        var item = await db.Student.Include(x => x.Department).FirstOrDefaultAsync(x => x.StudentId == id);
        return item is null ? NotFound() : View(item);
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await db.Student.Include(x => x.Department).FirstOrDefaultAsync(x => x.StudentId == id);
        return item is null ? NotFound() : View(item);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken, Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var item = await db.Student.FindAsync(id);
        if (item is null) return NotFound();

        if (await db.Payments.AnyAsync(p => p.StudentId == id))
        {
            TempData["Error"] = "This student has payments and cannot be deleted.";
        }
        else
        {
            db.Student.Remove(item);
            await db.SaveChangesAsync();
            images.Delete(item.Image, "students");
            TempData["Success"] = "Student deleted.";
        }
        return RedirectToAction(nameof(Index));
    }

    private async Task<IActionResult> FormView(Student model)
    {
        ViewBag.Departments = new SelectList(
            await db.Department.OrderBy(d => d.DepartmentName).ToListAsync(), "DepartmentId", "DepartmentName");
        return View(model.StudentId == 0 ? "Create" : "Edit", model);
    }
}
