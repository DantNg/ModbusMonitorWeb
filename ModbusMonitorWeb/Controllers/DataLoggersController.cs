using Microsoft.AspNetCore.Mvc;

namespace ModbusMonitorWeb.Controllers
{
    public class DataLoggersController : Controller
    {
        public IActionResult Index()
        {
            ViewData["Title"] = "Data Loggers";
            return View();
        }
    }
}
