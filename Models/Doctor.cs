using System.ComponentModel.DataAnnotations;

namespace UniversityManagementSystem.Models
{
    public class Doctor
    {
        public int Id { get; set; }

        [Required, StringLength(50)]
        public string FullName { get; set; }

        [Required, EmailAddress]

        public string Email { get; set; }

        [Required]
        public int DepartmentId { get; set; }

        public Department? Department { get; set; }

        public string? IdentityUserId { get; set; }
        public ICollection<Course> Courses { get; set; } = new List<Course>();
    }
}
