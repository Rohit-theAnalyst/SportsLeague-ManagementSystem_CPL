
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SportsLeagueManagementSystem_CPL.Models;
using SportsLeagueManagementSystem_CPL.Data;

public class TeamsController : Controller
{
    private readonly CPLDbContext _context;

    public TeamsController(CPLDbContext context)
    {
        _context = context;
    }

    // GET: TEAMS
    public async Task<IActionResult> Index()    
    {
        try
        {
            return View(await _context.Teams.ToListAsync());
        }
        catch (InvalidOperationException ex)
        {
            // Database connection error
            ModelState.AddModelError("", "Unable to connect to the database. Please ensure SQL Server is running and accessible.");
            return View(new List<Team>());
        }
        catch (Microsoft.Data.SqlClient.SqlException ex)
        {
            // SQL-specific error
            ModelState.AddModelError("", "Database connection error: " + ex.Message);
            return View(new List<Team>());
        }
    }

    // GET: TEAMS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var team = await _context.Teams
            .FirstOrDefaultAsync(m => m.TeamId == id);
        if (team == null)
        {
            return NotFound();
        }

        return View(team);
    }

    // GET: TEAMS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: TEAMS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("TeamId,TeamName,CoachName")] Team team)
    {
        if (ModelState.IsValid)
        {
            _context.Add(team);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(team);
    }

    // GET: TEAMS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var team = await _context.Teams.FindAsync(id);
        if (team == null)
        {
            return NotFound();
        }
        return View(team);
    }

    // POST: TEAMS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("TeamId,TeamName,CoachName")] Team team)
    {
        if (id != team.TeamId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(team);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TeamExists(team.TeamId))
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
        return View(team);
    }

    // GET: TEAMS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var team = await _context.Teams
            .FirstOrDefaultAsync(m => m.TeamId == id);
        if (team == null)
        {
            return NotFound();
        }

        return View(team);
    }

    // POST: TEAMS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var team = await _context.Teams.FindAsync(id);
        if (team != null)
        {
            _context.Teams.Remove(team);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool TeamExists(int? teamid)
    {
        return _context.Teams.Any(e => e.TeamId == teamid);
    }
}
