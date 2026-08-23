using UniversityManagementSystem.Models;

namespace UniversityManagementSystem.Services
{
    public interface IGradeService
    {
        (bool IsValid, string ErrorMessage) ValidateGrade(Grade grade);
        string DetermineResult(int studentId, int courseId);
    }
}