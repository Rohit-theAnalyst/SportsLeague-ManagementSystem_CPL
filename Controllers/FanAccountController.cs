using Microsoft.AspNetCore.Mvc;
using SportsLeagueManagementSystem_CPL.Data;
using SportsLeagueManagementSystem_CPL.Models;

namespace SportsLeagueManagementSystem_CPL.Controllers
{
    public class FanAccountController : Controller
    {
        private readonly CPLDbContext _db;
        private readonly SportsLeagueManagementSystem_CPL.Services.FanAccountStore _store;

        public FanAccountController(CPLDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            var path = Path.Combine(env.ContentRootPath, "App_Data", "fan_accounts.json");
            _store = new SportsLeagueManagementSystem_CPL.Services.FanAccountStore(path);
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(FanRegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // Ensure unique username across file store
            if (_store.Exists(model.Username) || _db.FanProfiles.Any(f => f.FanEmail == model.Username))
            {
                ModelState.AddModelError(string.Empty, "User ID already exists.");
                return View(model);
            }

            // Save hashed credentials to file-backed store
            var added = _store.Add(model.Username, model.Password);
            if (!added)
            {
                ModelState.AddModelError(string.Empty, "User ID already exists.");
                return View(model);
            }

            // Also create a minimal FanProfile record for existing fan listings (optional)
            var fan = new FanProfile
            {
                FanName = model.Username,
                FanEmail = model.Username,
                MemberSince = DateTime.Now
            };
            _db.FanProfiles.Add(fan);
            _db.SaveChanges();

            TempData["RegistrationSuccess"] = "Registration successful. Please login.";
            return RedirectToAction("Login", "Account");
        }

        [HttpGet]
        public IActionResult Home()
        {
            // Redirect to Fan Dashboard view which uses the main site layout
            return RedirectToAction("Dashboard");
        }

        [HttpGet]
        public IActionResult Dashboard()
        {
            // Ensure user is a Fan (session check)
            var role = HttpContext.Session.GetString("UserRole") ?? string.Empty;
            if (!string.Equals(role, "Fan", StringComparison.OrdinalIgnoreCase))
            {
                return RedirectToAction("Login", "Account");
            }
            ViewData["Title"] = "Fan Dashboard";
            return View("Dashboard");
        }
    }
}
