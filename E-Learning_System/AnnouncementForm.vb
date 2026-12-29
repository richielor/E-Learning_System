Imports System.Data.SQLite

Public Class AnnouncementForm
    Private Sub btnPost_Click(sender As Object, e As EventArgs) Handles btnPost.Click
        If txtMessage.Text.Trim() = "" Then
            MessageBox.Show("Type an announcement first.")
            Return
        End If

        Using con As New SQLiteConnection(Database.ConnString)
            con.Open()
            Using cmd As New SQLiteCommand("INSERT INTO Announcements VALUES (@m, @d)", con)
                cmd.Parameters.AddWithValue("@m", txtMessage.Text.Trim())
                cmd.Parameters.AddWithValue("@d", Date.Now.ToString("yyyy-MM-dd HH:mm"))
                cmd.ExecuteNonQuery()
            End Using
        End Using

        MessageBox.Show("Announcement posted.")
        txtMessage.Clear()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Me.Close()
    End Sub
End Class