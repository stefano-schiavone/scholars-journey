namespace ScholarsJourney.Business;

using Microsoft.EntityFrameworkCore;

public class SubjectService : ISubjectService, ISessionSubjectService
{
    private readonly ISubjectRepository _subjectRepository;
    private readonly ISubjectUserService _subjectUserService;
    private readonly ISubjectMilestoneService _subjectMilestoneService;
    private readonly IAccoladeService _accoladeService;

    public SubjectService(
        ISubjectRepository subjectRepository,
        ISubjectUserService userSubjectService,
        ISubjectMilestoneService subjectMilestoneService,
        IAccoladeService accoladeService
    )
    {
        this._subjectRepository = subjectRepository;
        this._subjectUserService = userSubjectService;
        this._subjectMilestoneService = subjectMilestoneService;
        this._accoladeService = accoladeService;
    }

    public async Task<SubjectServiceResponse> CreateSubjectAsync(
        string title,
        int userID,
        int milestoneID
    )
    {
        try
        {
            User? user = await _subjectUserService.GetUserObjectAsync(userID);
            if (user == null)
            {
                throw new InvalidOperationException("User doesn't exist");
            }

            Milestone? milestone = await _subjectMilestoneService.GetMilestoneObjectAsync(
                milestoneID
            );
            if (milestone == null)
            {
                throw new InvalidOperationException("Milestone doesn't exist");
            }

            Subject newSubject = new Subject
            {
                Title = title,
                UserID = userID,
                MilestoneID = milestoneID,
                User = user,
                Milestone = milestone,
                CreationDate = DateTime.UtcNow,
            };

            int subjectID = await _subjectRepository.CreateSubjectAsync(newSubject);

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

    public async Task<Subject?> GetSubjectObjectAsync(int subjectID)
    {
        try
        {
            Subject? subject = await _subjectRepository.GetSubjectAsync(subjectID);
            if (subject == null)
            {
                return null;
            }

            return subject;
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
                IsCompleted = subject.IsCompleted,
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

            Milestone? milestone = subject.Milestone; // Milestone is directly linked to Subject
            if (milestone == null)
            {
                throw new InvalidOperationException("Milestone doesn't exist for this subject");
            }

            // Calculate total time from sessions in seconds (each session has time in seconds)
            List<Session> sessions = await _subjectRepository.GetSubjectSessionsAsync(subjectID);
            double totalTimeInSeconds = sessions.Sum(s => s.TimeInSeconds);

            // Convert milestone time from hours to seconds for comparison
            double totalMilestoneTimeInSeconds = milestone.Time * 3600; // Convert hours to seconds

            // Calculate progress percentage
            return (totalTimeInSeconds / totalMilestoneTimeInSeconds) * 100.0;
        }
        catch (InvalidOperationException ex)
        {
            throw new InvalidOperationException(ex.Message);
        }
    }

    public async Task<MilestoneUsageDTO> GetMostUsedMilestonesAsync()
    {
        // Query all subjects
        List<Subject> subjects = await _subjectRepository.GetAllSubjectsWithMilestonesAsync();

        // Group by milestone
        var milestoneGroups = subjects
            .GroupBy(s => s.Milestone)
            .Select(group => new { MilestoneName = group.Key.Name, Count = group.Count() })
            .OrderByDescending(g => g.Count)
            .ToList();

        var result = new MilestoneUsageDTO
        {
            MilestoneNames = milestoneGroups.Select(g => g.MilestoneName).ToList(),
            MilestoneData = milestoneGroups.Select(g => g.Count).ToList(),
        };

        return result;
    }

    public async Task<List<int>> GetAmountOfNewSubjectsAsync()
    {
        try
        {
            var now = DateTime.UtcNow;

            // Get all new subjects from the past 72 hours
            var users = await _subjectRepository.GetSubjectsCreatedAfterAsync(now.AddHours(-72));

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

    public async Task<SubjectServiceResponse> GetAllSubjectsFromUserAsync(int userID)
    {
        try
        {
            List<Subject> subjectList = await _subjectRepository.GetAllSubjectsFromUserAsync(
                userID
            );
            var subjectDTOs = new List<SubjectDTO>();

            foreach (var s in subjectList)
            {
                var progress = await CalculateProgressPercentageAsync(s.SubjectID);
                subjectDTOs.Add(
                    new SubjectDTO
                    {
                        SubjectID = s.SubjectID,
                        Title = s.Title,
                        UserID = s.UserID,
                        MilestoneID = s.MilestoneID,
                        ProgressPercentage = progress,
                        IsCompleted = s.IsCompleted,
                    }
                );
            }

            return new SubjectServiceResponse
            {
                Success = true,
                SubjectList = subjectDTOs,
                Message = subjectDTOs.Any() ? "Subjects found." : "No subjects found.",
            };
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

    public async Task<SubjectServiceResponse> GetAllSubjectsFromUserAsync(string email)
    {
        try
        {
            List<Subject> subjectList = await _subjectRepository.GetAllSubjectsFromUserAsync(email);
            var subjectDTOs = new List<SubjectDTO>();

            foreach (var s in subjectList)
            {
                var progress = await CalculateProgressPercentageAsync(s.SubjectID);
                subjectDTOs.Add(
                    new SubjectDTO
                    {
                        SubjectID = s.SubjectID,
                        Title = s.Title,
                        UserID = s.UserID,
                        MilestoneID = s.MilestoneID,
                        ProgressPercentage = progress,
                        IsCompleted = s.IsCompleted,
                    }
                );
            }

            return new SubjectServiceResponse
            {
                Success = true,
                SubjectList = subjectDTOs,
                Message = subjectDTOs.Any() ? "Subjects found." : "No subjects found.",
            };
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

    public async Task<SubjectServiceResponse> CompleteSubjectAsync(int subjectID)
    {
        try
        {
            // Get the subject with its related data
            Subject? subject = await _subjectRepository.GetSubjectAsync(subjectID);
            if (subject == null)
            {
                return new SubjectServiceResponse
                {
                    Success = false,
                    Message = "Subject not found",
                };
            }

            // Create Accolade
            // TODO: Remove this because it causes a circular dependancy
            var createdAccolade = await _accoladeService.CreateAccoladeAsync(
                new AccoladeDTO
                {
                    AwardedDate = DateTime.Today,
                    SubjectID = subjectID,
                    AccoladeImagePath = subject.Milestone.AccoladeImagePath,
                }
            );

            if (createdAccolade == null)
            {
                return new SubjectServiceResponse
                {
                    Success = false,
                    Message = "Could not fetch newly created subject",
                };
            }

            // Update properties
            subject.IsCompleted = true;
            subject.Accolade = new Accolade
            {
                AwardedDate = createdAccolade.AwardedDate,
                SubjectID = createdAccolade.SubjectID,
                AccoladeImagePath = createdAccolade.AccoladeImagePath,
                Subject = subject,
            };

            // Save changes
            await _subjectRepository.UpdateSubjectAsync(subject);

            return new SubjectServiceResponse
            {
                Success = true,
                Message = "Subject marked as completed",
            };
        }
        catch (DbUpdateException ex)
        {
            return new SubjectServiceResponse
            {
                Success = false,
                Message = $"Database error: {ex.Message}",
            };
        }
        catch (InvalidOperationException ex)
        {
            return new SubjectServiceResponse { Success = false, Message = ex.Message };
        }
    }
}
