using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using CommunicationTestTool.ViewModel.Websocket;

namespace CommunicationTestTool.View.Websocket;

public partial class WebsocketServer : UserControl
{
    private WebsocketServer()
    {
        InitializeComponent();
    }
    public WebsocketServer(WebsocketServerViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}