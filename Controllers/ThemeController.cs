using Microsoft.AspNetCore.Mvc;

namespace FormulaireSOLID.Controllers
{
    public class ThemeController : Controller
    {
        [HttpPost]
        public IActionResult Switch(string theme, string returnUrl = "/")
        {
            if (theme == "dark" || theme == "light")
            {
                Response.Cookies.Append("Theme", theme, new CookieOptions
                {
                    Expires = DateTime.Now.AddDays(30),
                    HttpOnly = true,
                    SameSite = SameSiteMode.Strict
                });
            }

            return LocalRedirect(returnUrl);
        }
    }
}