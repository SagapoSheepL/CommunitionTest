using System.Collections.ObjectModel;
using System.IO.Ports;
using CommunicationTestTool.Model;
using CommunicationTestTool.Service;
using ReactiveUI;
using ToolExpand.SerialPortTest;

namespace CommunicationTestTool.ViewModel.SerialPort;

public class SerialPortClientViewModel : ReactiveObject, IDisposable
{
    private string _portName = string.Empty;
    private int _baudRate = 9600;
    private int _dataBits = 8;
    private Parity _parity =  Parity.None;
    private StopBits _stopBits = StopBits.One;
    private bool _isHex = false;
    private bool _isAutoReturn = false;
    private bool _isCycleReturn = false;
    private string _data = string.Empty;
    private uint _cycle = 1000;
    private readonly LogService _log;
    private readonly JobService _jobService;
    private readonly SerialPortClient _client;

    public SerialPortClientViewModel(LogService log, JobService jobService)
    {
        _log = log;
        _jobService = jobService;
        _log.SetCollection(Logs);
        _client = new SerialPortClient(_log);
        _client.DataReceived += Received;
    }

    public ObservableCollection<LogModel> Logs { get; } = [];
    
    public StopBits[] StopBitsArray { get; } = Enum.GetValues<StopBits>();
    
    public Parity[] ParityArray { get; } = Enum.GetValues<Parity>();

    public string PortName
    {
        set => this.RaiseAndSetIfChanged(ref _portName, value);
        get => _portName;
    }
    
    public int DataBits
    {
        set => this.RaiseAndSetIfChanged(ref _dataBits, value);
        get => _dataBits;
    }
    
    public int BaudRate
    {
        set => this.RaiseAndSetIfChanged(ref _baudRate, value);
        get => _baudRate;
    }
    
    public Parity Parity
    {
        set => this.RaiseAndSetIfChanged(ref _parity, value);
        get => _parity;
    }
    
    public StopBits StopBits
    {
        set => this.RaiseAndSetIfChanged(ref _stopBits, value);
        get => _stopBits;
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
        if (string.IsNullOrWhiteSpace(_portName)) return;
        _client.Open(PortName, BaudRate, DataBits, Parity, StopBits);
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
            if (_client.Send(bytes))
                _log.LogInfo($"发送 ->\nHEX : {BitConverter.ToString(bytes)}\nUTF8 : {System.Text.Encoding.UTF8.GetString(bytes)}");
        }
        else
        { 
            var bytes = System.Text.Encoding.UTF8.GetBytes(Data);
            if (_client.Send(bytes))
            {
                _log.LogInfo($"发送 ->\nHEX : {BitConverter.ToString(bytes)}\nUTF8 : {Data}");
            }
        }
        
    }

    private void Received(byte[] data)
    {
        var text = System.Text.Encoding.UTF8.GetString(data);
        _log.LogInfo($"接收 ->\nHEX : {BitConverter.ToString(data)}\nUTF8 : {text}");
        if (IsAutoReturn)
            Send();
    }

    public void Dispose()
    {
        _client.Dispose();
        GC.SuppressFinalize(this);
    }
}