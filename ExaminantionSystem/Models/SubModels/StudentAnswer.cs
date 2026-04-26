namespace ExaminationSystem.Models.SubModels
{
    public class StudentAnswer : BaseModel
    {
        [Required]
        public int StudentExamId { get; set; }
        public StudentExam StudentExam { get; set; }

        [Required]
        public int QuestionId { get; set; }
        public Question Question { get; set; }

        [Required]  
        public int ChoiceId { get; set; }
        public Choice Choice { get; set; }

        public bool IsCorrect { get; set; }
        public int MarksObtained { get; set; }

        public DateTime AnsweredAt { get; set; } = DateTime.Now;
    }
}
