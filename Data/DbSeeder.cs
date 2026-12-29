using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using University_Management.Models;

namespace University_Management.Data;

// Creates the Admin and Staff roles and a first admin account (Development settings only).
public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services, IConfiguration config)
    {
        var email = config["SeedAdmin:Email"];
        var password = config["SeedAdmin:Password"];
        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password)) return;

        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<User>>();

        foreach (var name in new[] { "Admin", "Staff" })
        {
            if (!await db.Roles.AnyAsync(r => r.Name == name))
                db.Roles.Add(new Role { Name = name, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now });
        }
        await db.SaveChangesAsync();

        if (await db.Users.AnyAsync(u => u.Email == email)) return;

        var admin = await db.Roles.FirstAsync(r => r.Name == "Admin");
        var user = new User
        {
            Name = "Administrator",
            Email = email,
            RoleId = admin.RoleId,
            Status = true,
            CreatedAt = DateTime.Now,
            UpdatedAt = DateTime.Now
        };
        user.Password = hasher.HashPassword(user, password);
        db.Users.Add(user);
        await db.SaveChangesAsync();
    }
}
