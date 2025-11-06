# 通信测试工具
> Win平台的[HslDemo](http://www.hslcommunication.cn/)非常好用，Linux平台没找到好用的通信测试软件，用Avalonia大概写个，凑合用用。
> - SerialPort协议测试
> - UDP协议测试
> - Tcp协议测试
>  - Tcp Client
>  - Tcp Server
> - Modbus协议测试
>  - ModbusTcp Slave
>  - ModbusRtu Slave
>  - ModbusTcp Master
>  - ModbusRtu Master
> - Http 协议测试
>  - Http Client
>  - Http Server
> - Websocket协议测试
>  - Websocket Client
>  - Websocket Server

## 主页
![主页展示](home.png)
## 串口调试
![串口调试展示](serial_port_client.png)
## UDP调试
![UDP调试展示](udp_client.png)
## TCP调试
![TCP客户端展示](tcp_client.png)
![TCP服务端展示](tcp_server.png)

远程HOST可选择需要回复消息的连接或者广播(空)
## Modbus调试
![TCP从站展示](tcp_slave.png)
![RTU从站展示](rtu_slave.png)
![TCP主站展示](tcp_master.png)
![RTU主站展示](rtu_master.png)
![曲线绘制展示](modbus_curve.png) 

此处的DataFormat可能与其他地方的不对应,可根据某个地址的值绘制曲线
## Http调试
![Http客户端展示](http_client.png)
![Http服务端展示](http_server.png)

可以添加指定url需要返回的信息形成字典
## Websocket调试
![Websocket客户端展示](websocket_client.png)
![Websocket服务端展示](websocket_server.png)

远程HOST可选择需要回复消息的连接或者广播(空)

# 使用库致谢
- [Avalonia](https://github.com/AvaloniaUI/Avalonia)

![Avalonia](avalonia.png)

- [AtomUI](https://github.com/chinware/AtomUI)

![AtomUI](atom_ui.png)

- [LiveCharts](https://github.com/Live-Charts/LiveCharts2)

  ![LiveCharts](lvc.png)

- [NModbus](https://github.com/NModbus/NModbus)
