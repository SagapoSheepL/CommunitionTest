using System.IO.Ports;

namespace ToolExpand.SerialPortTest;

public class SerialPortClient : IDisposable
{
    private readonly SerialPort _port = new();
    private readonly ILogShow _log;

    public SerialPortClient(ILogShow log)
    {
        _log = log;
        _port.DataReceived += (s, e) =>
        {
            try
            {
                var data = new byte[_port.BytesToRead];
                _port.Read(data, 0, data.Length);
                DataReceived?.Invoke(data);
            }
            catch (Exception exception)
            {
                DataReceived?.Invoke(System.Text.Encoding.UTF8.GetBytes(exception.Message));
            }
        };
    }

    public event Action<byte[]>? DataReceived;

    public void Open(string portName,  int baudRate, int dataBits,  Parity parity, StopBits stopBits)
    {
        try
        {
            _port.PortName = portName;
            _port.BaudRate = baudRate;
            _port.DataBits = dataBits;
            _port.Parity = parity;
            _port.StopBits = stopBits;
            _port.Open();
            _log.LogInfo($"串口{portName} -> 已打开");
        }
        catch (Exception e)
        {
            _log.LogWarning($"连接失败 -> {e.Message}");
        }
    }

    public void Close()
    {
        try
        {
            if (!_port.IsOpen) return;
            _port.Close();
            _log.LogInfo($"串口{_port.PortName} -> 已关闭");
        }
        catch (Exception e)
        {
            _log.LogWarning($"关闭失败 -> {e.Message}");
        }
    }

    public bool Send(byte[] data)
    {
        if (!_port.IsOpen) return false;
        _port.Write(data, 0, data.Length);
        return true;
    }

    public void Dispose()
    {
        Close();
        _port.Dispose();
        GC.SuppressFinalize(this);
    }
}