using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Data;
using StudentManagementSystem.Models;
using StudentManagementSystem.ViewModels;
using System.Linq;
using System.Threading.Tasks;

namespace StudentManagementSystem.Controllers
{
    public class StudentController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StudentController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Details(string searchDepartment = "")
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            var userRole = HttpContext.Session.GetString("Role");

            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // Get current student details
            var currentStudent = await _context.Students
                .Include(s => s.Department)
                .FirstOrDefaultAsync(s => s.Id == userId);

            if (currentStudent == null)
            {
                return NotFound();
            }

            var timetable = await _context.Timetable
        .Where(t => t.Department == currentStudent.Department.DepartmentName &&
                    t.Semester == currentStudent.Semester)
        .ToListAsync();

            var weeklyTimetable = timetable
        .GroupBy(t => t.Day)
        .ToDictionary(g => g.Key, g => g.ToList());

            // Create ViewModel
            var viewModel = new StudentDetailsViewModel
            {
                CurrentStudent = currentStudent,
                Departments = await _context.Departments.ToListAsync(),
                SearchDepartment = searchDepartment,
                WeeklyTimetable = weeklyTimetable
            };

            // Admin role can search by department
            if (userRole == "Admin" && !string.IsNullOrEmpty(searchDepartment))
            {
                viewModel.SearchResults = await _context.Students
                    .Include(s => s.Department)
                    .Where(s => s.Department.DepartmentName.Contains(searchDepartment))
                    .ToListAsync();
            }

            return View(viewModel);
        }

        [HttpPost]
        public IActionResult Search(string searchDepartment)
        {
            return RedirectToAction("Details", new { searchDepartment });
        }

        [HttpPost]
        public IActionResult Edit(Student student)
        {
            if (ModelState.IsValid)
            {
                // Validate SGPA range
                if (student.SGPA < 0 || student.SGPA > 10)
                {
                    ModelState.AddModelError("SGPA", "SGPA must be between 0.00 and 10.00");
                    return View(student);
                }

                _context.Update(student);
                _context.SaveChanges();

                return RedirectToAction("Details");
            }

            return View(student);
        }

        // Refactored GetStudentTimetable to use EF Core
        public async Task<List<Timetable>> GetStudentTimetableAsync(string department, int semester)
        {
            var timetable = await _context.Timetable
                .Where(t => t.Department == department && t.Semester == semester)
                .ToListAsync();

            return timetable.Select(t => new Timetable
            {
                Id = t.Id,
                Department = t.Department,
                Semester = t.Semester,
                Day = t.Day,
                TimeSlot = t.TimeSlot,
                Subject = t.Subject,
                Teacher = t.Teacher,
                Room = t.Room
            }).ToList();
        }

        // No need for DetailsByName action if you're already handling search/filter by department in Details method
    }
}
