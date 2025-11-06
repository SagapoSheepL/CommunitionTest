using System.Collections.ObjectModel;
using System.Text;
using CommunicationTestTool.Model;
using CommunicationTestTool.Service;
using ReactiveUI;
using ToolExpand.HttpTest;

namespace CommunicationTestTool.ViewModel.Http;

public class HttpServerViewModel : ReactiveObject, IDisposable
{
    private int _localPort = 0;
    private bool _isHex = false;
    private string? _name = null;
    private string _data = string.Empty;
    private string _url = string.Empty;
    private readonly LogService _log;
    private readonly HttpServer _server;

    public HttpServerViewModel(LogService log)
    {
        _log = log;
        _log.SetCollection(Logs);
        _server = new HttpServer(_log);
        _server.DataReceived += Received;
    }
    
    public ObservableCollection<LogModel> Logs { get; } = [];
    
    public ObservableCollection<string> Names => _server.Names;

    public int LocalPort
    {
        get => _localPort;
        set => this.RaiseAndSetIfChanged(ref _localPort, value);
    }
    
    public bool IsHex
    {
        get => _isHex;
        set => this.RaiseAndSetIfChanged(ref _isHex, value);
    }

    public string? Name
    {
        set => this.RaiseAndSetIfChanged(ref _name, value);
        get => _name;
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
    
    public void OpenOrClose()
    {
        _server.Close();
        if (LocalPort > 0)
            _server.Open(LocalPort);
    }

    public void Add()
    {
        if (string.IsNullOrWhiteSpace(Url) || !Url.StartsWith('/'))
        {
            _log.LogInfo($"接口格式错误 -> {Url}");
            return;
        }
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
            _server.AddApi(Url, bytes);
        }
        else
            _server.AddApi(Url, Encoding.UTF8.GetBytes(Data));
        _log.LogInfo($"已添加接口 -> {Url}");
    }

    public void Remove()
    {
        if (Name is null) return;
        _server.RemoveApi(Name);
        _log.LogInfo($"已移除接口 -> {Name}");
    }

    public void Edit()
    {
        if (Name is null) return;
        var data = _server.Get(Name);
        Url = Name;
        Data = IsHex ? $"{BitConverter.ToString(data)}" : $"{Encoding.UTF8.GetString(data)}";
        _log.LogInfo($"已加载接口 -> {Name}");
    }

    public void Clear()
    {
        _server.ClearApi();
        _log.LogInfo($"已清空接口");
    }
    
    private void Received(string remote, byte[] data)
    {
        var text = Encoding.UTF8.GetString(data);
        _log.LogInfo($"接收 {remote} ->\nHEX : {BitConverter.ToString(data)}\nUTF8 : {text}");
    }

    public void Dispose()
    {
        _server.Dispose();
        GC.SuppressFinalize(this);
    }
}