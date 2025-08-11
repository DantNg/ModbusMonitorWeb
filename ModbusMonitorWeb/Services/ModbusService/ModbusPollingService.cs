namespace ModbusMonitorWeb.Services.ModbusService
{
    public class ModbusPollingService : BackgroundService
    {
        private readonly InMemoryCacheService _cache;
        private readonly ILogger<ModbusPollingService> _logger;

        public ModbusPollingService(InMemoryCacheService cache, ILogger<ModbusPollingService> logger)
        {
            _cache = cache;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            //var modbus = ModbusServiceFactory.CreateTcpService("127.0.0.1", 502);

            while (!stoppingToken.IsCancellationRequested)
            {
                //try
                //{
                //    var values = modbus.ReadHoldingRegisters(1, 0, 2);
                //    for (int i = 0; i < values.Length; i++)
                //    {
                //        _cache.Set($"{i}",(double) values[i]);

                //    }
                //}
                //catch (Exception ex)
                //{
                //    _logger.LogError(ex, "Polling error");
                //}

                await Task.Delay(1000, stoppingToken);
            }
        }
    }
}
