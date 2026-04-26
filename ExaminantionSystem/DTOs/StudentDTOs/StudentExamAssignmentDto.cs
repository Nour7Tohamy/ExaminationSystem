namespace ExaminationSystem.DTOs.StudentDTOs
{
    public class StudentExamAssignmentDto
    {
        [Required]
        public int StudentId { get; set; }

        [Required]
        public int ExamId { get; set; }

        [Required]
        public int EnrollmentId { get; set; }
    }
}