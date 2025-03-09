// Here I'm using the "Repository Pattern". It connects to the database ("context" in Entity Framework) and the repository only runs queries. Nothing else.
using Microsoft.EntityFrameworkCore;

namespace ScholarsJourney.Data;

public class UserRepository : IUserRepository
{
    private readonly ApplicationDbContext _context;

    public UserRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    // TODO: Implement
    public async Task<IEnumerable<User>> GetAllUsersAsync()
    {
        return await _context.User.ToListAsync();
    }

    public async Task AddUserAsync(User user)
    {
        // Check if another user with this email already exists
        if (_context.User.Any(u => u.Email == user.Email))
        {
            throw new InvalidOperationException("A user with this email already exists.");
        }

        try
        {
            await _context.User.AddAsync(user);
            await _context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            throw new Exception("An error occurred while saving the user.", ex);
        }
    }

    // TODO: Implement
    public async Task<User?> GetUserByIdAsync(int userID)
    {
        return await _context.User.FindAsync(userID);
    }

    public async Task<User?> GetUserByEmailAsync(string email)
    {
        return await _context.User
            .FirstOrDefaultAsync(u => u.Email == email);
    }

    // TODO: Implement
    public async Task DeleteUserAsync(int userID)
    {
        var user = await _context.User.FindAsync(userID);
        if (user != null)
        {
            _context.User.Remove(user);
            await _context.SaveChangesAsync();
        }
    }

    public async Task UpdateUserAsync(User user)
    {
        _context.User.Update(user);
        await _context.SaveChangesAsync();
    }
}
