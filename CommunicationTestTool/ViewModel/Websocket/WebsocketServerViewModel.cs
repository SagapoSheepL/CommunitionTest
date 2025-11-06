using System.Collections.ObjectModel;
using CommunicationTestTool.Model;
using CommunicationTestTool.Service;
using ReactiveUI;
using ToolExpand.WebsocketTest;

namespace CommunicationTestTool.ViewModel.Websocket;

public class WebsocketServerViewModel : ReactiveObject, IDisposable
{
    private int _localPort = 0;
    private bool _isHex = false;
    private bool _isAutoReturn = false;
    private bool _isCycleReturn = false;
    private string? _name = null;
    private string _data = string.Empty;
    private uint _cycle = 1000;
    private readonly LogService _log;
    private readonly JobService _jobService;
    private readonly WebsocketServer _server;

    public WebsocketServerViewModel(LogService log, JobService jobService)
    {
        _log = log;
        _jobService = jobService;
        _log.SetCollection(Logs);
        _server = new WebsocketServer(_log);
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

    public bool IsAutoReturn
    {
        get => _isAutoReturn;
        set => this.RaiseAndSetIfChanged(ref _isAutoReturn, value);
    }

    
    public bool IsCycleReturn
    {
        get => _isCycleReturn;
        set
        {
            this.RaiseAndSetIfChanged(ref _isCycleReturn, value);
            if (value)
                _jobService.AddJob(Cycle, Send);
            else
                _jobService.RemoveJob(Cycle, Send);
        }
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

    public uint Cycle
    {
        get => _cycle;
        set => this.RaiseAndSetIfChanged(ref _cycle, value);
    }
    
    public void OpenOrClose()
    {
        _server.Close();
        if (LocalPort > 0)
            _server.Open(LocalPort);
    }

    public void Clean()
    {
        Name = null;
    }
    
    public void Send()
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
            if (_server.Send(Name, true, bytes))
                _log.LogInfo($"发送 {Name} ->\nHEX : {BitConverter.ToString(bytes)}\nUTF8 : {System.Text.Encoding.UTF8.GetString(bytes)}");
        }
        else
        { 
            var bytes = System.Text.Encoding.UTF8.GetBytes(Data);
            if (_server.Send(Name, false, bytes))
            {
                _log.LogInfo($"发送 {Name} ->\nHEX : {BitConverter.ToString(bytes)}\nUTF8 : {Data}");
            }
        }
        
    }

    private void Received(string remote, byte[] data)
    {
        var text = System.Text.Encoding.UTF8.GetString(data);
        _log.LogInfo($"接收 {remote} ->\nHEX : {BitConverter.ToString(data)}\nUTF8 : {text}");
        if (IsAutoReturn)
            Send();
    }

    public void Dispose()
    {
        _server.Dispose();
        GC.SuppressFinalize(this);
    }
}