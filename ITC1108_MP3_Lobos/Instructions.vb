Public Class Instructions
    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles lblinformation.Click

    End Sub

    Private Sub Form3_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lblinformation.Text = ""
        lblinformation.Text &= "Find the missing 3 letter word" & vbCrLf & "from the 4 letter word given" & vbCrLf & vbCrLf & "You have three 4 letter word" & vbCrLf & "to complete in the game"

    End Sub

    Private Sub Label2_Click(sender As Object, e As EventArgs) Handles lblinstruction.Click

    End Sub
End Class