<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form3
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
        Me.Btnopen = New System.Windows.Forms.Button()
        Me.FirstMaterial = New System.Windows.Forms.ListBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Btnlogout = New System.Windows.Forms.Button()
        Me.Btnsubmit = New System.Windows.Forms.Button()
        Me.Btnview = New System.Windows.Forms.Button()
        Me.Btnwatchvideo = New System.Windows.Forms.Button()
        Me.btnQuiz = New System.Windows.Forms.Button()
        Me.btnProgress = New System.Windows.Forms.Button()
        Me.btnGrades = New System.Windows.Forms.Button()
        Me.btnNews = New System.Windows.Forms.Button()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'Btnopen
        '
        Me.Btnopen.Location = New System.Drawing.Point(40, 283)
        Me.Btnopen.Name = "Btnopen"
        Me.Btnopen.Size = New System.Drawing.Size(106, 30)
        Me.Btnopen.TabIndex = 0
        Me.Btnopen.Text = "OPEN"
        Me.Btnopen.UseVisualStyleBackColor = True
        '
        'FirstMaterial
        '
        Me.FirstMaterial.FormattingEnabled = True
        Me.FirstMaterial.Location = New System.Drawing.Point(74, 62)
        Me.FirstMaterial.Name = "FirstMaterial"
        Me.FirstMaterial.Size = New System.Drawing.Size(435, 212)
        Me.FirstMaterial.TabIndex = 1
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(51, 46)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(80, 13)
        Me.Label1.TabIndex = 2
        Me.Label1.Text = "Course Material"
        '
        'Btnlogout
        '
        Me.Btnlogout.Location = New System.Drawing.Point(438, 280)
        Me.Btnlogout.Name = "Btnlogout"
        Me.Btnlogout.Size = New System.Drawing.Size(100, 30)
        Me.Btnlogout.TabIndex = 0
        Me.Btnlogout.Text = "Logout"
        Me.Btnlogout.UseVisualStyleBackColor = True
        '
        'Btnsubmit
        '
        Me.Btnsubmit.Location = New System.Drawing.Point(194, 287)
        Me.Btnsubmit.Name = "Btnsubmit"
        Me.Btnsubmit.Size = New System.Drawing.Size(65, 23)
        Me.Btnsubmit.TabIndex = 3
        Me.Btnsubmit.Text = "Submit"
        Me.Btnsubmit.UseVisualStyleBackColor = True
        '
        'Btnview
        '
        Me.Btnview.Location = New System.Drawing.Point(317, 287)
        Me.Btnview.Name = "Btnview"
        Me.Btnview.Size = New System.Drawing.Size(98, 23)
        Me.Btnview.TabIndex = 3
        Me.Btnview.Text = "view Assignment"
        Me.Btnview.UseVisualStyleBackColor = True
        '
        'Btnwatchvideo
        '
        Me.Btnwatchvideo.Location = New System.Drawing.Point(527, 79)
        Me.Btnwatchvideo.Name = "Btnwatchvideo"
        Me.Btnwatchvideo.Size = New System.Drawing.Size(75, 23)
        Me.Btnwatchvideo.TabIndex = 4
        Me.Btnwatchvideo.Text = "watch video"
        Me.Btnwatchvideo.UseVisualStyleBackColor = True
        '
        'btnQuiz
        '
        Me.btnQuiz.Location = New System.Drawing.Point(527, 123)
        Me.btnQuiz.Name = "btnQuiz"
        Me.btnQuiz.Size = New System.Drawing.Size(75, 23)
        Me.btnQuiz.TabIndex = 5
        Me.btnQuiz.Text = "Take Quiz"
        Me.btnQuiz.UseVisualStyleBackColor = True
        '
        'btnProgress
        '
        Me.btnProgress.Location = New System.Drawing.Point(527, 163)
        Me.btnProgress.Name = "btnProgress"
        Me.btnProgress.Size = New System.Drawing.Size(75, 23)
        Me.btnProgress.TabIndex = 6
        Me.btnProgress.Text = "My Progress"
        Me.btnProgress.UseVisualStyleBackColor = True
        '
        'btnGrades
        '
        Me.btnGrades.Location = New System.Drawing.Point(527, 202)
        Me.btnGrades.Name = "btnGrades"
        Me.btnGrades.Size = New System.Drawing.Size(75, 23)
        Me.btnGrades.TabIndex = 7
        Me.btnGrades.Text = "My Grades"
        Me.btnGrades.UseVisualStyleBackColor = True
        '
        'btnNews
        '
        Me.btnNews.Location = New System.Drawing.Point(515, 241)
        Me.btnNews.Name = "btnNews"
        Me.btnNews.Size = New System.Drawing.Size(98, 23)
        Me.btnNews.TabIndex = 8
        Me.btnNews.Text = "Announcements"
        Me.btnNews.UseVisualStyleBackColor = True
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Segoe UI", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(171, 9)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(244, 30)
        Me.Label2.TabIndex = 9
        Me.Label2.Text = "STUDENT DASHBOARD"
        '
        'Form3
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(625, 329)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.btnNews)
        Me.Controls.Add(Me.btnGrades)
        Me.Controls.Add(Me.btnProgress)
        Me.Controls.Add(Me.btnQuiz)
        Me.Controls.Add(Me.Btnwatchvideo)
        Me.Controls.Add(Me.Btnview)
        Me.Controls.Add(Me.Btnsubmit)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.FirstMaterial)
        Me.Controls.Add(Me.Btnlogout)
        Me.Controls.Add(Me.Btnopen)
        Me.Name = "Form3"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Student"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Btnopen As Button
    Friend WithEvents FirstMaterial As ListBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Btnlogout As Button
    Friend WithEvents Btnsubmit As Button
    Friend WithEvents Btnview As Button
    Friend WithEvents Btnwatchvideo As Button
    Friend WithEvents btnQuiz As Button
    Friend WithEvents btnProgress As Button
    Friend WithEvents btnGrades As Button
    Friend WithEvents btnNews As Button
    Friend WithEvents Label2 As Label
End Class
