using Avalonia.Controls;
using CommunicationTestTool.ViewModel.UDP;

namespace CommunicationTestTool.View.UDP;

public partial class UDPClient : UserControl
{
    private UDPClient()
    {
        InitializeComponent();
    }
    public UDPClient(UDPClientViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}