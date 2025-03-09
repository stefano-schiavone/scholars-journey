using Microsoft.AspNetCore.Identity;

public class PasswordHasherService : IPasswordHasherService
{
    private readonly PasswordHasher<User> _passwordHasher;

    public PasswordHasherService()
    {
        _passwordHasher = new PasswordHasher<User>();
    }

    public string HashPassword(User user, string password)
    {
        return _passwordHasher.HashPassword(user, password);
    }

    public bool VerifyHashedPassword(User user, string hashedPassword, string password)
    {
        var result = _passwordHasher.VerifyHashedPassword(user, hashedPassword, password);
        // The Identity package has the IPasswordHasher interface with "PasswordVerificationResult" as a return value
        // So I check it against the Success enum value which is 1
        return result == PasswordVerificationResult.Success;
    }
}
