using Microsoft.AspNetCore.Mvc;

namespace taskk1_asp.net.Controllers
{
    public class UsersController : Controller
    {
        public IActionResult Login() => View();
        public IActionResult Register() => View();
        public IActionResult Profile() => View();
    }
}