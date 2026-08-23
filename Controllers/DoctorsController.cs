using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

using System.Collections.Generic;
using System.Linq;

using UniversityManagementSystem.Data;
using UniversityManagementSystem.Models;
using UniversityManagementSystem.Utilities;

namespace UniversityManagementSystem.Controllers
{
    [Authorize(Roles ="Admin")]
    public class DoctorsController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<IdentityUser> _userManager;

        public DoctorsController(ApplicationDbContext db, UserManager<IdentityUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        // GET: Doctors
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _db.Doctors.Include(d => d.Department);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: Doctors/Details/5
        public async Task<IActionResult> Details(int? Id)
        {
            if (Id == null)
            {
                return NotFound();
            }

            var doctor = await _db.Doctors
                .Include(d => d.Department)
                .FirstOrDefaultAsync(m => m.Id == Id);
            if (doctor == null)
            {
                return NotFound();
            }

            return View(doctor);
        }

        // GET: Doctors/Create
        public IActionResult Create()
        {
            ViewData["DepartmentId"] = new SelectList(_db.Departments, "Id", "Name");
            return View();
        }

        // POST: Doctors/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,FullName,Email,DepartmentId")] Doctor doctor)
        {
            if (ModelState.IsValid)
            {
                var identityUser = new IdentityUser
                {
                    UserName = doctor.Email,
                    Email = doctor.Email,
                    EmailConfirmed = true
                };

                var generatedPassword = PasswordGenerator.Generate();
                var result = await _userManager.CreateAsync(identityUser, generatedPassword);

                if (!result.Succeeded)
                {
                    foreach (var error in result.Errors)
                        ModelState.AddModelError("", error.Description);

                    ViewData["DepartmentId"] = new SelectList(_db.Departments, "Id", "Name", doctor.DepartmentId);
                    return View(doctor);
                }

                await _userManager.AddToRoleAsync(identityUser, "Doctor");

                doctor.IdentityUserId = identityUser.Id;
                _db.Add(doctor);
                await _db.SaveChangesAsync();

                TempData["GeneratedAccountEmail"] = doctor.Email;
                TempData["GeneratedPassword"] = generatedPassword;

                return RedirectToAction(nameof(Index));
            }
            ViewData["DepartmentId"] = new SelectList(_db.Departments, "Id", "Name", doctor.DepartmentId);
            return View(doctor);
        }

        // GET: Doctors/Edit/5
        public async Task<IActionResult> Edit(int? Id)
        {
          if(Id == null)
                return NotFound();

            var doctor = await _db.Doctors.FindAsync(Id);
            if (doctor == null)
            {
                return NotFound();
            }
            ViewData["DepartmentId"] = new SelectList(_db.Departments, "Id", "Name", doctor.DepartmentId);
            return View(doctor);
        }

        // POST: Doctors/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int Id, [Bind("Id,FullName,Email,DepartmentId")] Doctor doctor)
        {
            if (Id != doctor.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _db.Update(doctor);
                    await _db.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DoctorExists(doctor.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["DepartmentId"] = new SelectList(_db.Departments, "Id", "Name", doctor.DepartmentId);
            return View(doctor);
        }

        // GET: Doctors/Delete/5
        public async Task<IActionResult> Delete(int? Id)
        {
            if (Id == null)
            {
                return NotFound();
            }

            var doctor = await _db.Doctors
                .Include(d=>d.Department)
                .FirstOrDefaultAsync(m => m.Id == Id);
            if (doctor == null)
            {
                return NotFound();
            }

            return View(doctor);
        }

        // POST: Doctors/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int Id)
        {
            var doctor = await _db.Doctors.FindAsync(Id);
            if (doctor != null)
            {
                _db.Doctors.Remove(doctor);
            }

            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool DoctorExists(int Id)
        {
            return _db.Doctors.Any(e => e.Id == Id);
        }
    }
}
