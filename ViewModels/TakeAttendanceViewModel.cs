using System.ComponentModel.DataAnnotations;

namespace UniversityManagementSystem.ViewModels
{
    public class TakeAttendanceViewModel
    {
        public int CourseId { get; set; }
        public string CourseTitle { get; set; }

        [Required, DataType(DataType.Date)]
        public DateTime SessionDate { get; set; } = DateTime.Today;

        public List<StudentAttendanceRowViewModel> StudentRows { get; set; } = new();
    }
}