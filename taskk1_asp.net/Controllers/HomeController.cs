using Microsoft.AspNetCore.Mvc;

namespace taskk1_asp.net.Controllers
{
    public class HomeController : Controller
    {
        // صفحة Contact
        public IActionResult Contact() => View();

        // صفحة About
        public IActionResult About() => View();
    }
}