public interface ISubjectRepository
{
    Task CreateSubjectAsync(Subject newSubject);
    Task<Subject?> GetSubjectAsync(int subjectID);
    Task DeleteSubjectAsync(int subjectID);
    Task UpdateSubjectAsync(Subject subject);
    Task<List<Session>> GetSubjectSessionsAsync(int subjectID);
}
