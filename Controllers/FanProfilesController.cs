
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SportsLeagueManagementSystem_CPL.Models;
using SportsLeagueManagementSystem_CPL.Data;

public class FanProfilesController : Controller
{
    private readonly CPLDbContext _context;

    public FanProfilesController(CPLDbContext context)
    {
        _context = context;
    }

    // GET: FANPROFILES
    public async Task<IActionResult> Index()    
    {
        return View(await _context.FanProfiles.ToListAsync());
    }

    // GET: FANPROFILES/Details/5
    public async Task<IActionResult> Details(int? fanid)
    {
        if (fanid == null)
        {
            return NotFound();
        }

        var fanprofile = await _context.FanProfiles
            .FirstOrDefaultAsync(m => m.FanId == fanid);
        if (fanprofile == null)
        {
            return NotFound();
        }

        return View(fanprofile);
    }

    // GET: FANPROFILES/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: FANPROFILES/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("FanId,FanName,FavouriteTeamId,LoyalityPoints,MembershipStatus,MemberSince")] FanProfile fanprofile)
    {
        if (ModelState.IsValid)
        {
            _context.Add(fanprofile);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(fanprofile);
    }

    // GET: FANPROFILES/Edit/5
    public async Task<IActionResult> Edit(int? fanid)
    {
        if (fanid == null)
        {
            return NotFound();
        }

        var fanprofile = await _context.FanProfiles.FindAsync(fanid);
        if (fanprofile == null)
        {
            return NotFound();
        }
        return View(fanprofile);
    }

    // POST: FANPROFILES/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? fanid, [Bind("FanId,FanName,FavouriteTeamId,LoyalityPoints,MembershipStatus,MemberSince")] FanProfile fanprofile)
    {
        if (fanid != fanprofile.FanId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(fanprofile);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!FanProfileExists(fanprofile.FanId))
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
        return View(fanprofile);
    }

    // GET: FANPROFILES/Delete/5
    public async Task<IActionResult> Delete(int? fanid)
    {
        if (fanid == null)
        {
            return NotFound();
        }

        var fanprofile = await _context.FanProfiles
            .FirstOrDefaultAsync(m => m.FanId == fanid);
        if (fanprofile == null)
        {
            return NotFound();
        }

        return View(fanprofile);
    }

    // POST: FANPROFILES/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? fanid)
    {
        var fanprofile = await _context.FanProfiles.FindAsync(fanid);
        if (fanprofile != null)
        {
            _context.FanProfiles.Remove(fanprofile);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool FanProfileExists(int? fanid)
    {
        return _context.FanProfiles.Any(e => e.FanId == fanid);
    }
}
