public interface IUserRepository
{
    Task<ApplicationUser?> GetByEmail(string email);
    Task<bool> IsEmailExists(string email);
    Task UpdatePassword(int userId, string newPasswordHash);
    IQueryable<ApplicationUser> GetAllUsers();
}
