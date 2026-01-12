// ViewModels/AdminDashboardViewModel.cs
using StudentManagementSystem.Models;
using System.Collections.Generic;

namespace StudentManagementSystem.ViewModels
{
    public class AdminDashboardViewModel
    {
        public Admin CurrentAdmin { get; set; }
        public string SearchStudentName { get; set; }
        public int? SearchDepartmentId { get; set; }
        public List<Student> SearchResults { get; set; }
        public List<Department> Departments { get; set; }
        public int TotalStudents { get; set; }
        public int TotalDepartments { get; set; }

        // Statistics
        public decimal AverageCGPA { get; set; }
        public decimal AverageSGPA { get; set; }

        public AdminDashboardViewModel()
        {
            SearchResults = new List<Student>();
            Departments = new List<Department>();
        }
    }
}