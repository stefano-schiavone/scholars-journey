namespace ScholarsJourney.Business;

using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;

public class JwtService : IJwtService
{
    private readonly IConfiguration _configuration;
    private readonly IUserService _userService;
    private readonly ILogger<JwtService> _logger;

    public JwtService(
        IConfiguration configuration,
        IUserService userService,
        ILogger<JwtService> logger
    )
    {
        this._configuration = configuration;
        this._userService = userService;
        this._logger = logger;
    }

    public Task<string> GenerateJwtTokenAsync(UserDTO userDTO)
    {
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, userDTO.UserID.ToString()), // Use Sub for email
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim(ClaimTypes.Email, userDTO.Email), // Store email separately
            new Claim(ClaimTypes.Role, userDTO.IsAdmin ? "Admin" : "User"),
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
