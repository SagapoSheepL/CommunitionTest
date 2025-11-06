using Avalonia.ReactiveUI;
using CommunicationTestTool.ViewModel.SerialPort;

namespace CommunicationTestTool.View.SerialPort;

public partial class SerialPortClient : ReactiveUserControl<SerialPortClientViewModel>
{
    private SerialPortClient()
    {
        InitializeComponent();
    }
    public SerialPortClient(SerialPortClientViewModel  viewModel) : this()
    {
        DataContext = viewModel;
    }
}