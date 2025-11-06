using System.Collections.ObjectModel;
using CommunicationTestTool.Model;
using CommunicationTestTool.Service;
using ReactiveUI;
using ToolExpand.WebsocketTest;

namespace CommunicationTestTool.ViewModel.Websocket;

public class WebsocketClientViewModel : ReactiveObject, IDisposable
{
    private string _url = string.Empty;
    private bool _isHex = false;
    private bool _isAutoReturn = false;
    private bool _isCycleReturn = false;
    private string _data = string.Empty;
    private uint _cycle = 1000;
    private readonly LogService _log;
    private readonly JobService _jobService;
    private readonly WebsocketClient _client;

    public WebsocketClientViewModel(LogService log, JobService jobService)
    {
        _log = log;
        _jobService = jobService;
        _log.SetCollection(Logs);
        _client = new WebsocketClient(_log);
        _client.DataReceived += Received;
    }
    
    public ObservableCollection<LogModel> Logs { get; } = [];

    public string Url
    {
        set => this.RaiseAndSetIfChanged(ref _url, value);
        get => _url;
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
        _client.Close();
        if (string.IsNullOrWhiteSpace(Url)) return;
        _client.Open(Url);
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
            if (_client.Send(true, bytes))
                _log.LogInfo($"发送 {Url} ->\nHEX : {BitConverter.ToString(bytes)}\nUTF8 : {System.Text.Encoding.UTF8.GetString(bytes)}");
        }
        else
        { 
            var bytes = System.Text.Encoding.UTF8.GetBytes(Data);
            if (_client.Send(false, bytes))
            {
                _log.LogInfo($"发送 {Url} ->\nHEX : {BitConverter.ToString(bytes)}\nUTF8 : {Data}");
            }
        }
        
    }

    private void Received(byte[] data)
    {
        var text = System.Text.Encoding.UTF8.GetString(data);
        _log.LogInfo($"接收 {Url} ->\nHEX : {BitConverter.ToString(data)}\nUTF8 : {text}");
        if (IsAutoReturn)
            Send();
    }

    public void Dispose()
    {
        _client.Dispose();
        GC.SuppressFinalize(this);
    }
}