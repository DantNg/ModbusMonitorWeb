using ModbusMonitorWeb.Models;

namespace ModbusMonitorWeb.Repositories
{
    public interface IDeviceRepository
    {
        Task<IEnumerable<Device>> GetAllAsync();
        Task<Device?> GetByIdAsync(int id);
        Task<int> CreateAsync(Device device);
        Task<bool> UpdateAsync(Device device);
        Task<bool> DeleteAsync(int id);
    }
}
