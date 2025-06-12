public class SubjectDTO
{
    public int SubjectID { get; set; }
    public required string Title { get; set; }
    public required int UserID { get; set; }
    public required int MilestoneID { get; set; }
    public required double ProgressPercentage { get; set; } = 0.0;
    public bool IsCompleted { get; set; } = false;
}
