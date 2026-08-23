using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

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

        
        public decimal MidtermScore { get; set; }
        public decimal MidtermMax { get; set; }

        
        public decimal QuizScore { get; set; }
        public decimal QuizMax { get; set; } 

        
        public decimal FinalScore { get; set; }
        public decimal FinalMax { get; set; } 

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [NotMapped]
        public decimal TotalScore => MidtermScore + QuizScore + FinalScore;
    }
}