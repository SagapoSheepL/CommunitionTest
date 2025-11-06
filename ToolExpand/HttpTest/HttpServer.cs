using System.Collections.Concurrent;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Net;

namespace ToolExpand.HttpTest;

public class HttpServer : IDisposable
{
    private HttpListener? _listener;
    private readonly BackgroundWorker _worker = new () { WorkerSupportsCancellation = true };
    private readonly ConcurrentDictionary<string, byte[]> _clients = new();
    private readonly ILogShow _log;

    public HttpServer(ILogShow log)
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
                    var request = context.Request;
                    var response = context.Response;
                    var id = request.Url?.AbsolutePath ?? request.RemoteEndPoint.ToString();
                    if (_clients.TryGetValue(id, out var reply))
                    {
                        response.StatusCode = (int)HttpStatusCode.OK;
                        response.ContentType = request.ContentType;
                    }
                    else
                    {
                        response.StatusCode = (int)HttpStatusCode.NotFound;
                        response.ContentType = "text/plain";
                        reply = "404 Not Found"u8.ToArray();
                    }
                    response.OutputStream.Write(reply, 0, reply.Length);
                    response.OutputStream.Close();
                    response.OutputStream.Dispose();
                    response.Close();
                    _log.LogInfo($"发送 {id} ->\nHEX : {BitConverter.ToString(reply)}\nUTF8 : {System.Text.Encoding.UTF8.GetString(reply)}");
                    var buffer = new byte[1024 * 4];
                    var read = request.InputStream.Read(buffer, 0, buffer.Length);
                    if (read > 0)
                        DataReceived?.Invoke($"{id} [{request.HttpMethod}]", buffer.Take(read).ToArray());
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

    public void AddApi(string url, byte[] data)
    {
        Names.Add(url);
        _clients.TryAdd(url, data);
    }

    public void RemoveApi(string id)
    {
        Names.Remove(id);
        _clients.TryRemove(id, out _);
    }

    public void ClearApi()
    {
        Names.Clear();
        _clients.Clear();
    }

    public byte[] Get(string url)
    {
        return _clients.TryGetValue(url, out var data) ? data : [];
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