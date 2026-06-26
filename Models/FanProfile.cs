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

        public  string MembershipStatus { get; set; } = "Regular";

        public DateTime MemberSince { get; set; } = DateTime.Now;
    } 

    
}
