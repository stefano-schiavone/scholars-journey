// Here I'm using the "Repository Pattern". It connects to the database ("context" in Entity Framework) and the repository only runs queries. Nothing else.
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace ScholarsJourney.Data;

public class UserRepository : IUserRepository
{
    private readonly ApplicationDbContext _context;

    public UserRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<User?> GetUserAsync(int userId)
    {
        try
        {
            return await _context
                .User.Include(u => u.Subjects)
                .FirstOrDefaultAsync(u => u.UserID == userId);
        }
        // Catch general Sql exceptions (errors during connections, ...)
        catch (SqlException ex)
        {
            throw new InvalidOperationException($"Database is unavailable: {ex.Message}");
        }
    }

    public async Task<User?> GetUserAsync(string email)
    {
        try
        {
            return await _context.User.FirstOrDefaultAsync(u => u.Email == email);
        }
        // Catch general Sql exceptions (errors during connections, ...)
        catch (SqlException ex)
        {
            throw new InvalidOperationException($"Database is unavailable: {ex.Message}");
        }
    }

    public async Task<List<User>> GetAllUsersAsync()
    {
        return await _context.User.ToListAsync() ?? new List<User>();
    }

    public async Task<int> AddUserAsync(User newUser)
    {
        try
        {
            await _context.User.AddAsync(newUser);
            await _context.SaveChangesAsync();
            return newUser.UserID;
        }
        // Catch the scenario where the email is a duplicate
        catch (DbUpdateException ex)
            when (ex.InnerException is SqlException sqlEx && sqlEx.Number == 2627)
        {
            throw new InvalidDataException(
                "Tried to create a user with an email already in the system."
            ); // Let BLL handle it
        }
        // Catch an exception for CRUD operations on DB
        catch (DbUpdateException ex)
        {
            throw new DbUpdateException($"An error occurred while saving the user: {ex}");
        }
        // Catch general Sql exceptions (errors during connections, ...)
        catch (SqlException ex)
        {
            throw new InvalidOperationException($"Database is unavailable: {ex.Message}");
        }
    }

    public async Task<List<Subject>> GetAllSubjectsFromUserAsync(string email)
    {
        /* Equivalent to: */
        /* SELECT * */
        /* FROM User AS u */
        /* LEFT JOIN Subject AS s ON u.UserID = s.UserID */
        /* WHERE u.Email = @email */
        try
        {
            var user = await _context
                .User.Include(u => u.Subjects)
                .FirstOrDefaultAsync(u => u.Email == email);

            return user?.Subjects.ToList()
                ?? throw new InvalidDataException("The user doesn't exist");
        }
        // Catch general Sql exceptions (errors during connections, ...)
        catch (SqlException ex)
        {
            throw new InvalidOperationException($"Database is unavailable: {ex.Message}");
        }
    }

    public async Task<List<Subject>> GetAllSubjectsFromUserAsync(int userID)
    {
        /* Equivalent to: */
        /* SELECT * */
        /* FROM Users AS u */
        /* LEFT JOIN Subjects AS s ON u.UserID = s.UserID */
        /* WHERE u.UserID = @userID */
        try
        {
            var user = await _context
                .User.Include(u => u.Subjects)
                .FirstOrDefaultAsync(u => u.UserID == userID);

            return user?.Subjects.ToList()
                ?? throw new InvalidDataException("The user doesn't exist");
        }
        // Catch general Sql exceptions (errors during connections, ...)
        catch (SqlException ex)
        {
            throw new InvalidOperationException($"Database is unavailable: {ex.Message}");
        }
    }

    public async Task UpdateUserAsync(User user)
    {
        try
        {
            _context.User.Update(user);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            throw new DbUpdateException($"An error occurred while saving the user: {ex}");
        }
        // Catch general Sql exceptions (errors during connections, ...)
        catch (SqlException ex)
        {
            throw new InvalidOperationException($"Database is unavailable: {ex.Message}");
        }
    }

    public async Task DeleteUserAsync(int userID)
    {
        try
        {
            var user = await _context.User.FindAsync(userID);
            if (user != null)
            {
                _context.User.Remove(user);
                await _context.SaveChangesAsync();
            }
        }
        catch (DbUpdateException ex)
        {
            throw new DbUpdateException($"An error occurred while saving the subject: {ex}");
        }
        // Catch general Sql exceptions (errors during connections, ...)
        catch (SqlException ex)
        {
            throw new InvalidOperationException($"Database is unavailable: {ex.Message}");
        }
    }

    public async Task<List<User>> GetUsersRegisteredAfterAsync(DateTime fromTime)
    {
        try
        {
            return await _context.User.Where(u => u.RegistrationDate >= fromTime).ToListAsync();
        }
        catch (SqlException ex)
        {
            throw new InvalidOperationException($"Database is unavailable: {ex.Message}");
        }
    }
}
