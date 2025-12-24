Imports System.Net.Sockets ' 用于网络连接
Imports Modbus.Device      ' 引用 NModbus4 库

Public Class Form1
    ' 声明全局变量
    Private tcpClient As TcpClient
    Private modbusMaster As ModbusIpMaster

    ' 1. 连接按钮逻辑
    Private Sub btnConnect_Click(sender As Object, e As EventArgs) Handles btnConnect.Click
        Try
            ' 创建 TCP 连接，连接到本地模拟器
            tcpClient = New TcpClient("127.0.0.1", 502)

            ' 创建 Modbus 主站实例
            modbusMaster = ModbusIpMaster.CreateIp(tcpClient)

            ' 连接成功后，开启定时器开始自动读数
            tmrPoll.Enabled = True
            MessageBox.Show("连接成功！开始监控数据。")
            btnConnect.Enabled = False ' 防止重复点击

        Catch ex As Exception
            MessageBox.Show("连接失败：" & ex.Message)
        End Try
    End Sub

    ' 2. 定时器逻辑 (核心技能：周期性读取)
    ' 这是一个后台任务，每隔1秒触发一次，去“问”模拟器现在的温度是多少
    Private Sub tmrPoll_Tick(sender As Object, e As EventArgs) Handles tmrPoll.Tick
        Try
            ' 参数说明：
            ' SlaveID (1): 也就是设备的站号
            ' StartAddress (0): 对应模拟器里的 40001 (地址是从0开始算的)
            ' Points (1): 读取 1 个寄存器
            Dim slaveId As Byte = 1
            Dim startAddress As UShort = 0
            Dim points As UShort = 1

            ' 读取保持寄存器 (Holding Registers)
            Dim registers() As UShort = modbusMaster.ReadHoldingRegisters(slaveId, startAddress, points)

            ' 获取到的只是一个数字（比如 255），我们假设它是 25.5度
            If registers.Length > 0 Then
                Dim rawValue As UShort = registers(0)
                Dim realTemp As Double = rawValue / 10.0 ' 模拟小数点处理

                ' 更新 UI
                lblTemp.Text = "当前温度：" & realTemp.ToString("F1") & " ℃"
            End If

        Catch ex As Exception
            ' 实际项目中，通讯超时很常见，不要让程序崩溃，可以闪烁红灯提示
            tmrPoll.Enabled = False ' 出错暂停读取
            MessageBox.Show("读取数据失败：" & ex.Message)
        End Try
    End Sub

    ' 3. 控制按钮逻辑 (核心技能：写入)
    ' 点击按钮，把开/关指令发送给模拟器
    Private Sub btnToggle_Click(sender As Object, e As EventArgs) Handles btnToggle.Click
        If modbusMaster Is Nothing Then Return

        Try
            Dim slaveId As Byte = 1
            Dim coilAddress As UShort = 0 ' 对应模拟器里的 00001

            ' 先读取当前状态，如果是开就关，是关就开 (取反)
            Dim currentStatus() As Boolean = modbusMaster.ReadCoils(slaveId, coilAddress, 1)
            Dim newStatus As Boolean = Not currentStatus(0)

            ' 写入线圈 (Write Single Coil)
            modbusMaster.WriteSingleCoil(slaveId, coilAddress, newStatus)

            MessageBox.Show("指令已发送，新状态：" & If(newStatus, "启动", "停止"))

        Catch ex As Exception
            MessageBox.Show("写入失败：" & ex.Message)
        End Try
    End Sub

    ' 窗体关闭时，记得断开连接
    Private Sub Form1_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        If tcpClient IsNot Nothing Then tcpClient.Close()
    End Sub
End Class