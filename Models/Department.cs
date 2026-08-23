using System.ComponentModel.DataAnnotations;

namespace UniversityManagementSystem.Models
{
    public class Department
    {
        public int Id {  get; set; }

        [Required, StringLength(50)]
        public string Name { get; set; }

        [StringLength(100)]
        public string? Description { get; set; }
        public bool IsActive { get; set; }

        public ICollection<Student> Students { get; set; } = new List<Student>();
        public ICollection<Doctor> Doctors { get; set; } = new List<Doctor>();
        public ICollection<Course> Courses { get; set; } = new List<Course>();

    }
}
