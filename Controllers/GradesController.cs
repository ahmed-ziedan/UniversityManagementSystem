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
    [Authorize(Roles = "Doctor")]
    public class GradesController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly IGradeService _gradeService;
        private readonly UserManager<IdentityUser> _userManager;

        public GradesController(ApplicationDbContext db, IGradeService gradeService,
            UserManager<IdentityUser> userManager)
        {
            _db = db;
            _gradeService = gradeService;
            _userManager = userManager;
        }

        private async Task<Doctor> GetCurrentDoctorAsync()
        {
            var userId = _userManager.GetUserId(User);
            return await _db.Doctors.FirstAsync(d => d.IdentityUserId == userId);
        }

        [HttpGet]
        public async Task<IActionResult> Enter(int courseId)
        {
            var doctor = await GetCurrentDoctorAsync();
            var course = await _db.Courses.FirstOrDefaultAsync(c => c.Id == courseId);

           
            if (course == null || course.DoctorId != doctor.Id)
                return Forbid();

            var students = await _db.Enrollments
                .Where(e => e.CourseId == courseId && e.Status == "Enrolled")
                .Select(e => e.Student)
                .ToListAsync();

            var existingGrades = await _db.Grades
                .Where(g => g.CourseId == courseId)
                .ToDictionaryAsync(g => g.StudentId);

            var model = new EnterGradesViewModel
            {
                CourseId = courseId,
                CourseTitle = course.Title,
                MidtermMax = existingGrades.Values.FirstOrDefault()?.MidtermMax ?? 20,
                QuizMax = existingGrades.Values.FirstOrDefault()?.QuizMax ?? 10,
                FinalMax = existingGrades.Values.FirstOrDefault()?.FinalMax ?? 70,
                StudentRows = students.Select(s => new StudentGradeRowViewModel
                {
                    StudentId = s.Id,
                    StudentName = s.FullName,
                    StudentCode = s.StudentCode,
                    MidtermScore = existingGrades.TryGetValue(s.Id, out var g) ? g.MidtermScore : 0,
                    QuizScore = existingGrades.TryGetValue(s.Id, out var g2) ? g2.QuizScore : 0,
                    FinalScore = existingGrades.TryGetValue(s.Id, out var g3) ? g3.FinalScore : 0,
                }).ToList()
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Enter(EnterGradesViewModel model)
        {
            var doctor = await GetCurrentDoctorAsync();
            var course = await _db.Courses.FindAsync(model.CourseId);
            if (course == null || course.DoctorId != doctor.Id)
                return Forbid();

            var errors = new List<string>();

            foreach (var row in model.StudentRows)
            {
                var grade = await _db.Grades.FirstOrDefaultAsync(g =>
                    g.StudentId == row.StudentId && g.CourseId == model.CourseId);

                var isNew = grade == null;
                grade ??= new Grade { StudentId = row.StudentId, CourseId = model.CourseId };

                grade.MidtermScore = row.MidtermScore;
                grade.MidtermMax = model.MidtermMax;
                grade.QuizScore = row.QuizScore;
                grade.QuizMax = model.QuizMax;
                grade.FinalScore = row.FinalScore;
                grade.FinalMax = model.FinalMax;

                var (isValid, errorMessage) = _gradeService.ValidateGrade(grade);
                if (!isValid)
                {
                    errors.Add($"{row.StudentName}: {errorMessage}");
                    continue; 
                }

                if (isNew)
                    _db.Grades.Add(grade);
            }

            if (errors.Any())
            {
                TempData["Errors"] = string.Join(" | ", errors);
            }

            await _db.SaveChangesAsync();

            TempData["Success"] = errors.Any()
                ? "Valid grades were saved. Some rows were skipped due to errors (see details below)."
                : "All grades saved successfully.";

            return RedirectToAction(nameof(Enter), new { courseId = model.CourseId });
        }
    }
}