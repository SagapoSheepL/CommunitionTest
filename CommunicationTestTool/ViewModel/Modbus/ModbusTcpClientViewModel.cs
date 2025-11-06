using System.Collections.ObjectModel;
using System.Threading.Channels;
using CommunicationTestTool.Model;
using CommunicationTestTool.Service;
using LiveChartsCore.Defaults;
using ReactiveUI;
using ToolExpand.ModbusTest;

namespace CommunicationTestTool.ViewModel.Modbus;

public class ModbusTcpClientViewModel : ReactiveObject, IDisposable
{
    private int _localPort = 0;
    private string _remoteIp = string.Empty;
    private int _remotePort = 2000;
    private bool _isHex = false;
    private string _data = string.Empty;
    private ushort _startAddress = 0;
    private byte _stationId = 1;
    private DataType _dataType = DataType.Ushort;
    private DataFormat _dataFormat = DataFormat.ABCD;
    private AddressType _addressType = AddressType.HoldingRegisters;
    private bool _isOpen = false;
    private bool _isRunning = false;
    private uint _realCycle = 100;
    private readonly LogService _log;
    private readonly JobService _jobService;
    private readonly ModbusTcpMaster _master;
    private readonly Channel<DateTimePoint> _channel = Channel.CreateUnbounded<DateTimePoint>();
    private uint _cycle = 0;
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

    public string Data
    {
        get => _data;
        set => this.RaiseAndSetIfChanged(ref _data, value);
    }

    public ushort StartAddress
    {
        get => _startAddress;
        set => this.RaiseAndSetIfChanged(ref _startAddress, value);
    }

    public byte StationId
    {
        get => _stationId;
        set => this.RaiseAndSetIfChanged(ref _stationId, value);
    }

    public DataType DataType
    {
        get => _dataType;
        set => this.RaiseAndSetIfChanged(ref _dataType, value);
    }

    public DataFormat DataFormat
    {
        get => _dataFormat;
        set => this.RaiseAndSetIfChanged(ref _dataFormat, value);
    }

    public AddressType AddressType
    {
        get => _addressType;
        set => this.RaiseAndSetIfChanged(ref _addressType, value);
    }

    public bool IsOpen
    {
        get => _isOpen;
        set => this.RaiseAndSetIfChanged(ref _isOpen, value);
    }

    public bool IsRunning
    {
        get => _isRunning;
        set => this.RaiseAndSetIfChanged(ref _isRunning, value);
    }
    
    public Lock LockObj { get; } = new();

    public uint RealCycle
    {
        get => _realCycle;
        set => this.RaiseAndSetIfChanged(ref _realCycle, value);
    }
    
    public DataType[] DataTypes { get; } = Enum.GetValues<DataType>();

    public DataFormat[] DataFormats { get; } = Enum.GetValues<DataFormat>();

    public AddressType[] AddressTypes { get; } = Enum.GetValues<AddressType>();
    
    public ObservableCollection<LogModel> Logs { get; } = [];
    
    public ObservableCollection<DateTimePoint> Points { get; } = [];

    public Action? AutoScaleAction { get; set; } = null;
    
    public void Dispose()
    {
        _master.Dispose();
        GC.SuppressFinalize(this);
    }

    public void OpenOrClose()
    {
        _master.Close();
        if (LocalPort > 0)
            _master.Open(RemoteIp, RemotePort, StationId, LocalPort);
    }

    public void Read()
    {
        if (IsHex)
        {
            try
            {
                var len = Convert.ToUInt16(Data, 16);
                _master.Read(DataType, DataFormat, StartAddress, AddressType, len);
            }
            catch (Exception)
            {
                _master.Read(DataType, DataFormat, StartAddress, AddressType, 1);
            }
        }
        else
        {
            _master.Read(DataType, DataFormat, StartAddress, AddressType, ushort.TryParse(Data, out var len) ? len : 1);
        }
    }

    public void Write()
    {
        _master.Write(DataType, DataFormat, StartAddress, AddressType, Data, IsHex);
    }

    public void OpenDialog()
    {
        IsOpen = true;
    }
    
    public void StartOrStop()
    {
        if (IsRunning)
        {
            IsRunning = false;
            _jobService.RemoveJob(_cycle, Update);
        }
        else
        {
            IsRunning = true;
            AutoScale();
            lock (LockObj)
            {
                Points.Clear();
            }
            _cycle = RealCycle;
            _jobService.AddJob(_cycle, Update);
        }
    }

    public void AutoScale()
    {
        AutoScaleAction?.Invoke();
    }
    
    private void Update()
    {
        var value = _master.Read(DataType, DataFormat, StartAddress, AddressType);
        var dt = DateTime.Now;
        if (!_channel.Writer.TryWrite(new DateTimePoint(dt, value)))
            _log.LogWarning($"写入数据失败{value}");
    }

    private async Task UpdateAsync()
    {
        while (true)
        {
            var point = await _channel.Reader.ReadAsync();
            lock (LockObj)
            {
                Points.Add(point);
            }
        }
    }
    
    public ModbusTcpClientViewModel(LogService log, JobService jobService)
    {
        _log = log;
        _jobService = jobService;
        _log.SetCollection(Logs);
        _master = new ModbusTcpMaster(log);
        _ = UpdateAsync();
    }
}