using Microsoft.AspNetCore.Mvc;
using ModbusMonitorWeb.Services;
using ModbusMonitorWeb.Services.Interfaces;
namespace ModbusMonitorWeb.Controllers
{
    public class ModbusController : Controller
    {
        private readonly InMemoryCacheService _cache;

        public ModbusController(InMemoryCacheService cache)
        {
            _cache = cache;
        }

        public IActionResult Index()
        {
            var data = _cache.GetAll();
            return View(data);
        }
    }
}
