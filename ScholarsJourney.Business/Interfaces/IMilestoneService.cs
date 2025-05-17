public class MilestoneServiceResponse
{
    public bool Success { get; set; }
    public string? Message { get; set; }
    public int? MilestoneID { get; set; } = null;
    public string? ImagePath { get; set; } = null;
}

public interface IMilestoneService
{
    Task<MilestoneServiceResponse> CreateMilestoneAsync(string name, int time);
    Task<MilestoneDTO?> GetMilestoneAsync(int milestoneID);
    Task<MilestoneServiceResponse> GetMilestoneImagePathAsync(int milestoneID);
    Task<int> GetMilestoneTimeAsync(int milestoneID);
    Task<MilestoneServiceResponse> DeleteMilestoneAsync(int milestoneID);
    Task<List<MilestoneDTO>> GetAllMilestonesAsync();
}
