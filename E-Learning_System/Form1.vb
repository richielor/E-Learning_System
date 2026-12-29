Imports System.Data.SQLite
Public Class Form1
    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles txtusername.TextChanged

    End Sub

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnlogin.Click
        Database.Setup()
        Dim role As String = ""

        Using con As New SQLiteConnection(Database.ConnString)
            con.Open()
            Using cmd As New SQLiteCommand("SELECT Role FROM Users WHERE Username=@u AND Password=@p", con)
                cmd.Parameters.AddWithValue("@u", txtusername.Text.Trim())
                cmd.Parameters.AddWithValue("@p", txtpassword.Text)
                role = Convert.ToString(cmd.ExecuteScalar())
            End Using
        End Using

        If role = "" Then
            MessageBox.Show("Wrong username or password.")
            Return
        End If

        Database.CurrentUser = txtusername.Text.Trim()
        Me.Hide()
        If role = "Lecturer" Then
            Form2.ShowDialog()
        Else
            Form3.ShowDialog()
        End If
        txtpassword.Clear()
        Me.Show()
    End Sub

    Private Sub btnclose_Click(sender As Object, e As EventArgs) Handles btnclose.Click
        Me.Close()
    End Sub

    Private Sub CheckBox1_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox1.CheckedChanged
        If CheckBox1.Checked = True Then
            txtpassword.PasswordChar = ""

        Else txtpassword.PasswordChar = "*"

        End If
    End Sub

    Private Sub btnRegister_Click(sender As Object, e As EventArgs) 
        RegisterForm.ShowDialog()
    End Sub

    Private Sub btnCreate_Click(sender As Object, e As EventArgs) Handles btnCreate.Click
        RegisterForm.ShowDialog()
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Theme.Apply(Me)
    End Sub
End Class
