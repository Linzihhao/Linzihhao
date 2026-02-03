Imports VB = Microsoft.VisualBasic

Public Class NumberPad

    Dim WithEvents btn As New Button
    Dim formShow As Boolean

    Private Sub NumberPad_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Dim btn As Button = Nothing

        txtInputData.Text = ""
        InputString = ""


        If Not formShow Then btnAction()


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
            Case "Enter"
                InputString = txtInputData.Text
                Me.Close()

            Case "<- Backspace"
                If txtInputData.Text.Length > 0 Then
                    txtInputData.Text = VB.Left(txtInputData.Text, txtInputData.Text.Length - 1)
                End If

            Case Else
                bufString = btn.Text
                txtInputData.Text = txtInputData.Text & bufString

        End Select

        If btn.Text = "Enter" Or btn.Text = "<- Backspace" Then Exit Sub

    End Sub

    Public Sub MySleep(ByVal SleepTime_ms As Integer)
        Const MaxSleep As Long = 100

        For i As Integer = 1 To SleepTime_ms \ MaxSleep
            System.Threading.Thread.Sleep(MaxSleep)
            My.Application.DoEvents()
        Next
        System.Threading.Thread.Sleep(SleepTime_ms Mod MaxSleep)
        My.Application.DoEvents()

    End Sub

End Class