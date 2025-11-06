using Avalonia.Controls;
using CommunicationTestTool.View.Http;
using CommunicationTestTool.View.Modbus;
using CommunicationTestTool.View.SerialPort;
using CommunicationTestTool.View.TCP;
using CommunicationTestTool.View.UDP;
using CommunicationTestTool.View.Websocket;
using Microsoft.Extensions.DependencyInjection;
using HttpClient = CommunicationTestTool.View.Http.HttpClient;

namespace CommunicationTestTool.Service;

public class PageService(IServiceProvider serviceProvider)
{
    public enum PageType
    {
        SerialPort,
        TcpClient,
        TcpServer,
        UdpClient,
        HttpServer,
        HttpClient,
        WebsocketClient,
        WebsocketServer,
        ModbusTcpServer,
        ModbusRtuServer,
        ModbusTcp,
        ModbusRtu
    }
    
    public UserControl? GetPage(PageType pageType)
    {
        return pageType switch
        {
            PageType.SerialPort => serviceProvider.GetRequiredService<SerialPortClient>(),
            PageType.UdpClient => serviceProvider.GetRequiredService<UDPClient>(),
            PageType.TcpClient => serviceProvider.GetRequiredService<TCPClient>(),
            PageType.TcpServer => serviceProvider.GetRequiredService<TCPServer>(),
            PageType.WebsocketClient => serviceProvider.GetRequiredService<WebsocketClient>(),
            PageType.WebsocketServer => serviceProvider.GetRequiredService<WebsocketServer>(),
            PageType.HttpServer => serviceProvider.GetRequiredService<HttpServer>(),
            PageType.HttpClient => serviceProvider.GetRequiredService<HttpClient>(),
            PageType.ModbusTcpServer => serviceProvider.GetRequiredService<ModbusTcpServer>(),
            PageType.ModbusRtuServer => serviceProvider.GetRequiredService<ModbusSerialServer>(),
            PageType.ModbusRtu => serviceProvider.GetRequiredService<ModbusSerialClient>(),
            PageType.ModbusTcp => serviceProvider.GetRequiredService<ModbusTcpClient>(),
            _ => null
        };
    }
}