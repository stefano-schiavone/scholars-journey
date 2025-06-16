using System.ComponentModel.DataAnnotations;

public class AdminUserInputModel
{
    [Required]
    public required int UserID { get; set; }

    [Required]
    public required string Name { get; set; }

    [Required]
    public required string LastName { get; set; }

    [Required]
    public required string Email { get; set; }

    [Required]
    public required bool IsAdmin { get; set; }

    [Required]
    public required string ActionType { get; set; }
}
