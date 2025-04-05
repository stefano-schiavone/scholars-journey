namespace ScholarsJourney.Business;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

public class SubjectService : ISubjectService
{
    private readonly ISubjectRepository _subjectRepository;
    private readonly IUserRepository _userRepository;
    private readonly IMilestoneRepository _milestoneRepository;
    private readonly ILogger<SubjectService> _logger;

    public SubjectService(
        ISubjectRepository subjectRepository,
        IUserRepository userRepository,
        IMilestoneRepository milestoneRepository,
        ILogger<SubjectService> logger
    )
    {
        this._subjectRepository = subjectRepository;
        this._userRepository = userRepository;
        this._milestoneRepository = milestoneRepository;
        this._logger = logger;
    }

    public async Task CreateSubjectAsync(int subjectID, string title, int userID, int milestoneID)
    {
        try
        {
            User? user = await _userRepository.GetUserAsync(userID);
            if (user == null)
            {
                _logger.LogError($"User {userID} was not found");
                throw new InvalidOperationException("User doesn't exist");
            }

            Milestone? milestone = await _milestoneRepository.GetMilestoneAsync(milestoneID);
            if (milestone == null)
            {
                _logger.LogError($"Milestone {milestoneID} was not found");
                throw new InvalidOperationException("Milestone doesn't exist");
            }

            Subject newSubject = new Subject
            {
                SubjectID = subjectID,
                Title = title,
                UserID = userID,
                MilestoneID = milestoneID,
                User = user,
                Milestone = milestone,
            };

            await _subjectRepository.CreateSubjectAsync(newSubject);
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, $"Error while creating a new subject: {ex.Message}");
            // I just need to throw these exceptions, the middleware will handle them.
            throw new DbUpdateException($"Error while deleting subject");
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogError(ex, $"Error while creating a new subject: {ex.Message}");
            throw new InvalidOperationException($"Database unavailable at the moment.");
        }
    }

    public async Task<SubjectDTO?> GetSubjectAsync(int subjectID)
    {
        try
        {
            Subject? subject = await _subjectRepository.GetSubjectAsync(subjectID);
            if (subject == null)
            {
                return null;
            }

            return new SubjectDTO
            {
                SubjectID = subject.SubjectID,
                Title = subject.Title,
                UserID = subject.UserID,
                MilestoneID = subject.MilestoneID,
            };
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogError(ex, $"Error while fetching the subject {subjectID}: {ex.Message}");
            throw new InvalidOperationException($"Database unavailable at the moment.");
        }
    }

    public async Task DeleteSubjectAsync(int subjectID)
    {
        try
        {
            await _subjectRepository.DeleteSubjectAsync(subjectID);
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, $"Error while deleting subject {subjectID}: {ex.Message}");
            throw new DbUpdateException($"Error while deleting subject");
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogError(ex, $"Error while deleting subject {subjectID}: {ex.Message}");
            throw new InvalidOperationException($"Database unavailable at the moment.");
        }
    }

    public async Task<SubjectServiceResponse> GetSubjectSessionsAsync(int subjectID)
    {
        try
        {
            List<Session> sessions = await _subjectRepository.GetSubjectSessionsAsync(subjectID);

            List<SessionDTO> sessionDTOs = sessions
                .Select(s => new SessionDTO
                {
                    SubjectID = s.SubjectID,
                    SessionNumber = s.SessionNumber,
                    Time = s.Time,
                    NumberOfBreaks = s.NumberOfBreaks,
                    Date = s.Date,
                    Description = s.Description,
                })
                .ToList();

            return new SubjectServiceResponse
            {
                Success = true,
                SessionList = sessionDTOs,
                Message = null,
            };
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogError(
                ex,
                $"Error while fetching all sessions from subject {subjectID}: {ex.Message}"
            );
            throw new InvalidOperationException($"Database unavailable at the moment.");
        }
    }
}
