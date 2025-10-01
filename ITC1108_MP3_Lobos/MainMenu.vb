Public Class MainMenu
    Private Sub btnstart_Click(sender As Object, e As EventArgs) Handles btnstart.Click
        Me.Hide()
        Dim gameplayfrm As New WordTwist
        gameplayfrm.ShowDialog()

    End Sub

    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        My.Computer.Audio.Play(My.Resources.InvestigationsKevin, AudioPlayMode.BackgroundLoop)
    End Sub

    Private Sub Form2_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed

    End Sub

    Private Sub Form2_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If MessageBox.Show(" Are you sure you want to quit", "Are you sure?", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Information) <> DialogResult.Yes Then
            e.Cancel = True
        Else
            Application.ExitThread()

        End If
    End Sub

    Private Sub btninstruction_Click(sender As Object, e As EventArgs) Handles btninstruction.Click

        Dim instructionfrm As New Instructions
        instructionfrm.ShowDialog()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs)

    End Sub
End Class