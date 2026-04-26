namespace ExaminationSystem.DTOs.AuthDTOs
{
    public class RegisterInstructorDto
    {
        [Required(ErrorMessage = "Name is required")]
        [MaxLength(100)]
        public string Name { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password is required")]
        [MinLength(6)]
        public string Password { get; set; }

        [MaxLength(100)]
        public string? Specialization { get; set; }
    }
}