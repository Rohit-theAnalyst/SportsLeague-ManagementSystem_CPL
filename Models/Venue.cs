namespace SportsLeagueManagementSystem_CPL.Models
{
    public class Venue
    {
       public int VenueId { get; set; }

        public string VenueName { get; set; } = string.Empty;

        public string City { get; set; } = string.Empty;

        public int Capacity { get; set; }
    }
}
