Imports System.Data.SQLite
Imports System.Security.Cryptography

Public Class Form5
    Private questions() As String
    Private index As Integer
    Private score As Integer

    Private Sub Form5_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Theme.Apply(Me)
        Dim path As String = IO.Path.Combine(Application.StartupPath, "quiz.txt")
        If Not IO.File.Exists(path) Then
            MessageBox.Show("No quiz yet.")
            Me.Close()
            Return
        End If
        questions = IO.File.ReadAllLines(path)
        index = 0
        score = 0
        ShowQuestion()
    End Sub

    Private Sub ShowQuestion()
        Dim parts() As String = questions(index).Split("|"c)
        lblQuestion.Text = parts(0)
        rbA.Text = parts(1)
        rbB.Text = parts(2)
        rbC.Text = parts(3)
        rbA.Checked = False
        rbB.Checked = False
        rbC.Checked = False
    End Sub

    Private Sub btnNext_Click(sender As Object, e As EventArgs) Handles Btnnext.Click
        Dim answer As String = ""
        If rbA.Checked Then answer = "A"
        If rbB.Checked Then answer = "B"
        If rbC.Checked Then answer = "C"

        If answer = "" Then
            MessageBox.Show("Choose an answer.")
            Return
        End If

        If answer = questions(index).Split("|"c)(4) Then score += 1
        index += 1

        If index < questions.Length Then
            ShowQuestion()
        Else
            Dim result As String = "Score: " & score & "/" & questions.Length
            Using con As New SQLiteConnection(Database.ConnString)
                con.Open()
                Using cmd As New SQLiteCommand("INSERT INTO Scores VALUES (@u, @s, @t, @d)", con)
                    cmd.Parameters.AddWithValue("@u", Database.CurrentUser)
                    cmd.Parameters.AddWithValue("@s", score)
                    cmd.Parameters.AddWithValue("@t", questions.Length)
                    cmd.Parameters.AddWithValue("@d", Date.Now.ToString("yyyy-MM-dd HH:mm"))
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            MessageBox.Show(result)
            Me.Close()
        End If
    End Sub
End Class