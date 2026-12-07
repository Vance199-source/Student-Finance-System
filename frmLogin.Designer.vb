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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmLogin))
        pnlLogin = New Panel()
        lblLoginFooter = New Label()
        btnLogin = New Button()
        chkRememberMe = New CheckBox()
        chkShowPassword = New CheckBox()
        txtPassword = New TextBox()
        lblPassword = New Label()
        txtUsername = New TextBox()
        lblUsername = New Label()
        lblLoginSubtitle = New Label()
        lblWelcome = New Label()
        pnlLogin.SuspendLayout()
        SuspendLayout()
        ' 
        ' pnlLogin
        ' 
        pnlLogin.BackColor = Color.White
        pnlLogin.BorderStyle = BorderStyle.FixedSingle
        pnlLogin.Controls.Add(lblLoginFooter)
        pnlLogin.Controls.Add(btnLogin)
        pnlLogin.Controls.Add(chkRememberMe)
        pnlLogin.Controls.Add(chkShowPassword)
        pnlLogin.Controls.Add(txtPassword)
        pnlLogin.Controls.Add(lblPassword)
        pnlLogin.Controls.Add(txtUsername)
        pnlLogin.Controls.Add(lblUsername)
        pnlLogin.Controls.Add(lblLoginSubtitle)
        pnlLogin.Controls.Add(lblWelcome)
        pnlLogin.Location = New Point(240, 55)
        pnlLogin.Name = "pnlLogin"
        pnlLogin.Size = New Size(420, 460)
        pnlLogin.TabIndex = 0
        ' 
        ' lblLoginFooter
        ' 
        lblLoginFooter.AutoSize = True
        lblLoginFooter.Font = New Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblLoginFooter.ForeColor = Color.FromArgb(CByte(109), CByte(142), CByte(173))
        lblLoginFooter.Location = New Point(45, 430)
        lblLoginFooter.Name = "lblLoginFooter"
        lblLoginFooter.Size = New Size(212, 13)
        lblLoginFooter.TabIndex = 9
        lblLoginFooter.Text = "Dedan Kimathi University Of Technology"
        lblLoginFooter.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' btnLogin
        ' 
        btnLogin.BackColor = Color.FromArgb(CByte(0), CByte(51), CByte(102))
        btnLogin.Cursor = Cursors.Hand
        btnLogin.FlatAppearance.BorderSize = 0
        btnLogin.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(54), CByte(95), CByte(134))
        btnLogin.FlatStyle = FlatStyle.Flat
        btnLogin.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnLogin.ForeColor = Color.White
        btnLogin.Location = New Point(45, 375)
        btnLogin.Name = "btnLogin"
        btnLogin.Size = New Size(330, 45)
        btnLogin.TabIndex = 8
        btnLogin.Text = "LOGIN"
        btnLogin.UseVisualStyleBackColor = False
        ' 
        ' chkRememberMe
        ' 
        chkRememberMe.AutoSize = True
        chkRememberMe.ForeColor = Color.FromArgb(CByte(0), CByte(51), CByte(102))
        chkRememberMe.Location = New Point(45, 330)
        chkRememberMe.Name = "chkRememberMe"
        chkRememberMe.Size = New Size(104, 19)
        chkRememberMe.TabIndex = 7
        chkRememberMe.Text = "Remember Me"
        chkRememberMe.UseVisualStyleBackColor = True
        ' 
        ' chkShowPassword
        ' 
        chkShowPassword.AutoSize = True
        chkShowPassword.ForeColor = Color.FromArgb(CByte(0), CByte(51), CByte(102))
        chkShowPassword.Location = New Point(45, 300)
        chkShowPassword.Name = "chkShowPassword"
        chkShowPassword.Size = New Size(108, 19)
        chkShowPassword.TabIndex = 6
        chkShowPassword.Text = "Show Password"
        chkShowPassword.UseVisualStyleBackColor = True
        ' 
        ' txtPassword
        ' 
        txtPassword.BackColor = Color.FromArgb(CByte(232), CByte(240), CByte(248))
        txtPassword.Font = New Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtPassword.Location = New Point(45, 225)
        txtPassword.Name = "txtPassword"
        txtPassword.Size = New Size(330, 27)
        txtPassword.TabIndex = 5
        txtPassword.UseSystemPasswordChar = True
        ' 
        ' lblPassword
        ' 
        lblPassword.AutoSize = True
        lblPassword.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblPassword.ForeColor = Color.FromArgb(CByte(0), CByte(51), CByte(102))
        lblPassword.Location = New Point(45, 225)
        lblPassword.Name = "lblPassword"
        lblPassword.Size = New Size(66, 17)
        lblPassword.TabIndex = 4
        lblPassword.Text = "Password"
        ' 
        ' txtUsername
        ' 
        txtUsername.BackColor = Color.FromArgb(CByte(232), CByte(240), CByte(248))
        txtUsername.Font = New Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtUsername.Location = New Point(45, 170)
        txtUsername.Name = "txtUsername"
        txtUsername.Size = New Size(330, 27)
        txtUsername.TabIndex = 3
        ' 
        ' lblUsername
        ' 
        lblUsername.AutoSize = True
        lblUsername.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblUsername.ForeColor = Color.FromArgb(CByte(0), CByte(51), CByte(102))
        lblUsername.Location = New Point(45, 140)
        lblUsername.Name = "lblUsername"
        lblUsername.Size = New Size(69, 17)
        lblUsername.TabIndex = 2
        lblUsername.Text = "Username"
        ' 
        ' lblLoginSubtitle
        ' 
        lblLoginSubtitle.AutoSize = True
        lblLoginSubtitle.Font = New Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblLoginSubtitle.ForeColor = Color.FromArgb(CByte(109), CByte(142), CByte(173))
        lblLoginSubtitle.Location = New Point(55, 80)
        lblLoginSubtitle.Name = "lblLoginSubtitle"
        lblLoginSubtitle.Size = New Size(198, 17)
        lblLoginSubtitle.TabIndex = 1
        lblLoginSubtitle.Text = "Sign In To Access Your Account"
        lblLoginSubtitle.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblWelcome
        ' 
        lblWelcome.AutoSize = True
        lblWelcome.Font = New Font("Segoe UI", 21.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblWelcome.ForeColor = Color.FromArgb(CByte(0), CByte(51), CByte(102))
        lblWelcome.Location = New Point(55, 35)
        lblWelcome.Name = "lblWelcome"
        lblWelcome.Size = New Size(217, 40)
        lblWelcome.TabIndex = 0
        lblWelcome.Text = "Welcome Back"
        lblWelcome.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' frmLogin
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(232), CByte(240), CByte(248))
        BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), Image)
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(884, 561)
        Controls.Add(pnlLogin)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        MinimizeBox = False
        Name = "frmLogin"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Student Finance System - Login"
        pnlLogin.ResumeLayout(False)
        pnlLogin.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlLogin As Panel
    Friend WithEvents lblLoginSubtitle As Label
    Friend WithEvents lblWelcome As Label
    Friend WithEvents txtUsername As TextBox
    Friend WithEvents lblUsername As Label
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents lblPassword As Label
    Friend WithEvents chkShowPassword As CheckBox
    Friend WithEvents btnLogin As Button
    Friend WithEvents chkRememberMe As CheckBox
    Friend WithEvents lblLoginFooter As Label
End Class
