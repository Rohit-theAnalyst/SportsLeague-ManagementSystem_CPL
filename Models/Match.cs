using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;

namespace SportsLeagueManagementSystem_CPL.Models
{
    public class Match
    {

        
        public int MatchId { get; set; }
        public int Team1Id { get; set; }
        public Team? Team1 { get; set; }
        public int Team2Id { get; set; }

        public Team? Team2 { get; set; }
        public int VenueId { get; set; }

        public Venue? Venue { get; set; }
        public DateTime MatchDate { get; set; }
        public string Status { get; set; } = "Scheduled";
        public string Result { get; set; } = string.Empty;

        public string MatchDisplay
        {
            get
            {
                return $"{Team1?.TeamName} vs {Team2?.TeamName}";
            }
        }
        
    }
}
