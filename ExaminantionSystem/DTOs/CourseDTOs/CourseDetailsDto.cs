namespace ExaminationSystem.DTOs.Course
{
    public class CourseDetailsDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string CourseCode { get; set; }
        public string? Description { get; set; }
        public int CreditHours { get; set; }
        public string InstructorName { get; set; }
        public int TotalExams { get; set; }
        public int TotalStudents { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}