public class SubjectLookupService : IAccoladeSubjectService
{
    private readonly ISubjectRepository _subjectRepository;

    public SubjectLookupService(ISubjectRepository subjectRepository)
    {
        _subjectRepository = subjectRepository;
    }

    public async Task<Subject?> GetSubjectObjectAsync(int subjectID)
    {
        return await _subjectRepository.GetSubjectAsync(subjectID);
    }
}
