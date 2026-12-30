Public Class AlarmParser
    Public Function Parse(logLine As String) As AlarmEntry
        Dim parts() As String = logLine.Split(","c)

        Dim entry As New AlarmEntry() With {
            .OccurredAt = parts(0).Trim(),
            .Level = parts(1).Trim(),
            .Message = parts(2).Trim()
            }

        Return entry
    End Function
End Class