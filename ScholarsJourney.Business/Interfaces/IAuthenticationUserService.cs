public interface IAuthenticationUserService
{
    Task<User?> GetUserObjectAsync(string userEmail);
    Task UpdateUserEmailAsync(int userId, string newEmail);
    Task UpdateUserPasswordAsync(int userId, string newPassword);
    public Task<AuthResult> CreateUserAsync(
        string insertedName,
        string insertedLastName,
        string insertedEmail,
        string insertedPassword
    );
}
