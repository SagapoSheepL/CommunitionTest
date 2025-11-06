using System.ComponentModel;
using System.Net;
using System.Net.Sockets;

namespace ToolExpand.UDPTest;

public class UDPClient : IDisposable
{
    private UdpClient? _client;
    private readonly BackgroundWorker _worker = new () { WorkerSupportsCancellation = true };
    private readonly ILogShow _log;

    public UDPClient(ILogShow log)
    {
        _log = log;
        _worker.DoWork += WorkerOnDoWork;
        _worker.RunWorkerAsync();
    }

    private void WorkerOnDoWork(object? sender, DoWorkEventArgs e)
    {
        while (true)
        {
            if (_worker.CancellationPending)
            {
                e.Cancel = true;
                break;
            }
            if (_client is not null)
            {
                var ip = new IPEndPoint(IPAddress.Any, 0);
                var data = _client.Receive(ref ip);
                if (data.Length > 0)
                    DataReceived?.Invoke(ip, data);
            }
            Thread.Sleep(100);
        }
    }

    public event Action<IPEndPoint, byte[]>? DataReceived;

    public void Open(int port)
    {
        try
        {
            _client = new UdpClient(port);
            _log.LogInfo($"端口{port} -> 已监听");
        }
        catch (Exception e)
        {
            _log.LogWarning($"监听失败 -> {e.Message}");
        }
  
    }

    public void Close()
    {
        try
        {
            if (_client is null) return;
            _log.LogInfo($"端口{(_client.Client.LocalEndPoint as IPEndPoint)?.Port} -> 已停止监听");
            _client.Dispose();
        }
        catch (Exception e)
        {
            _log.LogWarning($"停止监听失败 -> {e.Message}");
        }
        finally
        {
            _client = null;
        }
    }

    public static bool Send(string ip, int port, byte[] data)
    {
        using var client = new UdpClient();
        var ipe = new IPEndPoint(IPAddress.Parse(ip), port);
        return client.Send(data, data.Length, ipe) == data.Length;
    }

    public void Dispose()
    {
        Close();
        _client?.Dispose();
        _client = null;
        _worker.CancelAsync();
        _worker.Dispose();
        GC.SuppressFinalize(this);
    }
}