using ModbusMonitorWeb.Models;
using MySql.Data.MySqlClient;
using System.Data;

namespace ModbusMonitorWeb.Repositories
{
    public class MySqlModbusRepository : IModbusRepository
    {
        private readonly string _connectionString;

        public MySqlModbusRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<IEnumerable<Tag>> GetTagsAsync()
        {
            var tags = new List<Tag>();

            using var conn = new MySqlConnection(_connectionString);
            await conn.OpenAsync();
            using var cmd = new MySqlCommand("SELECT Id, DeviceId, Name, Address, DataType FROM Tags", conn);
            using var reader = await cmd.ExecuteReaderAsync();



            while (await reader.ReadAsync())
            {
                tags.Add(new Tag
                {
                    Id = reader.GetInt32("Id"),
                    DeviceId = reader.GetInt32("DeviceId"),
                    Name = reader.GetString("Name"),
                    Address = (ushort)reader.GetInt16("Address"),
                    DataType = reader.GetString("DataType")
                });
            }

            return tags;
        }

        public async Task SaveLogAsync(int tagId, double value)
        {
            using var conn = new MySqlConnection(_connectionString);
            await conn.OpenAsync();
            using var cmd = new MySqlCommand("INSERT INTO LoggerEntries (TagId, Value) VALUES (@tagId, @value)", conn);
            cmd.Parameters.AddWithValue("@tagId", tagId);
            cmd.Parameters.AddWithValue("@value", value);
            await cmd.ExecuteNonQueryAsync();
        }

        public async Task<IEnumerable<LoggerEntry>> GetLogsAsync(int tagId, DateTime from, DateTime to)
        {
            var logs = new List<LoggerEntry>();

            using var conn = new MySqlConnection(_connectionString);
            await conn.OpenAsync();
            using var cmd = new MySqlCommand("SELECT Id, TagId, Value, Timestamp FROM LoggerEntries WHERE TagId=@tagId ORDER BY Timestamp", conn);
            cmd.Parameters.AddWithValue("@tagId", tagId);
            cmd.Parameters.AddWithValue("@from", from);
            cmd.Parameters.AddWithValue("@to", to);

            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                logs.Add(new LoggerEntry
                {
                    Id = reader.GetInt64("Id"),
                    TagId = reader.GetInt32("TagId"),
                    Value = reader.GetDouble("Value"),
                    Timestamp = reader.GetDateTime("Timestamp")
                });
            }
            return logs;
        }
    }

    public class MySqlAuthRepository : IAuthRepository
    {
        private readonly string _connStr;
        public MySqlAuthRepository(string connStr) => _connStr = connStr;

        public async Task<User?> GetByUsernameAsync(string username)
        {
            using var conn = new MySqlConnection(_connStr);
            await conn.OpenAsync();
            using var cmd = new MySqlCommand(
                "SELECT Id, Username, PasswordHash, FullName, Role, CreatedAt FROM Users WHERE Username=@u LIMIT 1", conn);
            cmd.Parameters.AddWithValue("@u", username);

            using var rd = await cmd.ExecuteReaderAsync();
            if (!await rd.ReadAsync()) return null;

            return new User
            {
                Id = rd.GetInt32("Id"),
                Username = rd.GetString("Username"),
                PasswordHash = rd.GetString("PasswordHash"),
                FullName = rd.IsDBNull("FullName") ? null : rd.GetString("FullName"),
                Role = rd.GetString("Role"),
                CreatedAt = rd.GetDateTime("CreatedAt")
            };
        }

        public async Task<IEnumerable<User>> GetAllAsync()
        {
            var list = new List<User>();
            using var conn = new MySqlConnection(_connStr);
            await conn.OpenAsync();
            using var cmd = new MySqlCommand(
                "SELECT Id, Username, PasswordHash, FullName, Role, CreatedAt FROM Users ORDER BY Id DESC", conn);

            using var rd = await cmd.ExecuteReaderAsync();
            while (await rd.ReadAsync())
            {
                list.Add(new User
                {
                    Id = rd.GetInt32("Id"),
                    Username = rd.GetString("Username"),
                    PasswordHash = rd.GetString("PasswordHash"),
                    FullName = rd.IsDBNull("FullName") ? null : rd.GetString("FullName"),
                    Role = rd.GetString("Role"),
                    CreatedAt = rd.GetDateTime("CreatedAt")
                });
            }
            return list;
        }

        public async Task<int> CreateAsync(User user)
        {
            using var conn = new MySqlConnection(_connStr);
            await conn.OpenAsync();
            using var cmd = new MySqlCommand(
                "INSERT INTO Users (Username, PasswordHash, FullName, Role) VALUES (@u,@p,@f,@r); SELECT LAST_INSERT_ID();", conn);
            cmd.Parameters.AddWithValue("@u", user.Username);
            cmd.Parameters.AddWithValue("@p", user.PasswordHash);
            cmd.Parameters.AddWithValue("@f", (object?)user.FullName ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@r", user.Role);

            var id = Convert.ToInt32(await cmd.ExecuteScalarAsync());
            return id;
        }

        public async Task<bool> UpdatePasswordAsync(int userId, string newPasswordHash)
        {
            using var conn = new MySqlConnection(_connStr);
            await conn.OpenAsync();
            using var cmd = new MySqlCommand(
                "UPDATE Users SET PasswordHash=@p WHERE Id=@id", conn);
            cmd.Parameters.AddWithValue("@p", newPasswordHash);
            cmd.Parameters.AddWithValue("@id", userId);
            return await cmd.ExecuteNonQueryAsync() > 0;
        }

        public async Task<bool> DeleteAsync(int userId)
        {
            using var conn = new MySqlConnection(_connStr);
            await conn.OpenAsync();
            using var cmd = new MySqlCommand("DELETE FROM Users WHERE Id=@id", conn);
            cmd.Parameters.AddWithValue("@id", userId);
            return await cmd.ExecuteNonQueryAsync() > 0;
        }
    }

}
