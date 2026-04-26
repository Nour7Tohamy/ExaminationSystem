namespace ExaminationSystem.Models.MainModels
{
    public class Question : BaseModel
    {
        [Required]
        public string QuestionText { get; set; }

        [Required]
        public QuestionLevel Level { get; set; }

        [Required]
        public int InstructorId { get; set; }
        public Instructor Instructor { get; set; }

        public ICollection<Choice> Choices { get; set; } = new List<Choice>();
        public ICollection<ExamQuestion> ExamQuestions { get; set; } = new List<ExamQuestion>();
    }
}
