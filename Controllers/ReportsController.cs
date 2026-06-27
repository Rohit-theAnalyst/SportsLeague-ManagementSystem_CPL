using Microsoft.AspNetCore.Mvc;

namespace SportsLeagueManagementSystem_CPL.Controllers
{
    public class ReportsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
