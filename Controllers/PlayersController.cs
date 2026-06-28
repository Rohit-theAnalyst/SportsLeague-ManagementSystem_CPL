
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SportsLeagueManagementSystem_CPL.Models;
using SportsLeagueManagementSystem_CPL.Data;

public class PlayersController : Controller
{
    private readonly CPLDbContext _context;

    public PlayersController(CPLDbContext context)
    {
        _context = context;
    }

    // GET: PLAYERS
    public async Task<IActionResult> Index(int? teamId)
    {
        // Pass teams list for filter dropdown
        ViewBag.Teams = new SelectList(_context.Teams, "TeamId", "TeamName");
        ViewBag.SelectedTeamId = teamId;

        var query = _context.Players.Include(p => p.Team).AsQueryable();
        if (teamId.HasValue)
        {
            query = query.Where(p => p.TeamId == teamId.Value);
        }

        return View(await query.ToListAsync());
    }

    // GET: PLAYERS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var player = await _context.Players
            .Include(p => p.Team)
            .FirstOrDefaultAsync(m => m.PlayerId == id);
        if (player == null)
        {
            return NotFound();
        }

        return View(player);
    }

    // GET: PLAYERS/Create
    public IActionResult Create()
    {
        ViewBag.Teams = new SelectList(_context.Teams, "TeamId", "TeamName");
        ViewData["Position"] = new SelectList(new[]
   {
       "Batsman",
       "Bowler",
       "All-Rounder",
       "Wicket Keeper"
   });
        ViewData["BattingStyle"] = new SelectList(new[]
        {
       "Right Hand Bat",
       "Left Hand Bat"
   });
        ViewData["BowlingStyle"] = new SelectList(new[]
        {
       "Right Arm Fast",
       "Left Arm Fast",
       "Right Arm Spin",
       "Left Arm Spin"
   });
        ViewData["PlayerStatus"] = new SelectList(new[]
        {
       "Active",
       "Injured",
       "Suspended",
       "Retired"
   });

        return View();
    }

    // POST: PLAYERS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("PlayerId,TeamId,PlayerName,Age,Nationality,JerseyNumber,Position,Role,BattingStyle,BowlingStyle,ContractValue,ContractStartDate,ContractEndDate,PlayerStatus")] Player player)
    {
        if (ModelState.IsValid)
        {
            _context.Add(player);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        ViewBag.Teams = new SelectList(_context.Teams, "TeamId", "TeamName", player.TeamId);

        return View(player);
    }

    // GET: PLAYERS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var player = await _context.Players.FindAsync(id);
        if (player == null)
        {
            return NotFound();
        }
        ViewBag.Teams = new SelectList(_context.Teams,
                                            "TeamId",
                                            "TeamName",
                                            player.TeamId);

        return View(player);
    }

    // POST: PLAYERS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("PlayerId,TeamId,PlayerName,Age,Nationality,JerseyNumber,Position,Role,BattingStyle,BowlingStyle,ContractValue,ContractStartDate,ContractEndDate,PlayerStatus")] Player player)
    {
        if (id != player.PlayerId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(player);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PlayerExists(player.PlayerId))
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
        ViewBag.Teams = new SelectList(_context.Teams,
                                          "TeamId",
                                          "TeamName",
                                          player.TeamId);

        return View(player);
    }

    // GET: PLAYERS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var player = await _context.Players
            .FirstOrDefaultAsync(m => m.PlayerId == id);
        if (player == null)
        {
            return NotFound();
        }

        return View(player);
    }

    // POST: PLAYERS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var player = await _context.Players.FindAsync(id);
        if (player != null)
        {
            _context.Players.Remove(player);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool PlayerExists(int? playerid)
    {
        return _context.Players.Any(e => e.PlayerId == playerid);
    }
}
