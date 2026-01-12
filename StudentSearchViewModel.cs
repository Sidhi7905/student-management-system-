using StudentManagementSystem.Models;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace StudentManagementSystem.ViewModels
{
    public class StudentSearchViewModel
    {
        [Display(Name = "Student Name")]
        public string StudentName { get; set; }

        [Display(Name = "Department")]
        public int? DepartmentId { get; set; }

        [Display(Name = "Course")]
        public string Course { get; set; }

        [Display(Name = "Semester")]
        public int? Semester { get; set; }

        [Display(Name = "Minimum CGPA")]
        public decimal? MinCGPA { get; set; }

        [Display(Name = "Maximum CGPA")]
        public decimal? MaxCGPA { get; set; }

        public List<Student> Results { get; set; }
        public List<Department> Departments { get; set; }
        public int TotalResults { get; set; }

        public StudentSearchViewModel()
        {
            Results = new List<Student>();
            Departments = new List<Department>();
        }
    }
}