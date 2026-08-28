using UniversityManagementSystem.Models;

namespace UniversityManagementSystem.Services
{
    public interface ICurrentUserService
    {
        Task<Doctor?> GetCurrentDoctorAsync();
        Task<Student?> GetCurrentStudentAsync();
    }
}
