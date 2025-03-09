using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

public class User
{
    public int UserID { get; set; }

    [DefaultValue(0)]
    public bool IsAdmin { get; set; }
    [MaxLength(50)]
    public required string Name { get; set; }
    [MaxLength(50)]
    public required string LastName { get; set; }
    [MaxLength(50)]
    public required string Email { get; set; }
    public string? PasswordHash { get; set; }

    // Navigation properties for foreign keys
    public ICollection<Session>? Sessions { get; set; }
    public ICollection<Subject>? Subjects { get; set; }
}
