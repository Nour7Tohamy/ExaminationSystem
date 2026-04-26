namespace ExaminationSystem.DTOs.EnrollmentDTOs
{
    public class StudentCourseDto
    {
        public int CourseId { get; set; }
        public string CourseName { get; set; }
        public string CourseCode { get; set; }
        public string InstructorName { get; set; }
        public DateTime EnrollmentDate { get; set; }
    }
}