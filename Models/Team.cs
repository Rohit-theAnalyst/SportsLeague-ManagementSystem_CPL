namespace SportsLeagueManagementSystem_CPL.Models
{
    public class Team
    {
        public int TeamId { get; set; }

        public string TeamName { get; set; } = string.Empty;

        public string TeamLogo { get; set; } = string.Empty;

        public string HomeGround { get; set; } = string.Empty;

        public string CoachName { get; set; } = string.Empty;
        public string CaptainName { get; set; } = string.Empty;

        public string OwnerName { get; set; } = string.Empty;

        public ICollection<Player>? Players { get; set; }
    }
}
