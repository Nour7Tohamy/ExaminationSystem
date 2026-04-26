namespace ExaminationSystem.DTOs.QuestionDTOs
{
    public class AssignQuestionToExamDto
    {
        [Required]
        public int QuestionId { get; set; }

        [Required]
        public int ExamId { get; set; }
    }
}