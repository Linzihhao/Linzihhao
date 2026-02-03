Public Class ChangeTape



    Private Sub ChangeTape_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If F1TapeError = True Then
            Button3.Enabled = True
        End If
        If F2TapeError = True Then
            Button2.Enabled = True
        End If
    End Sub
    Private Sub ChangeTape_FormClosing_1(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        MainRun.Run_Step = TempStep
    End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        TabControlReflash()

    End Sub

    Private Sub TabControlReflash()
        TabControl1.SelectedIndex = TabControl1.SelectedIndex + 1
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        MainRun.Run_Step = 200
        TapeTest.Run_Step = 5

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        MainRun.Run_Step = 200
        TapeTest.Run_Step = 305
    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub


    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        MainRun.Run_Step = -99
        B3.Run_Step = -100
        D1.Run_Step = -100
        E1.Run_Step = -100
        F1.Run_Step = -100
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        MainRun.Run_Step = -99
        B2.Run_Step = -100
        D2.Run_Step = -100
        E2.Run_Step = -100
        F2.Run_Step = -100
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Me.Close()
    End Sub

    
End Class