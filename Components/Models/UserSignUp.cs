using System.ComponentModel.DataAnnotations;

namespace BlazorApp3.Models
{
    public class UserSignupModel
    {
        [Required]
        [StringLength(20, MinimumLength = 4)]
        public string Username { get; set; } = string.Empty;

        [Required]
        [StringLength(100, MinimumLength = 6)]
        public string Password { get; set; } = string.Empty;

        [Required]
        [Compare(nameof(Password), ErrorMessage = "Passwords do not match.")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
