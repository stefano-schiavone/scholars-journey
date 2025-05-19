// Here I'm using the "Repository Pattern". It connects to the database ("context" in Entity Framework) and the repository only runs queries. Nothing else.

using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace ScholarsJourney.Data;

public class SubjectRepository : ISubjectRepository
{
    private readonly ApplicationDbContext _context;

    public SubjectRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<int> CreateSubjectAsync(Subject newSubject)
    {
        try
        {
            await _context.Subject.AddAsync(newSubject);
            await _context.SaveChangesAsync();
            return newSubject.SubjectID;
        }
        // Catch an exception for CRUD operations on DB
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

    public async Task<Subject?> GetSubjectAsync(int subjectID)
    {
        try
        {
            return await _context
                .Subject.Include(s => s.Milestone)
                .Include(s => s.User)
                .Include(s => s.Sessions)
                .FirstOrDefaultAsync(s => s.SubjectID == subjectID);
        }
        // Catch general Sql exceptions (errors during connections, ...)
        catch (SqlException ex)
        {
            throw new InvalidOperationException($"Database is unavailable: {ex.Message}");
        }
    }

    public async Task DeleteSubjectAsync(int subjectID)
    {
        try
        {
            var subject = await _context.Subject.FindAsync(subjectID);
            if (subject != null)
            {
                _context.Subject.Remove(subject);
                await _context.SaveChangesAsync();
            }
        }
        // Catch an exception for CRUD operations on DB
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

    public async Task<List<Session>> GetSubjectSessionsAsync(int subjectID)
    {
        // Equivalent SQL Query
        /* SELECT s.* */
        /* FROM Sessions s */
        /* JOIN Subjects sub ON s.SubjectID = sub.SubjectID */
        /* WHERE sub.SubjectID = @subjectID; */
        try
        {
            return await _context
                .Subject.Where(s => s.SubjectID == subjectID)
                .SelectMany(s => s.Sessions)
                .ToListAsync();
        }
        catch (SqlException ex)
        {
            throw new InvalidOperationException($"Database is unavailable: {ex.Message}");
        }
    }

    public async Task UpdateSubjectAsync(Subject subject)
    {
        try
        {
            _context.Subject.Update(subject);
            await _context.SaveChangesAsync();
        }
        // Catch an exception for CRUD operations on DB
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

    public async Task<List<Subject>> GetAllSubjectsWithMilestonesAsync()
    {
        try
        {
            return await _context.Subject.Include(s => s.Milestone).ToListAsync();
        }
        catch (SqlException ex)
        {
            throw new InvalidOperationException($"Database is unavailable: {ex.Message}");
        }
    }

    public async Task<List<Subject>> GetSubjectsCreatedAfterAsync(DateTime fromTime)
    {
        try
        {
            return await _context.Subject.Where(u => u.CreationDate >= fromTime).ToListAsync();
        }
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
}
