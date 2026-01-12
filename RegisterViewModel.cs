using System.ComponentModel.DataAnnotations;

namespace StudentManagementSystem.ViewModels
{
    public class RegisterViewModel
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [Required]
        [StringLength(50)]
        public string Username { get; set; }

        [StringLength(100)]
        public string Course { get; set; }

        public int? Semester { get; set; }

        [Range(0.0, 10.0)]
        public decimal? SGPA { get; set; }

        [Range(0.0, 10.0)]
        public decimal? CGPA { get; set; }

        [DataType(DataType.Date)]
        public DateTime? DOB { get; set; }

        [StringLength(100)]
        public string Hometown { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Required]
        [Compare("Password")]
        [DataType(DataType.Password)]
        public string ConfirmPassword { get; set; }

        [Required]
        public int DepartmentId { get; set; }

        [StringLength(50)]
        public string Mobile { get; set; }
    }
}