Imports System.Data.SQLite

Module Database
    Public ReadOnly ConnString As String =
        "Data Source=" & IO.Path.Combine(Application.StartupPath, "elearning.db")

    Public CurrentUser As String = ""

    Public Sub Setup()
        Using con As New SQLiteConnection(ConnString)
            con.Open()

            Dim sql As String =
                "CREATE TABLE IF NOT EXISTS Users (Username TEXT PRIMARY KEY, Password TEXT, Role TEXT);" &
                "CREATE TABLE IF NOT EXISTS Scores (Username TEXT, Score INTEGER, Total INTEGER, DateTaken TEXT);" &
                "CREATE TABLE IF NOT EXISTS Submissions (FileName TEXT PRIMARY KEY, Username TEXT, Grade TEXT, Feedback TEXT);" &
                "CREATE TABLE IF NOT EXISTS Announcements (Message TEXT, DatePosted TEXT);" &
                "INSERT OR IGNORE INTO Users VALUES ('lecturer','1234','Lecturer');" &
                "INSERT OR IGNORE INTO Users VALUES ('student','1234','Student');"

            Using cmd As New SQLiteCommand(sql, con)
                cmd.ExecuteNonQuery()
            End Using
        End Using
    End Sub
End Module
