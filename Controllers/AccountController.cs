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
            if (model.Username == "leagueadmin" &&
               model.Password == "admin123")
            {
                return RedirectToAction("Index", "Dashboard");
            }
            ViewBag.Message = "Invalid Username or Password";
            return View();
        }
    }
}