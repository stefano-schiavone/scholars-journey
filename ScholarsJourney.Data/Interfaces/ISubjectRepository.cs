public interface ISubjectRepository
{
    Task<int> CreateSubjectAsync(Subject newSubject);
    Task<Subject?> GetSubjectAsync(int subjectID);
    Task DeleteSubjectAsync(int subjectID);
    Task UpdateSubjectAsync(Subject subject);
    Task<List<Session>> GetSubjectSessionsAsync(int subjectID);
    Task<List<Subject>> GetAllSubjectsWithMilestonesAsync();
    Task<List<Subject>> GetSubjectsCreatedAfterAsync(DateTime fromTime);
}
