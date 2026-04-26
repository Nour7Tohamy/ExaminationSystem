namespace ExaminationSystem.DTOs.StudentExamDTOs
{
    public class StartExamResponseDto
    {
        public int StudentExamId { get; set; }
        public int ExamId { get; set; }
        public string ExamName { get; set; }
        public int DurationInMinutes { get; set; }
        public DateTime StartTime { get; set; }
        public List<ExamQuestionDto> Questions { get; set; } = new();
    }
}