using Microsoft.EntityFrameworkCore;

namespace ScholarsJourney.Business;

public class SessionService : ISessionService
{
    private readonly ISessionRepository _sessionRepository;
    private readonly ISubjectRepository _subjectRepository;
    private readonly ISubjectService _subjectService;

    public SessionService(
        ISessionRepository sessionRepository,
        ISubjectRepository subjectRepository,
        ISubjectService subjectService
    )
    {
        _sessionRepository = sessionRepository;
        _subjectRepository = subjectRepository;
        _subjectService = subjectService;
    }

    public async Task<SessionServiceResponse> CreateSessionAsync(SessionDTO sessionDTO)
    {
        try
        {
            var subject = await _subjectRepository.GetSubjectAsync(sessionDTO.SubjectID);
            if (subject == null)
            {
                return new SessionServiceResponse
                {
                    Success = false,
                    Message = "Subject not found",
                };
            }

            var session = new Session
            {
                SubjectID = sessionDTO.SubjectID,
                TimeInSeconds = sessionDTO.TimeInSeconds,
                // Now I assign the sessionNumber
                SessionNumber = subject.Sessions.Count + 1,
                NumberOfBreaks = sessionDTO.NumberOfBreaks,
                Date = sessionDTO.Date,
                Description = sessionDTO.Description,
                Subject = subject,
            };

            await _sessionRepository.CreateSessionAsync(session);

            var milestoneID = subject.MilestoneID;
            return new SessionServiceResponse { Success = true };
        }
        catch (DbUpdateException ex)
        {
            throw new InvalidOperationException(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            throw new InvalidOperationException(ex.Message);
        }
    }
}
