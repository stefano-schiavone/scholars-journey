public interface ISessionSubjectService
{
    Task<Subject?> GetSubjectObjectAsync(int subjectID);
}
