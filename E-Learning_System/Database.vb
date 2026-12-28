Imports System.Data.SQLite

Module Database
    Public ReadOnly ConnString As String =
        "Data Source=" & IO.Path.Combine(Application.StartupPath, "elearning.db")

    Public Sub Setup()
        Using con As New SQLiteConnection(ConnString)
            con.Open()
            Dim sql As String =
                "CREATE TABLE IF NOT EXISTS Users (Username TEXT PRIMARY KEY, Password TEXT, Role TEXT);" &
                "INSERT OR IGNORE INTO Users VALUES ('lecturer','lec@123','Lecturer');" &
                "INSERT OR IGNORE INTO Users VALUES ('student','stud@123','Student');"
            Using cmd As New SQLiteCommand(sql, con)
                cmd.ExecuteNonQuery()
            End Using
        End Using
    End Sub
End Module
