Public Class WordTwist
    Dim fourletterword(,) As String = {{"D", "U", "M", "B"}, {"C", "O", "N", "E"}, {"K", "N", "E", "W"},
                                       {"F", "A", "D", "E"}, {"K", "I", "S", "S"}, {"T", "A", "L", "L"},
                                       {"F", "I", "N", "E"}, {"B", "O", "N", "D"}, {"R", "O", "L", "E"}, {"C", "O", "O", "L"}}
    Dim fourletterwordcomplete() As String = {"Dumb", "Cone", "Knew", "Fade", "Kiss", "Tall", "Fine", "Bond", "Role", "Cool"}
    Dim Resize As New Size(30, 30)
    Dim Resizenext As New Size(20, 20)
    Dim twist As New System.Drawing.Bitmap(My.Resources.twistsymbol, Resize)
    Dim nxt As New System.Drawing.Bitmap(My.Resources.nexticon, Resizenext)
    Dim answerword(,) = {{"DUB", "BUD", "MUD"}, {"CON", "EON", "ONE"}, {"KEN", "NEW", "WEN"},
                           {"FED", "FAD", "DEF"}, {"KIS", "SIS", "SKI"}, {"ALL", "ALT", "LAT"},
                           {"FEN", "FIE", "FIN"}, {"BOD", "DON", "NOD"}, {"OLE", "ROE", "ORE"}, {"COL", "COO", "LOO"}}

    Dim rand As New Random
    Dim r As Integer = rand.Next(0, 3)
    Function randomgeneratedword()
        Dim allNumbers As New List(Of Integer)
        Dim randomNumbers As New List(Of Integer)
        Dim rand As New Random

        For i As Integer = 0 To 9 Step 1
            allNumbers.Add(i)
        Next i

        For i As Integer = 0 To 2 Step 1
            Dim selectedIndex As Integer = rand.Next(0, (allNumbers.Count))
            Dim selectedNumber As String = allNumbers(selectedIndex)
            randomNumbers.Add(selectedNumber)
            allNumbers.Remove(selectedNumber)
            ' Might as well just add the number to ListBox1 here, too
            lbfourletterword.Items.Add(fourletterwordcomplete(selectedNumber))
        Next i

    End Function
    Sub alignment()
        rtxtletter1.SelectionAlignment = HorizontalAlignment.Center
        rtxtletter2.SelectionAlignment = HorizontalAlignment.Center
        rtxtletter3.SelectionAlignment = HorizontalAlignment.Center
        rtxtletter4.SelectionAlignment = HorizontalAlignment.Center
    End Sub
    Function twister(word As Integer)
        Dim allNumbers1 As ArrayList = New ArrayList()
        Dim randomNumbers1 As ArrayList = New ArrayList()
        Dim rand1 As New Random

        For i As Integer = 0 To 3 Step 1
            allNumbers1.Add(fourletterword(word, i))
        Next i
        rtxtletter1.Text = ""
        rtxtletter2.Text = ""
        rtxtletter3.Text = ""
        rtxtletter4.Text = ""
        For i As Integer = 0 To 3 Step 1
            Dim selectedIndex1 As Integer = rand1.Next(0, (allNumbers1.Count))
            Dim selectedNumber1 As String = allNumbers1(selectedIndex1)
            randomNumbers1.Add(selectedNumber1)
            allNumbers1.Remove(selectedNumber1)

            Select Case i
                Case 0
                    rtxtletter1.Text &= selectedNumber1
                Case 1
                    rtxtletter2.Text &= selectedNumber1
                Case 2
                    rtxtletter3.Text &= selectedNumber1
                Case 3
                    rtxtletter4.Text &= selectedNumber1
            End Select
        Next i
        alignment()
    End Function
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load


        randomgeneratedword()

        btntwist.Image = twist
        lbfourletterword.SelectedIndex = 0
        lblreminder.Text = ""
        lblreminder.Text = "Press Enter for your Answer"
        btntwist.Region = New Region(New Rectangle(4, 4, btntwist.Width - 8, btntwist.Height - 8))
        alignment()
        btnnext.Enabled = False




    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btntwist.Click

        If lbfourletterword.SelectedItem = "Dumb" Then

            twister(0)

        ElseIf lbfourletterword.SelectedItem = "Cone" Then
            twister(1)
        ElseIf lbfourletterword.SelectedItem = "Knew" Then
            twister(2)
        ElseIf lbfourletterword.SelectedItem = "Fade" Then
            twister(3)
        ElseIf lbfourletterword.SelectedItem = "Kiss" Then
            twister(4)
        ElseIf lbfourletterword.SelectedItem = "Tall" Then
            twister(5)
        ElseIf lbfourletterword.SelectedItem = "Fine" Then
            twister(6)
        ElseIf lbfourletterword.SelectedItem = "Bond" Then
            twister(7)
        ElseIf lbfourletterword.SelectedItem = "Role" Then
            twister(8)
        ElseIf lbfourletterword.SelectedItem = "Cool" Then
            twister(9)
        End If



    End Sub
    Function answer(ans As Integer)
        For i = 0 To 2
            If txtanswer.Text = answerword(ans, i) Then
                Select Case i
                    Case 0
                        lblanswer1.Text = answerword(ans, 0)

                    Case 1
                        lblanswer2.Text = answerword(ans, 1)

                    Case 2
                        lblanswer3.Text = answerword(ans, 2)

                End Select
                lblreminder.Text = ""
                lblreminder.Text = "Press Enter for your Answer"

            End If

        Next
        If txtanswer.Text <> answerword(ans, 0) And txtanswer.Text <> answerword(ans, 1) And txtanswer.Text <> answerword(ans, 2) Then
            lblreminder.Text = ""
            lblreminder.Text = "Word Doesn't exist"
        End If
        If lblanswer1.Text = answerword(ans, 0) And lblanswer2.Text = answerword(ans, 1) And lblanswer3.Text = answerword(ans, 2) Then
            MessageBox.Show("You Complete One!", "Congratulation!", MessageBoxButtons.OK)


            rtxtletter1.Text = ""
            rtxtletter2.Text = ""
            rtxtletter3.Text = ""
            rtxtletter4.Text = ""
            lblanswer1.Text = "_ _ _"
            lblanswer2.Text = "_ _ _"
            lblanswer3.Text = "_ _ _"
            txtanswer.Text = ""
            lbfourletterword.Items.RemoveAt(lbfourletterword.SelectedIndex)
            btnnext.Enabled = True
            lblreminder.Text = ""
            lblreminder.Text = "Click Next to Continue"
        End If

    End Function

    Private Sub txtanswer_KeyDown(sender As Object, e As KeyEventArgs) Handles txtanswer.KeyDown
        If e.KeyCode = Keys.Enter Then
            If txtanswer.Text <> "" Then
                If IsNumeric(txtanswer.Text) Then
                    e.SuppressKeyPress = True
                    lblreminder.Text = ""
                    lblreminder.Text = "Answer should be a letter"
                Else



                    e.SuppressKeyPress = True
                    lblreminder.Text = ""
                    lblreminder.Text = "Press Enter for your Answer"
                    If lbfourletterword.SelectedItem = "Dumb" Then

                        answer(0)

                    ElseIf lbfourletterword.SelectedItem = "Cone" Then
                        answer(1)
                    ElseIf lbfourletterword.SelectedItem = "Knew" Then
                        answer(2)
                    ElseIf lbfourletterword.SelectedItem = "Fade" Then
                        answer(3)
                    ElseIf lbfourletterword.SelectedItem = "Kiss" Then
                        answer(4)
                    ElseIf lbfourletterword.SelectedItem = "Tall" Then
                        answer(5)
                    ElseIf lbfourletterword.SelectedItem = "Fine" Then
                        answer(6)
                    ElseIf lbfourletterword.SelectedItem = "Bond" Then
                        answer(7)
                    ElseIf lbfourletterword.SelectedItem = "Role" Then
                        answer(8)
                    ElseIf lbfourletterword.SelectedItem = "Cool" Then
                        answer(9)
                    End If

                End If
            Else
                e.SuppressKeyPress = True
                lblreminder.Text = ""
                lblreminder.Text = "No answer provided"
            End If
        End If


    End Sub
    Function word(w As Integer) As Integer
        For i = 0 To 3
            Select Case i
                Case 0
                    rtxtletter1.Text = ""
                    rtxtletter1.Text &= fourletterword(w, 0)
                Case 1
                    rtxtletter2.Text = ""
                    rtxtletter2.Text &= fourletterword(w, 1)
                Case 2
                    rtxtletter3.Text = ""
                    rtxtletter3.Text &= fourletterword(w, 2)
                Case 3
                    rtxtletter4.Text = ""
                    rtxtletter4.Text &= fourletterword(w, 3)
            End Select
        Next
    End Function
    Private Sub lbfourletterword_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lbfourletterword.SelectedIndexChanged


        'selectedvalue not working
        lbfourletterword.Enabled = False
        btnnext.Enabled = False

        lblreminder.Text = ""
        lblreminder.Text = "Press Enter for your Answer"
        If lbfourletterword.SelectedItem = "Dumb" Then
            word(0)
        ElseIf lbfourletterword.SelectedItem = "Cone" Then
            word(1)
        ElseIf lbfourletterword.SelectedItem = "Knew" Then
            word(2)
        ElseIf lbfourletterword.SelectedItem = "Fade" Then
            word(3)
        ElseIf lbfourletterword.SelectedItem = "Kiss" Then
            word(4)
        ElseIf lbfourletterword.SelectedItem = "Tall" Then
            word(5)
        ElseIf lbfourletterword.SelectedItem = "Fine" Then
            word(6)
        ElseIf lbfourletterword.SelectedItem = "Bond" Then
            word(7)
        ElseIf lbfourletterword.SelectedItem = "Role" Then
            word(8)
        ElseIf lbfourletterword.SelectedItem = "Cool" Then
            word(9)
        End If

        If lbfourletterword.Items.Count = 0 Then
            lblreminder.Text = ""
            lblreminder.Text = "Congratulations!"
            My.Computer.Audio.Play(My.Resources.Godzilla, AudioPlayMode.BackgroundLoop)
            MessageBox.Show("You Won!", "Congratulation!", MessageBoxButtons.OK)
            lbfourletterword.Items.Clear()
            rtxtletter1.Text = ""
            rtxtletter2.Text = ""
            rtxtletter3.Text = ""
            rtxtletter4.Text = ""
            lblanswer1.Text = "_ _ _"
            lblanswer2.Text = "_ _ _"
            lblanswer3.Text = "_ _ _"
            txtanswer.Text = ""
            lblreminder.Text = ""
            lblreminder.Text = "Choose a word in the list"
            randomgeneratedword()
            lbfourletterword.Enabled = True
            btnnext.Enabled = False
            Me.Hide()

            Dim MainMenufrm As New MainMenu
            MainMenufrm.ShowDialog()

        End If
    End Sub


    Private Sub rtxtwhatword_TextChanged(sender As Object, e As EventArgs)

    End Sub

    Private Sub btnnext_Click(sender As Object, e As EventArgs) Handles btnnext.Click
        lbfourletterword.SelectedIndex = 0
        alignment()
    End Sub

    Private Sub Button1_Click_1(sender As Object, e As EventArgs) Handles btnreset.Click
        lbfourletterword.Items.Clear()
        rtxtletter1.Text = ""
        rtxtletter2.Text = ""
        rtxtletter3.Text = ""
        rtxtletter4.Text = ""
        lblanswer1.Text = "_ _ _"
        lblanswer2.Text = "_ _ _"
        lblanswer3.Text = "_ _ _"
        txtanswer.Text = ""
        lblreminder.Text = ""
        lblreminder.Text = "Press Enter for your Answer"
        randomgeneratedword()
        lbfourletterword.SelectedIndex = 0
        alignment()
        btnnext.Enabled = False
    End Sub

    Private Sub Form1_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        Me.Hide()
        Dim MainMenufrm As New MainMenu
        MainMenufrm.ShowDialog()

    End Sub

    Private Sub btninstruction_Click(sender As Object, e As EventArgs) Handles btninstruction.Click
        Dim instructionfrm As New Instructions
        instructionfrm.ShowDialog()
    End Sub

    Private Sub btnmainmenu_Click(sender As Object, e As EventArgs) Handles btnmainmenu.Click
        Me.Hide()
        Dim MainMenufrm As New MainMenu
        MainMenufrm.ShowDialog()
    End Sub
End Class
