using System.ComponentModel.DataAnnotations;

namespace ScholarsJourney.Presentation.Models
{
    public class RegisterViewModel
    {
        [MinLength(3, ErrorMessage = "Name must be at least 3 characters long")]
        [MaxLength(50, ErrorMessage = "Name must be maximum 50 characters long")]
        [Required(ErrorMessage = "Name is required")]
        public required string Name { get; set; }
        [MinLength(3, ErrorMessage = "Last name must be at least 3 characters long")]
        [MaxLength(50, ErrorMessage = "Last name must be maximum 50 characters long")]
        [Required(ErrorMessage = "Last name is required")]
        public required string LastName { get; set; }

        [MaxLength(50, ErrorMessage = "Email must be maximum 50 characters long")]
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address")]
        public required string Email { get; set; }

        [MinLength(3, ErrorMessage = "The password must be at least 3 characters long")]
        [Required(ErrorMessage = "Password is required")]
        public required string Password { get; set; }
    }
}
