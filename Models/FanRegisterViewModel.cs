using System.ComponentModel.DataAnnotations;

namespace SportsLeagueManagementSystem_CPL.Models
{
    public class FanRegisterViewModel
    {
        [Required(ErrorMessage = "Please enter User ID.")]
        [RegularExpression("^(?=.{5,}$)(?!\\s+$).*$", ErrorMessage = "User ID must be at least 5 characters long.")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter Password.")]
        [RegularExpression("^(?=.{5,}$)(?!\\s+$).*$", ErrorMessage = "Password must be at least 5 characters long.")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please confirm Password.")]
        [Compare("Password", ErrorMessage = "Passwords do not match.")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
