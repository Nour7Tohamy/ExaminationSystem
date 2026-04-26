namespace ExaminationSystem.DTOs.StudentExamDTOs
{
    public class SubmitAnswerDto
    {
        [Required]
        public int StudentExamId { get; set; }

        [Required]
        public int QuestionId { get; set; }

        [Required]
        public int ChoiceId { get; set; }
    }
}