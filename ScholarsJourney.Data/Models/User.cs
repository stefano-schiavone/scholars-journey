using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

[Index(nameof(Email), IsUnique = true)]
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

    public required DateTime RegistrationDate { get; set; }

    [DefaultValue("")]
    public string? PasswordHash { get; set; }

    // Navigation properties for foreign keys
    public ICollection<Subject> Subjects { get; set; } = new List<Subject>();
}
