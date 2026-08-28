namespace UniversityManagementSystem.ViewModels
{
    public class AvailableCourseViewModel
    {
        public int? EnrollmentId { get; set; }
        public int CourseId { get; set; }
        public string CourseCode { get; set; }
        public string Title { get; set; }
        public int CreditHours { get; set; }

        public string DoctorName { get; set; }

        public int EnrolledCount { get; set; }

        public int? MaxStudent { get; set; }

        public bool AlreadyEnrolled { get; set; }


    }
}
