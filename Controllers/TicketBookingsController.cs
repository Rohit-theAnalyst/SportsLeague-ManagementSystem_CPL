
using Microsoft.AspNetCore.Mvc;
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
    public async Task<IActionResult> Create([Bind("BookingId,MatchId,FanName,TicketCategory,SeatNumber,TicketPrice,BookingStatus,Match")] TicketBooking ticketbooking)
    {
        if (ModelState.IsValid)
        {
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

        var ticketbooking = await _context.TicketBookings.FindAsync(id);
        if (ticketbooking == null)
        {
            return NotFound();
        }
        ViewData["MatchId"] = new SelectList(_context.Matches
                                             .Include(m => m.Team1)
                                             .Include(m => m.Team2)
                                             .ToList(),
                                             "MatchId",
                                             "MatchDisplay",
                                             ticketbooking.MatchId);

        return View(ticketbooking);
    }

    // POST: TICKETBOOKINGS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("BookingId,MatchId,FanName,TicketCategory,SeatNumber,TicketPrice,BookingStatus,Match")] TicketBooking ticketbooking)
    {
        if (id != ticketbooking.BookingId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(ticketbooking);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TicketBookingExists(ticketbooking.BookingId))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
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
