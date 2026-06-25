using Microsoft.AspNetCore.Mvc;

namespace SportsLeagueManagementSystem_CPL.Controllers
{
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
