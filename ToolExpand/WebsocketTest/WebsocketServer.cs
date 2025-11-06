using System.Collections.Concurrent;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Net;
using System.Net.WebSockets;

namespace ToolExpand.WebsocketTest;

public class WebsocketServer : IDisposable
{
    private HttpListener? _listener;
    private readonly BackgroundWorker _worker = new () { WorkerSupportsCancellation = true };
    private readonly ConcurrentDictionary<string, (WebSocket ws, CancellationTokenSource cts)> _clients = new();
    private readonly ILogShow _log;

    public WebsocketServer(ILogShow log)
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
                    var context = _listener.GetContext();
                    var id = context.Request.Url?.AbsolutePath ?? context.Request.RemoteEndPoint.ToString();
                    if (context.Request.IsWebSocketRequest)
                    {
                        Names.Add(id);
                        var wc = context.AcceptWebSocketAsync(null).ConfigureAwait(false).GetAwaiter().GetResult();
                        var tp = (wc.WebSocket, new CancellationTokenSource());
                        _clients.TryAdd(id, tp);
                        _log.LogInfo($"{id} -> 已连接");
                        Task.Run(() =>
                        {
                            var buffer = new byte[1024 * 4];
                            while (!tp.Item2.IsCancellationRequested)
                            {
                                try
                                {
                                    var result = tp.WebSocket.ReceiveAsync(new Memory<byte>(buffer), tp.Item2.Token)
                                        .ConfigureAwait(false).GetAwaiter().GetResult();
                                    if (result.MessageType is WebSocketMessageType.Close)
                                        break;
                                    else
                                    {
                                        DataReceived?.Invoke(id,
                                            result.Count > buffer.Length
                                                ? buffer
                                                : buffer.Take(result.Count).ToArray());
                                    }
                                }
                                catch (Exception exception)
                                {
                                    _log.LogWarning(exception.Message);
                                    break;
                                }
                                finally
                                {
                                    tp.Item2.Cancel();
                                    tp.Item2.Dispose();
                                    tp.WebSocket.CloseAsync(WebSocketCloseStatus.NormalClosure, string.Empty, CancellationToken.None);
                                    tp.WebSocket.Dispose();
                                    _clients.TryRemove(id, out _);
                                    Names.Remove(id);
                                    _log.LogInfo($"{id} -> 已断开连接");
                                }
                            }
                        });
                    }
                    else
                    {
                        _log.LogInfo($"{id} -> 非Websocket连接");
                    }
                }
                catch (Exception exception)
                {
                    _log.LogWarning(exception.Message);
                }
            }
            Thread.Sleep(100);
        }
    }

    public event Action<string, byte[]>? DataReceived;

    public void Open(int port)
    {
        try
        {
            _listener = new HttpListener();
            _listener.Prefixes.Add($"http://*:{port}/");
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
            _log.LogInfo($"端口{_listener.Prefixes.First()} -> 已停止监听");
            foreach (var item in _clients.Values)
            {
                item.cts.Cancel();
                item.ws.CloseAsync(WebSocketCloseStatus.NormalClosure,  string.Empty, CancellationToken.None);
                item.ws.Dispose();
                item.cts.Dispose();
            }
            _clients.Clear();
            Names.Clear();
            _listener.Stop();
            _listener.Abort();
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

    public bool Send(string? id, bool type, byte[] data)
    {
        if (id is null)
        {
            if (_clients.IsEmpty) return false;
            foreach (var item in _clients.Values)
            {
                item.ws.SendAsync(
                    new ArraySegment<byte>(data),
                    type ? WebSocketMessageType.Binary : WebSocketMessageType.Text,
                    true,
                    item.cts.Token
                ).ConfigureAwait(false).GetAwaiter().GetResult();
            }
        }
        else
        {
            if (!_clients.TryGetValue(id, out var item)) return false;
            item.ws.SendAsync(
                new ArraySegment<byte>(data),
                type ? WebSocketMessageType.Binary : WebSocketMessageType.Text,
                true,
                item.cts.Token
            ).ConfigureAwait(false).GetAwaiter().GetResult();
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