using Avalonia.Controls;
using CommunicationTestTool.ViewModel.Websocket;

namespace CommunicationTestTool.View.Websocket;

public partial class WebsocketClient : UserControl
{
    private WebsocketClient()
    {
        InitializeComponent();
    }
    
    public WebsocketClient(WebsocketClientViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}