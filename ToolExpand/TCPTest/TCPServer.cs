using System.Collections.Concurrent;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Net;
using System.Net.Sockets;

namespace ToolExpand.TcpTest;

public class TCPServer : IDisposable
{
    private TcpListener? _listener;
    private readonly BackgroundWorker _worker = new () { WorkerSupportsCancellation = true };
    private readonly ConcurrentDictionary<string, (TcpClient client, NetworkStream stream)> _clients = new();
    private readonly ILogShow _log;

    public TCPServer(ILogShow log)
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
            if (_listener is not null)
            {
                try
                {
                    var client = _listener.AcceptTcpClient();
                    var stream = client.GetStream();
                    Names.Add(client.Client.RemoteEndPoint?.ToString()??string.Empty);
                    _clients.TryAdd(client.Client.RemoteEndPoint?.ToString()??string.Empty, new ValueTuple<TcpClient, NetworkStream>(client, stream));
                    _log.LogInfo($"{client.Client.RemoteEndPoint}已连接");
                    Task.Run(() =>
                    {
                        using (client)
                        {
                            while (client.Connected)
                            {
                                try
                                {
                                    var data = new byte[1024];
                                    var bytesRead = stream.Read(data, 0, data.Length);
                                    switch (bytesRead)
                                    {
                                        case > 0:
                                            DataReceived?.Invoke(client.Client.RemoteEndPoint, data.Take(bytesRead).ToArray());
                                            break;
                                        case 0:
                                            _clients.TryRemove(client.Client.RemoteEndPoint?.ToString()??string.Empty, out _);
                                            Names.Remove(client.Client.RemoteEndPoint?.ToString()??string.Empty);
                                            break;
                                    }
                                }
                                catch (Exception exception)
                                {
                                    _log.LogWarning(exception.Message);
                                    _clients.TryRemove(client.Client?.RemoteEndPoint?.ToString()??string.Empty, out _);
                                    Names.Remove(client.Client?.RemoteEndPoint?.ToString()??string.Empty);
                                    break;
                                }
                            }
                        }
                    });
                }
                catch (Exception exception)
                {
                    _log.LogWarning(exception.Message);
                }
            }
            Thread.Sleep(100);
        }
    }

    public event Action<EndPoint?, byte[]>? DataReceived;

    public void Open(int port)
    {
        try
        {
            _listener = new TcpListener(IPAddress.Any, port);
            _listener.Start();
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
            if (_listener is null) return;
            _log.LogInfo($"端口{(_listener.LocalEndpoint as IPEndPoint)?.Port} -> 已停止监听");
            foreach (var item in _clients.Values)
            {
                item.stream.Close();
                item.stream.Dispose();
                item.client.Close();
                item.client.Dispose();
            }
            _clients.Clear();
            Names.Clear();
            _listener.Stop();
            _listener.Dispose();
        }
        catch (Exception e)
        {
            _log.LogWarning($"停止监听失败 -> {e.Message}");
        }
        finally
        {
            _listener = null;
        }
    }

    public bool Send(string? id, byte[] data)
    {
        if (id is null)
        {
            if (_clients.IsEmpty) return false;
            foreach (var item in _clients.Values)
            {
                item.stream.Write(data, 0, data.Length);
            }
        }
        else
        {
            if (!_clients.TryGetValue(id, out var item)) return false;
            item.stream.Write(data, 0, data.Length);
        }
        return true;
    }

    public void Dispose()
    {
        Close();
        _worker.CancelAsync();
        _worker.Dispose();
        GC.SuppressFinalize(this);
    }

    public ObservableCollection<string> Names { get; } = [];
}