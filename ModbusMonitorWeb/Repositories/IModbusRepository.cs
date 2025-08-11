using ModbusMonitorWeb.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
namespace ModbusMonitorWeb.Repositories
{
    public interface IModbusRepository
    {
        Task<IEnumerable<Tag>> GetTagsAsync();
        Task SaveLogAsync(int tagId, double value);
        Task<IEnumerable<LoggerEntry>> GetLogsAsync(int tagId, DateTime from, DateTime to);
    }
}
// This interface defines methods for interacting with Modbus tags and logs.