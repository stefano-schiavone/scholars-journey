public class SessionInputModel
{
    public required int SubjectID { get; set; }
    public required long TimeInSeconds { get; set; }
    public required string Description { get; set; }
    public required int NumberOfBreaks { get; set; }
    public required bool IsCompleted { get; set; } = false;
}

