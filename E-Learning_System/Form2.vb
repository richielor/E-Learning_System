Public Class Form2
    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs)

    End Sub

    Private Sub Btnlogout_Click(sender As Object, e As EventArgs) Handles Btnlogout.Click
        Me.Close()

    End Sub

    Private Sub Btnmaterial_Click(sender As Object, e As EventArgs) Handles Btnmaterial.Click
        Dim dialog As New OpenFileDialog()
        dialog.Title = "Choose a course material"
        dialog.Filter = "Documents|*.pdf;*.docx;*.pptx;*.txt|All files|*.*"

        If dialog.ShowDialog() = DialogResult.OK Then
            Dim folder As String = IO.Path.Combine(Application.StartupPath, "Materials")
            IO.Directory.CreateDirectory(folder)

            Dim fileName As String = IO.Path.GetFileName(dialog.FileName)
            Dim destination As String = IO.Path.Combine(folder, fileName)

            IO.File.Copy(dialog.FileName, destination, True)
            MessageBox.Show(fileName & " uploaded successfully.")
        End If
    End Sub

    Private Sub Btnassignment_Click(sender As Object, e As EventArgs) Handles Btnassignment.Click
        Dim dialog As New OpenFileDialog()
        dialog.Title = "Choose an assignment"

        If dialog.ShowDialog() = DialogResult.OK Then
            Dim folder As String = IO.Path.Combine(Application.StartupPath, "Assignments")
            IO.Directory.CreateDirectory(folder)
            IO.File.Copy(dialog.FileName, IO.Path.Combine(folder, IO.Path.GetFileName(dialog.FileName)), True)
            MessageBox.Show("Assignment uploaded.")
        End If
    End Sub

    Private Sub Btnviewsubmission_Click(sender As Object, e As EventArgs) Handles Btnviewsubmission.Click
        Dim folder As String = IO.Path.Combine(Application.StartupPath, "Submissions")
        IO.Directory.CreateDirectory(folder)
        Process.Start(folder)
    End Sub

    Private Sub Btnvideos_Click(sender As Object, e As EventArgs) Handles Btnvideos.Click
        Dim dialog As New OpenFileDialog()
        dialog.Title = "Choose a video"
        dialog.Filter = "Videos|*.mp4;*.avi;*.mkv;*.wmv"

        If dialog.ShowDialog() = DialogResult.OK Then
            Dim folder As String = IO.Path.Combine(Application.StartupPath, "Videos")
            IO.Directory.CreateDirectory(folder)
            IO.File.Copy(dialog.FileName, IO.Path.Combine(folder, IO.Path.GetFileName(dialog.FileName)), True)
            MessageBox.Show("Video uploaded.")
        End If
    End Sub

    Private Sub Btnquize_Click(sender As Object, e As EventArgs) Handles Btnquize.Click
        Form4.ShowDialog()
    End Sub

    Private Sub btnScores_Click(sender As Object, e As EventArgs) Handles btnScores.Click
        ScoreForm.ShowDialog()
    End Sub

    Private Sub btnGrade_Click(sender As Object, e As EventArgs) Handles btnGrade.Click
        GradeForm.ShowDialog()
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Dim dialog As New OpenFileDialog()
        dialog.Title = "Choose a file to delete"
        dialog.InitialDirectory = Application.StartupPath

        If dialog.ShowDialog() <> DialogResult.OK Then Return

        Dim parent As String = IO.Path.GetDirectoryName(dialog.FileName)
        Dim allowed As Boolean = False

        For Each name As String In {"Materials", "Videos", "Assignments"}
            If String.Equals(parent, IO.Path.Combine(Application.StartupPath, name), StringComparison.OrdinalIgnoreCase) Then allowed = True
        Next

        If Not allowed Then
            MessageBox.Show("Only files in Materials, Videos or Assignments can be deleted.")
            Return
        End If

        If MessageBox.Show("Delete " & IO.Path.GetFileName(dialog.FileName) & "?", "Confirm", MessageBoxButtons.YesNo) = DialogResult.Yes Then
            IO.File.Delete(dialog.FileName)
            MessageBox.Show("File deleted.")
        End If
    End Sub

    Private Sub btnAnnounce_Click(sender As Object, e As EventArgs) Handles btnAnnounce.Click
        AnnouncementForm.ShowDialog()
    End Sub

    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Theme.Apply(Me)
    End Sub
End Class