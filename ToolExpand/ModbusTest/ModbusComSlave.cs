using System.ComponentModel;
using System.IO.Ports;
using NModbus;
using NModbus.Serial;

namespace ToolExpand.ModbusTest;

public class ModbusComSlave : ModbusSlave, IDisposable
{
    private readonly SerialPort _port = new();
    private readonly BackgroundWorker _worker = new () { WorkerSupportsCancellation = true };
    private IModbusSlaveNetwork? _modbusSlave;

    public ModbusComSlave(ILogShow logShow) : base(logShow)
    {
        _worker.DoWork += WorkerOnDoWork;
        _worker.RunWorkerAsync();
    }

    public void Open(byte station, string portName,  int baudRate, int dataBits,  Parity parity, StopBits stopBits)
    {
        try
        {
            _port.PortName = portName;
            _port.BaudRate = baudRate;
            _port.DataBits = dataBits;
            _port.Parity = parity;
            _port.StopBits = stopBits;
            _port.ReadTimeout = Timeout.Infinite;
            _port.WriteTimeout = Timeout.Infinite;
            _port.Open();
            _modbusSlave = ModbusFactory.CreateRtuSlaveNetwork(_port);
            _modbusSlave.AddSlave(ModbusFactory.CreateSlave(station, DataStore));
        }
        catch (Exception e)
        {
            LogShow.LogWarning($"监听失败 -> {e.Message}");
        }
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
            try
            {
                if (_modbusSlave is null)
                {
                    Thread.Sleep(1000);
                    continue;
                }

                _modbusSlave.ListenAsync();
            }
            catch (Exception)
            {
            }
        }
    }
    
    public void Close()
    {
        try
        {
            if (_modbusSlave is null) return;
            LogShow.LogInfo($"串口{_port.PortName} -> 已关闭");
            _modbusSlave.Dispose();
            if (!_port.IsOpen) return;
            _port.Close();
        }
        catch (Exception e)
        {
            LogShow.LogWarning($"关闭失败 -> {e.Message}");
        }
        finally
        {
            _modbusSlave = null;
        }
    }
    
    public void Dispose()
    {
        _worker.CancelAsync();
        _worker.Dispose();
        Close();
        GC.SuppressFinalize(this);
    }
}