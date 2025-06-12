public interface IJwtService
{
    string GenerateJwtTokenAsync(UserDTO userDTO, bool isRefreshToken = false);
    Task<UserDTO> ValidateJwtTokenAsync(string token);
}
