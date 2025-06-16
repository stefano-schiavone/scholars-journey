public class AdminDashboardViewModel
{
    public List<string> MilestoneLabels { get; set; } = new List<string>();
    public List<int> MilestoneCounts { get; set; } = new List<int>();
    public List<int> NewUsers { get; set; } = new List<int> { 0, 0, 0 };
    public List<int> NewSubjects { get; set; } = new List<int> { 0, 0, 0 };
    public List<int> NewSessions { get; set; } = new List<int> { 0, 0, 0 };
}
