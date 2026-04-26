namespace ExaminationSystem.DTOs.ExamDTOs
{
    public class AutoExamConfigDto
    {
        [Required(ErrorMessage = "Exam name is required")]
        [MaxLength(200)]
        public string Name { get; set; }

        [Required(ErrorMessage = "Exam type is required")]
        [Range(1, 2, ErrorMessage = "ExamType must be 1 (Quiz) or 2 (Final)")]
        public int ExamType { get; set; }

        [Required]
        [Range(3, 100, ErrorMessage = "Total questions must be between 3 and 100")]
        public int TotalQuestions { get; set; }

        // توزيع الأسئلة حسب المستوى
        [Range(0, 100, ErrorMessage = "Simple questions percentage must be between 0 and 100")]
        public int SimpleQuestionsPercentage { get; set; } = 40; // 40%

        [Range(0, 100, ErrorMessage = "Medium questions percentage must be between 0 and 100")]
        public int MediumQuestionsPercentage { get; set; } = 40; // 40%

        [Range(0, 100, ErrorMessage = "Hard questions percentage must be between 0 and 100")]
        public int HardQuestionsPercentage { get; set; } = 20; // 20%

        [Required]
        [Range(1, 1000, ErrorMessage = "Max score must be between 1 and 1000")]
        public int MaxScore { get; set; }

        [Required]
        [Range(5, 300, ErrorMessage = "Duration must be between 5 and 300 minutes")]
        public int DurationInMinutes { get; set; }

        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        [Required]
        public int CourseId { get; set; }
    }
}