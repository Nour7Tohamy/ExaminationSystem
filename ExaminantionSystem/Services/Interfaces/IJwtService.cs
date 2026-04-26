namespace ExaminationSystem.Services.Interfaces
{
    public interface IJwtService
    {
        string GenerateToken(ApplicationUser user, string role, int profileId);
    }
}
