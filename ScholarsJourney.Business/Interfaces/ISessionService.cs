public class SessionServiceResponse
{
    public bool Success { get; set; }
    public string? Message { get; set; }
}

public interface ISessionService
{
    Task<SessionServiceResponse> CreateSessionAsync(SessionDTO sessionDTO);
}
