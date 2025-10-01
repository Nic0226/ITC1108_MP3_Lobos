<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class MainMenu
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(MainMenu))
        Me.lbltitle = New System.Windows.Forms.Label()
        Me.btnstart = New System.Windows.Forms.Button()
        Me.btninstruction = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'lbltitle
        '
        Me.lbltitle.AutoSize = True
        Me.lbltitle.BackColor = System.Drawing.Color.Transparent
        Me.lbltitle.Font = New System.Drawing.Font("Elephant", 28.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbltitle.ForeColor = System.Drawing.Color.White
        Me.lbltitle.Location = New System.Drawing.Point(209, 130)
        Me.lbltitle.Name = "lbltitle"
        Me.lbltitle.Size = New System.Drawing.Size(365, 72)
        Me.lbltitle.TabIndex = 0
        Me.lbltitle.Text = "Word Twist"
        '
        'btnstart
        '
        Me.btnstart.BackColor = System.Drawing.Color.White
        Me.btnstart.Font = New System.Drawing.Font("Elephant", 15.0!)
        Me.btnstart.Location = New System.Drawing.Point(322, 246)
        Me.btnstart.Name = "btnstart"
        Me.btnstart.Size = New System.Drawing.Size(126, 60)
        Me.btnstart.TabIndex = 1
        Me.btnstart.Text = "Start"
        Me.btnstart.UseVisualStyleBackColor = False
        '
        'btninstruction
        '
        Me.btninstruction.BackColor = System.Drawing.Color.White
        Me.btninstruction.Font = New System.Drawing.Font("Elephant", 15.0!)
        Me.btninstruction.Location = New System.Drawing.Point(281, 334)
        Me.btninstruction.Name = "btninstruction"
        Me.btninstruction.Size = New System.Drawing.Size(206, 65)
        Me.btninstruction.TabIndex = 2
        Me.btninstruction.Text = "Instruction"
        Me.btninstruction.UseVisualStyleBackColor = False
        '
        'MainMenu
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 18.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), System.Drawing.Image)
        Me.ClientSize = New System.Drawing.Size(800, 561)
        Me.Controls.Add(Me.btninstruction)
        Me.Controls.Add(Me.btnstart)
        Me.Controls.Add(Me.lbltitle)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "MainMenu"
        Me.Text = "Word Twist"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lbltitle As Label
    Friend WithEvents btnstart As Button
    Friend WithEvents btninstruction As Button
End Class
