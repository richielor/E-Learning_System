Imports System.Data.SQLite

Public Class GradeForm
    Private Sub GradeForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        FirstSubmissions.Items.Clear()
        Using con As New SQLiteConnection(Database.ConnString)
            con.Open()
            Using cmd As New SQLiteCommand("SELECT FileName FROM Submissions", con)
                Using reader = cmd.ExecuteReader()
                    While reader.Read()
                        FirstSubmissions.Items.Add(reader("FileName").ToString())
                    End While
                End Using
            End Using
        End Using
    End Sub

    Private Sub btnOpenWork_Click(sender As Object, e As EventArgs) Handles btnOpenWork.Click
        If FirstSubmissions.SelectedItem Is Nothing Then Return
        Process.Start(IO.Path.Combine(Application.StartupPath, "Submissions", FirstSubmissions.SelectedItem.ToString()))
    End Sub

    Private Sub btnSaveGrade_Click(sender As Object, e As EventArgs) Handles btnSaveGrade.Click
        If FirstSubmissions.SelectedItem Is Nothing Or txtGrade.Text = "" Then
            MessageBox.Show("Select a submission and enter a grade.")
            Return
        End If

        Using con As New SQLiteConnection(Database.ConnString)
            con.Open()
            Using cmd As New SQLiteCommand("UPDATE Submissions SET Grade=@g, Feedback=@fb WHERE FileName=@f", con)
                cmd.Parameters.AddWithValue("@g", txtGrade.Text)
                cmd.Parameters.AddWithValue("@fb", txtFeedback.Text)
                cmd.Parameters.AddWithValue("@f", FirstSubmissions.SelectedItem.ToString())
                cmd.ExecuteNonQuery()
            End Using
        End Using
        MessageBox.Show("Grade saved.")
        txtGrade.Clear()
        txtFeedback.Clear()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Me.Close()
    End Sub
End Class