namespace ScholarsJourney.Presentation.Models
{
    public class SubjectViewModel
    {
        public List<SubjectDTO> Subjects { get; set; } = new List<SubjectDTO>();
        public List<SessionDTO>? SelectedSubjectSessions { get; set; }
        public int? SelectedSubjectID { get; set; }
    }
}
