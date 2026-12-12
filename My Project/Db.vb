

Imports MySql.Data.MySqlClient


Public Module Db


    Public Function GetConnection() As MySqlConnection

        Dim envPath As String =
            IO.Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory,
            "..", "..", "..", ".env")
        DotNetEnv.Env.Load(envPath)

        Dim host As String =
                Environment.GetEnvironmentVariable("DB_HOST")

        Dim port As String =
                Environment.GetEnvironmentVariable("DB_PORT")

        Dim database As String =
                Environment.GetEnvironmentVariable("DB_NAME")

        Dim username As String =
                Environment.GetEnvironmentVariable("DB_USER")

        Dim password As String =
                Environment.GetEnvironmentVariable("DB_PASS")

        If String.IsNullOrWhiteSpace(host) OrElse
               String.IsNullOrWhiteSpace(database) OrElse
               String.IsNullOrWhiteSpace(username) OrElse
               String.IsNullOrWhiteSpace(port) Then

            Throw New Exception(
                    "Database configuration is incomplete.")

        End If

        Dim connectionString As String =
                $"Server={host};Port={port};Database={database};Uid={username};Pwd={password};"

        Return New MySqlConnection(connectionString)

    End Function

End Module
