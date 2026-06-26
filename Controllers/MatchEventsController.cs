
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SportsLeagueManagementSystem_CPL.Models;
using SportsLeagueManagementSystem_CPL.Data;

public class MatchEventsController : Controller
{
    private readonly CPLDbContext _context;

    public MatchEventsController(CPLDbContext context)
    {
        _context = context;
    }

    // GET: MATCHEVENTS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.MatchEvents.ToListAsync());
    }

    // GET: MATCHEVENTS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var matchevent = await _context.MatchEvents
            .FirstOrDefaultAsync(m => m.EventId == id);
        if (matchevent == null)
        {
            return NotFound();
        }

        return View(matchevent);
    }

    // GET: MATCHEVENTS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: MATCHEVENTS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("EventId,MatchId,EventMinute,EventType,PlayerId,EventDescription,Match")] MatchEvent matchevent)
    {
        if (ModelState.IsValid)
        {
            _context.Add(matchevent);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(matchevent);
    }

    // GET: MATCHEVENTS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var matchevent = await _context.MatchEvents.FindAsync(id);
        if (matchevent == null)
        {
            return NotFound();
        }
        return View(matchevent);
    }

    // POST: MATCHEVENTS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("EventId,MatchId,EventMinute,EventType,PlayerId,EventDescription,Match")] MatchEvent matchevent)
    {
        if (id != matchevent.EventId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(matchevent);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!MatchEventExists(matchevent.EventId))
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
        return View(matchevent);
    }

    // GET: MATCHEVENTS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var matchevent = await _context.MatchEvents
            .FirstOrDefaultAsync(m => m.EventId == id);
        if (matchevent == null)
        {
            return NotFound();
        }

        return View(matchevent);
    }

    // POST: MATCHEVENTS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var matchevent = await _context.MatchEvents.FindAsync(id);
        if (matchevent != null)
        {
            _context.MatchEvents.Remove(matchevent);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool MatchEventExists(int? eventid)
    {
        return _context.MatchEvents.Any(e => e.EventId == eventid);
    }
}
