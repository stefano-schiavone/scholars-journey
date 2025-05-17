public interface ISubjectMilestoneService
{
    Task<Milestone?> GetMilestoneObjectAsync(int milestoneId);
}
