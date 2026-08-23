

using System.ComponentModel.DataAnnotations;

namespace UniversityManagementSystem.Models
{
    public class Course
    {

        public int Id {  get; set; }

        [Required, StringLength(10)]
        public string CourseId { get; set; }

        [Required, StringLength(50)]
        public string Title { get; set; }

        [Range(1,6)]
        public int CreditHours { get; set; }

        [Required]
        public int DepartmentId { get; set; }

        public Department? department { get; set; }

        public int? DoctorId { get; set; }

        public Doctor? Doctor { get; set; }

        [Range(0,100)]
        public decimal PassMark { get; set; } = 60;

        [Range(0, 100)]
        public decimal MinAttendancePrecentage  { get; set; }

        public int? MaxStudent { get; set; }

        public bool IsActive { get; set; } = true;

        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();




    }
}





