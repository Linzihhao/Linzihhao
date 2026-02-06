Public Class TestRun

    Public TestRunShownState As Boolean
    Private Sub TestRun_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        NumericUpDown6.Value = ReadINI("System", "B3Offset", TempString, Filename)
        NumericUpDown5.Value = ReadINI("System", "B2Offset", TempString, Filename)
        Txt_F1_Tape_Tight.Text = ReadINI("FSetting", "F1_TapeTight", TempString, Filename)
        Txt_F1_Tape_BackRoll.Text = ReadINI("FSetting", "F1_TapeBackRoll", TempString, Filename)
        Txt_F1_Tape_Roll.Text = ReadINI("FSetting", "F1_TapeRoll", TempString, Filename)
        Txt_F1_Tape_AddLength.Text = ReadINI("FSetting", "F1_TapeAddLength", TempString, Filename)
        Txt_F1_Roll_Compare_Count.Text = ReadINI("FSetting", "F1_Roll_Compare_Count", TempString, Filename)
        Txt_F1_Tape_EndAddLength.Text = ReadINI("FSetting", "F1_TapeEndAddLength", TempString, Filename)    '2025/03/31 Elloitt
        NumericUpDown4.Value = ReadINI("System", "B3BackOffset", TempString, Filename)
        NumericUpDown3.Value = ReadINI("System", "B2BackOffset", TempString, Filename)

        F1_TapeTight = Txt_F1_Tape_Tight.Text
        F1_TapeBackRoll = Txt_F1_Tape_BackRoll.Text
        F1_TapeRoll = Txt_F1_Tape_Roll.Text
        F1_TapeAddLength = Txt_F1_Tape_AddLength.Text
        F1_TapeEndAddLength = Txt_F1_Tape_AddLength.Text   '2025/03/31 Elloitt
        '2025/03/31 Elloitt
        Txt_F2_Tape_Tight.Text = ReadINI("FSetting", "F2_TapeTight", TempString, Filename)
        Txt_F2_Tape_BackRoll.Text = ReadINI("FSetting", "F2_TapeBackRoll", TempString, Filename)
        Txt_F2_Tape_Roll.Text = ReadINI("FSetting", "F2_TapeRoll", TempString, Filename)
        Txt_F2_Tape_AddLength.Text = ReadINI("FSetting", "F2_TapeAddLength", TempString, Filename)
        Txt_F2_Roll_Compare_Count.Text = ReadINI("FSetting", "F2_Roll_Compare_Count", TempString, Filename)
        Txt_F2_Tape_EndAddLength.Text = ReadINI("FSetting", "F2_TapeEndAddLength", TempString, Filename)    '2025/03/31 Elloitt

        F2_TapeTight = Txt_F2_Tape_Tight.Text
        F2_TapeBackRoll = Txt_F2_Tape_BackRoll.Text
        F2_TapeRoll = Txt_F2_Tape_Roll.Text
        F2_TapeAddLength = Txt_F2_Tape_AddLength.Text
        F2_TapeEndAddLength = Txt_F2_Tape_EndAddLength.Text

        NumericUpDown1.Value = ReadINI("System", "B2RepeatAmount", TempString, Filename)
        NumericUpDown2.Value = ReadINI("System", "B3RepeatAmount", TempString, Filename)
        TextBox5.Text = ReadINI("System", "ShakeTime", TempString, Filename)
        NumericUpDown7.Value = ReadINI("System", "F1_Total_Roll_Count_Compare", TempString, Filename)
        NumericUpDown8.Value = ReadINI("System", "F2_Total_Roll_Count_Compare", TempString, Filename)
        TextBox1.Text = ReadINI("System", "F1_Total_Roll_Count", TempString, Filename)
        TextBox2.Text = ReadINI("System", "F2_Total_Roll_Count", TempString, Filename)
        NumericUpDown9.Value = LoadCellMaximum
        NumericUpDown10.Value = LoadCellMinimum
        NumericUpDown11.Value = LoadCellTime
        NumericUpDown12.Value = A1UpTime
        TestRunShownState = True
    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Select Case ComboBox1.SelectedItem
            Case "A1"
                A1.Can_Work = True
                A1.Prepare = True
            Case "A2"
                A2.Can_Work = True
            Case "C1"
                C1.Can_Work = True
            Case "C2"
                C2.Can_Work = True
            Case "F1"
                F1.Can_Work = True
                B3.Ready = True
                E1.Finished = True
            Case "F2"
                F2.Can_Work = True
                B2.Ready = True
                E2.Finished = True
            Case "E1"
                E1.Ready = True
            Case "E2"
                E2.Ready = True
            Case "B2"
                B2.Can_Work = True
                C2.Can_Work = True
            Case "B3"
                B3.Can_Work = True
                C1.Can_Work = True
                'E1.Can_Work = True

            Case "F"
                F1.Can_Work = True
                B3.Ready = True
                E1.Finished = True
                F2.Can_Work = True
                B2.Ready = True
                E2.Finished = True

            Case "G1"
                G1.Can_Work = True
            Case "G2"
                G2.Can_Work = True
            Case "Tape"
                MainRun.Run_Step = 200
                TapeTest.Run_Step = 305
        End Select
        Homing_Pass = True
        MainRun.Run_Step = 10
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Select Case ComboBox1.SelectedItem
            Case "A1"
                A1.Run_Step = -100
            Case "A2"
                A2.Run_Step = -100
            Case "C1"
                C1.Run_Step = -100
                D1.Run_Step = -100
                E1.Run_Step = -100
                F1.Run_Step = -100
            Case "C2"
                C2.Run_Step = -100
                D2.Run_Step = -100
                E2.Run_Step = -100
                F2.Run_Step = -100
            Case "F1"
                F1.Run_Step = -100
            Case "F2"
                F2.Run_Step = -100
            Case "E1"
                E1.Run_Step = -100
                F1.Run_Step = -100
            Case "E2"
                E2.Run_Step = -100
                F2.Run_Step = -100
            Case "B2"
                B2.Run_Step = -100
                C2.Run_Step = -100
                D2.Run_Step = -100
                E2.Run_Step = -100
                F2.Run_Step = -100
            Case "B3"
                B3.Run_Step = -100
                C1.Run_Step = -100
                D1.Run_Step = -100
                E1.Run_Step = -100
                F1.Run_Step = -100
            Case "G1"
                G1.Run_Step = -100
            Case "G2"
                G2.Run_Step = -100
        End Select
        Homing_Pass = False
        MainRun.Run_Step = 10
    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub

    Private Sub Btn_Tape_Tight_Click(sender As Object, e As EventArgs) Handles Btn_Tape_Tight.Click
        WriteINI("FSetting", "F1_TapeTight", Txt_F1_Tape_Tight.Text, Filename)
        F1_TapeTight = Txt_F1_Tape_Tight.Text
    End Sub

    Private Sub Btn_Tape_BackRoll_Click(sender As Object, e As EventArgs) Handles Btn_Tape_BackRoll.Click
        WriteINI("FSetting", "F1_TapeBackRoll", Txt_F1_Tape_BackRoll.Text, Filename)
        F1_TapeBackRoll = Txt_F1_Tape_BackRoll.Text
    End Sub

    Private Sub Btn_Tape_Roll_Click(sender As Object, e As EventArgs) Handles Btn_Tape_Roll.Click
        WriteINI("FSetting", "F1_TapeRoll", Txt_F1_Tape_Roll.Text, Filename)
        F1_TapeRoll = Txt_F1_Tape_Roll.Text
    End Sub

    Private Sub Btn_Tape_AddLength_Click(sender As Object, e As EventArgs) Handles Btn_Tape_AddLength.Click
        WriteINI("FSetting", "F1_TapeAddLength", Txt_F1_Tape_AddLength.Text, Filename)
        F1_TapeAddLength = Txt_F1_Tape_AddLength.Text
    End Sub

    Private Sub Btn_F1_Roll_Compare_Count_Click(sender As Object, e As EventArgs) Handles Btn_F1_Roll_Compare_Count.Click
        WriteINI("FSetting", "F1_Roll_Compare_Count", Txt_F1_Roll_Compare_Count.Text, Filename)
        F1_Roll_Compare_Count = Txt_F1_Roll_Compare_Count.Text
    End Sub

    Private Sub Btn_B3_PushOffset_Click(sender As Object, e As EventArgs) Handles Btn_B3_PushOffset.Click
        WriteINI("System", "B3Offset", NumericUpDown6.Value, Filename)
        B3_Offset = NumericUpDown6.Value
    End Sub

    Private Sub Btn_B2_PushOffset_Click(sender As Object, e As EventArgs) Handles Btn_B2_PushOffset.Click
        WriteINI("System", "B2Offset", NumericUpDown5.Value, Filename)
        B2_Offset = NumericUpDown5.Value
    End Sub

    Private Sub Btn_B3_BackOffset_Click(sender As Object, e As EventArgs) Handles Btn_B3_BackOffset.Click
        WriteINI("System", "B3BackOffset", NumericUpDown4.Value, Filename)
        B3_BackOffset = NumericUpDown4.Value
    End Sub

    Private Sub Btn_B2_BackOffset_Click(sender As Object, e As EventArgs) Handles Btn_B2_BackOffset.Click
        WriteINI("System", "B2BackOffset", NumericUpDown3.Value, Filename)
        B2_BackOffset = NumericUpDown3.Value
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        PDData.Clear()
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        MainRun.Run_Step = 10
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        WriteINI("System", "B2RepeatAmount", NumericUpDown1.Value, Filename)
        B2RepeatAmount = NumericUpDown1.Value
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        WriteINI("System", "B3RepeatAmount", NumericUpDown2.Value, Filename)
        B3RepeatAmount = NumericUpDown2.Value
    End Sub

    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click
        WriteINI("System", "ShakeTime", TextBox5.Text, Filename)
        ShakeTime = TextBox5.Text
    End Sub

    Private Sub Button9_Click(sender As Object, e As EventArgs) Handles Button9.Click
        WriteINI("System", "F1_Total_Roll_Count_Compare", NumericUpDown7.Value, Filename)
        F1_Total_Roll_Count_Compare = NumericUpDown7.Value
    End Sub

    Private Sub Button8_Click(sender As Object, e As EventArgs) Handles Button8.Click
        WriteINI("System", "F2_Total_Roll_Count_Compare", NumericUpDown8.Value, Filename)
        F2_Total_Roll_Count_Compare = NumericUpDown8.Value
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        Timer1.Enabled = False
        TextBox1.Text = F1_Total_Roll_Count
        TextBox2.Text = F2_Total_Roll_Count

        Timer1.Interval = 100
        Timer1.Enabled = True
    End Sub

    Private Sub Button10_Click(sender As Object, e As EventArgs) Handles Button10.Click
        WriteINI("System", "F1_Total_Roll_Count", TextBox3.Text, Filename)
        F1_Total_Roll_Count = TextBox3.Text
    End Sub

    Private Sub Button11_Click(sender As Object, e As EventArgs) Handles Button11.Click
        WriteINI("System", "F2_Total_Roll_Count", TextBox4.Text, Filename)
        F2_Total_Roll_Count = TextBox4.Text
    End Sub

    Private Sub NumericUpDown9_ValueChanged(sender As Object, e As EventArgs) Handles NumericUpDown9.ValueChanged
        LoadCellMaximum = NumericUpDown9.Value
        WriteINI("LoadCell", "Maximum", TextBox4.Text, Filename)
    End Sub

    Private Sub NumericUpDown10_ValueChanged(sender As Object, e As EventArgs) Handles NumericUpDown10.ValueChanged
        LoadCellMinimum = NumericUpDown10.Value
        WriteINI("LoadCell", "Minimum", TextBox4.Text, Filename)
    End Sub

    Private Sub NumericUpDown11_ValueChanged(sender As Object, e As EventArgs) Handles NumericUpDown11.ValueChanged
        LoadCellTime = NumericUpDown11.Value
        WriteINI("LoadCell", "Time", NumericUpDown11.Value, Filename)
    End Sub

    Private Sub Button12_Click(sender As Object, e As EventArgs) Handles Button12.Click
        A1UpTime = NumericUpDown12.Value
        WriteINI("System", "A1UpTime", NumericUpDown12.Value, Filename)
    End Sub

    Private Sub Button18_Click(sender As Object, e As EventArgs) Handles Button18.Click
        WriteINI("FSetting", "F1_TapeEndAddLength", Txt_F1_Tape_EndAddLength.Text, Filename)
        F1_TapeEndAddLength = Txt_F1_Tape_EndAddLength.Text
    End Sub

    Private Sub Btn_F2_Roll_Compare_Count_Click(sender As Object, e As EventArgs) Handles Btn_F2_Roll_Compare_Count.Click
        WriteINI("FSetting", "F2_Roll_Compare_Count", Txt_F2_Roll_Compare_Count.Text, Filename)
        F2_Roll_Compare_Count = Txt_F2_Roll_Compare_Count.Text
    End Sub

    Private Sub Button15_Click(sender As Object, e As EventArgs) Handles Button15.Click
        WriteINI("FSetting", "F2_TapeRoll", Txt_F2_Tape_Roll.Text, Filename)
        F2_TapeRoll = Txt_F2_Tape_Roll.Text
    End Sub

    Private Sub Button17_Click(sender As Object, e As EventArgs) Handles Button17.Click
        WriteINI("FSetting", "F2_TapeTight", Txt_F2_Tape_Tight.Text, Filename)
        F2_TapeTight = Txt_F2_Tape_Tight.Text
    End Sub

    Private Sub Button19_Click(sender As Object, e As EventArgs) Handles Button19.Click
        WriteINI("FSetting", "F2_TapeBackRoll", Txt_F2_Tape_BackRoll.Text, Filename)
        F2_TapeBackRoll = Txt_F2_Tape_BackRoll.Text
    End Sub

    Private Sub Button13_Click(sender As Object, e As EventArgs) Handles Button13.Click
        WriteINI("FSetting", "F2_TapeEndAddLength", Txt_F2_Tape_EndAddLength.Text, Filename)
        F2_TapeEndAddLength = Txt_F2_Tape_EndAddLength.Text
    End Sub

    Private Sub Button16_Click(sender As Object, e As EventArgs) Handles Button16.Click
        WriteINI("FSetting", "F2_TapeAddLength", Txt_F2_Tape_AddLength.Text, Filename)
        F2_TapeAddLength = Txt_F2_Tape_AddLength.Text
    End Sub
End Class