Public Class Form4
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If txtQuestion.Text = "" Or txtA.Text = "" Or txtB.Text = "" Or txtC.Text = "" Or cboAnswer.Text = "" Then
            MessageBox.Show("Fill in everything.")
            Return
        End If

        Dim line As String = String.Join("|", txtQuestion.Text, txtA.Text, txtB.Text, txtC.Text, cboAnswer.Text)
        IO.File.AppendAllText(IO.Path.Combine(Application.StartupPath, "quiz.txt"), line & Environment.NewLine)
        MessageBox.Show("Question saved.")

        txtQuestion.Clear()
        txtA.Clear()
        txtB.Clear()
        txtC.Clear()
        cboAnswer.SelectedIndex = -1
    End Sub

    Private Sub btnDone_Click(sender As Object, e As EventArgs) Handles btnDone.Click
        Me.Close()
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        Dim quizFile As String = IO.Path.Combine(Application.StartupPath, "quiz.txt")

        If MessageBox.Show("Delete all saved questions?", "Clear Quiz", MessageBoxButtons.YesNo) = DialogResult.Yes Then
            IO.File.Delete(quizFile)
            MessageBox.Show("Quiz cleared.")
        End If
    End Sub

    Private Sub Form4_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Theme.Apply(Me)
    End Sub
End Class