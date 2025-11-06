using System.ComponentModel;
using System.Net;
using System.Net.Sockets;
using System.Net.WebSockets;

namespace ToolExpand.WebsocketTest;

public class WebsocketClient : IDisposable
{
    private ClientWebSocket? _client;
    private CancellationTokenSource? _cts;
    private readonly BackgroundWorker _worker = new () { WorkerSupportsCancellation = true };
    private readonly ILogShow _log;
    private bool isRunning = false;
    public WebsocketClient(ILogShow log)
    {
        _log = log;
        _worker.DoWork += WorkerOnDoWork;
        _worker.RunWorkerAsync();
    }

    private async void WorkerOnDoWork(object? sender, DoWorkEventArgs e)
    {
        try
        {
            var buffer = new byte[1024 * 4];
            while (true)
            {
                if (_worker.CancellationPending)
                {
                    e.Cancel = true;
                    break;
                }
                if (isRunning)
                {
                    try
                    {
                        var result = await _client!.ReceiveAsync(new Memory<byte>(buffer), _cts.Token);
                        if (result.MessageType is WebSocketMessageType.Close)
                            Close();
                        else
                        {
                            DataReceived?.Invoke(result.Count > buffer.Length
                                ? buffer
                                : buffer.Take(result.Count).ToArray());
                        }
                    }
                    catch (OperationCanceledException)
                    {

                    }
                    catch (Exception exception)
                    {
                        _log.LogWarning(exception.Message);
                        Close();
                    }
                }
                await Task.Delay(100);
            }
        }
        catch (Exception exception)
        {
            Console.WriteLine(exception);
        }
    }
    
    public event Action<byte[]>? DataReceived;

    public void Open(string url)
    {
        try
        {
            _client = new ClientWebSocket();
            _cts = new CancellationTokenSource();
            _client.ConnectAsync(new Uri(url), _cts.Token).ConfigureAwait(false).GetAwaiter().GetResult();
            _log.LogInfo($"已连接{url}");
            isRunning = true;
        }
        catch (Exception e)
        {
            _log.LogWarning($"连接失败 -> {e.Message}");
            Close();
        }
    }
    public void Close()
    {
        isRunning = false;
        try
        {
            if (_client?.State is WebSocketState.Open || _client?.State is WebSocketState.CloseReceived || _client?.State is WebSocketState.CloseSent)
            {
                _client.CloseAsync(WebSocketCloseStatus.NormalClosure,string.Empty, _cts!.Token).ConfigureAwait(false).GetAwaiter().GetResult();
                _log.LogInfo($"已断开连接");
            }
            _cts?.Cancel();
            _cts?.Dispose();
            _cts = null;
            _client?.Dispose();
            _client = null;
        }
        catch (Exception e)
        {
            _log.LogWarning($"断开连接失败 -> {e.Message}");
        }
    }

    public bool Send(bool type, byte[] data)
    {
        try
        {
            if (!isRunning) return false;
            _client!.SendAsync(
                new ArraySegment<byte>(data),
                type ? WebSocketMessageType.Binary : WebSocketMessageType.Text,
                true,
                _cts!.Token
            ).ConfigureAwait(false).GetAwaiter().GetResult();
            return true;
        }
        catch (Exception e)
        {
            _log.LogError(e.Message);
            return false;
        }
    }

    public void Dispose()
    {
        Close();
        _worker.CancelAsync();
        _worker.Dispose();
        GC.SuppressFinalize(this);
    }
}