namespace ModbusMonitorWeb.Models
{
    public enum AlarmOperator
    {
        GreaterThan,      // >
        LessThan,         // <
        Equal,            // =
        GreaterOrEqual,   // >=
        LessOrEqual       // <=
    }

    public enum AlarmLevel
    {
        Low,
        Medium,
        High
    }

    // Model đầy đủ (có Id để đọc từ DB)
    public class AlarmRule
    {
        public int Id { get; set; }                // có trong model để đọc/sửa
        public string Name { get; set; } = default!;
        public int TagId { get; set; }
        public AlarmOperator Operator { get; set; }
        public double ThresholdValue { get; set; }
        public AlarmLevel Level { get; set; } = AlarmLevel.Low;
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

    // DTO tạo mới (không có Id như bạn yêu cầu)
    public class CreateAlarmRuleDto
    {
        public string Name { get; set; } = default!;
        public int TagId { get; set; }
        public AlarmOperator Operator { get; set; }
        public double ThresholdValue { get; set; }
        public AlarmLevel Level { get; set; } = AlarmLevel.Low;
        public bool IsActive { get; set; } = true;
    }

    public class AlarmLog
    {
        public long Id { get; set; }
        public int AlarmRuleId { get; set; }
        public double Value { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }
}
