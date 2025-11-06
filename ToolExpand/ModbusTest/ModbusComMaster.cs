using System.IO.Ports;
using NModbus.Serial;

namespace ToolExpand.ModbusTest;

public class ModbusComMaster(ILogShow logShow) : ModbusMaster(logShow), IDisposable
{
    private readonly SerialPort _port = new();
    
    public void Open(byte stationId, string portName,  int baudRate, int dataBits,  Parity parity, StopBits stopBits)
    {
        try
        {
            StationId = stationId;
            _port.PortName = portName;
            _port.BaudRate = baudRate;
            _port.DataBits = dataBits;
            _port.Parity = parity;
            _port.StopBits = stopBits;
            _port.ReadTimeout = 5000;
            _port.WriteTimeout = 5000;
            _port.Open();
            LocalMaster = ModbusFactory.CreateRtuMaster(_port);
            LogShow.LogInfo($"串口{portName} -> 已打开");
        }
        catch (Exception e)
        {
            LogShow.LogWarning($"连接失败 -> {e.Message}");
        }
    }

    public void Close()
    {
        try
        {
            if (!_port.IsOpen) return;
            _port.Close();
            LocalMaster?.Dispose();
            LogShow.LogInfo($"串口{_port.PortName} -> 已关闭");
        }
        catch (Exception e)
        {
            LogShow.LogWarning($"关闭失败 -> {e.Message}");
        }
        finally
        {
            LocalMaster = null;
        }
    }
    
    public void Dispose()
    {
        Close();
        GC.SuppressFinalize(this);
    }
}