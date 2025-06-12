public class Accolade
{
    public int AccoladeID { get; set; }
    public required DateTime AwardedDate { get; set; }

    // Denormalized field to avoid big Joins
    // Otherwise every time I wanted to access the AccoladeImagePath I would have to do:
    // accolade.Subject.Milestone.AccoladeImagePath
    public required string AccoladeImagePath { get; set; }

    // Foreign Key
    public int SubjectID { get; set; }

    // Navigation Property
    public required Subject Subject { get; set; }
}
