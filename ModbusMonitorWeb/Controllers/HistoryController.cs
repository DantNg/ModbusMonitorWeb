using Microsoft.AspNetCore.Mvc;
using ModbusMonitorWeb.Repositories;
using System;
using System.Threading.Tasks;

namespace ModbusMonitorWeb.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HistoryController : ControllerBase
    {
        private readonly IModbusRepository _repository;

        public HistoryController(IModbusRepository repository)
        {
            _repository = repository;
        }

        [HttpGet("{tagId}")]
        public async Task<IActionResult> GetHistory(int tagId, [FromQuery] DateTime from, [FromQuery] DateTime to)
        {
            if (from == default || to == default)
            {
                return BadRequest("Please provide 'from' and 'to' query parameters in format yyyy-MM-dd HH:mm:ss");
            }

            var logs = await _repository.GetLogsAsync(tagId, from, to);
            return Ok(logs);
        }
    }
}
