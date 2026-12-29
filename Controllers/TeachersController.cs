using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using University_Management.Data;
using University_Management.Models;
using University_Management.ViewModels;
using University_Management.Services;


namespace University_Management.Controllers;

public class TeachersController(AppDbContext db, ImageService images) : Controller
{
    public async Task<IActionResult> Index(string? search, int page = 1)
    {
        IQueryable<Teacher> query = db.Teacher.Include(t => t.Department);
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(t => t.Name.Contains(search) || t.Email!.Contains(search));
        ViewData["Search"] = search;
        return View(await PagedList<Teacher>.CreateAsync(query.OrderBy(t => t.Name), page));
    }

    [Authorize(Roles = "Admin,Staff")]
    public Task<IActionResult> Create() => FormView(new Teacher());

    [Authorize(Roles = "Admin,Staff")]
    public async Task<IActionResult> Edit(int id)
    {
        var item = await db.Teacher.FindAsync(id);
        return item is null ? NotFound() : await FormView(item);
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Admin,Staff")]
    public Task<IActionResult> Create(Teacher model, IFormFile? photo)
    {
        model.TeacherId = 0;
        return Save(model, photo);
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Admin,Staff")]
    public async Task<IActionResult> Edit(int id, Teacher model, IFormFile? photo)
    {
        return id == model.TeacherId ? await Save(model, photo) : NotFound();
    }

    // Shared by Create and Edit. An id of 0 means a new record.
    private async Task<IActionResult> Save(Teacher model, IFormFile? photo)
    {
        var imageError = images.Validate(photo);
        if (imageError is not null) ModelState.AddModelError("photo", imageError);
        if (model.Email is not null &&
            await db.Teacher.AnyAsync(t => t.Email == model.Email && t.TeacherId != model.TeacherId))
            ModelState.AddModelError(nameof(model.Email), "This email is already used.");
        if (!ModelState.IsValid) return await FormView(model);

        var item = model.TeacherId == 0 ? null : await db.Teacher.FindAsync(model.TeacherId);
        if (model.TeacherId != 0 && item is null) return NotFound();

        var oldImage = item?.Image;
        model.Image = photo is null ? oldImage : await images.SaveAsync(photo, "teachers");

        if (item is null) db.Teacher.Add(model);
        else db.Entry(item).CurrentValues.SetValues(model);
        await db.SaveChangesAsync();

        if (photo is not null) images.Delete(oldImage, "teachers");
        TempData["Success"] = "Teacher saved.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Details(int id)
    {
        var item = await db.Teacher.Include(x => x.Department).FirstOrDefaultAsync(x => x.TeacherId == id);
        return item is null ? NotFound() : View(item);
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await db.Teacher.Include(x => x.Department).FirstOrDefaultAsync(x => x.TeacherId == id);
        return item is null ? NotFound() : View(item);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken, Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var item = await db.Teacher.FindAsync(id);
        if (item is null) return NotFound();

        // courses.teacher_id has no foreign key in the database, so check it here.
        if (await db.Courses.AnyAsync(c => c.TeacherId == id))
        {
            TempData["Error"] = "This teacher is still assigned to a course.";
        }
        else
        {
            db.Teacher.Remove(item);
            await db.SaveChangesAsync();
            images.Delete(item.Image, "teachers");
            TempData["Success"] = "Teacher deleted.";
        }
        return RedirectToAction(nameof(Index));
    }

    private async Task<IActionResult> FormView(Teacher model)
    {
        ViewBag.Departments = new SelectList(
            await db.Department.OrderBy(d => d.DepartmentName).ToListAsync(), "DepartmentId", "DepartmentName");
        return View(model.TeacherId == 0 ? "Create" : "Edit", model);
    }
}
