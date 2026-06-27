using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SportsLeagueManagementSystem_CPL.Models
{
    public class MatchEvent
    {
        [Key]
        public int EventId { get; set; }

        public int MatchEventId { get; set; }

        [ForeignKey("Match")]
        public int MatchId { get; set; }    

        public int EventMinute { get; set; }    

        public string EventType { get; set; } = string.Empty;   

        public int PlayerId { get; set; }

        public string EventDescription { get; set; } = string.Empty;

        public Match? Match { get; set; }

        public Player? Player { get; set; }
    }
}
