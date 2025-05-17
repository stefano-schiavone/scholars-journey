using Microsoft.EntityFrameworkCore;

namespace ScholarsJourney.Business;

public class SessionService : ISessionService
{
    private readonly ISessionRepository _sessionRepository;
    private readonly ISessionSubjectService _sessionSubjectService;

    public SessionService(
        ISessionRepository sessionRepository,
        ISessionSubjectService sessionSubjectService
    )
    {
        _sessionRepository = sessionRepository;
        _sessionSubjectService = sessionSubjectService;
    }

    public async Task<SessionServiceResponse> CreateSessionAsync(SessionDTO sessionDTO)
    {
        try
        {
            Subject? subject = await _sessionSubjectService.GetSubjectObjectAsync(
                sessionDTO.SubjectID
            );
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
                CreationDate = DateTime.UtcNow,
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

    public async Task<List<int>> GetAmountOfNewSessionsAsync()
    {
        try
        {
            var now = DateTime.UtcNow;

            // Get all new sessions from the past 72 hours
            var users = await _sessionRepository.GetSessionsCreatedAfterAsync(now.AddHours(-72));

            int last24h = users.Count(u => u.CreationDate >= now.AddHours(-24));
            int last48h = users.Count(u =>
                u.CreationDate >= now.AddHours(-48) && u.CreationDate < now.AddHours(-24)
            );
            int last72h = users.Count(u =>
                u.CreationDate >= now.AddHours(-72) && u.CreationDate < now.AddHours(-48)
            );

            return new List<int> { last24h, last48h, last72h };
        }
        catch (InvalidOperationException ex)
        {
            throw new InvalidOperationException(ex.Message);
        }
    }
}
