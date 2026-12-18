<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmMain
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        msMain = New MenuStrip()
        mnuSessions = New ToolStripMenuItem()
        mnuSpeakers = New ToolStripMenuItem()
        mnuAttendees = New ToolStripMenuItem()
        mnuRegistrations = New ToolStripMenuItem()
        mnuCheckIn = New ToolStripMenuItem()
        mnuAccount = New ToolStripMenuItem()
        mnuRefresh = New ToolStripMenuItem()
        mnuLogout = New ToolStripMenuItem()
        lblWelcome = New Label()
        lblHint = New Label()
        flpCards = New FlowLayoutPanel()
        lblUpcoming = New Label()
        dgvSessions = New DataGridView()
        ssMain = New StatusStrip()
        tslUser = New ToolStripStatusLabel()
        CType(dgvSessions, System.ComponentModel.ISupportInitialize).BeginInit()
        ssMain.SuspendLayout()
        SuspendLayout()
        ' 
        ' msMain
        ' 
        msMain.Items.AddRange(New ToolStripItem() {mnuSessions, mnuSpeakers, mnuAttendees, mnuRegistrations, mnuCheckIn, mnuAccount})
        msMain.Location = New Point(0, 0)
        msMain.Name = "msMain"
        msMain.Size = New Size(980, 24)
        msMain.TabIndex = 0
        msMain.Text = "msMain"
        ' 
        ' mnuSessions
        ' 
        mnuSessions.Name = "mnuSessions"
        mnuSessions.Size = New Size(66, 20)
        mnuSessions.Text = "Sessions"
        ' 
        ' mnuSpeakers
        ' 
        mnuSpeakers.Name = "mnuSpeakers"
        mnuSpeakers.Size = New Size(68, 20)
        mnuSpeakers.Text = "Speakers"
        ' 
        ' mnuAttendees
        ' 
        mnuAttendees.Name = "mnuAttendees"
        mnuAttendees.Size = New Size(75, 20)
        mnuAttendees.Text = "Attendees"
        ' 
        ' mnuRegistrations
        ' 
        mnuRegistrations.Name = "mnuRegistrations"
        mnuRegistrations.Size = New Size(92, 20)
        mnuRegistrations.Text = "Registrations"
        ' 
        ' mnuCheckIn
        ' 
        mnuCheckIn.Name = "mnuCheckIn"
        mnuCheckIn.Size = New Size(67, 20)
        mnuCheckIn.Text = "Check-in"
        ' 
        ' mnuAccount
        ' 
        mnuAccount.DropDownItems.AddRange(New ToolStripItem() {mnuRefresh, mnuLogout})
        mnuAccount.Name = "mnuAccount"
        mnuAccount.Size = New Size(64, 20)
        mnuAccount.Text = "Account"
        ' 
        ' mnuRefresh
        ' 
        mnuRefresh.Name = "mnuRefresh"
        mnuRefresh.Size = New Size(180, 22)
        mnuRefresh.Text = "Refresh"
        ' 
        ' mnuLogout
        ' 
        mnuLogout.Name = "mnuLogout"
        mnuLogout.Size = New Size(180, 22)
        mnuLogout.Text = "Logout"
        ' 
        ' lblWelcome
        ' 
        lblWelcome.AutoSize = True
        lblWelcome.Font = New Font("Segoe UI", 20.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblWelcome.ForeColor = Color.FromArgb(31, 42, 68)
        lblWelcome.Location = New Point(30, 50)
        lblWelcome.Name = "lblWelcome"
        lblWelcome.Size = New Size(0, 37)
        lblWelcome.TabIndex = 1
        lblWelcome.Text = "Welcome"
        ' 
        ' lblHint
        ' 
        lblHint.AutoSize = True
        lblHint.Font = New Font("Segoe UI", 10.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblHint.ForeColor = Color.Gray
        lblHint.Location = New Point(32, 92)
        lblHint.Name = "lblHint"
        lblHint.Size = New Size(0, 19)
        lblHint.TabIndex = 2
        ' 
        ' flpCards
        ' 
        flpCards.BackColor = Color.Transparent
        flpCards.Location = New Point(30, 130)
        flpCards.Name = "flpCards"
        flpCards.Size = New Size(920, 100)
        flpCards.TabIndex = 3
        flpCards.WrapContents = False
        ' 
        ' lblUpcoming
        ' 
        lblUpcoming.AutoSize = True
        lblUpcoming.Font = New Font("Segoe UI", 13.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblUpcoming.ForeColor = Color.FromArgb(31, 42, 68)
        lblUpcoming.Location = New Point(30, 250)
        lblUpcoming.Name = "lblUpcoming"
        lblUpcoming.Size = New Size(0, 25)
        lblUpcoming.TabIndex = 4
        lblUpcoming.Text = "Upcoming sessions"
        ' 
        ' dgvSessions
        ' 
        dgvSessions.AllowUserToAddRows = False
        dgvSessions.AllowUserToDeleteRows = False
        dgvSessions.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        dgvSessions.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvSessions.Location = New Point(30, 285)
        dgvSessions.Name = "dgvSessions"
        dgvSessions.ReadOnly = True
        dgvSessions.Size = New Size(920, 280)
        dgvSessions.TabIndex = 5
        ' 
        ' ssMain
        ' 
        ssMain.Items.AddRange(New ToolStripItem() {tslUser})
        ssMain.Location = New Point(0, 594)
        ssMain.Name = "ssMain"
        ssMain.Size = New Size(980, 26)
        ssMain.TabIndex = 6
        ssMain.Text = "ssMain"
        ' 
        ' tslUser
        ' 
        tslUser.Name = "tslUser"
        tslUser.Size = New Size(0, 20)
        tslUser.Text = "Logged in"
        ' 
        ' frmMain
        ' 
        AutoScaleDimensions = New SizeF(9F, 23F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(245), CByte(247), CByte(250))
        ClientSize = New Size(980, 620)
        Controls.Add(ssMain)
        Controls.Add(dgvSessions)
        Controls.Add(lblUpcoming)
        Controls.Add(flpCards)
        Controls.Add(lblHint)
        Controls.Add(lblWelcome)
        Controls.Add(msMain)
        Font = New Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        MainMenuStrip = msMain
        Name = "frmMain"
        StartPosition = FormStartPosition.CenterScreen
        Text = "SummitSync"
        CType(dgvSessions, System.ComponentModel.ISupportInitialize).EndInit()
        ssMain.ResumeLayout(False)
        ssMain.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents msMain As MenuStrip
    Friend WithEvents mnuSessions As ToolStripMenuItem
    Friend WithEvents mnuSpeakers As ToolStripMenuItem
    Friend WithEvents mnuAttendees As ToolStripMenuItem
    Friend WithEvents mnuRegistrations As ToolStripMenuItem
    Friend WithEvents mnuCheckIn As ToolStripMenuItem
    Friend WithEvents mnuAccount As ToolStripMenuItem
    Friend WithEvents mnuRefresh As ToolStripMenuItem
    Friend WithEvents mnuLogout As ToolStripMenuItem
    Friend WithEvents lblWelcome As Label
    Friend WithEvents lblHint As Label
    Friend WithEvents flpCards As FlowLayoutPanel
    Friend WithEvents lblUpcoming As Label
    Friend WithEvents dgvSessions As DataGridView
    Friend WithEvents ssMain As StatusStrip
    Friend WithEvents tslUser As ToolStripStatusLabel
End Class
