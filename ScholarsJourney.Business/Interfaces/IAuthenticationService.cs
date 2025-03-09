public class AuthResult
{
    public bool Success { get; set; }
    public required string Message { get; set; }
}

public interface IAuthenticationService
{
    Task<AuthResult> AuthenticateUserAsync(string email, string password);
    Task<AuthResult> CreateUserAsync(string insertedName, string insertedLastName, string insertedEmail, string insertedPassword);
}
