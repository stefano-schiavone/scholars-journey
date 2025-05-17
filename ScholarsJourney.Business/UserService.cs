namespace ScholarsJourney.Business;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

public class UserService : IUserService, ISubjectUserService, IAuthenticationUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IUserSubjectService _userSubjectService;
    private readonly ILogger<UserService> _logger;
    private readonly IPasswordHasherService _passwordHasher;

    public UserService(
        IUserRepository userRepository,
        IUserSubjectService userSubjectService,
        ILogger<UserService> logger,
        IPasswordHasherService passwordHasher
    )
    {
        this._userRepository = userRepository;
        this._userSubjectService = userSubjectService;
        this._passwordHasher = passwordHasher;
        this._logger = logger;
    }

    public async Task<AuthResult> CreateUserAsync(
        string insertedName,
        string insertedLastName,
        string insertedEmail,
        string insertedPassword
    )
    {
        // Basic validation
        if (
            string.IsNullOrWhiteSpace(insertedName)
            || insertedName.Length < 3
            || insertedName.Length > 50
        )
        {
            return new AuthResult
            {
                Success = false,
                Key = "Name",
                Message = "Name must be between 3 and 50 characters.",
            };
        }

        if (
            string.IsNullOrWhiteSpace(insertedLastName)
            || insertedLastName.Length < 3
            || insertedLastName.Length > 50
        )
        {
            return new AuthResult
            {
                Success = false,
                Key = "LastName",
                Message = "Last name must be between 3 and 50 characters.",
            };
        }

        if (
            string.IsNullOrWhiteSpace(insertedEmail)
            || insertedEmail.Length > 50
            || !insertedEmail.Contains("@")
        )
        {
            return new AuthResult
            {
                Success = false,
                Key = "Email",
                Message = "Email is invalid or too long.",
            };
        }

        if (string.IsNullOrWhiteSpace(insertedPassword) || insertedPassword.Length < 6)
        {
            return new AuthResult
            {
                Success = false,
                Key = "Password",
                Message = "Password must be at least 6 characters long.",
            };
        }

        try
        {
            // Check if user already exists
            var existingUser = await _userRepository.GetUserAsync(insertedEmail);
            if (existingUser != null)
            {
                return new AuthResult
                {
                    Success = false,
                    Key = "Email",
                    Message = "A user with this email already exists.",
                };
            }

            var newUser = new User
            {
                Name = insertedName,
                LastName = insertedLastName,
                Email = insertedEmail,
                RegistrationDate = DateTime.UtcNow,
                PasswordHash = _passwordHasher.HashPassword(null!, insertedPassword),
            };

            await _userRepository.AddUserAsync(newUser);
            _logger.LogInformation("User created successfully: {Email}", insertedEmail);

            return new AuthResult
            {
                Success = true,
                Message = "User created successfully",
                User = new UserDTO
                {
                    UserID = newUser.UserID,
                    Name = newUser.Name,
                    LastName = newUser.LastName,
                    Email = newUser.Email,
                    IsAdmin = newUser.IsAdmin,
                },
            };
        }
        // Catch exception for user with email already exists
        catch (InvalidDataException)
        {
            return new AuthResult
            {
                Success = false,
                Key = "Email",
                Message = "A user with this email already exists.",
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

    public async Task<User?> GetUserObjectAsync(string userEmail)
    {
        try
        {
            User? user = await _userRepository.GetUserAsync(userEmail);
            if (user == null)
            {
                return null;
            }

            return user;
        }
        catch (InvalidOperationException ex)
        {
            throw new InvalidOperationException(ex.Message);
        }
    }

    public async Task<User?> GetUserObjectAsync(int userID)
    {
        try
        {
            User? user = await _userRepository.GetUserAsync(userID);
            if (user == null)
            {
                return null;
            }

            return user;
        }
        catch (InvalidOperationException ex)
        {
            throw new InvalidOperationException(ex.Message);
        }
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
                var progress = await _userSubjectService.CalculateProgressPercentageAsync(
                    s.SubjectID
                );
                subjectDTOs.Add(
                    new SubjectDTO
                    {
                        SubjectID = s.SubjectID,
                        Title = s.Title,
                        UserID = s.UserID,
                        MilestoneID = s.MilestoneID,
                        ProgressPercentage = progress,
                    }
                );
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
                var progress = await _userSubjectService.CalculateProgressPercentageAsync(
                    s.SubjectID
                );
                subjectDTOs.Add(
                    new SubjectDTO
                    {
                        SubjectID = s.SubjectID,
                        Title = s.Title,
                        UserID = s.UserID,
                        MilestoneID = s.MilestoneID,
                        ProgressPercentage = progress,
                    }
                );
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

    public async Task<List<int>> GetAmountOfNewUsersAsync()
    {
        try
        {
            var now = DateTime.UtcNow;

            // Get all users from the past 72 hours
            var users = await _userRepository.GetUsersRegisteredAfterAsync(now.AddHours(-72));

            int last24h = users.Count(u => u.RegistrationDate >= now.AddHours(-24));
            int last48h = users.Count(u =>
                u.RegistrationDate >= now.AddHours(-48) && u.RegistrationDate < now.AddHours(-24)
            );
            int last72h = users.Count(u =>
                u.RegistrationDate >= now.AddHours(-72) && u.RegistrationDate < now.AddHours(-48)
            );

            return new List<int> { last24h, last48h, last72h };
        }
        catch (InvalidOperationException ex)
        {
            throw new InvalidOperationException(ex.Message);
        }
    }
}
