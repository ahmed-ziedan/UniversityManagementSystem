namespace UniversityManagementSystem.ViewModels
{
    public class StudentGradeRowViewModel
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; }
        public string StudentCode { get; set; } 

        public decimal MidtermScore { get; set; }
        public decimal QuizScore { get; set; }
        public decimal FinalScore { get; set; }
    }
}

