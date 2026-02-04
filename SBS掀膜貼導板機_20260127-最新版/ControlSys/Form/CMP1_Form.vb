
Imports System.ComponentModel       'For BackgroundWorker
Public Class CMP1_Form

    Public Load_Blue_Pitch As Boolean
    '2018/08/10 Rex
    Private JogMode As Boolean
    Private BtnJogTrig As Boolean
    Private JogDir As Integer
    Private CardIdx As Integer          '2020/10/06 Rex

#Region "Form_Event"

    Private Sub CMP_Form_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Dim i As Integer
        'Dim Y45_P57 As Integer
        'Y45Propect.Value = ReadINI("Y45", "P57", Y45_P57, Filename)

        For i = 0 To AxisIndex.Total - 1      '2018/08/30 軸控參數頁面號碼
            LD_Params(i)
            '
            If Software = 2 Then                    '2020/10/06 Rex
                '更新標籤頁名稱    '2018/12/21
                Me.TabControl1.TabPages.Item(i).Text = DMCard(0).AxisName(i).Name
            End If
        Next

        '2018/01/22 Rex
        'SwitchLanguage(LangIndex)

        If Software = 2 Then                        '2020/10/06 Rex
            Timer1.Interval = 50
            Timer1.Enabled = True
        End If
        '
        'Homeing()   '僅伺服區域無干涉時可使用
        'DMCard(0).AxisName(AxisIndex.Step45).Set_Pos(0)     '2022/03/23 Rex
        DT_Timer.Enabled = True                             '2022/03/23 Rex
    End Sub

#End Region

#Region "Go & Write"
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click, Button3.Click, Button5.Click, Button7.Click, Button9.Click, Button11.Click, _
                                                                                                  Button14.Click, Button16.Click, Button17.Click, Button19.Click, Button21.Click, Button23.Click, _
                                                                                                  Button26.Click, Button28.Click, Button29.Click, Button31.Click, Button33.Click, Button35.Click, _
                                                                                                  Button38.Click, Button40.Click, Button41.Click, Button43.Click, Button45.Click, Button47.Click, _
                                                                                                  Button50.Click, Button52.Click, Button53.Click, Button55.Click, Button57.Click, Button59.Click, _
                                                                                                  Button62.Click, Button64.Click, Button65.Click, Button67.Click, Button69.Click, Button71.Click, _
                                                                                                  Button74.Click, Button76.Click, Button77.Click, Button79.Click, Button81.Click, Button83.Click
        Dim GoCtrl As Button = CType(sender, Button)

        If MessageBox.Show("確定前往這個位置 ?", MsgBoxText(LangIndex, 1), MessageBoxButtons.YesNo, MessageBoxIcon.Information) = Windows.Forms.DialogResult.Yes Then
            If JogMode = False Then      '2018/09/07

                If TabControl1.SelectedIndex < AxisIndex.Total Then
                    Go_Params(GoCtrl.TabIndex, DMCard(0).AxisName(TabControl1.SelectedIndex))
                End If

            Else
                MessageBox.Show("Need Jog Off !")   '2018/07/12
                'MessageBox.Show(MsgBoxText(LangIndex, 23))   '2018/07/12
            End If
        End If
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click, Button4.Click, Button6.Click, Button8.Click, Button10.Click, Button12.Click, _
                                                                                                  Button13.Click, Button15.Click, Button18.Click, Button20.Click, Button22.Click, Button24.Click, _
                                                                                                  Button25.Click, Button27.Click, Button30.Click, Button32.Click, Button34.Click, Button36.Click, _
                                                                                                  Button37.Click, Button39.Click, Button42.Click, Button44.Click, Button46.Click, Button48.Click, _
                                                                                                  Button49.Click, Button51.Click, Button54.Click, Button56.Click, Button58.Click, Button60.Click, _
                                                                                                  Button61.Click, Button63.Click, Button66.Click, Button68.Click, Button70.Click, Button72.Click, _
                                                                                                  Button73.Click, Button75.Click, Button78.Click, Button80.Click, Button82.Click, Button84.Click
        Dim WRCtrl As Button = CType(sender, Button)

        If MessageBox.Show("確定寫入這組參數 ?", MsgBoxText(LangIndex, 1), MessageBoxButtons.YesNo, MessageBoxIcon.Information) = Windows.Forms.DialogResult.Yes Then

            If TabControl1.SelectedIndex < AxisIndex.Total Then
                WR_Params(WRCtrl.TabIndex, DMCard(0).AxisName(TabControl1.SelectedIndex))
            End If
            '
            If btn_JogMode.Text = "Jog On" Then     '2021/08/06 Rex
                btn_JogMode.PerformClick()
            End If
        End If
    End Sub
#End Region

#Region "Server On & Off"
    Private Sub Button300_Click(sender As Object, e As EventArgs) Handles Button300.Click, Button301.Click, Button302.Click, Button303.Click, Button304.Click, Button305.Click, Button306.Click
        Dim ServerCtrl As Button = CType(sender, Button)

        'If ServerCtrl.TabIndex < AxisIndex.Total
        If ServerCtrl.TabIndex < DMCard(CardIdx).AxisName.Length Then               '2021/08/06 Rex
            If ServerCtrl.Text = "Server Off" Then
                '開啟伺服馬達
                DMCard(CardIdx).AxisName(ServerCtrl.TabIndex).chkSVON(1)
                ServerCtrl.Text = "Server On"
            Else
                '關閉伺服馬達
                DMCard(CardIdx).AxisName(ServerCtrl.TabIndex).chkSVON(0)
                ServerCtrl.Text = "Server Off"
            End If
        End If

    End Sub
#End Region
    Private Sub btn_Exit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_Exit.Click
        If MessageBox.Show("確定離開這個功能頁 ?", MsgBoxText(LangIndex, 1), MessageBoxButtons.YesNo, MessageBoxIcon.Information) = Windows.Forms.DialogResult.Yes Then
            Timer1.Enabled = False

            Me.Close()
            'TestIO_Form.Show()
        End If
    End Sub

    Private Sub LD_Params(ByVal SeleIndex As Integer)
        Try
            For Each Control As Windows.Forms.Control In Me.TabControl1.TabPages.Item(SeleIndex).Controls.Item(0).Controls
                'Search GroupBox Controls
                If Control.GetType Is GetType(GroupBox) Then
                    For Each NumCtrl As Windows.Forms.Control In Control.Controls
                        'Search NumericUpDown Controls
                        If NumCtrl.GetType Is GetType(NumericUpDown) Then
                            Dim NumericItem As NumericUpDown = NumCtrl
                            Dim GBIndex As Integer = (NumericItem.TabIndex - 1) \ 5 + 1
                            Dim NumIndex As Integer = (NumericItem.TabIndex - 1) Mod 5 + 1
                            Dim TAxis As Axis = DMCard(0).AxisName(SeleIndex)
                            Select Case NumIndex
                                Case 1
                                    NumericItem.Value = TAxis.CMP_POS(GBIndex)
                                    '2019/02/13 Rex
                                    NumericItem.Minimum = TAxis.LowerLimit
                                    NumericItem.Maximum = TAxis.UpperLimit
                                Case 2
                                    NumericItem.Value = TAxis.POS_Param(GBIndex).StrVel
                                Case 3
                                    NumericItem.Value = TAxis.POS_Param(GBIndex).MaxVel
                                Case 4
                                    NumericItem.Value = TAxis.POS_Param(GBIndex).Tacc
                                Case 5
                                    NumericItem.Value = TAxis.POS_Param(GBIndex).Tdac
                            End Select
                            Control.Text = TAxis.POS_Param(GBIndex).Name '2022/04/27
                        End If
                    Next
                End If
            Next
        Catch ex As Exception
            MsgBox("Err LD_Params")
        End Try
    End Sub
    ''' <summary>
    ''' Go to Move by used Params
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub Go_Params(ByVal btnIndex As Integer, ByVal TargetAxis As Axis)
        Dim TPIndex As Integer = Me.TabControl1.SelectedIndex
        Dim GBIndex, NumIndex As Integer

        Try
            For Each Control As Windows.Forms.Control In Me.TabControl1.TabPages.Item(TPIndex).Controls.Item(0).Controls
                'Search GroupBox Controls
                If Control.GetType Is GetType(GroupBox) And (Control.TabIndex = btnIndex \ 2 + 1) Then
                    For Each NumCtrl As Windows.Forms.Control In Control.Controls
                        'Search NumericUpDown Controls
                        If NumCtrl.GetType Is GetType(NumericUpDown) Then
                            Dim NumericItem As NumericUpDown = NumCtrl
                            GBIndex = (NumericItem.TabIndex - 1) \ 5 + 1
                            NumIndex = (NumericItem.TabIndex - 1) Mod 5 + 1

                            Select Case NumIndex
                                Case 1
                                    TargetAxis.CMP_POS(GBIndex) = NumericItem.Value
                                    'TargetAxis.POS_Param(GBIndex).Drst = NumericItem.Value
                                Case 2
                                    TargetAxis.POS_Param(GBIndex).StrVel = NumericItem.Value

                                Case 3
                                    TargetAxis.POS_Param(GBIndex).MaxVel = NumericItem.Value

                                Case 4
                                    TargetAxis.POS_Param(GBIndex).Tacc = NumericItem.Value

                                Case 5
                                    TargetAxis.POS_Param(GBIndex).Tdac = NumericItem.Value
                            End Select
                        End If
                    Next
                End If
            Next

            TargetAxis.SA_1.Drst = TargetAxis.CMP_POS(GBIndex)
            TargetAxis.SA_1.StrVel = TargetAxis.POS_Param(GBIndex).StrVel
            TargetAxis.SA_1.MaxVel = TargetAxis.POS_Param(GBIndex).MaxVel
            TargetAxis.SA_1.Tacc = TargetAxis.POS_Param(GBIndex).Tacc
            TargetAxis.SA_1.Tdac = TargetAxis.POS_Param(GBIndex).Tdac

            Do
                'If TargetAxis.IO_Status.Target = 1 Then
                '    If Math.Abs(TargetAxis.Now_POS - TargetAxis.CMP_POS(GBIndex)) < 5 Then   '2018/09/10
                '        Exit Do
                '    Else
                '        TargetAxis.SV_SA()
                '    End If
                'End If
                My.Application.DoEvents() '2014/6/9
            Loop Until TargetAxis.ChkArrival = True
        Catch ex As Exception
            MsgBox("Err Go_Params")
        End Try
    End Sub
    ''' <summary>
    ''' Write All Moving Parameters
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub WR_Params(ByVal btnIndex As Integer, ByVal TargetAxis As Axis)
        Dim TPIndex As Integer = Me.TabControl1.SelectedIndex

        Try
            For Each Control As Windows.Forms.Control In Me.TabControl1.TabPages.Item(TPIndex).Controls.Item(0).Controls
                'Search GroupBox Controls
                If Control.GetType Is GetType(GroupBox) And (Control.TabIndex = btnIndex \ 2) Then
                    For Each NumCtrl As Windows.Forms.Control In Control.Controls
                        'Search NumericUpDown Controls
                        If NumCtrl.GetType Is GetType(NumericUpDown) Then
                            Dim NumItem As NumericUpDown = NumCtrl
                            Dim GBIndex As Integer = (NumItem.TabIndex - 1) \ 5 + 1
                            Dim NumIndex As Integer = (NumItem.TabIndex - 1) Mod 5 + 1

                            Select Case NumIndex
                                Case 1
                                    If JogMode = True Then
                                        NumItem.Value = TargetAxis.Now_POS
                                    End If
                                    TargetAxis.CMP_POS(GBIndex) = NumItem.Value
                                    TargetAxis.POS_Param(GBIndex).Drst = TargetAxis.CMP_POS(GBIndex)

                                    WriteINI(DMCard(0).AxisName(TPIndex).Name, "POS" & (GBIndex).ToString & "", NumItem.Value, Filename)
                                Case 2
                                    TargetAxis.POS_Param(GBIndex).StrVel = NumItem.Value

                                    WriteINI(DMCard(0).AxisName(TPIndex).Name, "POS" & (GBIndex).ToString & "_StrVel", NumItem.Value, Filename)
                                Case 3
                                    TargetAxis.POS_Param(GBIndex).MaxVel = NumItem.Value

                                    WriteINI(DMCard(0).AxisName(TPIndex).Name, "POS" & (GBIndex).ToString & "_MaxVel", NumItem.Value, Filename)
                                Case 4
                                    TargetAxis.POS_Param(GBIndex).Tacc = NumItem.Value

                                    WriteINI(DMCard(0).AxisName(TPIndex).Name, "POS" & (GBIndex).ToString & "_Tacc", NumItem.Value, Filename)
                                Case 5
                                    TargetAxis.POS_Param(GBIndex).Tdac = NumItem.Value

                                    WriteINI(DMCard(0).AxisName(TPIndex).Name, "POS" & (GBIndex).ToString & "_Tdec", NumItem.Value, Filename)
                            End Select


                        End If
                    Next
                        End If
            Next


        Catch ex As Exception
            MsgBox("Err WR_Params")
        End Try
    End Sub

    Private Sub DT_Timer_Elapsed(sender As Object, e As Timers.ElapsedEventArgs) Handles DT_Timer.Elapsed
        If T(0).SOT = True Then
            T(0).Count = T(0).Count + 1
        Else
            T(0).Count = 0
        End If
    End Sub


    Private Sub Timer1_Elapsed(sender As Object, e As Timers.ElapsedEventArgs) Handles Timer1.Elapsed
        Dim i As Integer
        DMCard(0).AxisName(0).Now_POS = DMCard(0).AxisName(0).DMC_GET_POS '2022/04/26
        DMCard(0).AxisName(0).Get_motion_status()
        Label51.Text = DMCard(0).AxisName(0).Now_POS
        For i = 0 To AxisIndex.Total - 1
            Dim ServerBtn As Button
            Dim chk1 As CheckBox
            Dim Index As Integer
            Try
                For Each Control As Windows.Forms.Control In Me.TabControl1.TabPages.Item(i).Controls.Item(0).Controls
                    'Search TableLayoutPanel Controls
                    If Control.GetType Is GetType(TableLayoutPanel) Then
                        For Each ControlItem As Windows.Forms.Control In Control.Controls
                            'Search CheckBox Controls
                            If ControlItem.GetType Is GetType(CheckBox) Then
                                chk1 = ControlItem
                                Index = chk1.TabIndex
                                chk1.Checked = DMCard(0).AxisName(i).IO(Index)

                                If chk1.CheckState = False Then
                                    chk1.BackColor = Color.LightSkyBlue
                                Else
                                    chk1.BackColor = Color.GreenYellow
                                End If
                            End If
                            'Search Button Controls
                            If ControlItem.GetType Is GetType(Button) Then
                                ServerBtn = ControlItem

                                If DMCard(0).AxisName(i).IO(9) = False Then
                                    ServerBtn.Text = "Server Off"
                                    ServerBtn.BackColor = Color.LightSkyBlue
                                Else
                                    ServerBtn.Text = "Server On"
                                    ServerBtn.BackColor = Color.GreenYellow
                                End If
                            End If
                        Next
                    End If
                Next
            Catch ex As Exception
                'Do nothing
                i = 0
            End Try
        Next

        '2018/08/10 Rex
        If JogMode = True Then
            If (DMCard(0).D_IN.Status_B(190) = True And DMCard(0).D_IN.Status_B(191) = False) And BtnJogTrig = False Then
                JogDir = 1      'For forward
            End If
            If (DMCard(0).D_IN.Status_B(190) = False And DMCard(0).D_IN.Status_B(191) = True) And BtnJogTrig = False Then
                JogDir = 2      'For Reverse
            End If
            If (DMCard(0).D_IN.Status_B(190) = True And DMCard(0).D_IN.Status_B(191) = True Or _
               DMCard(0).D_IN.Status_B(190) = False And DMCard(0).D_IN.Status_B(191) = False) And BtnJogTrig = False Then
                JogDir = 0      'For Stop
            End If

            If TabControl1.SelectedIndex < AxisIndex.Total Then
                Jog_Control(DMCard(0).AxisName(TabControl1.SelectedIndex), JogDir)
            End If

            '

        End If
        '

    End Sub

    Private Sub Jog_Control(ByVal axis As Axis, ByVal dir As Integer) '手動控制盒

        axis.jog_SpeedPitch = axis.jog_MaxSpeed ' / 5 / (1000 / Timer1.Interval)       '2018/08/10 Rex
        axis.jog_speed = axis.jog_MaxSpeed ' / 3


        'Step
        Select Case dir
            Case 0
                If axis.jog_speed > 0 Then
                    axis.jog_speed = 0
                    axis.SV_JOG_Stop()
                    'axis.SV_Sd_Stop(0)
                End If
            Case 1
                If axis.Now_POS < axis.UpperLimit Then                          '2019/02/13 Rex
                    axis.SV_JOG(True, axis.jog_speed)

                    If axis.jog_speed < axis.jog_MaxSpeed Then
                        axis.jog_speed = axis.jog_speed + axis.jog_SpeedPitch
                    End If
                Else                                                            '2019/02/13 Rex
                    axis.jog_speed = 0
                    axis.SV_JOG_Stop()
                End If
            Case 2
                If axis.Now_POS > axis.LowerLimit Then                          '2019/02/13 Rex
                    axis.SV_JOG(False, axis.jog_speed)

                    If axis.jog_speed < axis.jog_MaxSpeed Then
                        axis.jog_speed = axis.jog_speed + axis.jog_SpeedPitch
                    End If
                Else                                                            '2019/02/13 Rex
                    axis.jog_speed = 0
                    axis.SV_JOG_Stop()
                End If
        End Select


    End Sub

    Private Sub btn_JogMode_Click(sender As Object, e As EventArgs) Handles btn_JogMode.Click
        Dim i As Integer

        If btn_JogMode.Text = "Jog On" Then
            btn_JogMode.Text = "Jog Off"
            btn_JogMode.BackColor = Color.Gray

            btn_JogForward.Enabled = False
            btn_JogBackward.Enabled = False
            JogMode = False
        Else
            btn_JogMode.Text = "Jog On"
            btn_JogMode.BackColor = Color.Green

            btn_JogForward.Enabled = True
            btn_JogBackward.Enabled = True
            JogMode = True

            For i = 0 To AxisIndex.Total - 1            '2019/01/10 Rex
                DMCard(0).AxisName(i).SV_set_ralm()
            Next

        End If
    End Sub

    Private Sub btn_JogForward_MouseDown(sender As Object, e As MouseEventArgs) Handles btn_JogForward.MouseDown
        JogDir = 1
        BtnJogTrig = True
        T(0).SOT = BtnJogTrig       '2022/03/23 Rex
        btn_JogForward.BackColor = Color.HotPink
    End Sub

    Private Sub btn_JogForward_MouseUp(sender As Object, e As MouseEventArgs) Handles btn_JogForward.MouseUp, btn_JogBackward.MouseUp
        JogDir = 0
        BtnJogTrig = False
        T(0).SOT = BtnJogTrig       '2022/03/23 Rex
        btn_JogForward.BackColor = Color.White
        btn_JogBackward.BackColor = Color.White
    End Sub

    Private Sub btn_JogBackward_MouseDown(sender As Object, e As MouseEventArgs) Handles btn_JogBackward.MouseDown
        JogDir = 2
        BtnJogTrig = True
        T(0).SOT = BtnJogTrig       '2022/03/23 Rex
        btn_JogBackward.BackColor = Color.HotPink
    End Sub

    Private Sub btnNext_Click(sender As Object, e As EventArgs) Handles btnNext.Click
        '2021/08/06 Rex
        If btn_JogMode.Text = "Jog On" Then btn_JogMode.PerformClick()
        'If TabControl1.SelectedIndex < AxisIndex.Total - 1 Then
        If TabControl1.SelectedIndex < DMCard(CardIdx).AxisName.Length - 1 Then     '2021/08/06 Rex
            TabControl1.SelectedIndex += 1
        Else
            TabControl1.SelectedIndex = 0
        End If
    End Sub

    Private Sub btnPrev_Click(sender As Object, e As EventArgs) Handles btnPrev.Click
        '2021/08/06 Rex
        If btn_JogMode.Text = "Jog On" Then btn_JogMode.PerformClick()
        If TabControl1.SelectedIndex > 0 Then
            TabControl1.SelectedIndex -= 1
        Else
            'TabControl1.SelectedIndex = AxisIndex.Total - 1
            TabControl1.SelectedIndex = DMCard(CardIdx).AxisName.Length - 1         '2021/08/06 Rex
        End If
    End Sub

  

   

    Private Sub btnSetLowLim_Click(sender As Object, e As EventArgs) Handles btnSetLowLim.Click, btnSetUpLim.Click
        Dim btnIndex As Integer = CType(sender, Button).TabIndex
        Dim MsgStr As String = "注意! 即將設定此軸軟體極限位置，確認是否執行 ?"
        If MessageBox.Show(MsgStr, "提示視窗", MessageBoxButtons.YesNo, MessageBoxIcon.Information) <> Windows.Forms.DialogResult.Yes Then  '2021/08/06 Rex
            Exit Sub
        End If

        If btnIndex = 1 Then
            DMCard(0).AxisName(TabControl1.SelectedIndex).LowerLimit = DMCard(0).AxisName(TabControl1.SelectedIndex).Now_POS
            WriteINI(DMCard(0).AxisName(TabControl1.SelectedIndex).Name, "POS_LowLimit", DMCard(0).AxisName(TabControl1.SelectedIndex).LowerLimit, Filename)
        Else
            DMCard(0).AxisName(TabControl1.SelectedIndex).UpperLimit = DMCard(0).AxisName(TabControl1.SelectedIndex).Now_POS
            WriteINI(DMCard(0).AxisName(TabControl1.SelectedIndex).Name, "POS_UpperLimit", DMCard(0).AxisName(TabControl1.SelectedIndex).UpperLimit, Filename)
        End If
        Try
            For Each Control As Windows.Forms.Control In Me.TabControl1.TabPages.Item(TabControl1.SelectedIndex).Controls.Item(0).Controls
                'Search GroupBox Controls
                If Control.GetType Is GetType(GroupBox) Then
                    For Each NumCtrl As Windows.Forms.Control In Control.Controls
                        'Search NumericUpDown Controls
                        If NumCtrl.GetType Is GetType(NumericUpDown) Then
                            Dim NumItem As NumericUpDown = NumCtrl

                            If NumItem.TabIndex Mod 5 = 1 Then
                                If btnIndex = 1 Then
                                    NumItem.Minimum = DMCard(0).AxisName(TabControl1.SelectedIndex).LowerLimit
                                Else
                                    NumItem.Maximum = DMCard(0).AxisName(TabControl1.SelectedIndex).UpperLimit
                                End If
                            End If
                        End If
                    Next
                End If
            Next
        Catch ex As Exception

        End Try
    End Sub

    
    Private Sub BtnHoming1_Click(sender As Object, e As EventArgs) Handles BtnHoming1.Click, BtnHoming2.Click, BtnHoming3.Click, BtnHoming4.Click, BtnHoming5.Click
        '2021/06/08 Rex
        If MessageBox.Show("確定執行馬達回原點功能 ?", MsgBoxText(LangIndex, 1), MessageBoxButtons.YesNo, MessageBoxIcon.Information) = Windows.Forms.DialogResult.Yes Then
            If JogMode = False Then

                If TabControl1.SelectedIndex < DMCard(CardIdx).AxisName.Length And _
                    DMCard(CardIdx).AxisName(TabControl1.SelectedIndex).IO(9) = 1 Then

                    DMCard(CardIdx).AxisName(TabControl1.SelectedIndex).SV_set_ralm()
                    DMCard(CardIdx).AxisName(TabControl1.SelectedIndex).cmdHoming()
                    Do
                        If DMCard(CardIdx).AxisName(TabControl1.SelectedIndex).IO_Status.MDS0 = 1 Then Exit Do
                        Application.DoEvents()
                    Loop
                End If

            Else
                MessageBox.Show("Need Jog Off !")
            End If
        End If
    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged
        Dim i As Integer
        Dim AxixIndex_Total As Integer = ComboBox1.SelectedItem

        For i = 0 To AxixIndex_Total - 1      '2018/08/30 軸控參數頁面號碼
            LD_Params(i)
                '更新標籤頁名稱    '2018/12/21
            Me.TabControl1.TabPages.Item(i).Text = DMCard(0).AxisName(i).Name

        Next
        For i = AxixIndex_Total To 6
            Me.TabControl1.TabPages.Item(i).Text = i
        Next
    End Sub

    Private Sub BtnAxisConfig_Click(sender As Object, e As EventArgs)

    End Sub
End Class