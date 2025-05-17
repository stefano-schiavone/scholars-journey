namespace ScholarsJourney.Business;

using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

public class AuthenticationService : IAuthenticationService
{
    private readonly IAuthenticationUserService _authenticationUserService;
    private readonly IPasswordHasherService _passwordHasher;
    private readonly ILogger<AuthenticationService> _logger;
    private readonly IUserService _userService;

    public AuthenticationService(
        IAuthenticationUserService authenticationUserService,
        IPasswordHasherService passwordHasher,
        ILogger<AuthenticationService> logger,
        IUserService userService
    )
    {
        this._authenticationUserService = authenticationUserService;
        this._passwordHasher = passwordHasher;
        this._logger = logger;
        this._userService = userService;
    }

    public async Task<AuthResult> AuthenticateUserAsync(
        string insertedEmail,
        string insertedPassword
    )
    {
        try
        {
            var user = await _authenticationUserService.GetUserObjectAsync(insertedEmail);

            if (user == null)
            {
                _logger.LogWarning(
                    "Failed login attempt: User with email {Email} not found.",
                    insertedEmail
                );
                return new AuthResult
                {
                    Success = false,
                    Message = "User not found",
                    Key = "Email",
                };
            }

            if (!_passwordHasher.VerifyHashedPassword(user, user.PasswordHash!, insertedPassword))
            {
                _logger.LogWarning(
                    "Failed login attempt: Incorrect password for email {Email}.",
                    insertedEmail
                );
                return new AuthResult
                {
                    Success = false,
                    Message = "Incorrect password",
                    Key = "Password",
                };
            }

            _logger.LogInformation("Successful login for user {Email}.", insertedEmail);
            return new AuthResult
            {
                Success = true,
                Message = "Login successful",
                User = new UserDTO
                {
                    UserID = user.UserID,
                    Name = user.Name,
                    LastName = user.LastName,
                    Email = user.Email,
                    IsAdmin = user.IsAdmin,
                },
            };
        }
        catch (InvalidOperationException ex)
        {
            throw new InvalidOperationException(ex.Message);
        }
    }
}
