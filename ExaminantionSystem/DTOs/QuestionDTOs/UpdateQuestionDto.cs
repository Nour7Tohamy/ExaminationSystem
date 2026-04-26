namespace ExaminationSystem.DTOs.QuestionDTOs
{
    public class UpdateQuestionDto
    {
        [Required]
        public int Id { get; set; }

        [Required(ErrorMessage = "Question text is required")]
        [MaxLength(1000)]
        public string QuestionText { get; set; }

        [Required]
        [Range(1, 3, ErrorMessage = "Level must be 1 (Simple), 2 (Medium), or 3 (Hard)")]
        public int Level { get; set; }
    }
}