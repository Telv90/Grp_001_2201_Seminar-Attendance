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
    '  Flip between Login and Sign up 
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
            Me.CancelButton = Nothing
            txtUsername.Focus()
        End If
End Sub
    Private Sub lnkSignUp_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lnkSignUp.LinkClicked
        ShowMode(True)
    End Sub
    Private Sub lnkBack_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lnkBack.LinkClicked
        ShowMode(False)
    End Sub
    '  Login side 
    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        lblError.Text = ""

        Dim username As String = txtUsername.Text.Trim()
        Dim password As String = txtPassword.Text

        ' 1. Reject empty fields
        If username = "" OrElse password = "" Then
            lblError.Text = "Please enter your username and password."
            Return
        End If

        Try
            Using conn As New MySqlConnection(Db.ConnStr)
                conn.Open()
                Dim sql As String =
                "SELECT id, full_name, role FROM users " &
                "WHERE username = @u AND password_hash = @p"
                Using cmd As New MySqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@u", username)
                    cmd.Parameters.AddWithValue("@p", Db.HashPassword(password))

                    Using rd As MySqlDataReader = cmd.ExecuteReader()
                        If rd.Read() Then
                            ' 2. Match found: remember who it is
                            Session.CurrentUserId = rd.GetInt32("id")
                            Session.CurrentName = rd.GetString("full_name")
                            Session.CurrentRole = rd.GetString("role")
                        Else
                            ' 3. No match: say so, without revealing which part was wrong
                            lblError.Text = "Wrong username or password."
                            txtPassword.Clear()
                            txtPassword.Focus()
                            Return
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            lblError.Text = "Cannot reach the database. Try again."
            Return
        End Try

        ' 4. Open the main form and hide this one
        txtPassword.Clear()
        Dim main As New frmMain()
        main.Show()
        Me.Hide()
    End Sub

    ' Called by the main form after Logout
    Public Sub ShowAgain()
        txtUsername.Clear()
        txtPassword.Clear()
        ShowMode(False)
        Me.Show()
    End Sub
    ' Sign up side 
    Private Sub btnCreate_Click(sender As Object, e As EventArgs) Handles btnCreate.Click
        lblSignError.Text = ""
        Dim fullName As String = txtFullName.Text.Trim()
        Dim username As String = txtNewUser.Text.Trim()
        Dim password As String = txtNewPass.Text
        ' 1. Check the form before touching the database
        If fullName = "" OrElse username = "" OrElse password = "" OrElse txtConfirm.Text = "" Then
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