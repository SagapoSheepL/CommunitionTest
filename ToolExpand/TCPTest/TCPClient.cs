using System.ComponentModel;
using System.Net;
using System.Net.Sockets;

namespace ToolExpand.TcpTest;

public class TCPClient : IDisposable
{
    private TcpClient? _client;
    private readonly BackgroundWorker _worker = new () { WorkerSupportsCancellation = true };
    private readonly ILogShow _log;
    private NetworkStream? _stream;

    public TCPClient(ILogShow log)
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
            if (_stream is not null)
            {
                try
                {
                    var data = new byte[1024];
                    var bytesRead = _stream.Read(data, 0, data.Length);
                    if (bytesRead > 0)
                        DataReceived?.Invoke(data.Take(bytesRead).ToArray());
                }
                catch (Exception exception)
                {
                    _log.LogWarning(exception.Message);
                    Close();
                }
            }
            Thread.Sleep(100);
        }
    }
    
    public event Action<byte[]>? DataReceived;

    public void Open(string ip, int port, int? localPort = null)
    {
        try
        {
            _client = new TcpClient();
            if (localPort.HasValue)
                _client.Client.Bind(new IPEndPoint(IPAddress.Any, localPort.Value));
            _client.Connect(ip, port);
            _stream = _client.GetStream();
            _log.LogInfo($"端口{localPort} -> 已连接{ip}:{port}");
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
            if (_stream is null) return;
            _stream.Close();
            _stream.Dispose();
            _stream = null;
            _client?.Close();
            _client?.Dispose();
            _client = null;
            _log.LogInfo($"已断开连接");
        }
        catch (Exception e)
        {
            _log.LogWarning($"断开连接失败 -> {e.Message}");
        }
    }

    public bool Send(byte[] data)
    {
        if (_stream is null) return false;
        _stream.Write(data, 0, data.Length);
        return true;
    }

    public void Dispose()
    {
        Close();
        _worker.CancelAsync();
        _worker.Dispose();
        GC.SuppressFinalize(this);
    }
}