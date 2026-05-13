using Microsoft.AspNetCore.Mvc;

namespace InffoEventos.Controllers
{
    public class AuthController : Controller
    {
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }
    }
}