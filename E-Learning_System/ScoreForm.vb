Imports System.Data.SQLite

Public Class ScoreForm

    Private Sub ScoreForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Theme.Apply(Me)
        Dim table As New DataTable()
        Using adapter As New SQLiteDataAdapter("SELECT Username, Score, Total, DateTaken FROM Scores ORDER BY DateTaken DESC", Database.ConnString)
            adapter.Fill(table)
        End Using
        dgvScores.DataSource = table
    End Sub

End Class