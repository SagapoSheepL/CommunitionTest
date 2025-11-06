using System.Net;
using System.Net.Sockets;

namespace ToolExpand.ModbusTest;

public class ModbusTcpMaster(ILogShow logShow) : ModbusMaster(logShow), IDisposable
{
    private TcpClient? _client;
    
    public void Open(string ip, int port, byte station, int? localPort = null)
    {
        try
        {
            StationId = station;
            _client = new TcpClient();
            if (localPort.HasValue)
                _client.Client.Bind(new IPEndPoint(IPAddress.Any, localPort.Value));
            _client.Connect(ip, port);
            LocalMaster = ModbusFactory.CreateMaster(_client);
            LogShow.LogInfo($"端口{localPort} -> 已连接{ip}:{port}");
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
            LocalMaster?.Dispose();
            _client?.Close();
            _client?.Dispose();
            _client = null;
            LogShow.LogInfo($"已断开连接");
        }
        catch (Exception e)
        {
            LogShow.LogWarning($"断开连接失败 -> {e.Message}");
        }
        finally
        {
            _client = null;
            LocalMaster = null;
        }
    }
    
    public void Dispose()
    {
        Close();
        GC.SuppressFinalize(this);
    }
}