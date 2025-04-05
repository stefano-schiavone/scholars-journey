public class UserServiceResponse
{
    public bool Success { get; set; }

    // This list will be:
    // 1. Filled with the subjects
    // 2. Empty list (by default) because no subjects
    // 3. Null because of DB error
    public List<SubjectDTO> SubjectList { get; set; } = new List<SubjectDTO>();
    public string? Message { get; set; }
}

public interface IUserService
{
    Task<UserServiceResponse> GetUserSubjectsAsync(string email);
    Task<UserServiceResponse> GetUserSubjectsAsync(int ID);
    Task<UserDTO?> GetUserByIDAsync(int userID);
}
