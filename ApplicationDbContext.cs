using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Models;
using System.Xml;

namespace StudentManagementSystem.Data
{
    public class ApplicationDbContext : DbContext
    {
 

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Student> Students { get; set; }
        public DbSet<Department> Departments { get; set; }

        public DbSet<Timetable> Timetable { get; set; }

        

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure Student table
            modelBuilder.Entity<Student>()
                .ToTable("tblStudent");

            modelBuilder.Entity<Student>()
                .HasOne(s => s.Department)
                .WithMany(d => d.Students)
                .HasForeignKey(s => s.DepartmentId);

            // Configure Department table
            modelBuilder.Entity<Department>()
                .ToTable("tblDepartment");

            // Seed data for departments
            modelBuilder.Entity<Department>().HasData(
                new Department { DepartmentId = 1, DepartmentName = "Computer Science" },
                new Department { DepartmentId = 2, DepartmentName = "Electronics" },
                new Department { DepartmentId = 3, DepartmentName = "Mechanical" },
                new Department { DepartmentId = 4, DepartmentName = "Civil" }
            );

            modelBuilder.Entity<Timetable>().ToTable("tblTimetable");

        }
    }
}

