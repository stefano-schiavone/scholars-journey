namespace ScholarsJourney.Business;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

public class MilestoneService : IMilestoneService
{
    private readonly IMilestoneRepository _milestoneRepository;
    private readonly ILogger<MilestoneService> _logger;

    public MilestoneService(
        IMilestoneRepository milestoneRepository,
        ILogger<MilestoneService> logger
    )
    {
        this._milestoneRepository = milestoneRepository;
        this._logger = logger;
    }

    public async Task CreateMilestoneAsync(string name, TimeSpan time) { }

    public async Task<Milestone?> GetMilestoneAsync(int milestoneID)
    {
        try
        {
            return await _milestoneRepository.GetMilestoneAsync(milestoneID);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogError(ex, $"Error while fetching the milestone {milestoneID}: {ex.Message}");
            // TODO: Return a user-friendly message to the front-end
            return null;
        }
    }

    public async Task DeleteMilestoneAsync(int milestoneID)
    {
        try
        {
            await _milestoneRepository.DeleteMilestoneAsync(milestoneID);
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, $"Error while deleting milestone {milestoneID}: {ex.Message}");
            // TODO: Return a user-friendly message to the front-end
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogError(ex, $"Error while deleting milestone {milestoneID}: {ex.Message}");
            // TODO: Return a user-friendly message to the front-end
        }
    }
}
