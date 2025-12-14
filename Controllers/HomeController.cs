using FormulaireSOLID.Filters;
using Microsoft.AspNetCore.Mvc;

namespace FormulaireSOLID.Controllers
{
    [ThemeFilter]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            ViewBag.UserLogin = HttpContext.Session.GetString("UserLogin");
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [AuthenticationFilter]
        [LoggingFilter]
        public IActionResult Dashboard()
        {
            ViewBag.UserName = HttpContext.Session.GetString("UserNom");
            ViewBag.UserRole = HttpContext.Session.GetString("UserRole");
            ViewBag.LastLogout = Request.Cookies["LastLogout"];
            return View();
        }

        [AdminFilter("Admin")]
        [LoggingFilter]
        public IActionResult Admin()
        {
            ViewBag.AdminMessage = "Bienvenue dans la zone d'administration";
            return View();
        }

        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}