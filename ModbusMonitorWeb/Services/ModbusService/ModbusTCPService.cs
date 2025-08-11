using NModbus;
using System.Net.Sockets;
using ModbusMonitorWeb.Services.Interfaces;
namespace ModbusMonitorWeb.Services.ModbusService
{
    public class ModbusTCPService : IModbusService
    {
        private readonly string _ip;
        private readonly int _port;

        public ModbusTCPService(string ip, int port)
        {
            _ip = ip;
            _port = port;
        }

        public ushort[] ReadHoldingRegisters(byte slaveId, ushort startAddress, ushort numRegisters)
        {
            using var client = new TcpClient(_ip, _port);
            var factory = new ModbusFactory();
            var master = factory.CreateMaster(client);
            return master.ReadHoldingRegisters(slaveId, startAddress, numRegisters);
        }

        public bool[] ReadCoils(byte slaveId, ushort startAddress, ushort numCoils)
        {
            using var client = new TcpClient(_ip, _port);
            var factory = new ModbusFactory();
            var master = factory.CreateMaster(client);
            return master.ReadCoils(slaveId, startAddress, numCoils);
        }

        public void WriteSingleRegister(byte slaveId, ushort registerAddress, ushort value)
        {
            using var client = new TcpClient(_ip, _port);
            var factory = new ModbusFactory();
            var master = factory.CreateMaster(client);
            master.WriteSingleRegister(slaveId, registerAddress, value);
        }
    }
}
