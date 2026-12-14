Imports MySql.Data.MySqlClient

Module DatabaseConnection
    Public Function GetConnection() As MySqlConnection
        Return New MySqlConnection("Server=localhost;Port=3306;Database=StudentDB;Uid=root;")
    End Function
End Module