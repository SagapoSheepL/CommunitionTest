using NModbus;
using NModbus.Data;
using NModbus.Device;

namespace ToolExpand.ModbusTest;

public abstract class ModbusSlave
{
    protected readonly IModbusFactory ModbusFactory;
    protected readonly ILogShow LogShow;
    protected readonly SlaveDataStore DataStore = new();
    protected ModbusSlave(ILogShow logShow)
    {
        LogShow = logShow;
        ModbusFactory = new ModbusFactory(logger: new ModbusLogger(logShow));
        DataStore.HoldingRegisters.AfterWrite += HoldingRegistersOnAfterWrite;
        DataStore.InputRegisters.AfterWrite += InputRegistersOnAfterWrite;
        DataStore.CoilDiscretes.AfterWrite += CoilDiscreteOnAfterWrite;
        DataStore.CoilInputs.AfterWrite += CoilInputsOnAfterWrite;
    }
    private static ushort[] RegistersOnAfterWrite(object? sender, PointEventArgs e)
    {
        return sender is not PointSource<ushort> points ? [] : points.ReadPoints(e.StartAddress, e.NumberOfPoints);
    }
    
    private void HoldingRegistersOnAfterWrite(object? sender, PointEventArgs e)
    {
        var data = RegistersOnAfterWrite(sender, e);
        LogShow.LogInfo($"开始地址=<{e.StartAddress}>,长度=<{e.NumberOfPoints}> 保持寄存器写入 -> [{string.Join(',', data)}]");
    }
    
    private void InputRegistersOnAfterWrite(object? sender, PointEventArgs e)
    {
        var data = RegistersOnAfterWrite(sender, e);
        LogShow.LogInfo($"开始地址=<{e.StartAddress}>,长度=<{e.NumberOfPoints}> 输入寄存器写入 -> [{string.Join(',', data)}]");
    }
    
    private static bool[] CoilOnAfterWrite(object? sender, PointEventArgs e)
    {
        return sender is not PointSource<bool> points ? [] : points.ReadPoints(e.StartAddress, e.NumberOfPoints);
    }
    
    private void CoilDiscreteOnAfterWrite(object? sender, PointEventArgs e)
    {
        var data = CoilOnAfterWrite(sender, e);
        LogShow.LogInfo($"开始地址=<{e.StartAddress}>,长度=<{e.NumberOfPoints}> 离散线圈写入 -> [{string.Join(',', data)}]");
    }
    
    private void CoilInputsOnAfterWrite(object? sender, PointEventArgs e)
    {
        var data = CoilOnAfterWrite(sender, e);
        LogShow.LogInfo($"开始地址=<{e.StartAddress}>,长度=<{e.NumberOfPoints}> 输入线圈写入 -> [{string.Join(',', data)}]");
    }

    private void WriteHolding(ushort startAddress, ushort[] points)
    {
        DataStore.HoldingRegisters.WritePoints(startAddress, points);
    }

    private ushort[] ReadHolding(ushort startAddress, ushort numberOfPoints)
    {
        return DataStore.HoldingRegisters.ReadPoints(startAddress, numberOfPoints);
    }

    private void WriteInput(ushort startAddress, ushort[] points)
    {
        DataStore.InputRegisters.WritePoints(startAddress, points);
    }

    private ushort[] ReadInput(ushort startAddress, ushort numberOfPoints)
    {
        return DataStore.InputRegisters.ReadPoints(startAddress, numberOfPoints);
    }

    private void WriteInputs(ushort startAddress, bool[] points)
    {
        DataStore.CoilInputs.WritePoints(startAddress, points);
    }

    private bool[] ReadInputs(ushort startAddress, ushort numberOfPoints)
    {
        return DataStore.CoilInputs.ReadPoints(startAddress, numberOfPoints);
    }

    private void WriteDiscretes(ushort startAddress, bool[] points)
    {
        DataStore.CoilDiscretes.WritePoints(startAddress, points);
    }

    private bool[] ReadDiscretes(ushort startAddress, ushort numberOfPoints)
    {
        return DataStore.CoilDiscretes.ReadPoints(startAddress, numberOfPoints);
    }
    
    public void Write(DataType dataType, DataFormat dataFormat, ushort startAddress, AddressType addressType, string data, bool isHex)
    {
        if (string.IsNullOrEmpty(data))
        {
            LogShow.LogWarning("写入数据为空");
            return;
        }
        switch (dataType)
        {
            case DataType.Bool:
                var boolArray = ModbusUtils.ToBoolArray(data.Split('-'), isHex);
                switch (addressType)
                {
                    case AddressType.InputRegisters:
                        WriteInput(startAddress, ModbusUtils.BoolArrayToUshortArray(boolArray, dataFormat));
                        break;
                    case AddressType.HoldingRegisters:
                        WriteHolding(startAddress, ModbusUtils.BoolArrayToUshortArray(boolArray, dataFormat));
                        break;
                    case AddressType.CoilInputs:
                        WriteInputs(startAddress, boolArray);
                        break;
                    case AddressType.CoilDiscretes:
                        WriteDiscretes(startAddress, boolArray);
                        break;
                    default:
                        LogShow.LogInfo($"未知的地址类型");
                        return;
                }
                LogShow.LogInfo($"开始地址=<{startAddress}>,地址类型=<{addressType}> 写入 -> " +
                                $"\n[{string.Join(',', boolArray)}]" + 
                                $"\n[{ModbusUtils.ToHexString(boolArray)}]");
                break;
            case DataType.Byte:
                var byteArray = ModbusUtils.ToByteArray(data.Split('-'), isHex);
                switch (addressType)
                {
                    case AddressType.InputRegisters:
                        WriteInput(startAddress, ModbusUtils.ValueArrayToUshortArray(byteArray, dataFormat));
                        break;
                    case AddressType.HoldingRegisters:
                        WriteHolding(startAddress, ModbusUtils.ValueArrayToUshortArray(byteArray, dataFormat));
                        break;
                    case AddressType.CoilInputs:
                        WriteInputs(startAddress, ModbusUtils.ValueArrayToBoolArray(byteArray));
                        break;
                    case AddressType.CoilDiscretes:
                        WriteDiscretes(startAddress, ModbusUtils.ValueArrayToBoolArray(byteArray));
                        break;
                    default:
                        LogShow.LogInfo($"未知的地址类型");
                        return;
                }
                LogShow.LogInfo($"开始地址=<{startAddress}>,地址类型=<{addressType}> 写入 -> " +
                                $"\n[{string.Join(',', byteArray)}]" + 
                                $"\n[{ModbusUtils.ToHexString(byteArray)}]");
                break;
            case DataType.Sbyte:
                var sbyteArray = ModbusUtils.ToSbyteArray(data.Split('-'), isHex);
                switch (addressType)
                {
                    case AddressType.InputRegisters:
                        WriteInput(startAddress, ModbusUtils.ValueArrayToUshortArray(sbyteArray, dataFormat));
                        break;
                    case AddressType.HoldingRegisters:
                        WriteHolding(startAddress, ModbusUtils.ValueArrayToUshortArray(sbyteArray, dataFormat));
                        break;
                    case AddressType.CoilInputs:
                        WriteInputs(startAddress, ModbusUtils.ValueArrayToBoolArray(sbyteArray));
                        break;
                    case AddressType.CoilDiscretes:
                        WriteDiscretes(startAddress, ModbusUtils.ValueArrayToBoolArray(sbyteArray));
                        break;
                    default:
                        LogShow.LogInfo($"未知的地址类型");
                        return;
                }
                LogShow.LogInfo($"开始地址=<{startAddress}>,地址类型=<{addressType}> 写入 -> " +
                                $"\n[{string.Join(',', sbyteArray)}]" + 
                                $"\n[{ModbusUtils.ToHexString(sbyteArray)}]");
                break;
            case DataType.String:
                var strBytes = System.Text.Encoding.UTF8.GetBytes(data);
                switch (addressType)
                {
                    case AddressType.InputRegisters:
                        WriteInput(startAddress, ModbusUtils.ValueArrayToUshortArray(strBytes, dataFormat));
                        break;
                    case AddressType.HoldingRegisters:
                        WriteHolding(startAddress, ModbusUtils.ValueArrayToUshortArray(strBytes, dataFormat));
                        break;
                    case AddressType.CoilInputs:
                        WriteInputs(startAddress, ModbusUtils.ValueArrayToBoolArray(strBytes));
                        break;
                    case AddressType.CoilDiscretes:
                        WriteDiscretes(startAddress, ModbusUtils.ValueArrayToBoolArray(strBytes));
                        break;
                    default:
                        LogShow.LogInfo($"未知的地址类型");
                        return;
                }
                LogShow.LogInfo($"开始地址=<{startAddress}>,地址类型=<{addressType}> 写入 -> " +
                                $"\n[{data}]" + 
                                $"\n[{ModbusUtils.ToHexString(strBytes)}]");
                break;
            case DataType.Short:
                var shortArray = ModbusUtils.ToShortArray(data.Split('-'), isHex);
                switch (addressType)
                {
                    case AddressType.InputRegisters:
                        WriteInput(startAddress, ModbusUtils.ValueArrayToUshortArray(shortArray, dataFormat));
                        break;
                    case AddressType.HoldingRegisters:
                        WriteHolding(startAddress, ModbusUtils.ValueArrayToUshortArray(shortArray, dataFormat));
                        break;
                    case AddressType.CoilInputs:
                        WriteInputs(startAddress, ModbusUtils.ValueArrayToBoolArray(shortArray, dataFormat));
                        break;
                    case AddressType.CoilDiscretes:
                        WriteDiscretes(startAddress, ModbusUtils.ValueArrayToBoolArray(shortArray, dataFormat));
                        break;
                    default:
                        LogShow.LogInfo($"未知的地址类型");
                        return;
                }
                LogShow.LogInfo($"开始地址=<{startAddress}>,地址类型=<{addressType}> 写入 -> " +
                                $"\n[{string.Join(',', shortArray)}]" + 
                                $"\n[{ModbusUtils.ToHexString(shortArray)}]");
                break;
            case DataType.Ushort:
                var ushortArray = ModbusUtils.ToUshortArray(data.Split('-'), isHex);
                switch (addressType)
                {
                    case AddressType.InputRegisters:
                        WriteInput(startAddress, ModbusUtils.ValueArrayToUshortArray(ushortArray, dataFormat));
                        break;
                    case AddressType.HoldingRegisters:
                        WriteHolding(startAddress, ModbusUtils.ValueArrayToUshortArray(ushortArray, dataFormat));
                        break;
                    case AddressType.CoilInputs:
                        WriteInputs(startAddress, ModbusUtils.UshortArrayToBoolArray(ushortArray, dataFormat));
                        break;
                    case AddressType.CoilDiscretes:
                        WriteDiscretes(startAddress, ModbusUtils.UshortArrayToBoolArray(ushortArray, dataFormat));
                        break;
                    default:
                        LogShow.LogInfo($"未知的地址类型");
                        return;
                }
                LogShow.LogInfo($"开始地址=<{startAddress}>,地址类型=<{addressType}> 写入 -> " +
                                $"\n[{string.Join(',', ushortArray)}]" + 
                                $"\n[{ModbusUtils.ToHexString(ushortArray)}]");
                break;
            case DataType.Int:
                var intArray = ModbusUtils.ToIntArray(data.Split('-'), isHex);
                switch (addressType)
                {
                    case AddressType.InputRegisters:
                        WriteInput(startAddress, ModbusUtils.ValueArrayToUshortArray(intArray, dataFormat));
                        break;
                    case AddressType.HoldingRegisters:
                        WriteHolding(startAddress, ModbusUtils.ValueArrayToUshortArray(intArray, dataFormat));
                        break;
                    case AddressType.CoilInputs:
                        WriteInputs(startAddress, ModbusUtils.ValueArrayToBoolArray(intArray, dataFormat));
                        break;
                    case AddressType.CoilDiscretes:
                        WriteDiscretes(startAddress, ModbusUtils.ValueArrayToBoolArray(intArray, dataFormat));
                        break;
                    default:
                        LogShow.LogInfo($"未知的地址类型");
                        return;
                }
                LogShow.LogInfo($"开始地址=<{startAddress}>,地址类型=<{addressType}> 写入 -> " +
                                $"\n[{string.Join(',', intArray)}]" + 
                                $"\n[{ModbusUtils.ToHexString(intArray)}]");
                break;
            case DataType.Uint:
                var uintArray = ModbusUtils.ToUintArray(data.Split('-'), isHex);
                switch (addressType)
                {
                    case AddressType.InputRegisters:
                        WriteInput(startAddress, ModbusUtils.ValueArrayToUshortArray(uintArray, dataFormat));
                        break;
                    case AddressType.HoldingRegisters:
                        WriteHolding(startAddress, ModbusUtils.ValueArrayToUshortArray(uintArray, dataFormat));
                        break;
                    case AddressType.CoilInputs:
                        WriteInputs(startAddress, ModbusUtils.ValueArrayToBoolArray(uintArray, dataFormat));
                        break;
                    case AddressType.CoilDiscretes:
                        WriteDiscretes(startAddress, ModbusUtils.ValueArrayToBoolArray(uintArray, dataFormat));
                        break;
                    default:
                        LogShow.LogInfo($"未知的地址类型");
                        return;
                }
                LogShow.LogInfo($"开始地址=<{startAddress}>,地址类型=<{addressType}> 写入 -> " +
                                $"\n[{string.Join(',', uintArray)}]" + 
                                $"\n[{ModbusUtils.ToHexString(uintArray)}]");
                break;
            case DataType.Long:
                var longArray = ModbusUtils.ToLongArray(data.Split('-'), isHex);
                switch (addressType)
                {
                    case AddressType.InputRegisters:
                        WriteInput(startAddress, ModbusUtils.ValueArrayToUshortArray(longArray, dataFormat));
                        break;
                    case AddressType.HoldingRegisters:
                        WriteHolding(startAddress, ModbusUtils.ValueArrayToUshortArray(longArray, dataFormat));
                        break;
                    case AddressType.CoilInputs:
                        WriteInputs(startAddress, ModbusUtils.ValueArrayToBoolArray(longArray, dataFormat));
                        break;
                    case AddressType.CoilDiscretes:
                        WriteDiscretes(startAddress, ModbusUtils.ValueArrayToBoolArray(longArray, dataFormat));
                        break;
                    default:
                        LogShow.LogInfo($"未知的地址类型");
                        return;
                }
                LogShow.LogInfo($"开始地址=<{startAddress}>,地址类型=<{addressType}> 写入 -> " +
                                $"\n[{string.Join(',', longArray)}]" + 
                                $"\n[{ModbusUtils.ToHexString(longArray)}]");
                break;
            case DataType.Ulong:
                var ulongArray = ModbusUtils.ToUlongArray(data.Split('-'), isHex);
                switch (addressType)
                {
                    case AddressType.InputRegisters:
                        WriteInput(startAddress, ModbusUtils.ValueArrayToUshortArray(ulongArray, dataFormat));
                        break;
                    case AddressType.HoldingRegisters:
                        WriteHolding(startAddress, ModbusUtils.ValueArrayToUshortArray(ulongArray, dataFormat));
                        break;
                    case AddressType.CoilInputs:
                        WriteInputs(startAddress, ModbusUtils.ValueArrayToBoolArray(ulongArray, dataFormat));
                        break;
                    case AddressType.CoilDiscretes:
                        WriteDiscretes(startAddress, ModbusUtils.ValueArrayToBoolArray(ulongArray, dataFormat));
                        break;
                    default:
                        LogShow.LogInfo($"未知的地址类型");
                        return;
                }
                LogShow.LogInfo($"开始地址=<{startAddress}>,地址类型=<{addressType}> 写入 -> " +
                                $"\n[{string.Join(',', ulongArray)}]" + 
                                $"\n[{ModbusUtils.ToHexString(ulongArray)}]");
                break;
            case DataType.Float:
                var floatArray = ModbusUtils.ToFloatArray(data.Split('-'), isHex);
                switch (addressType)
                {
                    case AddressType.InputRegisters:
                        WriteInput(startAddress, ModbusUtils.ValueArrayToUshortArray(floatArray, dataFormat));
                        break;
                    case AddressType.HoldingRegisters:
                        WriteHolding(startAddress, ModbusUtils.ValueArrayToUshortArray(floatArray, dataFormat));
                        break;
                    case AddressType.CoilInputs:
                        WriteInputs(startAddress, ModbusUtils.ValueArrayToBoolArray(floatArray, dataFormat));
                        break;
                    case AddressType.CoilDiscretes:
                        WriteDiscretes(startAddress, ModbusUtils.ValueArrayToBoolArray(floatArray, dataFormat));
                        break;
                    default:
                        LogShow.LogInfo($"未知的地址类型");
                        return;
                }
                LogShow.LogInfo($"开始地址=<{startAddress}>,地址类型=<{addressType}> 写入 -> " +
                                $"\n[{string.Join(',', floatArray)}]" + 
                                $"\n[{ModbusUtils.ToHexString(floatArray)}]");
                break;
            case DataType.Double:
                var doubleArray = ModbusUtils.ToDoubleArray(data.Split('-'), isHex);
                switch (addressType)
                {
                    case AddressType.InputRegisters:
                        WriteInput(startAddress, ModbusUtils.ValueArrayToUshortArray(doubleArray, dataFormat));
                        break;
                    case AddressType.HoldingRegisters:
                        WriteHolding(startAddress, ModbusUtils.ValueArrayToUshortArray(doubleArray, dataFormat));
                        break;
                    case AddressType.CoilInputs:
                        WriteInputs(startAddress, ModbusUtils.ValueArrayToBoolArray(doubleArray, dataFormat));
                        break;
                    case AddressType.CoilDiscretes:
                        WriteDiscretes(startAddress, ModbusUtils.ValueArrayToBoolArray(doubleArray, dataFormat));
                        break;
                    default:
                        LogShow.LogInfo($"未知的地址类型");
                        return;
                }
                LogShow.LogInfo($"开始地址=<{startAddress}>,地址类型=<{addressType}> 写入 -> " +
                                $"\n[{string.Join(',', doubleArray)}]" + 
                                $"\n[{ModbusUtils.ToHexString(doubleArray)}]");
                break;
            default:
                LogShow.LogWarning($"未知的数据类型");
                return;
        }
    }
    
    public void Read(DataType dataType, DataFormat dataFormat, ushort startAddress, AddressType addressType, int length)
    {
        switch (dataType)
        {
            case DataType.Bool:
                bool[] boolArray;
                switch (addressType)
                {
                    case AddressType.InputRegisters:
                        boolArray = ModbusUtils.UshortArrayToBoolArray(ReadInput(startAddress, (ushort)((length + 15) / 16)), dataFormat);
                        break;
                    case AddressType.HoldingRegisters:
                        boolArray = ModbusUtils.UshortArrayToBoolArray(ReadHolding(startAddress, (ushort)((length + 15) / 16)), dataFormat);
                        break;
                    case AddressType.CoilInputs:
                        boolArray = ReadInputs(startAddress, (ushort)length);
                        break;
                    case AddressType.CoilDiscretes:
                        boolArray = ReadDiscretes(startAddress, (ushort)length);
                        break;
                    default:
                        LogShow.LogInfo($"未知的地址类型");
                        return;
                }
                LogShow.LogInfo($"开始地址=<{startAddress}>,地址类型=<{addressType}> 读取 -> " +
                                $"\n[{string.Join(',', boolArray)}]" + 
                                $"\n[{ModbusUtils.ToHexString(boolArray)}]");
                break;
            case DataType.Byte:
                byte[] byteArray;
                switch (addressType)
                {
                    case AddressType.InputRegisters:
                        byteArray = ModbusUtils.UshortArrayToByteArray(ReadInput(startAddress, (ushort)((length + 1) / 2)), dataFormat);
                        break;
                    case AddressType.HoldingRegisters:
                        byteArray = ModbusUtils.UshortArrayToByteArray(ReadHolding(startAddress, (ushort)((length + 1) / 2)), dataFormat);
                        break;
                    case AddressType.CoilInputs:
                        byteArray = ModbusUtils.BoolArrayToByteArray(ReadInputs(startAddress, (ushort)(length * 8)));
                        break;
                    case AddressType.CoilDiscretes:
                        byteArray = ModbusUtils.BoolArrayToByteArray(ReadDiscretes(startAddress, (ushort)(length * 8)));
                        break;
                    default:
                        LogShow.LogInfo($"未知的地址类型");
                        return;
                }
                LogShow.LogInfo($"开始地址=<{startAddress}>,地址类型=<{addressType}> 读取 -> " +
                                $"\n[{string.Join(',', byteArray)}]" + 
                                $"\n[{ModbusUtils.ToHexString(byteArray)}]");
                break;
            case DataType.Sbyte:
                sbyte[] sbyteArray;
                switch (addressType)
                {
                    case AddressType.InputRegisters:
                        sbyteArray = ModbusUtils.UshortArrayToSbyteArray(ReadInput(startAddress, (ushort)((length + 1) / 2)), dataFormat);
                        break;
                    case AddressType.HoldingRegisters:
                        sbyteArray = ModbusUtils.UshortArrayToSbyteArray(ReadHolding(startAddress, (ushort)((length + 1) / 2)), dataFormat);
                        break;
                    case AddressType.CoilInputs:
                        sbyteArray = ModbusUtils.BoolArrayToSbyteArray(ReadInputs(startAddress, (ushort)(length * 8)));
                        break;
                    case AddressType.CoilDiscretes:
                        sbyteArray = ModbusUtils.BoolArrayToSbyteArray(ReadDiscretes(startAddress, (ushort)(length * 8)));
                        break;
                    default:
                        LogShow.LogInfo($"未知的地址类型");
                        return;
                }
                LogShow.LogInfo($"开始地址=<{startAddress}>,地址类型=<{addressType}> 读取 -> " +
                                $"\n[{string.Join(',', sbyteArray)}]" + 
                                $"\n[{ModbusUtils.ToHexString(sbyteArray)}]");
                break;
            case DataType.String:
                byte[] charArray;
                switch (addressType)
                {
                    case AddressType.InputRegisters:
                        charArray = ModbusUtils.UshortArrayToByteArray(ReadInput(startAddress, (ushort)((length + 1) / 2)), dataFormat);
                        break;
                    case AddressType.HoldingRegisters:
                        charArray = ModbusUtils.UshortArrayToByteArray(ReadHolding(startAddress, (ushort)((length + 1) / 2)), dataFormat);
                        break;
                    case AddressType.CoilInputs:
                        charArray = ModbusUtils.BoolArrayToByteArray(ReadInputs(startAddress, (ushort)(length * 8)));
                        break;
                    case AddressType.CoilDiscretes:
                        charArray = ModbusUtils.BoolArrayToByteArray(ReadDiscretes(startAddress, (ushort)(length * 8)));
                        break;
                    default:
                        LogShow.LogInfo($"未知的地址类型");
                        return;
                }
                LogShow.LogInfo($"开始地址=<{startAddress}>,地址类型=<{addressType}> 读取 -> " +
                                $"\n[{System.Text.Encoding.UTF8.GetString(charArray)}]" + 
                                $"\n[{ModbusUtils.ToHexString(charArray)}]");
                break;
            case DataType.Short:
                short[] shortArray;
                switch (addressType)
                {
                    case AddressType.InputRegisters:
                        shortArray = ModbusUtils.UshortArrayToShortArray(ReadInput(startAddress, (ushort)length), dataFormat);
                        break;
                    case AddressType.HoldingRegisters:
                        shortArray = ModbusUtils.UshortArrayToShortArray(ReadHolding(startAddress, (ushort)length), dataFormat);
                        break;
                    case AddressType.CoilInputs:
                        shortArray = ModbusUtils.BoolArrayToShortArray(ReadInputs(startAddress, (ushort)(length * 16)), dataFormat);
                        break;
                    case AddressType.CoilDiscretes:
                        shortArray = ModbusUtils.BoolArrayToShortArray(ReadDiscretes(startAddress, (ushort)(length * 16)), dataFormat);
                        break;
                    default:
                        LogShow.LogInfo($"未知的地址类型");
                        return;
                }
                LogShow.LogInfo($"开始地址=<{startAddress}>,地址类型=<{addressType}> 读取 -> " +
                                $"\n[{string.Join(',', shortArray)}]" + 
                                $"\n[{ModbusUtils.ToHexString(shortArray)}]");
                break;
            case DataType.Ushort:
                ushort[] ushortArray;
                switch (addressType)
                {
                    case AddressType.InputRegisters:
                        ushortArray = ModbusUtils.UshortArrayToUshortArray(ReadInput(startAddress, (ushort)length), dataFormat);
                        break;
                    case AddressType.HoldingRegisters:
                        ushortArray = ModbusUtils.UshortArrayToUshortArray(ReadHolding(startAddress, (ushort)length), dataFormat);
                        break;
                    case AddressType.CoilInputs:
                        ushortArray = ModbusUtils.BoolArrayToUshortArray(ReadInputs(startAddress, (ushort)(length * 16)), dataFormat);
                        break;
                    case AddressType.CoilDiscretes:
                        ushortArray = ModbusUtils.BoolArrayToUshortArray(ReadDiscretes(startAddress, (ushort)(length * 16)), dataFormat);
                        break;
                    default:
                        LogShow.LogInfo($"未知的地址类型");
                        return;
                }
                LogShow.LogInfo($"开始地址=<{startAddress}>,地址类型=<{addressType}> 读取 -> " +
                                $"\n[{string.Join(',', ushortArray)}]" + 
                                $"\n[{ModbusUtils.ToHexString(ushortArray)}]");
                break;
            case DataType.Int:
                int[] intArray;
                switch (addressType)
                {
                    case AddressType.InputRegisters:
                        intArray = ModbusUtils.UshortArrayToIntArray(ReadInput(startAddress, (ushort)(length * 2)), dataFormat);
                        break;
                    case AddressType.HoldingRegisters:
                        intArray = ModbusUtils.UshortArrayToIntArray(ReadHolding(startAddress, (ushort)(length * 2)), dataFormat);
                        break;
                    case AddressType.CoilInputs:
                        intArray = ModbusUtils.BoolArrayToIntArray(ReadInputs(startAddress, (ushort)(length * 32)), dataFormat);
                        break;
                    case AddressType.CoilDiscretes:
                        intArray = ModbusUtils.BoolArrayToIntArray(ReadDiscretes(startAddress, (ushort)(length * 32)), dataFormat);
                        break;
                    default:
                        LogShow.LogInfo($"未知的地址类型");
                        return;
                }
                LogShow.LogInfo($"开始地址=<{startAddress}>,地址类型=<{addressType}> 读取 -> " +
                                $"\n[{string.Join(',', intArray)}]" + 
                                $"\n[{ModbusUtils.ToHexString(intArray)}]");
                break;
            case DataType.Uint:
                uint[] uintArray;
                switch (addressType)
                {
                    case AddressType.InputRegisters:
                        uintArray = ModbusUtils.UshortArrayToUintArray(ReadInput(startAddress, (ushort)(length * 2)), dataFormat);
                        break;
                    case AddressType.HoldingRegisters:
                        uintArray = ModbusUtils.UshortArrayToUintArray(ReadHolding(startAddress, (ushort)(length * 2)), dataFormat);
                        break;
                    case AddressType.CoilInputs:
                        uintArray = ModbusUtils.BoolArrayToUintArray(ReadInputs(startAddress, (ushort)(length * 32)), dataFormat);
                        break;
                    case AddressType.CoilDiscretes:
                        uintArray = ModbusUtils.BoolArrayToUintArray(ReadDiscretes(startAddress, (ushort)(length * 32)), dataFormat);
                        break;
                    default:
                        LogShow.LogInfo($"未知的地址类型");
                        return;
                }
                LogShow.LogInfo($"开始地址=<{startAddress}>,地址类型=<{addressType}> 读取 -> " +
                                $"\n[{string.Join(',', uintArray)}]" + 
                                $"\n[{ModbusUtils.ToHexString(uintArray)}]");
                break;
            case DataType.Long:
                long[] longArray;
                switch (addressType)
                {
                    case AddressType.InputRegisters:
                        longArray = ModbusUtils.UshortArrayToLongArray(ReadInput(startAddress, (ushort)(length * 4)), dataFormat);
                        break;
                    case AddressType.HoldingRegisters:
                        longArray = ModbusUtils.UshortArrayToLongArray(ReadHolding(startAddress, (ushort)(length * 4)), dataFormat);
                        break;
                    case AddressType.CoilInputs:
                        longArray = ModbusUtils.BoolArrayToLongArray(ReadInputs(startAddress, (ushort)(length * 64)), dataFormat);
                        break;
                    case AddressType.CoilDiscretes:
                        longArray = ModbusUtils.BoolArrayToLongArray(ReadDiscretes(startAddress, (ushort)(length * 64)), dataFormat);
                        break;
                    default:
                        LogShow.LogInfo($"未知的地址类型");
                        return;
                }
                LogShow.LogInfo($"开始地址=<{startAddress}>,地址类型=<{addressType}> 读取 -> " +
                                $"\n[{string.Join(',', longArray)}]" + 
                                $"\n[{ModbusUtils.ToHexString(longArray)}]");
                break;
            case DataType.Ulong:
                ulong[] ulongArray;
                switch (addressType)
                {
                    case AddressType.InputRegisters:
                        ulongArray = ModbusUtils.UshortArrayToUlongArray(ReadInput(startAddress, (ushort)(length * 4)), dataFormat);
                        break;
                    case AddressType.HoldingRegisters:
                        ulongArray = ModbusUtils.UshortArrayToUlongArray(ReadHolding(startAddress, (ushort)(length * 4)), dataFormat);
                        break;
                    case AddressType.CoilInputs:
                        ulongArray = ModbusUtils.BoolArrayToUlongArray(ReadInputs(startAddress, (ushort)(length * 64)), dataFormat);
                        break;
                    case AddressType.CoilDiscretes:
                        ulongArray = ModbusUtils.BoolArrayToUlongArray(ReadDiscretes(startAddress, (ushort)(length * 64)), dataFormat);
                        break;
                    default:
                        LogShow.LogInfo($"未知的地址类型");
                        return;
                }
                LogShow.LogInfo($"开始地址=<{startAddress}>,地址类型=<{addressType}> 读取 -> " +
                                $"\n[{string.Join(',', ulongArray)}]" + 
                                $"\n[{ModbusUtils.ToHexString(ulongArray)}]");
                break;
            case DataType.Float:
                float[] floatArray;
                switch (addressType)
                {
                    case AddressType.InputRegisters:
                        floatArray = ModbusUtils.UshortArrayToFloatArray(ReadInput(startAddress, (ushort)(length * 2)), dataFormat);
                        break;
                    case AddressType.HoldingRegisters:
                        floatArray = ModbusUtils.UshortArrayToFloatArray(ReadHolding(startAddress, (ushort)(length * 2)), dataFormat);
                        break;
                    case AddressType.CoilInputs:
                        floatArray = ModbusUtils.BoolArrayToFloatArray(ReadInputs(startAddress, (ushort)(length * 32)), dataFormat);
                        break;
                    case AddressType.CoilDiscretes:
                        floatArray = ModbusUtils.BoolArrayToFloatArray(ReadDiscretes(startAddress, (ushort)(length * 32)), dataFormat);
                        break;
                    default:
                        LogShow.LogInfo($"未知的地址类型");
                        return;
                }
                LogShow.LogInfo($"开始地址=<{startAddress}>,地址类型=<{addressType}> 读取 -> " +
                                $"\n[{string.Join(',', floatArray)}]" + 
                                $"\n[{ModbusUtils.ToHexString(floatArray)}]");
                break;
            case DataType.Double:
                double[] doubleArray;
                switch (addressType)
                {
                    case AddressType.InputRegisters:
                        doubleArray = ModbusUtils.UshortArrayToDoubleArray(ReadInput(startAddress, (ushort)(length * 4)), dataFormat);
                        break;
                    case AddressType.HoldingRegisters:
                        doubleArray = ModbusUtils.UshortArrayToDoubleArray(ReadHolding(startAddress, (ushort)(length * 4)), dataFormat);
                        break;
                    case AddressType.CoilInputs:
                        doubleArray = ModbusUtils.BoolArrayToDoubleArray(ReadInputs(startAddress, (ushort)(length * 64)), dataFormat);
                        break;
                    case AddressType.CoilDiscretes:
                        doubleArray = ModbusUtils.BoolArrayToDoubleArray(ReadDiscretes(startAddress, (ushort)(length * 64)), dataFormat);
                        break;
                    default:
                        LogShow.LogInfo($"未知的地址类型");
                        return;
                }
                LogShow.LogInfo($"开始地址=<{startAddress}>,地址类型=<{addressType}> 读取 -> " +
                                $"\n[{string.Join(',', doubleArray)}]" + 
                                $"\n[{ModbusUtils.ToHexString(doubleArray)}]");
                break;
            default:
                LogShow.LogWarning($"未知的数据类型");
                return;
        }
    }

    public double Read(DataType dataType, DataFormat dataFormat, ushort startAddress, AddressType addressType)
    {
        switch (dataType)
        {
            case DataType.Bool:
                bool[] boolArray;
                switch (addressType)
                {
                    case AddressType.InputRegisters:
                        boolArray = ModbusUtils.UshortArrayToBoolArray(ReadInput(startAddress, 1), dataFormat);
                        break;
                    case AddressType.HoldingRegisters:
                        boolArray = ModbusUtils.UshortArrayToBoolArray(ReadHolding(startAddress, 1), dataFormat);
                        break;
                    case AddressType.CoilInputs:
                        boolArray = ReadInputs(startAddress, 1);
                        break;
                    case AddressType.CoilDiscretes:
                        boolArray = ReadDiscretes(startAddress, 1);
                        break;
                    default:
                        LogShow.LogInfo($"未知的地址类型");
                        return 0D;
                }
                return boolArray[0] ? 1D : 0D;
            case DataType.Byte:
                byte[] byteArray;
                switch (addressType)
                {
                    case AddressType.InputRegisters:
                        byteArray = ModbusUtils.UshortArrayToByteArray(ReadInput(startAddress, 1), dataFormat);
                        break;
                    case AddressType.HoldingRegisters:
                        byteArray = ModbusUtils.UshortArrayToByteArray(ReadHolding(startAddress, 1), dataFormat);
                        break;
                    case AddressType.CoilInputs:
                        byteArray = ModbusUtils.BoolArrayToByteArray(ReadInputs(startAddress, 8));
                        break;
                    case AddressType.CoilDiscretes:
                        byteArray = ModbusUtils.BoolArrayToByteArray(ReadDiscretes(startAddress, 8));
                        break;
                    default:
                        LogShow.LogInfo($"未知的地址类型");
                        return 0D;
                }
                return byteArray[0];
            case DataType.Sbyte:
                sbyte[] sbyteArray;
                switch (addressType)
                {
                    case AddressType.InputRegisters:
                        sbyteArray = ModbusUtils.UshortArrayToSbyteArray(ReadInput(startAddress, 1), dataFormat);
                        break;
                    case AddressType.HoldingRegisters:
                        sbyteArray = ModbusUtils.UshortArrayToSbyteArray(ReadHolding(startAddress, 1), dataFormat);
                        break;
                    case AddressType.CoilInputs:
                        sbyteArray = ModbusUtils.BoolArrayToSbyteArray(ReadInputs(startAddress, 8));
                        break;
                    case AddressType.CoilDiscretes:
                        sbyteArray = ModbusUtils.BoolArrayToSbyteArray(ReadDiscretes(startAddress, 8));
                        break;
                    default:
                        LogShow.LogInfo($"未知的地址类型");
                        return 0D;
                }
                return sbyteArray[0];
            case DataType.String:
                byte[] charArray;
                switch (addressType)
                {
                    case AddressType.InputRegisters:
                        charArray = ModbusUtils.UshortArrayToByteArray(ReadInput(startAddress, 1), dataFormat);
                        break;
                    case AddressType.HoldingRegisters:
                        charArray = ModbusUtils.UshortArrayToByteArray(ReadHolding(startAddress, 1), dataFormat);
                        break;
                    case AddressType.CoilInputs:
                        charArray = ModbusUtils.BoolArrayToByteArray(ReadInputs(startAddress, 8));
                        break;
                    case AddressType.CoilDiscretes:
                        charArray = ModbusUtils.BoolArrayToByteArray(ReadDiscretes(startAddress, 8));
                        break;
                    default:
                        LogShow.LogInfo($"未知的地址类型");
                        return 0D;
                }
                return charArray[0];
            case DataType.Short:
                short[] shortArray;
                switch (addressType)
                {
                    case AddressType.InputRegisters:
                        shortArray = ModbusUtils.UshortArrayToShortArray(ReadInput(startAddress, 1), dataFormat);
                        break;
                    case AddressType.HoldingRegisters:
                        shortArray = ModbusUtils.UshortArrayToShortArray(ReadHolding(startAddress, 1), dataFormat);
                        break;
                    case AddressType.CoilInputs:
                        shortArray = ModbusUtils.BoolArrayToShortArray(ReadInputs(startAddress, 16), dataFormat);
                        break;
                    case AddressType.CoilDiscretes:
                        shortArray = ModbusUtils.BoolArrayToShortArray(ReadDiscretes(startAddress, 16), dataFormat);
                        break;
                    default:
                        LogShow.LogInfo($"未知的地址类型");
                        return 0D;
                }
                return shortArray[0];
            case DataType.Ushort:
                ushort[] ushortArray;
                switch (addressType)
                {
                    case AddressType.InputRegisters:
                        ushortArray = ModbusUtils.UshortArrayToUshortArray(ReadInput(startAddress, 1), dataFormat);
                        break;
                    case AddressType.HoldingRegisters:
                        ushortArray = ModbusUtils.UshortArrayToUshortArray(ReadHolding(startAddress, 1), dataFormat);
                        break;
                    case AddressType.CoilInputs:
                        ushortArray = ModbusUtils.BoolArrayToUshortArray(ReadInputs(startAddress, 16), dataFormat);
                        break;
                    case AddressType.CoilDiscretes:
                        ushortArray = ModbusUtils.BoolArrayToUshortArray(ReadDiscretes(startAddress, 16), dataFormat);
                        break;
                    default:
                        LogShow.LogInfo($"未知的地址类型");
                        return 0D;
                }
                return ushortArray[0];
            case DataType.Int:
                int[] intArray;
                switch (addressType)
                {
                    case AddressType.InputRegisters:
                        intArray = ModbusUtils.UshortArrayToIntArray(ReadInput(startAddress, 2), dataFormat);
                        break;
                    case AddressType.HoldingRegisters:
                        intArray = ModbusUtils.UshortArrayToIntArray(ReadHolding(startAddress, 2), dataFormat);
                        break;
                    case AddressType.CoilInputs:
                        intArray = ModbusUtils.BoolArrayToIntArray(ReadInputs(startAddress, 32), dataFormat);
                        break;
                    case AddressType.CoilDiscretes:
                        intArray = ModbusUtils.BoolArrayToIntArray(ReadDiscretes(startAddress, 32), dataFormat);
                        break;
                    default:
                        LogShow.LogInfo($"未知的地址类型");
                        return 0D;
                }
                return intArray[0];
            case DataType.Uint:
                uint[] uintArray;
                switch (addressType)
                {
                    case AddressType.InputRegisters:
                        uintArray = ModbusUtils.UshortArrayToUintArray(ReadInput(startAddress, 2), dataFormat);
                        break;
                    case AddressType.HoldingRegisters:
                        uintArray = ModbusUtils.UshortArrayToUintArray(ReadHolding(startAddress, 2), dataFormat);
                        break;
                    case AddressType.CoilInputs:
                        uintArray = ModbusUtils.BoolArrayToUintArray(ReadInputs(startAddress, 32), dataFormat);
                        break;
                    case AddressType.CoilDiscretes:
                        uintArray = ModbusUtils.BoolArrayToUintArray(ReadDiscretes(startAddress, 32), dataFormat);
                        break;
                    default:
                        LogShow.LogInfo($"未知的地址类型");
                        return 0D;
                }
                return uintArray[0];
            case DataType.Long:
                long[] longArray;
                switch (addressType)
                {
                    case AddressType.InputRegisters:
                        longArray = ModbusUtils.UshortArrayToLongArray(ReadInput(startAddress, 4), dataFormat);
                        break;
                    case AddressType.HoldingRegisters:
                        longArray = ModbusUtils.UshortArrayToLongArray(ReadHolding(startAddress, 4), dataFormat);
                        break;
                    case AddressType.CoilInputs:
                        longArray = ModbusUtils.BoolArrayToLongArray(ReadInputs(startAddress, 64), dataFormat);
                        break;
                    case AddressType.CoilDiscretes:
                        longArray = ModbusUtils.BoolArrayToLongArray(ReadDiscretes(startAddress, 64), dataFormat);
                        break;
                    default:
                        LogShow.LogInfo($"未知的地址类型");
                        return 0D;
                }
                return longArray[0];
            case DataType.Ulong:
                ulong[] ulongArray;
                switch (addressType)
                {
                    case AddressType.InputRegisters:
                        ulongArray = ModbusUtils.UshortArrayToUlongArray(ReadInput(startAddress, 4), dataFormat);
                        break;
                    case AddressType.HoldingRegisters:
                        ulongArray = ModbusUtils.UshortArrayToUlongArray(ReadHolding(startAddress, 4), dataFormat);
                        break;
                    case AddressType.CoilInputs:
                        ulongArray = ModbusUtils.BoolArrayToUlongArray(ReadInputs(startAddress, 64), dataFormat);
                        break;
                    case AddressType.CoilDiscretes:
                        ulongArray = ModbusUtils.BoolArrayToUlongArray(ReadDiscretes(startAddress, 64), dataFormat);
                        break;
                    default:
                        LogShow.LogInfo($"未知的地址类型");
                        return 0;
                }
                return ulongArray[0];
            case DataType.Float:
                float[] floatArray;
                switch (addressType)
                {
                    case AddressType.InputRegisters:
                        floatArray = ModbusUtils.UshortArrayToFloatArray(ReadInput(startAddress, 2), dataFormat);
                        break;
                    case AddressType.HoldingRegisters:
                        floatArray = ModbusUtils.UshortArrayToFloatArray(ReadHolding(startAddress, 2), dataFormat);
                        break;
                    case AddressType.CoilInputs:
                        floatArray = ModbusUtils.BoolArrayToFloatArray(ReadInputs(startAddress, 32), dataFormat);
                        break;
                    case AddressType.CoilDiscretes:
                        floatArray = ModbusUtils.BoolArrayToFloatArray(ReadDiscretes(startAddress, 32), dataFormat);
                        break;
                    default:
                        LogShow.LogInfo($"未知的地址类型");
                        return 0D;
                }
                return floatArray[0];
            case DataType.Double:
                double[] doubleArray;
                switch (addressType)
                {
                    case AddressType.InputRegisters:
                        doubleArray = ModbusUtils.UshortArrayToDoubleArray(ReadInput(startAddress, 4), dataFormat);
                        break;
                    case AddressType.HoldingRegisters:
                        doubleArray = ModbusUtils.UshortArrayToDoubleArray(ReadHolding(startAddress, 4), dataFormat);
                        break;
                    case AddressType.CoilInputs:
                        doubleArray = ModbusUtils.BoolArrayToDoubleArray(ReadInputs(startAddress, 64), dataFormat);
                        break;
                    case AddressType.CoilDiscretes:
                        doubleArray = ModbusUtils.BoolArrayToDoubleArray(ReadDiscretes(startAddress, 64), dataFormat);
                        break;
                    default:
                        LogShow.LogInfo($"未知的地址类型");
                        return 0D;
                }
                return doubleArray[0];
            default:
                LogShow.LogWarning($"未知的数据类型");
                return 0D;
        }
    }
}