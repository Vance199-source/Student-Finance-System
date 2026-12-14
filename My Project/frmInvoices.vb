Imports MySql.Data.MySqlClient

Public Class frmInvoices

    Private Sub frmInvoices_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadStudentList()
        LoadInvoices()
    End Sub

    Private Sub LoadStudentList()
        Try
            Using con As MySqlConnection = GetConnection()
                Dim sql As String = "SELECT RegNo, CONCAT(RegNo, ' - ', FirstName, ' ', LastName) AS FullInfo FROM Students"
                Using da As New MySqlDataAdapter(sql, con)
                    Dim dt As New DataTable()
                    da.Fill(dt)
                    cboStudent.DataSource = dt
                    cboStudent.DisplayMember = "FullInfo"
                    cboStudent.ValueMember = "RegNo"
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        End Try
    End Sub

    Private Sub LoadInvoices()
        Try
            Using con As MySqlConnection = GetConnection()
                Dim sql As String = "SELECT i.InvoiceNo, i.RegNo, CONCAT(s.FirstName, ' ', s.LastName) AS StudentName, " &
                                    "i.Description, i.Amount, i.InvoiceDate " &
                                    "FROM Invoices i JOIN Students s ON s.RegNo = i.RegNo ORDER BY i.InvoiceNo DESC"
                Using da As New MySqlDataAdapter(sql, con)
                    Dim dt As New DataTable()
                    da.Fill(dt)
                    dgvInvoices.DataSource = dt
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        End Try
    End Sub

    Private Sub btnGenerate_Click(sender As Object, e As EventArgs) Handles btnGenerate.Click
        Dim amount As Decimal
        If cboStudent.SelectedValue Is Nothing Then
            MessageBox.Show("Select a student first.")
            Return
        End If
        If txtDescription.Text.Trim() = "" OrElse Not Decimal.TryParse(txtAmount.Text.Trim(), amount) OrElse amount <= 0 Then
            MessageBox.Show("Enter a description and a valid amount.")
            Return
        End If

        Dim sql As String = "INSERT INTO Invoices (RegNo, Description, Amount, InvoiceDate) VALUES (@reg, @desc, @amt, @date)"
        Try
            Using con As MySqlConnection = GetConnection()
                Using cmd As New MySqlCommand(sql, con)
                    cmd.Parameters.AddWithValue("@reg", cboStudent.SelectedValue.ToString())
                    cmd.Parameters.AddWithValue("@desc", txtDescription.Text.Trim())
                    cmd.Parameters.AddWithValue("@amt", amount)
                    cmd.Parameters.AddWithValue("@date", dtpDate.Value.Date)
                    con.Open()
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            MessageBox.Show("Invoice generated.")
            txtDescription.Clear()
            txtAmount.Clear()
            LoadInvoices()
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        End Try
    End Sub

    Private Sub btnViewInvoices_Click(sender As Object, e As EventArgs) Handles btnViewInvoices.Click
        LoadStudentList()
        LoadInvoices()
    End Sub

End Class