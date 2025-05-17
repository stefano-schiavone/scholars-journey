namespace ScholarsJourney.Presentation.Models;

public class SubjectViewModel
{
    public List<SubjectDTO> Subjects { get; set; } = new List<SubjectDTO>();
    public List<SessionDTO>? SelectedSubjectSessions { get; set; }
    public int? SelectedSubjectID { get; set; }
    public int MilestoneTime { get; set; }
    public string? MilestoneName { get; set; }
    public double ProgressPercentage { get; set; } = 0.0;
    public string ImagePath { get; set; } = "";
    public List<MilestoneDTO> AllMilestones { get; set; } = new List<MilestoneDTO>();
}
