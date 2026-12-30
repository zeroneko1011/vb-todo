Imports System.Drawing

Public Class AlarmEntry
    Public Property OccurredAt As String
    Public Property Level As String
    Public Property Message As String

    Public Function GetSeverityLabel() As String
        Select Case Me.Level
            Case "ERROR"
                Return " 緊急 "
            Case "WARN"
                Return " 注意 "
            Case Else
                Return " 情報 "
        End Select
    End Function

    Public Function GetDisplayColor() As Color
        Select Case Me.Level
            Case "ERROR"
                Return Color.Red
            Case "WARN"
                Return Color.DarkOrange
            Case Else
                Return Color.Black
        End Select
    End Function
End Class