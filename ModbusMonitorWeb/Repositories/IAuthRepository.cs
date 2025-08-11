using ModbusMonitorWeb.Models;

namespace ModbusMonitorWeb.Repositories
{
    public interface IAuthRepository
    {
        Task<User?> GetByUsernameAsync(string username);
        Task<IEnumerable<User>> GetAllAsync();
        Task<int> CreateAsync(User user);          // trả về Id
        Task<bool> UpdatePasswordAsync(int userId, string newPasswordHash);
        Task<bool> DeleteAsync(int userId);
    }
}
