namespace ExaminationSystem.DTOs.ExamDTOs
{
    public class UpdateExamDto
    {
        [Required]
        public int Id { get; set; }

        [Required(ErrorMessage = "Exam name is required")]
        [MaxLength(200)]
        public string Name { get; set; }

        [Required]
        [Range(1, 100, ErrorMessage = "Number of questions must be between 1 and 100")]
        public int NumberOfQuestions { get; set; }

        [Required]
        [Range(1, 1000, ErrorMessage = "Max score must be between 1 and 1000")]
        public int MaxScore { get; set; }

        [Required]
        [Range(5, 300, ErrorMessage = "Duration must be between 5 and 300 minutes")]
        public int DurationInMinutes { get; set; }

        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}