using AtomUI.Controls;
using AtomUI.ReactiveUI;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Themes.Simple;
using Avalonia.Threading;
using CommunicationTestTool.Service;
using CommunicationTestTool.ViewModel;
using MenuItem = Avalonia.Controls.MenuItem;
using TabItem = AtomUI.Controls.TabItem;

namespace CommunicationTestTool.View
{
    public partial class MainWindow : ReactiveWindow<MainWindowViewModel>
    {
        private readonly PageService _pageService;
        private uint _count = 0;
        
        public MainWindow(MainWindowViewModel viewModel, PageService pageService) : this()
        {
            DataContext = viewModel;
            _pageService = pageService;
            MainTab.Items.CollectionChanged += (_, _) => EmptyIndicator.IsVisible = MainTab.Items.Count == 0;
        }

        private MainWindow()
        {
            InitializeComponent();
            _pageService = null!;
        }
        
        private void MenuItem_OnIsCheckStateChanged(object? sender, RoutedEventArgs e)
        {
            if (Application.Current is not App app) return;
            var tag = string.Empty;
            var isChecked = false;
            if (sender is MenuItem menuItem)
            {
                tag = menuItem.Tag?.ToString();
                isChecked = menuItem.IsChecked;
            }
            else if (sender is AtomUI.Controls.CheckBox checkBox)
            {
                 tag = checkBox.Tag?.ToString();
                 isChecked = checkBox.IsChecked is true;
            }
            else return;
            switch (tag)
            {
                case "0":
                    Dispatcher.UIThread.Post(() => app.IsDarkThemeMode = isChecked);
                    break;
                case "1":
                    Dispatcher.UIThread.Post(() => app.IsCompactThemeMode = isChecked);
                    break;
                case "2":
                    app.IsMotionEnabled = isChecked;
                    break;
                case "3":
                    app.IsWaveSpiritEnabled = isChecked;
                    break;
                case "4":
                    IsFullScreenCaptionButtonEnabled = isChecked;
                    break;
                case "5":
                    IsPinCaptionButtonEnabled = isChecked;
                    break;
                case "6":
                    CanMinimize = isChecked;
                    break;
                case "7":
                    CanMaximize = isChecked;
                    break;
                case "8":
                    IsMoveEnabled = isChecked;
                    break;
                case "9":
                    CanResize = isChecked;
                    break;  
            }
        }

        private void MenuItem_OnClick(object? sender, RoutedEventArgs e)
        {
            AboutDialog.IsOpen = true;
        }

        private void MenuItem_OnClick_Add(object? sender, RoutedEventArgs e)
        {
            if (sender is not Control menuItem) return;
            _count++;
            var item = new TabItem() { IsClosable = true };
            item.DetachedFromVisualTree += (_, _) =>
            {
                if (item.Content is StyledElement { DataContext: IDisposable disposable })
                    disposable.Dispose();
            };
            switch (menuItem.Tag?.ToString())
            {
                default: return;
                case "SP": 
                    item.Header = nameof(PageService.PageType.SerialPort) + _count;
                    item.Content = _pageService.GetPage(PageService.PageType.SerialPort);
                    break;
                case "TCPS":
                    item.Header = nameof(PageService.PageType.TcpServer) + _count;
                    item.Content = _pageService.GetPage(PageService.PageType.TcpServer);
                    break;
                case "TCPC":
                    item.Header = nameof(PageService.PageType.TcpClient) + _count;
                    item.Content = _pageService.GetPage(PageService.PageType.TcpClient);
                    break;
                case "UDP":
                    item.Header = nameof(PageService.PageType.UdpClient) + _count;
                    item.Content = _pageService.GetPage(PageService.PageType.UdpClient);
                    break;
                case "MRTU":
                    item.Header = nameof(PageService.PageType.ModbusRtu) + _count;
                    item.Content = _pageService.GetPage(PageService.PageType.ModbusRtu);
                    break;
                case "MTCPS":
                    item.Header = nameof(PageService.PageType.ModbusTcpServer) + _count;
                    item.Content = _pageService.GetPage(PageService.PageType.ModbusTcpServer);
                    break;
                case "MRTUS":
                    item.Header = nameof(PageService.PageType.ModbusRtuServer) + _count;
                    item.Content = _pageService.GetPage(PageService.PageType.ModbusRtuServer);
                    break;
                case "MTCP":
                    item.Header = nameof(PageService.PageType.ModbusTcp) + _count;
                    item.Content = _pageService.GetPage(PageService.PageType.ModbusTcp);
                    break;
                case "HC":
                    item.Header = nameof(PageService.PageType.HttpClient) + _count;
                    item.Content = _pageService.GetPage(PageService.PageType.HttpClient);
                    break;
                case "HS":
                    item.Header = nameof(PageService.PageType.HttpServer) + _count;
                    item.Content = _pageService.GetPage(PageService.PageType.HttpServer);
                    break;
                case "WSC":
                    item.Header = nameof(PageService.PageType.WebsocketClient) + _count;
                    item.Content = _pageService.GetPage(PageService.PageType.WebsocketClient);
                    break;
                case "WSS":
                    item.Header = nameof(PageService.PageType.WebsocketServer) + _count;
                    item.Content = _pageService.GetPage(PageService.PageType.WebsocketServer);
                    break;
            }
            MainTab.Items.Add(item);
        }
    }
}