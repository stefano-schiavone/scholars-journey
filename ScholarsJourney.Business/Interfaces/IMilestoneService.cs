public interface IMilestoneService
{
    Task CreateMilestoneAsync(string name, TimeSpan time);
    Task<Milestone> GetMilestoneAsync(int milestoneID);
    Task DeleteMilestoneAsync(int milestoneID);
}
