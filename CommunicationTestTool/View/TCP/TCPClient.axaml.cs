using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using CommunicationTestTool.ViewModel.TCP;

namespace CommunicationTestTool.View.TCP;

public partial class TCPClient : UserControl
{
    private TCPClient()
    {
        InitializeComponent();
    }
    public TCPClient(TCPClientViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}