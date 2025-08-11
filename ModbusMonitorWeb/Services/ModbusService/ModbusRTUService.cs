using ModbusMonitorWeb.Services.Interfaces;
using System;
using System.IO.Ports;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using NModbus;
using NModbus.Extensions.Enron;
using NModbus.Serial;
using NModbus.Utility;
namespace ModbusMonitorWeb.Services.ModbusService
{
    public class ModbusRTUService : IModbusService
    {
        private readonly string _portName;
        private readonly int _baudRate;

        public ModbusRTUService(string portName, int baudRate)
        {
            _portName = portName;
            _baudRate = baudRate;
        }

        public ushort[] ReadHoldingRegisters(byte slaveId, ushort startAddress, ushort numRegisters)
        {
            using var port = new SerialPort(_portName, _baudRate);
            port.Open();
            var factory = new ModbusFactory();
            var master = factory.CreateRtuMaster(port);
            return master.ReadHoldingRegisters(slaveId, startAddress, numRegisters);
        }

        public bool[] ReadCoils(byte slaveId, ushort startAddress, ushort numCoils)
        {
            using var port = new SerialPort(_portName, _baudRate);
            port.Open();
            var factory = new ModbusFactory();
            var master = factory.CreateRtuMaster(port);
            return master.ReadCoils(slaveId, startAddress, numCoils);
        }

        public void WriteSingleRegister(byte slaveId, ushort registerAddress, ushort value)
        {
            using var port = new SerialPort(_portName, _baudRate);
            port.Open();
            var factory = new ModbusFactory();
            var master = factory.CreateRtuMaster(port);
            master.WriteSingleRegister(slaveId, registerAddress, value);
        }
    }
}
