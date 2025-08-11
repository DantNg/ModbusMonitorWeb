using ModbusMonitorWeb.Models;
using MySql.Data.MySqlClient;
using System.Data;

namespace ModbusMonitorWeb.Repositories
{
    public class MySqlDeviceRepository : IDeviceRepository
    {
        private readonly string _connStr;
        public MySqlDeviceRepository(string connStr) => _connStr = connStr;

        public async Task<IEnumerable<Device>> GetAllAsync()
        {
            var list = new List<Device>();
            using var conn = new MySqlConnection(_connStr);
            await conn.OpenAsync();

            var sql = @"
                SELECT Id, Name, Protocol, IpAddress, Port, SerialPort, BaudRate, DataBits, StopBits,
                       Parity, SlaveId, Description, CreatedAt, UpdatedAt, IsActive
                FROM Devices
                ORDER BY Id DESC";
            using var cmd = new MySqlCommand(sql, conn);

            using var rd = await cmd.ExecuteReaderAsync();
            while (await rd.ReadAsync())
            {
                list.Add(ReadDevice((MySqlDataReader)rd));
            }
            return list;
        }

        public async Task<Device?> GetByIdAsync(int id)
        {
            using var conn = new MySqlConnection(_connStr);
            await conn.OpenAsync();

            var sql = @"
                SELECT Id, Name, Protocol, IpAddress, Port, SerialPort, BaudRate, DataBits, StopBits,
                       Parity, SlaveId, Description, CreatedAt, UpdatedAt, IsActive
                FROM Devices
                WHERE Id=@id
                LIMIT 1";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);

            using var rd = await cmd.ExecuteReaderAsync();
            if (!await rd.ReadAsync()) return null;

            return ReadDevice((MySqlDataReader)rd);
        }

        public async Task<int> CreateAsync(Device device)
        {
            using var conn = new MySqlConnection(_connStr);
            await conn.OpenAsync();

            var sql = @"
                INSERT INTO Devices
                (Name, Protocol, IpAddress, Port, SerialPort, BaudRate, DataBits, StopBits, Parity,
                 SlaveId, Description, IsActive, CreatedAt, UpdatedAt)
                VALUES
                (@Name, @Protocol, @IpAddress, @Port, @SerialPort, @BaudRate, @DataBits, @StopBits, @Parity,
                 @SlaveId, @Description, @IsActive, NOW(), NOW());
                SELECT LAST_INSERT_ID();";

            using var cmd = new MySqlCommand(sql, conn);
            BindParams(cmd, device);

            var idObj = await cmd.ExecuteScalarAsync();
            return Convert.ToInt32(idObj);
        }

        public async Task<bool> UpdateAsync(Device device)
        {
            using var conn = new MySqlConnection(_connStr);
            await conn.OpenAsync();

            var sql = @"
                UPDATE Devices
                SET Name=@Name,
                    Protocol=@Protocol,
                    IpAddress=@IpAddress,
                    Port=@Port,
                    SerialPort=@SerialPort,
                    BaudRate=@BaudRate,
                    DataBits=@DataBits,
                    StopBits=@StopBits,
                    Parity=@Parity,
                    SlaveId=@SlaveId,
                    Description=@Description,
                    IsActive=@IsActive,
                    UpdatedAt=NOW()
                WHERE Id=@Id";

            using var cmd = new MySqlCommand(sql, conn);
            BindParams(cmd, device, includeId: true);

            return await cmd.ExecuteNonQueryAsync() > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using var conn = new MySqlConnection(_connStr);
            await conn.OpenAsync();

            using var cmd = new MySqlCommand("DELETE FROM Devices WHERE Id=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            return await cmd.ExecuteNonQueryAsync() > 0;
        }

        // -------- helpers --------

        private static Device ReadDevice(MySqlDataReader rd)
        {
            // Protocol lưu trong DB dạng ENUM('ModbusTCP','ModbusRTU') → đọc string rồi parse enum
            var protocolStr = rd.GetString("Protocol");
            var protocol = Enum.Parse<ProtocolType>(protocolStr, ignoreCase: true);

            // Parity có thể NULL
            ParityType? parity = null;
            if (!rd.IsDBNull(rd.GetOrdinal("Parity")))
            {
                var pStr = rd.GetString("Parity");
                if (!string.IsNullOrWhiteSpace(pStr))
                    parity = Enum.Parse<ParityType>(pStr, ignoreCase: true);
            }

            return new Device
            {
                Id = rd.GetInt32("Id"),
                Name = rd.GetString("Name"),
                Protocol = protocol,
                IpAddress = rd.IsDBNull("IpAddress") ? null : rd.GetString("IpAddress"),
                Port = rd.IsDBNull("Port") ? (int?)null : rd.GetInt32("Port"),
                SerialPort = rd.IsDBNull("SerialPort") ? null : rd.GetString("SerialPort"),
                BaudRate = rd.IsDBNull("BaudRate") ? (int?)null : rd.GetInt32("BaudRate"),
                DataBits = rd.IsDBNull("DataBits") ? (int?)null : rd.GetInt32("DataBits"),
                StopBits = rd.IsDBNull("StopBits") ? (int?)null : rd.GetInt32("StopBits"),
                Parity = parity,
                SlaveId = (byte)rd.GetInt32("SlaveId"),
                Description = rd.IsDBNull("Description") ? null : rd.GetString("Description"),
                CreatedAt = rd.GetDateTime("CreatedAt"),
                UpdatedAt = rd.GetDateTime("UpdatedAt"),
                IsActive = rd.GetBoolean("IsActive")
            };
        }

        private static void BindParams(MySqlCommand cmd, Device d, bool includeId = false)
        {
            if (includeId) cmd.Parameters.AddWithValue("@Id", d.Id);

            cmd.Parameters.AddWithValue("@Name", d.Name);
            // DB dùng ENUM('ModbusTCP','ModbusRTU'), lưu bằng string
            cmd.Parameters.AddWithValue("@Protocol", d.Protocol.ToString());

            cmd.Parameters.AddWithValue("@IpAddress", (object?)d.IpAddress ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Port", (object?)d.Port ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@SerialPort", (object?)d.SerialPort ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@BaudRate", (object?)d.BaudRate ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@DataBits", (object?)d.DataBits ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@StopBits", (object?)d.StopBits ?? DBNull.Value);

            // Parity ENUM có thể NULL
            cmd.Parameters.AddWithValue("@Parity", d.Parity.HasValue ? d.Parity.Value.ToString() : (object)DBNull.Value);

            cmd.Parameters.AddWithValue("@SlaveId", d.SlaveId);
            cmd.Parameters.AddWithValue("@Description", (object?)d.Description ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@IsActive", d.IsActive);
        }
    }
}
