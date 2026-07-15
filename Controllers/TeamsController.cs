
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using SportsLeagueManagementSystem_CPL.Models;
using SportsLeagueManagementSystem_CPL.Data;
using System.IO;

public class TeamsController : Controller
{
    private readonly CPLDbContext _context;
    private readonly IWebHostEnvironment _env;

    public TeamsController(CPLDbContext context, IWebHostEnvironment env)
    {
        _context = context;
        _env = env;
    }

    // GET: TEAMS
    public async Task<IActionResult> Index()
    {
        try
        {
            // Include Players so views can show player counts reliably
            var teams = await _context.Teams
                .Include(t => t.Players)
                .ToListAsync();

            return View(teams);
        }
        catch (InvalidOperationException)
        {
            ModelState.AddModelError("", "Unable to connect to the database. Please ensure SQL Server is running and accessible.");
            return View(new List<Team>());
        }
        catch (Microsoft.Data.SqlClient.SqlException ex)
        {
            // Log exception if logging is available (avoid unused variable warning)
            try { var _ = ex.Message; } catch { }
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
            .Include(t => t.Players)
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
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("TeamId,TeamName,CoachName,CaptainName,HomeGround")] Team team, IFormFile LogoFile)
    {
        if (ModelState.IsValid)
        {
            // Handle file upload if provided
            if (LogoFile != null && LogoFile.Length > 0)
            {
                var uploads = Path.Combine(_env.WebRootPath ?? "wwwroot", "uploads", "teams");
                Directory.CreateDirectory(uploads);
                var fileName = Path.GetFileName(LogoFile.FileName);
                var filePath = Path.Combine(uploads, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await LogoFile.CopyToAsync(stream);
                }
                // store relative path
                team.Logo = "/uploads/teams/" + fileName;
            }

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
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("TeamId,TeamName,CoachName,CaptainName,HomeGround")] Team team, IFormFile LogoFile)
    {
        if (id != team.TeamId)
        {
            return NotFound();
        }
        if (ModelState.IsValid)
        {
            try
            {
                var existing = await _context.Teams.FindAsync(id);
                if (existing == null) return NotFound();

                existing.TeamName = team.TeamName;
                existing.CoachName = team.CoachName;
                existing.CaptainName = team.CaptainName;
                existing.HomeGround = team.HomeGround;

                if (LogoFile != null && LogoFile.Length > 0)
                {
                    var uploads = Path.Combine(_env.WebRootPath ?? "wwwroot", "uploads", "teams");
                    Directory.CreateDirectory(uploads);
                    var fileName = Path.GetFileName(LogoFile.FileName);
                    var filePath = Path.Combine(uploads, fileName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await LogoFile.CopyToAsync(stream);
                    }
                    existing.Logo = "/uploads/teams/" + fileName;
                }

                _context.Update(existing);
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
            .Include(t => t.Players)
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
