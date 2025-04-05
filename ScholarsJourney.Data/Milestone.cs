using System.ComponentModel.DataAnnotations;

public class Milestone
{
    public int MilestoneID { get; set; }

    [MaxLength(200)]
    public required string Name { get; set; }
    public TimeSpan Time { get; set; }

    // Navigation property for foreign keys
    public ICollection<Subject> Subjects { get; set; } = new List<Subject>();
}
