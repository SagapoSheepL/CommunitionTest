using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using CommunicationTestTool.Service;
using CommunicationTestTool.View;
using CommunicationTestTool.View.Http;
using CommunicationTestTool.View.Modbus;
using CommunicationTestTool.View.SerialPort;
using CommunicationTestTool.View.TCP;
using CommunicationTestTool.View.UDP;
using CommunicationTestTool.View.Websocket;
using CommunicationTestTool.ViewModel;
using CommunicationTestTool.ViewModel.Http;
using CommunicationTestTool.ViewModel.Modbus;
using CommunicationTestTool.ViewModel.SerialPort;
using CommunicationTestTool.ViewModel.TCP;
using CommunicationTestTool.ViewModel.UDP;
using CommunicationTestTool.ViewModel.Websocket;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using HttpClient = CommunicationTestTool.View.Http.HttpClient;

namespace CommunicationTestTool
{
    // ReSharper disable once ClassNeverInstantiated.Global
    public partial class App : AtomUI.AtomApplication
    {
        private readonly IHost _host;

        public App()
        {
            _host = Host.CreateDefaultBuilder()
                        .ConfigureLogging(log =>
                        {
                            log.AddConsole();
                        })
                        .ConfigureServices((c, s) =>
                        {
                            s.AddHostedService<ApplicationHostService>();
                            s.AddSingleton<LogService>();
                            s.AddSingleton<JobService>();
                            s.AddSingleton<PageService>();

                            s.AddSingleton<MainWindow>();
                            s.AddTransient<SerialPortClient>();
                            s.AddTransient<UDPClient>();
                            s.AddTransient<TCPClient>();
                            s.AddTransient<TCPServer>();
                            s.AddTransient<WebsocketClient>();
                            s.AddTransient<WebsocketServer>();
                            s.AddTransient<HttpServer>();
                            s.AddTransient<HttpClient>();
                            s.AddTransient<ModbusTcpServer>();
                            s.AddTransient<ModbusSerialServer>();
                            s.AddTransient<ModbusSerialClient>();
                            s.AddTransient<ModbusTcpClient>();
                            
                            s.AddSingleton<MainWindowViewModel>();
                            s.AddTransient<SerialPortClientViewModel>();
                            s.AddTransient<UDPClientViewModel>();
                            s.AddTransient<TCPClientViewModel>();
                            s.AddTransient<TCPServerViewModel>();
                            s.AddTransient<WebsocketClientViewModel>();
                            s.AddTransient<WebsocketServerViewModel>();
                            s.AddTransient<HttpServerViewModel>();
                            s.AddTransient<HttpClientViewModel>();
                            s.AddTransient<ModbusTcpServerViewModel>();
                            s.AddTransient<ModbusSerialServerViewModel>();
                            s.AddTransient<ModbusSerialClientViewModel>();
                            s.AddTransient<ModbusTcpClientViewModel>();
                        })
                        .Build();
        }
        
        public override void Initialize()
        {
            AvaloniaXamlLoader.Load(this);
        }

        public override void OnFrameworkInitializationCompleted()
        {
            if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            {
                _host.Start();
                desktop.MainWindow = _host.Services.GetService<MainWindow>();
                desktop.Exit += async (_, _) =>
                {
                    await _host.StopAsync();
                    _host.Dispose();
                };
            }
            base.OnFrameworkInitializationCompleted();
        }
    }
}