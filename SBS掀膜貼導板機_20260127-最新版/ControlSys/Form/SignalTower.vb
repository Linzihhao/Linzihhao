Public Class SignalTower
    Private SetCards As Integer = 1     '2021/04/27 Rex
#Region "頁面功能區"
    Private Sub SignalTower_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'Init
        InitControls()

        'Load
        LoadTowerLightParams()

        'Add to Control
        AddControls()

        SetCards = 1                    '2021/04/27 Rex

        FuncFlag.SigTowerForm = True    '2021/04/27 Rex
    End Sub
    Private Sub BtnExit_Click(sender As Object, e As EventArgs) Handles BtnExit.Click
        Scantimer1.Enabled = False
        FuncFlag.SigTowerForm = False    '2022/11/08
        Me.Close()

    End Sub
    Private Sub Cbo_IdleColor_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Cbo_IdleColor.SelectedIndexChanged, Cbo_RunColor.SelectedIndexChanged,
                                                                                             Cbo_AlarmFColor.SelectedIndexChanged, Cbo_StopColor.SelectedIndexChanged,
                                                                                             Cbo_EmergencyStopColor.SelectedIndexChanged, Cbo_AutoStopColor.SelectedIndexChanged
        Dim ComboCtrl As ComboBox = CType(sender, ComboBox)
        Dim index As Integer = ComboCtrl.TabIndex - 10
        For i As Integer = 0 To TowerLightSign.Length - 1          '2020/11/16 Rex
            If Not TowerLightSign(i).Status Is Nothing Then TowerLightSign(i).Status(index).Color = ComboCtrl.SelectedIndex
        Next
    End Sub

    Private Sub Cbo_IdleDisp_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Cbo_IdleDisp.SelectedIndexChanged, Cbo_RunDisp.SelectedIndexChanged,
                                                                                            Cbo_AlarmFDisp.SelectedIndexChanged, Cbo_StopDisp.SelectedIndexChanged,
                                                                                            Cbo_EmergencyStopDisp.SelectedIndexChanged, Cbo_AutoStopDisp.SelectedIndexChanged
        Dim ComboCtrl As ComboBox = CType(sender, ComboBox)
        Dim index As Integer = ComboCtrl.TabIndex - 16
        For i As Integer = 0 To TowerLightSign.Length - 1          '2020/11/16 Rex
            If Not TowerLightSign(i).Status Is Nothing Then TowerLightSign(i).Status(index).Disp = ComboCtrl.SelectedIndex
        Next
    End Sub

    Private Sub Cbo_IdleBuzzer_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Cbo_IdleBuzzer.SelectedIndexChanged, Cbo_RunBuzzer.SelectedIndexChanged,
                                                                                              Cbo_AlarmFBuzzer.SelectedIndexChanged, Cbo_StopBuzzer.SelectedIndexChanged,
                                                                                              Cbo_EmergencyStopBuzzer.SelectedIndexChanged, Cbo_AutoStopBuzzer.SelectedIndexChanged
        Dim ComboCtrl As ComboBox = CType(sender, ComboBox)
        Dim index As Integer = ComboCtrl.TabIndex - 22
        For i As Integer = 0 To TowerLightSign.Length - 1          '2020/11/16 Rex
            If Not TowerLightSign(i).Status Is Nothing Then TowerLightSign(i).Status(index).Buzzer = ComboCtrl.SelectedIndex
        Next
    End Sub

    Private Sub NumIdleInterval_ValueChanged(sender As Object, e As EventArgs) Handles NumIdleInterval.ValueChanged, NumAlarmFInterval.ValueChanged,
                                                                                       NumStopInterval.ValueChanged, NumRunInterval.ValueChanged,
                                                                                       NumEmergencyStopInterval.ValueChanged, NumAutoStopInterval.ValueChanged
        Dim NumCtrl As NumericUpDown = CType(sender, NumericUpDown)
        Dim index As Integer = NumCtrl.TabIndex - 28
        For i As Integer = 0 To TowerLightSign.Length - 1          '2020/11/16 Rex
            If Not TowerLightSign(i).Status Is Nothing Then TowerLightSign(i).Status(index).Interval = NumCtrl.Value
            T(100).Count = 0
        Next
    End Sub

    Private Sub BtnIdleTest_Click(sender As Object, e As EventArgs) Handles BtnIdleTest.Click, BtnRunTest.Click, BtnAlarmFrontTest.Click, BtnStopTest.Click, BtnEmergencyStopTest.Click, BtnAutoStopTest.Click
        Dim ButCtrl As Button = CType(sender, Button)
        Dim index As Integer = ButCtrl.TabIndex - 1

        If ButCtrl.Text = "Test" Then
            ButCtrl.Text = "Test Off"
            For i As Integer = 0 To SetCards - 1        '2021/04/27 Rex
                TowerRunState(i) = index
            Next i
            T(100).Count = 0
            Scantimer1.Enabled = True
        Else
            ButCtrl.Text = "Test"
            Scantimer1.Enabled = False
            DMCard(NodeType.IOIdx).D_OUT.Status_B(6) = False
        End If
    End Sub

    Private Sub BtnSet_Click(sender As Object, e As EventArgs) Handles BtnSet.Click
        SaveParams()
    End Sub


    Private Sub Scantimer1_Elapsed(sender As Object, e As Timers.ElapsedEventArgs) Handles Scantimer1.Elapsed
        Dim CardNum, i As Integer

        For CardNum = 0 To SetCards - 1                 '2021/04/27 Rex
            T(600 + CardNum).SOT = True                 '2020/11/17 Rex

            'For i = 0 To TowerLightSign.Length - 1          '2020/11/16 Rex
            If TowerLightSign(0).Status(TowerRunState(CardNum)).Disp = TLightParam.DispWay.NormalOn Then
                IconColorDisp()
                TowerLightSign(i).FlashOut(CardNum, i, True)
                Exit For     '2020/09/21 Rex
            End If

            T(600 + CardNum).Interval = TowerLightSign(0).Status(TowerRunState(CardNum)).Interval * 10     '2021/01/04 Rex

            If T(600 + CardNum).Count >= T(600 + CardNum).Interval Then
                T(600 + CardNum).Count = 0
                T(600 + CardNum).EOT = Not T(600 + CardNum).EOT

                If T(600 + CardNum).EOT = False Then
                    IconColorOFF()
                    '  For i = 0 To TowerLightSign.Length - 1          '2021/01/04 Rex
                    TowerLightSign(i).FlashOut(CardNum, i, False)
                    
                    '  Next
                Else
                    IconColorDisp()
                    ' For i = 0 To TowerLightSign.Length - 1          '2021/01/04 Rex
                    TowerLightSign(i).FlashOut(CardNum, i, True)
                    ' Next
                End If
            End If
            'If TowerLightSign(0).Status(TowerRunState(CardNum)).Buzzer = TLightParam.BeepStatus.BeepON And Check.Beep = 1 Then      '2021/01/04 Rex
            '    DMCard(NodeType.IOIdx).D_OUT.Status_B(6) = True    'Beep Output
            'Else
            '    DMCard(NodeType.IOIdx).D_OUT.Status_B(6) = False    'Beep Output
            'End If
            'Next
        Next

    End Sub
#End Region
#Region "函數功能區"
    Private Sub InitControls()
        Dim i As Integer

        For i = 0 To TLightParam.LightColor.Total - 1
            Dim s As TLightParam.LightColor = i
            Cbo_IdleColor.Items.Add(s)
            Cbo_RunColor.Items.Add(s)
            Cbo_StopColor.Items.Add(s)                  '2020/10/15 Rex
            Cbo_AlarmFColor.Items.Add(s)                '2020/10/19 Rex
            Cbo_EmergencyStopColor.Items.Add(s)         '2023/01/03 Elliott
            Cbo_AutoStopColor.Items.Add(s)              '2023/01/03 Elliott
        Next
        Cbo_IdleColor.SelectedIndex = 0
        Cbo_RunColor.SelectedIndex = 1
        Cbo_StopColor.SelectedIndex = 2                 '2020/10/15 Rex
        Cbo_AlarmFColor.SelectedIndex = 2               '2020/10/19 Rex
        Cbo_EmergencyStopColor.SelectedIndex = 2         '2023/01/03 Elliott
        Cbo_AutoStopColor.SelectedIndex = 2             '2023/01/03 Elliott

        For i = 0 To TLightParam.DispWay.Total - 1
            Dim s As TLightParam.DispWay = i
            Cbo_IdleDisp.Items.Add(s)
            Cbo_RunDisp.Items.Add(s)
            Cbo_StopDisp.Items.Add(s)                   '2020/10/15 Rex
            Cbo_AlarmFDisp.Items.Add(s)                 '2020/10/19 Rex
            Cbo_EmergencyStopDisp.Items.Add(s)         '2023/01/03 Elliott
            Cbo_AutoStopDisp.Items.Add(s)              '2023/01/03 Elliott
        Next
        Cbo_IdleDisp.SelectedIndex = 1
        Cbo_RunDisp.SelectedIndex = 0
        Cbo_StopDisp.SelectedIndex = 1                  '2020/10/15 Rex
        Cbo_AlarmFDisp.SelectedIndex = 1                '2020/10/19 Rex
        Cbo_EmergencyStopDisp.SelectedIndex = 1      '2023/01/03 Elliott
        Cbo_AutoStopDisp.SelectedIndex = 1            '2023/01/03 Elliott

        For i = 0 To TLightParam.BeepStatus.Total - 1
            Dim s As TLightParam.BeepStatus = i
            Cbo_IdleBuzzer.Items.Add(s)
            Cbo_RunBuzzer.Items.Add(s)
            Cbo_StopBuzzer.Items.Add(s)                 '2020/10/15 Rex
            Cbo_AlarmFBuzzer.Items.Add(s)               '2020/10/19 Rex
            Cbo_EmergencyStopBuzzer.Items.Add(s)         '2023/01/03 Elliott
            Cbo_AutoStopBuzzer.Items.Add(s)              '2023/01/03 Elliott
        Next
        Cbo_IdleBuzzer.SelectedIndex = 0
        Cbo_RunBuzzer.SelectedIndex = 0
        Cbo_StopBuzzer.SelectedIndex = 0                '2020/10/15 Rex
        Cbo_AlarmFBuzzer.SelectedIndex = 0              '2020/10/19 Rex
        Cbo_EmergencyStopBuzzer.SelectedIndex = 0        '2023/01/03 Elliott
        Cbo_AutoStopBuzzer.SelectedIndex = 0               '2023/01/03 Elliott
    End Sub

    Private Sub AddControls()
        'Show IdleLight Params
        Cbo_IdleColor.SelectedIndex = TowerLightSign(0).Status(SysStatus.Idle).Color
        Cbo_IdleDisp.SelectedIndex = TowerLightSign(0).Status(SysStatus.Idle).Disp
        Cbo_IdleBuzzer.SelectedIndex = TowerLightSign(0).Status(SysStatus.Idle).Buzzer
        NumIdleInterval.Value = TowerLightSign(0).Status(SysStatus.Idle).Interval
        'Show RunLight Params
        Cbo_RunColor.SelectedIndex = TowerLightSign(0).Status(SysStatus.Run).Color
        Cbo_RunDisp.SelectedIndex = TowerLightSign(0).Status(SysStatus.Run).Disp
        Cbo_RunBuzzer.SelectedIndex = TowerLightSign(0).Status(SysStatus.Run).Buzzer
        NumRunInterval.Value = TowerLightSign(0).Status(SysStatus.Run).Interval
        'Show StopLight Params  '2020/10/15 Rex
        Cbo_StopColor.SelectedIndex = TowerLightSign(0).Status(SysStatus.Stoped).Color
        Cbo_StopDisp.SelectedIndex = TowerLightSign(0).Status(SysStatus.Stoped).Disp
        Cbo_StopBuzzer.SelectedIndex = TowerLightSign(0).Status(SysStatus.Stoped).Buzzer
        NumStopInterval.Value = TowerLightSign(0).Status(SysStatus.Stoped).Interval
        'Show AlarmFrontLight Params
        Cbo_AlarmFColor.SelectedIndex = TowerLightSign(0).Status(SysStatus.Alarm).Color        '2020/10/19 Rex
        Cbo_AlarmFDisp.SelectedIndex = TowerLightSign(0).Status(SysStatus.Alarm).Disp          '2020/10/19 Rex
        Cbo_AlarmFBuzzer.SelectedIndex = TowerLightSign(0).Status(SysStatus.Alarm).Buzzer      '2020/10/19 Rex
        NumAlarmFInterval.Value = TowerLightSign(0).Status(SysStatus.Alarm).Interval           '2020/10/19 Rex
    End Sub

    Private Sub IconColorOFF()
        Select Case TowerRunState(0)                             '2020/11/16 Rex
            Case SysStatus.Idle
                Lab_Idle.BackColor = Color.LightGray
            Case SysStatus.Run
                Lab_Run.BackColor = Color.LightGray
            Case SysStatus.Stoped
                Lab_Stop.BackColor = Color.LightGray        '2020/10/15 Rex
            Case SysStatus.Alarm
                Lab_AlarmFront.BackColor = Color.LightGray  '2020/10/19 Rex
        End Select
    End Sub
    Private Sub IconColorDisp()
        Select Case TowerRunState(0)                                             '2020/11/16 Rex
            Case SysStatus.Idle
                Select Case TowerLightSign(0).Status(TowerRunState(0)).Color     '2020/11/16 Rex
                    Case TLightParam.LightColor.Yellow
                        Lab_Idle.BackColor = Color.Yellow
                    Case TLightParam.LightColor.Green
                        Lab_Idle.BackColor = Color.LawnGreen
                    Case TLightParam.LightColor.Red
                        Lab_Idle.BackColor = Color.OrangeRed
                    Case TLightParam.LightColor.All
                        Lab_Idle.BackColor = Color.Violet
                End Select

            Case SysStatus.Run
                Select Case TowerLightSign(0).Status(TowerRunState(0)).Color     '2020/11/16 Rex
                    Case TLightParam.LightColor.Yellow
                        Lab_Run.BackColor = Color.Yellow
                    Case TLightParam.LightColor.Green
                        Lab_Run.BackColor = Color.LawnGreen
                    Case TLightParam.LightColor.Red
                        Lab_Run.BackColor = Color.OrangeRed
                    Case TLightParam.LightColor.All
                        Lab_Run.BackColor = Color.Violet
                End Select

            Case SysStatus.Stoped           '2020/10/15 Rex
                Select Case TowerLightSign(0).Status(TowerRunState(0)).Color     '2020/11/16 Rex
                    Case TLightParam.LightColor.Yellow
                        Lab_Stop.BackColor = Color.Yellow
                    Case TLightParam.LightColor.Green
                        Lab_Stop.BackColor = Color.LawnGreen
                    Case TLightParam.LightColor.Red
                        Lab_Stop.BackColor = Color.OrangeRed
                    Case TLightParam.LightColor.All
                        Lab_Stop.BackColor = Color.Violet
                End Select

            Case SysStatus.Alarm       '2020/10/19 Rex
                Select Case TowerLightSign(0).Status(TowerRunState(0)).Color     '2020/11/16 Rex
                    Case TLightParam.LightColor.Yellow
                        Lab_AlarmFront.BackColor = Color.Yellow
                    Case TLightParam.LightColor.Green
                        Lab_AlarmFront.BackColor = Color.LawnGreen
                    Case TLightParam.LightColor.Red
                        Lab_AlarmFront.BackColor = Color.OrangeRed
                    Case TLightParam.LightColor.All
                        Lab_AlarmFront.BackColor = Color.Violet
                End Select

            Case SysStatus.EmergencyStop       '2020/10/19 Rex
                Select Case TowerLightSign(0).Status(TowerRunState(0)).Color     '2020/11/16 Rex
                    Case TLightParam.LightColor.Yellow
                        Lab_AlarmFront.BackColor = Color.Yellow
                    Case TLightParam.LightColor.Green
                        Lab_AlarmFront.BackColor = Color.LawnGreen
                    Case TLightParam.LightColor.Red
                        Lab_AlarmFront.BackColor = Color.OrangeRed
                    Case TLightParam.LightColor.All
                        Lab_AlarmFront.BackColor = Color.Violet
                End Select

            Case SysStatus.Autostop       '2020/10/19 Rex
                Select Case TowerLightSign(0).Status(TowerRunState(0)).Color     '2020/11/16 Rex
                    Case TLightParam.LightColor.Yellow
                        Lab_AlarmFront.BackColor = Color.Yellow
                    Case TLightParam.LightColor.Green
                        Lab_AlarmFront.BackColor = Color.LawnGreen
                    Case TLightParam.LightColor.Red
                        Lab_AlarmFront.BackColor = Color.OrangeRed
                    Case TLightParam.LightColor.All
                        Lab_AlarmFront.BackColor = Color.Violet
                End Select
        End Select
    End Sub

#End Region

End Class