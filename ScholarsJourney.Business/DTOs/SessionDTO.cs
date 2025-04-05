using System.ComponentModel;

public class SessionDTO
{
    public int SessionID { get; set; }
    public required int SessionNumber { get; set; }
    public required TimeSpan Time { get; set; }
    public required int NumberOfBreaks { get; set; }
    public required DateTime Date { get; set; }
    public required string Description { get; set; }

    public int SubjectID { get; set; }
}
