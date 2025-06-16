public class UserServiceResponse
{
    public bool Success { get; set; }
    public string? Message { get; set; }
}

public interface IUserService
{
    public Task<AuthResult> CreateUserAsync(
        string insertedName,
        string insertedLastName,
        string insertedEmail,
        string insertedPassword
    );
    Task<UserDTO?> GetUserAsync(int userID);
    Task<UserDTO?> GetUserAsync(string email);
    Task<List<int>> GetAmountOfNewUsersAsync();
    Task<List<UserDTO>> GetAllUsersAsync();
    Task UpdateUserAsync(UserDTO user);
    Task DeleteUserAsync(int userID);
}
