
Imports System.ComponentModel       'For BackgroundWorker
Public Class CMP_Form

    Public Load_Blue_Pitch As Boolean
    '2018/08/10 Rex
    Private JogMode As Boolean
    Private BtnJogTrig As Boolean
    Private JogDir As Integer
    Private CardIdx As Integer              '2020/10/06 Rex
    Private ErrCardIdx As Integer           '2020/10/06 Rex
    Private ErrCard() As Integer            '2020/12/01 Rex
    Private PosIdx As Integer               '2020/12/04 Rex
    Private JogNC As Boolean                '2021/10/03 Rex
    Dim TAxistemp As Axis = New Axis
    Dim Alpha As New AlphaParameters
    Dim DO_72_Open As Boolean
    Dim ReadD_IN As Boolean     '2022/10/20 Elliott
#Region "Form_Event"
    Private Sub CMP_Form_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim i As Integer
        'FuncFlag.CMPForm = True
        'For i = 0 To AxisIndex.Total - 1           '2018/08/30 軸控參數頁面號碼
        For i = 0 To AxisIndex.Total - 1    '2020/11/05 Rex 軸控參數頁面號碼
            TabControl1.TabPages.Item(i).Text = DMCard(NodeType.ServoIdx).AxisName(i).Name
            TAxistemp = DMCard(NodeType.ServoIdx).AxisName(i)
            LD_Params2(i)                   '2020/11/05 Rex
            'LD_Params(i)
            '
            If Software = 2 Then
                '更新標籤頁名稱    '2018/12/21
            End If
        Next

        ReflashIOName()     '2022/08/05 Rex
        'ReflashOutPut()       '2022/10/13 Elliott

        If Software = 2 Then
            Timer1.Interval = 50
            Timer1.Enabled = True
        End If

    End Sub

#End Region

#Region "Choice Position"
    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged, ComboBox2.SelectedIndexChanged,
                ComboBox3.SelectedIndexChanged, ComboBox4.SelectedIndexChanged, ComboBox5.SelectedIndexChanged, ComboBox6.SelectedIndexChanged,
                ComboBox7.SelectedIndexChanged, ComboBox8.SelectedIndexChanged, ComboBox9.SelectedIndexChanged
        '2020/11/05 Rex
        Dim CboCtrl As ComboBox = CType(sender, ComboBox)
        PosIdx = CboCtrl.SelectedIndex + 1                       '位置從陣列(1)開始存，陣列(0)位置內建為0
        Dim TAxis As Axis = DMCard(NodeType.ServoIdx).AxisName(TabControl1.SelectedIndex)

        Try
            For Each Control As Control In TabControl1.TabPages.Item(TabControl1.SelectedIndex).Controls.Item(0).Controls
                'Search GroupBox Controls
                If Control.GetType Is GetType(GroupBox) And Control.TabIndex = 1 Then
                    For Each Ctrl As Control In Control.Controls
                        'Search NumericUpDown Controls
                        If Ctrl.GetType Is GetType(NumericUpDown) Then
                            Dim NumericItem As NumericUpDown = Ctrl
                            Select Case NumericItem.TabIndex
                                Case 1
                                    NumericItem.Value = TAxis.CMP_POS(PosIdx)
                                    'NumericItem.Minimum = TAxis.LowerLimit
                                    'NumericItem.Maximum = TAxis.UpperLimit
                                Case 2
                                    NumericItem.Value = TAxis.POS_Param(PosIdx).StrVel
                                Case 3
                                    NumericItem.Value = TAxis.POS_Param(PosIdx).MaxVel
                                Case 4
                                    NumericItem.Value = TAxis.POS_Param(PosIdx).Tacc
                                Case 5
                                    NumericItem.Value = TAxis.POS_Param(PosIdx).Tdac
                            End Select
                        End If
                    Next
                End If
            Next
        Catch ex As Exception
            MsgBox("Err Choice Params")
        End Try
    End Sub
#End Region

#Region "Go & Write"
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click, Button14.Click, Button26.Click, Button4.Click, Button7.Click, _
                                                                                                  Button38.Click, Button50.Click, Button62.Click, Button74.Click     '2023/06/26 Rex
        Dim GoCtrl As Button = CType(sender, Button)

        If MessageBox.Show("確定前往這個位置 ?", MsgBoxText(LangIndex, 1), MessageBoxButtons.YesNo, MessageBoxIcon.Information) = Windows.Forms.DialogResult.Yes Then
            If JogMode = False Then      '2018/09/07

                If TabControl1.SelectedIndex < AxisIndex.Total Then
                    'If TabControl1.SelectedIndex < DMCard(CardIdx).AxisNum Then                             '2020/11/05 Rex
                    Go_Params(GoCtrl.TabIndex, DMCard(NodeType.ServoIdx).AxisName(TabControl1.SelectedIndex))
                End If

            Else
                MessageBox.Show("Need Jog Off !")   '2018/07/12
                'MessageBox.Show(MsgBoxText(LangIndex, 23))   '2018/07/12
            End If
        End If
    End Sub

    'Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click, Button4.Click, Button7.Click, Button14.Click, Button26.Click,
    '                                                                                              Button38.Click, Button50.Click, Button62.Click, Button74.Click     '2020/12/10 Rex
    '    Dim GoCtrl As Button = CType(sender, Button)

    '    If MessageBox.Show("確定前往這個位置 ?", MsgBoxText(LangIndex, 1), MessageBoxButtons.YesNo, MessageBoxIcon.Information) = Windows.Forms.DialogResult.Yes Then
    '        If JogMode = False Then      '2018/09/07

    '            If TabControl1.SelectedIndex < AxisIndex.Total Then
    '                'If TabControl1.SelectedIndex < DMCard(CardIdx).AxisNum Then                             '2020/11/05 Rex
    '                Go_Params(GoCtrl.TabIndex, DMCard(NodeType.ServoIdx).AxisName(TabControl1.SelectedIndex))
    '            End If

    '        Else
    '            MessageBox.Show("Need Jog Off !")   '2018/07/12
    '            'MessageBox.Show(MsgBoxText(LangIndex, 23))   '2018/07/12
    '        End If
    '    End If
    'End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click, Button13.Click, Button25.Click, Button3.Click, Button6.Click, _
                                                                                                  Button37.Click, Button49.Click, Button61.Click, Button73.Click      '2023/06/26 Rex
        Dim WRCtrl As Button = CType(sender, Button)

        If MessageBox.Show("確定寫入這組參數 ?", MsgBoxText(LangIndex, 1), MessageBoxButtons.YesNo, MessageBoxIcon.Information) = Windows.Forms.DialogResult.Yes Then

            If TabControl1.SelectedIndex < AxisIndex.Total Then
                'If TabControl1.SelectedIndex < DMCard(CardIdx).AxisNum Then                             '2020/11/05 Rex
                WR_Params(WRCtrl.TabIndex, DMCard(NodeType.ServoIdx).AxisName(TabControl1.SelectedIndex))
            End If
            '
            If btn_JogMode.Text = "Jog On" Then     '2021/07/01-1 Rex
                btn_JogMode.PerformClick()
            End If
        End If
    End Sub

    'Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click, Button3.Click, Button6.Click, Button13.Click, Button25.Click, _
    '                                                                                              Button37.Click, Button49.Click, Button61.Click, Button73.Click      '2020/12/10 Rex
    '    Dim WRCtrl As Button = CType(sender, Button)

    '    If MessageBox.Show("確定寫入這組參數 ?", MsgBoxText(LangIndex, 1), MessageBoxButtons.YesNo, MessageBoxIcon.Information) = Windows.Forms.DialogResult.Yes Then

    '        If TabControl1.SelectedIndex < AxisIndex.Total Then
    '            'If TabControl1.SelectedIndex < DMCard(CardIdx).AxisNum Then                             '2020/11/05 Rex
    '            WR_Params(WRCtrl.TabIndex, DMCard(NodeType.ServoIdx).AxisName(TabControl1.SelectedIndex))
    '        End If
    '        '
    '        If btn_JogMode.Text = "Jog On" Then     '2021/07/01-1 Rex
    '            btn_JogMode.PerformClick()
    '        End If
    '    End If
    'End Sub
#End Region

#Region "Server On & Off"
    Private Sub Button300_Click(sender As Object, e As EventArgs) Handles Button300.Click, Button301.Click, Button302.Click, Button303.Click, Button304.Click, Button305.Click, Button306.Click, _
                                                                                                                                 Button307.Click, Button308.Click       '2021/10/03 Rex
        Dim ServerCtrl As Button = CType(sender, Button)

        If ServerCtrl.TabIndex < AxisIndex.Total Then
            'If ServerCtrl.TabIndex < DMCard(CardIdx).AxisNum Then               '2020/11/05 Rex
            If ServerCtrl.Text = "Servo Off" Then
                '開啟伺服馬達

                DMCard(NodeType.ServoIdx).AxisName(ServerCtrl.TabIndex).chkSVON(1)
            Else
                '關閉伺服馬達

                DMCard(NodeType.ServoIdx).AxisName(ServerCtrl.TabIndex).chkSVON(0)
            End If
        End If

    End Sub
#End Region
    Private Sub btn_Exit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_Exit.Click
        Timer1.Enabled = False
        ReadD_IN = False
        If MessageBox.Show("確定離開這個功能頁 ?", MsgBoxText(LangIndex, 1), MessageBoxButtons.YesNo, MessageBoxIcon.Information) = Windows.Forms.DialogResult.Yes Then
            Timer1.Enabled = False
            'MainForm.RTU_Timer.Enabled = True       '2020/12/04 Rex
            Me.Close()
            Me.Dispose()
            'TestIO_Form.Show()
            Mainform.Timer1.Enabled = True
            Mainform.DT_Timer.Enabled = True
            FuncFlag.CMPForm = False
        Else
            Timer1.Enabled = True
        End If
    End Sub



    Private Sub LD_Params2(ByVal SeleIndex As Integer)      '2020/11/05 Rex
        Try
            For Each Control As Control In TabControl1.TabPages.Item(SeleIndex).Controls.Item(0).Controls
                'Search GroupBox Controls
                If Control.GetType Is GetType(GroupBox) And Control.TabIndex = 1 Then
                    For Each Ctrl As Control In Control.Controls
                        'Search ComboBox Controls
                        If Ctrl.GetType Is GetType(ComboBox) Then
                            Dim CboItem As ComboBox = Ctrl
                            Dim NameStr As String = "POS"
                            For i As Integer = 1 To 10       '2020/11/20 Rex
                                '顯示並列出軸位置代號
                                CboItem.Items.Add(NameStr + i.ToString.PadLeft(2, "0"))   '數值轉字串格式為2個字元，位元數不足以"0"補齊
                            Next
                            CboItem.SelectedIndex = 0
                        End If
                    Next
                End If
                If Control.GetType Is GetType(GroupBox) And Control.TabIndex = 2 Then
                    For Each Ctrl As Control In Control.Controls
                        If Ctrl.GetType Is GetType(Label) Then
                            Dim lblCtrl As Label = Ctrl
                            Dim NameStr As String = "POS"
                            Dim lblIndex As Integer = lblCtrl.TabIndex
                            ''For i As Integer = 1 To 10
                            ''    lblCtrl.Text = NameStr + i.ToString & ":" & TAxistemp.POS_Param(i).Name
                            ''Next
                            Select Case lblIndex
                                Case 1
                                    lblCtrl.Text = NameStr + lblIndex.ToString & ":" & TAxistemp.POS_Param(lblIndex).Name
                                Case 2
                                    lblCtrl.Text = NameStr + lblIndex.ToString & ":" & TAxistemp.POS_Param(lblIndex).Name
                                Case 3
                                    lblCtrl.Text = NameStr + lblIndex.ToString & ":" & TAxistemp.POS_Param(lblIndex).Name
                                Case 4
                                    lblCtrl.Text = NameStr + lblIndex.ToString & ":" & TAxistemp.POS_Param(lblIndex).Name
                                Case 5
                                    lblCtrl.Text = NameStr + lblIndex.ToString & ":" & TAxistemp.POS_Param(lblIndex).Name
                                Case 6
                                    lblCtrl.Text = NameStr + lblIndex.ToString & ":" & TAxistemp.POS_Param(lblIndex).Name
                                Case 7
                                    lblCtrl.Text = NameStr + lblIndex.ToString & ":" & TAxistemp.POS_Param(lblIndex).Name
                                Case 8
                                    lblCtrl.Text = NameStr + lblIndex.ToString & ":" & TAxistemp.POS_Param(lblIndex).Name
                                Case 9
                                    lblCtrl.Text = NameStr + lblIndex.ToString & ":" & TAxistemp.POS_Param(lblIndex).Name
                                Case 10
                                    lblCtrl.Text = NameStr + lblIndex.ToString & ":" & TAxistemp.POS_Param(lblIndex).Name
                            End Select
                        End If
                    Next
                End If
            Next
            For Each Control As Windows.Forms.Control In Me.TabControl1.TabPages.Item(SeleIndex).Controls.Item(0).Controls
                'Search GroupBox Controls
                If Control.GetType Is GetType(GroupBox) Then
                    For Each NumCtrl As Windows.Forms.Control In Control.Controls
                        'Search NumericUpDown Controls
                        If NumCtrl.GetType Is GetType(NumericUpDown) Then
                            Dim NumericItem As NumericUpDown = NumCtrl
                            Dim GBIndex As Integer = (NumericItem.TabIndex - 1) \ 5 + 1
                            Dim NumIndex As Integer = (NumericItem.TabIndex - 1) Mod 5 + 1
                            Dim TAxis As Axis = DMCard(NodeType.ServoIdx).AxisName(SeleIndex)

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
                        End If
                    Next
                End If
            Next
        Catch ex As Exception
            MsgBox("Err LD_Params")
        End Try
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
                            Dim TAxis As Axis = DMCard(NodeType.ServoIdx).AxisName(SeleIndex)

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
                            GBIndex = PosIdx        '2020/12/04 Rex
                            NumIndex = (NumericItem.TabIndex - 1) Mod 5 + 1

                            Select Case NumIndex
                                Case 1
                                    TargetAxis.CMP_POS(GBIndex) = NumericItem.Value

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
            TargetAxis.SV_SA()
            Do
                My.Application.DoEvents()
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
                            Dim GBIndex As Integer = PosIdx     '2020/12/04 Rex
                            Dim NumIndex As Integer = (NumItem.TabIndex - 1) Mod 5 + 1

                            Select Case NumIndex
                                Case 1
                                    If JogMode = True Then
                                        If TargetAxis.Now_POS <= NumItem.Maximum Then       '2021/07/06-1 Rex
                                            NumItem.Value = TargetAxis.Now_POS
                                            TargetAxis.CMP_POS(GBIndex) = NumItem.Value
                                            TargetAxis.POS_Param(GBIndex).Drst = TargetAxis.CMP_POS(GBIndex)

                                            WriteINI(DMCard(NodeType.ServoIdx).AxisName(TPIndex).Name, "POS" & (GBIndex).ToString & "", NumItem.Value, Filename)
                                        Else
                                            MsgBox("Position is over the Limit!")
                                            Exit Select
                                        End If
                                        'NumItem.Value = TargetAxis.Now_POS                 '2021/07/06-1 Rex remark
                                    End If

                                Case 2
                                    TargetAxis.POS_Param(GBIndex).StrVel = NumItem.Value

                                    WriteINI(DMCard(NodeType.ServoIdx).AxisName(TPIndex).Name, "POS" & (GBIndex).ToString & "_StrVel", NumItem.Value, Filename)
                                Case 3
                                    TargetAxis.POS_Param(GBIndex).MaxVel = NumItem.Value

                                    WriteINI(DMCard(NodeType.ServoIdx).AxisName(TPIndex).Name, "POS" & (GBIndex).ToString & "_MaxVel", NumItem.Value, Filename)
                                Case 4
                                    TargetAxis.POS_Param(GBIndex).Tacc = NumItem.Value

                                    WriteINI(DMCard(NodeType.ServoIdx).AxisName(TPIndex).Name, "POS" & (GBIndex).ToString & "_Tacc", NumItem.Value, Filename)
                                Case 5
                                    TargetAxis.POS_Param(GBIndex).Tdac = NumItem.Value

                                    WriteINI(DMCard(NodeType.ServoIdx).AxisName(TPIndex).Name, "POS" & (GBIndex).ToString & "_Tdec", NumItem.Value, Filename)
                            End Select
                        End If
                    Next
                End If
            Next
        Catch ex As Exception
            MsgBox("Err WR_Params")
        End Try
    End Sub


    Private Sub ReflashIOName()
        Dim TempString1 As String           '2022/08/05 Rex
        Try
            For Each Control As Windows.Forms.Control In Me.TabControl1.TabPages.Item(TabControl1.SelectedIndex).Controls.Item(0).Controls
                '
                If Control.GetType Is GetType(GroupBox) Then
                    Select Case Control.TabIndex
                        Case 24 'in
                            For Each Ctrl As Windows.Forms.Control In Control.Controls
                                If Ctrl.GetType Is GetType(CheckBox) Then
                                    Dim chkin As CheckBox = Ctrl
                                    Dim idx As Integer
                                    idx = chkin.TabIndex

                                    TempString1 = "Check1" + "(" + Trim(idx) + ")"
                                    TempString1 = ReadINI("IO_Form_IN", TempString1, TempString, Ch_Filename)
                                    chkin.Text = TempString1
                                End If
                            Next
                        Case 25 'out
                            For Each Ctrl As Windows.Forms.Control In Control.Controls
                                If Ctrl.GetType Is GetType(CheckBox) Then
                                    Dim chkOut As CheckBox = Ctrl
                                    Dim idx As Integer
                                    idx = chkOut.TabIndex - 300

                                    TempString1 = "Check2" + "(" + Trim(idx) + ")"
                                    TempString1 = ReadINI("IO_Form_Out", TempString1, TempString, Ch_Filename)
                                    chkOut.Text = TempString1
                                End If
                            Next
                    End Select

                End If
            Next
        Catch ex As Exception

        End Try
    End Sub
    Private Sub ReflashOutPut()
        Try
            For Each Control As Windows.Forms.Control In Me.TabControl1.TabPages.Item(TabControl1.SelectedIndex).Controls.Item(0).Controls
                If Control.GetType Is GetType(GroupBox) Then
                    Select Case Control.TabIndex
                        Case 25 'out
                            For Each Ctrl As Windows.Forms.Control In Control.Controls
                                If Ctrl.GetType Is GetType(CheckBox) Then
                                    Dim chkOut As CheckBox = Ctrl
                                    Dim idx As Integer
                                    idx = chkOut.TabIndex - 300
                                    'DMCard(NodeType.IOIdx).D_OUT.Status_B(idx) = chkOut.Checked
                                    chkOut.Checked = DMCard(NodeType.IOIdx).D_OUT.Status_B(idx)
                                    If chkOut.CheckState = CheckState.Unchecked Then
                                        chkOut.BackColor = Color.LightSkyBlue
                                    Else
                                        chkOut.BackColor = Color.GreenYellow
                                    End If
                                End If
                            Next
                    End Select
                End If
            Next
        Catch ex As Exception

        End Try

    End Sub
    Private Sub Timer1_Elapsed(sender As Object, e As Timers.ElapsedEventArgs) Handles Timer1.Elapsed
        'LightShow(False, True, False, False, False)
        'If Check.SafeDoor = 1 Then
        '    If DMCard(NodeType.IOIdx).D_IN.Status_B(137) = True Or DMCard(NodeType.IOIdx).D_IN.Status_B(138) = True Or _
        '            DMCard(NodeType.IOIdx).D_IN.Status_B(139) = True Or DMCard(NodeType.IOIdx).D_IN.Status_B(140) = True Or _
        '            DMCard(NodeType.IOIdx).D_IN.Status_B(141) = True Or DMCard(NodeType.IOIdx).D_IN.Status_B(142) = True Or _
        '            DMCard(NodeType.IOIdx).D_IN.Status_B(143) = True Then
        '        Me.Close() '2022/11/25 Elliott
        '    End If
        'End If
        '**********************************************************************************
        '2021/06/20-1 Rex remark
        'Dim i As Integer
        'For i = 0 To DMCard(CardIdx).AxisNum - 1        '2020/11/05 Rex    '2021/06/20-1 Rex remark
        '**********************************************************************************
        Dim ServerBtn As Button
        Dim chk1 As CheckBox
        Dim Index As Integer
        Timer1.Interval = 100
        Timer1.Enabled = False
        'Application.DoEvents()
        Try
            'For Each Control As Windows.Forms.Control In Me.TabControl1.TabPages.Item(i).Controls.Item(0).Controls
            '2021/06/20-1 Rex
            For Each Control As Windows.Forms.Control In Me.TabControl1.TabPages.Item(TabControl1.SelectedIndex).Controls.Item(0).Controls
                'Search TableLayoutPanel Controls
                If Control.GetType Is GetType(TableLayoutPanel) Then
                    For Each ControlItem As Windows.Forms.Control In Control.Controls
                        'Search CheckBox Controls
                        If ControlItem.GetType Is GetType(CheckBox) Then
                            chk1 = ControlItem
                            Index = chk1.TabIndex
                            'chk1.Checked = CBool(DMCard(CardIdx).AxisName(i).IO(Index)) '2021/05/28 Rex
                            '2021/06/20-1 Rex
                            chk1.Checked = CBool(DMCard(NodeType.ServoIdx).AxisName(TabControl1.SelectedIndex).IO(Index)) '2021/05/28 Rex

                            If chk1.CheckState = CheckState.Unchecked Then  '2021/06/20-1 Rex
                                chk1.BackColor = Color.LightSkyBlue
                            Else
                                chk1.BackColor = Color.GreenYellow
                            End If
                        End If
                        'Search Button Controls
                        If ControlItem.GetType Is GetType(Button) Then
                            ServerBtn = ControlItem
                            'If DMCard(CardIdx).AxisName(i).IO(9) = 0 Then   '2021/05/28 Rex
                            '2021/06/20-1 Rex
                            If DMCard(NodeType.ServoIdx).AxisName(TabControl1.SelectedIndex).IO(9) = 0 Then   '2021/05/28 Rex
                                ServerBtn.Text = "Servo Off"                                '2021/10/03 Rex
                                ServerBtn.BackColor = Color.LightSkyBlue
                            Else
                                ServerBtn.Text = "Servo On"                                 '2021/10/03 Rex
                                ServerBtn.BackColor = Color.GreenYellow
                            End If
                        End If
                    Next
                End If
                '
                ''2022/08/05 Rex

                If Control.GetType Is GetType(GroupBox) Then
                    Select Case Control.TabIndex
                        Case 24 'in
                            If ReadD_IN = True Then
                                For Each Ctrl As Windows.Forms.Control In Control.Controls
                                    If Ctrl.GetType Is GetType(CheckBox) Then
                                        Dim chkin As CheckBox = Ctrl
                                        Dim idx As Integer
                                        idx = chkin.TabIndex
                                        chkin.Checked = DMCard(NodeType.IOIdx).D_IN.Status_B(idx)
                                        If chkin.CheckState = CheckState.Unchecked Then
                                            chkin.BackColor = Color.LightSkyBlue
                                        Else
                                            chkin.BackColor = Color.GreenYellow
                                        End If
                                    End If
                                Next
                            End If
                            'Case 25 'out
                            '    If ReadD_IN = True Then
                            '        For Each Ctrl As Windows.Forms.Control In Control.Controls
                            '            If Ctrl.GetType Is GetType(CheckBox) Then
                            '                Dim chkOut As CheckBox = Ctrl
                            '                Dim idx As Integer
                            '                idx = chkOut.TabIndex - 300
                            '                DMCard(NodeType.IOIdx).D_OUT.Status_B(idx) = chkOut.Checked

                            '                'chkOut.Checked = DMCard(NodeType.IOIdx).D_OUT.Status_B(idx)
                            '                If chkOut.CheckState = CheckState.Unchecked Then
                            '                    chkOut.BackColor = Color.LightSkyBlue
                            '                Else
                            '                    chkOut.BackColor = Color.GreenYellow
                            '                End If
                            '            End If
                            '        Next
                            '    End If
                        Case 25 'out
                            For Each Ctrl As Windows.Forms.Control In Control.Controls
                                If Ctrl.GetType Is GetType(CheckBox) Then
                                    Dim chkOut As CheckBox = Ctrl
                                    Dim idx As Integer
                                    idx = chkOut.TabIndex - 300
                                    'DMCard(NodeType.IOIdx).D_OUT.Status_B(idx) = chkOut.Checked

                                    chkOut.Checked = DMCard(NodeType.IOIdx).D_OUT.Status_B(idx)
                                    If chkOut.CheckState = CheckState.Unchecked Then
                                        chkOut.BackColor = Color.LightSkyBlue
                                    Else
                                        chkOut.BackColor = Color.GreenYellow
                                    End If
                                End If
                            Next
                    End Select

                End If
            Next

            If T(623).SOT = True Then
                Run_State = 6
                If T(623).Count > 8 Then
                    T(623).SOT = False
                    Run_State = 0
                End If
            End If




        Catch ex As Exception
            'Do nothing
            TabControl1.SelectedIndex = 0       '2021/06/20-1 Rex
        End Try
        'Next

        '2020/08/19-2 Rex
        If JogMode = True Then
            'If (DMCard(LineId.DMC1).D_IN.Status_B(9) = True And DMCard(LineId.DMC1).D_IN.Status_B(10) = False) And BtnJogTrig = False Then
            '    JogDir = 1      'For forward
            'End If
            'If (DMCard(LineId.DMC1).D_IN.Status_B(9) = False And DMCard(LineId.DMC1).D_IN.Status_B(10) = True) And BtnJogTrig = False Then
            '    JogDir = 2      'For Reverse
            'End If
            'If (DMCard(LineId.DMC1).D_IN.Status_B(9) = True And DMCard(LineId.DMC1).D_IN.Status_B(10) = True Or
            '   DMCard(LineId.DMC1).D_IN.Status_B(9) = False And DMCard(LineId.DMC1).D_IN.Status_B(10) = False) And BtnJogTrig = False Then
            '    If JogNC = False Then JogDir = 0 'For Stop      '2021/10/03 Rex
            'End If

            If TabControl1.SelectedIndex < AxisIndex.Total Then                     '2020/11/05 Rex
                Jog_Control(DMCard(NodeType.ServoIdx).AxisName(TabControl1.SelectedIndex), JogDir)
            End If

        End If

        Timer1.Enabled = True
    End Sub

    Private Sub Jog_Control(ByVal axis As Axis, ByVal dir As Integer) '手動控制盒
        Dim x As Integer = TabControl1.SelectedIndex
        If x = 7 Or x = 8 Then
            axis.jog_MaxSpeed = 500000
        Else
            axis.jog_MaxSpeed = 2500
        End If
        axis.jog_SpeedPitch = axis.jog_MaxSpeed / 5 / (1000 / Timer1.Interval)       '2018/08/10 Rex

        axis.Now_POS = DMCard(NodeType.ServoIdx).AxisName(x).DMC_GET_POS
        Label51.Text = axis.Now_POS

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
                    If JogNC = True Then        '2021/10/03 Rex
                        axis.Set_Pos(0)
                        Exit Select
                    End If
                    axis.jog_speed = 0
                    axis.SV_JOG_Stop()
                End If
                If T(264).Count > 5 Then
                    T(264).Count = 0
                    DMCard(NodeType.IOIdx).D_OUT.Status_B(3) = False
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
                If T(264).Count > 5 Then
                    T(264).Count = 0
                    DMCard(NodeType.IOIdx).D_OUT.Status_B(3) = False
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

            'For i = 0 To AxisIndex.Total - 1                   '2019/01/10 Rex
            For i = 0 To AxisIndex.Total - 1            '2020/11/05 Rex
                DMCard(NodeType.ServoIdx).AxisName(i).SV_set_ralm()
            Next

        End If
    End Sub

    Private Sub btn_JogForward_MouseDown(sender As Object, e As MouseEventArgs) Handles btn_JogForward.MouseDown
        Run_State = 6
        JogDir = 1
        BtnJogTrig = True
        btn_JogForward.BackColor = Color.HotPink
    End Sub

    Private Sub btn_JogForward_MouseUp(sender As Object, e As MouseEventArgs) Handles btn_JogForward.MouseUp, btn_JogBackward.MouseUp
        Run_State = 0
        JogDir = 0
        BtnJogTrig = False
        btn_JogForward.BackColor = Color.White
        btn_JogBackward.BackColor = Color.White
    End Sub

    Private Sub btn_JogBackward_MouseDown(sender As Object, e As MouseEventArgs) Handles btn_JogBackward.MouseDown
        Run_State = 6
        JogDir = 2
        BtnJogTrig = True
        btn_JogBackward.BackColor = Color.HotPink
    End Sub

    Private Sub btnNext_Click(sender As Object, e As EventArgs) Handles btnNext.Click
        '2021/06/20-1 Rex
        If btn_JogMode.Text = "Jog On" Then btn_JogMode.PerformClick()
        '***********************************
        If TabControl1.SelectedIndex < AxisIndex.Total - 1 Then     '2020/11/05 Rex
            TabControl1.SelectedIndex += 1
        Else
            TabControl1.SelectedIndex = 0
        End If
        'ReflashIOName()     '2022/08/05 Rex
    End Sub

    Private Sub btnPrev_Click(sender As Object, e As EventArgs) Handles btnPrev.Click
        '2021/06/20-1 Rex
        If btn_JogMode.Text = "Jog On" Then btn_JogMode.PerformClick()
        '***********************************
        If TabControl1.SelectedIndex > 0 Then
            TabControl1.SelectedIndex -= 1
        Else
            'TabControl1.SelectedIndex = AxisIndex.Total - 1
            TabControl1.SelectedIndex = AxisIndex.Total - 1         '2020/11/05 Rex
        End If
        ReflashIOName()     '2022/08/05 Rex
    End Sub

    Private Sub TabControl1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles TabControl1.SelectedIndexChanged
        '2021/06/20-1 Rex
        If btn_JogMode.Text = "Jog On" Then btn_JogMode.PerformClick()
        '***********************************
        ReflashIOName()     '2022/08/05 Rex

    End Sub

    Private Sub btnSetLowLim_Click(sender As Object, e As EventArgs) Handles btnSetLowLim.Click, btnSetUpLim.Click
        Dim btnIndex As Integer = CType(sender, Button).TabIndex
        Dim MsgStr As String = "注意! 即將設定此軸軟體極限位置，確認是否執行 ?"
        If MessageBox.Show(MsgStr, "提示視窗", MessageBoxButtons.YesNo, MessageBoxIcon.Information) <> Windows.Forms.DialogResult.Yes Then  '2021/03/18 Rex
            Exit Sub
        End If

        If btnIndex = 1 Then
            DMCard(NodeType.ServoIdx).AxisName(TabControl1.SelectedIndex).LowerLimit = DMCard(NodeType.ServoIdx).AxisName(TabControl1.SelectedIndex).Now_POS
            WriteINI(DMCard(NodeType.ServoIdx).AxisName(TabControl1.SelectedIndex).Name, "POS_LowLimit", DMCard(NodeType.ServoIdx).AxisName(TabControl1.SelectedIndex).LowerLimit, Filename)
        Else
            DMCard(NodeType.ServoIdx).AxisName(TabControl1.SelectedIndex).UpperLimit = DMCard(NodeType.ServoIdx).AxisName(TabControl1.SelectedIndex).Now_POS
            WriteINI(DMCard(NodeType.ServoIdx).AxisName(TabControl1.SelectedIndex).Name, "POS_UpperLimit", DMCard(NodeType.ServoIdx).AxisName(TabControl1.SelectedIndex).UpperLimit, Filename)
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
                                    NumItem.Minimum = DMCard(NodeType.ServoIdx).AxisName(TabControl1.SelectedIndex).LowerLimit
                                Else
                                    NumItem.Maximum = DMCard(NodeType.ServoIdx).AxisName(TabControl1.SelectedIndex).UpperLimit
                                End If
                            End If
                        End If
                    Next
                End If
            Next
        Catch ex As Exception

        End Try
    End Sub

    Private Sub BtnLinePrev_Click(sender As Object, e As EventArgs)
        ''2021/06/20-1 Rex
        'If btn_JogMode.Text = "Jog On" Then btn_JogMode.PerformClick()
        ''*****************************************************************
        '' If FuncFlag.StopClick = True Then           '2021/10/03 Rex mark
        'If CardIdx > 0 Then                     '2020/09/21 Rex
        '    CardIdx -= 1
        '    lbl_LineName.Text = "生產線：" + (CardIdx + 1).ToString         '2021/04/13 Rex
        'End If
        ''Else       '2021/06/21-1 Rex
        ''    If ErrCardIdx > 0 Then                  '2020/12/01 Rex
        ''        ErrCardIdx -= 1
        ''        CardIdx = ErrCard(ErrCardIdx)
        ''        lbl_LineName.Text = "生產線：" + (CardIdx + 1).ToString         '2021/04/13 Rex
        ''    End If
        ''End If
        CheckBox528.Checked = True

    End Sub



    Private Sub BtnRdCode_Click(sender As Object, e As EventArgs)                                    '2021/04/16 Rex
        DMCard(NodeType.ServoIdx).AxisName(TabControl1.SelectedIndex).SV_set_ralm()

    End Sub

    Private Sub CboReader_SelectedIndexChanged(sender As Object, e As EventArgs)      '2021/04/16 Rex
        Dim idx As Integer = CType(sender, ComboBox).SelectedIndex
        'Dim DmcId As Integer
        Select Case idx
            'Case 0 : DMCard(DmcId).GetCoatReaderId = ReaderID.L1_Fr
            'Case 1 : DMCard(DmcId).GetCoatReaderId = ReaderID.L1_Up
            'Case 2 : DMCard(DmcId).GetCoatReaderId = ReaderID.L1_Dn
            'Case 3 : DMCard(DmcId).GetCoatReaderId = ReaderID.L1_Coat

        End Select
    End Sub


    Private Sub BtnHoming1_Click(sender As Object, e As EventArgs) Handles BtnHoming1.Click, BtnHoming2.Click, BtnHoming3.Click, BtnHoming4.Click, BtnHoming5.Click, _
                                                                           BtnHoming6.Click, BtnHoming7.Click, BtnHoming8.Click, BtnHoming9.Click
        '2021/05/28 Rex
        If MessageBox.Show("確定執行馬達回原點功能 ?", MsgBoxText(LangIndex, 1), MessageBoxButtons.YesNo, MessageBoxIcon.Information) = Windows.Forms.DialogResult.Yes Then
            If JogMode = False Then
                Application.DoEvents()
                If TabControl1.SelectedIndex < AxisIndex.Total And _
                    DMCard(NodeType.ServoIdx).AxisName(TabControl1.SelectedIndex).IO(9) = 1 Then

                    DMCard(NodeType.ServoIdx).AxisName(TabControl1.SelectedIndex).SV_set_ralm()       '2021/07/06-1 Rex
                    DMCard(NodeType.ServoIdx).AxisName(TabControl1.SelectedIndex).cmdHoming()
                    TimeDelay(10)
                    Do
                        Application.DoEvents()
                        If DMCard(NodeType.ServoIdx).AxisName(TabControl1.SelectedIndex).IO_Status.MDS0 = 1 Then
                            If TabControl1.SelectedIndex = 7 Or TabControl1.SelectedIndex = 8 Then
                                DMCard(NodeType.ServoIdx).AxisName(TabControl1.SelectedIndex).SA_1.Drst = DMCard(NodeType.ServoIdx).AxisName(TabControl1.SelectedIndex).CMP_POS(0)
                                DMCard(NodeType.ServoIdx).AxisName(TabControl1.SelectedIndex).SA_1.StrVel = DMCard(NodeType.ServoIdx).AxisName(TabControl1.SelectedIndex).POS_Param(1).StrVel
                                DMCard(NodeType.ServoIdx).AxisName(TabControl1.SelectedIndex).SA_1.MaxVel = DMCard(NodeType.ServoIdx).AxisName(TabControl1.SelectedIndex).POS_Param(1).MaxVel
                                DMCard(NodeType.ServoIdx).AxisName(TabControl1.SelectedIndex).SA_1.Tacc = DMCard(NodeType.ServoIdx).AxisName(TabControl1.SelectedIndex).POS_Param(1).Tacc
                                DMCard(NodeType.ServoIdx).AxisName(TabControl1.SelectedIndex).SA_1.Tdac = DMCard(NodeType.ServoIdx).AxisName(TabControl1.SelectedIndex).POS_Param(1).Tdac
                                DMCard(NodeType.ServoIdx).AxisName(TabControl1.SelectedIndex).SV_SA()
                            Else
                                DMCard(NodeType.ServoIdx).AxisName(TabControl1.SelectedIndex).Set_Pos(0)
                            End If
                            Exit Do
                        End If
                    Loop
                End If

            Else
                MessageBox.Show("Need Jog Off !")
            End If
        End If
    End Sub


    'Private Sub BtnJOG_NC_Click(sender As Object, e As EventArgs) Handles BtnHoming7.Click       '2021/10/03 Rex
    '    If BtnHoming7.Text = "JOG+ 常OFF" Then
    '        BtnHoming7.Text = "JOG+ 常ON"
    '        JogMode = True
    '        JogNC = True
    '        JogDir = 1
    '    Else
    '        BtnHoming7.Text = "JOG+ 常OFF"
    '        JogMode = False
    '        JogNC = False
    '        JogDir = 0
    '        DMCard(NodeType.ServoIdx).AxisName(0).Set_Pos(0)
    '    End If
    'End Sub

    Private Sub NumericUpDown3_Click(sender As Object, e As EventArgs) Handles NumericUpDown3.Click
        'bufTextbox = sender
        'Alpha.FormName = MsgBoxText(LangIndex, 24)
        ''Alpha.FormName = "請輸入密碼"
        'If Alpha.AlphaPadInput <> "" And IsNumeric(Alpha.AlphaPadInput) Then
        '    NumericUpDown3.Value = Alpha.AlphaPadInput
        'End If
    End Sub

    Private Sub CMP_Form_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing

        'For i As Integer = 0 To AxisIndex.Total - 1
        '    DMCard(NodeType.ServoIdx).AxisName(i).chkSVON(0)
        'Next
    End Sub

    'Private Sub Button23_Click(sender As Object, e As EventArgs)
    '    DMCard(NodeType.ServoIdx).AxisName(TabControl1.SelectedIndex).chkSVON(0)
    '    DMCard(NodeType.ServoIdx).AxisName(TabControl1.SelectedIndex).P44 = TextBox1.Text
    '    DMCard(NodeType.ServoIdx).AxisName(TabControl1.SelectedIndex).Write_Servo_Parameter(1, 44, DMCard(NodeType.ServoIdx).AxisName(TabControl1.SelectedIndex).P44)
    '    DMCard(NodeType.ServoIdx).AxisName(TabControl1.SelectedIndex).chkSVON(1)

    'End Sub

    'Private Sub Button24_Click(sender As Object, e As EventArgs)
    '    DMCard(NodeType.ServoIdx).AxisName(TabControl1.SelectedIndex).chkSVON(0)
    '    DMCard(NodeType.ServoIdx).AxisName(TabControl1.SelectedIndex).P45 = TextBox2.Text
    '    DMCard(NodeType.ServoIdx).AxisName(TabControl1.SelectedIndex).Write_Servo_Parameter(1, 45, DMCard(NodeType.ServoIdx).AxisName(TabControl1.SelectedIndex).P45)
    '    DMCard(NodeType.ServoIdx).AxisName(TabControl1.SelectedIndex).chkSVON(1)
    'End Sub

    Private Sub GroupBox45_Enter(sender As Object, e As EventArgs) Handles GroupBox45.Enter

    End Sub

    Private Sub CheckBox168_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox168.CheckedChanged
        If CheckBox168.Checked = True Then
            CheckBox168.Text = "升降吸嘴同關"
            CheckBox528.Checked = True
            CheckBox291.Checked = True
        Else
            CheckBox168.Text = "升降吸嘴同開"
            CheckBox528.Checked = False
            CheckBox291.Checked = False
        End If
    End Sub

    Private Sub CheckBox167_CheckedChanged(sender As Object, e As EventArgs)
        CheckBox528.Checked = False
        CheckBox291.Checked = False
    End Sub

    Private Sub CheckBox165_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox165.CheckedChanged
        If CheckBox165.Checked = True Then
            CheckBox165.Text = "升降吸嘴同關"
            CheckBox498.Checked = True
            CheckBox503.Checked = True
        Else
            CheckBox165.Text = "升降吸嘴同開"
            CheckBox498.Checked = False
            CheckBox503.Checked = False
        End If
    End Sub

    Private Sub CheckBox141_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox141.CheckedChanged
        If CheckBox141.Checked = True Then
            CheckBox157.Checked = True
            CheckBox158.Checked = True
        Else
            CheckBox157.Checked = False
            CheckBox158.Checked = False
        End If
    End Sub

    Private Sub CheckBox142_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox142.CheckedChanged
        If CheckBox142.Checked = True Then
            CheckBox359.Checked = True
            CheckBox164.Checked = True
        Else
            CheckBox359.Checked = False
            CheckBox164.Checked = False
        End If
    End Sub

    Private Sub CheckBox143_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox143.CheckedChanged
        If CheckBox143.Checked = True Then
            CheckBox517.Checked = True
            CheckBox518.Checked = True
        Else
            CheckBox517.Checked = False
            CheckBox518.Checked = False
        End If
    End Sub

    Private Sub CheckBox144_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox144.CheckedChanged
        If CheckBox144.Checked = True Then
            CheckBox524.Checked = True
            CheckBox525.Checked = True
        Else
            CheckBox524.Checked = False
            CheckBox525.Checked = False
        End If
    End Sub

    Private Sub CheckBox149_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox149.CheckedChanged
        If CheckBox149.Checked = True Then
            CheckBox227.Checked = True
            CheckBox228.Checked = True
        Else
            CheckBox227.Checked = False
            CheckBox228.Checked = False
        End If
    End Sub

    Private Sub Chk_C2_CheckedChanged(sender As Object, e As EventArgs) Handles Chk_C2.CheckedChanged
        If Chk_C2.Checked = True Then
            Chk_OUT77.Checked = True
            Chk_OUT78.Checked = True
        Else
            Chk_OUT77.Checked = False
            Chk_OUT78.Checked = False
        End If
    End Sub

    Private Sub Button23_Click(sender As Object, e As EventArgs) Handles Button23.Click, Button24.Click, Button27.Click, Button28.Click, Button29.Click, Button30.Click, Button31.Click, Button32.Click, Button33.Click
        DMCard(NodeType.ServoIdx).AxisName(TabControl1.SelectedIndex).SV_set_ralm()
    End Sub



    Private Sub CheckBox151_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox151.CheckedChanged
        If CheckBox151.Checked = True Then
            CheckBox191.Checked = True
            CheckBox192.Checked = True
        Else
            CheckBox191.Checked = False
            CheckBox192.Checked = False
        End If
    End Sub

    Private Sub CheckBox152_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox152.CheckedChanged
        If CheckBox152.Checked = True Then
            CheckBox191.Checked = True
        Else
            CheckBox191.Checked = False
        End If
    End Sub

    Private Sub CheckBox150_CheckedChanged_1(sender As Object, e As EventArgs) Handles CheckBox150.CheckedChanged
        If CheckBox150.Checked = True Then
            CheckBox157.Checked = True
        Else
            CheckBox157.Checked = False
        End If
    End Sub

    Private Sub CheckBox153_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox153.CheckedChanged
        If CheckBox153.Checked = True Then
            CheckBox164.Checked = True
        Else
            CheckBox164.Checked = False
        End If
    End Sub

    Private Sub CheckBox154_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox154.CheckedChanged
        If CheckBox154.Checked = True Then
            CheckBox517.Checked = True
        Else
            CheckBox517.Checked = False
        End If
    End Sub

    Private Sub CheckBox155_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox155.CheckedChanged
        If CheckBox155.Checked = True Then
            CheckBox524.Checked = True
        Else
            CheckBox524.Checked = False
        End If
    End Sub

    Private Sub CheckBox156_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox156.CheckedChanged
        If CheckBox156.Checked = True Then
            CheckBox227.Checked = True
        Else
            CheckBox227.Checked = False
        End If
    End Sub

    Private Sub CheckBox166_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox166.CheckedChanged
        If CheckBox166.Checked = True Then
            Chk_OUT77.Checked = True
        Else
            Chk_OUT77.Checked = False
        End If
    End Sub

    Private Sub CheckBox167_CheckedChanged_1(sender As Object, e As EventArgs) Handles CheckBox167.CheckedChanged
        If CheckBox167.Checked = True Then
            CheckBox510.Checked = True
            ITVCom(1).SendToCommT("SET 1000")
            ITVCom(1).SerialPort_DataReceive()
        Else
            ITVCom(1).SendToCommT("SET 0")
            ITVCom(1).SerialPort_DataReceive()
            CheckBox510.Checked = False
        End If
    End Sub

    Private Sub CheckBox318_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox318.CheckedChanged
        If CheckBox318.Checked = True Then
            CheckBox536.Checked = True
            ITVCom(0).SendToCommT("SET 1000")
            ITVCom(0).SerialPort_DataReceive()
        Else
            ITVCom(0).SendToCommT("SET 0")
            ITVCom(0).SerialPort_DataReceive()
            CheckBox536.Checked = False
        End If
    End Sub

    Private Sub Button34_Click(sender As Object, e As EventArgs) Handles Button34.Click
        ReadD_IN = True
    End Sub

    Private Sub Button35_Click(sender As Object, e As EventArgs) Handles Button35.Click
        ReadD_IN = False
    End Sub

    Private Sub Label168_Click(sender As Object, e As EventArgs) Handles Label168.Click

    End Sub

    Private Sub Label213_Click(sender As Object, e As EventArgs) Handles Label213.Click

    End Sub


    Private Sub CheckBox183_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox183.CheckedChanged, CheckBox184.CheckedChanged, CheckBox185.CheckedChanged, CheckBox186.CheckedChanged,
        CheckBox187.CheckedChanged, CheckBox188.CheckedChanged, CheckBox189.CheckedChanged, CheckBox190.CheckedChanged, CheckBox191.CheckedChanged, CheckBox192.CheckedChanged, CheckBox193.CheckedChanged,
        CheckBox194.CheckedChanged, CheckBox506.CheckedChanged, CheckBox215.CheckedChanged, CheckBox216.CheckedChanged, CheckBox217.CheckedChanged, CheckBox294.CheckedChanged, CheckBox295.CheckedChanged,
        CheckBox296.CheckedChanged, CheckBox313.CheckedChanged, CheckBox320.CheckedChanged, CheckBox366.CheckedChanged, CheckBox157.CheckedChanged, CheckBox158.CheckedChanged, CheckBox159.CheckedChanged,
        CheckBox160.CheckedChanged, CheckBox161.CheckedChanged, CheckBox162.CheckedChanged, CheckBox163.CheckedChanged, CheckBox164.CheckedChanged, CheckBox359.CheckedChanged, CheckBox360.CheckedChanged,
        CheckBox361.CheckedChanged, CheckBox218.CheckedChanged, CheckBox219.CheckedChanged, CheckBox220.CheckedChanged, CheckBox221.CheckedChanged, CheckBox319.CheckedChanged, CheckBox321.CheckedChanged,
        CheckBox517.CheckedChanged, CheckBox518.CheckedChanged, CheckBox519.CheckedChanged, CheckBox520.CheckedChanged, CheckBox521.CheckedChanged, CheckBox522.CheckedChanged, CheckBox523.CheckedChanged,
        CheckBox524.CheckedChanged, CheckBox525.CheckedChanged, CheckBox526.CheckedChanged, CheckBox527.CheckedChanged, CheckBox222.CheckedChanged, CheckBox223.CheckedChanged, CheckBox224.CheckedChanged,
        CheckBox225.CheckedChanged, CheckBox226.CheckedChanged, CheckBox227.CheckedChanged, CheckBox228.CheckedChanged, CheckBox459.CheckedChanged, CheckBox460.CheckedChanged, CheckBox461.CheckedChanged,
        CheckBox462.CheckedChanged, CheckBox507.CheckedChanged, CheckBox508.CheckedChanged, CheckBox509.CheckedChanged, CheckBox510.CheckedChanged, CheckBox511.CheckedChanged, CheckBox512.CheckedChanged,
        CheckBox513.CheckedChanged, CheckBox514.CheckedChanged, CheckBox314.CheckedChanged, CheckBox315.CheckedChanged, CheckBox316.CheckedChanged, CheckBox195.CheckedChanged, CheckBox196.CheckedChanged,
        CheckBox530.CheckedChanged, CheckBox531.CheckedChanged, CheckBox532.CheckedChanged, CheckBox533.CheckedChanged, CheckBox534.CheckedChanged, CheckBox535.CheckedChanged, CheckBox536.CheckedChanged,
        CheckBox537.CheckedChanged, CheckBox538.CheckedChanged, CheckBox539.CheckedChanged, CheckBox540.CheckedChanged, CheckBox541.CheckedChanged, CheckBox498.CheckedChanged, CheckBox499.CheckedChanged,
        CheckBox500.CheckedChanged, CheckBox501.CheckedChanged, CheckBox502.CheckedChanged, CheckBox503.CheckedChanged, CheckBox504.CheckedChanged, CheckBox505.CheckedChanged, CheckBox528.CheckedChanged,
        CheckBox287.CheckedChanged, CheckBox288.CheckedChanged, CheckBox289.CheckedChanged, CheckBox290.CheckedChanged, CheckBox291.CheckedChanged, CheckBox292.CheckedChanged, CheckBox293.CheckedChanged,
        CheckBox151.CheckedChanged, CheckBox152.CheckedChanged, CheckBox141.CheckedChanged, CheckBox142.CheckedChanged, CheckBox150.CheckedChanged, CheckBox153.CheckedChanged, CheckBox143.CheckedChanged,
        CheckBox144.CheckedChanged, CheckBox154.CheckedChanged, CheckBox155.CheckedChanged, CheckBox149.CheckedChanged, CheckBox156.CheckedChanged, CheckBox167.CheckedChanged, CheckBox166.CheckedChanged,
        CheckBox318.CheckedChanged, CheckBox165.CheckedChanged, CheckBox168.CheckedChanged, Chk_C2.CheckedChanged, CheckBox515.CheckedChanged, CheckBox516.CheckedChanged, CheckBox369.CheckedChanged,
        CheckBox542.CheckedChanged, CheckBox370.CheckedChanged, CheckBox371.CheckedChanged,
        Chk_OUT77.CheckedChanged, Chk_OUT78.CheckedChanged, CheckBox529.CheckedChanged
        T(623).SOT = True
        'DMCard(NodeType.IOIdx).D_OUT.Status_B(4) = False
    End Sub

    Private Sub CheckBox183_Click(sender As Object, e As EventArgs) Handles CheckBox183.Click, CheckBox184.Click, CheckBox185.Click, CheckBox186.Click,
        CheckBox187.Click, CheckBox188.Click, CheckBox189.Click, CheckBox190.Click, CheckBox191.Click, CheckBox192.Click, CheckBox193.Click,
        CheckBox194.Click, CheckBox506.Click, CheckBox215.Click, CheckBox216.Click, CheckBox217.Click, CheckBox294.Click, CheckBox295.Click,
        CheckBox296.Click, CheckBox313.Click, CheckBox320.Click, CheckBox366.Click, CheckBox157.Click, CheckBox158.Click, CheckBox159.Click,
        CheckBox160.Click, CheckBox161.Click, CheckBox162.Click, CheckBox163.Click, CheckBox164.Click, CheckBox359.Click, CheckBox360.Click,
        CheckBox361.Click, CheckBox218.Click, CheckBox219.Click, CheckBox220.Click, CheckBox221.Click, CheckBox319.Click, CheckBox321.Click,
        CheckBox517.Click, CheckBox518.Click, CheckBox519.Click, CheckBox520.Click, CheckBox521.Click, CheckBox522.Click, CheckBox523.Click,
        CheckBox524.Click, CheckBox525.Click, CheckBox526.Click, CheckBox527.Click, CheckBox222.Click, CheckBox223.Click, CheckBox224.Click,
        CheckBox225.Click, CheckBox226.Click, CheckBox227.Click, CheckBox228.Click, CheckBox459.Click, CheckBox460.Click, CheckBox461.Click,
        CheckBox462.Click, CheckBox507.Click, CheckBox508.Click, CheckBox509.Click, CheckBox510.Click, CheckBox511.Click, CheckBox512.Click,
        CheckBox513.Click, CheckBox514.Click, CheckBox314.Click, CheckBox315.Click, CheckBox316.Click, CheckBox195.Click, CheckBox196.Click,
        CheckBox530.Click, CheckBox531.Click, CheckBox532.Click, CheckBox533.Click, CheckBox534.Click, CheckBox535.Click, CheckBox536.Click,
        CheckBox537.Click, CheckBox538.Click, CheckBox539.Click, CheckBox540.Click, CheckBox541.Click, CheckBox498.Click, CheckBox499.Click,
        CheckBox500.Click, CheckBox501.Click, CheckBox502.Click, CheckBox503.Click, CheckBox504.Click, CheckBox505.Click, CheckBox528.Click,
        CheckBox287.Click, CheckBox288.Click, CheckBox289.Click, CheckBox290.Click, CheckBox291.Click, CheckBox292.Click, CheckBox293.Click,
        CheckBox151.Click, CheckBox152.Click, CheckBox141.Click, CheckBox142.Click, CheckBox150.Click, CheckBox153.Click, CheckBox143.Click,
        CheckBox144.Click, CheckBox154.Click, CheckBox155.Click, CheckBox149.Click, CheckBox156.Click, CheckBox167.Click, CheckBox166.Click,
        CheckBox318.Click, CheckBox165.Click, CheckBox168.Click, CheckBox372.Click, CheckBox384.Click, CheckBox515.Click, CheckBox516.Click,
        CheckBox369.Click, CheckBox542.Click, CheckBox370.Click, CheckBox371.Click, Chk_OUT77.Click, Chk_OUT78.Click, CheckBox529.Click, Chk_C2.Click
        '2023/06/27 Elliott
        For Each Control As Windows.Forms.Control In Me.TabControl1.TabPages.Item(TabControl1.SelectedIndex).Controls.Item(0).Controls
            If Control.GetType Is GetType(GroupBox) Then
                If Control.TabIndex = 25 Then
                    For Each Ctrl As Windows.Forms.Control In Control.Controls
                        If Ctrl.GetType Is GetType(CheckBox) Then
                            Dim chkOut As CheckBox = Ctrl
                            Dim idx As Integer
                            idx = chkOut.TabIndex - 300
                            DMCard(NodeType.IOIdx).D_OUT.Status_B(idx) = chkOut.Checked

                            If chkOut.CheckState = CheckState.Unchecked Then
                                chkOut.BackColor = Color.LightSkyBlue
                            Else
                                chkOut.BackColor = Color.GreenYellow
                            End If
                        End If
                    Next
                End If
            End If
        Next
    End Sub

    Private Sub Button36_Click(sender As Object, e As EventArgs) Handles Button36.Click
        If PDData.RecipeLength >= 250 Then
            DMCard(NodeType.ServoIdx).AxisName(AxisIndex.B2A).SA_1.Drst = DMCard(NodeType.ServoIdx).AxisName(AxisIndex.B2A).POS_Param(2).Drst + (PDData.RecipeLength - 250) * ServoPulse - _
            (B2_Offset * ServoPulse)
        Else
            DMCard(NodeType.ServoIdx).AxisName(AxisIndex.B2A).SA_1.Drst = DMCard(NodeType.ServoIdx).AxisName(AxisIndex.B2A).POS_Param(2).Drst - Math.Abs(PDData.RecipeLength - 250) * ServoPulse + _
            (B2_Offset * ServoPulse)
        End If
    End Sub

    Private Sub Button39_Click(sender As Object, e As EventArgs) Handles Button39.Click
        If PDData.RecipeLength >= 250 Then
            DMCard(NodeType.ServoIdx).AxisName(AxisIndex.B3A).SA_1.Drst = DMCard(NodeType.ServoIdx).AxisName(AxisIndex.B3A).POS_Param(2).Drst + (PDData.RecipeLength - 250) * ServoPulse - _
            (B3_Offset * ServoPulse)
        Else
            DMCard(NodeType.ServoIdx).AxisName(AxisIndex.B3A).SA_1.Drst = DMCard(NodeType.ServoIdx).AxisName(AxisIndex.B3A).POS_Param(2).Drst - Math.Abs(PDData.RecipeLength - 250) * ServoPulse + _
            (B3_Offset * ServoPulse)
        End If
    End Sub
End Class