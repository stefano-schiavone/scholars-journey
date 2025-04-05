using Microsoft.Extensions.Logging;

namespace ScholarsJourney.Business;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly ILogger<UserService> _logger;

    public UserService(IUserRepository userRepository, ILogger<UserService> logger)
    {
        this._userRepository = userRepository;
        this._logger = logger;
    }

    public async Task<UserDTO?> GetUserByIDAsync(int userID)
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
            _logger.LogError(ex, $"Error while fetching the user {userID}: {ex.Message}");
            throw new InvalidOperationException($"Database unavailable at the moment.");
        }
    }

    public async Task<UserServiceResponse> GetUserSubjectsAsync(string email)
    {
        try
        {
            List<Subject> subjectList = await _userRepository.GetAllSubjectsFromUserAsync(email);
            var subjectDTOs = subjectList
                .Select(s => new SubjectDTO
                {
                    SubjectID = s.SubjectID,
                    Title = s.Title,
                    UserID = s.UserID,
                    MilestoneID = s.MilestoneID,
                })
                .ToList();

            return new UserServiceResponse
            {
                Success = true,
                SubjectList = subjectDTOs,
                // This logic is easier for debugging if the db doesnt find any subjects
                Message = subjectDTOs.Any() ? "Subjects found. " : "No subjects found",
            };
        }
        catch (InvalidDataException ex)
        {
            _logger.LogError(ex, $"Error while fetching all user subjects: {ex.Message}");
            throw new InvalidDataException("Error while fetching subjects");
        }
        catch (InvalidOperationException ex)
        {
            // Log and return user-friendly message
            _logger.LogError(ex, $"Error while fetching all user subjects: {ex.Message}");
            throw new InvalidOperationException($"Database unavailable at the moment.");
        }
    }

    public async Task<UserServiceResponse> GetUserSubjectsAsync(int userID)
    {
        try
        {
            List<Subject> subjectList = await _userRepository.GetAllSubjectsFromUserAsync(userID);
            var subjectDTOs = subjectList
                .Select(s => new SubjectDTO
                {
                    SubjectID = s.SubjectID,
                    Title = s.Title,
                    UserID = s.UserID,
                    MilestoneID = s.MilestoneID,
                })
                .ToList();

            return new UserServiceResponse
            {
                Success = true,
                SubjectList = subjectDTOs,
                // This logic is easier for debugging if the db doesnt find any subjects
                Message = subjectDTOs.Any() ? "Subjects found. " : "No subjects found",
            };
        }
        catch (InvalidDataException ex)
        {
            _logger.LogError(ex, $"Error while fetching all user subjects: {ex.Message}");
            throw new InvalidDataException("Error while fetching subjects");
        }
        catch (InvalidOperationException ex)
        {
            // Log and return user-friendly message
            _logger.LogError(ex, $"Error while fetching all user subjects: {ex.Message}");
            throw new InvalidOperationException($"Database unavailable at the moment.");
        }
    }
}
