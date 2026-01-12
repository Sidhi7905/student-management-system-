using System.ComponentModel.DataAnnotations;

namespace StudentManagementSystem.Models
{
    public class Department
    {
        [Key]
        public int DepartmentId { get; set; }

        [Required]
        [StringLength(100)]
        public string DepartmentName { get; set; }

        public ICollection<Student> Students { get; set; }

        public static implicit operator Department(List<Department> v)
        {
            throw new NotImplementedException();
        }
    }
}