using ExaminationSystem.DTOs.AuthDTOs;

namespace ExaminationSystem.Services.Auth
{
    public interface IAuthService
    {
        Task<AuthResponseDto> RegisterInstructor(RegisterInstructorDto dto);
        Task<AuthResponseDto> RegisterStudent(RegisterStudentDto dto);
        Task<AuthResponseDto> Login(LoginDto dto);
    }
}