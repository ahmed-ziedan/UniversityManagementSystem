using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UniversityManagementSystem.Data;
using UniversityManagementSystem.Services;
using UniversityManagementSystem.ViewModels;

namespace UniversityManagementSystem.Controllers
{
    [Authorize(Roles = "Doctor")]
    public class AttendanceController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly IAttendanceService _attendanceService;
        private readonly UserManager<IdentityUser> _userManager;

        public AttendanceController(ApplicationDbContext db, IAttendanceService attendanceService,
            UserManager<IdentityUser> userManager)
        {
            _db = db;
            _attendanceService = attendanceService;
            _userManager = userManager;
        }

        private async Task<UniversityManagementSystem.Models.Doctor> GetCurrentDoctorAsync()
        {
            var userId = _userManager.GetUserId(User);
            return await _db.Doctors.FirstAsync(d => d.IdentityUserId == userId);
        }

        [HttpGet]
        public async Task<IActionResult> Take(int courseId, DateTime? sessionDate)
        {
            var doctor = await GetCurrentDoctorAsync();
            var course = await _db.Courses.FirstOrDefaultAsync(c => c.Id == courseId);

          
            if (course == null || course.DoctorId != doctor.Id)
                return Forbid();

            var date = sessionDate ?? DateTime.Today;

            var students = await _db.Enrollments
                .Where(e => e.CourseId == courseId && e.Status == "Enrolled")
                .Select(e => e.Student)
                .ToListAsync();

            var existingRecords = await _db.Attendances
                .Where(a => a.CourseId == courseId && a.SessionDate.Date == date.Date)
                .ToDictionaryAsync(a => a.StudentId, a => a.IsPresent);

            var model = new TakeAttendanceViewModel
            {
                CourseId = courseId,
                CourseTitle = course.Title,
                SessionDate = date,
                StudentRows = students.Select(s => new StudentAttendanceRowViewModel
                {
                    StudentId = s.Id,
                    StudentName = s.FullName,
                    StudentCode = s.StudentCode,
                    IsPresent = existingRecords.TryGetValue(s.Id, out var present) && present
                }).ToList()
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Take(TakeAttendanceViewModel model)
        {
            var doctor = await GetCurrentDoctorAsync();
            var course = await _db.Courses.FindAsync(model.CourseId);
            if (course == null || course.DoctorId != doctor.Id)
                return Forbid();

            foreach (var row in model.StudentRows)
            {
                var existing = await _db.Attendances.FirstOrDefaultAsync(a =>
                    a.StudentId == row.StudentId &&
                    a.CourseId == model.CourseId &&
                    a.SessionDate.Date == model.SessionDate.Date);

                if (existing != null)
                {
                    existing.IsPresent = row.IsPresent;
                }
                else
                {
                    _db.Attendances.Add(new UniversityManagementSystem.Models.Attendance
                    {
                        StudentId = row.StudentId,
                        CourseId = model.CourseId,
                        SessionDate = model.SessionDate,
                        IsPresent = row.IsPresent
                    });
                }
            }
            await _db.SaveChangesAsync();

      
            _attendanceService.RecalculateDebarredStatusForCourse(model.CourseId);

            TempData["Success"] = "Attendance was recorded and student status was updated.";
            return RedirectToAction(nameof(Take), new { courseId = model.CourseId, sessionDate = model.SessionDate });
        }
    }
}