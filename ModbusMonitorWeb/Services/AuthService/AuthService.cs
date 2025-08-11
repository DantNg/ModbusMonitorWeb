using ModbusMonitorWeb.Models;
using ModbusMonitorWeb.Repositories;

namespace ModbusMonitorWeb.Services.AuthService
{
    public class AuthService
    {
        private readonly IAuthRepository _repo;
        public AuthService(IAuthRepository repo) => _repo = repo;

        public async Task<User?> ValidateUserAsync(string username, string password)
        {
            var user = await _repo.GetByUsernameAsync(username);
            if (user == null) return null;

            try
            {
                if (string.IsNullOrWhiteSpace(user.PasswordHash))
                    return null;
                return BCrypt.Net.BCrypt.Verify(password, user.PasswordHash) ? user : null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Password verify failed: {ex}");
                return null;
            }
        }

        public Task<User?> GetUserByUsernameAsync(string username)
            => _repo.GetByUsernameAsync(username);

        public string HashPassword(string password)
            => BCrypt.Net.BCrypt.HashPassword(password);

        public Task<int> CreateUserAsync(string username, string password, string? fullName, string role = "User")
        {
            var user = new User
            {
                Username = username,
                PasswordHash = HashPassword(password),
                FullName = fullName,
                Role = role
            };
            return _repo.CreateAsync(user);
        }

        public Task<bool> UpdatePasswordAsync(int userId, string newPassword)
            => _repo.UpdatePasswordAsync(userId, HashPassword(newPassword));
    }
}
