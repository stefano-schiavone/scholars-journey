public class AuthResult
{
    public bool Success { get; set; }
    public required string Message { get; set; }
    public string Key { get; set; } = "";
    public UserDTO? User { get; set; } = null;
}

public interface IAuthenticationService
{
    Task<AuthResult> AuthenticateUserAsync(string email, string password);
    Task<AuthResult> CreateUserAsync(
        string insertedName,
        string insertedLastName,
        string insertedEmail,
        string insertedPassword
    );
    Task<string> GenerateJwtTokenAsync(UserDTO userDTO);
    Task<UserDTO> ValidateJwtTokenAsync(string token);
}
