using ExaminationSystem.DTOs.AuthDTOs;

namespace ExaminationSystem.Services.Auth
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _db;
        private readonly IJwtService _jwtService;

        public AuthService(UserManager<ApplicationUser> userManager, ApplicationDbContext db, IJwtService jwtService)
        {
            _userManager = userManager;
            _db = db;
            _jwtService = jwtService;
        }

        public async Task<AuthResponseDto> RegisterInstructor(RegisterInstructorDto dto)
        {
            if (await _userManager.FindByEmailAsync(dto.Email) != null)
                throw new InvalidOperationException("Email is already registered.");

            var user = new ApplicationUser
            {
                UserName = dto.Email,
                Email = dto.Email
            };

            var result = await _userManager.CreateAsync(user, dto.Password);
            if (!result.Succeeded)
                throw new InvalidOperationException(string.Join(", ", result.Errors.Select(e => e.Description)));

            await _userManager.AddToRoleAsync(user, "Instructor");

            var instructor = new Instructor
            {
                Name = dto.Name,
                UserId = user.Id,
                Specialization = dto.Specialization ?? "General"
            };

            _db.Instructors.Add(instructor);
            await _db.SaveChangesAsync();

            var token = _jwtService.GenerateToken(user, "Instructor", instructor.Id);
            var expireMinutes = 1440;

            return new AuthResponseDto
            {
                Token = token,
                Email = user.Email!,
                Name = instructor.Name!,
                Role = "Instructor",
                ProfileId = instructor.Id,
                ExpiresAt = DateTime.UtcNow.AddMinutes(expireMinutes)
            };
        }

        public async Task<AuthResponseDto> RegisterStudent(RegisterStudentDto dto)
        {
            if (await _userManager.FindByEmailAsync(dto.Email) != null)
                throw new InvalidOperationException("Email is already registered.");

            var user = new ApplicationUser
            {
                UserName = dto.Email,
                Email = dto.Email
            };

            var result = await _userManager.CreateAsync(user, dto.Password);
            if (!result.Succeeded)
                throw new InvalidOperationException(string.Join(", ", result.Errors.Select(e => e.Description)));

            await _userManager.AddToRoleAsync(user, "Student");

            var student = new Student
            {
                Name = dto.Name,
                UserId = user.Id,
                DateOfBirth = dto.DateOfBirth
            };

            _db.Students.Add(student);
            await _db.SaveChangesAsync();

            var token = _jwtService.GenerateToken(user, "Student", student.Id);
            var expireMinutes = 1440;

            return new AuthResponseDto
            {
                Token = token,
                Email = user.Email!,
                Name = student.Name!,
                Role = "Student",
                ProfileId = student.Id,
                ExpiresAt = DateTime.UtcNow.AddMinutes(expireMinutes)
            };
        }

        public async Task<AuthResponseDto> Login(LoginDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null || user.IsDeleted)
                throw new UnauthorizedAccessException("Invalid email or password.");

            var isValid = await _userManager.CheckPasswordAsync(user, dto.Password);
            if (!isValid)
                throw new UnauthorizedAccessException("Invalid email or password.");

            var roles = await _userManager.GetRolesAsync(user);
            var role = roles.FirstOrDefault() ?? "Student";

            int profileId = 0;
            string name = "";

            if (role == "Instructor")
            {
                var instructor = await _db.Instructors.FirstOrDefaultAsync(i => i.UserId == user.Id);
                profileId = instructor?.Id ?? 0;
                name = instructor?.Name ?? "";
            }
            else
            {
                var student = await _db.Students.FirstOrDefaultAsync(s => s.UserId == user.Id);
                profileId = student?.Id ?? 0;
                name = student?.Name ?? "";
            }

            var token = _jwtService.GenerateToken(user, role, profileId);
            var expireMinutes = 1440;

            return new AuthResponseDto
            {
                Token = token,
                Email = user.Email!,
                Name = name,
                Role = role,
                ProfileId = profileId,
                ExpiresAt = DateTime.UtcNow.AddMinutes(expireMinutes)
            };
        }
    }
}