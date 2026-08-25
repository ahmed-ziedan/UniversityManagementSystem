using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UniversityManagementSystem.Data;
using UniversityManagementSystem.Services;
using UniversityManagementSystem.ViewModels;

namespace UniversityManagementSystem.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IAttendanceService _attendanceService;

        public HomeController(ApplicationDbContext db, UserManager<IdentityUser> userManager,
            IAttendanceService attendanceService)
        {
            _db = db;
            _userManager = userManager;
            _attendanceService = attendanceService;
        }

        public async Task<IActionResult> Index()
        {
            if (User.Identity == null || !User.Identity.IsAuthenticated)
                return View(new HomeDashboardViewModel());

            var model = new HomeDashboardViewModel();
            var userId = _userManager.GetUserId(User);


            if (User.IsInRole("Admin"))
            {
                model.Admin = new AdminDashboardViewModel
                {
                    TotalStudents = await _db.Students.CountAsync(),
                    TotalDoctors = await _db.Doctors.CountAsync(),
                    TotalCourses = await _db.Courses.CountAsync(),
                    TotalDepartments = await _db.Departments.CountAsync(),
                    DebarredStudentsCount = await _db.Enrollments.CountAsync(e => e.IsDebarred)
                };
            }
            else if (User.IsInRole("Doctor"))
            {
                var doctor = await _db.Doctors.FirstAsync(d => d.IdentityUserId == userId);

                var courses = await _db.Courses
                    .Where(c => c.DoctorId == doctor.Id)
                    .Select(c => new DoctorCourseSummaryViewModel
                    {
                        CourseId = c.Id,
                        CourseTitle = c.Title,
                        EnrolledStudentsCount = _db.Enrollments.Count(e => e.CourseId == c.Id && e.Status == "Enrolled")
                    })
                    .ToListAsync();

                model.Doctor = new DoctorDashboardViewModel
                {
                    DoctorName = doctor.FullName,
                    Courses = courses
                };
            }
            else if (User.IsInRole("Student"))
            {
                var student = await _db.Students.FirstAsync(s => s.IdentityUserId == userId);

                var enrollments = await _db.Enrollments
                    .Where(e => e.StudentId == student.Id)
                    .Include(e => e.Course)
                    .ToListAsync();

                model.Student = new StudentDashboardViewModel
                {
                    StudentName = student.FullName,
                    Courses = enrollments.Select(e => new StudentCourseSummaryViewModel
                    {
                        CourseTitle = e.Course.Title,
                        AttendancePercentage = _attendanceService.CalculateAttendancePercentage(student.Id, e.CourseId),
                        IsDebarred = e.IsDebarred
                    }).ToList()
                };
            }


            ViewData["DisplayName"] = User.IsInRole("Admin") ? "Admin"
    : model.Doctor?.DoctorName ?? model.Student?.StudentName ?? User.Identity!.Name;

            return View(model);
        }

        public IActionResult Privacy() => View();

        public IActionResult Error() => View();
    }
}