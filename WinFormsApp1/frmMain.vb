Imports System.Data
Imports System.Linq
Imports MySql.Data.MySqlClient

Public Class frmMain

    Private loggingOut As Boolean = False

    Private Sub frmMain_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        StyleGrid()
        ApplyRole()
        LoadDashboard()
    End Sub

    ' ---------- Show only what this role may use ----------
    Private Sub ApplyRole()
        lblWelcome.Text = "Welcome, " & Session.CurrentName
        tslUser.Text = "Logged in: " & Session.CurrentName & "   |   Role: " & Session.CurrentRole

        mnuSessions.Visible = Session.IsOrganiser()
        mnuSpeakers.Visible = Session.IsOrganiser()

        lblHint.Text = If(Session.IsOrganiser(),
            "You can manage sessions, speakers, attendees and registrations.",
            "You can register attendees and check them in at the door.")
    End Sub

    ' ---------- Load the data this role needs ----------
    Private Sub LoadDashboard()
        For Each c As Control In flpCards.Controls.Cast(Of Control)().ToList()
            c.Dispose()
        Next

        Try
            Using conn As New MySqlConnection(Db.ConnStr)
                conn.Open()

                Dim sqlCounts As String =
                    "SELECT (SELECT COUNT(*) FROM sessions) AS s, " &
                    "(SELECT COUNT(*) FROM speakers) AS sp, " &
                    "(SELECT COUNT(*) FROM attendees) AS a, " &
                    "(SELECT COUNT(*) FROM registrations) AS r, " &
                    "(SELECT COUNT(*) FROM registrations WHERE checked_in = 1) AS c"

                Using cmd As New MySqlCommand(sqlCounts, conn)
                    Using rd As MySqlDataReader = cmd.ExecuteReader()
                        rd.Read()
                        Dim teal As Color = Color.FromArgb(46, 125, 154)
                        Dim green As Color = Color.FromArgb(46, 204, 113)
                        Dim orange As Color = Color.FromArgb(243, 156, 18)
                        Dim blue As Color = Color.FromArgb(70, 100, 140)

                        If Session.IsOrganiser() Then
                            AddCard(Convert.ToInt32(rd("s")), "Sessions", teal)
                            AddCard(Convert.ToInt32(rd("sp")), "Speakers", blue)
                            AddCard(Convert.ToInt32(rd("a")), "Attendees", orange)
                            AddCard(Convert.ToInt32(rd("r")), "Registrations", green)
                        Else
                            AddCard(Convert.ToInt32(rd("a")), "Attendees", orange)
                            AddCard(Convert.ToInt32(rd("r")), "Registrations", teal)
                            AddCard(Convert.ToInt32(rd("c")), "Checked in", green)
                        End If
                    End Using
                End Using

                Dim sqlSessions As String =
                    "SELECT s.id, s.title AS Title, sp.full_name AS Speaker, s.room AS Room, " &
                    "DATE_FORMAT(s.start_time, '%d %b %Y  %H:%i') AS Starts, " &
                    "s.capacity AS Capacity, s.capacity - COUNT(r.id) AS `Seats left` " &
                    "FROM sessions s " &
                    "JOIN speakers sp ON sp.id = s.speaker_id " &
                    "LEFT JOIN registrations r ON r.session_id = s.id " &
                    "WHERE s.end_time >= NOW() " &
                    "GROUP BY s.id, s.title, sp.full_name, s.room, s.start_time, s.capacity " &
                    "ORDER BY s.start_time"

                Dim table As New DataTable()
                Using da As New MySqlDataAdapter(sqlSessions, conn)
                    da.Fill(table)
                End Using

                dgvSessions.DataSource = table
                If dgvSessions.Columns.Contains("id") Then dgvSessions.Columns("id").Visible = False
            End Using

        Catch ex As Exception
            MessageBox.Show("Could not load the data. Check the database connection.",
                            "SummitSync", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    ' ---------- One summary card: big number + small caption ----------
    Private Sub AddCard(number As Integer, caption As String, accent As Color)
        Dim card As New Panel With {
            .Size = New Size(190, 90),
            .BackColor = Color.White,
            .Margin = New Padding(0, 0, 16, 0)
        }
        Dim bar As New Panel With {.Dock = DockStyle.Left, .Width = 6, .BackColor = accent}
        Dim lblNum As New Label With {
            .Text = number.ToString(),
            .Font = New Font("Segoe UI", 24, FontStyle.Bold),
            .ForeColor = Color.FromArgb(31, 42, 68),
            .AutoSize = True,
            .Location = New Point(18, 8)
        }
        Dim lblCap As New Label With {
            .Text = caption,
            .ForeColor = Color.Gray,
            .AutoSize = True,
            .Location = New Point(20, 56)
        }
        card.Controls.AddRange(New Control() {bar, lblNum, lblCap})
        flpCards.Controls.Add(card)
    End Sub

    ' ---------- Make the grid look clean ----------
    Private Sub StyleGrid()
        With dgvSessions
            .ReadOnly = True
            .AllowUserToAddRows = False
            .AllowUserToDeleteRows = False
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect
            .RowHeadersVisible = False
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            .BorderStyle = BorderStyle.None
            .BackgroundColor = Color.White
            .EnableHeadersVisualStyles = False
            .ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(31, 42, 68)
            .ColumnHeadersDefaultCellStyle.ForeColor = Color.White
            .ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 10, FontStyle.Bold)
            .ColumnHeadersHeight = 34
            .RowTemplate.Height = 30
        End With
    End Sub

    ' ---------- Menu clicks ----------
    Private Sub OpenModule(sender As Object, e As EventArgs) _
        Handles mnuSessions.Click, mnuSpeakers.Click, mnuAttendees.Click,
                mnuRegistrations.Click, mnuCheckIn.Click

        Dim name As String = CType(sender, ToolStripMenuItem).Text
        MessageBox.Show(name & " form coming in the next steps.", "SummitSync")
    End Sub

    Private Sub mnuRefresh_Click(sender As Object, e As EventArgs) Handles mnuRefresh.Click
        LoadDashboard()
    End Sub

    ' ---------- Logout ----------
    Private Sub mnuLogout_Click(sender As Object, e As EventArgs) Handles mnuLogout.Click
        Dim ask As DialogResult = MessageBox.Show("Log out of SummitSync?", "Logout",
                                  MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If ask <> DialogResult.Yes Then Return

        loggingOut = True
        Session.Clear()

        Dim login = Application.OpenForms.OfType(Of frmLogin)().FirstOrDefault()
        If login IsNot Nothing Then login.ShowAgain()

        Me.Close()
    End Sub

    ' Closing with the X ends the app. Logging out does not.
    Private Sub frmMain_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        If Not loggingOut Then Application.Exit()
    End Sub

End Class