using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using UniversityManagementSystem.Models;

namespace UniversityManagementSystem.Data
{
    public static class SeedData
    {
        public static async Task InitializeAsync(IServiceProvider services)
        {
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = services.GetRequiredService<UserManager<IdentityUser>>();

            string[] roles = { "Admin", "Doctor", "Student" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));
            }

            var adminEmail = "admin@university.local";
            if (await userManager.FindByEmailAsync(adminEmail) == null)
            {
                var admin = new IdentityUser { UserName = adminEmail, Email = adminEmail, EmailConfirmed = true };
                var result = await userManager.CreateAsync(admin, "Admin@123");
                if (result.Succeeded)
                    await userManager.AddToRoleAsync(admin, "Admin");
            }

            var doctorEmail = "doctor@university.local";
            var doctorUser = await userManager.FindByEmailAsync(doctorEmail);

            if (doctorUser == null)
            {
                doctorUser = new IdentityUser
                {
                    UserName = doctorEmail,
                    Email = doctorEmail,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(doctorUser, "Doctor@123");

                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(doctorUser, "Doctor");

                    var dbContext = services.GetRequiredService<ApplicationDbContext>(); 

                 
                    var firstDepartment = dbContext.Departments.FirstOrDefault();

                    if (firstDepartment != null)
                    {
                        var doctor = new Doctor
                        {
                            FullName = "Belal fadl",
                            Email = doctorEmail,
                            DepartmentId = firstDepartment.Id,
                            IdentityUserId = doctorUser.Id
                        };

                        dbContext.Doctors.Add(doctor);
                        await dbContext.SaveChangesAsync();

                        var firstCourse = dbContext.Courses.FirstOrDefault(c => c.DoctorId == null);
                        if (firstCourse != null)
                        {
                            firstCourse.DoctorId = doctor.Id;
                            await dbContext.SaveChangesAsync();
                        }
                    }
                }
            }

            var studentEmail = "student@university.local";
            if (await userManager.FindByEmailAsync(studentEmail) == null)
            {
                var studentUser = new IdentityUser { UserName = studentEmail, Email = studentEmail, EmailConfirmed = true };
                var result = await userManager.CreateAsync(studentUser, "Student@123");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(studentUser, "Student");

                    var dbContext = services.GetRequiredService<ApplicationDbContext>();
                    var firstDepartment = dbContext.Departments.FirstOrDefault();

                    if (firstDepartment != null)
                    {
                        dbContext.Students.Add(new Student
                        {
                            StudentCode = "STU001",
                            FullName = "Ahmed Salah",
                            Email = studentEmail,
                            DepartmentId = firstDepartment.Id,
                            Status = "Active",
                            IdentityUserId = studentUser.Id
                        });
                        await dbContext.SaveChangesAsync();
                    }
                }
            }
        }
    }
}
