Imports MySql.Data.MySqlClient

Public Class Form1
    Private Sub btnTestConnection_Click(sender As Object,
                                    e As EventArgs) Handles btnTestConnection.Click

        Try

            Using con As MySqlConnection = Db.GetConnection()

                con.Open()

                MessageBox.Show(
                "Database connected successfully!",
                "Connection Status",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information)

            End Using

        Catch ex As Exception

            MessageBox.Show(
            ex.Message,
            "Database Connection Error",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error)

        End Try

    End Sub
End Class
