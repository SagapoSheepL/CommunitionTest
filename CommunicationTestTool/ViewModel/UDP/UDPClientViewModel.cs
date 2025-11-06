using System.Collections.ObjectModel;
using System.Net;
using CommunicationTestTool.Model;
using CommunicationTestTool.Service;
using ReactiveUI;
using ToolExpand.UDPTest;

namespace CommunicationTestTool.ViewModel.UDP;

public class UDPClientViewModel : ReactiveObject, IDisposable
{
    private int _localPort = 0;
    private string _remoteIp = string.Empty;
    private int _remotePort = 2000;
    private bool _isHex = false;
    private bool _isAutoReturn = false;
    private bool _isCycleReturn = false;
    private string _data = string.Empty;
    private uint _cycle = 1000;
    private readonly LogService _log;
    private readonly JobService _jobService;
    private readonly UDPClient _client;

    public UDPClientViewModel(LogService log, JobService jobService)
    {
        _log = log;
        _jobService = jobService;
        _log.SetCollection(Logs);
        _client = new UDPClient(_log);
        _client.DataReceived += Received;
    }
    
    public ObservableCollection<LogModel> Logs { get; } = [];

    public int LocalPort
    {
        get => _localPort;
        set => this.RaiseAndSetIfChanged(ref _localPort, value);
    }

    public string RemoteIp
    {
        get => _remoteIp;
        set => this.RaiseAndSetIfChanged(ref _remoteIp, value);
    }

    public int RemotePort
    {
        get => _remotePort;
        set => this.RaiseAndSetIfChanged(ref _remotePort, value);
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
        if (LocalPort <= 0) return;
        _client.Open(LocalPort);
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
            if (UDPClient.Send(RemoteIp, RemotePort, bytes))
                _log.LogInfo($"发送 {RemoteIp}:{RemotePort} ->\nHEX : {BitConverter.ToString(bytes)}\nUTF8 : {System.Text.Encoding.UTF8.GetString(bytes)}");
        }
        else
        { 
            var bytes = System.Text.Encoding.UTF8.GetBytes(Data);
            if (UDPClient.Send(RemoteIp, RemotePort, bytes))
            {
                _log.LogInfo($"发送 {RemoteIp}:{RemotePort} ->\nHEX : {BitConverter.ToString(bytes)}\nUTF8 : {Data}");
            }
        }
        
    }

    private void Received(IPEndPoint remote, byte[] data)
    {
        RemoteIp = remote.Address.ToString();
        RemotePort = remote.Port;
        var text = System.Text.Encoding.UTF8.GetString(data);
        _log.LogInfo($"接收 {RemoteIp}:{RemotePort} ->\nHEX : {BitConverter.ToString(data)}\nUTF8 : {text}");
        if (IsAutoReturn)
            Send();
    }

    public void Dispose()
    {
        _client.Dispose();
        GC.SuppressFinalize(this);
    }
}