using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using UniversityManagementSystem.Models;

namespace UniversityManagementSystem.Data
{
    public class ApplicationDbContext : IdentityDbContext<IdentityUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Department> Departments { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }
        public DbSet<Attendance> Attendances { get; set; }
        public DbSet<Grade> Grades { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);


            builder.Entity<Enrollment>()
                .HasIndex(e => new { e.StudentId, e.CourseId, e.AcademicTerm })
                .IsUnique();


            builder.Entity<Attendance>()
                .HasIndex(a => new { a.StudentId, a.CourseId, a.SessionDate })
                .IsUnique();


            builder.Entity<Course>()
                .HasOne(c => c.Doctor)
                .WithMany(d => d.Courses)
                .OnDelete(DeleteBehavior.SetNull);

            builder.Entity<Doctor>()
               .HasOne(d => d.Department)
               .WithMany(dep => dep.Doctors)
               .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Enrollment>()
             .HasOne(e => e.Student)
             .WithMany(s => s.Enrollments)
             .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Enrollment>()
                .HasOne(e => e.Course)
                .WithMany(c => c.Enrollments)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Grade>()
                .HasOne(g => g.Student)
                .WithMany()
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Grade>()
                .HasOne(g => g.Course)
                .WithMany()
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Attendance>()
              .HasOne(a => a.Student)
              .WithMany()
              .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Attendance>()
                .HasOne(a => a.Course)
                .WithMany()
                .OnDelete(DeleteBehavior.Restrict);

        }
    }
}