using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using University_Management.Models;
using University_Management.Models;

namespace University_Management .ViewModels;

public class LoginViewModel
{
    [Required, EmailAddress]
    public string Email { get; set; } = "";

    [Required, DataType(DataType.Password)]
    public string Password { get; set; } = "";

    [Display(Name = "Remember me")]
    public bool RememberMe { get; set; }
}

public class UserFormViewModel
{
    public int UserId { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; } = "";

    [Required, EmailAddress, StringLength(100)]
    public string Email { get; set; } = "";

    [DataType(DataType.Password), StringLength(100, MinimumLength = 8)]
    public string? Password { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Please select a role."), Display(Name = "Role")]
    public int RoleId { get; set; }

    [Display(Name = "Active")]
    public bool Status { get; set; } = true;

    public string? Image { get; set; }
}

public class DashboardViewModel
{
    public int Students { get; set; }
    public int Teachers { get; set; }
    public int Courses { get; set; }
    public int Departments { get; set; }
    public double TotalPaid { get; set; }
    public List<Payment> RecentPayments { get; set; } = [];
}

public record DeleteViewModel(int Id, string ItemType, string ItemName);

public class PagedList<T>
{
    public const int PageSize = 10;
    public List<T> Items { get; private set; } = [];
    public int Page { get; private set; }
    public int TotalPages { get; private set; }

    public static async Task<PagedList<T>> CreateAsync(IQueryable<T> query, int page)
    {
        var count = await query.CountAsync();
        var totalPages = Math.Max(1, (int)Math.Ceiling(count / (double)PageSize));
        page = Math.Clamp(page, 1, totalPages);
        return new PagedList<T>
        {
            Page = page,
            TotalPages = totalPages,
            Items = await query.Skip((page - 1) * PageSize).Take(PageSize).ToListAsync()
        };
    }
}

public record PagerViewModel(int Page, int TotalPages, string? Search);
