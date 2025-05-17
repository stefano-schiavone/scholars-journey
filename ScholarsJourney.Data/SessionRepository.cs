using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace ScholarsJourney.Data;

public class SessionRepository : ISessionRepository
{
    private readonly ApplicationDbContext _context;

    public SessionRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<int> CreateSessionAsync(Session session)
    {
        try
        {
            await _context.Session.AddAsync(session);
            await _context.SaveChangesAsync();
            return session.SessionID;
        }
        catch (DbUpdateException ex)
        {
            throw new DbUpdateException($"An error occurred while saving the session: {ex}");
        }
        catch (SqlException ex)
        {
            throw new InvalidOperationException($"Database is unavailable: {ex.Message}");
        }
    }

    public async Task<List<Session>> GetSessionsBySubjectIdAsync(int subjectID)
    {
        try
        {
            return await _context.Session.Where(s => s.SubjectID == subjectID).ToListAsync();
        }
        catch (SqlException ex)
        {
            throw new InvalidOperationException($"Database is unavailable: {ex.Message}");
        }
    }

    public async Task<Session?> GetSessionAsync(int sessionID)
    {
        try
        {
            return await _context
                .Session.Include(s => s.Subject)
                .FirstOrDefaultAsync(s => s.SessionID == sessionID);
        }
        catch (SqlException ex)
        {
            throw new InvalidOperationException($"Database is unavailable: {ex.Message}");
        }
    }

    public async Task DeleteSessionAsync(int sessionID)
    {
        try
        {
            var session = await _context.Session.FindAsync(sessionID);
            if (session != null)
            {
                _context.Session.Remove(session);
                await _context.SaveChangesAsync();
            }
        }
        catch (DbUpdateException ex)
        {
            throw new DbUpdateException($"An error occurred while deleting the session: {ex}");
        }
        catch (SqlException ex)
        {
            throw new InvalidOperationException($"Database is unavailable: {ex.Message}");
        }
    }

    public async Task UpdateSessionAsync(Session session)
    {
        try
        {
            _context.Session.Update(session);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            throw new DbUpdateException($"An error occurred while updating the session: {ex}");
        }
        catch (SqlException ex)
        {
            throw new InvalidOperationException($"Database is unavailable: {ex.Message}");
        }
    }

    public async Task<List<Session>> GetSessionsCreatedAfterAsync(DateTime fromTime)
    {
        try
        {
            return await _context.Session.Where(u => u.CreationDate >= fromTime).ToListAsync();
        }
        catch (SqlException ex)
        {
            throw new InvalidOperationException($"Database is unavailable: {ex.Message}");
        }
    }
}
