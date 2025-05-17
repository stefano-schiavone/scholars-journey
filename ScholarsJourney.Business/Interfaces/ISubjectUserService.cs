public interface ISubjectUserService
{
    Task<User?> GetUserObjectAsync(int userId);
}
