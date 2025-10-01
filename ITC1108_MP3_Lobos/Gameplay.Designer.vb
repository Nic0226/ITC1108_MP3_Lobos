<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class WordTwist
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(WordTwist))
        Me.btntwist = New System.Windows.Forms.Button()
        Me.rtxtletter1 = New System.Windows.Forms.RichTextBox()
        Me.rtxtletter2 = New System.Windows.Forms.RichTextBox()
        Me.rtxtletter3 = New System.Windows.Forms.RichTextBox()
        Me.rtxtletter4 = New System.Windows.Forms.RichTextBox()
        Me.txtanswer = New System.Windows.Forms.TextBox()
        Me.lblanswer1 = New System.Windows.Forms.Label()
        Me.lblanswer2 = New System.Windows.Forms.Label()
        Me.lblanswer3 = New System.Windows.Forms.Label()
        Me.lbfourletterword = New System.Windows.Forms.ListBox()
        Me.btnnext = New System.Windows.Forms.Button()
        Me.btnreset = New System.Windows.Forms.Button()
        Me.lblreminder = New System.Windows.Forms.Label()
        Me.btnmainmenu = New System.Windows.Forms.Button()
        Me.btninstruction = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'btntwist
        '
        Me.btntwist.BackColor = System.Drawing.Color.Transparent
        Me.btntwist.Location = New System.Drawing.Point(329, 160)
        Me.btntwist.Name = "btntwist"
        Me.btntwist.Size = New System.Drawing.Size(60, 60)
        Me.btntwist.TabIndex = 4
        Me.btntwist.UseVisualStyleBackColor = False
        '
        'rtxtletter1
        '
        Me.rtxtletter1.BackColor = System.Drawing.Color.White
        Me.rtxtletter1.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.rtxtletter1.Enabled = False
        Me.rtxtletter1.Font = New System.Drawing.Font("Arial Narrow", 40.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rtxtletter1.Location = New System.Drawing.Point(151, 54)
        Me.rtxtletter1.Name = "rtxtletter1"
        Me.rtxtletter1.Size = New System.Drawing.Size(100, 100)
        Me.rtxtletter1.TabIndex = 9
        Me.rtxtletter1.Text = ""
        '
        'rtxtletter2
        '
        Me.rtxtletter2.BackColor = System.Drawing.Color.White
        Me.rtxtletter2.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.rtxtletter2.Enabled = False
        Me.rtxtletter2.Font = New System.Drawing.Font("Arial Narrow", 40.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rtxtletter2.Location = New System.Drawing.Point(257, 54)
        Me.rtxtletter2.Name = "rtxtletter2"
        Me.rtxtletter2.Size = New System.Drawing.Size(100, 100)
        Me.rtxtletter2.TabIndex = 10
        Me.rtxtletter2.Text = ""
        '
        'rtxtletter3
        '
        Me.rtxtletter3.BackColor = System.Drawing.Color.White
        Me.rtxtletter3.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.rtxtletter3.Enabled = False
        Me.rtxtletter3.Font = New System.Drawing.Font("Arial Narrow", 40.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rtxtletter3.Location = New System.Drawing.Point(363, 54)
        Me.rtxtletter3.Name = "rtxtletter3"
        Me.rtxtletter3.Size = New System.Drawing.Size(100, 100)
        Me.rtxtletter3.TabIndex = 11
        Me.rtxtletter3.Text = ""
        '
        'rtxtletter4
        '
        Me.rtxtletter4.BackColor = System.Drawing.Color.White
        Me.rtxtletter4.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.rtxtletter4.Enabled = False
        Me.rtxtletter4.Font = New System.Drawing.Font("Arial Narrow", 40.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rtxtletter4.ForeColor = System.Drawing.SystemColors.WindowText
        Me.rtxtletter4.Location = New System.Drawing.Point(469, 54)
        Me.rtxtletter4.Name = "rtxtletter4"
        Me.rtxtletter4.Size = New System.Drawing.Size(100, 100)
        Me.rtxtletter4.TabIndex = 12
        Me.rtxtletter4.Text = ""
        '
        'txtanswer
        '
        Me.txtanswer.BackColor = System.Drawing.Color.White
        Me.txtanswer.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtanswer.Font = New System.Drawing.Font("Arial Narrow", 15.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtanswer.Location = New System.Drawing.Point(274, 234)
        Me.txtanswer.Name = "txtanswer"
        Me.txtanswer.Size = New System.Drawing.Size(165, 42)
        Me.txtanswer.TabIndex = 13
        Me.txtanswer.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'lblanswer1
        '
        Me.lblanswer1.AutoSize = True
        Me.lblanswer1.BackColor = System.Drawing.Color.Transparent
        Me.lblanswer1.Font = New System.Drawing.Font("Arial Narrow", 20.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblanswer1.ForeColor = System.Drawing.Color.White
        Me.lblanswer1.Location = New System.Drawing.Point(110, 328)
        Me.lblanswer1.Name = "lblanswer1"
        Me.lblanswer1.Size = New System.Drawing.Size(92, 46)
        Me.lblanswer1.TabIndex = 14
        Me.lblanswer1.Text = "_ _ _"
        '
        'lblanswer2
        '
        Me.lblanswer2.AutoSize = True
        Me.lblanswer2.BackColor = System.Drawing.Color.Transparent
        Me.lblanswer2.Font = New System.Drawing.Font("Arial Narrow", 20.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblanswer2.ForeColor = System.Drawing.Color.White
        Me.lblanswer2.Location = New System.Drawing.Point(308, 328)
        Me.lblanswer2.Name = "lblanswer2"
        Me.lblanswer2.Size = New System.Drawing.Size(92, 46)
        Me.lblanswer2.TabIndex = 15
        Me.lblanswer2.Text = "_ _ _"
        '
        'lblanswer3
        '
        Me.lblanswer3.AutoSize = True
        Me.lblanswer3.BackColor = System.Drawing.Color.Transparent
        Me.lblanswer3.Font = New System.Drawing.Font("Arial Narrow", 20.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblanswer3.ForeColor = System.Drawing.Color.White
        Me.lblanswer3.Location = New System.Drawing.Point(534, 328)
        Me.lblanswer3.Name = "lblanswer3"
        Me.lblanswer3.Size = New System.Drawing.Size(92, 46)
        Me.lblanswer3.TabIndex = 16
        Me.lblanswer3.Text = "_ _ _"
        '
        'lbfourletterword
        '
        Me.lbfourletterword.BackColor = System.Drawing.Color.White
        Me.lbfourletterword.Font = New System.Drawing.Font("Arial", 13.0!)
        Me.lbfourletterword.FormattingEnabled = True
        Me.lbfourletterword.ItemHeight = 31
        Me.lbfourletterword.Location = New System.Drawing.Point(684, 12)
        Me.lbfourletterword.Name = "lbfourletterword"
        Me.lbfourletterword.Size = New System.Drawing.Size(202, 314)
        Me.lbfourletterword.TabIndex = 17
        '
        'btnnext
        '
        Me.btnnext.BackColor = System.Drawing.Color.White
        Me.btnnext.Font = New System.Drawing.Font("Arial", 12.0!)
        Me.btnnext.Location = New System.Drawing.Point(743, 379)
        Me.btnnext.Name = "btnnext"
        Me.btnnext.Size = New System.Drawing.Size(87, 38)
        Me.btnnext.TabIndex = 21
        Me.btnnext.Text = "Next"
        Me.btnnext.UseVisualStyleBackColor = False
        '
        'btnreset
        '
        Me.btnreset.BackColor = System.Drawing.Color.White
        Me.btnreset.Font = New System.Drawing.Font("Arial", 12.0!)
        Me.btnreset.Location = New System.Drawing.Point(731, 328)
        Me.btnreset.Name = "btnreset"
        Me.btnreset.Size = New System.Drawing.Size(110, 38)
        Me.btnreset.TabIndex = 22
        Me.btnreset.Text = "Reset"
        Me.btnreset.UseVisualStyleBackColor = False
        '
        'lblreminder
        '
        Me.lblreminder.AutoSize = True
        Me.lblreminder.BackColor = System.Drawing.Color.Transparent
        Me.lblreminder.Font = New System.Drawing.Font("Arial", 12.0!)
        Me.lblreminder.ForeColor = System.Drawing.Color.White
        Me.lblreminder.Location = New System.Drawing.Point(269, 292)
        Me.lblreminder.Name = "lblreminder"
        Me.lblreminder.Size = New System.Drawing.Size(84, 27)
        Me.lblreminder.TabIndex = 24
        Me.lblreminder.Text = "Label4"
        Me.lblreminder.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'btnmainmenu
        '
        Me.btnmainmenu.BackColor = System.Drawing.Color.White
        Me.btnmainmenu.Font = New System.Drawing.Font("Elephant", 9.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnmainmenu.Location = New System.Drawing.Point(12, 12)
        Me.btnmainmenu.Name = "btnmainmenu"
        Me.btnmainmenu.Size = New System.Drawing.Size(88, 38)
        Me.btnmainmenu.TabIndex = 25
        Me.btnmainmenu.Text = "Home"
        Me.btnmainmenu.UseVisualStyleBackColor = False
        '
        'btninstruction
        '
        Me.btninstruction.BackColor = System.Drawing.Color.White
        Me.btninstruction.Font = New System.Drawing.Font("Elephant", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btninstruction.Location = New System.Drawing.Point(12, 56)
        Me.btninstruction.Name = "btninstruction"
        Me.btninstruction.Size = New System.Drawing.Size(40, 40)
        Me.btninstruction.TabIndex = 26
        Me.btninstruction.Text = "?"
        Me.btninstruction.UseVisualStyleBackColor = False
        '
        'WordTwist
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 18.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), System.Drawing.Image)
        Me.ClientSize = New System.Drawing.Size(961, 450)
        Me.Controls.Add(Me.btninstruction)
        Me.Controls.Add(Me.btnmainmenu)
        Me.Controls.Add(Me.lblreminder)
        Me.Controls.Add(Me.btnreset)
        Me.Controls.Add(Me.btnnext)
        Me.Controls.Add(Me.lbfourletterword)
        Me.Controls.Add(Me.lblanswer3)
        Me.Controls.Add(Me.lblanswer2)
        Me.Controls.Add(Me.lblanswer1)
        Me.Controls.Add(Me.txtanswer)
        Me.Controls.Add(Me.rtxtletter4)
        Me.Controls.Add(Me.rtxtletter3)
        Me.Controls.Add(Me.rtxtletter2)
        Me.Controls.Add(Me.rtxtletter1)
        Me.Controls.Add(Me.btntwist)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "WordTwist"
        Me.Text = "Word Twist"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents btntwist As Button
    Friend WithEvents rtxtletter1 As RichTextBox
    Friend WithEvents rtxtletter2 As RichTextBox
    Friend WithEvents rtxtletter3 As RichTextBox
    Friend WithEvents rtxtletter4 As RichTextBox
    Friend WithEvents txtanswer As TextBox
    Friend WithEvents lblanswer1 As Label
    Friend WithEvents lblanswer2 As Label
    Friend WithEvents lblanswer3 As Label
    Friend WithEvents lbfourletterword As ListBox
    Friend WithEvents btnnext As Button
    Friend WithEvents btnreset As Button
    Friend WithEvents lblreminder As Label
    Friend WithEvents btnmainmenu As Button
    Friend WithEvents btninstruction As Button
End Class
