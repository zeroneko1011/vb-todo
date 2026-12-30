Public Class AlarmParser
    Public Function Parse(logLine As String) As AlarmEntry
        Dim parts() As String = logLine.Split(","c)

        Dim entry As New AlarmEntry() With {
            .OccurredAt = parts(0).Trim(),
            .Level = NormalizeLevel(parts(1)),
            .Message = parts(2).Trim()
        }

        Return entry
    End Function

    Private Function NormalizeLevel(rawLevel As String) As String
        Return rawLevel.Trim().ToUpper()
    End Function
End Class
