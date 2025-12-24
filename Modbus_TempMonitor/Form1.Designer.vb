<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        components = New ComponentModel.Container()
        btnConnect = New Button()
        lblTemp = New Label()
        btnToggle = New Button()
        tmrPoll = New Timer(components)
        SuspendLayout()
        ' 
        ' btnConnect
        ' 
        btnConnect.Location = New Point(259, 73)
        btnConnect.Name = "btnConnect"
        btnConnect.Size = New Size(112, 34)
        btnConnect.TabIndex = 0
        btnConnect.Text = "连接 PLC"
        btnConnect.UseVisualStyleBackColor = True
        ' 
        ' lblTemp
        ' 
        lblTemp.AutoSize = True
        lblTemp.Location = New Point(311, 150)
        lblTemp.Name = "lblTemp"
        lblTemp.Size = New Size(113, 24)
        lblTemp.TabIndex = 1
        lblTemp.Text = "温度：0.0 ℃"
        ' 
        ' btnToggle
        ' 
        btnToggle.Location = New Point(298, 213)
        btnToggle.Name = "btnToggle"
        btnToggle.Size = New Size(112, 34)
        btnToggle.TabIndex = 2
        btnToggle.Text = "启动/停止设备"
        btnToggle.UseVisualStyleBackColor = True
        ' 
        ' tmrPoll
        ' 
        tmrPoll.Interval = 1000
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(11F, 24F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(btnToggle)
        Controls.Add(lblTemp)
        Controls.Add(btnConnect)
        Name = "Form1"
        Text = "Form1"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents btnConnect As Button
    Friend WithEvents lblTemp As Label
    Friend WithEvents btnToggle As Button
    Friend WithEvents tmrPoll As Timer

End Class
