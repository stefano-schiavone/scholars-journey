namespace ScholarsJourney.Business;

using Microsoft.EntityFrameworkCore;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly ISubjectService _subjectService;

    public UserService(IUserRepository userRepository, ISubjectService subjectService)
    {
        this._userRepository = userRepository;
        this._subjectService = subjectService;
    }

    public async Task<UserDTO?> GetUserAsync(int userID)
    {
        try
        {
            User? user = await _userRepository.GetUserAsync(userID);
            if (user == null)
            {
                return null;
            }

            return new UserDTO
            {
                UserID = user.UserID,
                Name = user.Name,
                LastName = user.LastName,
                Email = user.Email,
                IsAdmin = user.IsAdmin,
            };
        }
        catch (InvalidOperationException ex)
        {
            throw new InvalidOperationException(ex.Message);
        }
    }

    public async Task<UserDTO?> GetUserAsync(string email)
    {
        try
        {
            User? user = await _userRepository.GetUserAsync(email);
            if (user == null)
            {
                return null;
            }

            return new UserDTO
            {
                UserID = user.UserID,
                Name = user.Name,
                LastName = user.LastName,
                Email = user.Email,
                IsAdmin = user.IsAdmin,
            };
        }
        catch (InvalidOperationException ex)
        {
            throw new InvalidOperationException(ex.Message);
        }
    }

    public async Task<UserServiceResponse> GetUserSubjectsAsync(int userID)
{
    try
    {
        List<Subject> subjectList = await _userRepository.GetAllSubjectsFromUserAsync(userID);
        var subjectDTOs = new List<SubjectDTO>();

        foreach (var s in subjectList)
        {
            var progress = await _subjectService.CalculateProgressPercentageAsync(s.SubjectID);
            subjectDTOs.Add(new SubjectDTO
            {
                SubjectID = s.SubjectID,
                Title = s.Title,
                UserID = s.UserID,
                MilestoneID = s.MilestoneID,
                ProgressPercentage = progress
            });
        }

        return new UserServiceResponse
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

    public async Task<UserServiceResponse> GetUserSubjectsAsync(string email)
{
    try
    {
        List<Subject> subjectList = await _userRepository.GetAllSubjectsFromUserAsync(email);
        var subjectDTOs = new List<SubjectDTO>();

        foreach (var s in subjectList)
        {
            var progress = await _subjectService.CalculateProgressPercentageAsync(s.SubjectID);
            subjectDTOs.Add(new SubjectDTO
            {
                SubjectID = s.SubjectID,
                Title = s.Title,
                UserID = s.UserID,
                MilestoneID = s.MilestoneID,
                ProgressPercentage = progress
            });
        }

        return new UserServiceResponse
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
}
