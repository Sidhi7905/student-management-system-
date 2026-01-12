using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Models;
using System.Xml;

namespace StudentManagementSystem.ViewModels
{
    public class StudentDetailsViewModel
    {
        public Student CurrentStudent { get; set; }
        public List<Student> SearchResults { get; set; }
        public string SearchDepartment { get; set; }
        public List<Department> Departments { get; set; }
        public Student Student { get; set; }
        public List<Timetable> Timetable { get; set; }
        public Dictionary<string, List<Timetable>> WeeklyTimetable { get; set; }
      
    }
}