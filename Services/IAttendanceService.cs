namespace UniversityManagementSystem.Services
{
    public interface IAttendanceService
    {
        decimal CalculateAttendancePercentage(int studentId, int courseId);
        void RecalculateDebarredStatus(int studentId, int courseId);
        void RecalculateDebarredStatusForCourse(int courseId);
    }
}
