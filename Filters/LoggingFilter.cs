using Microsoft.AspNetCore.Mvc.Filters;
using System.Text;

namespace FormulaireSOLID.Filters
{
    public class LoggingFilter : ActionFilterAttribute
    {
        private readonly string _logFilePath;

        public LoggingFilter()
        {
            _logFilePath = Path.Combine(Directory.GetCurrentDirectory(), "Logs", "actions.log");
            Directory.CreateDirectory(Path.GetDirectoryName(_logFilePath)!);
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var session = context.HttpContext.Session;
            var login = session.GetString("UserLogin") ?? "Anonymous";
            var controller = context.RouteData.Values["controller"]?.ToString();
            var action = context.RouteData.Values["action"]?.ToString();
            var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

            var logEntry = $"{timestamp} - User: {login} - Controller: {controller} - Action: {action}\n";

            // Écriture asynchrone dans le fichier
            Task.Run(() => File.AppendAllTextAsync(_logFilePath, logEntry, Encoding.UTF8));

            base.OnActionExecuting(context);
        }
    }
}