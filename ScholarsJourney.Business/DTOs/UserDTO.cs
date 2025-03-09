using System.ComponentModel;

public class UserDTO
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string LastName { get; set; }
    public required string Email { get; set; }
    [DefaultValue(0)]
    public bool IsAdmin { get; set; }
}
