Imports MySql.Data.MySqlClient
Public Class frmDashboard
    Private Sub frmDashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        LoadDashboardStatistics()
        LoadRecentActivity()

    End Sub

    Private Sub LoadRecentActivity()

        Try

            Using conn As MySqlConnection = Db.GetConnection()

                conn.Open()

                Dim query As String =
                "SELECT " &
                "a.activity_date AS ActivityDate, " &
                "a.activity_description AS ActivityDescription, " &
                "COALESCE(u.username, 'System') AS ActivityUser, " &
                "a.status AS ActivityStatus " &
                "FROM activity_logs a " &
                "LEFT JOIN users u ON a.user_id = u.user_id " &
                "ORDER BY a.activity_date DESC " &
                "LIMIT 10"

                Using adapter As New MySqlDataAdapter(query, conn)

                    Dim table As New DataTable()

                    adapter.Fill(table)

                    colActivityDate.DataPropertyName = "ActivityDate"
                    colActivityDescription.DataPropertyName = "ActivityDescription"
                    colActivityUser.DataPropertyName = "ActivityUser"
                    colActivityStatus.DataPropertyName = "ActivityStatus"

                    dgvRecentActivity.DataSource = table

                End Using

            End Using

        Catch ex As Exception

            MessageBox.Show(
            "Unable to load recent activity: " & ex.Message,
            "Dashboard Error",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error)

        End Try

    End Sub

    Private Sub LoadDashboardStatistics()

        Try

            Using conn As MySqlConnection = Db.GetConnection()

                conn.Open()

                ' Total Students
                Dim studentQuery As String =
                    "SELECT COUNT(*) FROM students"

                Using cmd As New MySqlCommand(studentQuery, conn)
                    lblTotalStudentsValue.Text =
                        cmd.ExecuteScalar().ToString()
                End Using


                ' Total Payments
                Dim paymentQuery As String =
                    "SELECT COALESCE(SUM(amount), 0) FROM payments"

                Using cmd As New MySqlCommand(paymentQuery, conn)
                    Dim totalPayments As Decimal =
                        Convert.ToDecimal(cmd.ExecuteScalar())

                    lblTotalPaymentsValue.Text =
                        "KES " & totalPayments.ToString("N2")
                End Using


                ' Outstanding Balance
                Dim balanceQuery As String =
                    "SELECT COALESCE(SUM(fi.amount - COALESCE(p.total_paid, 0)), 0) " &
                    "FROM fee_invoices fi " &
                    "LEFT JOIN (SELECT invoice_id, SUM(amount) AS total_paid " &
                    "FROM payments GROUP BY invoice_id) p " &
                    "ON fi.invoice_id = p.invoice_id"

                Using cmd As New MySqlCommand(balanceQuery, conn)
                    Dim outstandingBalance As Decimal =
                        Convert.ToDecimal(cmd.ExecuteScalar())

                    lblOutstandingBalanceValue.Text =
                        "KES " & outstandingBalance.ToString("N2")
                End Using


                ' Total Fee Invoices
                Dim invoiceQuery As String =
                    "SELECT COUNT(*) FROM fee_invoices"

                Using cmd As New MySqlCommand(invoiceQuery, conn)
                    lblFeeInvoicesValue.Text =
                        cmd.ExecuteScalar().ToString()
                End Using

            End Using

        Catch ex As Exception

            MessageBox.Show(
                "Unable to load dashboard statistics: " & ex.Message,
                "Dashboard Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

        End Try

    End Sub


End Class