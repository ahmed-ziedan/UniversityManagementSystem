using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UniversityManagementSystem.Data;
using UniversityManagementSystem.Models;
using UniversityManagementSystem.Services;
using UniversityManagementSystem.ViewModels;

namespace UniversityManagementSystem.Controllers
{

    [Authorize(Roles = "Student")]
    public class EnrollmentsController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly ICurrentUserService _currentUser;

        public EnrollmentsController(ApplicationDbContext db, UserManager<IdentityUser> userManager, ICurrentUserService currentUser)
        {
            _db = db;
            _userManager = userManager;
            _currentUser = currentUser;
        }



        public async Task<IActionResult> AvailableCourses()
        {
            var student = await _currentUser.GetCurrentStudentAsync();
            var courses = await _db.Courses.Where(c => c.DepartmentId == student.DepartmentId && c.IsActive).
                Select(c => new AvailableCourseViewModel
                {
                    CourseId = c.Id,
                    CourseCode = c.CourseId,
                    CreditHours = c.CreditHours,
                    Title = c.Title,
                    DoctorName = c.Doctor != null ? c.Doctor.FullName : "UNKNOWN",
                    EnrolledCount = c.Enrollments.Count(s => s.Status == "Enrolled"),
                    MaxStudent = c.MaxStudent,
                    AlreadyEnrolled = c.Enrollments.Any(e => e.StudentId == student.Id && e.Status == "Enrolled"),
                    EnrollmentId = c.Enrollments
                        .Where(e => e.StudentId == student.Id && e.Status == "Enrolled")
                        .Select(e => (int?)e.Id)
                        .FirstOrDefault()

                }).ToListAsync();

            return View(courses);

        }
        

        [HttpPost]
        public async Task<IActionResult> Enroll(int courseId, string academicTerm)
        {
            var student = await _currentUser.GetCurrentStudentAsync();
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

        [HttpPost]
        public async Task<IActionResult> Drop(int enrollmentId)
        {
            var student = await _currentUser.GetCurrentStudentAsync();

            if (student == null) return Forbid();

            var enrollment = await _db.Enrollments.FirstOrDefaultAsync(e =>
                e.Id == enrollmentId && e.StudentId == student.Id);

            if (enrollment == null) return NotFound();

         
            var hasGrades = await _db.Grades.AnyAsync(g =>
                g.StudentId == student.Id && g.CourseId == enrollment.CourseId);
            if (hasGrades)
            {
                TempData["Error"] = "The course cannot be deleted after grades recorded.";
                return RedirectToAction(nameof(AvailableCourses));
            }

            enrollment.Status = "Dropped";
            await _db.SaveChangesAsync();
            TempData["Success"] = "Course deleted.";
            return RedirectToAction(nameof(AvailableCourses));
        }

        //ADMIN ROLES
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Index()
        {
            var enrollments = await _db.Enrollments
                .Include(e => e.Student).Include(e => e.Course)
                .ToListAsync();
            return View(enrollments);
        }

        [Authorize(Roles = "Admin"), HttpPost]
        public async Task<IActionResult> Cancel(int id)
        {
            var enrollment = await _db.Enrollments.FindAsync(id);
            if (enrollment != null)
            {
                enrollment.Status = "Dropped";
                await _db.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

    }


}