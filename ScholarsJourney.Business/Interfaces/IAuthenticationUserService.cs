public interface IAuthenticationUserService
{
    Task<User?> GetUserObjectAsync(string userEmail);
}
