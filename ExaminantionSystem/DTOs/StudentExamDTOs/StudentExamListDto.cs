namespace ExaminationSystem.DTOs.StudentExamDTOs
{
    public class StudentExamListDto
    {
        public int StudentExamId { get; set; }
        public int ExamId { get; set; }
        public string ExamName { get; set; }
        public string ExamType { get; set; }
        public string CourseName { get; set; }
        public bool IsSubmitted { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime? EndTime { get; set; }
    }
}