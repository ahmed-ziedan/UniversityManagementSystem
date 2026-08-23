using UniversityManagementSystem.Data;
using UniversityManagementSystem.Models;

namespace UniversityManagementSystem.Services
{
    public class GradeService : IGradeService
    {
        private readonly ApplicationDbContext _db;
        public GradeService(ApplicationDbContext db) => _db = db;

        public (bool IsValid, string ErrorMessage) ValidateGrade(Grade grade)
        {
            if (grade.MidtermScore < 0 || grade.MidtermScore > grade.MidtermMax)
                return (false, $"Midterm score must be between 0 and {grade.MidtermMax}.");

            if (grade.QuizScore < 0 || grade.QuizScore > grade.QuizMax)
                return (false, $"Quiz score must be between 0 and {grade.QuizMax}.");

            if (grade.FinalScore < 0 || grade.FinalScore > grade.FinalMax)
                return (false, $"Final score must be between 0 and {grade.FinalMax}.");

            return (true, string.Empty);
        }

        public string DetermineResult(int studentId, int courseId)
        {
           
            var enrollment = _db.Enrollments.FirstOrDefault(e =>
                e.StudentId == studentId && e.CourseId == courseId);

            if (enrollment == null)
                return "Not Enrolled";

            if (enrollment.IsDebarred)
                return "Debarred";

            var grade = _db.Grades.FirstOrDefault(g =>
                g.StudentId == studentId && g.CourseId == courseId);

            if (grade == null)
                return "Grades not entered.";

            var course = _db.Courses.Find(courseId);
            if (course == null)
                return "Course is not found";

            return grade.TotalScore >= course.PassMark ? "Passed" : "Failed";
        }
    }
}