using System.Collections.ObjectModel;
using System.IO.Ports;
using System.Threading.Channels;
using CommunicationTestTool.Model;
using CommunicationTestTool.Service;
using LiveChartsCore.Defaults;
using ReactiveUI;
using ToolExpand.ModbusTest;

namespace CommunicationTestTool.ViewModel.Modbus;

public class ModbusSerialClientViewModel : ReactiveObject, IDisposable
{
    private string _portName = string.Empty;
    private int _baudRate = 9600;
    private int _dataBits = 8;
    private Parity _parity =  Parity.None;
    private StopBits _stopBits = StopBits.One;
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
    private readonly ModbusComMaster _master;
    private readonly Channel<DateTimePoint> _channel = Channel.CreateUnbounded<DateTimePoint>();
    private uint _cycle = 0;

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
        
    public StopBits[] StopBitsArray { get; } = Enum.GetValues<StopBits>();
    
    public Parity[] ParityArray { get; } = Enum.GetValues<Parity>();
    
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
        if (string.IsNullOrWhiteSpace(_portName)) return;
        _master.Open(StationId, PortName, BaudRate, DataBits, Parity, StopBits);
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
    
    public ModbusSerialClientViewModel(LogService log, JobService jobService)
    {
        _log = log;
        _jobService = jobService;
        _log.SetCollection(Logs);
        _master = new ModbusComMaster(log);
        _ = UpdateAsync();
    }
}