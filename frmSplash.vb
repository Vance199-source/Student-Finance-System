Imports System.Threading.Tasks
Imports MySql.Data.MySqlClient
Imports System.Drawing.Drawing2D

Public Class frmSplash

    Private dots As Integer = 0
    Private spinnerAngle As Integer = 0

    Private Sub frmSplash_Load(sender As Object,
                               e As EventArgs) Handles MyBase.Load

        lblStatus.Text = "Initializing System"
        lblDots.Text = ""
        tmrAnimation.Start()

    End Sub

    Private Sub tmrAnimation_Tick(sender As Object,
                              e As EventArgs) Handles tmrAnimation.Tick

        dots = (dots + 1) Mod 4
        lblDots.Text = New String("."c, dots)

        spinnerAngle = (spinnerAngle + 30) Mod 360

        picSpinner.Invalidate()

    End Sub

    Private Sub picSpinner_Paint(sender As Object,
                             e As PaintEventArgs) Handles picSpinner.Paint

        Dim g As Graphics = e.Graphics

        g.SmoothingMode = SmoothingMode.AntiAlias

        Dim centerX As Single = picSpinner.Width / 2
        Dim centerY As Single = picSpinner.Height / 2

        For i As Integer = 0 To 11

            Dim angle As Double =
            (i * 30 + spinnerAngle) * Math.PI / 180

            Dim x1 As Single =
            centerX + CSng(Math.Cos(angle) * 9)

            Dim y1 As Single =
            centerY + CSng(Math.Sin(angle) * 9)

            Dim x2 As Single =
            centerX + CSng(Math.Cos(angle) * 17)

            Dim y2 As Single =
            centerY + CSng(Math.Sin(angle) * 17)

            Dim alpha As Integer = 40 + (i * 18)

            Using p As New Pen(
            Color.FromArgb(alpha, 0, 51, 102), 3)

                p.StartCap = LineCap.Round
                p.EndCap = LineCap.Round

                g.DrawLine(p, x1, y1, x2, y2)

            End Using

        Next

    End Sub

    Private Async Sub frmSplash_Shown(sender As Object,
                                      e As EventArgs) Handles Me.Shown

        Await TestDatabaseConnectionAsync()

    End Sub

    Private Async Function TestDatabaseConnectionAsync() As Task

        Try

            lblStatus.Text = "Connecting to database"

            Await Task.Delay(1000)

            Using con As MySqlConnection = Db.GetConnection()

                Await con.OpenAsync()
            End Using

            tmrAnimation.Stop()

            lblStatus.Text = "Database connected successfully!"
            lblDots.Text = ""

            Await Task.Delay(1500)

            Dim login As New frmLogin()

            AddHandler login.FormClosed,
                Sub(sender2, e2)
                    Me.Close()
                End Sub

            login.Show()
            Me.Hide()

        Catch ex As Exception

            tmrAnimation.Stop()

            MessageBox.Show(
                "Database connection failed: " & ex.Message,
                "Connection Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

            Application.Exit()

        End Try

    End Function

End Class