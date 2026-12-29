Imports System.Data.SQLite

Public Class Form3
    Private Sub Form3_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Theme.Apply(Me)
        FirstMaterial.Items.Clear()
        Dim folder As String = IO.Path.Combine(Application.StartupPath, "Materials")

        If IO.Directory.Exists(folder) Then
            For Each filePath As String In IO.Directory.GetFiles(folder)
                FirstMaterial.Items.Add(IO.Path.GetFileName(filePath))
            Next
        End If
    End Sub

    Private Sub Btnopen_Click(sender As Object, e As EventArgs) Handles Btnopen.Click
        If FirstMaterial.SelectedItem Is Nothing Then
            MessageBox.Show("Select a file first.")
            Return
        End If

        Dim filePath As String = IO.Path.Combine(Application.StartupPath, "Materials", FirstMaterial.SelectedItem.ToString())
        Process.Start(filePath)
    End Sub

    Private Sub Btnlogout_Click(sender As Object, e As EventArgs) Handles Btnlogout.Click
        Me.Close()
    End Sub

    Private Sub Btnview_Click(sender As Object, e As EventArgs) Handles Btnview.Click
        Dim folder As String = IO.Path.Combine(Application.StartupPath, "Assignments")
        IO.Directory.CreateDirectory(folder)

        Dim dialog As New OpenFileDialog()
        dialog.InitialDirectory = folder

        If dialog.ShowDialog() = DialogResult.OK Then
            Process.Start(dialog.FileName)
        End If
    End Sub

    Private Sub BtnSubmit_Click(sender As Object, e As EventArgs) Handles Btnsubmit.Click
        Dim dialog As New OpenFileDialog()
        dialog.Title = "Choose your answer file"

        If dialog.ShowDialog() = DialogResult.OK Then
            Dim folder As String = IO.Path.Combine(Application.StartupPath, "Submissions")
            IO.Directory.CreateDirectory(folder)
            Dim fileName As String = Database.CurrentUser & "_" & IO.Path.GetFileName(dialog.FileName)
            IO.File.Copy(dialog.FileName, IO.Path.Combine(folder, fileName), True)

            Using con As New SQLiteConnection(Database.ConnString)
                con.Open()
                Using cmd As New SQLiteCommand("INSERT OR REPLACE INTO Submissions VALUES (@f, @u, '', '')", con)
                    cmd.Parameters.AddWithValue("@f", fileName)
                    cmd.Parameters.AddWithValue("@u", Database.CurrentUser)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Work submitted.")
        End If
    End Sub

    Private Sub Btnwatchvideo_Click(sender As Object, e As EventArgs) Handles Btnwatchvideo.Click
        Dim folder As String = IO.Path.Combine(Application.StartupPath, "Videos")
        IO.Directory.CreateDirectory(folder)

        Dim dialog As New OpenFileDialog()
        dialog.Title = "Choose a video to watch"
        dialog.InitialDirectory = folder
        dialog.Filter = "Videos|*.mp4;*.avi;*.mkv;*.wmv"

        If dialog.ShowDialog() = DialogResult.OK Then
            Process.Start(dialog.FileName)
        End If
    End Sub

    Private Sub btnQuiz_Click(sender As Object, e As EventArgs) Handles btnQuiz.Click
        Form5.ShowDialog()
    End Sub

    Private Sub btnProgress_Click(sender As Object, e As EventArgs) Handles btnProgress.Click
        Dim report As String = ""

        Using con As New SQLiteConnection(Database.ConnString)
            con.Open()
            Using cmd As New SQLiteCommand("SELECT Score, Total, DateTaken FROM Scores WHERE Username=@u ORDER BY DateTaken DESC", con)
                cmd.Parameters.AddWithValue("@u", Database.CurrentUser)
                Using reader = cmd.ExecuteReader()
                    While reader.Read()
                        report &= reader("DateTaken").ToString() & " - Score: " & reader("Score").ToString() & "/" & reader("Total").ToString() & Environment.NewLine
                    End While
                End Using
            End Using
        End Using

        If report = "" Then report = "No quiz taken yet."
        MessageBox.Show(report, "My Progress")
    End Sub

    Private Sub btnGrades_Click(sender As Object, e As EventArgs) Handles btnGrades.Click
        Dim report As String = ""
        Using con As New SQLiteConnection(Database.ConnString)
            con.Open()
            Using cmd As New SQLiteCommand("SELECT FileName, Grade, Feedback FROM Submissions WHERE Username=@u", con)
                cmd.Parameters.AddWithValue("@u", Database.CurrentUser)
                Using reader = cmd.ExecuteReader()
                    While reader.Read()
                        report &= reader("FileName").ToString() & vbCrLf & "Grade: " & reader("Grade").ToString() & vbCrLf & "Feedback: " & reader("Feedback").ToString() & vbCrLf & vbCrLf
                    End While
                End Using
            End Using
        End Using
        If report = "" Then report = "No submissions yet."
        MessageBox.Show(report, "My Grades")
    End Sub

    Private Sub btnNews_Click(sender As Object, e As EventArgs) Handles btnNews.Click
        Dim report As String = ""

        Using con As New SQLiteConnection(Database.ConnString)
            con.Open()
            Using cmd As New SQLiteCommand("SELECT Message, DatePosted FROM Announcements ORDER BY DatePosted DESC LIMIT 10", con)
                Using reader = cmd.ExecuteReader()
                    While reader.Read()
                        report &= reader("DatePosted").ToString() & vbCrLf & reader("Message").ToString() & vbCrLf & vbCrLf
                    End While
                End Using
            End Using
        End Using

        If report = "" Then report = "No announcements yet."
        MessageBox.Show(report, "Announcements")
    End Sub
End Class