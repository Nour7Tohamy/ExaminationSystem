namespace ExaminationSystem.DTOs.CourseDTOs
{
    public class CourseDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string CourseCode { get; set; }
        public string? Description { get; set; }
        public int CreditHours { get; set; }
        public string InstructorName { get; set; }
    }
}
