<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form2
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.Btnmaterial = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Btnassignment = New System.Windows.Forms.Button()
        Me.Btnquize = New System.Windows.Forms.Button()
        Me.Btnvideos = New System.Windows.Forms.Button()
        Me.Btnlogout = New System.Windows.Forms.Button()
        Me.Btnviewsubmission = New System.Windows.Forms.Button()
        Me.btnScores = New System.Windows.Forms.Button()
        Me.btnGrade = New System.Windows.Forms.Button()
        Me.btnDelete = New System.Windows.Forms.Button()
        Me.btnAnnounce = New System.Windows.Forms.Button()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'Btnmaterial
        '
        Me.Btnmaterial.Location = New System.Drawing.Point(142, 63)
        Me.Btnmaterial.Name = "Btnmaterial"
        Me.Btnmaterial.Size = New System.Drawing.Size(154, 67)
        Me.Btnmaterial.TabIndex = 1
        Me.Btnmaterial.Text = "upload material"
        Me.Btnmaterial.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(295, 47)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(125, 13)
        Me.Label1.TabIndex = 2
        Me.Label1.Text = "Wlecome Back, Lecturer"
        '
        'Btnassignment
        '
        Me.Btnassignment.Location = New System.Drawing.Point(405, 63)
        Me.Btnassignment.Name = "Btnassignment"
        Me.Btnassignment.Size = New System.Drawing.Size(152, 67)
        Me.Btnassignment.TabIndex = 1
        Me.Btnassignment.Text = "Assignments"
        Me.Btnassignment.UseVisualStyleBackColor = True
        '
        'Btnquize
        '
        Me.Btnquize.Location = New System.Drawing.Point(405, 182)
        Me.Btnquize.Name = "Btnquize"
        Me.Btnquize.Size = New System.Drawing.Size(152, 68)
        Me.Btnquize.TabIndex = 1
        Me.Btnquize.Text = "Quizzes"
        Me.Btnquize.UseVisualStyleBackColor = True
        '
        'Btnvideos
        '
        Me.Btnvideos.Location = New System.Drawing.Point(142, 182)
        Me.Btnvideos.Name = "Btnvideos"
        Me.Btnvideos.Size = New System.Drawing.Size(154, 68)
        Me.Btnvideos.TabIndex = 1
        Me.Btnvideos.Text = "videos"
        Me.Btnvideos.UseVisualStyleBackColor = True
        '
        'Btnlogout
        '
        Me.Btnlogout.Location = New System.Drawing.Point(557, 294)
        Me.Btnlogout.Name = "Btnlogout"
        Me.Btnlogout.Size = New System.Drawing.Size(75, 25)
        Me.Btnlogout.TabIndex = 1
        Me.Btnlogout.Text = "logout"
        Me.Btnlogout.UseVisualStyleBackColor = True
        '
        'Btnviewsubmission
        '
        Me.Btnviewsubmission.Location = New System.Drawing.Point(185, 293)
        Me.Btnviewsubmission.Name = "Btnviewsubmission"
        Me.Btnviewsubmission.Size = New System.Drawing.Size(96, 23)
        Me.Btnviewsubmission.TabIndex = 3
        Me.Btnviewsubmission.Text = "view Submission"
        Me.Btnviewsubmission.UseVisualStyleBackColor = True
        '
        'btnScores
        '
        Me.btnScores.Location = New System.Drawing.Point(286, 306)
        Me.btnScores.Name = "btnScores"
        Me.btnScores.Size = New System.Drawing.Size(75, 23)
        Me.btnScores.TabIndex = 4
        Me.btnScores.Text = "View Scores"
        Me.btnScores.UseVisualStyleBackColor = True
        '
        'btnGrade
        '
        Me.btnGrade.Location = New System.Drawing.Point(367, 293)
        Me.btnGrade.Name = "btnGrade"
        Me.btnGrade.Size = New System.Drawing.Size(75, 23)
        Me.btnGrade.TabIndex = 5
        Me.btnGrade.Text = "Grade Work"
        Me.btnGrade.UseVisualStyleBackColor = True
        '
        'btnDelete
        '
        Me.btnDelete.Location = New System.Drawing.Point(446, 273)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(75, 23)
        Me.btnDelete.TabIndex = 6
        Me.btnDelete.Text = "Delete Files"
        Me.btnDelete.UseVisualStyleBackColor = True
        '
        'btnAnnounce
        '
        Me.btnAnnounce.Location = New System.Drawing.Point(95, 273)
        Me.btnAnnounce.Name = "btnAnnounce"
        Me.btnAnnounce.Size = New System.Drawing.Size(91, 20)
        Me.btnAnnounce.TabIndex = 7
        Me.btnAnnounce.Text = "Announcement"
        Me.btnAnnounce.UseVisualStyleBackColor = True
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Segoe UI", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(219, 9)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(251, 30)
        Me.Label2.TabIndex = 8
        Me.Label2.Text = "LECTURER DASHBOARD"
        '
        'Form2
        '
        Me.AcceptButton = Me.Btnlogout
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(644, 331)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.btnAnnounce)
        Me.Controls.Add(Me.btnDelete)
        Me.Controls.Add(Me.btnGrade)
        Me.Controls.Add(Me.btnScores)
        Me.Controls.Add(Me.Btnviewsubmission)
        Me.Controls.Add(Me.Btnlogout)
        Me.Controls.Add(Me.Btnvideos)
        Me.Controls.Add(Me.Btnquize)
        Me.Controls.Add(Me.Btnassignment)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.Btnmaterial)
        Me.Name = "Form2"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "lecturer"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Btnmaterial As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents Btnassignment As Button
    Friend WithEvents Btnquize As Button
    Friend WithEvents Btnvideos As Button
    Friend WithEvents Btnlogout As Button
    Friend WithEvents Btnviewsubmission As Button
    Friend WithEvents btnScores As Button
    Friend WithEvents btnGrade As Button
    Friend WithEvents btnDelete As Button
    Friend WithEvents btnAnnounce As Button
    Friend WithEvents Label2 As Label
End Class
