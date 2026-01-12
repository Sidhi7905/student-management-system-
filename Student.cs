using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentManagementSystem.Models
{
    public class Student
    {
        internal readonly object SomethingElse;

        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [Required]
        [StringLength(50)]
        public string Username { get; set; }

        [Required]
        [StringLength(20)]
        public string Role { get; set; } = "Student"; // Default role

        [StringLength(100)]
        public string Course { get; set; }

        public int? Semester { get; set; }

        [Range(0.0, 10.0)]
        public decimal? CGPA { get; set; }

        [Range(0.0, 10.0)]
        public decimal? SGPA { get; set; }

        public DateTime? DOB { get; set; }

        [StringLength(100)]
        public string Hometown { get; set; }

        [Required]
        public string Password { get; set; }

        [Required]
        public int DepartmentId { get; set; }

        [StringLength(50)]
        public string Mobile { get; set; }

        [ForeignKey("DepartmentId")]
        public Department Department { get; set; }

        public static implicit operator Student(List<Student> v)
        {
            throw new NotImplementedException();
        }
    }
}