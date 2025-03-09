using System.ComponentModel.DataAnnotations;

namespace ScholarsJourney.Presentation.Models
{
    public class RegisterViewModel
    {
        [MinLength(3)]
        [MaxLength(50)]
        [Required]
        public required string Name { get; set; }
        [MinLength(3)]
        [MaxLength(50)]
        [Required]
        public required string LastName { get; set; }

        [MaxLength(50)]
        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        public required string Email { get; set; }

        [MinLength(3)]
        [Required(ErrorMessage = "Password is required.")]
        public required string Password { get; set; }
    }
}
