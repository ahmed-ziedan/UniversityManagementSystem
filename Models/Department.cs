using System.ComponentModel.DataAnnotations;

namespace UniversityManagementSystem.Models
{
    public class Department
    {
        public int id {  get; set; }

        [Required, StringLength(50)]
        public string name { get; set; }

        [StringLength(100)]
        public string? description { get; set; }
        public bool isActive { get; set; }

        public ICollection<Student> Students { get; set; } = new List<Student>();
        public ICollection<Doctor> Doctors { get; set; } = new List<Doctor>();
        public ICollection<Course> Courses { get; set; } = new List<Course>();

    }
}
