using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Runtime.InteropServices;
using UniversityManagementSystem.Data;
using UniversityManagementSystem.Models;

namespace UniversityManagementSystem.Services
{
    public class CurrentUserService : ICurrentUserService
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CurrentUserService(ApplicationDbContext db, UserManager<IdentityUser> userManager, IHttpContextAccessor httpContextAccessor)
        {
            _db = db;
            _userManager = userManager;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<Doctor?> GetCurrentDoctorAsync()
        {
            var user = _httpContextAccessor.HttpContext?.User;
            if (user == null) return null;

            var userId = _userManager.GetUserId(user);
            return await _db.Doctors.FirstOrDefaultAsync(d=> d.IdentityUserId == userId);

        }

        public async Task<Student?> GetCurrentStudentAsync()
        {
            var user = _httpContextAccessor.HttpContext?.User;
            if (user == null) return null;

            var userId = _userManager.GetUserId(user);
            return await _db.Students.FirstOrDefaultAsync(s=>s.IdentityUserId == userId);
        }
    }
}
