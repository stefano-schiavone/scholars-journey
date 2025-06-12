public class ProfileViewModel
{
    public UserDTO? User { get; set; } = null;
    public List<SubjectDTO> Subjects { get; set; } = new List<SubjectDTO>();
    public List<AccoladeDTO> Accolades { get; set; } = new List<AccoladeDTO>();

    public string? ErrorMessage { get; set; } = null;
}
