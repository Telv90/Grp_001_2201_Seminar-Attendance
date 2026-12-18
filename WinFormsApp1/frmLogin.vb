Imports System.Drawing.Drawing2D
Imports MySql.Data.MySqlClient
Public Class frmLogin
Private Sub frmLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
Me.DoubleBuffered = True
Me.Size = New Size(760, 470)
Me.Region = MakeRounded(Me.Width, Me.Height, 28)
ShowMode(False) ' start on the login side
End Sub
Protected Overrides Sub OnPaintBackground(e As PaintEventArgs)
Scenery.DrawBackground(e.Graphics, Me.ClientRectangle)
End Sub
' ---------- Flip between Login and Sign up ----------
Private Sub ShowMode(signUp As Boolean)
pnlLogin.Visible = Not signUp
pnlSignUp.Visible = signUp
lblError.Text = ""
lblSignError.Text = ""
If signUp Then
lblSub.Text = "Join SummitSync as front desk staff"
Me.AcceptButton = btnCreate ' Enter key presses Create
Me.CancelButton = Nothing
txtFullName.Focus()
Else
lblSub.Text = "Sign in to continue"
Me.AcceptButton = btnLogin ' Enter key presses Login
Me.CancelButton = btnExit ' Esc key presses Exit
txtUsername.Focus()
End If
End Sub
Private Sub lnkSignUp_LinkClicked(sender As Object, e As
LinkLabelLinkClickedEventArgs) Handles lnkSignUp.LinkClicked
ShowMode(True)
End Sub
Private Sub lnkBack_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs)
Handles lnkBack.LinkClicked
ShowMode(False)
End Sub
' ---------- Login side ----------
Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
lblError.Text = ""
If txtUsername.Text.Trim() = "" OrElse txtPassword.Text = "" Then
lblError.Text = "Please enter your username and password."
Return
End If
' The real check against the users table comes in the next step
MessageBox.Show("Login check coming in the next step.")
End Sub
Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
Application.Exit()
End Sub
' ---------- Sign up side ----------
Private Sub btnCreate_Click(sender As Object, e As EventArgs) Handles btnCreate.Click
lblSignError.Text = ""
Dim fullName As String = txtFullName.Text.Trim()
Dim username As String = txtNewUser.Text.Trim()
Dim password As String = txtNewPass.Text
' 1. Check the form before touching the database
If fullName = "" OrElse username = "" OrElse password = "" OrElse txtConfirm.Text = ""
Then
lblSignError.Text = "Please fill in all the fields."
Return
End If
If username.Length < 3 Then
lblSignError.Text = "Username must be at least 3 characters."
Return
End If
If password.Length < 6 Then
lblSignError.Text = "Password must be at least 6 characters."
Return
End If
If password <> txtConfirm.Text Then
lblSignError.Text = "The two passwords do not match."
Return
End If
' 2. Save the new user (role is always Desk)
Try
Using conn As New MySqlConnection(Db.ConnStr)
conn.Open()
Dim sql As String =
"INSERT INTO users (username, password_hash, full_name, role) " &
"VALUES (@u, @p, @n, 'Desk')"
Using cmd As New MySqlCommand(sql, conn)
cmd.Parameters.AddWithValue("@u", username)
cmd.Parameters.AddWithValue("@p", Db.HashPassword(password))
cmd.Parameters.AddWithValue("@n", fullName)
cmd.ExecuteNonQuery()
End Using
End Using
MessageBox.Show("Account created! You can now log in.", "SummitSync",
MessageBoxButtons.OK, MessageBoxIcon.Information)
' 3. Clear the sign-up boxes, flip back to login with the username filled in
txtFullName.Clear()
txtNewPass.Clear()
txtConfirm.Clear()
txtNewUser.Clear()
ShowMode(False)
txtUsername.Text = username
txtPassword.Focus()
Catch ex As MySqlException When ex.Number = 1062
lblSignError.Text = "That username is already taken."
Catch ex As Exception
lblSignError.Text = "Could not create the account. Check the database."
End Try
End Sub
' ---------- Helpers ----------
Private Sub frmLogin_FormClosed(sender As Object, e As FormClosedEventArgs) Handles
MyBase.FormClosed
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