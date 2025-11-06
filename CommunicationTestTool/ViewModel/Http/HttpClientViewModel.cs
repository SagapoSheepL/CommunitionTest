using System.Collections.ObjectModel;
using System.Text;
using CommunicationTestTool.Model;
using CommunicationTestTool.Service;
using ReactiveUI;
using HttpClient = ToolExpand.HttpTest.HttpClient;

namespace CommunicationTestTool.ViewModel.Http;

public class HttpClientViewModel : ReactiveObject, IDisposable
{
    private bool _isHex = false;
    private string _method = "GET";
    private string _data = string.Empty;
    private string _url = string.Empty;
    private StringValue? _selected = null;
    private ushort _timeout = 5000;
    private string _contentType = "application/json";
    private readonly LogService _log;
    private readonly HttpClient _client;

    public bool IsHex
    {
        get => _isHex;
        set => this.RaiseAndSetIfChanged(ref _isHex, value);
    }
    
    public string Data
    {
        get => _data;
        set => this.RaiseAndSetIfChanged(ref _data, value);
    }
    
    public string Url
    {
        get => _url;
        set => this.RaiseAndSetIfChanged(ref _url, value);
    }

    public string Method
    {
        get => _method;
        set => this.RaiseAndSetIfChanged(ref _method, value);
    }

    public string ContentType
    {
        get => _contentType;
        set => this.RaiseAndSetIfChanged(ref _contentType, value);
    }

    public StringValue? Selected
    {
        get => _selected;
        set => this.RaiseAndSetIfChanged(ref _selected, value);
    }

    public ushort Timeout
    {
        get => _timeout;
        set => this.RaiseAndSetIfChanged(ref _timeout, value);
    }
    
    public HttpClientViewModel(LogService log)
    {
        _log = log;
        _log.SetCollection(Logs);
        _client = new HttpClient(_log);
    }

    public string[] Methods { get; } = [ 
        "GET",
        "PUT",
        "POST",
        "DELETE",
        "HEAD",
        "PATCH",
        "OPTIONS",
        "TRACE",
        "CONNECT"
    ];

    public string[] ContentTypes { get; } = [
        "text/plain",
        "text/html",
        "application/javascript",
        "application/xml",
        "application/json"
    ];
    
    public ObservableCollection<LogModel> Logs { get; } = [];
    
    public ObservableCollection<StringValue> Headers { get; } = [];

    public void Send()
    {
        if (string.IsNullOrWhiteSpace(Url))
        {
            _log.LogInfo($"接口格式错误 -> {Url}");
            return;
        }
        if (string.IsNullOrWhiteSpace(Method))
        {
            _log.LogInfo($"方法格式错误 -> {Url}");
            return;
        }

        if (string.IsNullOrWhiteSpace(Data))
            _client.Send(Url, null, Method, ContentType, Headers.Select(x => (x.Key, x.Value)).ToArray(), Timeout);
        else
        {
            if (IsHex)
            {
                var chars = Data.Split('-');
                var bytes = new byte[chars.Length];
                for (var i = 0; i < chars.Length; i++)
                {
                    try
                    {
                        bytes[i] = Convert.ToByte(chars[i], 16);
                    }
                    catch (Exception)
                    {
                        bytes[i] = 0;
                    }
                }
                _client.Send(Url, bytes, Method, ContentType, Headers.Select(x => (x.Key, x.Value)).ToArray(), Timeout);
            }
            else
                _client.Send(Url, Encoding.UTF8.GetBytes(Data), Method, ContentType, Headers.Select(x => (x.Key, x.Value)).ToArray(), Timeout);
        }
    }

    public void Add()
    {
        Headers.Add(new StringValue(string.Empty, string.Empty));
    }

    public void Remove()
    {
        if (Selected is not null)
            Headers.Remove(Selected);
    }

    public void Clear()
    {
        Headers.Clear();
    }
    
    public void Dispose()
    {
        GC.SuppressFinalize(this);
    }
}