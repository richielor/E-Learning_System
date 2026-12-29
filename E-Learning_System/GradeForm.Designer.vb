<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class GradeForm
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
        Me.txtGrade = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.btnOpenWork = New System.Windows.Forms.Button()
        Me.txtFeedback = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.btnSaveGrade = New System.Windows.Forms.Button()
        Me.FirstSubmissions = New System.Windows.Forms.ListBox()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'txtGrade
        '
        Me.txtGrade.Location = New System.Drawing.Point(74, 13)
        Me.txtGrade.Name = "txtGrade"
        Me.txtGrade.Size = New System.Drawing.Size(100, 20)
        Me.txtGrade.TabIndex = 0
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(29, 16)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(39, 13)
        Me.Label1.TabIndex = 2
        Me.Label1.Text = "Grade:"
        '
        'btnOpenWork
        '
        Me.btnOpenWork.Location = New System.Drawing.Point(195, 56)
        Me.btnOpenWork.Name = "btnOpenWork"
        Me.btnOpenWork.Size = New System.Drawing.Size(75, 23)
        Me.btnOpenWork.TabIndex = 3
        Me.btnOpenWork.Text = "Open"
        Me.btnOpenWork.UseVisualStyleBackColor = True
        '
        'txtFeedback
        '
        Me.txtFeedback.Location = New System.Drawing.Point(74, 54)
        Me.txtFeedback.Name = "txtFeedback"
        Me.txtFeedback.Size = New System.Drawing.Size(100, 20)
        Me.txtFeedback.TabIndex = 0
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(12, 61)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(58, 13)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "Feedback:"
        '
        'btnSaveGrade
        '
        Me.btnSaveGrade.Location = New System.Drawing.Point(195, 16)
        Me.btnSaveGrade.Name = "btnSaveGrade"
        Me.btnSaveGrade.Size = New System.Drawing.Size(75, 23)
        Me.btnSaveGrade.TabIndex = 3
        Me.btnSaveGrade.Text = "Save Grade"
        Me.btnSaveGrade.UseVisualStyleBackColor = True
        '
        'FirstSubmissions
        '
        Me.FirstSubmissions.FormattingEnabled = True
        Me.FirstSubmissions.Location = New System.Drawing.Point(54, 94)
        Me.FirstSubmissions.Name = "FirstSubmissions"
        Me.FirstSubmissions.Size = New System.Drawing.Size(120, 95)
        Me.FirstSubmissions.TabIndex = 4
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(195, 94)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(75, 23)
        Me.Button1.TabIndex = 5
        Me.Button1.Text = "Done"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'GradeForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(544, 265)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.FirstSubmissions)
        Me.Controls.Add(Me.btnSaveGrade)
        Me.Controls.Add(Me.btnOpenWork)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.txtFeedback)
        Me.Controls.Add(Me.txtGrade)
        Me.Name = "GradeForm"
        Me.Text = "GradeForm"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents txtGrade As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents btnOpenWork As Button
    Friend WithEvents txtFeedback As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents btnSaveGrade As Button
    Friend WithEvents FirstSubmissions As ListBox
    Friend WithEvents Button1 As Button
End Class
