namespace ScholarsJourney.Business;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

public class UserService : IUserService, ISubjectUserService, IAuthenticationUserService
{
    private readonly IUserRepository _userRepository;
    private readonly ILogger<UserService> _logger;
    private readonly IPasswordHasherService _passwordHasher;

    public UserService(
        IUserRepository userRepository,
        ILogger<UserService> logger,
        IPasswordHasherService passwordHasher
    )
    {
        this._userRepository = userRepository;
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

    public async Task UpdateUserEmailAsync(int userID, string newEmail)
    {
        var user = await _userRepository.GetUserAsync(userID);
        if (user == null)
        {
            throw new ArgumentNullException($"User {userID} was not found");
        }

        // Check if new email is already taken
        var existingUser = await _userRepository.GetUserAsync(newEmail);
        if (existingUser != null)
        {
            // This one is going to be handled in Presentation layer
            throw new InvalidDataException("Email already in use");
        }

        user.Email = newEmail;
        await _userRepository.UpdateUserAsync(user);
    }

    public async Task UpdateUserPasswordAsync(int userID, string newPassword)
    {
        var user = await _userRepository.GetUserAsync(userID);
        if (user == null)
        {
            throw new ArgumentNullException($"User {userID} was not found");
        }

        user.PasswordHash = _passwordHasher.HashPassword(null!, newPassword);
        await _userRepository.UpdateUserAsync(user);
    }

    public async Task<List<UserDTO>> GetAllUsersAsync()
    {
        List<User> users = await _userRepository.GetAllUsersAsync();

        List<UserDTO> userDTOs = users
            .Select(u => new UserDTO
            {
                UserID = u.UserID,
                Name = u.Name,
                LastName = u.LastName,
                Email = u.Email,
                IsAdmin = u.IsAdmin,
            })
            .ToList();

        return userDTOs;
    }

    public async Task UpdateUserAsync(UserDTO userDTO)
    {
        var user = await _userRepository.GetUserAsync(userDTO.UserID);
        if (user == null)
        {
            throw new ArgumentNullException($"User {userDTO.UserID} was not found");
        }

        user.Name = userDTO.Name;
        user.LastName = userDTO.LastName;
        user.Email = userDTO.Email;
        user.IsAdmin = userDTO.IsAdmin;

        await _userRepository.UpdateUserAsync(user);
    }

    public async Task DeleteUserAsync(int userID)
    {
        await _userRepository.DeleteUserAsync(userID);
    }
}
