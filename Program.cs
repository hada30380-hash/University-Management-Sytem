
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using University_Management.Data;
using University_Management.Models;
using University_Management.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddScoped<ImageService>();
builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();

// Login with cookie
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
    });

// Every page needs login
builder.Services.AddAuthorization(options =>
    options.FallbackPolicy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
);

// Create the first admin account
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<User>>();

    var role = await db.Roles.FirstOrDefaultAsync(r => r.Name == "Admin");
    if (role == null)
    {
        role = new Role { Name = "Admin", CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now };
        db.Roles.Add(role);
        await db.SaveChangesAsync();
    }

    if (!await db.Users.AnyAsync(u => u.Email == "admin_thona@gmail.com"))
    {
        var admin = new User
        {
            Name = "Administrator",
            Email = "admin_thona@gmail.com",
            RoleId = role.RoleId,
            Status = true,
            CreatedAt = DateTime.Now,
            UpdatedAt = DateTime.Now
        };
        admin.Password = hasher.HashPassword(admin, "thona@1234");
        db.Users.Add(admin);
        await db.SaveChangesAsync();
    }
}

app.Run();
