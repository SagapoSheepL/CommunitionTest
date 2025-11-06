using Avalonia.Controls;
using CommunicationTestTool.ViewModel.Http;

namespace CommunicationTestTool.View.Http;

public partial class HttpServer : UserControl
{
    private HttpServer()
    {
        InitializeComponent();
    }
    
    public HttpServer(HttpServerViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}