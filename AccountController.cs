using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Data;
using StudentManagementSystem.Models;
using StudentManagementSystem.ViewModels;
using BCrypt.Net;

namespace StudentManagementSystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Register()
        {
            ViewBag.Departments = await _context.Departments.ToListAsync();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Check if username already exists
                var existingUser = await _context.Students
                    .FirstOrDefaultAsync(s => s.Username == model.Username);

                if (existingUser != null)
                {
                    ModelState.AddModelError("Username", "Username already exists");
                    ViewBag.Departments = await _context.Departments.ToListAsync();
                    return View(model);
                }

                var student = new Student
                {
                    Name = model.Name,
                    Username = model.Username,
                    Role = "Student",
                    Course = model.Course,
                    Semester = model.Semester,
                    SGPA = model.SGPA,
                    CGPA = model.CGPA,
                    DOB = model.DOB?.ToUniversalTime(),
                    Hometown = model.Hometown,
                    Password = BCrypt.Net.BCrypt.HashPassword(model.Password),
                    DepartmentId = model.DepartmentId,
                    Mobile = model.Mobile,
                };

                _context.Students.Add(student);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Registration successful! Please login.";
                return RedirectToAction("Login");
            }

            ViewBag.Departments = await _context.Departments.ToListAsync();
            return View(model);
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var student = await _context.Students
                    .Include(s => s.Department)
                    .FirstOrDefaultAsync(s => s.Username == model.Username);

                if (student != null && BCrypt.Net.BCrypt.Verify(model.Password, student.Password))
                {
                    // Store user info in session
                    HttpContext.Session.SetInt32("UserId", student.Id);
                    HttpContext.Session.SetString("Username", student.Username);
                    HttpContext.Session.SetString("Role", student.Role);

                    return RedirectToAction("Details", "Student");
                }

                ModelState.AddModelError("", "Invalid username or password");
            }

            return View(model);
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}