<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Instructions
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Instructions))
        Me.lblinformation = New System.Windows.Forms.Label()
        Me.lblinstruction = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'lblinformation
        '
        Me.lblinformation.AutoSize = True
        Me.lblinformation.BackColor = System.Drawing.Color.Transparent
        Me.lblinformation.Font = New System.Drawing.Font("Lucida Calligraphy", 14.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblinformation.ForeColor = System.Drawing.Color.White
        Me.lblinformation.Location = New System.Drawing.Point(75, 143)
        Me.lblinformation.Name = "lblinformation"
        Me.lblinformation.Size = New System.Drawing.Size(113, 36)
        Me.lblinformation.TabIndex = 0
        Me.lblinformation.Text = "Label1"
        '
        'lblinstruction
        '
        Me.lblinstruction.AutoSize = True
        Me.lblinstruction.BackColor = System.Drawing.Color.Transparent
        Me.lblinstruction.Font = New System.Drawing.Font("Elephant", 28.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblinstruction.ForeColor = System.Drawing.Color.White
        Me.lblinstruction.Location = New System.Drawing.Point(69, 45)
        Me.lblinstruction.Name = "lblinstruction"
        Me.lblinstruction.Size = New System.Drawing.Size(381, 72)
        Me.lblinstruction.TabIndex = 1
        Me.lblinstruction.Text = "Instructions"
        '
        'Instructions
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 18.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), System.Drawing.Image)
        Me.ClientSize = New System.Drawing.Size(815, 420)
        Me.Controls.Add(Me.lblinstruction)
        Me.Controls.Add(Me.lblinformation)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "Instructions"
        Me.Text = "Instructions"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblinformation As Label
    Friend WithEvents lblinstruction As Label
End Class
