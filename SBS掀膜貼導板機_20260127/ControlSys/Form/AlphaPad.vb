Imports VB = Microsoft.VisualBasic

Public Class AlphaPad

    Dim WithEvents btn As New Button
    Dim Caps As Boolean
    Dim formShow As Boolean

    Private Sub AlphaPad_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Dim btn As Button = Nothing

        txtInputData.Text = ""
        InputString = ""

        If Not formShow Then btnAction()
        txtInputData.Enabled = False
    End Sub

    Public Sub btnAction()

        For Each c As Control In Me.Controls

            If TypeOf c Is Button Then
                btn = DirectCast(c, Button)
                AddHandler btn.Click, AddressOf Btn_Click
            End If
        Next

        formShow = True

    End Sub

    Private Sub Btn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn.Click

        Dim btn As Button
        Dim bufString As String = ""
        btn = CType(sender, Button)

        Select Case btn.Text
            Case "Caps"
                If Caps Then
                    btnCaps.ForeColor = Color.Black
                    Caps = False
                Else
                    btnCaps.ForeColor = Color.Red
                    Caps = True
                End If

            Case "Enter"
                InputString = txtInputData.Text
                Me.Close()

            Case "Space"
                txtInputData.Text = txtInputData.Text & " "

            Case "<- Backspace"
                If txtInputData.Text.Length > 0 Then
                    txtInputData.Text = VB.Left(txtInputData.Text, txtInputData.Text.Length - 1)
                End If
            Case "."
                bufString = btn.Text
                txtInputData.Text = txtInputData.Text & bufString
            Case Else
                If Caps Then
                    If Asc(btn.Text) > 64 And Asc(btn.Text) < 91 Then
                        bufString = LCase(btn.Text)
                    Else
                        bufString = btn.Text
                    End If
                Else
                    bufString = btn.Text
                End If

                'If Me.Text = MsgBoxText(LangIndex, 24) Then '2014/7/9
                '    txtInputData.PasswordChar = "*"
                'Else
                '    txtInputData.PasswordChar = ""
                'End If

                txtInputData.Text = txtInputData.Text & bufString

        End Select

    End Sub

End Class

