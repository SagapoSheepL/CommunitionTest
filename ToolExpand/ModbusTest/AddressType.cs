namespace ToolExpand.ModbusTest;

public enum AddressType : byte
{
    InputRegisters = 0,
    HoldingRegisters = 1,
    CoilInputs = 2,
    CoilDiscretes = 3
}