using System.ComponentModel.DataAnnotations;

public class Milestone
{
    public int MilestoneID { get; set; }
    [MaxLength(200)]
    public required string Name { get; set; }
    public DateTime Time { get; set; }

    // Navigation property for foreign keys
    public required ICollection<Subject> Subjects { get; set; }
}
