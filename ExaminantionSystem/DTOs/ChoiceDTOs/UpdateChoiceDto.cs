namespace ExaminationSystem.DTOs.ChoiceDTOs
{
    public class UpdateChoiceDto
    {
        [Required]
        public int Id { get; set; }

        [Required(ErrorMessage = "Choice text is required")]
        [MaxLength(500)]
        public string ChoiceText { get; set; }

        public bool IsCorrect { get; set; }
    }
}