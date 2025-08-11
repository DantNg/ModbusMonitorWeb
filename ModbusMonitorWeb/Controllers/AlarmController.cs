using Microsoft.AspNetCore.Mvc;
using ModbusMonitorWeb.Models;
using ModbusMonitorWeb.Repositories;

namespace ModbusMonitorWeb.Controllers
{
    public class AlarmsController : Controller
    {
        private readonly IAlarmRepository _repo;

        public AlarmsController(IAlarmRepository repo)
        {
            _repo = repo;
        }

        // View danh sách
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            ViewData["Title"] = "Alarm Settings";
            var list = await _repo.GetAllAsync();
            return View(list); // tạo View/Alarms/Index.cshtml để hiển thị bảng
        }

        // API – lấy tất cả
        [HttpGet("/api/alarms")]
        public async Task<IActionResult> GetAllApi()
            => Ok(await _repo.GetAllAsync());

        // API – tạo mới (không có Id)
        [HttpPost("/api/alarms")]
        public async Task<IActionResult> CreateApi([FromBody] CreateAlarmRuleDto dto)
        {
            if (!ModelState.IsValid) return ValidationProblem(ModelState);
            var id = await _repo.CreateAsync(dto);
            return Created($"/api/alarms/{id}", new { id });
        }

        // API – cập nhật (có Id)
        [HttpPut("/api/alarms/{id:int}")]
        public async Task<IActionResult> UpdateApi(int id, [FromBody] AlarmRule rule)
        {
            if (id != rule.Id) return BadRequest("Id mismatch.");
            var ok = await _repo.UpdateAsync(rule);
            return ok ? NoContent() : NotFound();
        }

        // API – xóa
        [HttpDelete("/api/alarms/{id:int}")]
        public async Task<IActionResult> DeleteApi(int id)
        {
            var ok = await _repo.DeleteAsync(id);
            return ok ? NoContent() : NotFound();
        }

        // API – lấy log theo khoảng thời gian
        [HttpGet("/api/alarms/{id:int}/logs")]
        public async Task<IActionResult> GetLogsApi(int id, DateTime from, DateTime to)
        {
            if (from == default) from = DateTime.UtcNow.AddDays(-1);
            if (to == default) to = DateTime.UtcNow;
            return Ok(await _repo.GetLogsAsync(id, from, to));
        }
    }
}
