using Microsoft.AspNetCore.Mvc;
using ModbusMonitorWeb.Models;
using ModbusMonitorWeb.Repositories;

namespace ModbusMonitorWeb.Controllers
{
    public class DevicesController : Controller
    {
        private readonly IDeviceRepository _repo;

        public DevicesController(IDeviceRepository repo)
        {
            _repo = repo;
        }

        // ----------- WEB VIEWS -----------

        // /Devices
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            ViewData["Title"] = "Devices";
            var devices = await _repo.GetAllAsync();   // <-- LẤY DỮ LIỆU
            return View(devices);                      // <-- TRUYỀN SANG VIEW
        }


        // /Devices/Create
        [HttpGet]
        public IActionResult Create()
        {
            ViewData["Title"] = "Create Device";
            // giá trị mặc định khi mở form
            var model = new Device { Protocol = ProtocolType.ModbusTCP, Port = 502, SlaveId = 1, IsActive = true };
            return View(model);
        }

        // /Devices/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Device device)
        {
            Console.WriteLine("Hello\n");
            //if (!ModelState.IsValid)
            //{
            //    ViewBag.OpenCreateModal = true;
            //}

            await _repo.CreateAsync(device);
            var devices = await _repo.GetAllAsync();
            return View("Index", devices); // render lại Index với danh sách thiết bị
            //return RedirectToAction(nameof(Index));
        }


        // /Devices/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var device = await _repo.GetByIdAsync(id);
            if (device == null) return NotFound();
            ViewData["Title"] = "Edit Device";
            return View(device);
        }

        // /Devices/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Device device)
        {
            if (id != device.Id) return BadRequest();

            ValidateByProtocol(device);
            //if (!ModelState.IsValid)
            //{
            //    //ViewData["Title"] = "Edit Device";
            //    return View(device);
            //}

            var ok = await _repo.UpdateAsync(device);
            if (!ok) return NotFound();

            TempData["Msg"] = "Device updated.";
            return RedirectToAction(nameof(Index));
        }

        // /Devices/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var ok = await _repo.DeleteAsync(id);
            if (!ok) return NotFound();
            TempData["Msg"] = "Device deleted.";
            return RedirectToAction(nameof(Index));
        }

        // ----------- LIGHTWEIGHT APIs (tùy chọn) -----------

        // GET /api/devices
        [HttpGet("/api/devices")]
        public async Task<IActionResult> GetAllDevicesApi()
            => Ok(await _repo.GetAllAsync());

        // GET /api/devices/5
        [HttpGet("/api/devices/{id:int}")]
        public async Task<IActionResult> GetDeviceApi(int id)
        {
            var d = await _repo.GetByIdAsync(id);
            return d == null ? NotFound() : Ok(d);
        }

        // POST /api/devices
        [HttpPost("/api/devices")]
        public async Task<IActionResult> CreateDeviceApi([FromBody] Device device)
        {
            ValidateByProtocol(device);
            if (!ModelState.IsValid) return ValidationProblem(ModelState);
            var id = await _repo.CreateAsync(device);
            device.Id = id;
            return Created($"/api/devices/{id}", device);
        }

        // PUT /api/devices/5
        [HttpPut("/api/devices/{id:int}")]
        public async Task<IActionResult> UpdateDeviceApi(int id, [FromBody] Device device)
        {
            if (id != device.Id) return BadRequest("Id mismatch");
            ValidateByProtocol(device);
            if (!ModelState.IsValid) return ValidationProblem(ModelState);
            var ok = await _repo.UpdateAsync(device);
            return ok ? NoContent() : NotFound();
        }

        // DELETE /api/devices/5
        [HttpDelete("/api/devices/{id:int}")]
        public async Task<IActionResult> DeleteDeviceApi(int id)
        {
            var ok = await _repo.DeleteAsync(id);
            return ok ? NoContent() : NotFound();
        }

        // ----------- Helpers -----------

        // Validate theo từng protocol để đảm bảo dữ liệu đúng trước khi save
        private void ValidateByProtocol(Device d)
        {
            if (string.IsNullOrWhiteSpace(d.Name))
                ModelState.AddModelError(nameof(d.Name), "Name is required.");

            if (d.SlaveId < 1 || d.SlaveId > 247)
                ModelState.AddModelError(nameof(d.SlaveId), "SlaveId must be 1..247.");

            switch (d.Protocol)
            {
                case ProtocolType.ModbusTCP:
                    if (string.IsNullOrWhiteSpace(d.IpAddress))
                        ModelState.AddModelError(nameof(d.IpAddress), "IP Address is required for Modbus TCP.");
                    if (d.Port is null or < 1 or > 65535)
                        ModelState.AddModelError(nameof(d.Port), "Port must be 1..65535.");
                    // clear RTU-only fields to avoid rác
                    d.SerialPort = null; d.BaudRate = null; d.DataBits = null; d.StopBits = null; d.Parity = null;
                    break;

                case ProtocolType.ModbusRTU:
                    if (string.IsNullOrWhiteSpace(d.SerialPort))
                        ModelState.AddModelError(nameof(d.SerialPort), "Serial Port is required for Modbus RTU.");
                    if (d.BaudRate is null or <= 0)
                        ModelState.AddModelError(nameof(d.BaudRate), "BaudRate is required and > 0.");
                    if (d.DataBits is null or < 5 or > 8)
                        ModelState.AddModelError(nameof(d.DataBits), "DataBits must be 5..8.");
                    if (d.StopBits is null or < 1 or > 2)
                        ModelState.AddModelError(nameof(d.StopBits), "StopBits must be 1 or 2.");
                    if (!d.Parity.HasValue)
                        ModelState.AddModelError(nameof(d.Parity), "Parity is required for Modbus RTU.");
                    // clear TCP-only fields
                    d.IpAddress = null; d.Port = null;
                    break;

                default:
                    ModelState.AddModelError(nameof(d.Protocol), "Unsupported protocol.");
                    break;
            }
        }
    }
}
