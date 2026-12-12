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
        Dim DataGridViewCellStyle1 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As DataGridViewCellStyle = New DataGridViewCellStyle()
        pnlSidebar = New Panel()
        btnLogout = New Button()
        btnClearance = New Button()
        btnBalances = New Button()
        btnPayments = New Button()
        btnInvoices = New Button()
        btnStudents = New Button()
        btnDashboard = New Button()
        pnlSidebarDivider = New Panel()
        lblSystemName = New Label()
        lblUniversity = New Label()
        pnlMain = New Panel()
        lblFooter = New Label()
        btnQuickViewBalances = New Button()
        btnQuickRecordPayment = New Button()
        btnQuickGenerateInvoice = New Button()
        btnQuickRegisterStudent = New Button()
        lblQuickActions = New Label()
        pnlRecentActivity = New Panel()
        dgvRecentActivity = New DataGridView()
        colActivityDate = New DataGridViewTextBoxColumn()
        colActivityDescription = New DataGridViewTextBoxColumn()
        colActivityUser = New DataGridViewTextBoxColumn()
        colActivityStatus = New DataGridViewTextBoxColumn()
        lblRecentActivity = New Label()
        pnlFeeInvoices = New Panel()
        lblFeeInvoicesValue = New Label()
        lblFeeInvoices = New Label()
        pnlOutstandingBalance = New Panel()
        lblOutstandingBalanceValue = New Label()
        lblOutstandingBalance = New Label()
        pnlTotalPayments = New Panel()
        lblTotalPaymentsValue = New Label()
        lblTotalPayments = New Label()
        pnlTotalStudents = New Panel()
        lblTotalStudentsValue = New Label()
        lblTotalStudents = New Label()
        lblOverviewTitle = New Label()
        pnlHeader = New Panel()
        lblWelcomeUser = New Label()
        lblDashboardTitle = New Label()
        pnlSidebar.SuspendLayout()
        pnlMain.SuspendLayout()
        pnlRecentActivity.SuspendLayout()
        CType(dgvRecentActivity, ComponentModel.ISupportInitialize).BeginInit()
        pnlFeeInvoices.SuspendLayout()
        pnlOutstandingBalance.SuspendLayout()
        pnlTotalPayments.SuspendLayout()
        pnlTotalStudents.SuspendLayout()
        pnlHeader.SuspendLayout()
        SuspendLayout()
        ' 
        ' pnlSidebar
        ' 
        pnlSidebar.BackColor = Color.FromArgb(CByte(0), CByte(51), CByte(102))
        pnlSidebar.Controls.Add(btnLogout)
        pnlSidebar.Controls.Add(btnClearance)
        pnlSidebar.Controls.Add(btnBalances)
        pnlSidebar.Controls.Add(btnPayments)
        pnlSidebar.Controls.Add(btnInvoices)
        pnlSidebar.Controls.Add(btnStudents)
        pnlSidebar.Controls.Add(btnDashboard)
        pnlSidebar.Controls.Add(pnlSidebarDivider)
        pnlSidebar.Controls.Add(lblSystemName)
        pnlSidebar.Controls.Add(lblUniversity)
        pnlSidebar.Dock = DockStyle.Left
        pnlSidebar.Location = New Point(0, 0)
        pnlSidebar.Name = "pnlSidebar"
        pnlSidebar.Size = New Size(240, 711)
        pnlSidebar.TabIndex = 0
        ' 
        ' btnLogout
        ' 
        btnLogout.BackColor = Color.FromArgb(CByte(54), CByte(95), CByte(134))
        btnLogout.Cursor = Cursors.Hand
        btnLogout.FlatAppearance.BorderSize = 0
        btnLogout.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(54), CByte(95), CByte(134))
        btnLogout.FlatStyle = FlatStyle.Popup
        btnLogout.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnLogout.ForeColor = Color.White
        btnLogout.Location = New Point(15, 660)
        btnLogout.Name = "btnLogout"
        btnLogout.Size = New Size(210, 45)
        btnLogout.TabIndex = 9
        btnLogout.Text = "Logout"
        btnLogout.TextAlign = ContentAlignment.MiddleLeft
        btnLogout.UseVisualStyleBackColor = False
        ' 
        ' btnClearance
        ' 
        btnClearance.BackColor = Color.FromArgb(CByte(54), CByte(95), CByte(134))
        btnClearance.Cursor = Cursors.Hand
        btnClearance.FlatAppearance.BorderSize = 0
        btnClearance.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(54), CByte(95), CByte(134))
        btnClearance.FlatStyle = FlatStyle.Popup
        btnClearance.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnClearance.ForeColor = Color.White
        btnClearance.Location = New Point(15, 440)
        btnClearance.Name = "btnClearance"
        btnClearance.Size = New Size(210, 45)
        btnClearance.TabIndex = 8
        btnClearance.Text = "Exam Clearance"
        btnClearance.TextAlign = ContentAlignment.MiddleLeft
        btnClearance.UseVisualStyleBackColor = False
        ' 
        ' btnBalances
        ' 
        btnBalances.BackColor = Color.FromArgb(CByte(54), CByte(95), CByte(134))
        btnBalances.Cursor = Cursors.Hand
        btnBalances.FlatAppearance.BorderSize = 0
        btnBalances.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(0), CByte(51), CByte(102))
        btnBalances.FlatStyle = FlatStyle.Popup
        btnBalances.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnBalances.ForeColor = Color.White
        btnBalances.Location = New Point(15, 385)
        btnBalances.Name = "btnBalances"
        btnBalances.Size = New Size(210, 45)
        btnBalances.TabIndex = 7
        btnBalances.Text = "Fee Balances"
        btnBalances.TextAlign = ContentAlignment.MiddleLeft
        btnBalances.UseVisualStyleBackColor = False
        ' 
        ' btnPayments
        ' 
        btnPayments.BackColor = Color.FromArgb(CByte(54), CByte(95), CByte(134))
        btnPayments.Cursor = Cursors.Hand
        btnPayments.FlatAppearance.BorderSize = 0
        btnPayments.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(0), CByte(51), CByte(102))
        btnPayments.FlatStyle = FlatStyle.Popup
        btnPayments.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnPayments.ForeColor = Color.White
        btnPayments.Location = New Point(15, 330)
        btnPayments.Name = "btnPayments"
        btnPayments.Size = New Size(210, 45)
        btnPayments.TabIndex = 6
        btnPayments.Text = "Payments"
        btnPayments.TextAlign = ContentAlignment.MiddleLeft
        btnPayments.UseVisualStyleBackColor = False
        ' 
        ' btnInvoices
        ' 
        btnInvoices.BackColor = Color.FromArgb(CByte(54), CByte(95), CByte(134))
        btnInvoices.Cursor = Cursors.Hand
        btnInvoices.FlatAppearance.BorderSize = 0
        btnInvoices.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(54), CByte(95), CByte(134))
        btnInvoices.FlatStyle = FlatStyle.Popup
        btnInvoices.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnInvoices.Location = New Point(15, 275)
        btnInvoices.Name = "btnInvoices"
        btnInvoices.Size = New Size(210, 45)
        btnInvoices.TabIndex = 5
        btnInvoices.Text = "Fee Invoices"
        btnInvoices.TextAlign = ContentAlignment.MiddleLeft
        btnInvoices.UseVisualStyleBackColor = False
        ' 
        ' btnStudents
        ' 
        btnStudents.BackColor = Color.FromArgb(CByte(54), CByte(95), CByte(134))
        btnStudents.Cursor = Cursors.Hand
        btnStudents.FlatAppearance.BorderSize = 0
        btnStudents.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(54), CByte(95), CByte(134))
        btnStudents.FlatStyle = FlatStyle.Popup
        btnStudents.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnStudents.ForeColor = Color.White
        btnStudents.Location = New Point(15, 220)
        btnStudents.Name = "btnStudents"
        btnStudents.Size = New Size(210, 45)
        btnStudents.TabIndex = 4
        btnStudents.Text = "Students"
        btnStudents.TextAlign = ContentAlignment.MiddleLeft
        btnStudents.UseVisualStyleBackColor = False
        ' 
        ' btnDashboard
        ' 
        btnDashboard.AutoSize = True
        btnDashboard.BackColor = Color.FromArgb(CByte(54), CByte(95), CByte(134))
        btnDashboard.Cursor = Cursors.Hand
        btnDashboard.FlatAppearance.BorderSize = 0
        btnDashboard.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(54), CByte(95), CByte(134))
        btnDashboard.FlatStyle = FlatStyle.Popup
        btnDashboard.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnDashboard.ForeColor = Color.White
        btnDashboard.Location = New Point(15, 165)
        btnDashboard.Name = "btnDashboard"
        btnDashboard.Size = New Size(210, 45)
        btnDashboard.TabIndex = 3
        btnDashboard.Text = "Dashboard"
        btnDashboard.TextAlign = ContentAlignment.MiddleLeft
        btnDashboard.UseVisualStyleBackColor = False
        ' 
        ' pnlSidebarDivider
        ' 
        pnlSidebarDivider.BackColor = Color.FromArgb(CByte(109), CByte(142), CByte(173))
        pnlSidebarDivider.Location = New Point(20, 135)
        pnlSidebarDivider.Name = "pnlSidebarDivider"
        pnlSidebarDivider.Size = New Size(200, 2)
        pnlSidebarDivider.TabIndex = 2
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
        ' pnlMain
        ' 
        pnlMain.Controls.Add(lblFooter)
        pnlMain.Controls.Add(btnQuickViewBalances)
        pnlMain.Controls.Add(btnQuickRecordPayment)
        pnlMain.Controls.Add(btnQuickGenerateInvoice)
        pnlMain.Controls.Add(btnQuickRegisterStudent)
        pnlMain.Controls.Add(lblQuickActions)
        pnlMain.Controls.Add(pnlRecentActivity)
        pnlMain.Controls.Add(lblRecentActivity)
        pnlMain.Controls.Add(pnlFeeInvoices)
        pnlMain.Controls.Add(pnlOutstandingBalance)
        pnlMain.Controls.Add(pnlTotalPayments)
        pnlMain.Controls.Add(pnlTotalStudents)
        pnlMain.Controls.Add(lblOverviewTitle)
        pnlMain.Controls.Add(pnlHeader)
        pnlMain.Location = New Point(240, 0)
        pnlMain.Name = "pnlMain"
        pnlMain.Size = New Size(960, 750)
        pnlMain.TabIndex = 1
        ' 
        ' lblFooter
        ' 
        lblFooter.BackColor = Color.Transparent
        lblFooter.Font = New Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblFooter.ForeColor = Color.FromArgb(CByte(109), CByte(142), CByte(173))
        lblFooter.Location = New Point(30, 710)
        lblFooter.Name = "lblFooter"
        lblFooter.Size = New Size(500, 20)
        lblFooter.TabIndex = 13
        lblFooter.Text = vbTab & "Student Finance Management System © 2026"
        lblFooter.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' btnQuickViewBalances
        ' 
        btnQuickViewBalances.BackColor = Color.FromArgb(CByte(54), CByte(95), CByte(134))
        btnQuickViewBalances.Cursor = Cursors.Hand
        btnQuickViewBalances.FlatAppearance.BorderSize = 0
        btnQuickViewBalances.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(0), CByte(51), CByte(102))
        btnQuickViewBalances.FlatStyle = FlatStyle.Popup
        btnQuickViewBalances.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnQuickViewBalances.ForeColor = Color.White
        btnQuickViewBalances.Location = New Point(690, 650)
        btnQuickViewBalances.Name = "btnQuickViewBalances"
        btnQuickViewBalances.Size = New Size(200, 45)
        btnQuickViewBalances.TabIndex = 12
        btnQuickViewBalances.Text = "View Balances"
        btnQuickViewBalances.UseVisualStyleBackColor = False
        ' 
        ' btnQuickRecordPayment
        ' 
        btnQuickRecordPayment.BackColor = Color.FromArgb(CByte(54), CByte(95), CByte(134))
        btnQuickRecordPayment.Cursor = Cursors.Hand
        btnQuickRecordPayment.FlatAppearance.BorderSize = 0
        btnQuickRecordPayment.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(0), CByte(51), CByte(102))
        btnQuickRecordPayment.FlatStyle = FlatStyle.Popup
        btnQuickRecordPayment.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnQuickRecordPayment.ForeColor = Color.White
        btnQuickRecordPayment.Location = New Point(470, 650)
        btnQuickRecordPayment.Name = "btnQuickRecordPayment"
        btnQuickRecordPayment.Size = New Size(200, 45)
        btnQuickRecordPayment.TabIndex = 11
        btnQuickRecordPayment.Text = "+ Record Payment"
        btnQuickRecordPayment.UseVisualStyleBackColor = False
        ' 
        ' btnQuickGenerateInvoice
        ' 
        btnQuickGenerateInvoice.BackColor = Color.FromArgb(CByte(54), CByte(95), CByte(134))
        btnQuickGenerateInvoice.Cursor = Cursors.Hand
        btnQuickGenerateInvoice.FlatAppearance.BorderSize = 0
        btnQuickGenerateInvoice.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(0), CByte(51), CByte(102))
        btnQuickGenerateInvoice.FlatStyle = FlatStyle.Popup
        btnQuickGenerateInvoice.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnQuickGenerateInvoice.ForeColor = Color.White
        btnQuickGenerateInvoice.Location = New Point(250, 650)
        btnQuickGenerateInvoice.Name = "btnQuickGenerateInvoice"
        btnQuickGenerateInvoice.Size = New Size(200, 45)
        btnQuickGenerateInvoice.TabIndex = 10
        btnQuickGenerateInvoice.Text = "+ Generate Invoice"
        btnQuickGenerateInvoice.UseVisualStyleBackColor = False
        ' 
        ' btnQuickRegisterStudent
        ' 
        btnQuickRegisterStudent.BackColor = Color.FromArgb(CByte(54), CByte(95), CByte(134))
        btnQuickRegisterStudent.Cursor = Cursors.Hand
        btnQuickRegisterStudent.FlatAppearance.BorderSize = 0
        btnQuickRegisterStudent.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(0), CByte(51), CByte(102))
        btnQuickRegisterStudent.FlatStyle = FlatStyle.Popup
        btnQuickRegisterStudent.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnQuickRegisterStudent.ForeColor = Color.White
        btnQuickRegisterStudent.Location = New Point(30, 650)
        btnQuickRegisterStudent.Name = "btnQuickRegisterStudent"
        btnQuickRegisterStudent.Size = New Size(200, 45)
        btnQuickRegisterStudent.TabIndex = 9
        btnQuickRegisterStudent.Text = "+ Register Student"
        btnQuickRegisterStudent.UseVisualStyleBackColor = False
        ' 
        ' lblQuickActions
        ' 
        lblQuickActions.BackColor = Color.Transparent
        lblQuickActions.Font = New Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblQuickActions.ForeColor = Color.FromArgb(CByte(0), CByte(51), CByte(102))
        lblQuickActions.Location = New Point(30, 610)
        lblQuickActions.Name = "lblQuickActions"
        lblQuickActions.Size = New Size(300, 35)
        lblQuickActions.TabIndex = 8
        lblQuickActions.Text = "Quick Actions"
        lblQuickActions.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' pnlRecentActivity
        ' 
        pnlRecentActivity.BackColor = Color.White
        pnlRecentActivity.BorderStyle = BorderStyle.FixedSingle
        pnlRecentActivity.Controls.Add(dgvRecentActivity)
        pnlRecentActivity.Location = New Point(30, 370)
        pnlRecentActivity.Name = "pnlRecentActivity"
        pnlRecentActivity.Size = New Size(880, 230)
        pnlRecentActivity.TabIndex = 7
        ' 
        ' dgvRecentActivity
        ' 
        dgvRecentActivity.AllowUserToAddRows = False
        dgvRecentActivity.AllowUserToDeleteRows = False
        dgvRecentActivity.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvRecentActivity.BackgroundColor = Color.White
        dgvRecentActivity.BorderStyle = BorderStyle.None
        dgvRecentActivity.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
        DataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = Color.FromArgb(CByte(0), CByte(51), CByte(102))
        DataGridViewCellStyle1.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        DataGridViewCellStyle1.ForeColor = Color.White
        DataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = DataGridViewTriState.False
        dgvRecentActivity.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        dgvRecentActivity.ColumnHeadersHeight = 40
        dgvRecentActivity.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        dgvRecentActivity.Columns.AddRange(New DataGridViewColumn() {colActivityDate, colActivityDescription, colActivityUser, colActivityStatus})
        DataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = Color.White
        DataGridViewCellStyle2.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        DataGridViewCellStyle2.ForeColor = Color.FromArgb(CByte(51), CByte(51), CByte(51))
        DataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(CByte(220), CByte(230), CByte(241))
        DataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(CByte(0), CByte(51), CByte(102))
        DataGridViewCellStyle2.WrapMode = DataGridViewTriState.False
        dgvRecentActivity.DefaultCellStyle = DataGridViewCellStyle2
        dgvRecentActivity.EnableHeadersVisualStyles = False
        dgvRecentActivity.GridColor = Color.FromArgb(CByte(232), CByte(240), CByte(248))
        dgvRecentActivity.Location = New Point(10, 10)
        dgvRecentActivity.MultiSelect = False
        dgvRecentActivity.Name = "dgvRecentActivity"
        dgvRecentActivity.ReadOnly = True
        dgvRecentActivity.RowHeadersVisible = False
        dgvRecentActivity.RowTemplate.Height = 35
        dgvRecentActivity.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvRecentActivity.Size = New Size(858, 210)
        dgvRecentActivity.TabIndex = 0
        ' 
        ' colActivityDate
        ' 
        colActivityDate.AutoSizeMode = DataGridViewAutoSizeColumnMode.None
        colActivityDate.HeaderText = "Date"
        colActivityDate.Name = "colActivityDate"
        colActivityDate.ReadOnly = True
        colActivityDate.SortMode = DataGridViewColumnSortMode.NotSortable
        colActivityDate.Width = 150
        ' 
        ' colActivityDescription
        ' 
        colActivityDescription.AutoSizeMode = DataGridViewAutoSizeColumnMode.None
        colActivityDescription.HeaderText = "Activity Description"
        colActivityDescription.Name = "colActivityDescription"
        colActivityDescription.ReadOnly = True
        colActivityDescription.SortMode = DataGridViewColumnSortMode.NotSortable
        colActivityDescription.Width = 400
        ' 
        ' colActivityUser
        ' 
        colActivityUser.AutoSizeMode = DataGridViewAutoSizeColumnMode.None
        colActivityUser.HeaderText = "User"
        colActivityUser.Name = "colActivityUser"
        colActivityUser.ReadOnly = True
        colActivityUser.SortMode = DataGridViewColumnSortMode.NotSortable
        colActivityUser.Width = 180
        ' 
        ' colActivityStatus
        ' 
        colActivityStatus.AutoSizeMode = DataGridViewAutoSizeColumnMode.None
        colActivityStatus.HeaderText = "Status"
        colActivityStatus.Name = "colActivityStatus"
        colActivityStatus.ReadOnly = True
        colActivityStatus.SortMode = DataGridViewColumnSortMode.NotSortable
        colActivityStatus.Width = 120
        ' 
        ' lblRecentActivity
        ' 
        lblRecentActivity.BackColor = Color.Transparent
        lblRecentActivity.Font = New Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblRecentActivity.ForeColor = Color.FromArgb(CByte(0), CByte(51), CByte(102))
        lblRecentActivity.Location = New Point(30, 325)
        lblRecentActivity.Name = "lblRecentActivity"
        lblRecentActivity.Size = New Size(300, 35)
        lblRecentActivity.TabIndex = 6
        lblRecentActivity.Text = "Recent Activity"
        lblRecentActivity.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' pnlFeeInvoices
        ' 
        pnlFeeInvoices.BackColor = Color.White
        pnlFeeInvoices.BorderStyle = BorderStyle.FixedSingle
        pnlFeeInvoices.Controls.Add(lblFeeInvoicesValue)
        pnlFeeInvoices.Controls.Add(lblFeeInvoices)
        pnlFeeInvoices.Location = New Point(705, 160)
        pnlFeeInvoices.Name = "pnlFeeInvoices"
        pnlFeeInvoices.Size = New Size(205, 130)
        pnlFeeInvoices.TabIndex = 5
        ' 
        ' lblFeeInvoicesValue
        ' 
        lblFeeInvoicesValue.BackColor = Color.Transparent
        lblFeeInvoicesValue.Font = New Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblFeeInvoicesValue.ForeColor = Color.FromArgb(CByte(0), CByte(51), CByte(102))
        lblFeeInvoicesValue.Location = New Point(15, 50)
        lblFeeInvoicesValue.Name = "lblFeeInvoicesValue"
        lblFeeInvoicesValue.Size = New Size(175, 45)
        lblFeeInvoicesValue.TabIndex = 1
        lblFeeInvoicesValue.Text = "0"
        lblFeeInvoicesValue.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblFeeInvoices
        ' 
        lblFeeInvoices.BackColor = Color.Transparent
        lblFeeInvoices.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblFeeInvoices.ForeColor = Color.FromArgb(CByte(109), CByte(142), CByte(173))
        lblFeeInvoices.Location = New Point(15, 15)
        lblFeeInvoices.Name = "lblFeeInvoices"
        lblFeeInvoices.Size = New Size(175, 25)
        lblFeeInvoices.TabIndex = 0
        lblFeeInvoices.Text = "Fee Invoices"
        lblFeeInvoices.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' pnlOutstandingBalance
        ' 
        pnlOutstandingBalance.BackColor = Color.White
        pnlOutstandingBalance.BorderStyle = BorderStyle.FixedSingle
        pnlOutstandingBalance.Controls.Add(lblOutstandingBalanceValue)
        pnlOutstandingBalance.Controls.Add(lblOutstandingBalance)
        pnlOutstandingBalance.Location = New Point(480, 160)
        pnlOutstandingBalance.Name = "pnlOutstandingBalance"
        pnlOutstandingBalance.Size = New Size(205, 130)
        pnlOutstandingBalance.TabIndex = 4
        ' 
        ' lblOutstandingBalanceValue
        ' 
        lblOutstandingBalanceValue.BackColor = Color.Transparent
        lblOutstandingBalanceValue.Font = New Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblOutstandingBalanceValue.ForeColor = Color.FromArgb(CByte(192), CByte(57), CByte(43))
        lblOutstandingBalanceValue.Location = New Point(15, 50)
        lblOutstandingBalanceValue.Name = "lblOutstandingBalanceValue"
        lblOutstandingBalanceValue.Size = New Size(175, 45)
        lblOutstandingBalanceValue.TabIndex = 1
        lblOutstandingBalanceValue.Text = "KES 0.00"
        lblOutstandingBalanceValue.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblOutstandingBalance
        ' 
        lblOutstandingBalance.BackColor = Color.Transparent
        lblOutstandingBalance.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblOutstandingBalance.ForeColor = Color.FromArgb(CByte(109), CByte(142), CByte(173))
        lblOutstandingBalance.Location = New Point(15, 15)
        lblOutstandingBalance.Name = "lblOutstandingBalance"
        lblOutstandingBalance.Size = New Size(175, 25)
        lblOutstandingBalance.TabIndex = 0
        lblOutstandingBalance.Text = "Outstanding Balance"
        lblOutstandingBalance.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' pnlTotalPayments
        ' 
        pnlTotalPayments.BackColor = Color.White
        pnlTotalPayments.BorderStyle = BorderStyle.FixedSingle
        pnlTotalPayments.Controls.Add(lblTotalPaymentsValue)
        pnlTotalPayments.Controls.Add(lblTotalPayments)
        pnlTotalPayments.Location = New Point(255, 160)
        pnlTotalPayments.Name = "pnlTotalPayments"
        pnlTotalPayments.Size = New Size(205, 130)
        pnlTotalPayments.TabIndex = 3
        ' 
        ' lblTotalPaymentsValue
        ' 
        lblTotalPaymentsValue.BackColor = Color.Transparent
        lblTotalPaymentsValue.Font = New Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblTotalPaymentsValue.ForeColor = Color.FromArgb(CByte(0), CByte(51), CByte(102))
        lblTotalPaymentsValue.Location = New Point(15, 50)
        lblTotalPaymentsValue.Name = "lblTotalPaymentsValue"
        lblTotalPaymentsValue.Size = New Size(175, 45)
        lblTotalPaymentsValue.TabIndex = 1
        lblTotalPaymentsValue.Text = "KES 0.00"
        lblTotalPaymentsValue.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblTotalPayments
        ' 
        lblTotalPayments.BackColor = Color.Transparent
        lblTotalPayments.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblTotalPayments.ForeColor = Color.FromArgb(CByte(109), CByte(142), CByte(173))
        lblTotalPayments.Location = New Point(15, 15)
        lblTotalPayments.Name = "lblTotalPayments"
        lblTotalPayments.Size = New Size(175, 25)
        lblTotalPayments.TabIndex = 0
        lblTotalPayments.Text = "Total Payments"
        lblTotalPayments.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' pnlTotalStudents
        ' 
        pnlTotalStudents.BackColor = Color.White
        pnlTotalStudents.BorderStyle = BorderStyle.FixedSingle
        pnlTotalStudents.Controls.Add(lblTotalStudentsValue)
        pnlTotalStudents.Controls.Add(lblTotalStudents)
        pnlTotalStudents.Location = New Point(30, 160)
        pnlTotalStudents.Name = "pnlTotalStudents"
        pnlTotalStudents.Size = New Size(205, 130)
        pnlTotalStudents.TabIndex = 2
        ' 
        ' lblTotalStudentsValue
        ' 
        lblTotalStudentsValue.BackColor = Color.Transparent
        lblTotalStudentsValue.Font = New Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblTotalStudentsValue.ForeColor = Color.FromArgb(CByte(0), CByte(51), CByte(102))
        lblTotalStudentsValue.Location = New Point(15, 50)
        lblTotalStudentsValue.Name = "lblTotalStudentsValue"
        lblTotalStudentsValue.Size = New Size(175, 45)
        lblTotalStudentsValue.TabIndex = 1
        lblTotalStudentsValue.Text = "0"
        lblTotalStudentsValue.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblTotalStudents
        ' 
        lblTotalStudents.BackColor = Color.Transparent
        lblTotalStudents.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblTotalStudents.ForeColor = Color.FromArgb(CByte(109), CByte(142), CByte(173))
        lblTotalStudents.Location = New Point(15, 15)
        lblTotalStudents.Name = "lblTotalStudents"
        lblTotalStudents.Size = New Size(175, 25)
        lblTotalStudents.TabIndex = 0
        lblTotalStudents.Text = "Total Students"
        lblTotalStudents.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblOverviewTitle
        ' 
        lblOverviewTitle.AutoSize = True
        lblOverviewTitle.BackColor = Color.Transparent
        lblOverviewTitle.Font = New Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblOverviewTitle.ForeColor = Color.FromArgb(CByte(0), CByte(51), CByte(102))
        lblOverviewTitle.Location = New Point(30, 105)
        lblOverviewTitle.Name = "lblOverviewTitle"
        lblOverviewTitle.Size = New Size(105, 30)
        lblOverviewTitle.TabIndex = 1
        lblOverviewTitle.Text = "Overview"
        lblOverviewTitle.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' pnlHeader
        ' 
        pnlHeader.BackColor = Color.White
        pnlHeader.Controls.Add(lblWelcomeUser)
        pnlHeader.Controls.Add(lblDashboardTitle)
        pnlHeader.Location = New Point(0, 0)
        pnlHeader.Name = "pnlHeader"
        pnlHeader.Size = New Size(960, 80)
        pnlHeader.TabIndex = 0
        ' 
        ' lblWelcomeUser
        ' 
        lblWelcomeUser.AutoSize = True
        lblWelcomeUser.BackColor = Color.Transparent
        lblWelcomeUser.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblWelcomeUser.ForeColor = Color.FromArgb(CByte(54), CByte(95), CByte(134))
        lblWelcomeUser.Location = New Point(650, 25)
        lblWelcomeUser.Name = "lblWelcomeUser"
        lblWelcomeUser.Size = New Size(159, 17)
        lblWelcomeUser.TabIndex = 1
        lblWelcomeUser.Text = "Welcome, Administrator"
        lblWelcomeUser.TextAlign = ContentAlignment.MiddleRight
        ' 
        ' lblDashboardTitle
        ' 
        lblDashboardTitle.AutoSize = True
        lblDashboardTitle.BackColor = Color.Transparent
        lblDashboardTitle.Font = New Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblDashboardTitle.ForeColor = Color.FromArgb(CByte(0), CByte(51), CByte(102))
        lblDashboardTitle.Location = New Point(30, 20)
        lblDashboardTitle.Name = "lblDashboardTitle"
        lblDashboardTitle.Size = New Size(157, 37)
        lblDashboardTitle.TabIndex = 0
        lblDashboardTitle.Text = "Dashboard"
        lblDashboardTitle.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' frmDashboard
        ' 
        AutoScaleDimensions = New SizeF(7F, 17F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(232), CByte(240), CByte(248))
        ClientSize = New Size(1184, 711)
        Controls.Add(pnlMain)
        Controls.Add(pnlSidebar)
        Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        MinimizeBox = False
        Name = "frmDashboard"
        StartPosition = FormStartPosition.CenterScreen
        Text = "STUDENT FINANCE MANAGEMENT SYSTEM"
        pnlSidebar.ResumeLayout(False)
        pnlSidebar.PerformLayout()
        pnlMain.ResumeLayout(False)
        pnlMain.PerformLayout()
        pnlRecentActivity.ResumeLayout(False)
        CType(dgvRecentActivity, ComponentModel.ISupportInitialize).EndInit()
        pnlFeeInvoices.ResumeLayout(False)
        pnlOutstandingBalance.ResumeLayout(False)
        pnlTotalPayments.ResumeLayout(False)
        pnlTotalStudents.ResumeLayout(False)
        pnlHeader.ResumeLayout(False)
        pnlHeader.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlSidebar As Panel
    Friend WithEvents lblUniversity As Label
    Friend WithEvents lblSystemName As Label
    Friend WithEvents pnlSidebarDivider As Panel
    Friend WithEvents btnDashboard As Button
    Friend WithEvents btnStudents As Button
    Friend WithEvents btnInvoices As Button
    Friend WithEvents btnPayments As Button
    Friend WithEvents btnBalances As Button
    Friend WithEvents btnClearance As Button
    Friend WithEvents btnLogout As Button
    Friend WithEvents pnlMain As Panel
    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lblWelcomeUser As Label
    Friend WithEvents lblDashboardTitle As Label
    Friend WithEvents lblOverviewTitle As Label
    Friend WithEvents pnlTotalStudents As Panel
    Friend WithEvents lblTotalStudents As Label
    Friend WithEvents lblTotalStudentsValue As Label
    Friend WithEvents pnlTotalPayments As Panel
    Friend WithEvents lblTotalPayments As Label
    Friend WithEvents lblTotalPaymentsValue As Label
    Friend WithEvents pnlOutstandingBalance As Panel
    Friend WithEvents lblOutstandingBalance As Label
    Friend WithEvents lblOutstandingBalanceValue As Label
    Friend WithEvents pnlFeeInvoices As Panel
    Friend WithEvents lblFeeInvoices As Label
    Friend WithEvents lblFeeInvoicesValue As Label
    Friend WithEvents lblRecentActivity As Label
    Friend WithEvents pnlRecentActivity As Panel
    Friend WithEvents dgvRecentActivity As DataGridView
    Friend WithEvents colActivityDate As DataGridViewTextBoxColumn
    Friend WithEvents colActivityDescription As DataGridViewTextBoxColumn
    Friend WithEvents colActivityUser As DataGridViewTextBoxColumn
    Friend WithEvents colActivityStatus As DataGridViewTextBoxColumn
    Friend WithEvents lblQuickActions As Label
    Friend WithEvents btnQuickRegisterStudent As Button
    Friend WithEvents btnQuickRecordPayment As Button
    Friend WithEvents btnQuickGenerateInvoice As Button
    Friend WithEvents btnQuickViewBalances As Button
    Friend WithEvents lblFooter As Label
End Class
