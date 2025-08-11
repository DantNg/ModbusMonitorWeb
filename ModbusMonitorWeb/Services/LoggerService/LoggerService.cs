using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ModbusMonitorWeb.Repositories;
using ModbusMonitorWeb.Services;
namespace ModbusMonitorWeb.Services.LoggerService
{
    public class LoggerService : BackgroundService
    {
        private readonly ILogger<LoggerService> _logger;
        private readonly InMemoryCacheService _cache;
        private readonly IModbusRepository _repository;

        public LoggerService(ILogger<LoggerService> logger, InMemoryCacheService cache, IModbusRepository repository)
        {
            _logger = logger;
            _cache = cache;
            _repository = repository;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("LoggerService started");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    _logger.LogInformation("LoggerService saving...");

                    foreach (var kv in _cache.GetAll())
                    {
                        // Ở đây giả sử key là "TagId:TagName"
                        var parts = kv.Key.Split(',');
                        if (parts.Length >= 1 && int.TryParse(parts[0], out int tagId))
                        {
                            tagId = tagId + 1;
                            _logger.LogInformation("LoggerService -> "+tagId.ToString());
                            await _repository.SaveLogAsync(tagId, kv.Value);
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error in LoggerService");
                }

                await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken); // ghi mỗi 10s
            }
        }
    }
}
