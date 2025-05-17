using System.ComponentModel.DataAnnotations;

public class Subject
{
    public int SubjectID { get; set; }

    [MaxLength(50)]
    public required string Title { get; set; }
    public required DateTime CreationDate { get; set; }

    // Foreign Keys
    public int UserID { get; set; }
    public int MilestoneID { get; set; }

    // Navigation properties for foreign key relationships
    public required User User { get; set; }
    public required Milestone Milestone { get; set; }

    // Navigation property for the Session (one-to-many)
    public ICollection<Session> Sessions { get; set; } = new List<Session>();
}
