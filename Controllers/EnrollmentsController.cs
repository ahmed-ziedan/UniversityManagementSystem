using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UniversityManagementSystem.Data;
using UniversityManagementSystem.Models;
using UniversityManagementSystem.ViewModels;

namespace UniversityManagementSystem.Controllers
{

    [Authorize(Roles = "Student")]
    public class EnrollmentsController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<IdentityUser> _userManager;

        public EnrollmentsController(ApplicationDbContext db, UserManager<IdentityUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        private async Task<Student> GetCurrentStudentAsync()
        {
            var userId = _userManager.GetUserId(User);
            return await _db.Students.FirstAsync(s => s.IdentityUserId == userId);

        }

        public async Task<IActionResult> AvailableCourses()
        {
            var student = await GetCurrentStudentAsync();
            var courses = _db.Courses.Where(c => c.DepartmentId == student.DepartmentId).
                Select(c => new AvailableCourseViewModel
                {
                    CourseId = c.Id,
                    CourseCode = c.CourseId,
                    CreditHours = c.CreditHours,
                    Title = c.Title,
                    DoctorName = c.Doctor != null ? c.Doctor.FullName : "UNKNOWN",
                    EnrolledCount = c.Enrollments.Count(s => s.Status == "Enrolled"),
                    MaxStudent = c.MaxStudent,
                    AlreadyEnrolled = c.Enrollments.Any(e => e.StudentId == student.Id && e.Status == "Enrolled")

                }).ToListAsync();

            return View(courses);

        } 
    }
}