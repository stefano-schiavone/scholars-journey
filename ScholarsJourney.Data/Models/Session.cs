public class Session
{
    public int SessionID { get; set; }
    public int SessionNumber { get; set; }
    public long TimeInSeconds { get; set; }
    public int NumberOfBreaks { get; set; }
    public DateTime Date { get; set; }
    public required string Description { get; set; }
    public required DateTime CreationDate { get; set; }

    // Foreign Key
    public int SubjectID { get; set; }

    // Navigation properties for foreign key
    public required Subject Subject { get; set; }
}
