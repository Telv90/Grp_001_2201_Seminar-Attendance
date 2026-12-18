' Remembers who is logged in, so every form can read it
Public Module Session
    Public CurrentUserId As Integer
    Public CurrentName As String = ""
    Public CurrentRole As String = ""     ' "Organiser" or "Desk"

    Public Sub Clear()
        CurrentUserId = 0
        CurrentName = ""
        CurrentRole = ""
    End Sub

    Public Function IsOrganiser() As Boolean
        Return CurrentRole = "Organiser"
    End Function
End Module