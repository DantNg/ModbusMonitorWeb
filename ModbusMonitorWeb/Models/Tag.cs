using System;

namespace ModbusMonitorWeb.Models
{
    /// <summary>
    /// Đại diện cho một Tag Modbus (một điểm dữ liệu cần đọc/ghi).
    /// </summary>
    public class Tag
    {
        /// <summary>
        /// ID của tag (Primary Key trong DB).
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// ID của thiết bị chứa tag này.
        /// </summary>
        public int DeviceId { get; set; }

        /// <summary>
        /// Tên hiển thị của tag (ví dụ: Nhiệt độ Lò 1).
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Địa chỉ thanh ghi (Holding Register / Coil) trên thiết bị.
        /// </summary>
        public ushort Address { get; set; }

        /// <summary>
        /// Loại dữ liệu (UShort, Short, Float, Int, Bool...).
        /// </summary>
        public string DataType { get; set; }

        /// <summary>
        /// Đơn vị đo (nếu có, ví dụ °C, %, bar...).
        /// </summary>
        public string Unit { get; set; }

        /// <summary>
        /// Thời điểm tạo (UTC).
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Thời điểm sửa đổi gần nhất (UTC).
        /// </summary>
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
