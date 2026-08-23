namespace UniversityManagementSystem.ViewModels
{
    public class StudentAttendanceRowViewModel
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; }
        public string StudentCode { get; set; }
        public bool IsPresent { get; set; }
    }
}