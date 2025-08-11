using Microsoft.AspNetCore.Mvc;

namespace ModbusMonitorWeb.Controllers
{
    public class ReportsController : Controller
    {
        public IActionResult Index()
        {
            ViewData["Title"] = "Reports";
            return View();
        }
    }
}
