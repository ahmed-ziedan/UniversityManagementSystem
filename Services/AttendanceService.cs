using Microsoft.EntityFrameworkCore;
using UniversityManagementSystem.Data;

namespace UniversityManagementSystem.Services
{
    public class AttendanceService : IAttendanceService
    {
        private readonly ApplicationDbContext _db;
        public AttendanceService(ApplicationDbContext db) => _db = db;

        public decimal CalculateAttendancePercentage(int studentId, int courseId)
        {
            var totalSessions = _db.Attendances
                .Where(a => a.CourseId == courseId)
                .Select(a => a.SessionDate.Date)
                .Distinct()
                .Count();

            if (totalSessions == 0) return 100;

            var attendedSessions = _db.Attendances.Count(a =>
                a.StudentId == studentId && a.CourseId == courseId && a.IsPresent);

            return Math.Round((decimal)attendedSessions / totalSessions * 100, 2);
        }

        public void RecalculateDebarredStatus(int studentId, int courseId)
        {
            var enrollment = _db.Enrollments.FirstOrDefault(e =>
                e.StudentId == studentId && e.CourseId == courseId && e.Status == "Enrolled");
            if (enrollment == null) return;

            var course = _db.Courses.Find(courseId);
            var percentage = CalculateAttendancePercentage(studentId, courseId);

      
            enrollment.IsDebarred = percentage < course.MinAttendancePrecentage;
            _db.SaveChanges();
        }

        public void RecalculateDebarredStatusForCourse(int courseId)
        {
            var studentIds = _db.Enrollments
                .Where(e => e.CourseId == courseId && e.Status == "Enrolled")
                .Select(e => e.StudentId)
                .ToList();

            foreach (var studentId in studentIds)
                RecalculateDebarredStatus(studentId, courseId);
        }
    }
}