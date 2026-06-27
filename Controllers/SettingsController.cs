using Microsoft.AspNetCore.Mvc;

namespace SportsLeagueManagementSystem_CPL.Controllers
{
    public class SettingsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
