Imports System
Imports System.Drawing
Imports System.Windows.Forms

Public Class Form1
    Inherits Form

    Private txtLog As New TextBox()
    Private btnParse As New Button()
    Private lblResult As New Label()
    Private parser As New AlarmParser()

    Public Sub New()
        Me.Text = "鉄道運行管理 - 警報ログビューア"
        Me.Width = 520
        Me.Height = 260

        txtLog.Location = New Point(20, 20)
        txtLog.Width = 360
        txtLog.Text = "14:05:12,ERROR,信号機A 通信断"

        btnParse.Location = New Point(390, 18)
        btnParse.Width = 90
        btnParse.Text = "解析する"
        AddHandler btnParse.Click, AddressOf OnParseButtonClick

        lblResult.Location = New Point(20, 80)
        lblResult.Width = 460
        lblResult.Height = 40
        lblResult.Font = New Font("Meiryo UI", 12, FontStyle.Bold)

        Me.Controls.Add(txtLog)
        Me.Controls.Add(btnParse)
        Me.Controls.Add(lblResult)
    End Sub

    Private Sub OnParseButtonClick(sender As Object, e As EventArgs)
        Dim entry As AlarmEntry = parser.Parse(txtLog.Text)

        lblResult.Text = $"{entry.GetSeverityLabel()} [{entry.OccurredAt}] {entry.Message}"
        lblResult.ForeColor = entry.GetDisplayColor()
    End Sub

    <STAThread>
    Public Shared Sub Main()
        Application.EnableVisualStyles()
        Application.SetCompatibleTextRenderingDefault(False)
        Application.Run(New Form1())
    End Sub
End Class