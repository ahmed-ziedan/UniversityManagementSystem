namespace UniversityManagementSystem.ViewModels
{
    public class HomeDashboardViewModel
    {
        public AdminDashboardViewModel? Admin { get; set; }
        public DoctorDashboardViewModel? Doctor { get; set; }
        public StudentDashboardViewModel? Student { get; set; }
    }

    public class AdminDashboardViewModel
    {
        public int TotalStudents { get; set; }
        public int TotalDoctors { get; set; }
        public int TotalCourses { get; set; }
        public int TotalDepartments { get; set; }
        public int DebarredStudentsCount { get; set; }
    }

    public class DoctorDashboardViewModel
    {
        public string DoctorName { get; set; } = string.Empty;
        public List<DoctorCourseSummaryViewModel> Courses { get; set; } = new();
    }

    public class DoctorCourseSummaryViewModel
    {
        public int CourseId { get; set; }
        public string CourseTitle { get; set; } = string.Empty;
        public int EnrolledStudentsCount { get; set; }
    }

    public class StudentDashboardViewModel
    {
        public string StudentName { get; set; } = string.Empty;
        public List<StudentCourseSummaryViewModel> Courses { get; set; } = new();
    }

    public class StudentCourseSummaryViewModel
    {
        public string CourseTitle { get; set; } = string.Empty;
        public decimal AttendancePercentage { get; set; }
        public bool IsDebarred { get; set; }
    }
}