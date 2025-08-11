using System.Collections.Concurrent;

namespace ModbusMonitorWeb.Services
{
    public class InMemoryCacheService
    {
        // Lưu dạng double để dùng chung cho mọi loại số (ushort, int, float...)
        private readonly ConcurrentDictionary<string, double> _cache = new();

        // --- SET ---
        public void Set(string key, double value) => _cache[key] = value;

        // Giữ tương thích cũ (ushort)
        public void SetUShort(string key, ushort value) => _cache[key] = value;

        // --- GET ---
        public double? Get(string key)
        {
            return _cache.TryGetValue(key, out var v) ? v : (double?)null;
        }

        // TryGet cho AlarmService
        public bool TryGet(string key, out double value)
        {
            return _cache.TryGetValue(key, out value);
        }

        // Nếu nơi nào đó vẫn cần ushort
        public bool TryGetUShort(string key, out ushort value)
        {
            value = 0;
            if (_cache.TryGetValue(key, out var v))
            {
                if (v < 0) return false;
                if (v > ushort.MaxValue) return false;
                value = (ushort)v;
                return true;
            }
            return false;
        }

        // Lấy tất cả (đọc-only)
        public IReadOnlyDictionary<string, double> GetAll() => _cache;
    }
}
