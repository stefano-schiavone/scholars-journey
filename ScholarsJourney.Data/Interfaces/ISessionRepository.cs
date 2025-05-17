public interface ISessionRepository
{
    Task<int> CreateSessionAsync(Session session);
    Task<List<Session>> GetSessionsBySubjectIdAsync(int subjectID);
    Task<Session?> GetSessionAsync(int sessionID);
    Task DeleteSessionAsync(int sessionID);
    Task UpdateSessionAsync(Session session);
    Task<List<Session>> GetSessionsCreatedAfterAsync(DateTime fromTime);
}
