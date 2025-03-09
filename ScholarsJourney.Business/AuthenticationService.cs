using ScholarsJourney.Data;

namespace ScholarsJourney.Business;

public class AuthenticationService : IAuthenticationService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasherService _passwordHasher;

    public AuthenticationService(IUserRepository userRepository, IPasswordHasherService passwordHasher)
    {
        this._userRepository = userRepository;
        this._passwordHasher = passwordHasher;
    }

    public async Task<AuthResult> AuthenticateUserAsync(string insertedEmail, string insertedPassword)
    {
        var user = await _userRepository.GetUserByEmailAsync(insertedEmail);
        if (user == null)
        {
            return new AuthResult { Success = false, Message = "User not found" };
        }

        if (!_passwordHasher.VerifyHashedPassword(user, user.PasswordHash, insertedPassword))
        {
            return new AuthResult { Success = false, Message = "Incorrect password" };
        }

        return new AuthResult { Success = true, Message = "Login successful" };
    }

    public async Task<AuthResult> CreateUserAsync(string insertedName, string insertedLastName, string insertedEmail, string insertedPassword)
    {
        User newUser = new User()
        {
            Name = insertedName,
            LastName = insertedLastName,
            Email = insertedEmail,
        };

        var passwordHash = _passwordHasher.HashPassword(newUser, insertedPassword);
        newUser.PasswordHash = passwordHash;

        try
        {
            // Add user in Data Access Layer
            await _userRepository.AddUserAsync(newUser);
        }
        // Catch the exception for a user with that email already exists
        catch (InvalidOperationException ex)
        {
            return new AuthResult { Success = false, Message = ex.Message };
        }
        // Catch general exception for anything going wrong
        catch (Exception ex)
        {
            return new AuthResult { Success = false, Message = ex.Message };
        }

        return new AuthResult { Success = true, Message = "User created successfully" };
    }
}
