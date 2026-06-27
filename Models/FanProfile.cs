 using System.ComponentModel.DataAnnotations;
namespace SportsLeagueManagementSystem_CPL.Models
{
    public class FanProfile
    {
        [Key]
        public int FanId { get; set; }

        [Required]
        public string FanName { get; set; } = string.Empty;

        public int FavouriteTeamId { get; set; }

        public int LoyalityPoints { get; set; }

        public int RewardPoints { get; set; }

        public string MembershipStatus { get; set; } = "Regular";

        public string MembershipLevel { get; set; } = "Standard";

        public DateTime MemberSince { get; set; } = DateTime.Now;

        public string FanEmail { get; set; } = string.Empty;

        public string FanPhoneNumber { get; set; } = string.Empty;

        public string FavoriteTeam { get; set; } = string.Empty;
    }

    
}
