
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SportsLeagueManagementSystem_CPL.Models;
using SportsLeagueManagementSystem_CPL.Data;

public class TicketBookingsController : Controller
{
    private readonly CPLDbContext _context;

    public TicketBookingsController(CPLDbContext context)
    {
        _context = context;
    }

    // GET: TICKETBOOKINGS
    public async Task<IActionResult> Index()
    {
        var bookings = await _context.TicketBookings
            .Include(t => t.Match)
                .ThenInclude(m => m.Team1)
            .Include(t => t.Match)
                .ThenInclude(m => m.Team2)
            .ToListAsync();
        return View(bookings);
    }

    // GET: TICKETBOOKINGS/Details/5
    public async Task<IActionResult> Details(int?id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var ticketbooking = await _context.TicketBookings
            .FirstOrDefaultAsync(m => m.BookingId == id);
        if (ticketbooking == null)
        {
            return NotFound();
        }

        return View(ticketbooking);
    }

    // GET: TICKETBOOKINGS/Create
    public IActionResult Create()
    {
        ViewBag.MatchId = new SelectList(
            _context.Matches
                .Include(m => m.Team1)
                .Include(m => m.Team2)
                .Select(m => new { m.MatchId, MatchName = m.Team1.TeamName + " vs " + m.Team2.TeamName }),
            "MatchId",
            "MatchName");

        ViewBag.TicketCategory = new SelectList(new[]
        {
            "GENERAL",
            "PREMIUM",
            "VIP",
            "BOX"

        });

        ViewBag.BookingStatus = new SelectList(new[]
        {
            "CONFIRMED",
            "CANCELLED",
            "USED",
            "REFUNDED"
        });
        
        return View();
    }

    // POST: TICKETBOOKINGS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("BookingId,MatchId,FanName,TicketCategory,SeatNumber,TicketPrice,BookingStatus,Match,NumberOfTickets,PricePerTicket,TotalPrice,CustomerName,CustomerEmail,PaymentMethod")] TicketBooking ticketbooking)
    {
        // Server-side validations
        // Payment method allowed values
        var allowedPayments = new[] { "Cash", "UPI", "Card", "Net Banking" };
        if (string.IsNullOrWhiteSpace(ticketbooking.PaymentMethod) || !allowedPayments.Contains(ticketbooking.PaymentMethod))
        {
            ModelState.AddModelError("PaymentMethod", "Please select a payment method.");
        }

        // Match selection (MatchId has Range validation attribute)

        // Seat number: must be numeric > 0
        if (string.IsNullOrWhiteSpace(ticketbooking.SeatNumber) || !int.TryParse(ticketbooking.SeatNumber, out var seatNum) || seatNum <= 0)
        {
            ModelState.AddModelError("SeatNumber", "Seat number must be a positive integer.");
        }
        else
        {
            // Duplicate seat check for the same match
            var exists = _context.TicketBookings.Any(b => b.MatchId == ticketbooking.MatchId && b.SeatNumber == ticketbooking.SeatNumber);
            if (exists)
            {
                ModelState.AddModelError("SeatNumber", "Seat number already booked. Please select another seat.");
            }
        }

        // NumberOfTickets validated via attribute Range

        // Recalculate price per ticket and total price server-side to prevent tampering
        decimal pricePerTicket = 0m;
        switch ((ticketbooking.TicketCategory ?? string.Empty).ToUpper())
        {
            case "PREMIUM": pricePerTicket = 1500m; break;
            case "VIP": pricePerTicket = 3000m; break;
            case "BOX": pricePerTicket = 5000m; break;
            default: pricePerTicket = 800m; break; // General
        }
        ticketbooking.PricePerTicket = pricePerTicket;
        ticketbooking.TotalPrice = pricePerTicket * (ticketbooking.NumberOfTickets <= 0 ? 1 : ticketbooking.NumberOfTickets);

        if (ModelState.IsValid)
        {
            // Force BookingStatus to Confirmed when creating via agent UI
            ticketbooking.BookingStatus = "Confirmed";
            _context.Add(ticketbooking);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        ViewBag.MatchId = new SelectList(
            _context.Matches
                .Include(m => m.Team1)
                .Include(m => m.Team2)
                .Select(m => new { m.MatchId, MatchName = m.Team1.TeamName + " vs " + m.Team2.TeamName }),
            "MatchId",
            "MatchName",
            ticketbooking.MatchId);
        return View(ticketbooking);
    }

    // GET: TICKETBOOKINGS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }
        var ticketbooking = await _context.TicketBookings
            .Include(t => t.Match)
                .ThenInclude(m => m.Team1)
            .Include(t => t.Match)
                .ThenInclude(m => m.Team2)
            .FirstOrDefaultAsync(t => t.BookingId == id);
        if (ticketbooking == null)
        {
            return NotFound();
        }
        ViewBag.MatchId = new SelectList(
            _context.Matches
                .Include(m => m.Team1)
                .Include(m => m.Team2)
                .Select(m => new { m.MatchId, MatchName = m.Team1.TeamName + " vs " + m.Team2.TeamName }),
            "MatchId",
            "MatchName",
            ticketbooking.MatchId);

        return View(ticketbooking);
    }

    // POST: TICKETBOOKINGS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("BookingId,MatchId,FanName,TicketCategory,SeatNumber,TicketPrice,BookingStatus,Match,NumberOfTickets,PricePerTicket,TotalPrice,CustomerName,CustomerEmail,PaymentMethod")] TicketBooking ticketbooking)
    {
        if (id != ticketbooking.BookingId)
        {
            return NotFound();
        }
        // Additional server-side validations
        var allowedPayments = new[] { "Cash", "UPI", "Card", "Net Banking" };
        if (string.IsNullOrWhiteSpace(ticketbooking.PaymentMethod) || !allowedPayments.Contains(ticketbooking.PaymentMethod))
        {
            ModelState.AddModelError("PaymentMethod", "Please select a payment method.");
        }

        // Seat number numeric > 0
        if (string.IsNullOrWhiteSpace(ticketbooking.SeatNumber) || !int.TryParse(ticketbooking.SeatNumber, out var seatNum) || seatNum <= 0)
        {
            ModelState.AddModelError("SeatNumber", "Seat number must be a positive integer.");
        }
        else
        {
            var dup = _context.TicketBookings.Any(b => b.MatchId == ticketbooking.MatchId && b.SeatNumber == ticketbooking.SeatNumber && b.BookingId != ticketbooking.BookingId);
            if (dup)
            {
                ModelState.AddModelError("SeatNumber", "Seat number already booked. Please select another seat.");
            }
        }

        if (!ModelState.IsValid)
        {
            // repopulate match list and return
            ViewBag.MatchId = new SelectList(
                _context.Matches
                    .Include(m => m.Team1)
                    .Include(m => m.Team2)
                    .Select(m => new { m.MatchId, MatchName = m.Team1.TeamName + " vs " + m.Team2.TeamName }),
                "MatchId",
                "MatchName",
                ticketbooking.MatchId);
            return View(ticketbooking);
        }

        // Retrieve existing entity, update only editable fields to avoid clobbering navigation properties
        var existing = await _context.TicketBookings.FindAsync(id);
        if (existing == null) return NotFound();

        // Update editable properties
        existing.MatchId = ticketbooking.MatchId;
        existing.CustomerName = ticketbooking.CustomerName;
        existing.CustomerEmail = ticketbooking.CustomerEmail;
        existing.TicketCategory = ticketbooking.TicketCategory;
        existing.NumberOfTickets = ticketbooking.NumberOfTickets;

        // Recalculate price per ticket based on category if not provided
        decimal pricePerTicket = ticketbooking.PricePerTicket ?? 0m;
        if (ticketbooking.PricePerTicket == null || pricePerTicket == 0m)
        {
            // pricing scheme consistent with client-side
            switch ((ticketbooking.TicketCategory ?? string.Empty).ToUpper())
            {
                case "PREMIUM": pricePerTicket = 1500m; break;
                case "VIP": pricePerTicket = 3000m; break;
                case "BOX": pricePerTicket = 5000m; break;
                default: pricePerTicket = 800m; break;
            }
        }
        existing.PricePerTicket = pricePerTicket;
        existing.TotalPrice = pricePerTicket * (ticketbooking.NumberOfTickets <= 0 ? 1 : ticketbooking.NumberOfTickets);

        existing.PaymentMethod = ticketbooking.PaymentMethod;
        existing.SeatNumber = ticketbooking.SeatNumber;

        try
        {
            _context.Update(existing);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!TicketBookingExists(existing.BookingId))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        // On success, show update popup then redirect from view
        ViewBag.BookingUpdated = true;
        ViewBag.MatchId = new SelectList(
                _context.Matches
                    .Include(m => m.Team1)
                    .Include(m => m.Team2)
                    .Select(m => new { m.MatchId, MatchName = m.Team1.TeamName + " vs " + m.Team2.TeamName }),
                "MatchId",
                "MatchName",
                existing.MatchId);
        return View(existing);
    }

    // GET: TICKETBOOKINGS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var ticketbooking = await _context.TicketBookings
            .FirstOrDefaultAsync(m => m.BookingId == id);
        if (ticketbooking == null)
        {
            return NotFound();
        }

        return View(ticketbooking);
    }

    // POST: TICKETBOOKINGS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var ticketbooking = await _context.TicketBookings.FindAsync(id);
        if (ticketbooking != null)
        {
            _context.TicketBookings.Remove(ticketbooking);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool TicketBookingExists(int? bookingid)
    {
        return _context.TicketBookings.Any(e => e.BookingId == bookingid);
    }
}
