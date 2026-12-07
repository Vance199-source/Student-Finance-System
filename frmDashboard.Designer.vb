<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmDashboard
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
        pnlSidebar = New Panel()
        lblUniversity = New Label()
        lblSystemName = New Label()
        pnlSidebarDivider = New Panel()
        btnDashboard = New Button()
        pnlSidebar.SuspendLayout()
        SuspendLayout()
        ' 
        ' pnlSidebar
        ' 
        pnlSidebar.BackColor = Color.FromArgb(CByte(0), CByte(51), CByte(102))
        pnlSidebar.Controls.Add(btnDashboard)
        pnlSidebar.Controls.Add(pnlSidebarDivider)
        pnlSidebar.Controls.Add(lblSystemName)
        pnlSidebar.Controls.Add(lblUniversity)
        pnlSidebar.Dock = DockStyle.Left
        pnlSidebar.Location = New Point(0, 0)
        pnlSidebar.Name = "pnlSidebar"
        pnlSidebar.Size = New Size(240, 749)
        pnlSidebar.TabIndex = 0
        ' 
        ' lblUniversity
        ' 
        lblUniversity.AutoSize = True
        lblUniversity.BackColor = Color.Transparent
        lblUniversity.Font = New Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblUniversity.ForeColor = Color.White
        lblUniversity.Location = New Point(25, 30)
        lblUniversity.Name = "lblUniversity"
        lblUniversity.Size = New Size(124, 45)
        lblUniversity.TabIndex = 0
        lblUniversity.Text = "DEKUT"
        lblUniversity.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblSystemName
        ' 
        lblSystemName.AutoSize = True
        lblSystemName.BackColor = Color.Transparent
        lblSystemName.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblSystemName.ForeColor = Color.FromArgb(CByte(184), CByte(204), CByte(224))
        lblSystemName.Location = New Point(25, 80)
        lblSystemName.Name = "lblSystemName"
        lblSystemName.Size = New Size(179, 17)
        lblSystemName.TabIndex = 1
        lblSystemName.Text = "STUDENT FINANCE SYSTEM"
        ' 
        ' pnlSidebarDivider
        ' 
        pnlSidebarDivider.BackColor = Color.FromArgb(CByte(109), CByte(142), CByte(173))
        pnlSidebarDivider.Location = New Point(20, 135)
        pnlSidebarDivider.Name = "pnlSidebarDivider"
        pnlSidebarDivider.Size = New Size(200, 2)
        pnlSidebarDivider.TabIndex = 2
        ' 
        ' btnDashboard
        ' 
        btnDashboard.AutoSize = True
        btnDashboard.BackColor = Color.FromArgb(CByte(54), CByte(95), CByte(134))
        btnDashboard.Cursor = Cursors.Hand
        btnDashboard.FlatAppearance.BorderSize = 0
        btnDashboard.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(54), CByte(95), CByte(134))
        btnDashboard.FlatStyle = FlatStyle.Flat
        btnDashboard.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnDashboard.ForeColor = Color.White
        btnDashboard.Location = New Point(15, 165)
        btnDashboard.Name = "btnDashboard"
        btnDashboard.Size = New Size(87, 29)
        btnDashboard.TabIndex = 3
        btnDashboard.Text = "Dashboard"
        btnDashboard.TextAlign = ContentAlignment.MiddleLeft
        btnDashboard.UseVisualStyleBackColor = False
        ' 
        ' frmDashboard
        ' 
        AutoScaleDimensions = New SizeF(7F, 17F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(232), CByte(240), CByte(248))
        ClientSize = New Size(1184, 749)
        Controls.Add(pnlSidebar)
        Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        FormBorderStyle = FormBorderStyle.FixedSingle
        Name = "frmDashboard"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Student Finance Management System"
        pnlSidebar.ResumeLayout(False)
        pnlSidebar.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlSidebar As Panel
    Friend WithEvents lblUniversity As Label
    Friend WithEvents lblSystemName As Label
    Friend WithEvents pnlSidebarDivider As Panel
    Friend WithEvents btnDashboard As Button
End Class
