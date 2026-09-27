using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using UniversityManagementSystem.Models;

namespace UniversityManagementSystem.Data
{
    public static class SeedData
    {
        // Same password used for every generated Doctor/Student account below,
        // so you can log in as any of them without hunting for credentials.
        private const string DoctorDemoPassword = "Doctor@123";
        private const string StudentDemoPassword = "Student@123";
        private const string AcademicTerm = "Fall 2026";

        public static async Task InitializeAsync(IServiceProvider services)
        {
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = services.GetRequiredService<UserManager<IdentityUser>>();
            var db = services.GetRequiredService<ApplicationDbContext>();

            await SeedRolesAsync(roleManager);
            await SeedAdminAsync(userManager);

            // Every step below only adds records that don't already exist yet
            // (matched by name / email / course code). That means:
            //   - it's safe to run every time the app starts
            //   - you can add more rows to the *Seeds arrays below at any time
            //     and just restart the app — no need to drop the database.
            var departments = await SeedDepartmentsAsync(db);
            var doctors = await SeedDoctorsAsync(db, userManager, departments);
            var courses = await SeedCoursesAsync(db, departments, doctors);
            var students = await SeedStudentsAsync(db, userManager, departments);
            var enrollments = await SeedEnrollmentsAsync(db, students, courses);
            await SeedGradesAsync(db, enrollments);
            await SeedAttendanceAsync(db, enrollments);
        }

        private static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager)
        {
            string[] roles = { "Admin", "Doctor", "Student" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        private static async Task SeedAdminAsync(UserManager<IdentityUser> userManager)
        {
            const string adminEmail = "admin@university.local";
            if (await userManager.FindByEmailAsync(adminEmail) != null) return;

            var admin = new IdentityUser { UserName = adminEmail, Email = adminEmail, EmailConfirmed = true };
            var result = await userManager.CreateAsync(admin, "Admin@123");
            if (result.Succeeded)
                await userManager.AddToRoleAsync(admin, "Admin");
        }

        // ---------------- Departments ----------------

        private static readonly (string Name, string Description)[] DepartmentSeeds =
        {
            ("Computer Science",        "Software, algorithms and systems"),
            ("Information Systems",     "Business-facing information technology"),
            ("Business Administration", "Management and business fundamentals"),
            ("Engineering",             "Core engineering principles and design"),
        };

        private static async Task<List<Department>> SeedDepartmentsAsync(ApplicationDbContext db)
        {
            var existing = await db.Departments.ToDictionaryAsync(d => d.Name);
            var addedAny = false;

            foreach (var seed in DepartmentSeeds)
            {
                if (existing.ContainsKey(seed.Name)) continue;

                var department = new Department { Name = seed.Name, Description = seed.Description, IsActive = true };
                db.Departments.Add(department);
                existing[seed.Name] = department;
                addedAny = true;
            }

            if (addedAny) await db.SaveChangesAsync();
            return existing.Values.ToList();
        }

        // ---------------- Doctors ----------------

        private static readonly (string FullName, string Email, string DepartmentName)[] DoctorSeeds =
        {
            ("Belal Fadl",    "doctor@university.local",        "Computer Science"),
            ("Mona Youssef",  "mona.youssef@university.local",  "Information Systems"),
            ("Sameh Adel",    "sameh.adel@university.local",    "Business Administration"),
            ("Rania Mahmoud", "rania.mahmoud@university.local", "Computer Science"),
            ("Tarek Hussein", "tarek.hussein@university.local", "Engineering"),
        };

        private static async Task<List<Doctor>> SeedDoctorsAsync(
            ApplicationDbContext db, UserManager<IdentityUser> userManager, List<Department> departments)
        {
            var existing = await db.Doctors.ToDictionaryAsync(d => d.Email);
            var addedAny = false;

            foreach (var seed in DoctorSeeds)
            {
                if (existing.ContainsKey(seed.Email)) continue;

                var department = departments.First(d => d.Name == seed.DepartmentName);
                var identityUser = await GetOrCreateUserAsync(userManager, seed.Email, DoctorDemoPassword, "Doctor");

                var doctor = new Doctor
                {
                    FullName = seed.FullName,
                    Email = seed.Email,
                    DepartmentId = department.Id,
                    IdentityUserId = identityUser.Id
                };

                db.Doctors.Add(doctor);
                existing[seed.Email] = doctor;
                addedAny = true;
            }

            if (addedAny) await db.SaveChangesAsync();
            return existing.Values.ToList();
        }

        // ---------------- Courses ----------------

        private static readonly (string CourseId, string Title, int CreditHours, string DepartmentName, string? DoctorEmail, int? MaxStudent)[] CourseSeeds =
        {
            ("CS101",  "Intro to Programming",     3, "Computer Science",        "doctor@university.local",        40),
            ("CS201",  "Data Structures",          3, "Computer Science",        "doctor@university.local",        35),
            ("CS301",  "Database Systems",         3, "Computer Science",        "rania.mahmoud@university.local", 35),
            ("CS302",  "Operating Systems",        3, "Computer Science",        "rania.mahmoud@university.local", 35),
            ("IS101",  "Intro to Info Systems",    3, "Information Systems",     "mona.youssef@university.local",  40),
            ("IS201",  "Systems Analysis",         3, "Information Systems",     "mona.youssef@university.local",  35),
            ("BA101",  "Principles of Management", 2, "Business Administration", "sameh.adel@university.local",    50),
            ("BA201",  "Marketing Fundamentals",   2, "Business Administration", "sameh.adel@university.local",    50),
            ("ENG101", "Engineering Mechanics",    3, "Engineering",             "tarek.hussein@university.local", 30),
            ("ENG201", "Circuit Analysis",         3, "Engineering",             "tarek.hussein@university.local", 30),
        };

        private static async Task<List<Course>> SeedCoursesAsync(
            ApplicationDbContext db, List<Department> departments, List<Doctor> doctors)
        {
            var existing = await db.Courses.ToDictionaryAsync(c => c.CourseId);
            var addedAny = false;

            foreach (var seed in CourseSeeds)
            {
                if (existing.ContainsKey(seed.CourseId)) continue;

                var department = departments.First(d => d.Name == seed.DepartmentName);
                var doctor = seed.DoctorEmail == null ? null : doctors.FirstOrDefault(d => d.Email == seed.DoctorEmail);

                var course = new Course
                {
                    CourseId = seed.CourseId,
                    Title = seed.Title,
                    CreditHours = seed.CreditHours,
                    DepartmentId = department.Id,
                    DoctorId = doctor?.Id,
                    PassMark = 60,
                    MinAttendancePercentage = 70,
                    MaxStudent = seed.MaxStudent
                };

                db.Courses.Add(course);
                existing[seed.CourseId] = course;
                addedAny = true;
            }

            if (addedAny) await db.SaveChangesAsync();
            return existing.Values.ToList();
        }

        // ---------------- Students ----------------
        // Add more rows here any time you want more test students —
        // just keep the StudentCode/Email unique and re-run the app.

        private static readonly (string Code, string FullName, string Email, string DepartmentName)[] StudentSeeds =
        {
            ("STU001", "Ahmed Salah",    "student@university.local",        "Computer Science"),
            ("STU002", "Mariam Adel",    "mariam.adel@university.local",    "Computer Science"),
            ("STU003", "Youssef Hassan", "youssef.hassan@university.local", "Computer Science"),
            ("STU004", "Nour Ibrahim",   "nour.ibrahim@university.local",   "Computer Science"),
            ("STU013", "Amir Sobhy",     "amir.sobhy@university.local",     "Computer Science"),
            ("STU014", "Dina Kamal",     "dina.kamal@university.local",     "Computer Science"),
            ("STU015", "Hossam Nagy",    "hossam.nagy@university.local",    "Computer Science"),
            ("STU016", "Reem Fouad",     "reem.fouad@university.local",     "Computer Science"),
            ("STU017", "Sherif Adly",    "sherif.adly@university.local",    "Computer Science"),

            ("STU005", "Omar Khaled",    "omar.khaled@university.local",    "Information Systems"),
            ("STU006", "Salma Tarek",    "salma.tarek@university.local",    "Information Systems"),
            ("STU007", "Karim Fathy",    "karim.fathy@university.local",    "Information Systems"),
            ("STU008", "Hana Mostafa",   "hana.mostafa@university.local",   "Information Systems"),
            ("STU018", "Ahmed Reda",     "ahmed.reda@university.local",     "Information Systems"),
            ("STU019", "Yasmin Saeed",   "yasmin.saeed@university.local",   "Information Systems"),
            ("STU020", "Mahmoud Zaki",   "mahmoud.zaki@university.local",   "Information Systems"),
            ("STU021", "Nadia Farouk",   "nadia.farouk@university.local",   "Information Systems"),

            ("STU009", "Ziad Ramadan",   "ziad.ramadan@university.local",   "Business Administration"),
            ("STU010", "Laila Samir",    "laila.samir@university.local",    "Business Administration"),
            ("STU011", "Mohamed Ashraf", "mohamed.ashraf@university.local", "Business Administration"),
            ("STU012", "Farida Nabil",   "farida.nabil@university.local",   "Business Administration"),
            ("STU022", "Islam Rushdy",   "islam.rushdy@university.local",   "Business Administration"),
            ("STU023", "Rana Gaber",     "rana.gaber@university.local",     "Business Administration"),
            ("STU024", "Bassem Anwar",   "bassem.anwar@university.local",   "Business Administration"),
            ("STU025", "Aya Mamdouh",    "aya.mamdouh@university.local",    "Business Administration"),

            ("STU026", "Hassan Younis",  "hassan.younis@university.local",  "Engineering"),
            ("STU027", "Marwa Shawky",   "marwa.shawky@university.local",   "Engineering"),
            ("STU028", "Khaled Ismail",  "khaled.ismail@university.local",  "Engineering"),
            ("STU029", "Sara Ehab",      "sara.ehab@university.local",      "Engineering"),
            ("STU030", "Amr Nassar",     "amr.nassar@university.local",     "Engineering"),
        };

        private static async Task<List<Student>> SeedStudentsAsync(
            ApplicationDbContext db, UserManager<IdentityUser> userManager, List<Department> departments)
        {
            var existing = await db.Students.ToDictionaryAsync(s => s.Email);
            var addedAny = false;

            foreach (var seed in StudentSeeds)
            {
                if (existing.ContainsKey(seed.Email)) continue;

                var department = departments.First(d => d.Name == seed.DepartmentName);
                var identityUser = await GetOrCreateUserAsync(userManager, seed.Email, StudentDemoPassword, "Student");

                var student = new Student
                {
                    StudentCode = seed.Code,
                    FullName = seed.FullName,
                    Email = seed.Email,
                    DepartmentId = department.Id,
                    Status = "Active",
                    IdentityUserId = identityUser.Id
                };

                db.Students.Add(student);
                existing[seed.Email] = student;
                addedAny = true;
            }

            if (addedAny) await db.SaveChangesAsync();
            return existing.Values.ToList();
        }

        // ---------------- Enrollments ----------------
        // Every student gets enrolled in every course offered by their own department.

        private static async Task<List<Enrollment>> SeedEnrollmentsAsync(
            ApplicationDbContext db, List<Student> students, List<Course> courses)
        {
            var existingKeys = (await db.Enrollments
                    .Select(e => new { e.StudentId, e.CourseId, e.AcademicTerm })
                    .ToListAsync())
                .Select(e => (e.StudentId, e.CourseId, e.AcademicTerm))
                .ToHashSet();

            var toAdd = new List<Enrollment>();

            foreach (var student in students)
            {
                var departmentCourses = courses.Where(c => c.DepartmentId == student.DepartmentId);
                foreach (var course in departmentCourses)
                {
                    var key = (student.Id, course.Id, AcademicTerm);
                    if (existingKeys.Contains(key)) continue;

                    toAdd.Add(new Enrollment
                    {
                        StudentId = student.Id,
                        CourseId = course.Id,
                        AcademicTerm = AcademicTerm,
                        EnrollmentDate = DateTime.Now.AddDays(-30),
                        Status = "Enrolled",
                        IsDebarred = false
                    });
                    existingKeys.Add(key);
                }
            }

            if (toAdd.Count > 0)
            {
                db.Enrollments.AddRange(toAdd);
                await db.SaveChangesAsync();
            }

            return await db.Enrollments.ToListAsync();
        }

        // ---------------- Grades ----------------

        private static async Task SeedGradesAsync(ApplicationDbContext db, List<Enrollment> enrollments)
        {
            var existingKeys = (await db.Grades
                    .Select(g => new { g.StudentId, g.CourseId })
                    .ToListAsync())
                .Select(g => (g.StudentId, g.CourseId))
                .ToHashSet();

            var random = new Random(42); // fixed seed so results are reproducible across runs
            var toAdd = new List<Grade>();

            foreach (var e in enrollments)
            {
                var key = (e.StudentId, e.CourseId);
                if (existingKeys.Contains(key)) continue;

                toAdd.Add(new Grade
                {
                    StudentId = e.StudentId,
                    CourseId = e.CourseId,
                    MidtermScore = random.Next(12, 31), // out of 30
                    MidtermMax = 30,
                    QuizScore = random.Next(8, 21),     // out of 20
                    QuizMax = 20,
                    FinalScore = random.Next(25, 51),   // out of 50
                    FinalMax = 50,
                    CreatedAt = DateTime.Now.AddDays(-3)
                });
                existingKeys.Add(key);
            }

            if (toAdd.Count > 0)
            {
                db.Grades.AddRange(toAdd);
                await db.SaveChangesAsync();
            }
        }

        // ---------------- Attendance ----------------

        private static async Task SeedAttendanceAsync(ApplicationDbContext db, List<Enrollment> enrollments)
        {
            var existingKeys = (await db.Attendances
                    .Select(a => new { a.StudentId, a.CourseId, a.SessionDate })
                    .ToListAsync())
                .Select(a => (a.StudentId, a.CourseId, a.SessionDate))
                .ToHashSet();

            var random = new Random(7); // fixed seed so results are reproducible across runs
            var toAdd = new List<Attendance>();

            // 5 weekly sessions per enrolled course, going back from three weeks ago.
            var sessionDates = Enumerable.Range(0, 5)
                .Select(i => DateTime.Today.AddDays(-21 - (i * 7)))
                .ToList();

            foreach (var e in enrollments)
            {
                foreach (var sessionDate in sessionDates)
                {
                    var key = (e.StudentId, e.CourseId, sessionDate);
                    if (existingKeys.Contains(key)) continue;

                    toAdd.Add(new Attendance
                    {
                        StudentId = e.StudentId,
                        CourseId = e.CourseId,
                        SessionDate = sessionDate,
                        IsPresent = random.NextDouble() > 0.15 // ~85% attendance rate
                    });
                    existingKeys.Add(key);
                }
            }

            if (toAdd.Count > 0)
            {
                db.Attendances.AddRange(toAdd);
                await db.SaveChangesAsync();
            }
        }

        private static async Task<IdentityUser> GetOrCreateUserAsync(
            UserManager<IdentityUser> userManager, string email, string password, string role)
        {
            var existing = await userManager.FindByEmailAsync(email);
            if (existing != null) return existing;

            var user = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true };
            var result = await userManager.CreateAsync(user, password);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                throw new InvalidOperationException($"Failed to create seed user {email}: {errors}");
            }

            await userManager.AddToRoleAsync(user, role);
            return user;
        }
    }
}