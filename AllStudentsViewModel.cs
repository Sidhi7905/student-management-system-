using StudentManagementSystem.Models;

namespace StudentManagementSystem.ViewModels
{
    public class AllStudentsViewModel
    {
        public List<Student> Students { get; set; }
        public int TotalCount { get; set; }
        public string SortBy { get; set; }
        public string FilterDepartment { get; set; }

        
    }
}
