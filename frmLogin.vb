Imports MySql.Data.MySqlClient
Imports Org.BouncyCastle.Crypto.Generators
Public Class frmLogin
    Private Sub chkShowPassword_CheckedChanged(sender As Object, e As EventArgs) Handles chkShowPassword.CheckedChanged

        If chkShowPassword.Checked Then

            txtPassword.UseSystemPasswordChar = False

        Else

            txtPassword.UseSystemPasswordChar = True

        End If

    End Sub

    Private Sub frmLogin_Load(
    sender As Object,
    e As EventArgs
) Handles MyBase.Load

        txtUsername.Clear()
        txtPassword.Clear()

        chkShowPassword.Checked = False
        chkRememberMe.Checked = False

        txtPassword.UseSystemPasswordChar = True

        txtUsername.Focus()

    End Sub

    Private Async Sub btnLogin_Click(
    sender As Object,
    e As EventArgs
) Handles btnLogin.Click

        Dim username As String = txtUsername.Text.Trim()
        Dim password As String = txtPassword.Text

        If String.IsNullOrWhiteSpace(username) OrElse
           String.IsNullOrWhiteSpace(password) Then

            MessageBox.Show(
                "Please enter your username and password.",
                "Missing Information",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning)

            Return

        End If

        btnLogin.Enabled = False

        Try

            Using con As MySqlConnection = Db.GetConnection()

                Await con.OpenAsync()

                Dim query As String =
                    "SELECT password_hash, role, is_active " &
                    "FROM users WHERE username = @username LIMIT 1"

                Using cmd As New MySqlCommand(query, con)

                    cmd.Parameters.AddWithValue("@username", username)

                    Using reader = Await cmd.ExecuteReaderAsync()

                        If Not Await reader.ReadAsync() Then

                            MessageBox.Show(
                                "Invalid username or password.",
                                "Login Failed",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error)

                            Return

                        End If

                        Dim storedHash As String =
                            reader("password_hash").ToString()

                        Dim userRole As String =
                            reader("role").ToString()

                        Dim isActive As Boolean =
                            Convert.ToBoolean(reader("is_active"))

                        If Not isActive Then

                            MessageBox.Show(
                                "This account has been deactivated.",
                                "Access Denied",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning)

                            Return

                        End If

                        If Not BCrypt.Net.BCrypt.Verify(
                            password, storedHash) Then

                            MessageBox.Show(
                                "Invalid username or password.",
                                "Login Failed",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error)

                            Return

                        End If

                        reader.Close()

                        Dim dashboard As New frmDashboard()

                        Me.Hide()
                        dashboard.Show()

                    End Using

                End Using

            End Using

        Catch ex As Exception

            MessageBox.Show(
                "Login error: " & ex.Message,
                "System Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

        Finally

            btnLogin.Enabled = True

        End Try

    End Sub
End Class