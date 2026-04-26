namespace ExaminationSystem.DTOs.QuestionDTOs
{
    public class CreateQuestionDto
    {
        [Required(ErrorMessage = "Question text is required")]
        [MaxLength(1000)]
        public string QuestionText { get; set; }

        [Required]
        [Range(1, 3, ErrorMessage = "Level must be 1 (Simple), 2 (Medium), or 3 (Hard)")]
        public int Level { get; set; } // 1=Simple, 2=Medium, 3=Hard

        [Required, MinLength(2, ErrorMessage = "At least 2 choices are required")]
        public List<CreateChoiceDto> Choices { get; set; } = new();
    }
}