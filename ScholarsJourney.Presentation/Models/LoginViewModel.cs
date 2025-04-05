using System.ComponentModel.DataAnnotations;

namespace ScholarsJourney.Presentation.Models
{
    public class LoginViewModel
    {
        [MaxLength(50, ErrorMessage = "Email must be maximum 50 characters long")]
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address")]
        public required string Email { get; set; }

        [MinLength(3, ErrorMessage = "Password must be at least 3 characters long")]
        [Required(ErrorMessage = "Password is required")]
        public required string Password { get; set; }
    }
}
