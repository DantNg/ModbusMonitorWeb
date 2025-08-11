namespace ModbusMonitorWeb.Models
{
    public class LoggerEntry
    {
        public long Id { get; set; }
        public int TagId { get; set; }
        public double Value { get; set; }
        public DateTime Timestamp { get; set; }
    }
}
