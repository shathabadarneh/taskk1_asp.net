using Microsoft.AspNetCore.Mvc;

namespace taskk1_asp.net.Controllers
{
    public class AdminController : Controller
    {
        // 3 صفحات للإدمن
        public IActionResult Dashboard() => View();
        public IActionResult Settings() => View();
        public IActionResult Reports() => View();
    }
}