public class SubjectServiceResponse
{
    public bool Success { get; set; }

    public List<SessionDTO> SessionList { get; set; } = new List<SessionDTO>();
    public string? Message { get; set; }
    public int? SubjectID { get; set; }
}

public interface ISubjectService
{
    Task<SubjectServiceResponse> CreateSubjectAsync(string title, int userID, int milestoneID);
    Task<SubjectDTO?> GetSubjectAsync(int subjectID);
    Task<SubjectServiceResponse> DeleteSubjectAsync(int subjectID);
    Task<SubjectServiceResponse> GetSubjectSessionsAsync(int subjectID);
    Task<MilestoneUsageDTO> GetMostUsedMilestonesAsync();
    Task<List<int>> GetAmountOfNewSubjectsAsync();
}
