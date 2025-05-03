namespace ScholarsJourney.Business;

using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;

public class AuthenticationService : IAuthenticationService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasherService _passwordHasher;
    private readonly ILogger<AuthenticationService> _logger;
    private readonly IConfiguration _configuration;
    private readonly IUserService _userService;

    public AuthenticationService(
        IUserRepository userRepository,
        IPasswordHasherService passwordHasher,
        ILogger<AuthenticationService> logger,
        IConfiguration configuration,
        IUserService userService
    )
    {
        this._userRepository = userRepository;
        this._passwordHasher = passwordHasher;
        this._logger = logger;
        this._configuration = configuration;
        this._userService = userService;
    }

    public async Task<AuthResult> AuthenticateUserAsync(
        string insertedEmail,
        string insertedPassword
    )
    {
        try
        {
            var user = await _userRepository.GetUserAsync(insertedEmail);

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

    public Task<string> GenerateJwtTokenAsync(UserDTO userDTO)
    {
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, userDTO.Email), // Use Sub for email
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim(ClaimTypes.NameIdentifier, userDTO.UserID.ToString()), // Use NameIdentifier for user ID
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            _configuration["Jwt:Issuer"],
            _configuration["Jwt:Audience"],
            claims,
            expires: DateTime.Now.AddDays(1),
            signingCredentials: creds
        );

        _logger.LogInformation("Generated Token: {Token}", token);

        return Task.FromResult(new JwtSecurityTokenHandler().WriteToken(token));
    }

    public Task<UserDTO> ValidateJwtTokenAsync(string token)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!);
        try
        {
            var principal = tokenHandler.ValidateToken(
                token,
                new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidIssuer = _configuration["Jwt:Issuer"],
                    ValidAudience = _configuration["Jwt:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                },
                out var validatedToken
            );

            var userIdClaim = principal.Claims.FirstOrDefault(c =>
                c.Type == ClaimTypes.NameIdentifier && int.TryParse(c.Value, out _)
            );
            if (userIdClaim == null)
            {
                _logger.LogWarning("No valid NameIdentifier claim found in token.");
                throw new InvalidOperationException(
                    "A problem occurred while authenticating your token."
                );
            }

            int parsedUserId = int.Parse(userIdClaim.Value);
            return _userService.GetUserAsync(parsedUserId)!;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Token validation failed.");
            throw new SecurityTokenValidationException("Token validation failed");
        }
    }
}
