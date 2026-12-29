using Microsoft.EntityFrameworkCore;
using University_Management.Models;

namespace University_Management.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(
            DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Department> Department { get; set; } = null!;
        public DbSet<Teacher> Teacher { get; set; } = null!;
        public DbSet<Student> Student { get; set; } = null!;
        public DbSet<Course> Courses { get; set; } = null!;
        public DbSet<Payment> Payments { get; set; } = null!;
        public DbSet<Role> Roles { get; set; } = null!;
        public DbSet<User> Users { get; set; } = null!;


        protected override void OnConfiguring(
            DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(
                    @"Server=DESKTOP-H51EPCH\SQLEXPRESS;Database=University-Management;Trusted_Connection=True;TrustServerCertificate=True;");
            }
        }
    }
}
