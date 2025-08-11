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

        // /Alarms/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateAlarmRuleDto dto)
        {
            Console.WriteLine("Create New Rules\n");
            var id = await _repo.CreateAsync(dto);
            var list = await _repo.GetAllAsync();
            return View(list);

        }


        //// /Devices/Edit/5
        //[HttpGet]
        //public async Task<IActionResult> Edit(int id)
        //{
        //    var device = await _repo.GetByIdAsync(id);
        //    if (device == null) return NotFound();
        //    ViewData["Title"] = "Edit Device";
        //    return View(device);
        //}

        //// /Devices/Edit/5
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Edit(int id, Device device)
        //{
        //    if (id != device.Id) return BadRequest();

        //    ValidateByProtocol(device);
        //    //if (!ModelState.IsValid)
        //    //{
        //    //    //ViewData["Title"] = "Edit Device";
        //    //    return View(device);
        //    //}

        //    var ok = await _repo.UpdateAsync(device);
        //    if (!ok) return NotFound();

        //    TempData["Msg"] = "Device updated.";
        //    return RedirectToAction(nameof(Index));
        //}

        //// /Devices/Delete/5
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Delete(int id)
        //{
        //    var ok = await _repo.DeleteAsync(id);
        //    if (!ok) return NotFound();
        //    TempData["Msg"] = "Device deleted.";
        //    return RedirectToAction(nameof(Index));
        //}

        /// <summary>
        /// Light Weigth API
        /// </summary>
        /// <returns></returns>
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
