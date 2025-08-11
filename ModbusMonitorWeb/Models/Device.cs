using System.ComponentModel.DataAnnotations;

namespace ModbusMonitorWeb.Models
{
    public enum ProtocolType
    {
        ModbusTCP = 1,
        ModbusRTU = 2
    }

    public enum ParityType
    {
        None = 0,
        Even = 1,
        Odd = 2
    }

    public class Device
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; } = default!;

        [Required]
        public ProtocolType Protocol { get; set; }

        [MaxLength(255)]
        public string? Description { get; set; }

        // Thời điểm tạo/cập nhật
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Trạng thái kích hoạt
        public bool IsActive { get; set; } = true;

        // -------- Modbus chung --------
        /// <summary> Slave ID của thiết bị (1..247). </summary>
        [Range(1, 247)]
        public byte SlaveId { get; set; } = 1;

        // -------- Modbus TCP (áp dụng khi Protocol = ModbusTCP) --------
        [Display(Name = "IP Address"), MaxLength(50)]
        public string? IpAddress { get; set; }

        /// <summary>TCP Port (1..65535). Mặc định 502.</summary>
        [Range(1, 65535)]
        public int? Port { get; set; } = 502;

        // -------- Modbus RTU (áp dụng khi Protocol = ModbusRTU) --------
        [Display(Name = "Serial Port"), MaxLength(50)]
        public string? SerialPort { get; set; }  // ví dụ: "COM3" / "/dev/ttyUSB0"

        [Display(Name = "Baud Rate")]
        public int? BaudRate { get; set; }       // ví dụ: 9600, 19200, 38400...

        [Display(Name = "Data Bits")]
        [Range(5, 8)]
        public int? DataBits { get; set; }       // 7 hoặc 8 (thường 8)

        [Display(Name = "Stop Bits")]
        [Range(1, 2)]
        public int? StopBits { get; set; }       // 1 hoặc 2

        [Display(Name = "Parity")]
        public ParityType? Parity { get; set; }  // None/Even/Odd
    }
}
