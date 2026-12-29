using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using University_Management.Data;
using University_Management.Models;
using University_Management.ViewModels;

namespace University_Management.Controllers;

public class PaymentsController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index(string? search, int page = 1)
    {
        IQueryable<Payment> query = db.Payments.Include(p => p.Student).Include(p => p.Course);
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(p => p.Student!.Name.Contains(search) || p.Course!.CourseName.Contains(search));
        ViewData["Search"] = search;
        return View(await PagedList<Payment>.CreateAsync(
            query.OrderByDescending(p => p.PaymentDate).ThenByDescending(p => p.PaymentId), page));
    }

    [Authorize(Roles = "Admin,Staff")]
    public Task<IActionResult> Create() =>
        FormView(new Payment { PaymentDate = DateTime.Today, PaymentMethod = "Cash", Status = "Paid" });

    [Authorize(Roles = "Admin,Staff")]
    public async Task<IActionResult> Edit(int id)
    {
        var item = await db.Payments.FindAsync(id);
        return item is null ? NotFound() : await FormView(item);
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Admin,Staff")]
    public Task<IActionResult> Create(Payment model)
    {
        model.PaymentId = 0;
        return Save(model);
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Admin,Staff")]
    public async Task<IActionResult> Edit(int id, Payment model)
    {
        return id == model.PaymentId ? await Save(model) : NotFound();
    }

    // Shared by Create and Edit. An id of 0 means a new record.
    private async Task<IActionResult> Save(Payment model)
    {
        if (!ModelState.IsValid) return await FormView(model);

        if (model.PaymentId == 0)
        {
            db.Payments.Add(model);
        }
        else
        {
            var item = await db.Payments.FindAsync(model.PaymentId);
            if (item is null) return NotFound();
            db.Entry(item).CurrentValues.SetValues(model);
        }
        await db.SaveChangesAsync();
        TempData["Success"] = "Payment saved.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Details(int id)
    {
        var item = await db.Payments.Include(x => x.Student).Include(x => x.Course).FirstOrDefaultAsync(x => x.PaymentId == id);
        return item is null ? NotFound() : View(item);
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await db.Payments.Include(x => x.Student).Include(x => x.Course).FirstOrDefaultAsync(x => x.PaymentId == id);
        return item is null ? NotFound() : View(item);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken, Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var item = await db.Payments.FindAsync(id);
        if (item is null) return NotFound();
        db.Payments.Remove(item);
        await db.SaveChangesAsync();
        TempData["Success"] = "Payment deleted.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<IActionResult> FormView(Payment model)
    {
        ViewBag.Students = new SelectList(
            await db.Student.OrderBy(s => s.Name).ToListAsync(), "StudentId", "Name");
        ViewBag.Courses = await db.Courses.OrderBy(c => c.CourseName).ToListAsync();
        return View(model.PaymentId == 0 ? "Create" : "Edit", model);
    }
}
