using ModbusMonitorWeb.Models;
using MySql.Data.MySqlClient;
using System.Data;

namespace ModbusMonitorWeb.Repositories
{
    public class MySqlAlarmRepository : IAlarmRepository
    {
        private readonly string _cs;
        public MySqlAlarmRepository(string connStr) => _cs = connStr;

        // Map string <-> enum theo DB (DB đang lưu ENUM/chuỗi: '>' '<' '=' '>=' '<='; Level: 'Low','Medium','High')
        private static string OpToDb(AlarmOperator op) => op switch
        {
            AlarmOperator.GreaterThan => ">",
            AlarmOperator.LessThan => "<",
            AlarmOperator.Equal => "=",
            AlarmOperator.GreaterOrEqual => ">=",
            AlarmOperator.LessOrEqual => "<=",
            _ => ">"
        };
        private static AlarmOperator DbToOp(string s) => s switch
        {
            ">" => AlarmOperator.GreaterThan,
            "<" => AlarmOperator.LessThan,
            "=" => AlarmOperator.Equal,
            ">=" => AlarmOperator.GreaterOrEqual,
            "<=" => AlarmOperator.LessOrEqual,
            _ => AlarmOperator.GreaterThan
        };
        private static string LvToDb(AlarmLevel lv) => lv.ToString();
        private static AlarmLevel DbToLv(string s) =>
            Enum.TryParse<AlarmLevel>(s, true, out var lv) ? lv : AlarmLevel.Low;

        public async Task<IEnumerable<AlarmRule>> GetAllAsync()
        {
            var list = new List<AlarmRule>();
            using var conn = new MySqlConnection(_cs);
            await conn.OpenAsync();
            var sql = @"SELECT Id, Name, TagId, Operator, ThresholdValue, Level, IsActive, CreatedAt FROM AlarmRules ORDER BY Id DESC";
            using var cmd = new MySqlCommand(sql, conn);
            using var rd = await cmd.ExecuteReaderAsync();
            while (await rd.ReadAsync())
            {
                list.Add(new AlarmRule
                {
                    Id = rd.GetInt32("Id"),
                    Name = rd.GetString("Name"),
                    TagId = rd.GetInt32("TagId"),
                    Operator = DbToOp(rd.GetString("Operator")),
                    ThresholdValue = rd.GetDouble("ThresholdValue"),
                    Level = DbToLv(rd.GetString("Level")),
                    IsActive = rd.GetBoolean("IsActive"),
                    CreatedAt = rd.GetDateTime("CreatedAt")
                });
            }
            return list;
        }

        public async Task<IEnumerable<AlarmRule>> GetActiveAsync()
        {
            var list = new List<AlarmRule>();
            using var conn = new MySqlConnection(_cs);
            await conn.OpenAsync();
            var sql = @"SELECT Id, Name, TagId, Operator, ThresholdValue, Level, IsActive, CreatedAt 
                        FROM AlarmRules WHERE IsActive=1";
            using var cmd = new MySqlCommand(sql, conn);
            using var rd = await cmd.ExecuteReaderAsync();
            while (await rd.ReadAsync())
            {
                list.Add(new AlarmRule
                {
                    Id = rd.GetInt32("Id"),
                    Name = rd.GetString("Name"),
                    TagId = rd.GetInt32("TagId"),
                    Operator = DbToOp(rd.GetString("Operator")),
                    ThresholdValue = rd.GetDouble("ThresholdValue"),
                    Level = DbToLv(rd.GetString("Level")),
                    IsActive = rd.GetBoolean("IsActive"),
                    CreatedAt = rd.GetDateTime("CreatedAt")
                });
            }
            return list;
        }

        public async Task<AlarmRule?> GetByIdAsync(int id)
        {
            using var conn = new MySqlConnection(_cs);
            await conn.OpenAsync();
            var sql = @"SELECT Id, Name, TagId, Operator, ThresholdValue, Level, IsActive, CreatedAt 
                        FROM AlarmRules WHERE Id=@id LIMIT 1";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);
            using var rd = await cmd.ExecuteReaderAsync();
            if (!await rd.ReadAsync()) return null;
            return new AlarmRule
            {
                Id = rd.GetInt32("Id"),
                Name = rd.GetString("Name"),
                TagId = rd.GetInt32("TagId"),
                Operator = DbToOp(rd.GetString("Operator")),
                ThresholdValue = rd.GetDouble("ThresholdValue"),
                Level = DbToLv(rd.GetString("Level")),
                IsActive = rd.GetBoolean("IsActive"),
                CreatedAt = rd.GetDateTime("CreatedAt")
            };
        }

        public async Task<int> CreateAsync(CreateAlarmRuleDto dto)
        {
            using var conn = new MySqlConnection(_cs);
            await conn.OpenAsync();
            var sql = @"INSERT INTO AlarmRules (Name, TagId, Operator, ThresholdValue, Level, IsActive, CreatedAt)
                        VALUES (@n, @tag, @op, @thr, @lv, @active, NOW());
                        SELECT LAST_INSERT_ID();";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@n", dto.Name);
            cmd.Parameters.AddWithValue("@tag", dto.TagId);
            cmd.Parameters.AddWithValue("@op", OpToDb(dto.Operator));
            cmd.Parameters.AddWithValue("@thr", dto.ThresholdValue);
            cmd.Parameters.AddWithValue("@lv", LvToDb(dto.Level));
            cmd.Parameters.AddWithValue("@active", dto.IsActive);
            var idObj = await cmd.ExecuteScalarAsync();
            return Convert.ToInt32(idObj);
        }

        public async Task<bool> UpdateAsync(AlarmRule rule)
        {
            using var conn = new MySqlConnection(_cs);
            await conn.OpenAsync();
            var sql = @"UPDATE AlarmRules SET Name=@n, TagId=@tag, Operator=@op, ThresholdValue=@thr, 
                        Level=@lv, IsActive=@active WHERE Id=@id";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", rule.Id);
            cmd.Parameters.AddWithValue("@n", rule.Name);
            cmd.Parameters.AddWithValue("@tag", rule.TagId);
            cmd.Parameters.AddWithValue("@op", OpToDb(rule.Operator));
            cmd.Parameters.AddWithValue("@thr", rule.ThresholdValue);
            cmd.Parameters.AddWithValue("@lv", LvToDb(rule.Level));
            cmd.Parameters.AddWithValue("@active", rule.IsActive);
            return await cmd.ExecuteNonQueryAsync() > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using var conn = new MySqlConnection(_cs);
            await conn.OpenAsync();
            var sql = @"DELETE FROM AlarmRules WHERE Id=@id";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);
            return await cmd.ExecuteNonQueryAsync() > 0;
        }

        public async Task<long> InsertLogAsync(int alarmRuleId, double value, DateTime at)
        {
            using var conn = new MySqlConnection(_cs);
            await conn.OpenAsync();
            var sql = @"INSERT INTO AlarmLogs (AlarmRuleId, Value, Timestamp) VALUES (@rid, @val, @ts);
                        SELECT LAST_INSERT_ID();";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@rid", alarmRuleId);
            cmd.Parameters.AddWithValue("@val", value);
            cmd.Parameters.AddWithValue("@ts", at);
            var idObj = await cmd.ExecuteScalarAsync();
            return Convert.ToInt64(idObj);
        }

        public async Task<IEnumerable<AlarmLog>> GetLogsAsync(int alarmRuleId, DateTime from, DateTime to)
        {
            var list = new List<AlarmLog>();
            using var conn = new MySqlConnection(_cs);
            await conn.OpenAsync();
            var sql = @"SELECT Id, AlarmRuleId, Value, Timestamp 
                        FROM AlarmLogs WHERE AlarmRuleId=@rid AND Timestamp BETWEEN @f AND @t
                        ORDER BY Timestamp DESC";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@rid", alarmRuleId);
            cmd.Parameters.AddWithValue("@f", from);
            cmd.Parameters.AddWithValue("@t", to);
            using var rd = await cmd.ExecuteReaderAsync();
            while (await rd.ReadAsync())
            {
                list.Add(new AlarmLog
                {
                    Id = rd.GetInt64("Id"),
                    AlarmRuleId = rd.GetInt32("AlarmRuleId"),
                    Value = rd.GetDouble("Value"),
                    Timestamp = rd.GetDateTime("Timestamp")
                });
            }
            return list;
        }
    }
}
