<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmLogin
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
        components = New System.ComponentModel.Container()
        pnlLogin = New Panel()
        lblUsername = New Label()
        lblPassword = New Label()
        txtUsername = New TextBox()
        txtPassword = New TextBox()
        btnLogin = New Button()
        lnkSignUp = New LinkLabel()
        lblError = New Label()
        pnlSignUp = New Panel()
        lblFullName = New Label()
        lblNewUser = New Label()
        lblNewPass = New Label()
        lblConfirm = New Label()
        txtFullName = New TextBox()
        txtNewUser = New TextBox()
        txtNewPass = New TextBox()
        txtConfirm = New TextBox()
        btnCreate = New Button()
        lnkBack = New LinkLabel()
        lblSignError = New Label()
        lblSub = New Label()
        pnlLogin.SuspendLayout()
        pnlSignUp.SuspendLayout()
        SuspendLayout()
        '
        ' pnlLogin
        '
        pnlLogin.BackColor = Color.Transparent
        pnlLogin.Controls.Add(lblUsername)
        pnlLogin.Controls.Add(lblPassword)
        pnlLogin.Controls.Add(txtUsername)
        pnlLogin.Controls.Add(txtPassword)
        pnlLogin.Controls.Add(btnLogin)
        pnlLogin.Controls.Add(lnkSignUp)
        pnlLogin.Controls.Add(lblError)
        pnlLogin.Location = New Point(180, 120)
        pnlLogin.Name = "pnlLogin"
        pnlLogin.Size = New Size(400, 260)
        pnlLogin.TabIndex = 0
        '
        ' lblUsername
        '
        lblUsername.BackColor = Color.Transparent
        lblUsername.ForeColor = Color.White
        lblUsername.Location = New Point(10, 20)
        lblUsername.Name = "lblUsername"
        lblUsername.Size = New Size(85, 23)
        lblUsername.TabIndex = 0
        lblUsername.Text = "Username"
        lblUsername.TextAlign = ContentAlignment.MiddleRight
        '
        ' lblPassword
        '
        lblPassword.BackColor = Color.Transparent
        lblPassword.ForeColor = Color.White
        lblPassword.Location = New Point(10, 60)
        lblPassword.Name = "lblPassword"
        lblPassword.Size = New Size(85, 23)
        lblPassword.TabIndex = 1
        lblPassword.Text = "Password"
        lblPassword.TextAlign = ContentAlignment.MiddleRight
        '
        ' txtUsername
        '
        txtUsername.Location = New Point(100, 20)
        txtUsername.Name = "txtUsername"
        txtUsername.Size = New Size(200, 23)
        txtUsername.TabIndex = 0
        '
        ' txtPassword
        '
        txtPassword.Location = New Point(100, 60)
        txtPassword.Name = "txtPassword"
        txtPassword.PasswordChar = "*"c
        txtPassword.Size = New Size(200, 23)
        txtPassword.TabIndex = 1
        '
        ' btnLogin
        '
        btnLogin.Location = New Point(100, 105)
        btnLogin.Name = "btnLogin"
        btnLogin.Size = New Size(200, 30)
        btnLogin.TabIndex = 2
        btnLogin.Text = "Login"
        btnLogin.UseVisualStyleBackColor = True
        '
        ' lnkSignUp
        '
        lnkSignUp.Location = New Point(100, 150)
        lnkSignUp.Name = "lnkSignUp"
        lnkSignUp.Size = New Size(200, 23)
        lnkSignUp.TabIndex = 4
        lnkSignUp.TabStop = True
        lnkSignUp.Text = "Create an account"
        lnkSignUp.TextAlign = ContentAlignment.MiddleCenter
        '
        ' lblError
        '
        lblError.ForeColor = Color.Red
        lblError.Location = New Point(100, 185)
        lblError.Name = "lblError"
        lblError.Size = New Size(200, 23)
        lblError.TabIndex = 5
        lblError.TextAlign = ContentAlignment.MiddleCenter
        '
        ' pnlSignUp
        '
        pnlSignUp.BackColor = Color.Transparent
        pnlSignUp.Controls.Add(lblFullName)
        pnlSignUp.Controls.Add(lblNewUser)
        pnlSignUp.Controls.Add(lblNewPass)
        pnlSignUp.Controls.Add(lblConfirm)
        pnlSignUp.Controls.Add(txtFullName)
        pnlSignUp.Controls.Add(txtNewUser)
        pnlSignUp.Controls.Add(txtNewPass)
        pnlSignUp.Controls.Add(txtConfirm)
        pnlSignUp.Controls.Add(btnCreate)
        pnlSignUp.Controls.Add(lnkBack)
        pnlSignUp.Controls.Add(lblSignError)
        pnlSignUp.Location = New Point(180, 100)
        pnlSignUp.Name = "pnlSignUp"
        pnlSignUp.Size = New Size(400, 300)
        pnlSignUp.TabIndex = 1
        pnlSignUp.Visible = False
        '
        ' lblFullName
        '
        lblFullName.BackColor = Color.Transparent
        lblFullName.ForeColor = Color.White
        lblFullName.Location = New Point(10, 20)
        lblFullName.Name = "lblFullName"
        lblFullName.Size = New Size(85, 23)
        lblFullName.TabIndex = 0
        lblFullName.Text = "Full name"
        lblFullName.TextAlign = ContentAlignment.MiddleRight
        '
        ' lblNewUser
        '
        lblNewUser.BackColor = Color.Transparent
        lblNewUser.ForeColor = Color.White
        lblNewUser.Location = New Point(10, 55)
        lblNewUser.Name = "lblNewUser"
        lblNewUser.Size = New Size(85, 23)
        lblNewUser.TabIndex = 1
        lblNewUser.Text = "Username"
        lblNewUser.TextAlign = ContentAlignment.MiddleRight
        '
        ' lblNewPass
        '
        lblNewPass.BackColor = Color.Transparent
        lblNewPass.ForeColor = Color.White
        lblNewPass.Location = New Point(10, 90)
        lblNewPass.Name = "lblNewPass"
        lblNewPass.Size = New Size(85, 23)
        lblNewPass.TabIndex = 2
        lblNewPass.Text = "Password"
        lblNewPass.TextAlign = ContentAlignment.MiddleRight
        '
        ' lblConfirm
        '
        lblConfirm.BackColor = Color.Transparent
        lblConfirm.ForeColor = Color.White
        lblConfirm.Location = New Point(10, 125)
        lblConfirm.Name = "lblConfirm"
        lblConfirm.Size = New Size(85, 23)
        lblConfirm.TabIndex = 3
        lblConfirm.Text = "Confirm"
        lblConfirm.TextAlign = ContentAlignment.MiddleRight
        '
        ' txtFullName
        '
        txtFullName.Location = New Point(100, 20)
        txtFullName.Name = "txtFullName"
        txtFullName.Size = New Size(200, 23)
        txtFullName.TabIndex = 0
        '
        ' txtNewUser
        '
        txtNewUser.Location = New Point(100, 55)
        txtNewUser.Name = "txtNewUser"
        txtNewUser.Size = New Size(200, 23)
        txtNewUser.TabIndex = 1
        '
        ' txtNewPass
        '
        txtNewPass.Location = New Point(100, 90)
        txtNewPass.Name = "txtNewPass"
        txtNewPass.PasswordChar = "*"c
        txtNewPass.Size = New Size(200, 23)
        txtNewPass.TabIndex = 2
        '
        ' txtConfirm
        '
        txtConfirm.Location = New Point(100, 125)
        txtConfirm.Name = "txtConfirm"
        txtConfirm.PasswordChar = "*"c
        txtConfirm.Size = New Size(200, 23)
        txtConfirm.TabIndex = 3
        '
        ' btnCreate
        '
        btnCreate.Location = New Point(100, 165)
        btnCreate.Name = "btnCreate"
        btnCreate.Size = New Size(200, 30)
        btnCreate.TabIndex = 4
        btnCreate.Text = "Create Account"
        btnCreate.UseVisualStyleBackColor = True
        '
        ' lnkBack
        '
        lnkBack.Location = New Point(100, 205)
        lnkBack.Name = "lnkBack"
        lnkBack.Size = New Size(200, 23)
        lnkBack.TabIndex = 5
        lnkBack.TabStop = True
        lnkBack.Text = "Back to login"
        lnkBack.TextAlign = ContentAlignment.MiddleCenter
        '
        ' lblSignError
        '
        lblSignError.ForeColor = Color.Red
        lblSignError.Location = New Point(100, 240)
        lblSignError.Name = "lblSignError"
        lblSignError.Size = New Size(200, 23)
        lblSignError.TabIndex = 6
        lblSignError.TextAlign = ContentAlignment.MiddleCenter
        '
        ' lblSub
        '
        lblSub.BackColor = Color.Transparent
        lblSub.ForeColor = Color.White
        lblSub.Location = New Point(180, 70)
        lblSub.Name = "lblSub"
        lblSub.Size = New Size(400, 23)
        lblSub.TabIndex = 2
        lblSub.Text = "Sign in to continue"
        lblSub.TextAlign = ContentAlignment.MiddleCenter
        '
        ' frmLogin
        '
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(760, 470)
        Controls.Add(lblSub)
        Controls.Add(pnlSignUp)
        Controls.Add(pnlLogin)
        FormBorderStyle = FormBorderStyle.None
        Name = "frmLogin"
        StartPosition = FormStartPosition.CenterScreen
        Text = "frmLogin"
        pnlLogin.ResumeLayout(False)
        pnlLogin.PerformLayout()
        pnlSignUp.ResumeLayout(False)
        pnlSignUp.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlLogin As Panel
    Friend WithEvents lblUsername As Label
    Friend WithEvents lblPassword As Label
    Friend WithEvents txtUsername As TextBox
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents btnLogin As Button
    Friend WithEvents lnkSignUp As LinkLabel
    Friend WithEvents lblError As Label
    Friend WithEvents pnlSignUp As Panel
    Friend WithEvents lblFullName As Label
    Friend WithEvents lblNewUser As Label
    Friend WithEvents lblNewPass As Label
    Friend WithEvents lblConfirm As Label
    Friend WithEvents txtFullName As TextBox
    Friend WithEvents txtNewUser As TextBox
    Friend WithEvents txtNewPass As TextBox
    Friend WithEvents txtConfirm As TextBox
    Friend WithEvents btnCreate As Button
    Friend WithEvents lnkBack As LinkLabel
    Friend WithEvents lblSignError As Label
    Friend WithEvents lblSub As Label
End Class
