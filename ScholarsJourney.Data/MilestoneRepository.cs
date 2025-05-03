// Here I'm using the "Repository Pattern". It connects to the database ("context" in Entity Framework) and the repository only runs queries. Nothing else.

using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace ScholarsJourney.Data;

public class MilestoneRepository : IMilestoneRepository
{
    private readonly ApplicationDbContext _context;

    public MilestoneRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<int> CreateMilestoneAsync(Milestone newMilestone)
    {
        try
        {
            await _context.Milestone.AddAsync(newMilestone);
            await _context.SaveChangesAsync();
            return newMilestone.MilestoneID;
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

    public async Task<Milestone?> GetMilestoneAsync(int milestoneID)
    {
        try
        {
            return await _context.Milestone.FindAsync(milestoneID);
        }
        // Catch general Sql exceptions (errors during connections, ...)
        catch (SqlException ex)
        {
            throw new InvalidOperationException($"Database is unavailable: {ex.Message}");
        }
    }

    public async Task<List<Milestone>> GetAllMilestonesAsync()
    {
        try
        {
            return await _context.Milestone.ToListAsync() ?? new List<Milestone>();
        }
        // Catch general Sql exceptions (errors during connections, ...)
        catch (SqlException ex)
        {
            throw new InvalidOperationException($"Database is unavailable: {ex.Message}");
        }
    }

    public async Task DeleteMilestoneAsync(int milestoneID)
    {
        try
        {
            var milestone = await _context.Milestone.FindAsync(milestoneID);
            if (milestone != null)
            {
                _context.Milestone.Remove(milestone);
                await _context.SaveChangesAsync();
            }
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

    public async Task UpdateMilestoneAsync(Milestone milestone)
    {
        try
        {
            _context.Milestone.Update(milestone);
            await _context.SaveChangesAsync();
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
}
