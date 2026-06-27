
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SportsLeagueManagementSystem_CPL.Models
{
    public class TicketBooking
    {
        [Key]
           public int BookingId { get; set; }
           public int MatchId { get; set; }
        public string FanName { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public string CustomerEmail { get; set; } = string.Empty;
        public string TicketCategory { get; set; } = string.Empty;
        public string SeatNumber { get; set; } = string.Empty;
        public decimal TicketPrice { get; set; }
        public string BookingStatus { get; set; } = string.Empty;
        public DateTime BookingDate { get; set; } = DateTime.Now;
        public string Status { get; set; } = string.Empty;
        public int NumberOfTickets { get; set; }
        public decimal? PricePerTicket { get; set; }
        public decimal TotalPrice { get; set; }

        [ForeignKey("MatchId")]
        public Match? Match { get; set; } 
    }
}
