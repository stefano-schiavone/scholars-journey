public class Session
{
    public int SessionID { get; set; }
    public int SessionNumber { get; set; }
    public DateTime Time { get; set; }
    public int NumberOfBreaks { get; set; }
    public DateTime Date { get; set; }
    public required string Description { get; set; }

    // Foreign Key
    public int UserID { get; set; }
    public int SubjectID { get; set; }

    // Navigation properties for foreign key
    public required User User { get; set; }
    public required Subject Subject { get; set; }
}
