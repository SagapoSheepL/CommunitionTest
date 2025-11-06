using Avalonia.Controls;
using CommunicationTestTool.ViewModel.Modbus;

namespace CommunicationTestTool.View.Modbus;

public partial class ModbusTcpServer : UserControl
{
    public ModbusTcpServer()
    {
        InitializeComponent();
    }

    public ModbusTcpServer(ModbusTcpServerViewModel viewModel) : this()
    {
        DataContext = viewModel;
        viewModel.AutoScaleAction = ClearLimit;
    }

    private static string DateTimeFormatter(DateTime dt)
    {
        return dt.ToString("HH:mm:ss");
    }

    private void ClearLimit()
    {
        foreach (var lvcChartXAx in LvcChart.XAxes)
        {
            lvcChartXAx.MinLimit = double.NaN;
            lvcChartXAx.MaxLimit = double.NaN;
        }
        foreach (var lvcChartXAx in LvcChart.YAxes)
        {
            lvcChartXAx.MinLimit = double.NaN;
            lvcChartXAx.MaxLimit = double.NaN;
        }
    }
}