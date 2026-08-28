using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UniversityManagementSystem.Data;

namespace UniversityManagementSystem.ViewComponents
{
    public class CurrentUserNameViewComponent : ViewComponent
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<IdentityUser> _userManager;

        public CurrentUserNameViewComponent(ApplicationDbContext db, UserManager<IdentityUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            if (UserClaimsPrincipal.Identity == null || !UserClaimsPrincipal.Identity.IsAuthenticated)
                return Content("");

            if (UserClaimsPrincipal.IsInRole("Admin"))
                return Content("Admin");

            var userId = _userManager.GetUserId(UserClaimsPrincipal);
            string? name = null;

            if (UserClaimsPrincipal.IsInRole("Doctor"))
            {
                var doctor = await _db.Doctors.FirstOrDefaultAsync(d => d.IdentityUserId == userId);
                name = doctor?.FullName;
            }
            else if (UserClaimsPrincipal.IsInRole("Student"))
            {
                var student = await _db.Students.FirstOrDefaultAsync(s => s.IdentityUserId == userId);
                name = student?.FullName;
            }

            return Content(name ?? UserClaimsPrincipal.Identity.Name ?? "");
        }
    }
}