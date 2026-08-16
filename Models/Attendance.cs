
    using System.ComponentModel.DataAnnotations;

    namespace UniversityManagementSystem.Models
    {
        public class Attendance
        {
            public int Id { get; set; }

            [Required]
            public int StudentId { get; set; }
            public Student Student { get; set; }

            [Required]
            public int CourseId { get; set; }
            public Course Course { get; set; }

            [Required]
            public DateTime SessionDate { get; set; }

            public bool IsPresent { get; set; }
        }
    }
