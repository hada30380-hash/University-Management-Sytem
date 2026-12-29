using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace University_Management.Models
{
    [Table("departments")]
    public class Department
    {
        [Key, Column("department_id")]
        public int DepartmentId { get; set; }

        [Required, StringLength(100), Column("department_name"), Display(Name = "Department name")]
        public string DepartmentName { get; set; } = "";

        [StringLength(100), Column("office_location"), Display(Name = "Office location")]
        public string? OfficeLocation { get; set; }
    }

    [Table("teachers")]
    public class Teacher
    {
        [Key, Column("teacher_id")]
        public int TeacherId { get; set; }

        [Required, StringLength(100), Column("name")]
        public string Name { get; set; } = "";

        [StringLength(10), Column("gender")]
        public string? Gender { get; set; }

        [DataType(DataType.Date), Column("date_of_birth", TypeName = "date"), Display(Name = "Date of birth")]
        public DateTime? DateOfBirth { get; set; }

        [StringLength(20), Column("phone")]
        public string? Phone { get; set; }

        [EmailAddress, StringLength(100), Column("email")]
        public string? Email { get; set; }

        [StringLength(255), Column("image")]
        public string? Image { get; set; }

        [Column("department_id"), Display(Name = "Department")]
        public int? DepartmentId { get; set; }

        public Department? Department { get; set; }
    }

    [Table("students")]
    public class Student
    {
        [Key, Column("student_id")]
        public int StudentId { get; set; }

        [Required, StringLength(100), Column("name")]
        public string Name { get; set; } = "";

        [StringLength(10), Column("gender")]
        public string? Gender { get; set; }

        [DataType(DataType.Date), Column("date_of_birth", TypeName = "date"), Display(Name = "Date of birth")]
        public DateTime? DateOfBirth { get; set; }

        [StringLength(20), Column("phone")]
        public string? Phone { get; set; }

        [StringLength(255), Column("address")]
        public string? Address { get; set; }

        // The diagram defines this column as VARCHAR(22).
        [StringLength(22), Column("image")]
        public string? Image { get; set; }

        [Column("department_id"), Display(Name = "Department")]
        public int? DepartmentId { get; set; }

        public Department? Department { get; set; }
    }

    [Table("courses")]
    public class Course
    {
        [Key, Column("course_id")]
        public int CourseId { get; set; }

        [Required, StringLength(100), Column("course_name"), Display(Name = "Course name")]
        public string CourseName { get; set; } = "";

        [Range(1, 30), Column("credits")]
        public int Credits { get; set; }

        [Range(0, 9999999999), Column("fee", TypeName = "decimal(10,0)")]
        public decimal Fee { get; set; }

        [Column("department_id"), Display(Name = "Department")]
        public int? DepartmentId { get; set; }

        [Column("teacher_id"), Display(Name = "Teacher")]
        public int? TeacherId { get; set; }

        public Department? Department { get; set; }
        public Teacher? Teacher { get; set; }
    }

    [Table("payments")]
    public class Payment
    {
        [Key, Column("payment_id")]
        public int PaymentId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Please select a student."), Column("student_id"), Display(Name = "Student")]
        public int StudentId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Please select a course."), Column("course_id"), Display(Name = "Course")]
        public int CourseId { get; set; }

        [Range(0.01, 1_000_000_000), Column("amount")]
        public double Amount { get; set; }

        [Required, DataType(DataType.Date), Column("payment_date", TypeName = "date"), Display(Name = "Payment date")]
        public DateTime? PaymentDate { get; set; }

        [Required, StringLength(50), Column("payment_method"), Display(Name = "Payment method")]
        public string? PaymentMethod { get; set; }

        [Required, StringLength(20), Column("status")]
        public string? Status { get; set; }

        public Student? Student { get; set; }
        public Course? Course { get; set; }
    }

    [Table("roles")]
    public class Role
    {
        [Key, Column("role_id")]
        public int RoleId { get; set; }

        [Required, StringLength(100), Column("name")]
        public string Name { get; set; } = "";

        [StringLength(255), Column("description")]
        public string? Description { get; set; }

        [Column("created_at")]
        public DateTime? CreatedAt { get; set; }

        [Column("updated_at")]
        public DateTime? UpdatedAt { get; set; }
    }

    [Table("users")]
    public class User
    {
        [Key, Column("user_id")]
        public int UserId { get; set; }

        [Required, StringLength(100), Column("name")]
        public string Name { get; set; } = "";

        [Required, StringLength(100), Column("email")]
        public string Email { get; set; } = "";

        [Required, StringLength(255), Column("password")]
        public string Password { get; set; } = "";

        [StringLength(255), Column("image")]
        public string? Image { get; set; }

        [Column("role_id")]
        public int RoleId { get; set; }

        [Column("status")]
        public bool Status { get; set; } = true;

        [Column("created_at")]
        public DateTime? CreatedAt { get; set; }

        [Column("updated_at")]
        public DateTime? UpdatedAt { get; set; }

        public Role? Role { get; set; }
    }
}
