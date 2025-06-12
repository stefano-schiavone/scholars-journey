using System.ComponentModel.DataAnnotations;

public class Milestone
{
    public int MilestoneID { get; set; }

    [MaxLength(200)]
    public required string Name { get; set; }
    public int Time { get; set; }
    public required string ImagePath { get; set; }
    public required string AccoladeImagePath { get; set; }

    // Navigation property for foreign keys
    public ICollection<Subject> Subjects { get; set; } = new List<Subject>();
}
