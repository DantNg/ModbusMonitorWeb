namespace ModbusMonitorWeb.Services.Interfaces
{
    public interface IModbusService
    {
        ushort[] ReadHoldingRegisters(byte slaveId, ushort startAddress, ushort numRegisters);
        bool[] ReadCoils(byte slaveId, ushort startAddress, ushort numCoils);
        void WriteSingleRegister(byte slaveId, ushort registerAddress, ushort value);
    }
}
