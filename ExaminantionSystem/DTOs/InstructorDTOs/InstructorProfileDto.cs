namespace ExaminationSystem.DTOs.InstructorDTOs
{
    public class InstructorProfileDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Specialization { get; set; }
        public int TotalCourses { get; set; }
        public int TotalQuestions { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}