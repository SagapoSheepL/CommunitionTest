using System.Net;
using System.Net.Sockets;
using NModbus;

namespace ToolExpand.ModbusTest;

public class ModbusTcpSlave(ILogShow logShow) : ModbusSlave(logShow), IDisposable
{
    private TcpListener? _listener;
    private IModbusSlaveNetwork? _modbusSlave;

    public void Open(int port, byte station)
    {
        try
        {
            _listener = new TcpListener(IPAddress.Any, port);
            _modbusSlave = ModbusFactory.CreateSlaveNetwork(_listener);
            _modbusSlave.AddSlave(ModbusFactory.CreateSlave(station, DataStore));
            _modbusSlave.ListenAsync();
        }
        catch (Exception e)
        {
            LogShow.LogWarning($"监听失败 -> {e.Message}");
        }
    }
    
    public void Close()
    {
        try
        {
            if (_listener is null) return;
            if (_modbusSlave is null) return;
            LogShow.LogInfo($"端口{(_listener.LocalEndpoint as IPEndPoint)?.Port} -> 已停止监听");
            _modbusSlave.Dispose();
            _listener.Stop();
            _listener.Dispose();
        }
        catch (Exception e)
        {
            LogShow.LogWarning($"停止监听失败 -> {e.Message}");
        }
        finally
        {
            _listener = null;
            _modbusSlave = null;
        }
    }
    
    public void Dispose()
    {
        Close();
        GC.SuppressFinalize(this);
    }
}