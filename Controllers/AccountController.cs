using Microsoft.AspNetCore.Mvc;
using SportsLeagueManagementSystem_CPL.Models;
namespace SportsLeagueManagementSystem_CPL.Controllers
{
    public class AccountController : Controller
    {
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                // Return view with validation messages
                return View(model);
            }

            // Expected admin credentials: username "leagueadmin", password "admin123"
            if (model.Username == "leagueadmin" &&
               model.Password == "admin123")
            {
                // mark role in session
                HttpContext.Session.SetString("UserRole", "Admin");
                return RedirectToAction("Index", "Dashboard");
            }
            // Expected ticket agent credentials: username "TICKET001", password "ticket123"
            if (model.Username == "TICKET001" &&
               model.Password == "ticket123")
            {
                // mark ticketing agent role in session
                HttpContext.Session.SetString("UserRole", "TicketingAgent");
                return RedirectToAction("Index", "TicketBookings");
            }

            // Team Manager credentials (new role)
            if (model.Username == "teammanager" &&
               model.Password == "team123")
            {
                // mark team manager role in session
                HttpContext.Session.SetString("UserRole", "TeamManager");
                // redirect Team Manager directly to Teams module
                return RedirectToAction("Index", "Teams");
            }

            // Then check registered Fan accounts using file-backed FanAccountStore
            var env = HttpContext.RequestServices.GetService(typeof(IWebHostEnvironment)) as IWebHostEnvironment;
            if (env != null)
            {
                var path = Path.Combine(env.ContentRootPath, "App_Data", "fan_accounts.json");
                var store = new SportsLeagueManagementSystem_CPL.Services.FanAccountStore(path);
                if (store.Validate(model.Username, model.Password))
                {
                    HttpContext.Session.SetString("UserRole", "Fan");
                    return RedirectToAction("Home", "FanAccount");
                }
            }

            ViewBag.Message = "Invalid User ID or Password";
            return View(model);
        }
        public IActionResult Logout()
        {
            // Clear all session data and redirect to Login.
            // The app uses session-based role tracking; do not call SignOutAsync() since no auth scheme is configured.
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}