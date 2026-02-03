Imports VB = Microsoft.VisualBasic

Public Class ModBusTCP
    Dim TempControl As String
    Private Sub ModBusTCP_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Timer1.Enabled = True

    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        Timer1.Enabled = False
        If ModClient.Connected = True Then
            Lbl_B2_Status_Show.Text = "已連線"
            Lbl_B2_Status_Show.ForeColor = Color.Green
        Else
            Lbl_B2_Status_Show.Text = "未連線"
            Lbl_B2_Status_Show.ForeColor = Color.Red
        End If

        Timer1.Enabled = True
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim value(0) As Integer
        Select Case ComboBox1.SelectedText
            Case "SVON"
                value(0) = Val(2)
            Case "SVOFF"
                value(0) = Val(0)
            Case "SETUP"
                value(0) = Val(18)
            Case "ResetAlarm"
                value(0) = Val(8)
            Case "No.2"
                value(0) = Val(514)
        End Select
        If RadioButton1.Checked = True Then
            ModClient2.WriteMultipleRegisters(0, value) 'Address為16進制
        Else
            ModClient.WriteMultipleRegisters(0, value) 'Address為16進制
        End If
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim value(0) As Integer
        value(0) = Val(Convert.ToInt32(ComboBox2.SelectedText))
        If RadioButton1.Checked = True Then
            ModClient2.WriteMultipleRegisters(2, value) 'Address為16進制
        Else
            ModClient.WriteMultipleRegisters(2, value) 'Address為16進制
        End If
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Dim value(0) As Integer
        value(0) = Val(Convert.ToInt32(ComboBox3.SelectedText))
        If RadioButton1.Checked = True Then
            ModClient2.WriteMultipleRegisters(4, value) 'Address為16進制
        Else
            ModClient.WriteMultipleRegisters(4, value) 'Address為16進制
        End If
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Dim pos, value(0) As Integer
        pos = Conversion.Hex(ComboBox4.SelectedText)
        If Len(pos) < 4 Then
            pos = "0" + pos
        End If
        Dim s1, s2 As String
        s1 = VB.Left(pos, 2)
        s2 = VB.Right(pos, 2)
        value(0) = Val(Convert.ToInt32(s2 + s1, 16))
        If RadioButton1.Checked = True Then
            ModClient2.WriteMultipleRegisters(8, value) 'Address為16進制
        Else
            ModClient.WriteMultipleRegisters(8, value) 'Address為16進制
        End If
    End Sub

End Class