
Imports System.Drawing.Drawing2D
 
Public Class frmLogin
 
    Private Sub frmLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.DoubleBuffered = True
        Me.Size = New Size(760, 420)                    ' same size as the splash
        Me.Region = MakeRounded(Me.Width, Me.Height, 28) ' rounded corners, after the size is set
    End Sub
 
    ' Same scenery as the splash screen
    Protected Overrides Sub OnPaintBackground(e As PaintEventArgs)
        Scenery.DrawBackground(e.Graphics, Me.ClientRectangle)
    End Sub
 
    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Application.Exit()
    End Sub
 
    ' The splash is only hidden, so closing the login must end the app
    Private Sub frmLogin_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        Application.Exit()
    End Sub
 
    Private Function MakeRounded(w As Integer, h As Integer, r As Integer) As Region
        Dim p As New GraphicsPath()
        Dim d As Integer = r * 2
        p.AddArc(0, 0, d, d, 180, 90)
        p.AddArc(w - d, 0, d, d, 270, 90)
        p.AddArc(w - d, h - d, d, d, 0, 90)
        p.AddArc(0, h - d, d, d, 90, 90)
        p.CloseFigure()
        Return New Region(p)
    End Function
 
End Class
