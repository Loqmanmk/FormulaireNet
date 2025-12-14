using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FormulaireSOLID.Filters
{
    public class ThemeFilter : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var httpContext = context.HttpContext;
            var theme = httpContext.Request.Cookies["Theme"] ?? "light";

            // Passer le thème à la vue via ViewBag
            if (context.Controller is Controller controller)
            {
                controller.ViewBag.Theme = theme;
                controller.ViewBag.BodyClass = theme == "dark" ? "bg-dark text-light" : "bg-light";
            }
            else if (context.Controller is PageModel pageModel)
            {
                pageModel.ViewData["Theme"] = theme;
                pageModel.ViewData["BodyClass"] = theme == "dark" ? "bg-dark text-light" : "bg-light";
            }

            base.OnActionExecuting(context);
        }
    }
}