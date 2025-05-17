public class AuthResult
{
    public bool Success { get; set; }
    public string? Message { get; set; }
    public string Key { get; set; } = "";
    public UserDTO? User { get; set; } = null;
}

public interface IAuthenticationService
{
    Task<AuthResult> AuthenticateUserAsync(string email, string password);
}
