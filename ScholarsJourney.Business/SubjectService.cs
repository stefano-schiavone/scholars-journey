namespace ScholarsJourney.Business;

using Microsoft.EntityFrameworkCore;

public class SubjectService : ISubjectService
{
    private readonly ISubjectRepository _subjectRepository;
    private readonly IUserRepository _userRepository;
    private readonly IMilestoneRepository _milestoneRepository;

    public SubjectService(
        ISubjectRepository subjectRepository,
        IUserRepository userRepository,
        IMilestoneRepository milestoneRepository
    )
    {
        this._subjectRepository = subjectRepository;
        this._userRepository = userRepository;
        this._milestoneRepository = milestoneRepository;
    }

    public async Task<SubjectServiceResponse> CreateSubjectAsync(
        int subjectID,
        string title,
        int userID,
        int milestoneID
    )
    {
        try
        {
            User? user = await _userRepository.GetUserAsync(userID);
            if (user == null)
            {
                throw new InvalidOperationException("User doesn't exist");
            }

            Milestone? milestone = await _milestoneRepository.GetMilestoneAsync(milestoneID);
            if (milestone == null)
            {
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

            subjectID = await _subjectRepository.CreateSubjectAsync(newSubject);

            return new SubjectServiceResponse { Success = true, SubjectID = subjectID };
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
                ProgressPercentage = await CalculateProgressPercentageAsync(subject.SubjectID),
            };
        }
        catch (InvalidOperationException ex)
        {
            throw new InvalidOperationException(ex.Message);
        }
    }

    public async Task<SubjectServiceResponse> DeleteSubjectAsync(int subjectID)
    {
        try
        {
            await _subjectRepository.DeleteSubjectAsync(subjectID);

            return new SubjectServiceResponse { Success = true };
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
                    TimeInSeconds = s.TimeInSeconds,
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
            throw new InvalidOperationException(ex.Message);
        }
    }

    // Create a method to calculate the progress percentage. Its done by taking the sum of all session times and dividing it by the total time of the subject milestone
    public async Task<double> CalculateProgressPercentageAsync(int subjectID)
{
    try
    {
        // Fetch the subject and its associated milestone
        Subject? subject = await _subjectRepository.GetSubjectAsync(subjectID);
        if (subject == null)
        {
            throw new InvalidOperationException("Subject doesn't exist");
        }

        Milestone? milestone = subject.Milestone;  // Milestone is directly linked to Subject
        if (milestone == null)
        {
            throw new InvalidOperationException("Milestone doesn't exist for this subject");
        }

        // Calculate total time from sessions in seconds (each session has time in seconds)
        List<Session> sessions = await _subjectRepository.GetSubjectSessionsAsync(subjectID);
        double totalTimeInSeconds = sessions.Sum(s => s.TimeInSeconds);

        // Convert milestone time from hours to seconds for comparison
        double totalMilestoneTimeInSeconds = milestone.Time * 3600;  // Convert hours to seconds

        // Calculate progress percentage
        return (totalTimeInSeconds / totalMilestoneTimeInSeconds) * 100.0;
    }
    catch (InvalidOperationException ex)
    {
        throw new InvalidOperationException(ex.Message);
    }
}
}
