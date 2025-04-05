namespace ScholarsJourney.Business
{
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

                if (
                    !_passwordHasher.VerifyHashedPassword(
                        user,
                        user.PasswordHash!,
                        insertedPassword
                    )
                )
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
                // Log and return user-friendly message
                _logger.LogError(ex, "Error while authenticating user {Email}.", insertedEmail);
                return new AuthResult
                {
                    Success = false,
                    Message =
                        "An error occurred while processing your request. Please try again later.",
                };
            }
        }

        public async Task<AuthResult> CreateUserAsync(
            string insertedName,
            string insertedLastName,
            string insertedEmail,
            string insertedPassword
        )
        {
            User newUser = new User()
            {
                Name = insertedName,
                LastName = insertedLastName,
                Email = insertedEmail,
            };

            newUser.PasswordHash = _passwordHasher.HashPassword(newUser, insertedPassword);

            try
            {
                await _userRepository.AddUserAsync(newUser);
                _logger.LogInformation("User created successfully: {Email}", insertedEmail);
                return new AuthResult { Success = true, Message = "User created successfully" };
            }
            catch (DbUpdateException ex)
            {
                // Log specific database exception
                _logger.LogWarning(ex.Message);
                return new AuthResult
                {
                    Success = false,
                    // Return user-friendly message
                    Message = "A user with this email already exists.",
                    Key = "Email",
                };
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
                    c.Type == ClaimTypes.NameIdentifier && int.TryParse(c.Value, out _));
                if (userIdClaim == null)
                {
                    _logger.LogWarning("No valid NameIdentifier claim found in token.");
                    throw new InvalidOperationException("A problem occurred while authenticating your token.");
                }

                int parsedUserId = int.Parse(userIdClaim.Value);
                return _userService.GetUserByIDAsync(parsedUserId)!;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Token validation failed.");
                return Task.FromResult<UserDTO>(null);
            }
        }
    }
}
