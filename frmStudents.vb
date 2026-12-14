Imports MySql.Data.MySqlClient

Public Class frmStudents

    Private Sub frmStudents_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadStudents()
    End Sub

    Private Sub LoadStudents()
        Try
            Using con As MySqlConnection = GetConnection()
                Using da As New MySqlDataAdapter("SELECT * FROM Students", con)
                    Dim dt As New DataTable()
                    da.Fill(dt)
                    dgvStudents.DataSource = dt
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        End Try
    End Sub

    Private Sub ClearFields()
        txtRegNo.Clear() : txtFirstName.Clear() : txtLastName.Clear()
        txtGender.Clear() : txtCourse.Clear() : txtAcademicYear.Clear()
        txtPhone.Clear() : txtEmail.Clear()
        txtRegNo.ReadOnly = False
    End Sub

    Private Sub AddParams(cmd As MySqlCommand)
        cmd.Parameters.AddWithValue("@reg", txtRegNo.Text.Trim())
        cmd.Parameters.AddWithValue("@fn", txtFirstName.Text.Trim())
        cmd.Parameters.AddWithValue("@ln", txtLastName.Text.Trim())
        cmd.Parameters.AddWithValue("@gender", txtGender.Text.Trim())
        cmd.Parameters.AddWithValue("@course", txtCourse.Text.Trim())
        cmd.Parameters.AddWithValue("@year", txtAcademicYear.Text.Trim())
        cmd.Parameters.AddWithValue("@phone", txtPhone.Text.Trim())
        cmd.Parameters.AddWithValue("@email", txtEmail.Text.Trim())
    End Sub

    Private Sub btnView_Click(sender As Object, e As EventArgs) Handles btnView.Click
        LoadStudents()
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If txtRegNo.Text.Trim() = "" OrElse txtFirstName.Text.Trim() = "" Then
            MessageBox.Show("Registration number and first name are required.")
            Return
        End If
        Dim sql As String = "INSERT INTO Students (RegNo, FirstName, LastName, Gender, Course, AcademicYear, Phone, Email) " &
                            "VALUES (@reg, @fn, @ln, @gender, @course, @year, @phone, @email)"
        Try
            Using con As MySqlConnection = GetConnection()
                Using cmd As New MySqlCommand(sql, con)
                    AddParams(cmd)
                    con.Open()
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            MessageBox.Show("Student saved.")
            ClearFields()
            LoadStudents()
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        End Try
    End Sub

    Private Sub dgvStudents_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvStudents.CellClick
        If e.RowIndex < 0 Then Return
        Dim r As DataGridViewRow = dgvStudents.Rows(e.RowIndex)
        txtRegNo.Text = r.Cells("RegNo").Value.ToString()
        txtFirstName.Text = r.Cells("FirstName").Value.ToString()
        txtLastName.Text = r.Cells("LastName").Value.ToString()
        txtGender.Text = r.Cells("Gender").Value.ToString()
        txtCourse.Text = r.Cells("Course").Value.ToString()
        txtAcademicYear.Text = r.Cells("AcademicYear").Value.ToString()
        txtPhone.Text = r.Cells("Phone").Value.ToString()
        txtEmail.Text = r.Cells("Email").Value.ToString()
        txtRegNo.ReadOnly = True
    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Dim sql As String = "UPDATE Students SET FirstName=@fn, LastName=@ln, Gender=@gender, " &
                            "Course=@course, AcademicYear=@year, Phone=@phone, Email=@email WHERE RegNo=@reg"
        Try
            Using con As MySqlConnection = GetConnection()
                Using cmd As New MySqlCommand(sql, con)
                    AddParams(cmd)
                    con.Open()
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            MessageBox.Show("Student updated.")
            ClearFields()
            LoadStudents()
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        End Try
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If txtRegNo.Text.Trim() = "" Then
            MessageBox.Show("Click a student in the grid first.")
            Return
        End If
        If MessageBox.Show("Delete this student?", "Confirm", MessageBoxButtons.YesNo) = DialogResult.No Then Return
        Try
            Using con As MySqlConnection = GetConnection()
                Using cmd As New MySqlCommand("DELETE FROM Students WHERE RegNo=@reg", con)
                    cmd.Parameters.AddWithValue("@reg", txtRegNo.Text.Trim())
                    con.Open()
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            MessageBox.Show("Student deleted.")
            ClearFields()
            LoadStudents()
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        End Try
    End Sub
    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        Try
            Using con As MySqlConnection = GetConnection()
                Dim sql As String = "SELECT * FROM Students WHERE RegNo LIKE @s OR FirstName LIKE @s OR LastName LIKE @s"
                Using da As New MySqlDataAdapter(sql, con)
                    da.SelectCommand.Parameters.AddWithValue("@s", "%" & txtSearch.Text.Trim() & "%")
                    Dim dt As New DataTable()
                    da.Fill(dt)
                    dgvStudents.DataSource = dt
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        End Try
    End Sub

    Private Sub btnInvoices_Click(sender As Object, e As EventArgs) Handles btnInvoices.Click
        frmInvoices.Show()

    End Sub
End Class