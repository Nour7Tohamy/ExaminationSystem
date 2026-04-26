namespace ExaminationSystem.Models.SubModels
{
    public class ExamQuestion : BaseModel
    {
        public int QuestionOrder { get; set; }

        [Required]
        public int ExamId { get; set; }
        public Exam Exam { get; set; }

        [Required]
        public int QuestionId { get; set; }
        public Question Question { get; set; }
    }
}
