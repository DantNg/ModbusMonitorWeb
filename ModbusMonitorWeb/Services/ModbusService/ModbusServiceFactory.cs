using ModbusMonitorWeb.Services.Interfaces;
namespace ModbusMonitorWeb.Services.ModbusService
{
    public class ModbusServiceFactory
    {

        public static IModbusService CreateTcpService(string ip, int port)
        {
            return new ModbusTCPService(ip, port);
        }

        public static IModbusService CreateRtuService(string portName, int baudRate)
        {
            return new ModbusRTUService(portName, baudRate);
        }

    }
}
