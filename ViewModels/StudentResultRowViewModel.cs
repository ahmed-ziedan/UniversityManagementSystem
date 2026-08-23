namespace UniversityManagementSystem.ViewModels
{
    public class StudentResultRowViewModel
    {
        public string CourseTitle { get; set; } 
        public decimal AttendancePercentage { get; set; }
        public bool IsDebarred { get; set; }

        public decimal MidtermScore { get; set; }
        public decimal QuizScore { get; set; }
        public decimal FinalScore { get; set; }
        public decimal TotalScore { get; set; }
          
        public string Result {  get; set; }
    }
}