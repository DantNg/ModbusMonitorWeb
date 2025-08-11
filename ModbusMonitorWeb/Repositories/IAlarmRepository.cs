using ModbusMonitorWeb.Models;

namespace ModbusMonitorWeb.Repositories
{
    public interface IAlarmRepository
    {
        Task<IEnumerable<AlarmRule>> GetAllAsync();
        Task<IEnumerable<AlarmRule>> GetActiveAsync();
        Task<AlarmRule?> GetByIdAsync(int id);
        Task<int> CreateAsync(CreateAlarmRuleDto dto);
        Task<bool> UpdateAsync(AlarmRule rule);
        Task<bool> DeleteAsync(int id);

        // Logs
        Task<long> InsertLogAsync(int alarmRuleId, double value, DateTime at);
        Task<IEnumerable<AlarmLog>> GetLogsAsync(int alarmRuleId, DateTime from, DateTime to);
    }
}
