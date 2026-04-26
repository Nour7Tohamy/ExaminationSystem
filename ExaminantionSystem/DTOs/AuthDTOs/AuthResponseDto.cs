namespace ExaminationSystem.DTOs.AuthDTOs
{
    public class AuthResponseDto
    {
        public string Token { get; set; }
        public string Email { get; set; }
        public string Name { get; set; }
        public string Role { get; set; }
        public int ProfileId { get; set; } // InstructorId or StudentId
        public DateTime ExpiresAt { get; set; }
    }
}