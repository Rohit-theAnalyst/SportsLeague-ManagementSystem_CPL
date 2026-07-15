
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SportsLeagueManagementSystem_CPL.Models
{
    public class TicketBooking
    {
        [Key]
           public int BookingId { get; set; }
           [Range(1, int.MaxValue, ErrorMessage = "Please select a match.")]
           public int MatchId { get; set; }
        public string FanName { get; set; } = string.Empty;
        [Required(ErrorMessage = "Customer name is required.")]
        [MinLength(3, ErrorMessage = "Customer name must contain only letters and spaces.")]
        [RegularExpression(@"^[A-Za-z ]+$", ErrorMessage = "Customer name must contain only letters and spaces.")]
        public string CustomerName { get; set; } = string.Empty;
        [Required(ErrorMessage = "Customer email is required.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        public string CustomerEmail { get; set; } = string.Empty;
        public string TicketCategory { get; set; } = string.Empty;
        [Required(ErrorMessage = "Seat number is required.")]
        public string SeatNumber { get; set; } = string.Empty;
        public decimal TicketPrice { get; set; }
        public string BookingStatus { get; set; } = string.Empty;
        public DateTime BookingDate { get; set; } = DateTime.Now;
        public string Status { get; set; } = string.Empty;
        [Range(1,10, ErrorMessage = "Number of tickets must be between 1 and 10.")]
        public int NumberOfTickets { get; set; }
        public decimal? PricePerTicket { get; set; }
        public decimal TotalPrice { get; set; }

        [ForeignKey("MatchId")]
        public Match? Match { get; set; } 
        [Required(ErrorMessage = "Please select a payment method.")]
        public string PaymentMethod { get; set; } = string.Empty;
    }
}
