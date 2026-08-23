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
            var courses = await _db.Courses.Where(c => c.DepartmentId == student.DepartmentId && c.IsActive ).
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

        [HttpPost]
        public async Task<IActionResult> Enroll(int courseId, string academicTerm)
        {
            var student = await GetCurrentStudentAsync();
            var course = await _db.Courses.FindAsync(courseId);

        
            if (student.Status != "Active")
            {
                TempData["Error"] = "Your status is inactive, you cannot register.";
                return RedirectToAction(nameof(AvailableCourses));
            }

         
            if (course == null || !course.IsActive)
            {
                TempData["Error"] = "The course is unavailable.";
                return RedirectToAction(nameof(AvailableCourses));
            }

      
            bool alreadyEnrolled = await _db.Enrollments.AnyAsync(e =>
                e.StudentId == student.Id && e.CourseId == courseId && e.AcademicTerm == academicTerm);
            if (alreadyEnrolled)
            {
                TempData["Error"] = "You are already registered for this course for this semster.";
                return RedirectToAction(nameof(AvailableCourses));
            }

        
            if (course.MaxStudent.HasValue)
            {
                var currentCount = await _db.Enrollments.CountAsync(e =>
                    e.CourseId == courseId && e.Status == "Enrolled");
                if (currentCount >= course.MaxStudent.Value)
                {
                    TempData["Error"] = "The course has reached its maximum capacity for students.";
                    return RedirectToAction(nameof(AvailableCourses));
                }
            }

            _db.Enrollments.Add(new Enrollment
            {
                StudentId = student.Id,
                CourseId = courseId,
                AcademicTerm = academicTerm,
                Status = "Enrolled"
            });
            await _db.SaveChangesAsync();

            TempData["Success"] = "enrolling was successful.";
            return RedirectToAction(nameof(AvailableCourses));
        }

    }
}