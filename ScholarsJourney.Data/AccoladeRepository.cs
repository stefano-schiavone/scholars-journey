using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace ScholarsJourney.Data;

public class AccoladeRepository : IAccoladeRepository
{
    private readonly ApplicationDbContext _context;

    public AccoladeRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<int> CreateAccoladeAsync(Accolade newAccolade)
    {
        try
        {
            await _context.Accolade.AddAsync(newAccolade);
            await _context.SaveChangesAsync();
            return newAccolade.AccoladeID;
        }
        // Catch an exception for CRUD operations on DB
        catch (DbUpdateException ex)
        {
            throw new DbUpdateException($"An error occurred while saving the milestone: {ex}");
        }
        // Catch general Sql exceptions (errors during connections, ...)
        catch (SqlException ex)
        {
            throw new InvalidOperationException($"Database is unavailable: {ex.Message}");
        }
    }

    public async Task<Accolade?> GetAccoladeAsync(int accoladeID)
    {
        try
        {
            return await _context.Accolade.FindAsync(accoladeID);
        }
        // Catch general Sql exceptions (errors during connections, ...)
        catch (SqlException ex)
        {
            throw new InvalidOperationException($"Database is unavailable: {ex.Message}");
        }
    }

    // Equivalent to:
    // SELECT a.*
    // FROM Accolade a
    // JOIN [Subject] s ON a.SubjectID = s.ID
    // WHERE s.UserID = @userID
    public async Task<List<Accolade>> GetAllAccoladesForUserAsync(int userID)
    {
        try
        {
            return await _context.Accolade.Where(a => a.Subject.UserID == userID).ToListAsync()
                ?? new List<Accolade>();
        }
        // Catch general Sql exceptions (errors during connections, ...)
        catch (SqlException ex)
        {
            throw new InvalidOperationException($"Database is unavailable: {ex.Message}");
        }
    }
}
