public class SubjectServiceResponse
{
    public bool Success { get; set; }

    // This list will be:
    // 1. Filled with the subjects
    // 2. Empty list (by default) because no subjects
    // 3. Null because of DB error
    public List<SessionDTO> SessionList { get; set; } = new List<SessionDTO>();
    public string? Message { get; set; }
}

public interface ISubjectService
{
    Task CreateSubjectAsync(int subjectID, string title, int userID, int milestoneID);
    Task<SubjectDTO?> GetSubjectAsync(int subjectID);
    Task DeleteSubjectAsync(int subjectID);
    Task<SubjectServiceResponse> GetSubjectSessionsAsync(int subjectID);
}
