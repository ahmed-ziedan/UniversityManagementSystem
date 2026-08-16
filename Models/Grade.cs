using System.ComponentModel.DataAnnotations;

namespace UniversityManagementSystem.Models
{
    public class Grade
    {
        public int Id { get; set; }

        [Required]
        public int StudentId { get; set; }
        public Student Student { get; set; }

        [Required]
        public int CourseId { get; set; }
        public Course Course { get; set; }

        [Range(0, 100)]
        public decimal MidtermScore { get; set; }
        public decimal MidtermMax { get; set; }

        [Range(0, 100)]
        public decimal QuizScore { get; set; }
        public decimal QuizMax { get; set; } 

        [Range(0, 100)]
        public decimal FinalScore { get; set; }
        public decimal FinalMax { get; set; } 

        public DateTime CreatedAt { get; set; } = DateTime.Now;
 
        public decimal TotalScore => MidtermScore + QuizScore + FinalScore;
    }
}