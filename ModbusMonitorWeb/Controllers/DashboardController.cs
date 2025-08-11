using Microsoft.AspNetCore.Mvc;
using ModbusMonitorWeb.Services;
using System.Collections.Concurrent;

namespace ModbusMonitorWeb.Controllers
{
    public class DashboardController : Controller
    {
        private readonly InMemoryCacheService _cacheService;

        public DashboardController(InMemoryCacheService cacheService)
        {
            _cacheService = cacheService;
        }

        public IActionResult Index()
        {
            ViewData["Title"] = "Dashboard";
            return View();
        }
    }
}
