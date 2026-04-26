namespace ExaminationSystem.DTOs.StudentDTOs
{
    public class StudentProfileDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public int TotalEnrollments { get; set; }
        public int TotalExamsTaken { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}