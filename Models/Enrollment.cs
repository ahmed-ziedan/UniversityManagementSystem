using System.ComponentModel.DataAnnotations;

namespace UniversityManagementSystem.Models
{
    public class Enrollment
    {
        public int Id { get; set; }

        [Required]
        public int StudentId { get; set; }
        public Student Student { get; set; }

        [Required]
        public int CourseId { get; set; }
        public Course Course { get; set; }

        [Required, StringLength(50)]
        public string AcademicTerm { get; set; }  

        public DateTime EnrollmentDate { get; set; } = DateTime.Now;

        public string Status { get; set; } = "Enrolled"; 

        public bool IsDebarred { get; set; } = false;
    }
}
