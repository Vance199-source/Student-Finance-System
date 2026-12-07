<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmSplash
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
        components = New ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmSplash))
        pnlTopAccent = New Panel()
        pnlBottomAccent = New Panel()
        lblFooterSubtitle = New Label()
        lblFooter = New Label()
        pnlFooterDivider = New Panel()
        lblUniversity = New Label()
        picLogo = New PictureBox()
        pnlDivider = New Panel()
        lblTitle = New Label()
        lblSubtitle = New Label()
        pnlLoading = New Panel()
        picSpinner = New PictureBox()
        lblStatus = New Label()
        lblDots = New Label()
        tmrAnimation = New Timer(components)
        pnlBottomAccent.SuspendLayout()
        CType(picLogo, ComponentModel.ISupportInitialize).BeginInit()
        pnlLoading.SuspendLayout()
        CType(picSpinner, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' pnlTopAccent
        ' 
        pnlTopAccent.BackColor = Color.FromArgb(CByte(0), CByte(51), CByte(102))
        pnlTopAccent.Location = New Point(0, 0)
        pnlTopAccent.Name = "pnlTopAccent"
        pnlTopAccent.Size = New Size(914, 12)
        pnlTopAccent.TabIndex = 6
        ' 
        ' pnlBottomAccent
        ' 
        pnlBottomAccent.BackColor = Color.FromArgb(CByte(0), CByte(51), CByte(102))
        pnlBottomAccent.Controls.Add(lblFooterSubtitle)
        pnlBottomAccent.Controls.Add(lblFooter)
        pnlBottomAccent.Controls.Add(pnlFooterDivider)
        pnlBottomAccent.Controls.Add(lblUniversity)
        pnlBottomAccent.Location = New Point(0, 430)
        pnlBottomAccent.Name = "pnlBottomAccent"
        pnlBottomAccent.Size = New Size(914, 50)
        pnlBottomAccent.TabIndex = 7
        ' 
        ' lblFooterSubtitle
        ' 
        lblFooterSubtitle.AutoSize = True
        lblFooterSubtitle.BackColor = Color.Transparent
        lblFooterSubtitle.Font = New Font("Segoe UI", 9.0F, FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        lblFooterSubtitle.ForeColor = Color.White
        lblFooterSubtitle.Location = New Point(345, 27)
        lblFooterSubtitle.Name = "lblFooterSubtitle"
        lblFooterSubtitle.Size = New Size(196, 15)
        lblFooterSubtitle.TabIndex = 3
        lblFooterSubtitle.Text = "Smart Solutions For Better Education"
        lblFooterSubtitle.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblFooter
        ' 
        lblFooter.AutoSize = True
        lblFooter.BackColor = Color.Transparent
        lblFooter.Font = New Font("Segoe UI", 12.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblFooter.ForeColor = Color.White
        lblFooter.Location = New Point(345, 5)
        lblFooter.Name = "lblFooter"
        lblFooter.Size = New Size(265, 21)
        lblFooter.TabIndex = 2
        lblFooter.Text = "Student Fee Management System"
        lblFooter.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' pnlFooterDivider
        ' 
        pnlFooterDivider.BackColor = Color.White
        pnlFooterDivider.Location = New Point(320, 8)
        pnlFooterDivider.Name = "pnlFooterDivider"
        pnlFooterDivider.Size = New Size(2, 35)
        pnlFooterDivider.TabIndex = 1
        ' 
        ' lblUniversity
        ' 
        lblUniversity.AutoSize = True
        lblUniversity.BackColor = Color.Transparent
        lblUniversity.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblUniversity.ForeColor = Color.White
        lblUniversity.Location = New Point(25, 8)
        lblUniversity.Name = "lblUniversity"
        lblUniversity.Size = New Size(293, 20)
        lblUniversity.TabIndex = 0
        lblUniversity.Text = "Dedan Kimathi University Of Technology"
        lblUniversity.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' picLogo
        ' 
        picLogo.BackColor = Color.LightSteelBlue
        picLogo.BackgroundImage = CType(resources.GetObject("picLogo.BackgroundImage"), Image)
        picLogo.BackgroundImageLayout = ImageLayout.Stretch
        picLogo.Location = New Point(65, 100)
        picLogo.Name = "picLogo"
        picLogo.Size = New Size(245, 190)
        picLogo.SizeMode = PictureBoxSizeMode.AutoSize
        picLogo.TabIndex = 8
        picLogo.TabStop = False
        ' 
        ' pnlDivider
        ' 
        pnlDivider.BackColor = Color.FromArgb(CByte(0), CByte(51), CByte(102))
        pnlDivider.Location = New Point(330, 110)
        pnlDivider.Name = "pnlDivider"
        pnlDivider.Size = New Size(3, 190)
        pnlDivider.TabIndex = 9
        ' 
        ' lblTitle
        ' 
        lblTitle.BackColor = Color.Transparent
        lblTitle.Font = New Font("Segoe UI", 27.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblTitle.ForeColor = Color.FromArgb(CByte(0), CByte(51), CByte(102))
        lblTitle.Location = New Point(365, 130)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(490, 110)
        lblTitle.TabIndex = 10
        lblTitle.Text = "Student Fee" & vbCrLf & "Management System"
        lblTitle.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblSubtitle
        ' 
        lblSubtitle.AutoSize = True
        lblSubtitle.BackColor = Color.Transparent
        lblSubtitle.Font = New Font("Segoe UI", 17.25F, FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        lblSubtitle.ForeColor = Color.FromArgb(CByte(0), CByte(51), CByte(102))
        lblSubtitle.Location = New Point(390, 245)
        lblSubtitle.Name = "lblSubtitle"
        lblSubtitle.Size = New Size(240, 31)
        lblSubtitle.TabIndex = 11
        lblSubtitle.Text = "Manage  .  Track  .  Pay"
        lblSubtitle.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' pnlLoading
        ' 
        pnlLoading.BackColor = Color.FromArgb(CByte(224), CByte(235), CByte(255))
        pnlLoading.BorderStyle = BorderStyle.FixedSingle
        pnlLoading.Controls.Add(picSpinner)
        pnlLoading.Controls.Add(lblStatus)
        pnlLoading.Controls.Add(lblDots)
        pnlLoading.Location = New Point(180, 320)
        pnlLoading.Name = "pnlLoading"
        pnlLoading.Size = New Size(554, 80)
        pnlLoading.TabIndex = 12
        ' 
        ' picSpinner
        ' 
        picSpinner.BackColor = Color.Transparent
        picSpinner.Location = New Point(35, 20)
        picSpinner.Name = "picSpinner"
        picSpinner.Size = New Size(40, 40)
        picSpinner.SizeMode = PictureBoxSizeMode.CenterImage
        picSpinner.TabIndex = 16
        picSpinner.TabStop = False
        ' 
        ' lblStatus
        ' 
        lblStatus.BackColor = Color.Transparent
        lblStatus.Font = New Font("Segoe UI", 17.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblStatus.ForeColor = Color.FromArgb(CByte(0), CByte(51), CByte(102))
        lblStatus.Location = New Point(110, 15)
        lblStatus.Name = "lblStatus"
        lblStatus.Size = New Size(400, 45)
        lblStatus.TabIndex = 15
        lblStatus.Text = "Connecting To Database..."
        lblStatus.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblDots
        ' 
        lblDots.AutoSize = True
        lblDots.BackColor = Color.Transparent
        lblDots.Font = New Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblDots.ForeColor = Color.FromArgb(CByte(0), CByte(51), CByte(102))
        lblDots.Location = New Point(490, 25)
        lblDots.Name = "lblDots"
        lblDots.Size = New Size(28, 30)
        lblDots.TabIndex = 0
        lblDots.Text = "..."
        ' 
        ' tmrAnimation
        ' 
        tmrAnimation.Enabled = True
        tmrAnimation.Interval = 150
        ' 
        ' frmSplash
        ' 
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), Image)
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(913, 486)
        Controls.Add(pnlLoading)
        Controls.Add(lblSubtitle)
        Controls.Add(lblTitle)
        Controls.Add(pnlDivider)
        Controls.Add(picLogo)
        Controls.Add(pnlBottomAccent)
        Controls.Add(pnlTopAccent)
        DoubleBuffered = True
        Name = "frmSplash"
        StartPosition = FormStartPosition.CenterScreen
        Text = "STUDENT FEE MANAGEMENT SYSTEM"
        pnlBottomAccent.ResumeLayout(False)
        pnlBottomAccent.PerformLayout()
        CType(picLogo, ComponentModel.ISupportInitialize).EndInit()
        pnlLoading.ResumeLayout(False)
        pnlLoading.PerformLayout()
        CType(picSpinner, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents pnlTopAccent As Panel
    Friend WithEvents pnlBottomAccent As Panel
    Friend WithEvents picLogo As PictureBox
    Friend WithEvents pnlDivider As Panel
    Friend WithEvents lblTitle As Label
    Friend WithEvents lblSubtitle As Label
    Friend WithEvents pnlLoading As Panel
    Friend WithEvents lblUniversity As Label
    Friend WithEvents lblFooterSubtitle As Label
    Friend WithEvents lblFooter As Label
    Friend WithEvents pnlFooterDivider As Panel
    Friend WithEvents tmrAnimation As Timer
    Friend WithEvents lblDots As Label
    Friend WithEvents picSpinner As PictureBox
    Friend WithEvents lblStatus As Label
End Class
