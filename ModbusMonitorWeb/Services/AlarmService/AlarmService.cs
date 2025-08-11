using ModbusMonitorWeb.Repositories;
using System.Collections.Concurrent;

namespace ModbusMonitorWeb.Services.AlarmService
{
    public class AlarmService : BackgroundService
    {
        private readonly ILogger<AlarmService> _logger;
        private readonly IAlarmRepository _repo;
        private readonly InMemoryCacheService _cache;

        // trạng thái để chống spam log liên tục
        private readonly ConcurrentDictionary<int, bool> _alarmState = new();

        public AlarmService(ILogger<AlarmService> logger, IAlarmRepository repo, InMemoryCacheService cache)
        {
            _logger = logger;
            _repo = repo;
            _cache = cache;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("AlarmService started.");
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var rules = await _repo.GetActiveAsync();
                    foreach (var r in rules)
                    {
                        if (!TryGetCurrentValue(r.TagId, out var val)) continue;

                        var violated = Compare(r.Operator, val, r.ThresholdValue);
                        var prev = _alarmState.GetOrAdd(r.Id, false);

                        if (violated && !prev)
                        {
                            _alarmState[r.Id] = true;
                            await _repo.InsertLogAsync(r.Id, val, DateTime.UtcNow);
                            _logger.LogWarning("ALARM TRIGGERED: {Name} (Tag {TagId}) value={Value} op={Op} thr={Thr}",
                                r.Name, r.TagId, val, r.Operator, r.ThresholdValue);
                            // TODO: gọi NotificationService (SMTP) nếu cần
                        }
                        else if (!violated && prev)
                        {
                            _alarmState[r.Id] = false; // reset khi hết vi phạm
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "AlarmService error");
                }

                await Task.Delay(1000, stoppingToken); // check mỗi giây
            }
        }

        private bool TryGetCurrentValue(int tagId, out double value)
        {
            value = 0;
            // Giả định cache.set("tag:{TagId}", double)
            var key = $"tag:{tagId}";
            if (_cache.TryGet(key, out var obj) && obj is double d)
            {
                value = d;
                return true;
            }
            return false;
        }

        private static bool Compare(Models.AlarmOperator op, double v, double thr) => op switch
        {
            Models.AlarmOperator.GreaterThan => v > thr,
            Models.AlarmOperator.LessThan => v < thr,
            Models.AlarmOperator.Equal => Math.Abs(v - thr) < 1e-9,
            Models.AlarmOperator.GreaterOrEqual => v >= thr,
            Models.AlarmOperator.LessOrEqual => v <= thr,
            _ => false
        };
    }
}
