Imports System.Data.SQLite

Public Class RegisterForm
    Private Sub btnCreate_Click(sender As Object, e As EventArgs) Handles btnCreate.Click
        Dim user As String = txtNewUsername.Text.Trim()

        If user = "" Or txtNewPassword.Text = "" Then
            MessageBox.Show("Enter a username and password.")
            Return
        End If

        If txtNewPassword.Text <> txtConfirm.Text Then
            MessageBox.Show("Passwords do not match.")
            Return
        End If

        Database.Setup()

        Using con As New SQLiteConnection(Database.ConnString)
            con.Open()
            Using cmd As New SQLiteCommand("INSERT OR IGNORE INTO Users VALUES (@u, @p, 'Student')", con)
                cmd.Parameters.AddWithValue("@u", user)
                cmd.Parameters.AddWithValue("@p", txtNewPassword.Text)

                If cmd.ExecuteNonQuery() = 0 Then
                    MessageBox.Show("That username is already taken.")
                    Return
                End If
            End Using
        End Using

        MessageBox.Show("Account created. You can now log in.")
        Me.Close()
    End Sub

    Private Sub RegisterForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Theme.Apply(Me)
    End Sub

    Private Sub TextBox3_TextChanged(sender As Object, e As EventArgs) Handles txtConfirm.TextChanged

    End Sub
End Class