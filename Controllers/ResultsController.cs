using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UniversityManagementSystem.Data;
using UniversityManagementSystem.Services;
using UniversityManagementSystem.ViewModels;

namespace UniversityManagementSystem.Controllers
{
    [Authorize(Roles = "Student")]
    public class ResultsController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IAttendanceService _attendanceService;
        private readonly IGradeService _gradeService;

        public ResultsController(ApplicationDbContext db, UserManager<IdentityUser> userManager,
            IAttendanceService attendanceService, IGradeService gradeService)
        {
            _db = db;
            _userManager = userManager;
            _attendanceService = attendanceService;
            _gradeService = gradeService;
        }

        public async Task<IActionResult> MyResults()
        {
            var userId = _userManager.GetUserId(User);
            var student = await _db.Students.FirstAsync(s => s.IdentityUserId == userId);

            var enrollments = await _db.Enrollments
                .Where(e => e.StudentId == student.Id)
                .Include(e => e.Course)
                .ToListAsync();

            var model = new StudentResultViewModel
            {
                StudentName = student.FullName,
                Results = enrollments.Select(e =>
                {
                    var grade = _db.Grades.FirstOrDefault(g =>
                        g.CourseId == e.CourseId && g.StudentId == student.Id);

                    return new StudentResultRowViewModel
                    {
                        CourseTitle = e.Course.Title,
                        AttendancePercentage = _attendanceService.CalculateAttendancePercentage(student.Id, e.CourseId),
                        IsDebarred = e.IsDebarred,
                        MidtermScore = grade?.MidtermScore ?? 0,
                        QuizScore = grade?.QuizScore ?? 0,
                        FinalScore = grade?.FinalScore ?? 0,
                        TotalScore = grade?.TotalScore ?? 0,
                        Result = _gradeService.DetermineResult(student.Id, e.CourseId)
                    };
                }).ToList()
            };

            return View(model);
        }
    }
}