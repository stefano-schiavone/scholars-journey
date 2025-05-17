public class UserServiceResponse
{
    public bool Success { get; set; }

    public List<SubjectDTO> SubjectList { get; set; } = new List<SubjectDTO>();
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
    Task<UserServiceResponse> GetUserSubjectsAsync(int ID);
    Task<UserServiceResponse> GetUserSubjectsAsync(string email);
    Task<List<int>> GetAmountOfNewUsersAsync();
}
