public interface IUserRepository
{
    Task<User?> GetUserAsync(int userId);
    Task<User?> GetUserAsync(string email);
    Task<List<User>> GetAllUsersAsync();
    Task<int> AddUserAsync(User newUser);
    Task<List<Subject>> GetAllSubjectsFromUserAsync(int userID);
    Task<List<Subject>> GetAllSubjectsFromUserAsync(string email);
    Task UpdateUserAsync(User user);
    Task DeleteUserAsync(int userId);
    Task<List<User>> GetUsersRegisteredAfterAsync(DateTime fromTime);
}
