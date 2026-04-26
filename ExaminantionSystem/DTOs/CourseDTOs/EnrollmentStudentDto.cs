namespace ExaminationSystem.DTOs.Course
{
    public class EnrollmentStudentDto
    {
        [Required]
        public int StudentId { get; set; }

        [Required]
        public int CourseId { get; set; }
    }
}