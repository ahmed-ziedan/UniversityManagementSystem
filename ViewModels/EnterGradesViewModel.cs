namespace UniversityManagementSystem.ViewModels
{
    public class EnterGradesViewModel
    {
        public int CourseId { get; set; }
        public string CourseTitle { get; set; } 

        public decimal MidtermMax { get; set; }
        
        public decimal QuizMax { get; set; }

        public decimal FinalMax { get; set; }

        public List<StudentGradeRowViewModel> StudentRows { get; set; } = new();
    }
}