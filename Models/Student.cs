using System.ComponentModel.DataAnnotations;

namespace UniversityManagementSystem.Models
{
  
    public class Student
    {
        public int Id { get; set; }

        [Required, StringLength(20)]
        public string StudentCode { get; set; }

        [Required, StringLength(50)]
        public string FullName { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        public string? Phone { get; set; }

        [Required]
        public int DepartmentId { get; set; }

        public Department? Department { get; set; }

        public string Status { get; set; } = "Active";

        public string? IdentityUserId { get; set; }

        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();



    }

   
}
