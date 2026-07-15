using System.ComponentModel.DataAnnotations;
namespace SportsLeagueManagementSystem_CPL.Models
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Please enter User ID.")]
        [RegularExpression("^(?=.{5,}$)(?!\\s+$).*$", ErrorMessage = "User ID must be at least 5 characters long.")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter Password.")]
        [RegularExpression("^(?=.{5,}$)(?!\\s+$).*$", ErrorMessage = "Password must be at least 5 characters long.")]
        public string Password { get; set; } = string.Empty;

        public string Role { get; set; } = string.Empty;
    }
}
