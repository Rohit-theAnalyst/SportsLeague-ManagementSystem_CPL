using SportsLeagueManagementSystem_CPL.Models;

namespace SportsLeagueManagementSystem_CPL.Models
{
    public class Player
    {

        public int PlayerId { get; set; }

        public int TeamId { get; set; }

        public string PlayerName { get; set; } = string.Empty;
        
        public int Age { get; set; }

        public string Nationality { get; set; }= string.Empty;

        public int JerseyNumber { get; set; }

        public string Position { get; set; } = string.Empty;

        public string Role { get; set; } = string.Empty;

        public string BattingStyle { get; set; } = string.Empty;

        public string BowlingStyle { get; set; } = string.Empty;

        public decimal ContractValue { get; set; }

        public DateTime ContractStartDate { get; set; }

        public DateTime ContractEndDate { get; set; }

        public string PlayerStatus { get; set; } = string.Empty;

        public Team? Team { get; set; }













    }
}
