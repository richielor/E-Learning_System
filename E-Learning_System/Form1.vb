Public Class Form1
    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles txtusername.TextChanged

    End Sub

    Private Sub btnlogin_Click(sender As Object, e As EventArgs) Handles btnlogin.Click
        If txtusername.Text = "Lecturer1" AndAlso txtpassword.Text = "lec@123" Then
            Me.Hide()
            Form2.ShowDialog()
            Me.Show()
            txtusername.Clear()
            txtusername.Focus()
            txtpassword.Clear()

        ElseIf txtusername.Text = "Student" AndAlso txtpassword.Text = "Stud@123" Then
            Form3.ShowDialog()
            Me.Hide()
            Me.Show()

            txtpassword.Clear()

        Else
            MessageBox.Show("Invalid UserName or Password")


        End If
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
End Class
