using FormulaireSOLID.ViewModels;
using FormulaireSOLID.Filters;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace FormulaireSOLID.Controllers
{
    public class UserController : Controller
    {
        // GET: User/Register - Affiche le formulaire d'inscription
        [ThemeFilter]
        public IActionResult Register()
        {
            return View(new UserViewModel());
        }

        // POST: User/Register - Traite le formulaire d'inscription
        [HttpPost]
        [ThemeFilter]
        [ValidateAntiForgeryToken]
        public IActionResult Register(UserViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Simuler l'enregistrement en base de données
            // Enregistrer l'utilisateur en session
            HttpContext.Session.SetString("UserLogin", model.Login!);
            HttpContext.Session.SetString("UserNom", $"{model.Prenom} {model.Nom}");
            HttpContext.Session.SetString("UserRole", "User"); // Par défaut

            // Enregistrer le thème préféré dans un cookie
            if (!string.IsNullOrEmpty(model.Theme))
            {
                var cookieOptions = new CookieOptions
                {
                    Expires = DateTime.Now.AddDays(30),
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.Strict
                };
                Response.Cookies.Append("Theme", model.Theme, cookieOptions);
            }

            TempData["SuccessMessage"] = $"Inscription réussie ! Bienvenue {model.Prenom} {model.Nom}";
            return RedirectToAction("Dashboard", "Home");
        }

        // GET: User/Login - Affiche le formulaire de connexion
        [ThemeFilter]
        public IActionResult Login()
        {
            // Vérifier si déjà connecté
            if (!string.IsNullOrEmpty(HttpContext.Session.GetString("UserLogin")))
            {
                return RedirectToAction("Dashboard", "Home");
            }
            return View();
        }

        // POST: User/Login - Traite la connexion
        [HttpPost]
        [ThemeFilter]
        [ValidateAntiForgeryToken]
        public IActionResult Login(string login, string password)
        {
            // SIMULATION: Vérification des credentials
            // En production, vérifiez contre une base de données
            if (login == "admin" && password == "admin123")
            {
                HttpContext.Session.SetString("UserLogin", login);
                HttpContext.Session.SetString("UserNom", "Administrateur");
                HttpContext.Session.SetString("UserRole", "Admin");
                return RedirectToAction("Admin", "Home");
            }
            else if (login == "user" && password == "user123")
            {
                HttpContext.Session.SetString("UserLogin", login);
                HttpContext.Session.SetString("UserNom", "Utilisateur Test");
                HttpContext.Session.SetString("UserRole", "User");
                return RedirectToAction("Dashboard", "Home");
            }

            ModelState.AddModelError("", "Login ou mot de passe incorrect");
            return View();
        }

        // GET: User/Logout - Déconnexion
        [AuthenticationFilter]
        public IActionResult Logout()
        {
            // Enregistrer la date de déconnexion dans un cookie
            var lastLogout = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            Response.Cookies.Append("LastLogout", lastLogout, new CookieOptions
            {
                Expires = DateTime.Now.AddDays(30),
                HttpOnly = true
            });

            // Effacer la session
            HttpContext.Session.Clear();
            TempData["InfoMessage"] = "Vous avez été déconnecté avec succès";
            return RedirectToAction("Index", "Home");
        }

        // GET: User/Profile - Affiche le profil utilisateur
        [AuthenticationFilter]
        [ThemeFilter]
        [LoggingFilter]
        public IActionResult Profile()
        {
            var model = new UserViewModel
            {
                Login = HttpContext.Session.GetString("UserLogin"),
                Nom = HttpContext.Session.GetString("UserNom")?.Split(' ').LastOrDefault(),
                Prenom = HttpContext.Session.GetString("UserNom")?.Split(' ').FirstOrDefault(),
                Theme = Request.Cookies["Theme"] ?? "light"
            };

            ViewBag.LastLogout = Request.Cookies["LastLogout"];
            return View(model);
        }

        // POST: User/UpdateTheme - Change le thème
        [HttpPost]
        [AuthenticationFilter]
        public IActionResult UpdateTheme(string theme)
        {
            if (theme == "dark" || theme == "light")
            {
                Response.Cookies.Append("Theme", theme, new CookieOptions
                {
                    Expires = DateTime.Now.AddDays(30),
                    HttpOnly = true
                });
            }
            return RedirectToAction("Profile");
        }
    }
}