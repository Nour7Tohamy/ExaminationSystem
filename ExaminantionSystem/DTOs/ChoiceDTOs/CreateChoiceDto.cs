namespace ExaminationSystem.DTOs.ChoiceDTOs
{
    public class CreateChoiceDto
    {
        [Required(ErrorMessage = "Choice text is required")]
        [MaxLength(500)]
        public string ChoiceText { get; set; }

        public bool IsCorrect { get; set; } = false;

        [Required]
        public int QuestionId { get; set; }
    }
}