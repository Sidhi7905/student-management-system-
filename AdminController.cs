// Controllers/AdminController.cs
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Data;
using StudentManagementSystem.Models;
using StudentManagementSystem.ViewModels;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web.Mvc;


namespace StudentManagementSystem.Controllers
{
    public class AdminController : Controller
    {
        private readonly string connectionString;
        private readonly ApplicationDbContext _context;


       
        public AdminController(ApplicationDbContext context, IConfiguration configuration)
        {
            _context = context;
            connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        // GET: Admin Login
        public ActionResult Login()
        {
            return View();
        }

        // POST: Admin Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Obsolete]
        public ActionResult Login(AdminLoginModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        string query = "SELECT AdminId, Name, Username, Role FROM tblAdmin WHERE Username = @Username AND Password = @Password AND IsActive = 1";
                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@Username", model.Username);
                            cmd.Parameters.AddWithValue("@Password", model.Password);

                            conn.Open();
                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    // Set session variables
                                    // ✅ Correct in ASP.NET Core
                                    HttpContext.Session.SetString("AdminId", reader["AdminId"].ToString());
                                    HttpContext.Session.SetString("AdminName", reader["Name"].ToString());
                                    HttpContext.Session.SetString("AdminUsername", reader["Username"].ToString());
                                    HttpContext.Session.SetString("AdminRole", reader["Role"].ToString());
                                    HttpContext.Session.SetString("IsAdmin", "true");




                                    return RedirectToAction("Dashboard");
                                }
                                else
                                {
                                    ModelState.AddModelError("", "Invalid username or password");
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Login failed: " + ex.Message);
                }
            }

            return View(model);
        }

        // Add these methods to your AdminController.cs

        // 1. All Students Page
        public ActionResult AllStudents()
        {
            var students = _context.Students.Include(s => s.Department).ToList();

            var viewModel = new AllStudentsViewModel
            {
                Students = students,
                TotalCount = students.Count(),
                SortBy = "",
                FilterDepartment = ""
            };

            return View(viewModel);
        }


        // 2. All Departments Page
        public ActionResult AllDepartments()
        {
            var departments = _context.Departments.Include(d => d.Students).ToList();

            var viewModel = new AllDepartmentsViewModel
            {
                Departments = departments
            };
            return View(viewModel);
        }

       

    


        // 5. View Individual Student
        public ActionResult ViewStudent(int id)
        {
            var student = _context.Students.Include(s => s.Department).FirstOrDefault(s => s.Id == id);
            if (student == null)
            {
                return HttpNotFound();
            }
            return View(student);
        }

        private ActionResult HttpNotFound()
        {
            throw new NotImplementedException();
        }

        // 6. Edit Student
        public ActionResult EditStudent(int id)
        {
            var student = _context.Students.Include(s => s.Department).FirstOrDefault(s => s.Id == id);
            if (student == null)
            {
                return HttpNotFound();
            }

            ViewBag.Departments = new SelectList(_context.Departments, "DepartmentId", "DepartmentName", student.DepartmentId);
            return View(student);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditStudent(Student student)
        {
            if (ModelState.IsValid)
            {
                _context.Entry(student).State = EntityState.Modified;
                _context.SaveChanges();
                TempData["Success"] = "Student updated successfully!";
                return RedirectToAction("AllStudents");
            }

            ViewBag.Departments = new SelectList(_context.Departments, "DepartmentId", "DepartmentName", student.DepartmentId);
            return View(student);
        }

        // GET: Admin Register
        public ActionResult Register()
        {
            return View();
        }

        // POST: Admin Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(Admin admin)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    // Check if username already exists
                    if (IsUsernameExists(admin.Username))
                    {
                        ModelState.AddModelError("Username", "Username already exists");
                        return View(admin);
                    }

                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        string query = @"INSERT INTO tblAdmin (Name, Username, Email, Password, Role, CreatedDate, IsActive) 
                                       VALUES (@Name, @Username, @Email, @Password, @Role, @CreatedDate, @IsActive)";

                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@Name", admin.Name);
                            cmd.Parameters.AddWithValue("@Username", admin.Username);
                            cmd.Parameters.AddWithValue("@Email", admin.Email);
                            cmd.Parameters.AddWithValue("@Password", admin.Password);
                            cmd.Parameters.AddWithValue("@Role", "Admin");
                            cmd.Parameters.AddWithValue("@CreatedDate", DateTime.Now);
                            cmd.Parameters.AddWithValue("@IsActive", true);

                            conn.Open();
                            int result = cmd.ExecuteNonQuery();

                            if (result > 0)
                            {
                                TempData["Success"] = "Admin registration successful! Please login.";
                                return RedirectToAction("Login");
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Registration failed: " + ex.Message);
                }
            }

            return View(admin);
        }

        // GET: Admin Dashboard
        public ActionResult Dashboard()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("AdminId")))
            {
                return RedirectToAction("Login");
            }

            var viewModel = new AdminDashboardViewModel
            {
                CurrentAdmin = GetCurrentAdmin(),
                Departments = GetAllDepartments(),
                TotalStudents = GetTotalStudentsCount(),
                TotalDepartments = GetTotalDepartmentsCount(),
                AverageCGPA = GetAverageCGPA(),
                AverageSGPA = GetAverageSGPA(),
                SearchResults = new List<Student>() // Important: initialize to prevent null errors
            };

            return View(viewModel);
        }


        // POST: Search Students
        [HttpPost]
        public ActionResult SearchStudents(AdminDashboardViewModel model)
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("AdminId")))
            {
                return RedirectToAction("Login");
            }

            model.CurrentAdmin = GetCurrentAdmin();
            model.Departments = GetAllDepartments();
            model.TotalStudents = GetTotalStudentsCount();
            model.TotalDepartments = GetTotalDepartmentsCount();
            model.AverageCGPA = GetAverageCGPA();
            model.AverageSGPA = GetAverageSGPA();

            // Search logic
            model.SearchResults = SearchStudentsByNameAndDepartment(model.SearchStudentName, model.SearchDepartmentId);

            return View("Dashboard", model);
        }


        // GET: Logout
        public ActionResult Logout()
        {
            HttpContext.Session.Clear();

            return RedirectToAction("Login");
        }

        // Helper Methods
        private bool IsUsernameExists(string username)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT COUNT(*) FROM tblAdmin WHERE Username = @Username";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Username", username);
                    conn.Open();
                    int count = (int)cmd.ExecuteScalar();
                    return count > 0;
                }
            }
        }

        private Admin GetCurrentAdmin()
        {
            string adminIdStr = HttpContext.Session.GetString("AdminId");

            if (!string.IsNullOrEmpty(adminIdStr) && int.TryParse(adminIdStr, out int adminId))
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "SELECT * FROM tblAdmin WHERE AdminId = @AdminId";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@AdminId", adminId);
                        conn.Open();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new Admin
                                {
                                    AdminId = (int)reader["AdminId"],
                                    Name = reader["Name"].ToString(),
                                    Username = reader["Username"].ToString(),
                                    Email = reader["Email"].ToString(),
                                    Role = reader["Role"].ToString(),
                                    CreatedDate = (DateTime)reader["CreatedDate"],
                                    IsActive = (bool)reader["IsActive"]
                                };
                            }
                        }
                    }
                }
            }


            return null;
        }



        private List<Department> GetAllDepartments()
        {
            var departments = new List<Department>();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT DepartmentId, DepartmentName FROM tblDepartment ORDER BY DepartmentName";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            departments.Add(new Department
                            {
                                DepartmentId = (int)reader["DepartmentId"],
                                DepartmentName = reader["DepartmentName"].ToString()
                            });
                        }
                    }
                }
            }
            return departments;
        }

        private List<Student> SearchStudentsByNameAndDepartment(string studentName, int? departmentId)
        {
            var students = new List<Student>();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"SELECT s.*, d.DepartmentName 
                               FROM tblStudent s 
                               INNER JOIN tblDepartment d ON s.DepartmentId = d.DepartmentId 
                               WHERE (@StudentName IS NULL OR s.Name LIKE '%' + @StudentName + '%') 
                               AND (@DepartmentId IS NULL OR s.DepartmentId = @DepartmentId)
                               ORDER BY s.Name";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@StudentName", (object)studentName ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@DepartmentId", (object)departmentId ?? DBNull.Value);

                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            students.Add(new Student
                            {
                                Id = (int)reader["Id"],
                                Name = reader["Name"].ToString(),
                                Username = reader["Username"].ToString(),
                                Role = reader["Role"].ToString(),
                                Course = reader["Course"].ToString(),
                                Semester = (int)reader["Semester"],
                                CGPA = (decimal)reader["CGPA"],
                                SGPA = reader["SGPA"] != DBNull.Value ? (decimal)reader["SGPA"] : 0,
                                DOB = (DateTime)reader["DOB"],
                                Hometown = reader["Hometown"].ToString(),
                                DepartmentId = (int)reader["DepartmentId"],
                                Department = new Department
                                {
                                    DepartmentId = (int)reader["DepartmentId"],
                                    DepartmentName = reader["DepartmentName"].ToString()
                                }
                            });
                        }
                    }
                }
            }
            return students;
        }

        private int GetTotalStudentsCount()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT COUNT(*) FROM tblStudent";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    return (int)cmd.ExecuteScalar();
                }
            }
        }

        private int GetTotalDepartmentsCount()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT COUNT(*) FROM tblDepartment";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    return (int)cmd.ExecuteScalar();
                }
            }
        }

        private decimal GetAverageCGPA()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT AVG(CAST(CGPA AS FLOAT)) FROM tblStudent WHERE CGPA > 0";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    var result = cmd.ExecuteScalar();
                    return result != DBNull.Value ? Convert.ToDecimal(result) : 0;
                }
            }
        }

        private decimal GetAverageSGPA()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT AVG(CAST(SGPA AS FLOAT)) FROM tblStudent WHERE SGPA > 0";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    var result = cmd.ExecuteScalar();
                    return result != DBNull.Value ? Convert.ToDecimal(result) : 0;
                }
            }
        }
    }
}