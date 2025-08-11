using Microsoft.AspNetCore.Mvc;

namespace ModbusMonitorWeb.Controllers
{
    public class AlarmLoggersController : Controller
    {
        public IActionResult Index()
        {
            ViewData["Title"] = "Alarm Loggers";
            return View();
        }
    }
}
