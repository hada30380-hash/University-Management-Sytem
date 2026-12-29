using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using University_Management.Data;
using University_Management.ViewModels;

namespace University_Management.Controllers
{
    public class HomeController(AppDbContext db) : Controller
    {
        public async Task<IActionResult> Index() => View(new DashboardViewModel
        {
            Students = await db.Student.CountAsync(),
            Teachers = await db.Teacher.CountAsync(),
            Courses = await db.Courses.CountAsync(),
            Departments = await db.Department.CountAsync(),
            TotalPaid = await db.Payments.Where(p => p.Status == "Paid").SumAsync(p => p.Amount),
            RecentPayments = await db.Payments.Include(p => p.Student).Include(p => p.Course)
                .OrderByDescending(p => p.PaymentDate).Take(5).ToListAsync()
        });

        [AllowAnonymous]
        public IActionResult Error() => Content("Something went wrong. Please try again.");
    }

}
