Module Theme
    Public Sub Apply(parent As Control)
        If TypeOf parent Is Form Then
            parent.BackColor = Color.AliceBlue
            DirectCast(parent, Form).StartPosition = FormStartPosition.CenterScreen
        End If

        For Each c As Control In parent.Controls
            If TypeOf c Is Button Then
                Dim b As Button = DirectCast(c, Button)
                b.FlatStyle = FlatStyle.Flat
                b.FlatAppearance.BorderSize = 0
                b.BackColor = Color.SteelBlue
                b.ForeColor = Color.White
                b.Cursor = Cursors.Hand
            End If
            If c.HasChildren Then Apply(c)
        Next
    End Sub
End Module
