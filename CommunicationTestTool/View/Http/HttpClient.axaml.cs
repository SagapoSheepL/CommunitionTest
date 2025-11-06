using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Markup.Xaml;
using CommunicationTestTool.ViewModel.Http;

namespace CommunicationTestTool.View.Http;

public partial class HttpClient : UserControl
{
    private HttpClient()
    {
        InitializeComponent();
    }
    
    public HttpClient(HttpClientViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }
}