public class UserRepository : IUserRepository
{
    private readonly ApplicationDbContext _db;

    public UserRepository(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<ApplicationUser?> GetByEmail(string email)
        => await _db.Users.FirstOrDefaultAsync(u => u.Email == email && !u.IsDeleted);

    public async Task<bool> IsEmailExists(string email)
        => await _db.Users.AnyAsync(u => u.Email == email && !u.IsDeleted);

    public async Task UpdatePassword(int userId, string newPasswordHash)
    {
        var user = await _db.Users.FindAsync(userId);
        if (user != null)
        {
            user.PasswordHash = newPasswordHash;
            _db.Users.Update(user);
        }
    }

    public IQueryable<ApplicationUser> GetAllUsers()
        => _db.Users.Where(u => !u.IsDeleted);
}
