Public Class Form3
    Private Sub Form3_Load(sender As Object, e As EventArgs) Handles MyBase.Load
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

    Private Sub Btnsubmit_Click(sender As Object, e As EventArgs) Handles Btnsubmit.Click
        Dim dialog As New OpenFileDialog()
        dialog.Title = "Choose your answer file"

        If dialog.ShowDialog() = DialogResult.OK Then
            Dim folder As String = IO.Path.Combine(Application.StartupPath, "Submissions")
            IO.Directory.CreateDirectory(folder)
            IO.File.Copy(dialog.FileName, IO.Path.Combine(folder, "student_" & IO.Path.GetFileName(dialog.FileName)), True)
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
        Dim progressFile As String = IO.Path.Combine(Application.StartupPath, "progress.txt")

        If IO.File.Exists(progressFile) Then
            MessageBox.Show(IO.File.ReadAllText(progressFile), "My Progress")
        Else
            MessageBox.Show("No quiz taken yet.", "My Progress")
        End If
    End Sub
End Class