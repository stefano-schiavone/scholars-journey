public interface IMilestoneRepository
{
    Task CreateMilestoneAsync(Milestone newMilestone);
    Task<Milestone?> GetMilestoneAsync(int milestoneID);
    Task<List<Milestone>> GetAllMilestonesAsync();
    Task DeleteMilestoneAsync(int milestoneID);
    Task UpdateMilestoneAsync(Milestone milestone);
}
