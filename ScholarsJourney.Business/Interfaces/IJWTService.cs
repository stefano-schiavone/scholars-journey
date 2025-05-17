public interface IJwtService
{
    Task<string> GenerateJwtTokenAsync(UserDTO userDTO);
    Task<UserDTO> ValidateJwtTokenAsync(string token);
}
