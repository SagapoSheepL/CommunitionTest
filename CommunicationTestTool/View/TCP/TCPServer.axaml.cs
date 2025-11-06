using Avalonia.Controls;
using CommunicationTestTool.ViewModel.TCP;

namespace CommunicationTestTool.View.TCP;

public partial class TCPServer : UserControl
{
    public TCPServer()
    {
        InitializeComponent();
    }
    
    public TCPServer(TCPServerViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}