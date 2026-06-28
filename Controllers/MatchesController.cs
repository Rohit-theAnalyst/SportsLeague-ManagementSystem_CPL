
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SportsLeagueManagementSystem_CPL.Data;
using SportsLeagueManagementSystem_CPL.Models;

namespace SportsLeagueManagementSystem_CPL.Controllers
{
    public class MatchesController : Controller
    {
        private readonly CPLDbContext _context;

        public MatchesController(CPLDbContext context)
        {
            _context = context;
        }

        // GET: MATCHS
        public async Task<IActionResult> Index()
        {
            return View(await _context.Matches
                            .Include(m => m.Team1)
                            .Include(m => m.Team2)
                            .Include(m => m.Venue)
                             .ToListAsync());
        }

        // GET: MATCHS/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var match = await _context.Matches
                .Include(m => m.Team1)
                .Include(m => m.Team2)
                .Include(m => m.Venue)
                .FirstOrDefaultAsync(m => m.MatchId == id);
            if (match == null)
            {
                return NotFound();
            }

            return View(match);
        }

        // GET: MATCHS/Create
        public IActionResult Create()
        {
            ViewBag.HomeTeamId = new SelectList(_context.Teams, "TeamId", "TeamName");
            ViewBag.AwayTeamId = new SelectList(_context.Teams, "TeamId", "TeamName");
            ViewBag.VenueId = new SelectList(_context.Venues, "VenueId", "VenueName");

            return View();
        }

        // POST: MATCHS/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("MatchId,Team1Id,Team2Id,VenueId,MatchDate,Status,Result")] Match match)
        {
            // combine separate date and time inputs if provided
            var dateOnly = Request.Form["MatchDateOnly"].FirstOrDefault();
            var timeOnly = Request.Form["MatchTimeOnly"].FirstOrDefault();
            if (!string.IsNullOrEmpty(dateOnly))
            {
                DateTime datePart;
                if (DateTime.TryParse(dateOnly, out datePart))
                {
                    if (!string.IsNullOrEmpty(timeOnly) && TimeSpan.TryParse(timeOnly, out var timePart))
                    {
                        match.MatchDate = datePart.Date + timePart;
                    }
                    else
                    {
                        match.MatchDate = datePart.Date;
                    }
                }
            }

            if (ModelState.IsValid)
            {
                _context.Add(match);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            // repopulate ViewBags for redisplay
            ViewBag.HomeTeamId = new SelectList(_context.Teams, "TeamId", "TeamName", match.Team1Id);
            ViewBag.AwayTeamId = new SelectList(_context.Teams, "TeamId", "TeamName", match.Team2Id);
            ViewBag.VenueId = new SelectList(_context.Venues, "VenueId", "VenueName", match.VenueId);

            return View(match);
        }

        // GET: MATCHS/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var match = await _context.Matches.FindAsync(id);
            if (match == null)
            {
                return NotFound();
            }
            ViewBag.HomeTeamId = new SelectList(_context.Teams, "TeamId", "TeamName", match.Team1Id);
            ViewBag.AwayTeamId = new SelectList(_context.Teams, "TeamId", "TeamName", match.Team2Id);
            ViewBag.VenueId = new SelectList(_context.Venues, "VenueId", "VenueName", match.VenueId);
            ViewData["Status"] = new SelectList(new[]
            {
                "Scheduled",
                "Live",
                "Completed"
            }, match.Status);
            return View(match);
        }

        // POST: MATCHS/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int? id, [Bind("MatchId,Team1Id,Team2Id,VenueId,MatchDate,Status,Result")] Match match)
        {
            if (id != match.MatchId)
            {
                return NotFound();
            }

            // combine separate date/time fields if present
            var dateOnly = Request.Form["MatchDateOnly"].FirstOrDefault();
            var timeOnly = Request.Form["MatchTimeOnly"].FirstOrDefault();
            if (!string.IsNullOrEmpty(dateOnly))
            {
                DateTime datePart;
                if (DateTime.TryParse(dateOnly, out datePart))
                {
                    if (!string.IsNullOrEmpty(timeOnly) && TimeSpan.TryParse(timeOnly, out var timePart))
                    {
                        match.MatchDate = datePart.Date + timePart;
                    }
                    else
                    {
                        match.MatchDate = datePart.Date;
                    }
                }
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(match);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MatchExists(match.MatchId))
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
            ViewBag.HomeTeamId = new SelectList(_context.Teams, "TeamId", "TeamName", match.Team1Id);
            ViewBag.AwayTeamId = new SelectList(_context.Teams, "TeamId", "TeamName", match.Team2Id);
            ViewBag.VenueId = new SelectList(_context.Venues, "VenueId", "VenueName", match.VenueId);
            ViewData["Status"] = new SelectList(new List<string>
            {
                "Scheduled",
                "Live",
                "Completed"
            }, match.Status);
            return View(match);
        }

        // GET: MATCHS/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var match = await _context.Matches
                .FirstOrDefaultAsync(m => m.MatchId == id);
            if (match == null)
            {
                return NotFound();
            }

            return View(match);
        }

        // POST: MATCHS/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int? id)
        {
            var match = await _context.Matches.FindAsync(id);
            if (match != null)
            {
                _context.Matches.Remove(match);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool MatchExists(int? matchid)
        {
            return _context.Matches.Any(e => e.MatchId == matchid);
        }
    }
}
