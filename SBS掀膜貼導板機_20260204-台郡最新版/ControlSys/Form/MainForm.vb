
Imports System.IO
Imports System.ComponentModel       'For BackgroundWorker
Imports System.Globalization
Imports System.Net.Sockets
Imports System.Threading.Tasks
Imports System.Threading
Imports System.Net
Imports System.Text
Imports System.IO.Ports
Imports EasyModbus
Public Class Mainform
    ''' <summary>
    ''' MainForm的顯示狀態
    ''' </summary>
    ''' <remarks></remarks>
    Private MainformShownState As Boolean
    Private ImgNo As Integer
    Public btnTSmaskFolderfg As Boolean
    Public btnManualVacuumfg As Boolean
    Public btnDoneManuallyfg As Boolean
    Dim Alpha As New AlphaParameters
    Public Op_Num As String
    Public ara() As String
    Public TcpClient As TcpClient
    Dim ServerStream As NetworkStream '為指定的Socket 建立NetworkStream 類別的新執行個體。
    Dim myBytes As Byte() '將檔案和資料緩衝區以非同步方式傳送至已連接的Socket 物件
    Public CMPForm_Open As Boolean '2022/08/24 Elliott




    Private Sub MainForm1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            lbl_Ver.Text = String.Format("Ver. {0}", My.Application.Info.Version.ToString)
            
            CreatFolder() '建立資料夾 
            Record.UpTime = Now '2014/7/18 紀錄程式啟動時間為現在

            LoadAllLanguage()       '2026/01/29 Elliott     改為一個檔案引入中文/英文/越文

            MainformShownState = True
            'LoadStepIni() '引入語言.ini檔內的步驟文字敘述       '2026/01/29 Elliott Mark
            'LoadScheduleShift() '引入班次資訊及前班次資訊
            ''MessageIniLoad() '引入各站錯誤訊息及解決方法
            ''
            ''ProductParam.Width = SmallWidth
            ''
            'UserPermission = 0 '使用權限為OP(最小權限)
            Initialize_DataGridView()   '初始化 DataGridView
            ''LoadLangIni()               '中英切換      '2026/01/29 Elliott Mark


            ''Timer1.Start() 'Timer1計時器啟動
            ''ActivationTimer.Start() 'ActivationTimer啟動
            ''
            ''************************************************************************
            ''Initail Motion Card and Find Node
            'Machine_Initial() '引入伺服、IO、及參數
            'If Software > 0 Then
            '    ComPortOpen()
            '    ComPortOpen1()  '2023/12/26 Elliott
            'End If
            ''TcpConnect() '20220722 Elliott

            ''B2電動缸
            'ModClient.IPAddress = "192.168.1.73"
            'ModClient.Port = "502"
            'ModClient.Connect()
            ''
            ''B3電動缸
            'ModClient2.IPAddress = "192.168.1.72"
            'ModClient2.Port = "502"
            'ModClient2.Connect()
            ''
            'Check.Beep = 1 '2022/11/11 Elliott
            'Check.SafeDoor = 1 '2022/11/11 Elliott

            'MainFormUIRead()    '2025/09/16 Elliott

            'Timer1.Start() 'Timer1計時器啟動
            'ActivationTimer.Start() 'ActivationTimer啟動

            'Run_State = 0
            'ShowUserLogDGView_AddData(DataGridView10, ToolStriplblUser.Text & "," & MsgBoxText(LangIndex, 86) & "," & Now) '顯示步驟紀錄
        Catch ex As Exception
            '
            MessageBox.Show(MsgBoxText(LangIndex, 4) & ControlChars.CrLf & "Error Message: " & ex.Message, "Error Message...", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Me.Close()
        End Try
    End Sub
    Public Sub MainFormUIRead()
        Num_Roll_Compare_Count.Value = F2_Roll_Compare_Count
        NumericUpDown2.Value = LoadCellRptCount '2023/04/12 Elliott
        DT_Timer.Enabled = True
        '指套撥料開or關
        If PDData.FingerLift = "True" Then
            Ckb_FingerLift.Checked = True
        Else
            Ckb_FingerLift.Checked = False
        End If
        '掀膜後重複真空檢知開or關
        If PDData.RepeatVacuum = "True" Then
            Ckb_RepeatVacuum.Checked = True
        Else
            Ckb_RepeatVacuum.Checked = False
        End If
        'LoadCell重量判定開or關
        If PDData.LoadCell_State = "True" Then
            Ckb_LoadCell.Checked = True
        Else
            Ckb_LoadCell.Checked = False
        End If
        'A1頂升開or關
        If A1Up = "True" Then
            Ckb_A1Up.Checked = True
        Else
            Ckb_A1Up.Checked = False
        End If
        'B11.B12建立真空是否需延遲
        If FuncFlag.VacuumDelay = "True" Then
            Ckb_VacuumDelay.Checked = True
        Else
            Ckb_VacuumDelay.Checked = False
        End If
        '第二種掀膜模式 2023/05/23 Elliott
        'If FuncFlag.Lift_Mylar2 = "True" Then
        '    Ckb_Lift_Mylar2.Checked = True
        'Else
        '    Ckb_Lift_Mylar2.Checked = False
        'End If
        'A1是否吹氣 2023/05/26 Elliott
        If FuncFlag.A1_Blow = "True" Then
            Ckb_A1_blow.Checked = True
        Else
            Ckb_A1_blow.Checked = False
        End If
        '掀膜模式 2023/05/24 Elliott
        Select Case FuncFlag.Lift_Mode
            Case 0
                RadioButton4.Checked = True
            Case 1
                RadioButton5.Checked = True
            Case 2
                RadioButton6.Checked = True
        End Select
        'A1吹氣時間 2023/05/26 Elliott
        NumUpDown_A1_blow.Value = A1_blow_Time

        Select Case FuncFlag.LineActive
            Case 0
                RadioButton1.Checked = True
            Case 1
                RadioButton2.Checked = True
            Case 2
                RadioButton3.Checked = True
        End Select
        '內部參數讀取
        NumericUpDown6.Value = ReadINI("System", "B3Offset", TempString, Filename)
        NumericUpDown5.Value = ReadINI("System", "B2Offset", TempString, Filename)
        NumericUpDown4.Value = ReadINI("System", "B3BackOffset", TempString, Filename)
        NumericUpDown3.Value = ReadINI("System", "B2BackOffset", TempString, Filename)
        NumericUpDown8.Value = ReadINI("System", "B2RepeatAmount", TempString, Filename)
        NumericUpDown7.Value = ReadINI("System", "B3RepeatAmount", TempString, Filename)
        NumericUpDown9.Value = ReadINI("LoadCell", "Maximum", TempString, Filename)
        NumericUpDown10.Value = ReadINI("LoadCell", "Minimum", TempString, Filename)
        NumericUpDown11.Value = ReadINI("LoadCell", "Time", TempString, Filename)
        NumericUpDown12.Value = ReadINI("System", "B2Press_Count", TempString, Filename) '2023/07/12 Elliott
        NumericUpDown13.Value = ReadINI("System", "B3Press_Count", TempString, Filename) '2023/07/12 Elliott
        NumericUpDown14.Value = ReadINI("System", "B2_Rolling_Forward_Compare_Count", TempString, Filename) '2023/10/16 Elliott
        NumericUpDown15.Value = ReadINI("System", "B3_Rolling_Forward_Compare_Count", TempString, Filename) '2023/10/16 Elliott
        NumericUpDown16.Value = ReadINI("System", "B2_Wheel_Count", TempString, Filename) '2023/10/16 Elliott
        NumericUpDown17.Value = ReadINI("System", "B3_Wheel_Count", TempString, Filename) '2023/10/16 Elliott
        NumericUpDown18.Value = ReadINI("System", "A1_WaitTime", TempString, Filename) '2024/04/22 Elliott
        Txt_Tape_Tight.Text = ReadINI("FSetting", "TapeTight", TempString, Filename)
        Txt_Tape_BackRoll.Text = ReadINI("FSetting", "TapeBackRoll", TempString, Filename)
        Txt_Tape_Roll.Text = ReadINI("FSetting", "TapeRoll", TempString, Filename)
        Txt_Tape_AddLength.Text = ReadINI("FSetting", "TapeAddLength", TempString, Filename)

        '自動復歸
        If FuncFlag.AutoRecover = True Then
            Ckb_AutoRecover.Checked = True
        Else
            Ckb_AutoRecover.Checked = False
        End If

        '2023/12/25 Elliott
        TextBox3.Text = ITV_B2_Value
        TextBox4.Text = ITV_B3_Value
        '*******************
        '2024/01/19 Elliott
        If Help_Press = True Then
            Ckb_Help_Press.Checked = True
        Else
            Ckb_Help_Press.Checked = False
        End If
        '*******************

        '2024/04/24 Elliott
        If Front_Vacuum_ByPass = True Then
            CheckBox5.Checked = True
        Else
            CheckBox5.Checked = False
        End If
        If Back_Vacuum_ByPass = True Then
            CheckBox4.Checked = True
        Else
            CheckBox4.Checked = False
        End If
        '*******************
        '2025/03/20 Elliott
        If Lift_Mylar_Error_Enable = True Then
            CheckBox8.Checked = True
        Else
            CheckBox8.Checked = False
        End If
        '*******************
        '2025/06/06 Elliott
        If Clean_Roll_Option_Temp = "True" Then
            CheckBox9.Checked = True
        Else
            CheckBox9.Checked = False
        End If
        '*******************
        '2025/06/17 Elliott
        If Paste_Press_Temp = "True" Then
            CheckBox10.Checked = True
        Else
            CheckBox10.Checked = False
        End If

        NumericUpDown19.Value = ReadINI("System", "Lift_Mylar_Error_Count_Compare", TempString, Filename)   '2025/04/07 Elliott
    End Sub
    Private Sub Mainform_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
        'MainformShownState = True 'MainForm顯示狀態為True
    End Sub

    Private Sub MainForm1_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        Try
            If e.CloseReason = CloseReason.UserClosing Then
                e.Cancel = True
                'Else
                ShowUserLogDGView_AddData(DataGridView10, ToolStriplblUser.Text & "," & MsgBoxText(LangIndex, 85) & "," & Now)
                ActivationRec.EndTime = Now
                ActivationRec.LastTime = ActivationRec.EndTime                                      '2021/04/29-2 Rex
                CreatFolder() '建立資料夾            '2021/07/01 Rex
                '2021/04/21 Rex
                RecordActivation()       '2021/04/22 Rex
                WriteINI("ActivationTime", "PrevWorkTime", Format(ActivationRec.PrevWorkTime, "0.###"), Filename)
                WriteINI("ActivationTime", "Schedule", ActivationRec.NowSchedule, Filename)
                WriteINI("ActivationTime", "IdleTime", Format((ActivationRec.IdleTime / 1000 / 60), "0.###"), Filename)
                WriteINI("ActivationTime", "AlarmPCTime", Format((ActivationRec.AlarmPCTime / 1000 / 60), "0.###"), Filename)
                WriteINI("ActivationTime", "AlarmCoatTime", Format((ActivationRec.AlarmCoatTime / 1000 / 60), "0.###"), Filename)
                WriteINI("ActivationTime", "AlarmCount", Record.AlarmCount, Filename)
                WriteINI("ActivationTime", "LastTime", ActivationRec.LastTime.ToString, Filename)   '2021/04/29-2 Rex
                WriteINI("ActivationTime", "FinishedAmount", PDData.FinishedAmount, Filename) '2022/11/22
                WriteINI("System", "F1_Roll_Count", F1Roll_Count, Filename) '2022/12/29
                WriteINI("System", "F2_Roll_Count", F2Roll_Count, Filename) '2022/12/29
                WriteINI("ActivationTime", "B2FinishedAmount", PDData.B2FinishedAmount, Filename) '2023/02/09
                WriteINI("ActivationTime", "B3FinishedAmount", PDData.B3FinishedAmount, Filename) '2023/02/09
                WriteINI("System", "F1_Total_Roll_Count", F1_Total_Roll_Count, Filename) '2023/02/24
                WriteINI("System", "F2_Total_Roll_Count", F2_Total_Roll_Count, Filename) '2023/02/24
                WriteINI("LoadCell", "Maximum", NumericUpDown9.Value, Filename)
                WriteINI("LoadCell", "Minimum", NumericUpDown10.Value, Filename)
                WriteINI("System", "A1_blow_Time", NumUpDown_A1_blow.Value, Filename) '2023/05/26
                'WriteINI("ActivationTime", "Yield", Record.WorkModCount(0).ToString, Filename)         '2021/05/05 Rex
                '******************************************************************
                Timer1.Enabled = False
                '2026/02/04 Elliott
                DT_Timer.Enabled = False
                ActivationTimer.Enabled = False
                '
                'For i As Integer = 0 To 1
                '    If ITVCom(i).SerialPort.IsOpen = True Then
                '        ITVCom(i).SendToCommT("SET 0")
                '        ITVCom(i).SerialPort.Close()
                '    End If
                'Next
                If Ckb_FingerLift.Checked = True Then
                    WriteINI("System", "FingerLift", "True", Filename)
                Else
                    WriteINI("System", "FingerLift", "False", Filename)
                End If
                If Ckb_RepeatVacuum.Checked = True Then
                    WriteINI("System", "RepeatVacuum", "True", Filename)
                Else
                    WriteINI("System", "RepeatVacuum", "False", Filename)
                End If
                If ModClient.Connected = True Then
                    ModClient.Disconnect()
                End If
                If ModClient2.Connected = True Then
                    ModClient2.Disconnect()
                End If
                If LoadCell.IsOpen Then LoadCell.Close()
                'LoadCell.Close()

                If gDMCExistCards <> 0 Then
                    If Software > 0 Then
                        Dim DO_B_num As Integer = (DMC.emIO_Type.RM64 * DMCard(NodeType.IOIdx).Num_OUT64 + DMC.emIO_Type.RM32 * DMCard(NodeType.IOIdx).Num_OUT32) - 1 '2020/09/21 Rex
                        For i As Integer = 0 To DO_B_num
                            DMCard(NodeType.IOIdx).D_OUT.Status_B(i) = False
                        Next
                        'For j As Integer = 0 To gDMCExistCards - 1
                        'DMCard(NodeType.ServoIdx).AxisName(AxisIndex.F1).cmdHoming()
                        'DMCard(NodeType.ServoIdx).AxisName(AxisIndex.F2).cmdHoming()

                        For i As Integer = 0 To AxisIndex.Total - 1
                            If Software = 2 Then
                                '關閉伺服馬達
                                DMCard(NodeType.ServoIdx).AxisName(i).chkSVON(0)

                            End If
                        Next
                        Run_State = 3
                        'IO_Thread.Abort()
                        Idle_Watch.Stop()
                        Main_Watch.Stop()
                        AlarmPC_Watch.Stop()
                        'Vision_Watch.Stop()
                        Main_Thread.Abort()
                        B_DMC_01_close()
                    End If
                End If
            End If
            End
        Catch ex As Exception
            Me.Close()
        End Try
    End Sub

#Region "Initialize DataGridView"
    ''' <summary>
    ''' 初始化DataGridView
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub Initialize_DataGridView()

        IniDataTable()
        'IniStepTable(DataGridView1, "A0")
        'IniStepTable(DataGridView2, "B45")
        'IniStepTable(DataGridView3, "C90")
        'IniStepTable(DataGridView7, "D135")

        'IniInputTable(DataGridView4, "A0")
        'IniInputTable(DataGridView5, "B45")
        'IniInputTable(DataGridView8, "C90")
        'IniInputTable(DataGridView9, "D135")


        IniStepTable(DGStep_MainRun, "MainRun")
        IniStepTable(DGStep_A1, "A1")
        IniStepTable(DGStep_A2, "A2")
        IniStepTable(DGStep_B11, "B11")
        IniStepTable(DGStep_B12, "B12")
        IniStepTable(DGStep_B3, "B3")
        IniStepTable(DGStep_B2, "B2")
        IniStepTable(DGStep_C1, "C1")
        IniStepTable(DGStep_C2, "C2")
        IniStepTable(DGStep_D1, "D1")
        IniStepTable(DGStep_D2, "D2")
        IniStepTable(DGStep_E1, "E1")
        IniStepTable(DGStep_E2, "E2")
        IniStepTable(DGStep_F1, "F1")
        IniStepTable(DGStep_F2, "F2")
        IniStepTable(DGStep_G1, "G1")
        IniStepTable(DGStep_G2, "G2")
        IniStepTable(DGStep_B5, "B5")
        IniStepTable(DGStep_B4, "B4")


        IniInputTable(DGInput_A1, "A1")
        IniInputTable(DGInput_A2, "A2")
        IniInputTable(DGInput_B11, "B11")
        IniInputTable(DGInput_B12, "B12")
        IniInputTable(DGInput_B3, "B3")
        IniInputTable(DGInput_B2, "B2")
        IniInputTable(DGInput_C1, "C1")
        IniInputTable(DGInput_C2, "C2")
        IniInputTable(DGInput_D1, "D1")
        IniInputTable(DGInput_D2, "D2")
        IniInputTable(DGInput_E1, "E1")
        IniInputTable(DGInput_E2, "E2")
        IniInputTable(DGInput_F1, "F1")
        IniInputTable(DGInput_F2, "F2")
        IniInputTable(DGInput_G1, "G1")
        IniInputTable(DGInput_G2, "G2")
        IniInputTable(DGInput_B5, "B5")
        IniInputTable(DGInput_B4, "B4")
    End Sub
    Private Sub IniStepTable(ByVal ShowDGView As DataGridView, ByVal Zone As String)
        Dim Row As Integer = 0
        Select Case Zone
            'Case "MainRun"
            '    Row = 0
            'Case "A1"
            '    Row = 1
            'Case "A2"
            '    Row = 2
            'Case "A3"
            '    Row = 3
        End Select

        With ShowDGView
            '.Height = 149
            '.Width = 546
            .Rows.Clear() '清除表格資料
            .ReadOnly = True '儲存格唯讀
            .ColumnCount = 4 '設定資料行數目
            .RowCount = Row + 1 '設定資料列數目
            .RowHeadersVisible = False
            .RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders '固定寬度
            .RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single

            .AllowUserToResizeColumns = False '不可調整資料行的大小
            .AllowUserToResizeRows = False '不可調整資料列的大小
            .Columns(0).Width = 70 '設定資料行寬度            
            .Columns(1).Width = 80
            .Columns(2).Width = 580
            .Columns(3).Width = 80

            For i As Integer = 0 To Row
                .Rows(i).Height = 30
            Next

            For i As Integer = 0 To 3
                .Columns(i).SortMode = DataGridViewColumnSortMode.NotSortable
                .Columns(i).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
                .Columns(i).HeaderCell.Style.Font = New Font("Arial", 12, FontStyle.Bold)

                For j As Integer = 0 To Row
                    .Item(i, j).Style.Alignment = DataGridViewContentAlignment.MiddleCenter
                    .Item(i, j).Style.Font = New Font("Arial", 10, FontStyle.Regular)
                Next

            Next

            .Columns(0).HeaderText = "站號"
            .Columns(1).HeaderText = "Run_Step"
            .Columns(2).HeaderText = "動作內容"
            .Columns(3).HeaderText = "Err_Step"

            For i As Integer = 0 To Row
                '.Item(0, i).Value = Zone & i + 1
                .Item(0, i).Value = Zone
            Next

        End With

    End Sub

    Private Sub IniDataTable()
        ''動作log資料
        With DataGridView6
            '.Height = 625
            '.Width = 765
            .Rows.Clear()
            .ColumnCount = 3
            .Columns(0).HeaderText = "Station"
            .Columns(1).HeaderText = "History Log"
            .Columns(2).HeaderText = "Time"
            .Columns(0).Width = 120 '設定資料行寬度
            .Columns(1).Width = 540
            .Columns(2).Width = 200
            .ReadOnly = True
            .RowHeadersVisible = False
            .AllowUserToResizeColumns = False '不可調整資料行的大小
            .AllowUserToResizeRows = False '不可調整資料列的大小
            .RowsDefaultCellStyle.Font = New Font("Arial", 10, FontStyle.Regular)
            For i As Integer = 0 To 2
                .Columns(i).SortMode = DataGridViewColumnSortMode.NotSortable
                .Columns(i).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
                .Columns(i).HeaderCell.Style.Font = New Font("Arial", 12, FontStyle.Bold)
            Next
        End With

        '顯示操作者的工號及操作紀錄
        With DataGridView10
            .Rows.Clear()
            .ColumnCount = 3
            .Columns(0).HeaderText = "操作者:工號"
            .Columns(1).HeaderText = "操作紀錄"
            .Columns(2).HeaderText = "時間"
            .Columns(0).Width = 120 '設定資料行寬度
            .Columns(1).Width = 540
            .Columns(2).Width = 200
            .ReadOnly = True
            .RowHeadersVisible = False
            .AllowUserToResizeColumns = False '不可調整資料行的大小
            .AllowUserToResizeRows = False '不可調整資料列的大小
            .RowsDefaultCellStyle.Font = New Font("Arial", 10, FontStyle.Regular)
            For i As Integer = 0 To 2
                .Columns(i).SortMode = DataGridViewColumnSortMode.NotSortable
                .Columns(i).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
                .Columns(i).HeaderCell.Style.Font = New Font("Arial", 12, FontStyle.Bold)
            Next
        End With


    End Sub

    Private Sub IniXMLTable(ByVal ShowDGView As DataGridView)

        With ShowDGView
            .Height = 150
            .Width = 700
            .Rows.Clear() '清除表格資料
            .ReadOnly = True '儲存格唯讀
            .ColumnCount = 6 '設定資料行數目
            .RowCount = 5 '設定資料列數目
            .RowHeadersVisible = False
            .RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders '固定寬度
            .RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single
            .AllowUserToResizeColumns = False '不可調整資料行的大小
            .AllowUserToResizeRows = False '不可調整資料列的大小

            For i As Integer = 0 To 3
                .Columns(2 * i).Width = 30 '設定資料行寬度
                .Columns(2 * i + 1).Width = 220
                .Columns(2 * i).HeaderText = "No."
                .Columns(2 * i + 1).HeaderText = "Item"
            Next

            For i As Integer = 0 To 4
                .Rows(i).Height = 20
            Next

            For i As Integer = 0 To 7
                .Columns(i).SortMode = DataGridViewColumnSortMode.NotSortable
                .Columns(i).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
                .Columns(i).HeaderCell.Style.Font = New Font("Arial", 8, FontStyle.Bold)

                For j As Integer = 0 To 4
                    .Item(i, j).Style.Alignment = DataGridViewContentAlignment.MiddleLeft
                    .Item(i, j).Style.Font = New Font("Arial", 8, FontStyle.Regular)
                Next

            Next

            'InputStateLoad(ShowDGView, Zone)

        End With

    End Sub


    Private Sub IniInputTable(ByVal ShowDGView As DataGridView, ByVal Zone As String)

        With ShowDGView
            .Height = 246
            .Width = 1200
            .Rows.Clear() '清除表格資料
            .ReadOnly = True '儲存格唯讀
            .ColumnCount = 6 '設定資料行數目
            .RowCount = 8 '設定資料列數目
            .RowHeadersVisible = False
            .RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders '固定寬度
            .RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single
            .AllowUserToResizeColumns = False '不可調整資料行的大小
            .AllowUserToResizeRows = False '不可調整資料列的大小

            For i As Integer = 0 To 2
                .Columns(2 * i).Width = 30 '設定資料行寬度
                .Columns(2 * i + 1).Width = 220
                .Columns(2 * i).HeaderText = "No."
                .Columns(2 * i + 1).HeaderText = "Item"
            Next

            For i As Integer = 0 To 7
                .Rows(i).Height = 20
            Next

            For i As Integer = 0 To 5
                .Columns(i).SortMode = DataGridViewColumnSortMode.NotSortable
                .Columns(i).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleLeft
                .Columns(i).HeaderCell.Style.Font = New Font("Arial", 8, FontStyle.Bold)

                For j As Integer = 0 To 7
                    .Item(i, j).Style.Alignment = DataGridViewContentAlignment.MiddleLeft
                    .Item(i, j).Style.Font = New Font("Arial", 8, FontStyle.Regular)
                Next

            Next

            InputStateLoad(ShowDGView, Zone)

        End With

    End Sub
#End Region

    Public row As Integer = 8

    Public Sub InputStateLoad(ByVal ShowDGView As DataGridView, ByVal Zone As String)
        Dim ChangeColumn As Integer = 0
        Dim bufString As String = ""
        Dim bufString2 As String = ""
        Dim IO_items As Integer = 160
        Dim fields1(), fields3() As String
        Dim fields2(IO_items) As String

        bufString = ReadINI("Input", Zone, bufString, Filename)
        fields1 = Split(bufString, ",")

        For i As Integer = 1 To IO_items
            bufString2 = "Check1" & "(" + Trim(i - 1) + ")"
            fields2(i - 1) = ReadINI("IO_Form_IN", bufString2, fields2(i - 1), Ch_Filename)
            fields3 = Split(fields2(i - 1), " ")
            fields2(i - 1) = fields3(1)

        Next

        For i As Integer = 0 To fields1.Length - 1

            Select Case i
                Case row * ChangeColumn To row * (ChangeColumn + 1) - 1
                    ShowDGView.Item(ChangeColumn * 2, i - row * ChangeColumn).Value = fields1(i)
                    ShowDGView.Item(ChangeColumn, i - row * ChangeColumn).Style.Alignment = DataGridViewContentAlignment.MiddleLeft
                    For j As Integer = 1 To IO_items
                        If fields1(i) = j - 1 Then
                            ShowDGView.Item(ChangeColumn * 2 + 1, i - row * ChangeColumn).Value = fields2(j - 1)
                        End If
                    Next
                    If i = row * (ChangeColumn + 1) - 1 Then
                        ChangeColumn = ChangeColumn + 1
                    End If

            End Select

        Next

    End Sub
    Public Sub Input_DataGridView(ByVal ShowDGView As DataGridView)  '20190502 Aruti add

        For i As Integer = 0 To 2
            For j As Integer = 0 To row - 1
                If Not ShowDGView.Item(i * 2, j).Value = Nothing Then

                    For k As Integer = 0 To 192
                        If ShowDGView.Item(i * 2, j).Value = k Then
                            If DMCard(0).D_IN.Status_B(k) = True Then
                                ShowDGView.Item(i * 2, j).Style.BackColor = Color.LawnGreen
                            Else
                                ShowDGView.Item(i * 2, j).Style.BackColor = Color.Pink
                            End If
                        End If
                    Next
                End If
            Next
        Next

        ShowDGView.ClearSelection()

    End Sub

    Public Sub ShowStepLogDGView_AddData(ByVal ShowDGView As DataGridView, ByVal bufData As String)
        Dim bufResult() As String
        ShowDGView.Font = New Font("Arial", 8, FontStyle.Regular)
        bufResult = Split(bufData, ",")
        ShowDGView.Rows.Add(bufResult)
        DataGridView6.FirstDisplayedScrollingRowIndex = DataGridView6.Rows.Count - 1 '2022/04/28
        If StepLogSavePath = "" Then
            StepLog_WriteToFile(AppPath & "\Record\" & Now.Year & "\" & IIf(Now.Month.ToString.Length = 2, Now.Month, "0" & Now.Month) & "\" & StepLogFileName, bufResult)
        Else
            StepLog_WriteToFile(StepLogSavePath & "\Record\" & Now.Year & "\" & IIf(Now.Month.ToString.Length = 2, Now.Month, "0" & Now.Month) & "\" & StepLogFileName, bufResult)
        End If
    End Sub
    Public Sub ShowUserLogDGView_AddData(ByVal ShowDGView As DataGridView, ByVal bufData As String)
        Dim bufResult() As String
        ShowDGView.Font = New Font("Arial", 8, FontStyle.Regular)
        bufResult = Split(bufData, ",")
        ShowDGView.Rows.Add(bufResult)
        DataGridView10.FirstDisplayedScrollingRowIndex = DataGridView10.Rows.Count - 1
        If UserLogSavePath = "" Then
            UserLog_WriteToFile(AppPath & "\UserLog\" & Now.Year & "\" & IIf(Now.Month.ToString.Length = 2, Now.Month, "0" & Now.Month) & "\" & UserLogFileName, bufResult)
        Else
            UserLog_WriteToFile(UserLogSavePath & "\UserLog\" & Now.Year & "\" & IIf(Now.Month.ToString.Length = 2, Now.Month, "0" & Now.Month) & "\" & UserLogFileName, bufResult)
        End If

    End Sub

    Private Sub ToolStripBtnUser_Click(sender As Object, e As EventArgs) Handles ToolStripBtnUser.Click
        '2026/01/30 Elliott
        If UserPermission = 1 Or UserPermission = 2 Or UserPermission = 4 Then
            UserPermission = 0
            ToolStriplblUser.Text = "OP"
            ToolStripBtnUser.Image = System.Drawing.Image.FromFile(AppPath & "\User\Picture\" & "OP.PNG")
            ShowUserLogDGView_AddData(DataGridView10, ToolStriplblUser.Text & "," & MsgBoxText(0, 82) & "OP" & "," & Now)
            Exit Sub
        End If
        '*******************
        ShowUserLogDGView_AddData(DataGridView10, ToolStriplblUser.Text & "," & MsgBoxText(LangIndex, 8) & "," & Now)
        UserForm.ShowDialog()
    End Sub

    Private Sub ToolStripbtnCMP_Click(sender As Object, e As EventArgs) Handles ToolStripbtnCMP.Click
        Dim ErrState As Boolean = False
        If UserPermission = 1 Or UserPermission = 2 Then
            If MainRun.Run_Step = 996 Then
                If MessageBox.Show("進入控制位置設定頁面，汽缸皆會歸至原點，確認是否執行!?", MsgBoxText(LangIndex, 1), MessageBoxButtons.YesNo, MessageBoxIcon.Information) = Windows.Forms.DialogResult.Yes Then '2014/6/26
                    For i As Integer = 0 To gDMCExistCards - 1
                        If MainRun.Run_Step > 900 Then
                            ErrState = True
                        End If
                    Next
                    If ErrState = True Or FuncFlag.StopClick = True Then
                        If UserPermission = 1 Or UserPermission = 2 Then
                            CMP_Form.Show()
                            ShowUserLogDGView_AddData(DataGridView10, ToolStriplblUser.Text & "," & MsgBoxText(LangIndex, 70) & "," & Now)
                            'Timer1.Enabled = False
                            'DT_Timer.Enabled = False
                            'MainRun.Error_Step = MainRun.Run_Step
                            'MainRun.Run_Step = -70
                            FuncFlag.CMPForm = True
                        Else
                            Exit Sub
                        End If
                    End If
                End If
            Else
                MessageBox.Show("請先按下停止按鈕，再進入控制位置設定頁面!", "步驟錯誤!", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        Else
            MessageBox.Show("請先登入工程師權限，再進入控制位置設定頁面!", "權限不足!", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub ToolStripbtnIO_Click(sender As Object, e As EventArgs) Handles ToolStripbtnIO.Click
        If MessageBox.Show(MsgBoxText(LangIndex, 7), MsgBoxText(LangIndex, 1), MessageBoxButtons.YesNo, MessageBoxIcon.Information) = Windows.Forms.DialogResult.Yes Then '2014/6/26
            If MainRun.Run_Step = 994 Or MainRun.Run_Step = 996 Or MainRun.Run_Step = 1000 Then
                ShowUserLogDGView_AddData(DataGridView10, ToolStriplblUser.Text & "," & MsgBoxText(LangIndex, 83) & "," & Now)
                TestIO_Form.Show()
            End If
        End If
    End Sub

    Private Sub ToolStripBtnTowerSetup_Click(sender As Object, e As EventArgs) Handles ToolStripBtnTowerSetup.Click
        If MainRun.Run_Step = 994 Or MainRun.Run_Step = 996 Or MainRun.Run_Step = 1000 Then
            ShowUserLogDGView_AddData(DataGridView10, ToolStriplblUser.Text & "," & MsgBoxText(LangIndex, 84) & "," & Now)
            SignalTower.Show()
        End If
    End Sub

    Private Sub ToolStripbtnExit_Click(sender As Object, e As EventArgs) Handles ToolStripbtnExit.Click
        If MessageBox.Show(MsgBoxText(LangIndex, 2), MsgBoxText(LangIndex, 1), MessageBoxButtons.YesNo, MessageBoxIcon.Information) = Windows.Forms.DialogResult.Yes Then
            If FuncFlag.CloseForm = True Then
                FuncFlag.ExitForm = True
                ShowUserLogDGView_AddData(DataGridView10, ToolStriplblUser.Text & "," & MsgBoxText(LangIndex, 87) & "," & Now)
                Me.Close()
            End If

        Else
            Exit Sub
        End If
    End Sub



    Private Sub btn_Start_Click(sender As Object, e As EventArgs) Handles btn_Start.Click

        ShowUserLogDGView_AddData(DataGridView10, ToolStriplblUser.Text & "," & MsgBoxText(LangIndex, 73) & "," & Now)
        'Run_State = 1
        FuncFlag.StartClick = True

    End Sub

    Private Sub btn_Stop_Click(sender As Object, e As EventArgs) Handles btn_Stop.Click
        'MainRun.Run_Step = 996
        FuncFlag.StopClick = True
        FuncFlag.CloseForm = True
        ShowUserLogDGView_AddData(DataGridView10, ToolStriplblUser.Text & "," & MsgBoxText(LangIndex, 74) & "," & Now)
        'Run_State = 3 '(0=Idle, 1=Run, 2=Alarm, 3=Stop, 4=recover, 5=Retest)

        DMCard(NodeType.IOIdx).D_OUT.Status_B(8) = False 'A1入料區料匣馬達正轉 DO_08 OFF
        DMCard(NodeType.IOIdx).D_OUT.Status_B(9) = False 'A1入料區料匣馬達反轉 DO_09 OFF
        DMCard(NodeType.IOIdx).D_OUT.Status_B(77) = False 'C2右導板馬達正轉 DO_77 OFF
        DMCard(NodeType.IOIdx).D_OUT.Status_B(78) = False 'C2右導板馬達反轉 DO_78 OFF
        DMCard(NodeType.IOIdx).D_OUT.Status_B(93) = False 'B4右成品料匣馬達正轉 DO_93 OFF
        DMCard(NodeType.IOIdx).D_OUT.Status_B(94) = False 'B4右成品料匣馬達反轉 DO_94 OFF
        DMCard(NodeType.IOIdx).D_OUT.Status_B(100) = False 'G2右隔板料匣馬達正轉 DO_100 OFF
        DMCard(NodeType.IOIdx).D_OUT.Status_B(101) = False 'G2右隔板料匣馬達反轉 DO_101 OFF
        DMCard(NodeType.IOIdx).D_OUT.Status_B(33) = False 'C1左導板馬達正轉 DO_33 OFF
        DMCard(NodeType.IOIdx).D_OUT.Status_B(34) = False 'C1左導板馬達反轉 DO_34 OFF
        DMCard(NodeType.IOIdx).D_OUT.Status_B(49) = False 'B5左成品料匣馬達正轉 DO_49 OFF
        DMCard(NodeType.IOIdx).D_OUT.Status_B(50) = False 'B5左成品料匣馬達反轉 DO_50 OFF
        DMCard(NodeType.IOIdx).D_OUT.Status_B(56) = False 'G1左隔板料匣馬達正轉 DO_56 OFF
        DMCard(NodeType.IOIdx).D_OUT.Status_B(57) = False 'G1左隔板料匣馬達反轉 DO_57 OFF

        DMCard(NodeType.IOIdx).D_OUT.Status_B(28) = False 'D1右導板抖料
        DMCard(NodeType.IOIdx).D_OUT.Status_B(72) = False 'D2左導板抖料
        DMCard(NodeType.IOIdx).D_OUT.Status_B(19) = False 'B11右產品抖料
        DMCard(NodeType.IOIdx).D_OUT.Status_B(67) = False 'B12左產品抖料
        'btn_reset.Enabled = True
    End Sub

    Private Sub btn_recover_Click(sender As Object, e As EventArgs) Handles btn_recover.Click
        ShowUserLogDGView_AddData(DataGridView10, ToolStriplblUser.Text & "," & MsgBoxText(LangIndex, 75) & "," & Now)
        'Run_State = 4 '(0=Idle, 1=Run, 2=Alarm, 3=Stop, 4=recover, 5=Retest)
        EmgRecover = True
        FuncFlag.CloseForm = False
        LblSlove.Text = "解決方法"
        LblMessage.Text = "錯誤訊息"
        LblMessage3.Text = "錯誤訊息"
        LblStation.Text = "站別"
        LblStation3.Text = "站別"
        PictureBox4.Image = Nothing
        PictureBox2.Image = Nothing

        'If A1.Run_Step = 999 Or A2.Run_Step = 999 Or B11.Run_Step = 999 Or _
        '    B3.Run_Step = 999 Or C1.Run_Step = 999 Or D1.Run_Step = 999 Or _
        '    E1.Run_Step = 999 Or F1.Run_Step = 999 Or G1.Run_Step = 999 Or _
        '    B5.Run_Step = 999 Or B12.Run_Step = 999 Or B2.Run_Step = 999 Or _
        '    C2.Run_Step = 999 Or D2.Run_Step = 999 Or E2.Run_Step = 999 Or _
        '    F2.Run_Step = 999 Or G2.Run_Step = 999 Or B4.Run_Step = 999 Then
        '    FuncFlag.ResetClick = True
        'End If
        FuncFlag.ResetClick = True

        DMCard(NodeType.IOIdx).D_OUT.Status_B(6) = False

    End Sub

    Private Sub btnOneStep_KeyUp(sender As Object, e As KeyEventArgs) Handles btnOneStep.KeyUp
        MainRun.Run_Step = 10
        If Run_State = 1 Then
            FuncFlag.StepTrig = True
        End If
    End Sub

    'Private Sub btnOneStep_MouseUp(sender As Object, e As MouseEventArgs) Handles btnOneStep.MouseUp
    '    Run_State = 1
    '    'MainRun.Run_Step = 10
    '    If Run_State = 1 Then
    '        FuncFlag.StepTrig = True
    '    End If
    'End Sub

    Private Sub Mainform_Cht_CheckedChanged(sender As Object, e As EventArgs) Handles Mainform_Cht.CheckedChanged
        If Mainform_Cht.Checked = True Then
            LangIndex = 0
        ElseIf Mainform_Eng.Checked = True Then
            LangIndex = 1
        Else
            LangIndex = 2

        End If
        Try
            If FuncFlag.LangIniLoaded = True Then
                SwitchLanguage(LangIndex)
            End If
            UpdateListViewLanguage()        '2026/01/30 Elliott
        Catch ex As Exception

        End Try
    End Sub

    Private Sub Mainform_AutoRun_CheckedChanged(sender As Object, e As EventArgs) Handles Mainform_AutoRun.CheckedChanged
        If MainformShownState = True Then
            If Mainform_AutoRun.Checked = True Then
                FuncFlag.RunMode = Flag.CtrlType.AutoRun
                btnOneStep.Enabled = False
                btnOneStep.Visible = False
            Else
                FuncFlag.RunMode = Flag.CtrlType.StepRun
                btnOneStep.Enabled = True
                btnOneStep.Visible = True
            End If
        End If
    End Sub

    Private Sub chk_DispXML_CheckedChanged(sender As Object, e As EventArgs) Handles chk_DispXML.CheckedChanged
        If chk_DispXML.Checked = True Then
            FuncFlag.DispXML = True
        Else
            FuncFlag.DispXML = False
        End If
    End Sub

    Private Sub chkCodeManual_CheckedChanged(sender As Object, e As EventArgs) Handles chkCodeManual.CheckedChanged
        If chkCodeManual.Checked = True Then
            FuncFlag.EnableKeyIn2D = True
        Else
            FuncFlag.EnableKeyIn2D = False
        End If
        '2018/05/14
        WriteINI("System", "CodeKeyinEnable", FuncFlag.EnableKeyIn2D, Filename)
    End Sub


    Private Sub chkBeep_CheckedChanged(sender As Object, e As EventArgs) Handles chkBeep.CheckedChanged
        If MainformShownState = True Then
            If chkBeep.Checked = True Then
                Check.Beep = 1
                ShowUserLogDGView_AddData(DataGridView10, ToolStriplblUser.Text & "," & MsgBoxText(LangIndex, 101) & "," & Now)
            Else
                Check.Beep = 0
                ShowUserLogDGView_AddData(DataGridView10, ToolStriplblUser.Text & "," & MsgBoxText(LangIndex, 102) & "," & Now)
            End If
        End If
    End Sub

    Private Sub chkDoor_CheckedChanged(sender As Object, e As EventArgs) Handles chkDoor.CheckedChanged
        If MainformShownState = True Then
            If chkDoor.Checked = True Then
                Check.SafeDoor = 1
                ShowUserLogDGView_AddData(DataGridView10, ToolStriplblUser.Text & "," & MsgBoxText(LangIndex, 103) & "," & Now)
            Else
                Check.SafeDoor = 0
                ShowUserLogDGView_AddData(DataGridView10, ToolStriplblUser.Text & "," & MsgBoxText(LangIndex, 104) & "," & Now)
            End If
        End If
    End Sub


    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick

        '2023/12/20 Elliott
        Label68.Text = "B3.Now_Runing = " + B3.Now_Runing.ToString
        Label69.Text = "B3.Finished = " + B3.Finished.ToString
        Label70.Text = "B2.Now_Runing = " + B2.Now_Runing.ToString
        Label71.Text = "B2.Finished = " + B2.Finished.ToString
        Label78.Text = RunState
        '******************

        TextBox1.Text = TotalCostTime / 10 & "秒" & " &  " & Format(TotalCostTime / 10 / 60, "#.0") & "分"
        TextBox5.Text = TotalWorkTime / 10 & "秒" & " &  " & Format(TotalWorkTime / 10 / 60, "#.0") & "分"   '2025/04/07 Elliott
        Label45.Text = MoveDis
        'Label45.Text = Run_State
        TextBox2.Text = LoadCellsubtract
        txt_LotID.Text = LoadCellPreData
        txt_Op.Text = LoadCellAftData

        Label62.Text = F1_Total_Roll_Count '2023/09/26 Elliott
        Label63.Text = F2_Total_Roll_Count '2023/09/26 Elliott

        If PDData.RecipeWeight <> 0 Then
            txt_wksum.Text = LoadCellData & " 約等於 " & CInt(LoadCellData / PDData.RecipeWeight) & " 片"
        Else
            txt_wksum.Text = LoadCellData
        End If
        If Val(txt_wksum.Text) >= 60000 Then
            Dim a As Integer = 65535 - Val(txt_wksum.Text)
            txt_wksum.Text = CStr(a)
        End If

        Label37.Text = PDData.FinishedAmount & "片"
        txt_B11CostTime.Text = (B11CostTime / 10) & "秒"
        txt_B12CostTime.Text = (B12CostTime / 10) & "秒"
        Dim ErrState As Boolean = False
        'Dim MsgStr As String
        Timer1.Enabled = False
        T(995).SOT = True '權限於5分鐘切回OP模式 '2018/04/11
        If UserPermission <> 0 Then
            If UserPermission <> 3 Then
                If T(995).Count > (CInt(numPermissionTime.Value) * 600) Then
                    T(995).Count = 0            '2018/06/27
                    ToolStriplblUser.Text = "OP"
                    UserPermission = 3
                    ShowUserLogDGView_AddData(DataGridView10, ToolStriplblUser.Text & "," & MsgBoxText(LangIndex, 81) & "," & Now)
                    chkBeep.Checked = True      '2026/02/04 Elliott
                End If
            End If
        End If

        '2026/02/04 Elliott
        If Beep_Stop_5_Min = True Then
            Beep_Stop_5_Min = False
            chkBeep.Checked = False
        End If
        If chkBeep.Checked = False Then
            If T(878).SOT = False Then T(878).SOT = True
        Else
            If T(878).SOT = True Then T(878).SOT = False
        End If
        If T(878).Count > 3000 Then
            T(878).Count = 0
            chkBeep.Checked = True
        End If
        If Beep_ReChk = True Then
            Beep_ReChk = False
            chkBeep.Checked = True
        End If
        '


        If Finished_Work = True And Not_TakeOut_Product = True Then
            '2026/01/27 Elliott Mark
            'If MessageBox.Show("整批產品已完成，請將成品取出！", MsgBoxText(LangIndex, 1), MessageBoxButtons.OK, MessageBoxIcon.Warning) = Windows.Forms.DialogResult.OK Then
            Finished_Work = False
            Not_TakeOut_Product = False
            'End If
        End If
        'LoadCell傳值指令
        If Software > 0 Then    '2026/01/30 Elliott
            If LoadCell.IsOpen = True Then
                '2024/03/01 Elliott
                If LoadCell_Zero_ini = False Then
                    LoadCell_Zero_ini = True
                    ReturnToZero()
                End If
                '******************
                SendToLoadCell() '傳送取值指令至LoadCell
            End If
        End If
        If FuncFlag.A1ClapBoardMode = 1 Then
            VCByPass.Checked = True
        End If
        ''安全門開啟時不能做任何動作
        If Run_State = 0 Then
            Btn_AddGuides.Enabled = True
        Else
            Btn_AddGuides.Enabled = False
        End If
        If Check.SafeDoor = 1 Then
            If DMCard(NodeType.IOIdx).D_IN.Status_B(137) = False Or DMCard(NodeType.IOIdx).D_IN.Status_B(138) = False Or _
                    DMCard(NodeType.IOIdx).D_IN.Status_B(139) = False Or DMCard(NodeType.IOIdx).D_IN.Status_B(140) = False Or _
                    DMCard(NodeType.IOIdx).D_IN.Status_B(141) = False Or DMCard(NodeType.IOIdx).D_IN.Status_B(142) = False Or _
                       DMCard(NodeType.IOIdx).D_IN.Status_B(143) = False Then
                btn_recover.Enabled = False
                DMCard(NodeType.IOIdx).D_IN.Status_B(0) = False 'DI00 啟動鈕
                DMCard(NodeType.IOIdx).D_IN.Status_B(1) = False 'DI01 復歸鈕
                DMCard(NodeType.IOIdx).D_IN.Status_B(2) = False 'DI02 停止鈕
            Else
                btn_recover.Enabled = True
            End If
        Else
            btn_recover.Enabled = True
        End If
        '舊的控制設定判斷
        'If MainRun.Run_Step <> 0 Then
        '    ToolStripbtnCMP.Enabled = True
        'Else
        '    ToolStripbtnCMP.Enabled = False
        'End If


        '2023/03/24 Elliott 按下實體復歸鍵後清除異常訊息頁面資訊
        If Software > 0 Then    '2026/01/30 Elliott
            If DMCard(NodeType.IOIdx).D_IN.Status_B(1) = True Then
                LblSlove.Text = "解決方法"
                LblMessage.Text = "錯誤訊息"
                LblStation.Text = "站別"
                PictureBox4.Image = Nothing
                PictureBox2.Image = Nothing
            End If
        End If
        If Software > 0 Then    '2026/01/30 Elliott
            RunStep_DataGridView()      '顯示各站動作

            Input_DataGridView(DGInput_A1)
            Input_DataGridView(DGInput_A2)
            Input_DataGridView(DGInput_B11)
            Input_DataGridView(DGInput_B12)
            Input_DataGridView(DGInput_B2)
            Input_DataGridView(DGInput_B3)
            Input_DataGridView(DGInput_B4)
            Input_DataGridView(DGInput_B5)
            Input_DataGridView(DGInput_C1)
            Input_DataGridView(DGInput_C2)
            Input_DataGridView(DGInput_D1)
            Input_DataGridView(DGInput_D2)
            Input_DataGridView(DGInput_E1)
            Input_DataGridView(DGInput_E2)
            Input_DataGridView(DGInput_F1)
            Input_DataGridView(DGInput_F2)
            Input_DataGridView(DGInput_G1)
            Input_DataGridView(DGInput_G2)
        End If

        Select Case MainRun.Run_Step
            Case -100
                TextBox15.Text = Main_Step(1 + (LangIndex * 2), Math.Abs(MainRun.Run_Step))
                TextBox15.ForeColor = Color.Black
                TextBox15.BackColor = Color.Pink

            Case -99
                If A1.Run_Step = 999 Or A2.Run_Step = 999 Or B11.Run_Step = 999 Or _
                     B3.Run_Step = 999 Or C1.Run_Step = 999 Or D1.Run_Step = 999 Or _
                     E1.Run_Step = 999 Or F1.Run_Step = 999 Or G1.Run_Step = 999 Or _
                     B5.Run_Step = 999 Or B12.Run_Step = 999 Or B2.Run_Step = 999 Or _
                     C2.Run_Step = 999 Or D2.Run_Step = 999 Or E2.Run_Step = 999 Or _
                     F2.Run_Step = 999 Or G2.Run_Step = 999 Or B4.Run_Step = 999 Then
                    TextBox15.ForeColor = Color.Black
                    TextBox15.BackColor = Color.Pink
                    TextBox15.Text = Main_Step(0 + (LangIndex * 2), 990)
                    If AlarmPC_Watch.IsRunning = False Then AlarmPC_Watch.Start()
                Else
                    TextBox15.Text = Main_Step(1 + (LangIndex * 2), Math.Abs(MainRun.Run_Step))
                    TextBox15.ForeColor = Color.Black
                    TextBox15.BackColor = Color.Pink
                    If AlarmPC_Watch.IsRunning = True Then AlarmPC_Watch.Stop()
                End If
                'Case -80
                'TextBox15.Text = "Check Line_Movin_X Axis Drive"
                'TextBox15.ForeColor = Color.Black
                'TextBox15.BackColor = Color.Pink

            Case 0
                TextBox15.Text = Main_Step(0 + (LangIndex * 2), Math.Abs(MainRun.Run_Step))
                TextBox15.ForeColor = Color.Black
                TextBox15.BackColor = Color.Yellow

            Case 10 To 180, 1, -90

                If A1.Run_Step = 999 Or A2.Run_Step = 999 Or B11.Run_Step = 999 Or _
                     B3.Run_Step = 999 Or C1.Run_Step = 999 Or D1.Run_Step = 999 Or _
                     E1.Run_Step = 999 Or F1.Run_Step = 999 Or G1.Run_Step = 999 Or _
                     B5.Run_Step = 999 Or B12.Run_Step = 999 Or B2.Run_Step = 999 Or _
                     C2.Run_Step = 999 Or D2.Run_Step = 999 Or E2.Run_Step = 999 Or _
                     F2.Run_Step = 999 Or G2.Run_Step = 999 Or B4.Run_Step = 999 Then
                    TextBox15.ForeColor = Color.Black
                    TextBox15.BackColor = Color.Pink
                    TextBox15.Text = Main_Step(0 + (LangIndex * 2), 990)
                    If AlarmPC_Watch.IsRunning = False Then AlarmPC_Watch.Start()
                Else
                    TextBox15.Text = Main_Step(0 + (LangIndex * 2), Math.Abs(MainRun.Run_Step))
                    TextBox15.ForeColor = Color.Black
                    TextBox15.BackColor = Color.LightGreen
                    If AlarmPC_Watch.IsRunning = True Then AlarmPC_Watch.Stop()
                End If

            Case 995
                TextBox15.ForeColor = Color.Black
                TextBox15.BackColor = Color.Pink
                'TextBox15.Text = "[ " & MainRun.Error_Step & " ]  " & IIf(MainRun.Error_Step < 0, Main_Step(1 + (LangIndex * 2), Math.Abs(MainRun.Error_Step)),
                '                                                             Main_Step(0 + (LangIndex * 2), Math.Abs(MainRun.Error_Step)))
                TextBox15.Text = Main_Step(0 + (LangIndex * 2), Math.Abs(MainRun.Run_Step))
                If AlarmPC_Watch.IsRunning = False Then AlarmPC_Watch.Start()
                If Idle_Watch.IsRunning = True Then Idle_Watch.Stop()

            Case 996
                TextBox15.Text = Main_Step(0 + (LangIndex * 2), Math.Abs(MainRun.Run_Step))
                TextBox15.ForeColor = Color.Black
                TextBox15.BackColor = Color.Pink

            Case 997
                TextBox15.Text = Main_Step(0 + (LangIndex * 2), Math.Abs(MainRun.Run_Step))
                TextBox15.ForeColor = Color.Black
                TextBox15.BackColor = Color.Pink
                If Idle_Watch.IsRunning = True Then Idle_Watch.Stop()
                If AlarmPC_Watch.IsRunning = False Then AlarmPC_Watch.Start()

            Case 999
                TextBox15.Text = Main_Step(0 + (LangIndex * 2), Math.Abs(MainRun.Run_Step))
                TextBox15.ForeColor = Color.Black
                TextBox15.BackColor = Color.Pink
                If AlarmPC_Watch.IsRunning = False Then AlarmPC_Watch.Start()
                If Idle_Watch.IsRunning = True Then Idle_Watch.Stop()

            Case 1000
                TextBox15.Text = Main_Step(0 + (LangIndex * 2), Math.Abs(MainRun.Run_Step))
                TextBox15.ForeColor = Color.Black
                TextBox15.BackColor = Color.Pink
                If AlarmPC_Watch.IsRunning = False Then AlarmPC_Watch.Start()
                If Idle_Watch.IsRunning = True Then Idle_Watch.Stop()

        End Select
        '

        '
        '2018/06/08     檢查下載通訊偵錯時間
        'If B45.Run_Step = 500 Then
        '    If T(11).Count / 10 > tneasWebIdleTime Then
        '        B45.Run_Step = 510
        '        T(10).Count = 0
        '    Else
        '        TextBox15.Text = Main_Step(0 + (LangIndex * 2), Math.Abs(B45.Run_Step)) + " " + (T(11).Count / 10).ToString + "Sec"
        '        TextBox15.ForeColor = Color.Black
        '        TextBox15.BackColor = Color.Pink
        '    End If
        'End If
        '2018/06/08     檢查上傳通訊偵錯時間
        'If B45.Run_Step = 148 Then
        '    If T(11).Count / 10 > tneasWebIdleTime Then
        '        B45.Run_Step = 149
        '        T(10).Count = 0
        '    Else
        '        TextBox15.Text = Main_Step(0 + (LangIndex * 2), Math.Abs(B45.Run_Step)) + " " + (T(11).Count / 10).ToString + "Sec"
        '        TextBox15.ForeColor = Color.Black
        '        TextBox15.BackColor = Color.Pink
        '    End If
        'End If

        Select Case UserPermission
            Case 1 'Gillion
                ToolStripbtnCMP.Enabled = True                       '2017/04/29    校正增加等级管控
                ToolStripbtnIO.Enabled = True                        '2017/04/29    I/O增加等级管控
                ToolStripBtnTowerSetup.Enabled = True
                GB_RunMode.Enabled = True                           '2019/02/14
                numPermissionTime.Enabled = True
                chkCodeManual.Enabled = True
                chkDoor.Enabled = True '20220722 Elliott
                chkBeep.Enabled = True '20220902 Elliott
                VCByPass.Enabled = True '20220722 Elliott
                RawCheakPass.Enabled = True '20220722 Elliott
                GB_Station.Enabled = True
                GB_Station.Visible = True
                GB_A1ClapBoardMode.Enabled = False
                GB_ClapBoardMode.Enabled = False
                If Run_State = 0 Then
                    GB_LineActive.Enabled = True
                Else
                    GB_LineActive.Enabled = False
                End If

                GB_MylarMode.Enabled = False
                GB_Func.Enabled = True
                btnOneStep.Enabled = True
                ToolStripBtnRecipeSetting.Enabled = True '20220722 Elliott 
                ToolStripBtnSavePath.Enabled = True '20220722 Elliott
                Button1.Visible = True
                Button1.Enabled = True
                GroupBox5.Enabled = True
                NumericUpDown2.Enabled = True '2023/04/12 Elliott
                GroupBox10.Enabled = True '2023/05/10 Elliott
                GroupBox11.Enabled = True '2023/05/12 Elliott
                GroupBox12.Enabled = True '2023/05/12 Elliott
                Ckb_VacuumDelay.Enabled = True '2023/05/22 Elliott
                Ckb_A1_blow.Enabled = True '2023/05/23 Elliott
                Ckb_FingerLift.Enabled = True '2023/05/25 Elliott
                Ckb_LoadCell.Enabled = True '2023/05/25 Elliott
                Ckb_RepeatVacuum.Enabled = True '2023/05/25 Elliott
                Ckb_A1Up.Enabled = True '2023/05/25 Elliott
                Ckb_AutoRecover.Enabled = True '2023/05/25 Elliott
                GroupBox13.Enabled = True '2023/05/25 Elliott
                GroupBox2.Enabled = True '2023/05/26 Elliott
                GroupBox3.Enabled = True '2023/06/28 Elliott
                GroupBox6.Enabled = True '2023/06/28 Elliott
                CheckBox1.Enabled = True '2023/10/16 Elliott
                CheckBox2.Enabled = True '2023/10/16 Elliott
                CheckBox4.Enabled = True '2023/10/30 Elliott
                CheckBox5.Enabled = True '2023/11/01 Elliott
                Ckb_Help_Press.Enabled = True   '2024/01/19 Elliott
                TableLayoutPanel2.Enabled = True    '2024/03/27 Elliott
                CheckBox6.Enabled = True
                CheckBox7.Enabled = True
                CheckBox8.Enabled = True
                '2026/01/30 Elliott
                Panel1.Enabled = True
                CheckBox3.Enabled = True
                CheckBox10.Enabled = True
                '*******************
                '2026/02/04 Elliott
                Panel2.Enabled = True
                Panel3.Enabled = True
                Panel4.Enabled = True
                '*******************

            Case 2 'Engineer
                ToolStripbtnCMP.Enabled = True                       '2017/04/29    校正增加等级管控
                ToolStripbtnIO.Enabled = True                         '2017/04/29    I/O增加等级管控
                ToolStripBtnTowerSetup.Enabled = True
                GB_RunMode.Enabled = False                           '2019/02/14
                numPermissionTime.Enabled = True
                chkCodeManual.Enabled = True
                chkDoor.Enabled = False '20220722 Elliott
                chkBeep.Enabled = False '20220902 Elliott
                VCByPass.Enabled = False '20220722 Elliott
                RawCheakPass.Enabled = False '20220722 Elliott
                GB_A1ClapBoardMode.Enabled = False
                GB_ClapBoardMode.Enabled = False
                GB_LineActive.Enabled = True
                GB_MylarMode.Enabled = False
                GB_Func.Enabled = True
                btnOneStep.Enabled = True
                ToolStripBtnRecipeSetting.Enabled = True '20220722 Elliott 
                ToolStripBtnSavePath.Enabled = True '20220722 Elliott
                GroupBox5.Enabled = False
                Button1.Enabled = False
                Button1.Visible = False
                NumericUpDown2.Enabled = True '2023/04/12 Elliott
                GroupBox10.Enabled = True '2023/05/10 Elliott
                GroupBox11.Enabled = True '2023/05/12 Elliott
                GroupBox12.Enabled = True '2023/05/12 Elliott
                Ckb_VacuumDelay.Enabled = True '2023/05/22 Elliott
                Ckb_A1_blow.Enabled = True '2023/05/23 Elliott
                Ckb_FingerLift.Enabled = True '2023/05/25 Elliott
                Ckb_LoadCell.Enabled = True '2023/05/25 Elliott
                Ckb_RepeatVacuum.Enabled = True '2023/05/25 Elliott
                Ckb_A1Up.Enabled = True '2023/05/25 Elliott
                Ckb_AutoRecover.Enabled = True '2023/05/25 Elliott
                GroupBox13.Enabled = True '2023/05/25 Elliott
                GroupBox2.Enabled = True '2023/05/26 Elliott
                GroupBox3.Enabled = True '2023/06/28 Elliott
                GroupBox6.Enabled = True '2023/06/28 Elliott
                CheckBox1.Enabled = True '2023/10/16 Elliott
                CheckBox2.Enabled = True '2023/10/16 Elliott
                CheckBox4.Enabled = True '2023/10/30 Elliott
                CheckBox5.Enabled = True '2023/11/01 Elliott
                Ckb_Help_Press.Enabled = True   '2024/01/19 Elliott
                TableLayoutPanel2.Enabled = True    '2024/03/27 Elliott
                CheckBox6.Enabled = True
                CheckBox7.Enabled = True
                CheckBox8.Enabled = True
                '2026/01/30 Elliott
                Panel1.Enabled = True
                CheckBox3.Enabled = False
                CheckBox10.Enabled = False
                '*******************
                '2026/02/04 Elliott
                Panel2.Enabled = True
                Panel3.Enabled = True
                Panel4.Enabled = True
                '*******************

            Case 0, 3 'OP       '2026/01/29 Elliott 增加最低權限0:OP最低
                ToolStripbtnCMP.Enabled = False                       '2017/04/29    校正增加等级管控
                ToolStripbtnIO.Enabled = False                         '2017/04/29    I/O增加等级管控
                ToolStripBtnTowerSetup.Enabled = False
                GB_RunMode.Enabled = False                           '2019/02/14
                numPermissionTime.Enabled = False
                chkCodeManual.Enabled = False
                chkDoor.Enabled = False '20220722 Elliott
                chkBeep.Enabled = False '20220902 Elliott
                VCByPass.Enabled = False '20220722 Elliott
                RawCheakPass.Enabled = False '20220722 Elliott
                GB_A1ClapBoardMode.Enabled = False
                GB_ClapBoardMode.Enabled = False
                GB_LineActive.Enabled = False
                GB_MylarMode.Enabled = False
                GB_Station.Enabled = False
                GB_Func.Enabled = False
                chk_DispXML.Enabled = False
                btnOneStep.Enabled = False
                ToolStripBtnRecipeSetting.Enabled = True '20220722 Elliott 
                ToolStripBtnSavePath.Enabled = False '20220722 Elliott
                GroupBox5.Enabled = False
                Button1.Enabled = False
                Button1.Visible = False
                NumericUpDown2.Enabled = False '2023/04/12 Elliott
                GroupBox10.Enabled = False '2023/05/10 Elliott
                GroupBox11.Enabled = False '2023/05/12 Elliott
                GroupBox12.Enabled = False '2023/05/12 Elliott
                Ckb_VacuumDelay.Enabled = False '2023/05/22 Elliott
                Ckb_A1_blow.Enabled = False '2023/05/23 Elliott
                Ckb_FingerLift.Enabled = False '2023/05/25 Elliott
                Ckb_LoadCell.Enabled = False '2023/05/25 Elliott
                Ckb_RepeatVacuum.Enabled = False '2023/05/25 Elliott
                Ckb_A1Up.Enabled = False '2023/05/25 Elliott
                Ckb_AutoRecover.Enabled = False '2023/05/25 Elliott
                GroupBox13.Enabled = False '2023/05/25 Elliott
                GroupBox2.Enabled = False '2023/05/26 Elliott
                GroupBox3.Enabled = False '2023/06/28 Elliott
                GroupBox6.Enabled = False '2023/06/28 Elliott
                CheckBox1.Enabled = False '2023/10/16 Elliott
                CheckBox2.Enabled = False '2023/10/16 Elliott
                CheckBox4.Enabled = False '2023/10/30 Elliott
                CheckBox5.Enabled = False '2023/11/01 Elliott
                Ckb_Help_Press.Enabled = False   '2024/01/19 Elliott
                TableLayoutPanel2.Enabled = False    '2024/03/27 Elliott
                CheckBox6.Enabled = False
                CheckBox7.Enabled = False
                CheckBox8.Enabled = False
                '2026/01/30 Elliott
                Panel1.Enabled = False
                CheckBox3.Enabled = False
                CheckBox10.Enabled = False
                '*******************
                '2026/02/04 Elliott
                Panel2.Enabled = False
                Panel3.Enabled = False
                Panel4.Enabled = False
                '*******************

            Case 4  'RecipeSetting
                ToolStripbtnCMP.Enabled = False                       '2017/04/29    校正增加等级管控
                ToolStripbtnIO.Enabled = False                         '2017/04/29    I/O增加等级管控
                ToolStripBtnTowerSetup.Enabled = False
                GB_RunMode.Enabled = False                           '2019/02/14
                numPermissionTime.Enabled = False
                chkCodeManual.Enabled = False
                chkDoor.Enabled = False '20220722 Elliott
                chkBeep.Enabled = False '20220902 Elliott
                VCByPass.Enabled = False '20220722 Elliott
                RawCheakPass.Enabled = False '20220722 Elliott
                GB_A1ClapBoardMode.Enabled = False
                GB_ClapBoardMode.Enabled = False
                GB_LineActive.Enabled = False
                GB_MylarMode.Enabled = False
                GB_Station.Enabled = False
                GB_Func.Enabled = False
                chk_DispXML.Enabled = False
                btnOneStep.Enabled = False
                ToolStripBtnRecipeSetting.Enabled = True '20220722 Elliott 
                ToolStripBtnSavePath.Enabled = False '20220722 Elliott
                GroupBox5.Enabled = False
                Button1.Enabled = False
                Button1.Visible = False
                NumericUpDown2.Enabled = False '2023/04/12 Elliott
                GroupBox10.Enabled = False '2023/05/10 Elliott
                GroupBox11.Enabled = False '2023/05/12 Elliott
                GroupBox12.Enabled = False '2023/05/12 Elliott
                Ckb_VacuumDelay.Enabled = False '2023/05/22 Elliott
                Ckb_A1_blow.Enabled = False '2023/05/23 Elliott
                Ckb_FingerLift.Enabled = False '2023/05/25 Elliott
                Ckb_LoadCell.Enabled = False '2023/05/25 Elliott
                Ckb_RepeatVacuum.Enabled = False '2023/05/25 Elliott
                Ckb_A1Up.Enabled = False '2023/05/25 Elliott
                Ckb_AutoRecover.Enabled = False '2023/05/25 Elliott
                GroupBox13.Enabled = False '2023/05/25 Elliott
                GroupBox2.Enabled = False '2023/05/26 Elliott
                GroupBox3.Enabled = False '2023/06/28 Elliott
                GroupBox6.Enabled = False '2023/06/28 Elliott
                CheckBox1.Enabled = False '2023/10/16 Elliott
                CheckBox2.Enabled = False '2023/10/16 Elliott
                CheckBox4.Enabled = False '2023/10/30 Elliott
                CheckBox5.Enabled = False '2023/11/01 Elliott
                Ckb_Help_Press.Enabled = False   '2024/01/19 Elliott
                TableLayoutPanel2.Enabled = False    '2024/03/27 Elliott
                CheckBox6.Enabled = False
                CheckBox7.Enabled = False
                CheckBox8.Enabled = False
                '2026/01/29 Elliott
                btn_Start.Enabled = False
                btn_Stop.Enabled = False
                btn_recover.Enabled = False
                btn_reset.Enabled = False
                Btn_AddGuides.Enabled = False
                Btn_LoadCellToZero.Enabled = False
                btn_EndBatch.Enabled = False
                '2026/01/30 Elliott
                Panel1.Enabled = False
                CheckBox3.Enabled = False
                CheckBox10.Enabled = False
                '*******************
                '2026/02/04 Elliott
                Panel2.Enabled = False
                Panel3.Enabled = False
                Panel4.Enabled = False
                '*******************
        End Select
        '2023/06/08 Elliott 新控制設定判斷
        If UserPermission = 1 Or UserPermission = 2 Then
            Select Case MainRun.Run_Step
                Case 10 To 180, -90, 1
                    ToolStripbtnCMP.Enabled = False
                Case Else
                    ToolStripbtnCMP.Enabled = True
            End Select

        End If
        If MainRun.Run_Step = 996 Or MainRun.Run_Step = 0 Then
            btn_reset.Enabled = True
            'Btn_LoadCellToZero.Enabled = True
            'Btn_AddGuides.Enabled = True
        End If
        '當參數設定完畢，回Home完成，開始鍵才可使用
        If Software > 0 Then    '2026/01/30 Elliott
            If PDData.RecipeID <> Nothing And PDData.RecipeLength <> Nothing And PDData.RecipeWidth <> Nothing And DMCard(NodeType.IOIdx).D_IN.Status_B(4) = False And _
                Homing_Pass = True And MainRun.Run_Step = 0 And PDData.RecipeWeight <> 0 And AddGuides <> 1 Then
                btn_Start.Enabled = True
            Else
                btn_Start.Enabled = False
            End If
        End If
        If Software > 0 Then    '2026/01/30 Elliott
            If DMCard(NodeType.IOIdx).D_IN.Status_B(4) = True Then
                btn_Start.Enabled = False
                btn_Stop.Enabled = False
                btn_recover.Enabled = False
                btn_reset.Enabled = False
                btn_EndBatch.Enabled = False
                Btn_LoadCellToZero.Enabled = False
                DMCard(NodeType.IOIdx).D_IN.Status_B(0) = False 'DI00 啟動鈕
                DMCard(NodeType.IOIdx).D_IN.Status_B(1) = False 'DI01 復歸鈕
                DMCard(NodeType.IOIdx).D_IN.Status_B(2) = False 'DI02 停止鈕
            Else
                btn_Stop.Enabled = True
                btn_EndBatch.Enabled = True
                Btn_LoadCellToZero.Enabled = True
            End If
        End If
        If Run_State = 1 Then
            btn_reset.Enabled = False
            'Btn_LoadCellToZero.Enabled = False
            Btn_AddGuides.Enabled = False
            btn_EndBatch.Enabled = False
            Btn_LoadCellToZero.Enabled = False
        End If
        'If PDData.RecipeID <> Nothing And txt_LotID.Text <> Nothing And txt_Op.Text <> Nothing Then
        'btn_Start.Enabled = True
        'End If

        If FuncFlag.CMPForm = True Then
            btn_Start.Enabled = False
            'FuncFlag.CMPForm = False
        End If

        '20220727 Elliott MainForm參數顯示部分
        Lbl_RecipeID.Text = PDData.RecipeID
        Lbl_RecipeLength.Text = PDData.RecipeLength
        Lbl_RecipeWidth.Text = PDData.RecipeWidth
        Lbl_GuideLength.Text = PDData.GuideLength
        Lbl_GuideWIdth.Text = PDData.GuideWidth
        Lbl_TapePart.Text = PDData.TapePart
        Lbl_TapeLength.Text = PDData.TapeLength
        Lbl_TapeGap.Text = PDData.TapeGap
        Lbl_TapeStart.Text = PDData.TapeStart
        Lbl_TapeEnd.Text = PDData.TapeEnd
        Lbl_RecipeWeight.Text = PDData.RecipeWeight
        If PDData.A1ClapBoard = True Then
            Lbl_A1ClapBoard.Text = "有隔板"
        Else
            Lbl_A1ClapBoard.Text = "無隔板"
        End If
        If PDData.Lift_Mylar = True Then
            Lbl_Lift_Mylar.Text = "需掀膜"
        Else
            Lbl_Lift_Mylar.Text = "不掀膜"
        End If
        If PDData.TapeSize = 7 Then
            Lbl_TapeSize.Text = 7
            B2_TapePaste_Offset = 0
            B3_TapePaste_Offset = 0
        ElseIf PDData.TapeSize = 10 Then
            Lbl_TapeSize.Text = 10
            B2_TapePaste_Offset = 150
            B3_TapePaste_Offset = 150
        Else
            Lbl_TapeSize.Text = 0
            B2_TapePaste_Offset = 0
            B3_TapePaste_Offset = 0
        End If

        'Select Case PDData.ClapBoard_Color
        '    Case "Green"
        '        Label44.Text = "綠色"
        '    Case "Pink"
        '        Label44.Text = "粉色"
        '    Case "White"
        '        Label44.Text = "白色"
        '    Case "Blue"
        '        Label44.Text = "藍色"
        'End Select
        If PDData.GClapBoard = True Then
            Lbl_GClapBoard.Text = "有隔板"
        Else
            Lbl_GClapBoard.Text = "無隔板"
        End If


        ToolStriplblDate.Text = Format(Now, "yyyy/MM/dd")
        ToolStriplblTime.Text = Format(Now, "HH:mm:ss")

        If Software > 0 Then    '2026/01/30 Elliott
            If LoadCell.IsOpen = True Then
                Label67.Text = "開啟"
                Label67.ForeColor = Color.Green
            Else
                Label67.Text = "關閉"
                Label67.ForeColor = Color.Red
            End If
        End If

        'If F2TapeError = True Or F1TapeError = True Then
        '    Btn_AddGuides.Enabled = True
        'End If
        'If ITVCom(0).SerialPort.IsOpen = True Then
        '    Lbl_COM3_Status.Text = "已連線"
        '    Lbl_COM3_Status.ForeColor = Color.Green
        'End If

        'If ITVCom(1).SerialPort.IsOpen = True Then
        '    Lbl_COM21_Status.Text = "已連線"
        '    Lbl_COM21_Status.ForeColor = Color.Green
        'End If


        '2025/04/01 Elliott
        If Software > 0 Then    '2026/01/30 Elliott
            If DMCard(NodeType.IOIdx).D_OUT.Status_B(48) = True Then
                Btn_LoadCellToZero.Text = MainText(LangIndex, 78)       '2026/02/04 Elliott
                Btn_LoadCellToZero.BackColor = Color.Green
            Else
                Btn_LoadCellToZero.Text = MainText(LangIndex, 68)       '2026/02/04 Elliott
                Btn_LoadCellToZero.BackColor = Color.Red
            End If
            If DMCard(NodeType.IOIdx).D_OUT.Status_B(92) = True Then
                btn_EndBatch.Text = MainText(LangIndex, 79)     '2026/02/04 Elliott
                btn_EndBatch.BackColor = Color.Green
            Else
                btn_EndBatch.Text = MainText(LangIndex, 69)     '2026/02/04 Elliott
                btn_EndBatch.BackColor = Color.Red
            End If
        End If

        Timer1.Interval = 100
        Timer1.Enabled = True
    End Sub


    Public Sub RunStep_DataGridView()
        Log.OperatorID = ToolStriplblUser.Text
        Log.Barcode = ""

        With DGStep_MainRun
            .Item(1, 0).Value = MainRun.Run_Step
            If MainRun.Run_Step <> 999 Then
                .Item(2, 0).Value = IIf(MainRun.Run_Step < 0, Main_Step(1 + (LangIndex * 2), Math.Abs(MainRun.Run_Step)), Main_Step(0 + (LangIndex * 2), Math.Abs(MainRun.Run_Step)))
                'Else
                '    .Item(2, 0).Value = Main_Step(0, Math.Abs(MainRun.Error_Step))
            End If
            .Item(3, 0).Value = MainRun.Run_Step
            'If Temp_Main <> MainRun.Run_Step Then
            '    ShowStepLogDGView_AddData(DataGridView6, "MainRun" & "(" & MainRun.Run_Step & ")" & "," & IIf(MainRun.Run_Step < 0, Main_Step(1 + (LangIndex * 2), Math.Abs(MainRun.Run_Step)), Main_Step(0 + (LangIndex * 2), Math.Abs(MainRun.Run_Step))) & "," & Now)
            '    Temp_Main = MainRun.Run_Step
            'End If
            Select Case MainRun.Run_Step
                Case 0
                    .Item(0, 0).Style.BackColor = Color.Yellow
                Case 997, 995
                    .Item(0, 0).Style.BackColor = Color.Pink
                    Log.Zone = "MainRun"
                    Log.Code = MainRun.Run_Step
                    Log.Message = IIf(Log.Code < 0, MainRun1.ErrorMessage(1, Math.Abs(MainRun.Run_Step)), MainRun1.ErrorMessage(0, Math.Abs(MainRun.Run_Step)))
                    If Err_Main <> MainRun.Run_Step Then
                        ShowMessage("MainRun", MainRun1, MainRun.Run_Step)
                        Err_Main = MainRun.Run_Step
                    End If
                Case Else
                    .Item(0, 0).Style.BackColor = Color.LightGreen
                    Err_Main = 0
            End Select
            .ClearSelection()
        End With

        With DGStep_A1
            .Item(1, 0).Value = A1.Run_Step
            If A1.Run_Step <> 999 Then
                .Item(2, 0).Value = IIf(A1.Run_Step < 0, A1_Step(1 + (LangIndex * 2), Math.Abs(A1.Run_Step)), A1_Step(0 + (LangIndex * 2), Math.Abs(A1.Run_Step)))
            Else
                .Item(2, 0).Value = A1_Step(0, Math.Abs(A1.Run_Step))
            End If
            .Item(3, 0).Value = A1.Error_Step
            If Temp_A1 <> A1.Run_Step Then
                ShowStepLogDGView_AddData(DataGridView6, "A1" & "(" & A1.Run_Step & ")" & "," & IIf(A1.Run_Step < 0, A1_Step(1 + (LangIndex * 2), Math.Abs(A1.Run_Step)), A1_Step(0 + (LangIndex * 2), Math.Abs(A1.Run_Step))) & "," & Now)
                Temp_A1 = A1.Run_Step
            End If
            Select Case A1.Run_Step
                Case 0, -100
                    .Item(0, 0).Style.BackColor = Color.Yellow
                    Btn_A1.BackColor = Color.Yellow
                    Err_A1 = 0
                Case 999
                    .Item(0, 0).Style.BackColor = Color.Pink
                    Btn_A1.BackColor = Color.Pink
                    Log.Zone = "A1"
                    Log.Code = A1.Error_Step
                    Log.Message = IIf(Log.Code < 0, MA1.ErrorMessage(1, Math.Abs(A1.Error_Step)), MA1.ErrorMessage(0, Math.Abs(A1.Error_Step)))
                    If Err_A1 <> A1.Error_Step Then
                        ShowMessage("A1", MA1, A1.Error_Step)
                        Err_A1 = A1.Error_Step
                    End If
                Case Else
                    .Item(0, 0).Style.BackColor = Color.LightGreen
                    Btn_A1.BackColor = Color.LightGreen
                    Err_A1 = 0
            End Select
            .ClearSelection()
        End With

        With DGStep_A2
            .Item(1, 0).Value = A2.Run_Step
            If A2.Run_Step <> 999 Then
                .Item(2, 0).Value = IIf(A2.Run_Step < 0, A2_Step(1 + (LangIndex * 2), Math.Abs(A2.Run_Step)), A2_Step(0 + (LangIndex * 2), Math.Abs(A2.Run_Step)))
            Else
                .Item(2, 0).Value = A2_Step(0, Math.Abs(A2.Run_Step))
            End If
            .Item(3, 0).Value = A2.Error_Step
            If Temp_A2 <> A2.Run_Step Then
                ShowStepLogDGView_AddData(DataGridView6, "A2" & "(" & A2.Run_Step & ")" & "," & IIf(A2.Run_Step < 0, A2_Step(1 + (LangIndex * 2), Math.Abs(A2.Run_Step)), A2_Step(0 + (LangIndex * 2), Math.Abs(A2.Run_Step))) & "," & Now)
                Temp_A2 = A2.Run_Step
            End If
            Select Case A2.Run_Step
                Case 0, -100
                    .Item(0, 0).Style.BackColor = Color.Yellow
                    Btn_A2.BackColor = Color.Yellow
                    Err_A2 = 0
                Case 999
                    .Item(0, 0).Style.BackColor = Color.Pink
                    Btn_A2.BackColor = Color.Pink
                    Log.Zone = "A2"
                    Log.Code = A2.Error_Step
                    Log.Message = IIf(Log.Code < 0, MA2.ErrorMessage(1, Math.Abs(A2.Error_Step)), MA2.ErrorMessage(0, Math.Abs(A2.Error_Step)))
                    If Err_A2 <> A2.Error_Step Then
                        ShowMessage("A2", MA2, A2.Error_Step)
                        Err_A2 = A2.Error_Step
                    End If
                Case Else
                    .Item(0, 0).Style.BackColor = Color.LightGreen
                    Btn_A2.BackColor = Color.LightGreen
                    Err_A2 = 0
            End Select
            .ClearSelection()
        End With

        With DGStep_B11
            .Item(1, 0).Value = B11.Run_Step
            If B11.Run_Step <> 999 Then
                .Item(2, 0).Value = IIf(B11.Run_Step < 0, B11_Step(1 + (LangIndex * 2), Math.Abs(B11.Run_Step)), B11_Step(0 + (LangIndex * 2), Math.Abs(B11.Run_Step)))
            Else
                .Item(2, 0).Value = B11_Step(0, Math.Abs(B11.Run_Step))
            End If
            .Item(3, 0).Value = B11.Error_Step
            If Temp_B11 <> B11.Run_Step Then
                ShowStepLogDGView_AddData(DataGridView6, "B11" & "(" & B11.Run_Step & ")" & "," & IIf(B11.Run_Step < 0, B11_Step(1 + (LangIndex * 2), Math.Abs(B11.Run_Step)), B11_Step(0 + (LangIndex * 2), Math.Abs(B11.Run_Step))) & "," & Now)
                Temp_B11 = B11.Run_Step
            End If
            Select Case B11.Run_Step
                Case 0, -100
                    .Item(0, 0).Style.BackColor = Color.Yellow
                    Btn_B11.BackColor = Color.Yellow
                    Err_B11 = 0
                Case 999
                    .Item(0, 0).Style.BackColor = Color.Pink
                    Btn_B11.BackColor = Color.Pink
                    Log.Zone = "B11"
                    Log.Code = B11.Error_Step
                    Log.Message = IIf(Log.Code < 0, MB11.ErrorMessage(1, Math.Abs(B11.Error_Step)), MB11.ErrorMessage(0, Math.Abs(B11.Error_Step)))
                    If Err_B11 <> B11.Error_Step Then
                        ShowMessage("B11", MB11, B11.Error_Step)
                        Err_B11 = B11.Error_Step
                    End If
                Case Else
                    .Item(0, 0).Style.BackColor = Color.LightGreen
                    Btn_B11.BackColor = Color.LightGreen
                    Err_B11 = 0
            End Select
            .ClearSelection()
        End With

        With DGStep_B12
            .Item(1, 0).Value = B12.Run_Step
            If B12.Run_Step <> 999 Then
                .Item(2, 0).Value = IIf(B12.Run_Step < 0, B12_Step(1 + (LangIndex * 2), Math.Abs(B12.Run_Step)), B12_Step(0 + (LangIndex * 2), Math.Abs(B12.Run_Step)))
            Else
                .Item(2, 0).Value = B12_Step(0, Math.Abs(B12.Run_Step))
            End If
            .Item(3, 0).Value = B12.Error_Step
            If Temp_B12 <> B12.Run_Step Then
                ShowStepLogDGView_AddData(DataGridView6, "B12" & "(" & B12.Run_Step & ")" & "," & IIf(B12.Run_Step < 0, B12_Step(1 + (LangIndex * 2), Math.Abs(B12.Run_Step)), B12_Step(0 + (LangIndex * 2), Math.Abs(B12.Run_Step))) & "," & Now)
                Temp_B12 = B12.Run_Step
            End If
            Select Case B12.Run_Step
                Case 0, -100
                    .Item(0, 0).Style.BackColor = Color.Yellow
                    Btn_B12.BackColor = Color.Yellow
                    Err_B12 = 0
                Case 999
                    .Item(0, 0).Style.BackColor = Color.Pink
                    Btn_B12.BackColor = Color.Pink
                    Log.Zone = "B12"
                    Log.Code = B12.Error_Step
                    Log.Message = IIf(Log.Code < 0, MB12.ErrorMessage(1, Math.Abs(B12.Error_Step)), MB12.ErrorMessage(0, Math.Abs(B12.Error_Step)))
                    If Err_B12 <> B12.Error_Step Then
                        ShowMessage("B12", MB12, B12.Error_Step)
                        Err_B12 = B12.Error_Step
                    End If
                Case Else
                    .Item(0, 0).Style.BackColor = Color.LightGreen
                    Btn_B12.BackColor = Color.LightGreen
                    Err_B12 = 0
            End Select
            .ClearSelection()
        End With

        With DGStep_B3
            .Item(1, 0).Value = B3.Run_Step
            If B3.Run_Step <> 999 Then
                .Item(2, 0).Value = IIf(B3.Run_Step < 0, B3_Step(1 + (LangIndex * 2), Math.Abs(B3.Run_Step)), B3_Step(0 + (LangIndex * 2), Math.Abs(B3.Run_Step)))
            Else
                .Item(2, 0).Value = B3_Step(0, Math.Abs(B3.Run_Step))
            End If
            .Item(3, 0).Value = B3.Error_Step
            If Temp_B3 <> B3.Run_Step Then
                ShowStepLogDGView_AddData(DataGridView6, "B3" & "(" & B3.Run_Step & ")" & "," & IIf(B3.Run_Step < 0, B3_Step(1 + (LangIndex * 2), Math.Abs(B3.Run_Step)), B3_Step(0 + (LangIndex * 2), Math.Abs(B3.Run_Step))) & "," & Now)
                Temp_B3 = B3.Run_Step
            End If
            Select Case B3.Run_Step
                Case 0, -100
                    .Item(0, 0).Style.BackColor = Color.Yellow
                    Btn_B3.BackColor = Color.Yellow
                    Err_B3 = 0
                Case 999
                    .Item(0, 0).Style.BackColor = Color.Pink
                    Btn_B3.BackColor = Color.Pink
                    Log.Zone = "B3"
                    Log.Code = B3.Error_Step
                    Log.Message = IIf(Log.Code < 0, MB3.ErrorMessage(1, Math.Abs(B3.Error_Step)), MB3.ErrorMessage(0, Math.Abs(B3.Error_Step)))
                    If Err_B3 <> B3.Error_Step Then
                        ShowMessage("B3", MB3, B3.Error_Step)
                        Err_B3 = B3.Error_Step
                    End If
                Case Else
                    .Item(0, 0).Style.BackColor = Color.LightGreen
                    Btn_B3.BackColor = Color.LightGreen
                    Err_B3 = 0
            End Select
            .ClearSelection()
        End With

        With DGStep_B2
            .Item(1, 0).Value = B2.Run_Step
            If B2.Run_Step <> 999 Then
                .Item(2, 0).Value = IIf(B2.Run_Step < 0, B2_Step(1 + (LangIndex * 2), Math.Abs(B2.Run_Step)), B2_Step(0 + (LangIndex * 2), Math.Abs(B2.Run_Step)))
            Else
                .Item(2, 0).Value = B2_Step(0, Math.Abs(B2.Run_Step))
            End If
            .Item(3, 0).Value = B2.Error_Step
            If Temp_B2 <> B2.Run_Step Then
                ShowStepLogDGView_AddData(DataGridView6, "B2" & "(" & B2.Run_Step & ")" & "," & IIf(B2.Run_Step < 0, B2_Step(1 + (LangIndex * 2), Math.Abs(B2.Run_Step)), B2_Step(0 + (LangIndex * 2), Math.Abs(B2.Run_Step))) & "," & Now)
                Temp_B2 = B2.Run_Step
            End If
            Select Case B2.Run_Step
                Case 0, -100
                    .Item(0, 0).Style.BackColor = Color.Yellow
                    Btn_B2.BackColor = Color.Yellow
                    Err_B2 = 0
                Case 999
                    .Item(0, 0).Style.BackColor = Color.Pink
                    Btn_B2.BackColor = Color.Pink
                    Log.Zone = "B2"
                    Log.Code = B2.Error_Step
                    Log.Message = IIf(Log.Code < 0, MB2.ErrorMessage(1, Math.Abs(B2.Error_Step)), MB2.ErrorMessage(0, Math.Abs(B2.Error_Step)))
                    If Err_B2 <> B2.Error_Step Then
                        ShowMessage("B2", MB2, B2.Error_Step)
                        Err_B2 = B2.Error_Step
                    End If
                Case Else
                    .Item(0, 0).Style.BackColor = Color.LightGreen
                    Btn_B2.BackColor = Color.LightGreen
                    Err_B2 = 0
            End Select
            .ClearSelection()
        End With

        With DGStep_C1
            .Item(1, 0).Value = C1.Run_Step
            If C1.Run_Step <> 999 Then
                .Item(2, 0).Value = IIf(C1.Run_Step < 0, C1_Step(1 + (LangIndex * 2), Math.Abs(C1.Run_Step)), C1_Step(0 + (LangIndex * 2), Math.Abs(C1.Run_Step)))
            Else
                .Item(2, 0).Value = C1_Step(0, Math.Abs(C1.Run_Step))
            End If
            .Item(3, 0).Value = C1.Error_Step
            If Temp_C1 <> C1.Run_Step Then
                ShowStepLogDGView_AddData(DataGridView6, "C1" & "(" & C1.Run_Step & ")" & "," & IIf(C1.Run_Step < 0, C1_Step(1 + (LangIndex * 2), Math.Abs(C1.Run_Step)), C1_Step(0 + (LangIndex * 2), Math.Abs(C1.Run_Step))) & "," & Now)
                Temp_C1 = C1.Run_Step
            End If
            Select Case C1.Run_Step
                Case 0, -100
                    .Item(0, 0).Style.BackColor = Color.Yellow
                    Btn_C1.BackColor = Color.Yellow
                    Err_C1 = 0
                Case 999
                    .Item(0, 0).Style.BackColor = Color.Pink
                    Btn_C1.BackColor = Color.Pink
                    Log.Zone = "C1"
                    Log.Code = C1.Error_Step
                    Log.Message = IIf(Log.Code < 0, MC1.ErrorMessage(1, Math.Abs(C1.Error_Step)), MC1.ErrorMessage(0, Math.Abs(C1.Error_Step)))
                    If Err_C1 <> C1.Error_Step Then
                        ShowMessage("C1", MC1, C1.Error_Step)
                        Err_C1 = C1.Error_Step
                    End If
                Case Else
                    .Item(0, 0).Style.BackColor = Color.LightGreen
                    Btn_C1.BackColor = Color.LightGreen
                    Err_C1 = 0
            End Select
            .ClearSelection()
        End With

        With DGStep_C2
            .Item(1, 0).Value = C2.Run_Step
            If C2.Run_Step <> 999 Then
                .Item(2, 0).Value = IIf(C2.Run_Step < 0, C2_Step(1 + (LangIndex * 2), Math.Abs(C2.Run_Step)), C2_Step(0 + (LangIndex * 2), Math.Abs(C2.Run_Step)))
            Else
                .Item(2, 0).Value = C2_Step(0, Math.Abs(C2.Run_Step))
            End If
            .Item(3, 0).Value = C2.Error_Step
            If Temp_C2 <> C2.Run_Step Then
                ShowStepLogDGView_AddData(DataGridView6, "C2" & "(" & C2.Run_Step & ")" & "," & IIf(C2.Run_Step < 0, C2_Step(1 + (LangIndex * 2), Math.Abs(C2.Run_Step)), C2_Step(0 + (LangIndex * 2), Math.Abs(C2.Run_Step))) & "," & Now)
                Temp_C2 = C2.Run_Step
            End If
            Select Case C2.Run_Step
                Case 0, -100
                    .Item(0, 0).Style.BackColor = Color.Yellow
                    Btn_C2.BackColor = Color.Yellow
                    Err_C2 = 0
                Case 999
                    .Item(0, 0).Style.BackColor = Color.Pink
                    Btn_C2.BackColor = Color.Pink
                    Log.Zone = "C2"
                    Log.Code = C2.Error_Step
                    Log.Message = IIf(Log.Code < 0, MC2.ErrorMessage(1, Math.Abs(C2.Error_Step)), MC2.ErrorMessage(0, Math.Abs(C2.Error_Step)))
                    If Err_C2 <> C2.Error_Step Then
                        ShowMessage("C2", MC2, C2.Error_Step)
                        Err_C2 = C2.Error_Step
                    End If
                Case Else
                    .Item(0, 0).Style.BackColor = Color.LightGreen
                    Btn_C2.BackColor = Color.LightGreen
                    Err_C2 = 0
            End Select
            .ClearSelection()
        End With

        With DGStep_D1
            .Item(1, 0).Value = D1.Run_Step
            If D1.Run_Step <> 999 Then
                .Item(2, 0).Value = IIf(D1.Run_Step < 0, D1_Step(1 + (LangIndex * 2), Math.Abs(D1.Run_Step)), D1_Step(0 + (LangIndex * 2), Math.Abs(D1.Run_Step)))
            Else
                .Item(2, 0).Value = D1_Step(0, Math.Abs(D1.Run_Step))
            End If
            .Item(3, 0).Value = D1.Error_Step
            If Temp_D1 <> D1.Run_Step Then
                ShowStepLogDGView_AddData(DataGridView6, "D1" & "(" & D1.Run_Step & ")" & "," & IIf(D1.Run_Step < 0, D1_Step(1 + (LangIndex * 2), Math.Abs(D1.Run_Step)), D1_Step(0 + (LangIndex * 2), Math.Abs(D1.Run_Step))) & "," & Now)
                Temp_D1 = D1.Run_Step
            End If
            Select Case D1.Run_Step
                Case 0, -100
                    .Item(0, 0).Style.BackColor = Color.Yellow
                    Btn_D1.BackColor = Color.Yellow
                    Err_D1 = 0
                Case 999
                    .Item(0, 0).Style.BackColor = Color.Pink
                    Btn_D1.BackColor = Color.Pink
                    Log.Zone = "D1"
                    Log.Code = D1.Error_Step
                    Log.Message = IIf(Log.Code < 0, MD1.ErrorMessage(1, Math.Abs(D1.Error_Step)), MD1.ErrorMessage(0, Math.Abs(D1.Error_Step)))
                    If Err_D1 <> D1.Error_Step Then
                        ShowMessage("D1", MD1, D1.Error_Step)
                        Err_D1 = D1.Error_Step
                    End If
                Case Else
                    .Item(0, 0).Style.BackColor = Color.LightGreen
                    Btn_D1.BackColor = Color.LightGreen
                    Err_D1 = 0
            End Select
            .ClearSelection()
        End With

        With DGStep_D2
            .Item(1, 0).Value = D2.Run_Step
            If D2.Run_Step <> 999 Then
                .Item(2, 0).Value = IIf(D2.Run_Step < 0, D2_Step(1 + (LangIndex * 2), Math.Abs(D2.Run_Step)), D2_Step(0 + (LangIndex * 2), Math.Abs(D2.Run_Step)))
            Else
                .Item(2, 0).Value = D2_Step(0, Math.Abs(D2.Run_Step))
            End If
            .Item(3, 0).Value = D2.Error_Step
            If Temp_D2 <> D2.Run_Step Then
                ShowStepLogDGView_AddData(DataGridView6, "D2" & "(" & D2.Run_Step & ")" & "," & IIf(D2.Run_Step < 0, D2_Step(1 + (LangIndex * 2), Math.Abs(D2.Run_Step)), D2_Step(0 + (LangIndex * 2), Math.Abs(D2.Run_Step))) & "," & Now)
                Temp_D2 = D2.Run_Step
            End If
            Select Case D2.Run_Step
                Case 0, -100
                    .Item(0, 0).Style.BackColor = Color.Yellow
                    Btn_D2.BackColor = Color.Yellow
                    Err_D2 = 0
                Case 999
                    .Item(0, 0).Style.BackColor = Color.Pink
                    Btn_D2.BackColor = Color.Pink
                    Log.Zone = "D2"
                    Log.Code = D2.Error_Step
                    Log.Message = IIf(Log.Code < 0, MD2.ErrorMessage(1, Math.Abs(D2.Error_Step)), MD2.ErrorMessage(0, Math.Abs(D2.Error_Step)))
                    If Err_D2 <> D2.Error_Step Then
                        ShowMessage("D2", MD2, D2.Error_Step)
                        Err_D2 = D2.Error_Step
                    End If
                Case Else
                    .Item(0, 0).Style.BackColor = Color.LightGreen
                    Btn_D2.BackColor = Color.LightGreen
                    Err_D2 = 0
            End Select
            .ClearSelection()
        End With

        With DGStep_E1
            .Item(1, 0).Value = E1.Run_Step
            If E1.Run_Step <> 999 Then
                .Item(2, 0).Value = IIf(E1.Run_Step < 0, E1_Step(1 + (LangIndex * 2), Math.Abs(E1.Run_Step)), E1_Step(0 + (LangIndex * 2), Math.Abs(E1.Run_Step)))
            Else
                .Item(2, 0).Value = E1_Step(0, Math.Abs(E1.Run_Step))
            End If
            .Item(3, 0).Value = E1.Error_Step
            If Temp_E1 <> E1.Run_Step Then
                ShowStepLogDGView_AddData(DataGridView6, "E1" & "(" & E1.Run_Step & ")" & "," & IIf(E1.Run_Step < 0, E1_Step(1 + (LangIndex * 2), Math.Abs(E1.Run_Step)), E1_Step(0 + (LangIndex * 2), Math.Abs(E1.Run_Step))) & "," & Now)
                Temp_E1 = E1.Run_Step
            End If
            Select Case E1.Run_Step
                Case 0, -100
                    .Item(0, 0).Style.BackColor = Color.Yellow
                    Btn_E1.BackColor = Color.Yellow
                    Err_E1 = 0
                Case 999
                    .Item(0, 0).Style.BackColor = Color.Pink
                    Btn_E1.BackColor = Color.Pink
                    Log.Zone = "E1"
                    Log.Code = E1.Error_Step
                    Log.Message = IIf(Log.Code < 0, ME1.ErrorMessage(1, Math.Abs(E1.Error_Step)), ME1.ErrorMessage(0, Math.Abs(E1.Error_Step)))
                    If Err_E1 <> E1.Error_Step Then
                        ShowMessage("E1", ME1, E1.Error_Step)
                        Err_E1 = E1.Error_Step
                    End If
                Case Else
                    .Item(0, 0).Style.BackColor = Color.LightGreen
                    Btn_E1.BackColor = Color.LightGreen
                    Err_E1 = 0
            End Select
            .ClearSelection()
        End With

        With DGStep_E2
            .Item(1, 0).Value = E2.Run_Step
            If E2.Run_Step <> 999 Then
                .Item(2, 0).Value = IIf(E2.Run_Step < 0, E2_Step(1 + (LangIndex * 2), Math.Abs(E2.Run_Step)), E2_Step(0 + (LangIndex * 2), Math.Abs(E2.Run_Step)))
            Else
                .Item(2, 0).Value = E2_Step(0, Math.Abs(E2.Run_Step))
            End If
            .Item(3, 0).Value = E2.Error_Step
            If Temp_E2 <> E2.Run_Step Then
                ShowStepLogDGView_AddData(DataGridView6, "E2" & "(" & E2.Run_Step & ")" & "," & IIf(E2.Run_Step < 0, E2_Step(1 + (LangIndex * 2), Math.Abs(E2.Run_Step)), E2_Step(0 + (LangIndex * 2), Math.Abs(E2.Run_Step))) & "," & Now)
                Temp_E2 = E2.Run_Step
            End If
            Select Case E2.Run_Step
                Case 0, -100
                    .Item(0, 0).Style.BackColor = Color.Yellow
                    Btn_E2.BackColor = Color.Yellow
                    Err_E2 = 0
                Case 999
                    .Item(0, 0).Style.BackColor = Color.Pink
                    Btn_E2.BackColor = Color.Pink
                    Log.Zone = "E2"
                    Log.Code = E2.Error_Step
                    Log.Message = IIf(Log.Code < 0, ME2.ErrorMessage(1, Math.Abs(E2.Error_Step)), ME2.ErrorMessage(0, Math.Abs(E2.Error_Step)))
                    If Err_E2 <> E2.Error_Step Then
                        ShowMessage("E2", ME2, E2.Error_Step)
                        Err_E2 = E2.Error_Step
                    End If
                Case Else
                    .Item(0, 0).Style.BackColor = Color.LightGreen
                    Btn_E2.BackColor = Color.LightGreen
                    Err_E2 = 0
            End Select
            .ClearSelection()
        End With

        With DGStep_F1
            .Item(1, 0).Value = F1.Run_Step
            If F1.Run_Step <> 999 Then
                .Item(2, 0).Value = IIf(F1.Run_Step < 0, F1_Step(1 + (LangIndex * 2), Math.Abs(F1.Run_Step)), F1_Step(0 + (LangIndex * 2), Math.Abs(F1.Run_Step)))
            Else
                .Item(2, 0).Value = F1_Step(0, Math.Abs(F1.Run_Step))
            End If
            .Item(3, 0).Value = F1.Error_Step
            If Temp_F1 <> F1.Run_Step Then
                ShowStepLogDGView_AddData(DataGridView6, "F1" & "(" & F1.Run_Step & ")" & "," & IIf(F1.Run_Step < 0, F1_Step(1 + (LangIndex * 2), Math.Abs(F1.Run_Step)), F1_Step(0 + (LangIndex * 2), Math.Abs(F1.Run_Step))) & "," & Now)
                Temp_F1 = F1.Run_Step
            End If
            Select Case F1.Run_Step
                Case 0, -100
                    .Item(0, 0).Style.BackColor = Color.Yellow
                    Btn_F1.BackColor = Color.Yellow
                    Err_F1 = 0
                Case 999
                    .Item(0, 0).Style.BackColor = Color.Pink
                    Btn_F1.BackColor = Color.Pink
                    Log.Zone = "F1"
                    Log.Code = F1.Error_Step
                    Log.Message = IIf(Log.Code < 0, MF1.ErrorMessage(1, Math.Abs(F1.Error_Step)), MF1.ErrorMessage(0, Math.Abs(F1.Error_Step)))
                    If Err_F1 <> F1.Error_Step Then
                        ShowMessage("F1", MF1, F1.Error_Step)
                        Err_F1 = F1.Error_Step
                    End If
                Case Else
                    .Item(0, 0).Style.BackColor = Color.LightGreen
                    Btn_F1.BackColor = Color.LightGreen
                    Err_F1 = 0
            End Select
            .ClearSelection()
        End With

        With DGStep_F2
            .Item(1, 0).Value = F2.Run_Step
            If F2.Run_Step <> 999 Then
                .Item(2, 0).Value = IIf(F2.Run_Step < 0, F2_Step(1 + (LangIndex * 2), Math.Abs(F2.Run_Step)), F2_Step(0 + (LangIndex * 2), Math.Abs(F2.Run_Step)))
            Else
                .Item(2, 0).Value = F2_Step(0, Math.Abs(F2.Run_Step))
            End If
            .Item(3, 0).Value = F2.Error_Step
            If Temp_F2 <> F2.Run_Step Then
                ShowStepLogDGView_AddData(DataGridView6, "F2" & "(" & F2.Run_Step & ")" & "," & IIf(F2.Run_Step < 0, F2_Step(1 + (LangIndex * 2), Math.Abs(F2.Run_Step)), F2_Step(0 + (LangIndex * 2), Math.Abs(F2.Run_Step))) & "," & Now)
                Temp_F2 = F2.Run_Step
            End If
            Select Case F2.Run_Step
                Case 0, -100
                    .Item(0, 0).Style.BackColor = Color.Yellow
                    Btn_F2.BackColor = Color.Yellow
                    Err_F2 = 0
                Case 999
                    .Item(0, 0).Style.BackColor = Color.Pink
                    Btn_F2.BackColor = Color.Pink
                    Log.Zone = "F2"
                    Log.Code = F2.Error_Step
                    Log.Message = IIf(Log.Code < 0, MF2.ErrorMessage(1, Math.Abs(F2.Error_Step)), MF2.ErrorMessage(0, Math.Abs(F2.Error_Step)))
                    If Err_F2 <> F2.Error_Step Then
                        ShowMessage("F2", MF2, F2.Error_Step)
                        Err_F2 = F2.Error_Step
                    End If
                Case Else
                    .Item(0, 0).Style.BackColor = Color.LightGreen
                    Btn_F2.BackColor = Color.LightGreen
                    Err_F2 = 0
            End Select
            .ClearSelection()
        End With

        With DGStep_G1
            .Item(1, 0).Value = G1.Run_Step
            If G1.Run_Step <> 999 Then
                .Item(2, 0).Value = IIf(G1.Run_Step < 0, G1_Step(1 + (LangIndex * 2), Math.Abs(G1.Run_Step)), G1_Step(0 + (LangIndex * 2), Math.Abs(G1.Run_Step)))
            Else
                .Item(2, 0).Value = G1_Step(0, Math.Abs(G1.Run_Step))
            End If
            .Item(3, 0).Value = G1.Error_Step
            If Temp_G1 <> G1.Run_Step Then
                ShowStepLogDGView_AddData(DataGridView6, "G1" & "(" & G1.Run_Step & ")" & "," & IIf(G1.Run_Step < 0, G1_Step(1 + (LangIndex * 2), Math.Abs(G1.Run_Step)), G1_Step(0 + (LangIndex * 2), Math.Abs(G1.Run_Step))) & "," & Now)
                Temp_G1 = G1.Run_Step
            End If
            Select Case G1.Run_Step
                Case 0, -100
                    .Item(0, 0).Style.BackColor = Color.Yellow
                    Btn_G1.BackColor = Color.Yellow
                    Err_G1 = 0
                Case 999
                    .Item(0, 0).Style.BackColor = Color.Pink
                    Btn_G1.BackColor = Color.Pink
                    Log.Zone = "G1"
                    Log.Code = G1.Error_Step
                    Log.Message = IIf(Log.Code < 0, MG1.ErrorMessage(1, Math.Abs(G1.Error_Step)), MG1.ErrorMessage(0, Math.Abs(G1.Error_Step)))
                    If Err_G1 <> G1.Error_Step Then
                        ShowMessage("G1", MG1, G1.Error_Step)
                        Err_G1 = G1.Error_Step
                    End If
                Case Else
                    .Item(0, 0).Style.BackColor = Color.LightGreen
                    Btn_G1.BackColor = Color.LightGreen
                    Err_G1 = 0
            End Select
            .ClearSelection()
        End With

        With DGStep_G2
            .Item(1, 0).Value = G2.Run_Step
            If G2.Run_Step <> 999 Then
                .Item(2, 0).Value = IIf(G2.Run_Step < 0, G2_Step(1 + (LangIndex * 2), Math.Abs(G2.Run_Step)), G2_Step(0 + (LangIndex * 2), Math.Abs(G2.Run_Step)))
            Else
                .Item(2, 0).Value = G2_Step(0, Math.Abs(G2.Run_Step))
            End If
            .Item(3, 0).Value = G2.Error_Step
            If Temp_G2 <> G2.Run_Step Then
                ShowStepLogDGView_AddData(DataGridView6, "G2" & "(" & G2.Run_Step & ")" & "," & IIf(G2.Run_Step < 0, G2_Step(1 + (LangIndex * 2), Math.Abs(G2.Run_Step)), G2_Step(0 + (LangIndex * 2), Math.Abs(G2.Run_Step))) & "," & Now)
                Temp_G2 = G2.Run_Step
            End If
            Select Case G2.Run_Step
                Case 0, -100
                    .Item(0, 0).Style.BackColor = Color.Yellow
                    Btn_G2.BackColor = Color.Yellow
                    Err_G2 = 0
                Case 999
                    .Item(0, 0).Style.BackColor = Color.Pink
                    Btn_G2.BackColor = Color.Pink
                    Log.Zone = "G2"
                    Log.Code = G2.Error_Step
                    Log.Message = IIf(Log.Code < 0, MG2.ErrorMessage(1, Math.Abs(G2.Error_Step)), MG2.ErrorMessage(0, Math.Abs(G2.Error_Step)))
                    If Err_G2 <> G2.Error_Step Then
                        ShowMessage("G2", MG2, G2.Error_Step)
                        Err_G2 = G2.Error_Step
                    End If
                Case Else
                    .Item(0, 0).Style.BackColor = Color.LightGreen
                    Btn_G2.BackColor = Color.LightGreen
                    Err_G2 = 0
            End Select
            .ClearSelection()
        End With

        With DGStep_B5
            .Item(1, 0).Value = B5.Run_Step
            If B5.Run_Step <> 999 Then
                .Item(2, 0).Value = IIf(B5.Run_Step < 0, B5_Step(1 + (LangIndex * 2), Math.Abs(B5.Run_Step)), B5_Step(0 + (LangIndex * 2), Math.Abs(B5.Run_Step)))
            Else
                .Item(2, 0).Value = B5_Step(0, Math.Abs(B5.Run_Step))
            End If
            .Item(3, 0).Value = B5.Error_Step
            If Temp_B5 <> B5.Run_Step Then
                ShowStepLogDGView_AddData(DataGridView6, "B5" & "(" & B5.Run_Step & ")" & "," & IIf(B5.Run_Step < 0, B5_Step(1 + (LangIndex * 2), Math.Abs(B5.Run_Step)), B5_Step(0 + (LangIndex * 2), Math.Abs(B5.Run_Step))) & "," & Now)
                Temp_B5 = B5.Run_Step
            End If
            Select Case B5.Run_Step
                Case 0
                    .Item(0, 0).Style.BackColor = Color.Yellow
                    Btn_B5.BackColor = Color.Yellow
                    Err_B5 = 0
                Case 999
                    .Item(0, 0).Style.BackColor = Color.Pink
                    Btn_B5.BackColor = Color.Pink
                    Log.Zone = "B5"
                    Log.Code = B5.Error_Step
                    Log.Message = IIf(Log.Code < 0, MB5.ErrorMessage(1, Math.Abs(B5.Error_Step)), MB5.ErrorMessage(0, Math.Abs(B5.Error_Step)))
                    If Err_B5 <> B5.Error_Step Then
                        ShowMessage("B5", MB5, B5.Error_Step)
                        Err_B5 = B5.Error_Step
                    End If
                Case Else
                    .Item(0, 0).Style.BackColor = Color.LightGreen
                    Btn_B5.BackColor = Color.LightGreen
                    Err_B5 = 0
            End Select
            .ClearSelection()
        End With

        With DGStep_B4
            .Item(1, 0).Value = B4.Run_Step
            If B4.Run_Step <> 999 Then
                .Item(2, 0).Value = IIf(B4.Run_Step < 0, B4_Step(1 + (LangIndex * 2), Math.Abs(B4.Run_Step)), B4_Step(0 + (LangIndex * 2), Math.Abs(B4.Run_Step)))
            Else
                .Item(2, 0).Value = B4_Step(0, Math.Abs(B4.Run_Step))
            End If
            .Item(3, 0).Value = B4.Error_Step
            If Temp_B4 <> B4.Run_Step Then
                ShowStepLogDGView_AddData(DataGridView6, "B4" & "(" & B4.Run_Step & ")" & "," & IIf(B4.Run_Step < 0, B4_Step(1 + (LangIndex * 2), Math.Abs(B4.Run_Step)), B4_Step(0 + (LangIndex * 2), Math.Abs(B4.Run_Step))) & "," & Now)
                Temp_B4 = B4.Run_Step
            End If
            Select Case B4.Run_Step
                Case 0, -100
                    .Item(0, 0).Style.BackColor = Color.Yellow
                    Btn_B4.BackColor = Color.Yellow
                    Err_B4 = 0
                Case 999
                    .Item(0, 0).Style.BackColor = Color.Pink
                    Btn_B4.BackColor = Color.Pink
                    Log.Zone = "B4"
                    Log.Code = B4.Error_Step
                    Log.Message = IIf(Log.Code < 0, MB4.ErrorMessage(1, Math.Abs(B4.Error_Step)), MB4.ErrorMessage(0, Math.Abs(B4.Error_Step)))
                    If Err_B4 <> B4.Error_Step Then
                        ShowMessage("B4", MB4, B4.Error_Step)
                        Err_B4 = B4.Error_Step
                    End If
                Case Else
                    .Item(0, 0).Style.BackColor = Color.LightGreen
                    Btn_B4.BackColor = Color.LightGreen
                    Err_B4 = 0
            End Select
            .ClearSelection()
        End With

        'With DGStep_TapeTest
        '    .Item(1, 0).Value = TapeTest.Run_Step
        '    If TapeTest.Run_Step <> 999 Then
        '        .Item(2, 0).Value = IIf(TapeTest.Run_Step < 0, TapeTest_Step(1 + (LangIndex * 2), Math.Abs(TapeTest.Run_Step)), TapeTest_Step(0 + (LangIndex * 2), Math.Abs(TapeTest.Run_Step)))
        '    Else
        '        .Item(2, 0).Value = TapeTest_Step(0, Math.Abs(TapeTest.Run_Step))
        '    End If
        '    .Item(3, 0).Value = TapeTest.Error_Step
        '    If Temp_TapeTest <> TapeTest.Run_Step Then
        '        ShowStepLogDGView_AddData(DataGridView6, "TapeTest" & "(" & TapeTest.Run_Step & ")" & "," & IIf(TapeTest.Run_Step < 0, TapeTest_Step(1 + (LangIndex * 2), Math.Abs(TapeTest.Run_Step)), TapeTest_Step(0 + (LangIndex * 2), Math.Abs(TapeTest.Run_Step))) & "," & Now)
        '        Temp_TapeTest = TapeTest.Run_Step
        '    End If
        '    .ClearSelection()
        'End With
    End Sub


    Private Sub DT_Timer_Elapsed(sender As Object, e As Timers.ElapsedEventArgs) Handles DT_Timer.Elapsed
        For i As Integer = 1 To 1000
            If T(i).SOT = True Then
                T(i).Count = T(i).Count + 1
                T(i).ElapsedCount = T(i).Count
            Else
                T(i).Count = 0
            End If
        Next
    End Sub

    Private Sub VCByPass_CheckedChanged(sender As Object, e As EventArgs) Handles VCByPass.CheckedChanged
        If VCByPass.Checked = True Then
            Check.VC_CheckByPass = 1
        Else
            Check.VC_CheckByPass = 0
        End If
    End Sub
    Private Sub RowCheakPass_CheckedChanged(sender As Object, e As EventArgs) Handles RawCheakPass.CheckedChanged
        If RawCheakPass.Checked = True Then
            Check.Raw_CheckByPass = 1
        Else
            Check.Raw_CheckByPass = 0
        End If
    End Sub

    Public Function unitConver(Length As Integer, Angel As Integer, Offset As Integer)
        Dim i As Integer
        Dim Y As Single = Math.Cos((90 - Angel) * (Math.PI / 180))
        Dim mmtopulse As Integer = 1000 ' 1mm=1000pulse

        i = Math.Abs((Length + Offset) * mmtopulse / Y)

        Return i

    End Function

    Private Sub D_unitConver_btn_Click(sender As Object, e As EventArgs)
        Dim i As Integer = 1000 ' 1mm=1000pulse
    End Sub

    Private Sub txt_Op_TextChanged(sender As Object, e As EventArgs) Handles txt_Op.TextChanged
        Op_Num = txt_Op.Text
    End Sub

    Private Sub ToolStripBtnSavePath_Click(sender As Object, e As EventArgs) Handles ToolStripBtnSavePath.Click
        ShowUserLogDGView_AddData(DataGridView10, ToolStriplblUser.Text & "," & MsgBoxText(LangIndex, 71) & "," & Now) '2022/04/22
        SavePathSetting.ShowDialog()
    End Sub

    Private Sub ToolStripBtnRecipeSetting_Click(sender As Object, e As EventArgs) Handles ToolStripBtnRecipeSetting.Click
        ShowUserLogDGView_AddData(DataGridView10, ToolStriplblUser.Text & "," & MsgBoxText(LangIndex, 72) & "," & Now) '2022/04/22
        RecipeSetting.ShowDialog()
    End Sub
    Private Sub txt_LotID_Click(sender As Object, e As EventArgs) Handles txt_LotID.Click
        bufTextbox = sender
        Alpha.FormName = MsgBoxText(LangIndex, 76)
        txt_LotID.Text = Alpha.AlphaPadInput
    End Sub


    Private Sub txt_Op_Click(sender As Object, e As EventArgs) Handles txt_Op.Click
        bufTextbox = sender
        Alpha.FormName = MsgBoxText(LangIndex, 78)
        txt_Op.Text = Alpha.AlphaPadInput
    End Sub

    'Private Sub ToolStripButton1_Click(sender As Object, e As EventArgs) Handles ToolStripButton1.Click
    '    If SavePath <> "" Then
    '        System.Diagnostics.Process.Start(SavePath)
    '    Else
    '        System.Diagnostics.Process.Start(AppPath)
    '    End If
    'End Sub

    ''' <summary>
    ''' 計算顯示運作時間，待機時間，異常時間，班次資訊
    ''' </summary>
    ''' <remarks></remarks>

    Private Sub ActivationTimer_Elapsed(sender As Object, e As Timers.ElapsedEventArgs) Handles ActivationTimer.Elapsed         '2021/04/07 Rex
        '如果待機計時器正在執行中
        If Idle_Watch.IsRunning = True Then
            'TextBox99背景顏色為淺綠色
            TextBox99.BackColor = Color.LightGreen
            '如果待機計時器沒有執行
        Else
            'TextBox99背景顏色為#FFDCDCDC
            TextBox99.BackColor = Color.Gainsboro
        End If
        '如果異常計時器正在執行中
        If AlarmPC_Watch.IsRunning = True Or AlarmCoat_Watch.IsRunning = True Then
            'TextBox100背景顏色為淺綠色
            TextBox100.BackColor = Color.OrangeRed
            '如果異常計時器沒有執行
        Else
            'TextBox99背景顏色為淺綠色
            TextBox100.BackColor = Color.Gainsboro
        End If
        '如果沒有待機，沒有異常
        If Idle_Watch.IsRunning = False And AlarmPC_Watch.IsRunning = False And
            AlarmCoat_Watch.IsRunning = False Then
            'TextBox98背景顏色為淺綠色
            TextBox98.BackColor = Color.LightGreen
            '如果計時器沒有執行
        Else
            TextBox98.BackColor = Color.Gainsboro
        End If

        '2021/04/08 Rex
        Dim Ds As TimeSpan = Now - ActivationRec.BegTime
        '2021/04/20 Rex
        ActivationRec.IdleTime = Idle_Watch.Elapsed.TotalMilliseconds + ActivationRec.PrevIdleTime * 60 * 1000
        ActivationRec.AlarmCoatTime = AlarmCoat_Watch.Elapsed.TotalMilliseconds + ActivationRec.PrevAlarmCoatTime * 60 * 1000
        ActivationRec.AlarmPCTime = AlarmPC_Watch.Elapsed.TotalMilliseconds + ActivationRec.PrevAlarmPCTime * 60 * 1000

        '2021/04/27 Rex
        ActivationRec.Ratio = ((Ds.TotalMilliseconds + (ActivationRec.PrevWorkTime * 60 * 1000) - ActivationRec.IdleTime _
                               - ActivationRec.AlarmCoatTime - ActivationRec.AlarmPCTime) _
                               / ((ScheduleShiftTime(ActivationRec.PrevSchedule, 1) - ScheduleShiftTime(ActivationRec.PrevSchedule, 0)).TotalMilliseconds _
                               - Val(ScheduleShiftStr(ActivationRec.PrevSchedule, 2)) * 60 * 1000)) * 100

        Label146.Text = ActivationRec.BegTime
        Label147.Text = Format(ActivationRec.IdleTime / 1000 / 60, "#0.0") & "   min"
        Label148.Text = Format((ActivationRec.AlarmCoatTime + ActivationRec.AlarmPCTime) / 1000 / 60, "#0.0") & "   min"
        Label149.Text = Format(ActivationRec.Ratio, "#0.0") & "   %"
        Label152.Text = Format(Ds.TotalMinutes + ActivationRec.PrevWorkTime, "#0.0") & "   min"   '2021/05/08 Rex
        Label35.Text = Record.AlarmCount & " 次" '2022/10/27 Elliott
        '2021/04/27 Rex
        '時間比較(如果現在時間比早班開始時間還晚，而且比早班結束時間還早)
        If [DateTime].Compare(Now, ScheduleShiftTime(ScheduleCode.DayShift, 0)) >= 0 And [DateTime].Compare(Now, ScheduleShiftTime(ScheduleCode.DayShift, 1)) < 0 Then
            '現在班次 = 早班
            ActivationRec.NowSchedule = ScheduleCode.DayShift
            '2026/01/28 Elliott     2026/02/04 Elliott Mark
            'Label2.Text = MainText(LangIndex, 79) & "(" & ScheduleShiftStr(ScheduleCode.DayShift, 0) & "~" & ScheduleShiftStr(ScheduleCode.DayShift, 1) & ")"
            '2026/01/28 Elliott
            Label2.Text = "早班(" & ScheduleShiftStr(ScheduleCode.DayShift, 0) & "~" & ScheduleShiftStr(ScheduleCode.DayShift, 1) & ")"
            '時間比較(如果現在時間比中班開始時間還晚，而且比中班結束時間還早)
            'ElseIf [DateTime].Compare(Now, ScheduleShiftTime(ScheduleCode.AfternoonShift, 0)) >= 0 And [DateTime].Compare(Now, ScheduleShiftTime(ScheduleCode.AfternoonShift, 1)) < 0 Then
            '    '現在班次 = 中班
            '    ActivationRec.NowSchedule = ScheduleCode.AfternoonShift
            '    Label2.Text = "中班(" & ScheduleShiftStr(ScheduleCode.AfternoonShift, 0) & "~" & ScheduleShiftStr(ScheduleCode.AfternoonShift, 1) & ")"
            '    '時間比較(如果現在時間比晚班開始時間還晚，而且比晚班結束時間還早)
        ElseIf [DateTime].Compare(Now, ScheduleShiftTime(ScheduleCode.NightShift, 0)) >= 0 And [DateTime].Compare(Now, ScheduleShiftTime(ScheduleCode.NightShift, 1)) < 0 Then          '2021/10/07 Rex
            '現在班次 = 晚班
            ActivationRec.NowSchedule = ScheduleCode.NightShift
            '2026/01/28 Elliott     2026/02/04 Elliott Mark
            'Label2.Text = MainText(LangIndex, 80) & "(" & ScheduleShiftStr(ScheduleCode.NightShift, 0) & "~" & ScheduleShiftStr(ScheduleCode.NightShift, 1) & ")"
            '2026/01/28 Elliott 
            Label2.Text = "晚班(" & ScheduleShiftStr(ScheduleCode.NightShift, 0) & "~" & ScheduleShiftStr(ScheduleCode.NightShift, 1) & ")"
        Else
            '以上皆為否，現在班次=換日早班
            ActivationRec.NowSchedule = ScheduleCode.AddDayShift                '2021/10/08 Rex
            '2026/01/28 Elliott     2026/02/04 Elliott Mark
            'Label2.Text = MainText(LangIndex, 81)
            '2026/01/28 Elliott
            Label2.Text = "換日早班"
        End If

        ''若目前時間所屬班次與記錄不同，表示已換班，則各項累積時間應歸零
        ''2021/04/20 Rex
        If ActivationRec.NowSchedule <> ActivationRec.PrevSchedule Then
            If ActivationRec.NowSchedule > ActivationRec.PrevSchedule Then      '2021/04/22 Rex
                ActivationRec.EndTime = Now
                CreatFolder() '建立資料夾            '2021/07/01 Rex
                RecordActivation()
            End If

            If ActivationRec.NowSchedule = ScheduleCode.AddDayShift Then        '2021/10/08 Rex
                ActivationRec.NowSchedule = ScheduleCode.DayShift
                LoadScheduleShift()
            End If

            IniActivationRec()                                                  '2021/04/29-2 Rex
            'CreatFolder() '建立資料夾            '2021/06/01 Rex
        End If
    End Sub

    'Private Sub ToolStripButton2_Click(sender As Object, e As EventArgs) Handles ToolStripButton2.Click
    '    DataDeleteSetting.ShowDialog()

    'End Sub
    'Public Class C_UILanguage

    '    Dim CRM As System.ComponentModel.ComponentResourceManager

    '    Public Sub _Main(ByVal _Form As Windows.Forms.Form)

    '        '檢查引數
    '        If _Form Is Nothing Then
    '            _Form.Text = "Form"
    '            Throw New ArgumentNullException(_Form.Text)
    '        End If

    '        CRM = Nothing

    '        '切換介面顯示的語言
    '        Try
    '            CRM = New ComponentResourceManager(_Form.GetType)
    '            For Each Control As Control In _Form.Controls
    '                Control.Text = "Control"
    '                _Control_Resource(Control, CRM)
    '            Next
    '        Finally
    '            CRM = Nothing
    '        End Try

    '    End Sub

    '    Private Sub _Control_Resource(ByRef _Control As Control, ByRef _CRM As ComponentResourceManager)

    '        '檢查引數
    '        If _Control Is Nothing Then
    '            Throw New ArgumentNullException("Control")
    '        End If
    '        If _CRM Is Nothing Then
    '            Throw New ArgumentNullException("CRM")
    '        End If

    '        _CRM.ApplyResources(_Control, _Control.Name)

    '        If TypeOf _Control Is MenuStrip Then
    '            Dim MS As MenuStrip = CType(_Control, System.Windows.Forms.MenuStrip)
    '            For Each TSI As ToolStripItem In MS.Items
    '                _Strip_Resource(TSI, _CRM)
    '            Next
    '        ElseIf TypeOf _Control Is ToolStrip Then
    '            Dim TS As ToolStrip = CType(_Control, ToolStrip)
    '            For Each TSI As ToolStripItem In TS.Items
    '                _Strip_Resource(TSI, _CRM)
    '            Next
    '        ElseIf _Control.Controls.Count > 0 Then
    '            For Each Control As Control In _Control.Controls
    '                _Control_Resource(Control, _CRM)
    '            Next
    '        End If
    '    End Sub

    '    Private Sub _Strip_Resource(ByRef _TSI As ToolStripItem, ByRef _CRM As ComponentResourceManager)

    '        '檢查引數
    '        If _TSI Is Nothing Then
    '            Throw New ArgumentNullException("TSI")
    '        End If

    '        If _CRM Is Nothing Then
    '            Throw New ArgumentNullException("CRM")
    '        End If

    '        _CRM.ApplyResources(_TSI, _TSI.Name)

    '        If TypeOf _TSI Is ToolStripMenuItem Then
    '            Dim TSM As ToolStripMenuItem = CType(_TSI, ToolStripMenuItem)
    '            For Each TS As ToolStripItem In TSM.DropDownItems
    '                _Strip_Resource(TS, _CRM)
    '            Next
    '        End If

    '    End Sub

    'End Class


    Private Sub File_ANSI_2_UTF8(strSrc As String, strDst As String)
        Dim strData As String
        With CreateObject("ADODB.Stream")
            .Open()
            .Charset = "UTF-8"
            .LoadFromFile(strSrc)
            strData = .ReadText
            .Position = 0
            .Charset = "BIG5"
            .WriteText(strData)
            .SaveToFile(strDst, 2)
            .Close()
        End With
    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click

    End Sub


    Private Sub CheckBox1_CheckedChanged(sender As Object, e As EventArgs)

    End Sub

    Private Sub RadioButton1_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton1.CheckedChanged
        If MainformShownState = True Then
            If RadioButton1.Checked = True Then
                FuncFlag.LineActive = Flag.RunType.TwinLine
                WriteINI("System", "LineActive", FuncFlag.LineActive, Filename)
                A1_CanWork_ckb.Checked = True
                A2_CanWork_ckb.Checked = True
                B11_CanWork_ckb.Checked = True '2022/08/07
                B3_CanWork_ckb.Checked = True
                C1_CanWork_ckb.Checked = True
                D1_CanWork_ckb.Checked = True
                E1_CanWork_ckb.Checked = True
                F1_CanWork_ckb.Checked = True
                G1_CanWork_ckb.Checked = True
                B5_CanWork_ckb.Checked = True
                B12_CanWork_ckb.Checked = True
                B2_CanWork_ckb.Checked = True
                C2_CanWork_ckb.Checked = True
                D2_CanWork_ckb.Checked = True
                E2_CanWork_ckb.Checked = True
                F2_CanWork_ckb.Checked = True
                G2_CanWork_ckb.Checked = True
                B4_CanWork_ckb.Checked = True
            ElseIf RadioButton2.Checked = True Then
                FuncFlag.LineActive = Flag.RunType.RightLine
                WriteINI("System", "LineActive", FuncFlag.LineActive, Filename)
                A1_CanWork_ckb.Checked = True
                A2_CanWork_ckb.Checked = True
                B11_CanWork_ckb.Checked = False '2022/08/07
                B3_CanWork_ckb.Checked = False
                C1_CanWork_ckb.Checked = False
                D1_CanWork_ckb.Checked = False
                E1_CanWork_ckb.Checked = False
                F1_CanWork_ckb.Checked = False
                G1_CanWork_ckb.Checked = False
                B5_CanWork_ckb.Checked = False
                B12_CanWork_ckb.Checked = True
                B2_CanWork_ckb.Checked = True
                C2_CanWork_ckb.Checked = True
                D2_CanWork_ckb.Checked = True
                E2_CanWork_ckb.Checked = True
                F2_CanWork_ckb.Checked = True
                G2_CanWork_ckb.Checked = True
                B4_CanWork_ckb.Checked = True
            Else
                FuncFlag.LineActive = Flag.RunType.LeftLine
                WriteINI("System", "LineActive", FuncFlag.LineActive, Filename)
                A1_CanWork_ckb.Checked = True
                A2_CanWork_ckb.Checked = True
                B11_CanWork_ckb.Checked = True '2022/08/07
                B3_CanWork_ckb.Checked = True
                C1_CanWork_ckb.Checked = True
                D1_CanWork_ckb.Checked = True
                E1_CanWork_ckb.Checked = True
                F1_CanWork_ckb.Checked = True
                G1_CanWork_ckb.Checked = True
                B5_CanWork_ckb.Checked = True
                B12_CanWork_ckb.Checked = False
                B2_CanWork_ckb.Checked = False
                C2_CanWork_ckb.Checked = False
                D2_CanWork_ckb.Checked = False
                E2_CanWork_ckb.Checked = False
                F2_CanWork_ckb.Checked = False
                G2_CanWork_ckb.Checked = False
                B4_CanWork_ckb.Checked = False
            End If
        End If
    End Sub


    Private Sub Button2_Click_1(sender As Object, e As EventArgs)


        'Dim myreader As Microsoft.VisualBasic.FileIO.TextFieldParser
        'myreader = New Microsoft.VisualBasic.FileIO.TextFieldParser("D:\Gilliontec\313SBS\SysInfo\Language\Vietnamese6.csv", System.Text.Encoding.Default)
        'Dim readerdelimiters As String() = {","} '分隔字元
        'myreader.Delimiters = readerdelimiters
        'Dim ArrayData() As String
        'Do While Not myreader.EndOfData
        '    ArrayData = myreader.ReadFields()
        '    lbl_SysName.Text = ArrayData(0)
        '    lbl_LotID.Text = ArrayData(0)
        'Loop
        'Dim myreader As Microsoft.VisualBasic.FileIO.TextFieldParser '2022/07/01 Elliott 
        'myreader = New Microsoft.VisualBasic.FileIO.TextFieldParser("D:\Gilliontec\313SBS\SysInfo\Language\Vietnamese6.csv", System.Text.Encoding.Default)
        'Dim readerdelimiters As String() = {","} '分隔字元
        'myreader.Delimiters = readerdelimiters
        'Dim ArrayData() As String
        'Dim Ar1() As String
        'Dim Ar2() As String
        'Dim i As Integer
        'Do While Not myreader.EndOfData
        '    ArrayData = myreader.ReadFields()
        '    Ar1 = Split(ArrayData(0), "=")
        '    Ar2 = Split(Ar1(0), "_")
        '    TextBox1.Text = Ar2(1)
        '    i += 1
        'Loop

    End Sub

    Private Sub RB_Eng_CheckedChanged(sender As Object, e As EventArgs) Handles Mainform_Eng.CheckedChanged
        If Mainform_Cht.Checked = True Then
            LangIndex = 0
        ElseIf Mainform_Eng.Checked = True Then
            LangIndex = 1
        Else
            LangIndex = 2

        End If
        Try
            If FuncFlag.LangIniLoaded = True Then
                SwitchLanguage(LangIndex)
            End If
            UpdateListViewLanguage()        '2026/01/30 Elliott
        Catch ex As Exception

        End Try
    End Sub

    Private Sub RB_Vietnamese_CheckedChanged(sender As Object, e As EventArgs) Handles Mainform_Vietnamese.CheckedChanged
        If Mainform_Cht.Checked = True Then
            LangIndex = 0
        ElseIf Mainform_Eng.Checked = True Then
            LangIndex = 1
        Else
            LangIndex = 2

        End If
        Try
            If FuncFlag.LangIniLoaded = True Then
                SwitchLanguage(LangIndex)
            End If
            UpdateListViewLanguage()        '2026/01/30 Elliott
        Catch ex As Exception

        End Try
    End Sub

    Private Sub RadioButton2_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton2.CheckedChanged
        If MainformShownState = True Then
            If RadioButton1.Checked = True Then
                FuncFlag.LineActive = Flag.RunType.TwinLine
                WriteINI("System", "LineActive", FuncFlag.LineActive, Filename)
                A1_CanWork_ckb.Checked = True
                A2_CanWork_ckb.Checked = True
                B11_CanWork_ckb.Checked = True '2022/08/07
                B3_CanWork_ckb.Checked = True
                C1_CanWork_ckb.Checked = True
                D1_CanWork_ckb.Checked = True
                E1_CanWork_ckb.Checked = True
                F1_CanWork_ckb.Checked = True
                G1_CanWork_ckb.Checked = True
                B5_CanWork_ckb.Checked = True
                B12_CanWork_ckb.Checked = True
                B2_CanWork_ckb.Checked = True
                C2_CanWork_ckb.Checked = True
                D2_CanWork_ckb.Checked = True
                E2_CanWork_ckb.Checked = True
                F2_CanWork_ckb.Checked = True
                G2_CanWork_ckb.Checked = True
                B4_CanWork_ckb.Checked = True
            ElseIf RadioButton2.Checked = True Then
                FuncFlag.LineActive = Flag.RunType.RightLine
                WriteINI("System", "LineActive", FuncFlag.LineActive, Filename)
                A1_CanWork_ckb.Checked = True
                A2_CanWork_ckb.Checked = True
                B11_CanWork_ckb.Checked = False '2022/08/07
                B3_CanWork_ckb.Checked = False
                C1_CanWork_ckb.Checked = False
                D1_CanWork_ckb.Checked = False
                E1_CanWork_ckb.Checked = False
                F1_CanWork_ckb.Checked = False
                G1_CanWork_ckb.Checked = False
                B5_CanWork_ckb.Checked = False
                B12_CanWork_ckb.Checked = True
                B2_CanWork_ckb.Checked = True
                C2_CanWork_ckb.Checked = True
                D2_CanWork_ckb.Checked = True
                E2_CanWork_ckb.Checked = True
                F2_CanWork_ckb.Checked = True
                G2_CanWork_ckb.Checked = True
                B4_CanWork_ckb.Checked = True
            Else
                FuncFlag.LineActive = Flag.RunType.LeftLine
                WriteINI("System", "LineActive", FuncFlag.LineActive, Filename)
                A1_CanWork_ckb.Checked = True
                A2_CanWork_ckb.Checked = True
                B11_CanWork_ckb.Checked = True '2022/08/07
                B3_CanWork_ckb.Checked = True
                C1_CanWork_ckb.Checked = True
                D1_CanWork_ckb.Checked = True
                E1_CanWork_ckb.Checked = True
                F1_CanWork_ckb.Checked = True
                G1_CanWork_ckb.Checked = True
                B5_CanWork_ckb.Checked = True
                B12_CanWork_ckb.Checked = False
                B2_CanWork_ckb.Checked = False
                C2_CanWork_ckb.Checked = False
                D2_CanWork_ckb.Checked = False
                E2_CanWork_ckb.Checked = False
                F2_CanWork_ckb.Checked = False
                G2_CanWork_ckb.Checked = False
                B4_CanWork_ckb.Checked = False
            End If
        End If
    End Sub

    Private Sub RadioButton3_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton3.CheckedChanged
        If MainformShownState = True Then
            If RadioButton1.Checked = True Then
                FuncFlag.LineActive = Flag.RunType.TwinLine
                WriteINI("System", "LineActive", FuncFlag.LineActive, Filename)
                A1_CanWork_ckb.Checked = True
                A2_CanWork_ckb.Checked = True
                B11_CanWork_ckb.Checked = True '2022/08/07
                B3_CanWork_ckb.Checked = True
                C1_CanWork_ckb.Checked = True
                D1_CanWork_ckb.Checked = True
                E1_CanWork_ckb.Checked = True
                F1_CanWork_ckb.Checked = True
                G1_CanWork_ckb.Checked = True
                B5_CanWork_ckb.Checked = True
                B12_CanWork_ckb.Checked = True
                B2_CanWork_ckb.Checked = True
                C2_CanWork_ckb.Checked = True
                D2_CanWork_ckb.Checked = True
                E2_CanWork_ckb.Checked = True
                F2_CanWork_ckb.Checked = True
                G2_CanWork_ckb.Checked = True
                B4_CanWork_ckb.Checked = True
            ElseIf RadioButton2.Checked = True Then
                FuncFlag.LineActive = Flag.RunType.RightLine
                WriteINI("System", "LineActive", FuncFlag.LineActive, Filename)
                A1_CanWork_ckb.Checked = True
                A2_CanWork_ckb.Checked = True
                B11_CanWork_ckb.Checked = False '2022/08/07
                B3_CanWork_ckb.Checked = False
                C1_CanWork_ckb.Checked = False
                D1_CanWork_ckb.Checked = False
                E1_CanWork_ckb.Checked = False
                F1_CanWork_ckb.Checked = False
                G1_CanWork_ckb.Checked = False
                B5_CanWork_ckb.Checked = False
                B12_CanWork_ckb.Checked = True
                B2_CanWork_ckb.Checked = True
                C2_CanWork_ckb.Checked = True
                D2_CanWork_ckb.Checked = True
                E2_CanWork_ckb.Checked = True
                F2_CanWork_ckb.Checked = True
                G2_CanWork_ckb.Checked = True
                B4_CanWork_ckb.Checked = True
            Else
                FuncFlag.LineActive = Flag.RunType.LeftLine
                WriteINI("System", "LineActive", FuncFlag.LineActive, Filename)
                A1_CanWork_ckb.Checked = True
                A2_CanWork_ckb.Checked = True
                B11_CanWork_ckb.Checked = True '2022/08/07
                B3_CanWork_ckb.Checked = True
                C1_CanWork_ckb.Checked = True
                D1_CanWork_ckb.Checked = True
                E1_CanWork_ckb.Checked = True
                F1_CanWork_ckb.Checked = True
                G1_CanWork_ckb.Checked = True
                B5_CanWork_ckb.Checked = True
                B12_CanWork_ckb.Checked = False
                B2_CanWork_ckb.Checked = False
                C2_CanWork_ckb.Checked = False
                D2_CanWork_ckb.Checked = False
                E2_CanWork_ckb.Checked = False
                F2_CanWork_ckb.Checked = False
                G2_CanWork_ckb.Checked = False
                B4_CanWork_ckb.Checked = False
            End If
        End If
    End Sub

    Private Sub A1_CanWork_ckb_CheckedChanged(sender As Object, e As EventArgs) Handles A1_CanWork_ckb.CheckedChanged
        If A1_CanWork_ckb.Checked = True Then
            Check.A1_CanWork = 1
        Else
            Check.A1_CanWork = 0
        End If
    End Sub

    Private Sub A2_CanWork_ckb_CheckedChanged(sender As Object, e As EventArgs) Handles A2_CanWork_ckb.CheckedChanged
        If A2_CanWork_ckb.Checked = True Then
            Check.A2_CanWork = 1
        Else
            Check.A2_CanWork = 0
        End If
    End Sub

    Private Sub B11_CanWork_ckb_CheckedChanged(sender As Object, e As EventArgs) Handles B11_CanWork_ckb.CheckedChanged
        If B11_CanWork_ckb.Checked = True Then
            Check.B11_CanWork = 1
        Else
            Check.B11_CanWork = 0
        End If
    End Sub

    Private Sub B3_CanWork_ckb_CheckedChanged(sender As Object, e As EventArgs) Handles B3_CanWork_ckb.CheckedChanged
        If B3_CanWork_ckb.Checked = True Then
            Check.B3_CanWork = 1
        Else
            Check.B3_CanWork = 0
        End If
    End Sub

    Private Sub C1_CanWork_ckb_CheckedChanged(sender As Object, e As EventArgs) Handles C1_CanWork_ckb.CheckedChanged
        If C1_CanWork_ckb.Checked = True Then
            Check.C1_CanWork = 1
        Else
            Check.C1_CanWork = 0
        End If
    End Sub

    Private Sub D1_CanWork_ckb_CheckedChanged(sender As Object, e As EventArgs) Handles D1_CanWork_ckb.CheckedChanged
        If D1_CanWork_ckb.Checked = True Then
            Check.D1_CanWork = 1
        Else
            Check.D1_CanWork = 0
        End If
    End Sub

    Private Sub E1_CanWork_ckb_CheckedChanged(sender As Object, e As EventArgs) Handles E1_CanWork_ckb.CheckedChanged
        If E1_CanWork_ckb.Checked = True Then
            Check.E1_CanWork = 1
        Else
            Check.E1_CanWork = 0
        End If
    End Sub

    Private Sub F1_CanWork_ckb_CheckedChanged(sender As Object, e As EventArgs) Handles F1_CanWork_ckb.CheckedChanged
        If F1_CanWork_ckb.Checked = True Then
            Check.F1_CanWork = 1
        Else
            Check.F1_CanWork = 0
        End If
    End Sub

    Private Sub G1_CanWork_ckb_CheckedChanged(sender As Object, e As EventArgs) Handles G1_CanWork_ckb.CheckedChanged
        If G1_CanWork_ckb.Checked = True Then
            Check.G1_CanWork = 1
        Else
            Check.G1_CanWork = 0
        End If
    End Sub

    Private Sub B5_CanWork_ckb_CheckedChanged(sender As Object, e As EventArgs) Handles B5_CanWork_ckb.CheckedChanged
        If B5_CanWork_ckb.Checked = True Then
            Check.B5_CanWork = 1
        Else
            Check.B5_CanWork = 0
        End If
    End Sub

    Private Sub B12_CanWork_ckb_CheckedChanged(sender As Object, e As EventArgs) Handles B12_CanWork_ckb.CheckedChanged
        If B12_CanWork_ckb.Checked = True Then
            Check.B12_CanWork = 1
        Else
            Check.B12_CanWork = 0
        End If
    End Sub

    Private Sub B2_CanWork_ckb_CheckedChanged(sender As Object, e As EventArgs) Handles B2_CanWork_ckb.CheckedChanged
        If B2_CanWork_ckb.Checked = True Then
            Check.B2_CanWork = 1
        Else
            Check.B2_CanWork = 0
        End If
    End Sub

    Private Sub C2_CanWork_ckb_CheckedChanged(sender As Object, e As EventArgs) Handles C2_CanWork_ckb.CheckedChanged
        If C2_CanWork_ckb.Checked = True Then
            Check.C2_CanWork = 1
        Else
            Check.C2_CanWork = 0
        End If
    End Sub

    Private Sub D2_CanWork_ckb_CheckedChanged(sender As Object, e As EventArgs) Handles D2_CanWork_ckb.CheckedChanged
        If D2_CanWork_ckb.Checked = True Then
            Check.D2_CanWork = 1
        Else
            Check.D2_CanWork = 0
        End If
    End Sub

    Private Sub E2_CanWork_ckb_CheckedChanged(sender As Object, e As EventArgs) Handles E2_CanWork_ckb.CheckedChanged
        If E2_CanWork_ckb.Checked = True Then
            Check.E2_CanWork = 1
        Else
            Check.E2_CanWork = 0
        End If
    End Sub

    Private Sub F2_CanWork_ckb_CheckedChanged(sender As Object, e As EventArgs) Handles F2_CanWork_ckb.CheckedChanged
        If F2_CanWork_ckb.Checked = True Then
            Check.F2_CanWork = 1
        Else
            Check.F2_CanWork = 0
        End If
    End Sub

    Private Sub G2_CanWork_ckb_CheckedChanged(sender As Object, e As EventArgs) Handles G2_CanWork_ckb.CheckedChanged
        If G2_CanWork_ckb.Checked = True Then
            Check.G2_CanWork = 1
        Else
            Check.G2_CanWork = 0
        End If
    End Sub

    Private Sub B4_CanWork_ckb_CheckedChanged(sender As Object, e As EventArgs) Handles B4_CanWork_ckb.CheckedChanged
        If B4_CanWork_ckb.Checked = True Then
            Check.B4_CanWork = 1
        Else
            Check.B4_CanWork = 0
        End If
    End Sub

    Private Sub Button19_Click(sender As Object, e As EventArgs)
        UserPermission = 1
    End Sub

    Private Sub btnOneStep_Click(sender As Object, e As EventArgs) Handles btnOneStep.Click
        FuncFlag.StepTrig = True
    End Sub



    Private Sub btn_reset_Click(sender As Object, e As EventArgs) Handles btn_reset.Click
        'If MainRun.Run_Step = 996 Then
        If MessageBox.Show("是否確定要執行全機回Home!?", MsgBoxText(LangIndex, 1), MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = Windows.Forms.DialogResult.Yes Then
            MainRun.Run_Step = -100
            'RunState = 4
            'Run_State = 4 '(0=Idle, 1=Run, 2=Alarm, 3=Stop, 4=recover, 5=Retest)
            ShowUserLogDGView_AddData(DataGridView10, ToolStriplblUser.Text & "," & MsgBoxText(LangIndex, 99) & "," & Now)
            LblStation.Text = "站別"
            LblSlove.Text = "解決方法"
            LblMessage.Text = "錯誤訊息"
            PictureBox4.Image = Nothing
            PictureBox2.Image = Nothing
            btn_reset.Enabled = False

        End If
        'Else
        'MessageBox.Show("請按停止鈕後再按初始化機台!", MsgBoxText(LangIndex, 1), MessageBoxButtons.OK, MessageBoxIcon.Warning)
        'End If
    End Sub


    Private Sub Mainform_TestRun_CheckedChanged(sender As Object, e As EventArgs)

    End Sub

    Private Sub Mainform_StepRun_CheckedChanged(sender As Object, e As EventArgs) Handles Mainform_StepRun.CheckedChanged
        If MainformShownState = True Then
            If Mainform_AutoRun.Checked = True Then
                FuncFlag.RunMode = Flag.CtrlType.AutoRun
                btnOneStep.Enabled = False
                btnOneStep.Visible = False
            Else
                FuncFlag.RunMode = Flag.CtrlType.StepRun
                btnOneStep.Enabled = True
                btnOneStep.Visible = True
            End If
        End If
    End Sub

    Private Sub btn_COM3_Close_Click(sender As Object, e As EventArgs)
        ITVCom(0).SerialPort.Close()
    End Sub

    Private Sub btn_COM21_Close_Click(sender As Object, e As EventArgs)
        ITVCom(1).SerialPort.Close()
    End Sub


    Private Sub Chk_F2ByPass_CheckedChanged(sender As Object, e As EventArgs) Handles Chk_F2ByPass.CheckedChanged
        If Chk_F2ByPass.Checked = True Then
            F2ByPass = True
        Else
            F2ByPass = False
        End If
    End Sub




    Private Sub Button25_Click(sender As Object, e As EventArgs)
        F2Setting.Show()
    End Sub


    Private Sub Btn_A1_Click(sender As Object, e As EventArgs) Handles Btn_A1.Click, Btn_A2.Click, Btn_B3.Click, Btn_C1.Click, Btn_D1.Click, Btn_E1.Click, Btn_F1.Click, Btn_G1.Click, Btn_B5.Click, Btn_B11.Click _
                                                                                                , Btn_B2.Click, Btn_C2.Click, Btn_D2.Click, Btn_E2.Click, Btn_F2.Click, Btn_G2.Click, Btn_B4.Click, Btn_B12.Click
        Dim btn As Button
        btn = CType(sender, Button)
        If Not btn.BackColor = Color.Pink Then Exit Sub
        TabControl2.SelectedIndex = 4

        Select Case btn.Text
            Case "A1"
                ShowMessage("A1", MA1, A1.Error_Step)
                TabControl2.SelectedIndex = 4
            Case "A2"
                ShowMessage("A2", MA2, A2.Error_Step)
                TabControl2.SelectedIndex = 4
            Case "B2"
                ShowMessage("B2", MB2, B2.Error_Step)
                'If MessageBox.Show("貼膠失敗，是否重貼一次?", "貼膠失敗!", MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.Yes Then

                'End If
                TabControl2.SelectedIndex = 4
            Case "B3"
                ShowMessage("B3", MB3, B3.Error_Step)

                TabControl2.SelectedIndex = 4
            Case "C1"
                ShowMessage("C1", MC1, C1.Error_Step)
                TabControl2.SelectedIndex = 4
            Case "C2"
                ShowMessage("C2", MC2, C2.Error_Step)
                TabControl2.SelectedIndex = 4
            Case "D1"
                ShowMessage("D1", MD1, D1.Error_Step)
                TabControl2.SelectedIndex = 4
            Case "D2"
                ShowMessage("D2", MD2, D2.Error_Step)
                TabControl2.SelectedIndex = 4
            Case "E1"
                ShowMessage("E1", ME1, E1.Error_Step)
                TabControl2.SelectedIndex = 4
            Case "E2"
                ShowMessage("E2", ME2, E2.Error_Step)
                TabControl2.SelectedIndex = 4
            Case "F1"
                ShowMessage("F1", MF1, F1.Error_Step)
                TabControl2.SelectedIndex = 4
            Case "F2"
                ShowMessage("F2", MF2, F2.Error_Step)
                TabControl2.SelectedIndex = 4
            Case "G1"
                ShowMessage("G1", MG1, G1.Error_Step)
                TabControl2.SelectedIndex = 4
            Case "G2"
                ShowMessage("G2", MG2, G2.Error_Step)
                TabControl2.SelectedIndex = 4
            Case "B4"
                ShowMessage("B4", MB4, B4.Error_Step)
                TabControl2.SelectedIndex = 4
            Case "B5"
                ShowMessage("B5", MB5, B5.Error_Step)
                TabControl2.SelectedIndex = 4
            Case "B11"
                ShowMessage("B11", MB11, B11.Error_Step)
                TabControl2.SelectedIndex = 4
            Case "B12"
                ShowMessage("B12", MB12, B12.Error_Step)
                TabControl2.SelectedIndex = 4
        End Select
    End Sub

    Private Sub Chk_F1ByPass_CheckedChanged(sender As Object, e As EventArgs) Handles Chk_F1ByPass.CheckedChanged
        If Chk_F1ByPass.Checked = True Then
            F1ByPass = 1
        Else
            F1ByPass = 0
        End If
    End Sub
    Private Sub RB_Lift_Mylar_CheckedChanged(sender As Object, e As EventArgs) Handles RB_Lift_Mylar.CheckedChanged
        'If MainformShownState = True Then
        '    If RB_Lift_Mylar.Checked = True Then
        '        FuncFlag.Lift_Mylar = 1
        '        ShowUserLogDGView_AddData(DataGridView10, ToolStriplblUser.Text  & "," & MsgBoxText(LangIndex, 92) & "," & Now)
        '    Else
        '        FuncFlag.Lift_Mylar = 0
        '        ShowUserLogDGView_AddData(DataGridView10, ToolStriplblUser.Text  & "," & MsgBoxText(LangIndex, 93) & "," & Now)
        '    End If
        'End If
    End Sub
    Private Sub RB_NoLift_Mylar_CheckedChanged(sender As Object, e As EventArgs) Handles RB_NoLift_Mylar.CheckedChanged
        'If MainformShownState = True Then
        '    If RB_Lift_Mylar.Checked = True Then
        '        FuncFlag.Lift_Mylar = 1
        '    Else
        '        FuncFlag.Lift_Mylar = 0
        '    End If
        'End If
    End Sub

    Private Sub RB_A1ClapBoard_CheckedChanged(sender As Object, e As EventArgs) Handles RB_A1ClapBoard.CheckedChanged
        'If MainformShownState = True Then
        '    If RB_A1ClapBoard.Checked = True Then
        '        FuncFlag.A1ClapBoardMode = 1
        '        ShowUserLogDGView_AddData(DataGridView10, ToolStriplblUser.Text  & "," & MsgBoxText(LangIndex, 90) & "," & Now)
        '    Else
        '        FuncFlag.A1ClapBoardMode = 0
        '        ShowUserLogDGView_AddData(DataGridView10, ToolStriplblUser.Text  & "," & MsgBoxText(LangIndex, 91) & "," & Now)
        '    End If
        'End If
    End Sub

    Private Sub RB_NoClapBoard_CheckedChanged(sender As Object, e As EventArgs) Handles RB_A1NoClapBoard.CheckedChanged
        'If MainformShownState = True Then
        '    If RB_A1ClapBoard.Checked = True Then
        '        FuncFlag.A1ClapBoardMode = 1
        '    Else
        '        FuncFlag.A1ClapBoardMode = 0
        '    End If
        'End If
    End Sub

    Private Sub Chk_TestRun_CheckedChanged(sender As Object, e As EventArgs) Handles Chk_TestRun.CheckedChanged
        FuncFlag.TestRun = Chk_TestRun.Checked
    End Sub
    Private Sub NumF1_Roll_Compare_Count_ValueChanged(sender As Object, e As EventArgs) Handles Num_Roll_Compare_Count.ValueChanged
        If MainformShownState = True Then
            WriteINI("F2Setting", "Roll_Compare_Count", Num_Roll_Compare_Count.Value, Filename)
            'ShowUserLogDGView_AddData(DataGridView10, ToolStriplblUser.Text  & "," & "設定運作" & Num_Roll_Compare_Count.Value & "次後清潔" & "," & Now)
            F2_Roll_Compare_Count = Num_Roll_Compare_Count.Value
            F1_Roll_Compare_Count = Num_Roll_Compare_Count.Value
        End If



    End Sub

    Private Sub RB_ClapBoard_CheckedChanged(sender As Object, e As EventArgs) Handles RB_ClapBoard.CheckedChanged
        'If MainformShownState = True Then
        '    If RB_ClapBoard.Checked = True Then
        '        FuncFlag.ClapBoardMode = 1
        '        ShowUserLogDGView_AddData(DataGridView10, ToolStriplblUser.Text  & "," & MsgBoxText(LangIndex, 97) & "," & Now)
        '    Else
        '        FuncFlag.ClapBoardMode = 0
        '        ShowUserLogDGView_AddData(DataGridView10, ToolStriplblUser.Text  & "," & MsgBoxText(LangIndex, 98) & "," & Now)
        '    End If
        'End If
    End Sub

    Private Sub RB_NoClapBoard_CheckedChanged_1(sender As Object, e As EventArgs) Handles RB_NoClapBoard.CheckedChanged
        'If MainformShownState = True Then
        '    If RB_Chk_ClapBoard.Checked = True Then
        '        FuncFlag.ClapBoardMode = 1
        '    Else
        '        FuncFlag.ClapBoardMode = 0
        '    End If
        'End If
    End Sub


    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        TestRun.Show()
    End Sub

    Private Sub Chk_D1ByPass_CheckedChanged(sender As Object, e As EventArgs) Handles Chk_D1ByPass.CheckedChanged
        If Chk_D1ByPass.Checked = True Then
            D1ByPass = True
        Else
            D1ByPass = False
        End If
    End Sub

    Private Sub Chk_D2ByPass_CheckedChanged(sender As Object, e As EventArgs) Handles Chk_D2ByPass.CheckedChanged
        If Chk_D2ByPass.Checked = True Then
            D2ByPass = True
        Else
            D2ByPass = False
        End If
    End Sub

    Private Sub Btn_LoadCellToZero_Click(sender As Object, e As EventArgs) Handles Btn_LoadCellToZero.Click
        'ReturnToZero()
        If Btn_LoadCellToZero.Text = "左側夾持汽缸關閉" Then
            DMCard(NodeType.IOIdx).D_OUT.Status_B(48) = True
        End If
        If Btn_LoadCellToZero.Text = "左側夾持汽缸打開" Then
            DMCard(NodeType.IOIdx).D_OUT.Status_B(48) = False
        End If

    End Sub

    Private Sub Btn_AddGuides_Click(sender As Object, e As EventArgs) Handles Btn_AddGuides.Click
        If AddGuides = 0 Then
            DMCard(NodeType.IOIdx).D_OUT.Status_B(29) = True 'D1左導板橫移汽缸 DO_29 ON
            DMCard(NodeType.IOIdx).D_OUT.Status_B(73) = True 'D2右導板橫移汽缸 DO_73 ON
            AddGuides = 1
            Btn_AddGuides.Text = "補充導板中"

        Else
            DMCard(NodeType.IOIdx).D_OUT.Status_B(29) = False 'D1左導板橫移汽缸 DO_29 ON
            DMCard(NodeType.IOIdx).D_OUT.Status_B(73) = False 'D2右導板橫移汽缸 DO_73 ON
            AddGuides = 0
            Btn_AddGuides.Text = "補充導板"
        End If
        'LoadCell.Close()
        'ComPortOpen()
    End Sub

    Private Sub Btn_EndBatch_Click(sender As Object, e As EventArgs) Handles btn_EndBatch.Click
        If btn_EndBatch.Text = "右側夾持汽缸關閉" Then
            DMCard(NodeType.IOIdx).D_OUT.Status_B(92) = True
        End If
        If btn_EndBatch.Text = "右側夾持汽缸打開" Then
            DMCard(NodeType.IOIdx).D_OUT.Status_B(92) = False
        End If

        'B11.Finished = False
        'B12.Finished = False
        'If Run_State = 1 Or Run_State = 4 Then
        '    If Can_EndBatch = True Then

        '        If DMCard(NodeType.IOIdx).D_IN.Status_B(14) = False Then
        '            EndBatch = True
        '        End If
        '    End If
        'End If
        'btn_reset.Enabled = False
    End Sub




    Private Sub NumericUpDown1_ValueChanged(sender As Object, e As EventArgs) Handles NumericUpDown1.ValueChanged
        Lift_Mylar_Count = NumericUpDown1.Value
    End Sub



    Private Sub RB_NoBlock_CheckedChanged(sender As Object, e As EventArgs) Handles RB_NoBlock.CheckedChanged
        If MainformShownState = True Then
            If RB_NoBlock.Checked = True Then
                FuncFlag.Block = False
            Else
                FuncFlag.Block = True
            End If
        End If
    End Sub



    Private Sub RB_Block_CheckedChanged(sender As Object, e As EventArgs) Handles RB_Block.CheckedChanged
        If MainformShownState = True Then
            If RB_Block.Checked = True Then
                FuncFlag.Block = True
            Else
                FuncFlag.Block = False
            End If
        End If
    End Sub

    Private Sub Button8_Click(sender As Object, e As EventArgs) Handles Button8.Click
        F2Setting.Show()
    End Sub

    Private Sub NumericUpDown2_ValueChanged(sender As Object, e As EventArgs) Handles NumericUpDown2.ValueChanged
        If MainformShownState = True Then
            LoadCellRptCount = NumericUpDown2.Value
            WriteINI("LoadCell", "RepeatCount", NumericUpDown2.Value, Filename) '2023/04/12 Elliott
        End If
    End Sub

    Private Sub Ckb_NoClearRecipe_CheckedChanged_1(sender As Object, e As EventArgs) Handles Ckb_NoClearRecipe.CheckedChanged
        If Ckb_NoClearRecipe.Checked = True Then
            NoClearRecipe = True
        Else
            NoClearRecipe = False
        End If
    End Sub
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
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

    Private Sub Btn_B3_PushOffset_Click(sender As Object, e As EventArgs) Handles Btn_B3_PushOffset.Click
        If MainformShownState = True Then
            WriteINI("System", "B3Offset", NumericUpDown6.Value, Filename)
            B3_Offset = NumericUpDown6.Value
        End If
    End Sub

    Private Sub Btn_B2_PushOffset_Click(sender As Object, e As EventArgs) Handles Btn_B2_PushOffset.Click
        If MainformShownState = True Then
            WriteINI("System", "B2Offset", NumericUpDown5.Value, Filename)
            B2_Offset = NumericUpDown5.Value
        End If
    End Sub

    Private Sub Btn_B3_BackOffset_Click(sender As Object, e As EventArgs) Handles Btn_B3_BackOffset.Click
        If MainformShownState = True Then
            WriteINI("System", "B3BackOffset", NumericUpDown4.Value, Filename)
            B3_BackOffset = NumericUpDown4.Value
        End If
    End Sub

    Private Sub Btn_B2_BackOffset_Click(sender As Object, e As EventArgs) Handles Btn_B2_BackOffset.Click
        If MainformShownState = True Then
            WriteINI("System", "B2BackOffset", NumericUpDown3.Value, Filename)
            B2_BackOffset = NumericUpDown3.Value
        End If
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        If MainformShownState = True Then
            WriteINI("System", "B2RepeatAmount", NumericUpDown8.Value, Filename)
            B2RepeatAmount = NumericUpDown8.Value
        End If
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        If MainformShownState = True Then
            WriteINI("System", "B3RepeatAmount", NumericUpDown7.Value, Filename)
            B3RepeatAmount = NumericUpDown7.Value
        End If
    End Sub

    Private Sub NumericUpDown9_ValueChanged(sender As Object, e As EventArgs) Handles NumericUpDown9.ValueChanged
        If MainformShownState = True Then
            LoadCellMaximum = NumericUpDown9.Value
            WriteINI("LoadCell", "Maximum", NumericUpDown9.Value, Filename)
        End If
    End Sub

    Private Sub NumericUpDown10_ValueChanged(sender As Object, e As EventArgs) Handles NumericUpDown10.ValueChanged
        If MainformShownState = True Then
            LoadCellMinimum = NumericUpDown10.Value
            WriteINI("LoadCell", "Minimum", NumericUpDown10.Value, Filename)
        End If
    End Sub

    Private Sub NumericUpDown11_ValueChanged(sender As Object, e As EventArgs) Handles NumericUpDown11.ValueChanged
        If MainformShownState = True Then
            LoadCellTime = NumericUpDown11.Value
            WriteINI("LoadCell", "Time", NumericUpDown11.Value, Filename)
        End If
    End Sub

    Private Sub Ckb_VacuumDelay_CheckedChanged(sender As Object, e As EventArgs) Handles Ckb_VacuumDelay.CheckedChanged
        If MainformShownState = True Then
            If Ckb_VacuumDelay.Checked = True Then
                FuncFlag.VacuumDelay = True
                WriteINI("System", "VacuumDelay", "True", Filename)
            Else
                FuncFlag.VacuumDelay = False
                WriteINI("System", "VacuumDelay", "False", Filename)
            End If
        End If
    End Sub

    Private Sub Ckb_Lift_Mylar2_CheckedChanged(sender As Object, e As EventArgs) Handles Ckb_A1_blow.CheckedChanged
        If MainformShownState = True Then
            If Ckb_A1_blow.Checked = True Then
                FuncFlag.A1_Blow = True
                WriteINI("System", "A1_blow", "True", Filename)
            Else
                FuncFlag.A1_Blow = False
                WriteINI("System", "A1_blow", "False", Filename)
            End If
        End If
    End Sub

    Private Sub RadioButton4_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton4.CheckedChanged
        If MainformShownState = True Then
            If RadioButton4.Checked = True Then
                FuncFlag.Lift_Mode = 0
                WriteINI("System", "Lift_Mode", 0, Filename)
            End If
        End If
    End Sub

    Private Sub RadioButton5_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton5.CheckedChanged
        If MainformShownState = True Then
            If RadioButton5.Checked = True Then
                FuncFlag.Lift_Mode = 1
                WriteINI("System", "Lift_Mode", 1, Filename)
            End If
        End If
    End Sub

    Private Sub RadioButton6_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton6.CheckedChanged
        If MainformShownState = True Then
            If RadioButton6.Checked = True Then
                FuncFlag.Lift_Mode = 2
                WriteINI("System", "Lift_Mode", 2, Filename)
            End If
        End If
    End Sub

    Private Sub Ckb_LoadCell_CheckedChanged(sender As Object, e As EventArgs) Handles Ckb_LoadCell.CheckedChanged
        If MainformShownState = True Then
            If Ckb_LoadCell.Checked = True Then
                FuncFlag.LoadCell = True
                WriteINI("System", "LoadCell", "True", Filename)
            Else
                FuncFlag.LoadCell = False
                WriteINI("System", "LoadCell", "False", Filename)
            End If
        End If
    End Sub

    Private Sub Ckb_FingerLift_CheckedChanged(sender As Object, e As EventArgs) Handles Ckb_FingerLift.CheckedChanged
        If MainformShownState = True Then
            If Ckb_FingerLift.Checked = True Then
                FuncFlag.Finger_Lift = True
                WriteINI("System", "FingerLift", "True", Filename)
            Else
                FuncFlag.Finger_Lift = False
                WriteINI("System", "FingerLift", "False", Filename)
            End If
        End If
    End Sub

    Private Sub Ckb_RepeatVacuum_CheckedChanged(sender As Object, e As EventArgs) Handles Ckb_RepeatVacuum.CheckedChanged
        If MainformShownState = True Then
            If Ckb_RepeatVacuum.Checked = True Then
                FuncFlag.RepeatVacuum = True
                WriteINI("System", "RepeatVacuum", "True", Filename)
            Else
                FuncFlag.RepeatVacuum = False
                WriteINI("System", "RepeatVacuum", "False", Filename)
            End If
        End If
    End Sub

    Private Sub Ckb_A1Up_CheckedChanged(sender As Object, e As EventArgs) Handles Ckb_A1Up.CheckedChanged
        If MainformShownState = True Then
            If Ckb_A1Up.Checked = True Then
                A1_Up = True
                WriteINI("System", "A1_Up", "True", Filename)
            Else
                A1_Up = False
                WriteINI("System", "A1_Up", "False", Filename)
            End If
        End If
    End Sub

    Private Sub Ckb_AutoRecover_CheckedChanged(sender As Object, e As EventArgs) Handles Ckb_AutoRecover.CheckedChanged
        If MainformShownState = True Then
            If Ckb_AutoRecover.Checked = True Then
                FuncFlag.AutoRecover = True
                WriteINI("System", "AutoRecover", "True", Filename)
            Else
                FuncFlag.AutoRecover = False
                WriteINI("System", "AutoRecover", "False", Filename)
            End If
        End If
    End Sub

    Private Sub NumUpDown_A1_blow_ValueChanged(sender As Object, e As EventArgs) Handles NumUpDown_A1_blow.ValueChanged
        If MainformShownState = True Then
            A1_blow_Time = NumUpDown_A1_blow.Value
            WriteINI("System", "A1_blow_Time", NumUpDown_A1_blow.Value, Filename)
        End If
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Dim value(0) As Integer '2023/06/28 Elliott
        value(0) = Val(37905)
        ModClient2.WriteMultipleRegisters(8, value)
    End Sub

    Private Sub Button7_Click_1(sender As Object, e As EventArgs) Handles Button7.Click
        Dim value(0) As Integer '2023/06/28 Elliott
        value(0) = Val(0)
        ModClient2.WriteMultipleRegisters(8, value)
    End Sub

    Private Sub Button10_Click(sender As Object, e As EventArgs) Handles Button10.Click
        Dim value(0) As Integer '2023/06/28 Elliott
        value(0) = Val(37905)
        ModClient.WriteMultipleRegisters(8, value)
    End Sub

    Private Sub Button9_Click(sender As Object, e As EventArgs) Handles Button9.Click
        Dim value(0) As Integer '2023/06/28 Elliott
        value(0) = Val(0)
        ModClient.WriteMultipleRegisters(8, value)
    End Sub

    Private Sub lbl_SysName_Click(sender As Object, e As EventArgs) Handles lbl_SysName.Click

    End Sub

    Private Sub Button11_Click(sender As Object, e As EventArgs) Handles Button11.Click
        Dim value(0) As Integer '2023/06/28 Elliott
        value(0) = Val(8)
        ModClient2.WriteMultipleRegisters(8, value)
    End Sub

    Private Sub Button12_Click(sender As Object, e As EventArgs) Handles Button12.Click
        Dim value(0) As Integer '2023/06/28 Elliott
        value(0) = Val(8)
        ModClient.WriteMultipleRegisters(8, value)
    End Sub

    Private Sub Button13_Click(sender As Object, e As EventArgs) Handles Button13.Click
        If MainformShownState = True Then
            WriteINI("System", "B2Press_Count", NumericUpDown12.Value, Filename)
            B2Press_Count = NumericUpDown12.Value
        End If
    End Sub

    Private Sub Button14_Click(sender As Object, e As EventArgs) Handles Button14.Click
        If MainformShownState = True Then
            WriteINI("System", "B3Press_Count", NumericUpDown13.Value, Filename)
            B3Press_Count = NumericUpDown13.Value
        End If
    End Sub

    Private Sub CheckBox1_CheckedChanged_1(sender As Object, e As EventArgs) Handles CheckBox1.CheckedChanged
        If CheckBox1.Checked = True Then
            B2_2Step_Push = True
            B3_2Step_Push = True
        Else
            B2_2Step_Push = False
            B3_2Step_Push = False
        End If
    End Sub

    Private Sub Button15_Click(sender As Object, e As EventArgs) Handles Button15.Click
        WriteINI("System", "F1_Total_Roll_Count", F1_Total_Roll_Count, Filename) '2023/09/26 Elliott
    End Sub

    Private Sub Button16_Click(sender As Object, e As EventArgs) Handles Button16.Click
        WriteINI("System", "F2_Total_Roll_Count", F2_Total_Roll_Count, Filename) '2023/09/26 Elliott
    End Sub

    Private Sub CheckBox2_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox2.CheckedChanged '2023/10/16 Elliott
        If CheckBox2.Checked = True Then
            B2_Rolling_foward = True
            B3_Rolling_foward = True
        Else
            B2_Rolling_foward = False
            B3_Rolling_foward = False
        End If
    End Sub

    Private Sub Button17_Click(sender As Object, e As EventArgs) Handles Button17.Click '2023/10/16 Elliott
        If MainformShownState = True Then
            WriteINI("System", "B2_Rolling_Forward_Compare_Count", NumericUpDown14.Value, Filename)
            B2_Rolling_Forward_Compare_Count = NumericUpDown14.Value
        End If
    End Sub

    Private Sub Button18_Click(sender As Object, e As EventArgs) Handles Button18.Click '2023/10/16 Elliott
        If MainformShownState = True Then
            WriteINI("System", "B3_Rolling_Forward_Compare_Count", NumericUpDown15.Value, Filename)
            B3_Rolling_Forward_Compare_Count = NumericUpDown15.Value
        End If
    End Sub

    Private Sub CheckBox3_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox3.CheckedChanged
        If CheckBox3.Checked = True Then
            A1_Scan = True
        Else
            A1_Scan = False
        End If
    End Sub

    Private Sub CheckBox4_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox4.CheckedChanged
        If CheckBox4.Checked = True Then
            Back_Vacuum_ByPass = True
            WriteINI("System", "Back_Vacuum_ByPass", "True", Filename)
        Else
            Back_Vacuum_ByPass = False
            WriteINI("System", "Back_Vacuum_ByPass", "False", Filename)
        End If
    End Sub

    Private Sub CheckBox5_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox5.CheckedChanged
        If CheckBox5.Checked = True Then
            Front_Vacuum_ByPass = True
            WriteINI("System", "Front_Vacuum_ByPass", "True", Filename)
        Else
            Front_Vacuum_ByPass = False
            WriteINI("System", "Front_Vacuum_ByPass", "False", Filename)
        End If
    End Sub

    Private Sub Button20_Click(sender As Object, e As EventArgs) Handles Button20.Click
        LoadCell.Dispose()
        LoadCell.Close()
    End Sub

    Private Sub Button19_Click_1(sender As Object, e As EventArgs) Handles Button19.Click
        ComPortOpen1()
    End Sub

    Private Sub CheckBox6_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox6.CheckedChanged
        If CheckBox6.Checked = True Then
            A1_Wait = True
        Else
            A1_Wait = False
        End If
    End Sub


    Private Sub Btn_ITVB2_Click(sender As Object, e As EventArgs) Handles Btn_ITVB2.Click
        If TextBox3.Text <> "" And TextBox3.Text <> Nothing Then
            Dim a As String = "SET " & TextBox3.Text
            ITVCom(0).SendToCommT(a)
        End If
    End Sub

    Private Sub Btn_ITVB3_Click(sender As Object, e As EventArgs) Handles Btn_ITVB3.Click
        If TextBox4.Text <> "" And TextBox4.Text <> Nothing Then
            Dim a As String = "SET " & TextBox4.Text
            ITVCom(1).SendToCommT(a)
        End If
    End Sub

    Private Sub Button21_Click(sender As Object, e As EventArgs)
        ITVCom(0).SendToCommT("SET 0")
    End Sub

    Private Sub Button21_Click_1(sender As Object, e As EventArgs) Handles Button21.Click
        If TextBox3.Text <> "" And TextBox3.Text <> Nothing Then
            WriteINI("SMC_ITV", "ITV_B2_Value", TextBox3.Text, Filename)
            ITV_B2_Value = TextBox3.Text
        End If
    End Sub

    Private Sub Button22_Click(sender As Object, e As EventArgs) Handles Button22.Click
        If TextBox4.Text <> "" And TextBox4.Text <> Nothing Then
            WriteINI("SMC_ITV", "ITV_B3_Value", TextBox4.Text, Filename)
            ITV_B3_Value = TextBox4.Text
        End If
    End Sub

    Private Sub Button23_Click(sender As Object, e As EventArgs) Handles Button23.Click
        If MainformShownState = True Then
            WriteINI("System", "B2_Wheel_Count", NumericUpDown16.Value, Filename)
            B2_Wheel_Count = NumericUpDown16.Value
        End If
    End Sub

    Private Sub Button24_Click(sender As Object, e As EventArgs) Handles Button24.Click
        If MainformShownState = True Then
            WriteINI("System", "B3_Wheel_Count", NumericUpDown17.Value, Filename)
            B3_Wheel_Count = NumericUpDown17.Value
        End If
    End Sub

    Private Sub Ckb_Help_Press_CheckedChanged(sender As Object, e As EventArgs) Handles Ckb_Help_Press.CheckedChanged
        If MainformShownState = True Then
            If Ckb_Help_Press.Checked = True Then
                Help_Press = True
                WriteINI("System", "Help_Press", "True", Filename)
            Else
                Help_Press = False
                WriteINI("System", "Help_Press", "False", Filename)
            End If
        End If
    End Sub

    Private Sub Btn_Tape_Tight_Click(sender As Object, e As EventArgs) Handles Btn_Tape_Tight.Click
        WriteINI("F2Setting", "TapeTight", Txt_Tape_Tight.Text, Filename)
        'TapeTight = Txt_Tape_Tight.Text
    End Sub

    Private Sub Btn_Tape_BackRoll_Click(sender As Object, e As EventArgs) Handles Btn_Tape_BackRoll.Click
        WriteINI("F2Setting", "TapeBackRoll", Txt_Tape_BackRoll.Text, Filename)
        'TapeBackRoll = Txt_Tape_BackRoll.Text
    End Sub

    Private Sub Btn_Tape_Roll_Click(sender As Object, e As EventArgs) Handles Btn_Tape_Roll.Click
        WriteINI("F2Setting", "TapeRoll", Txt_Tape_Roll.Text, Filename)
        'TapeRoll = Txt_Tape_Roll.Text
    End Sub

    Private Sub Btn_Tape_AddLength_Click(sender As Object, e As EventArgs) Handles Btn_Tape_AddLength.Click
        WriteINI("F2Setting", "TapeAddLength", Txt_Tape_AddLength.Text, Filename)
        'TapeAddLength = Txt_Tape_AddLength.Text
    End Sub

    Private Sub CheckBox7_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox7.CheckedChanged
        If CheckBox7.Checked = True Then
            A1_PreShake = True
        Else
            A1_PreShake = False
        End If
    End Sub

    Private Sub NumericUpDown18_ValueChanged(sender As Object, e As EventArgs) Handles NumericUpDown18.ValueChanged
        A1_WaitTime = NumericUpDown18.Value
        WriteINI("System", "A1_WaitTime", NumericUpDown18.Value, Filename)
    End Sub

    Private Sub CheckBox8_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox8.CheckedChanged
        If MainformShownState = True Then
            If CheckBox8.Checked = True Then
                Lift_Mylar_Error_Enable = True
                WriteINI("System", "Lift_Mylar_Error_Enable", "True", Filename)
            Else
                Lift_Mylar_Error_Enable = False
                WriteINI("System", "Lift_Mylar_Error_Enable", "False", Filename)
            End If
        End If
    End Sub

    Private Sub NumericUpDown19_ValueChanged(sender As Object, e As EventArgs) Handles NumericUpDown19.ValueChanged
        If MainformShownState = True Then
            Lift_Mylar_Error_Count_Compare = NumericUpDown19.Value
            WriteINI("System", "Lift_Mylar_Error_Count_Compare", Lift_Mylar_Error_Count_Compare, Filename)
        End If
    End Sub

    Private Sub Button25_Click_1(sender As Object, e As EventArgs) Handles Button25.Click

        GC.Collect()
        GC.WaitForPendingFinalizers()







    End Sub

    Private Sub CheckBox9_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox9.CheckedChanged
        If MainformShownState = True Then
            If CheckBox9.Checked = True Then
                Clean_Roll_Option = True
                WriteINI("FSetting", "Clean_Roll_Option", "True", Filename)
            Else
                Clean_Roll_Option = False
                WriteINI("FSetting", "Clean_Roll_Option", "False", Filename)
            End If
        End If
    End Sub


    Private Sub CheckBox10_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox10.CheckedChanged
        If MainformShownState = True Then
            If CheckBox10.Checked = True Then
                Paste_Press = True
                WriteINI("System", "Paste_Press", "True", Filename)
            Else
                Paste_Press = False
                WriteINI("System", "Paste_Press", "False", Filename)
            End If
        End If
    End Sub

    Private Sub TabControl2_SelectedIndexChanged(sender As Object, e As EventArgs) Handles TabControl2.SelectedIndexChanged       '2026/01/30 Elliott
        If TabControl2.SelectedTab Is TabPageErrorLog Then
            ' 只有切換到這頁才讀取檔案
            LoadLogByDate(DateTimePicker1.Value)
        End If
    End Sub
    Private Sub LoadLogByDate(targetDate As DateTime)       '2026/01/30 Elliott
        ' --- 1. 路徑與參數設定 ---
        Dim baseDir As String = AppPath & "\Log"
        Dim yearFolder As String = targetDate.ToString("yyyy")
        Dim monthFolder As String = targetDate.ToString("MM")
        Dim fileName As String = String.Format("Log_{0:yyyyMMdd}.csv", targetDate)
        Dim fullPath As String = IO.Path.Combine(baseDir, yearFolder, monthFolder, fileName)

        ' --- 2. 介面初始化 ---
        ListView1.Items.Clear()
        If rtbDetail IsNot Nothing Then rtbDetail.Clear()

        ' --- 3. 檔案檢查 ---
        If Not IO.File.Exists(fullPath) Then
            If rtbDetail IsNot Nothing Then rtbDetail.Text = String.Format("File not found: {0}", fileName)
            Return
        End If

        ' --- 4. 執行讀取 ---
        ListView1.BeginUpdate() ' 停止重繪，加速載入

        Try
            Using reader As New Microsoft.VisualBasic.FileIO.TextFieldParser(fullPath, System.Text.Encoding.Default)
                reader.TextFieldType = FileIO.FieldType.Delimited
                reader.SetDelimiters(",")
                reader.HasFieldsEnclosedInQuotes = True

                ' --- 加入這段：跳過第一行標題 ---
                If Not reader.EndOfData Then
                    reader.ReadFields() ' 讀取但不處理，游標會自動跳到下一行
                End If

                While Not reader.EndOfData
                    Dim fields As String() = reader.ReadFields()

                    ' 根據你的 Log 格式，假設至少要有 7 個欄位 (0~6)
                    If fields.Length >= 7 Then
                        ' fields(0): ID/Index
                        ' fields(1): BarCode
                        ' fields(2): Zone (站別, 如 "G2", "B4")
                        ' fields(3): Code (錯誤碼, 如 -90, 10)
                        ' fields(4): Log Date
                        ' fields(5): Start Time
                        ' fields(6): Raw Message (原始訊息)

                        Dim lvi As New ListViewItem(fields(0)) ' 第一欄
                        lvi.SubItems.Add(fields(1))            ' BarCode
                        lvi.SubItems.Add(fields(2))            ' Zone
                        lvi.SubItems.Add(fields(3))            ' Code
                        lvi.SubItems.Add(fields(5))            ' Date
                        lvi.SubItems.Add(fields(6))            ' Time

                        ' ---核心翻譯邏輯---
                        Dim zone As String = fields(2).Trim().ToUpper()
                        Dim id As Integer = 0
                        Integer.TryParse(fields(3), id)

                        Dim translatedMessage As String = ""
                        Dim absId As Integer = Math.Abs(id)
                        ' 根據你的 LoadAllLanguage 規則：負數用 1,3,5 (Offset 1)，正數用 0,2,4 (Offset 0)
                        Dim stepIdx As Integer = If(id < 0, 1 + (LangIndex * 2), 0 + (LangIndex * 2))

                        ' 這裡對應你宣告的 Message 物件 (MA1, MB4, MG2...)
                        Select Case zone
                            ' A 站別
                            Case "A1" : translatedMessage = MA1.ErrorMessage(stepIdx, absId)
                            Case "A2" : translatedMessage = MA2.ErrorMessage(stepIdx, absId)

                                ' B 站別
                            Case "B11" : translatedMessage = MB11.ErrorMessage(stepIdx, absId)
                            Case "B12" : translatedMessage = MB12.ErrorMessage(stepIdx, absId)
                            Case "B2" : translatedMessage = MB2.ErrorMessage(stepIdx, absId)
                            Case "B3" : translatedMessage = MB3.ErrorMessage(stepIdx, absId)
                            Case "B4" : translatedMessage = MB4.ErrorMessage(stepIdx, absId)
                            Case "B5" : translatedMessage = MB5.ErrorMessage(stepIdx, absId)

                                ' C 站別
                            Case "C1" : translatedMessage = MC1.ErrorMessage(stepIdx, absId)
                            Case "C2" : translatedMessage = MC2.ErrorMessage(stepIdx, absId)

                                ' D 站別
                            Case "D1" : translatedMessage = MD1.ErrorMessage(stepIdx, absId)
                            Case "D2" : translatedMessage = MD2.ErrorMessage(stepIdx, absId)

                                ' E 站別
                            Case "E1" : translatedMessage = ME1.ErrorMessage(stepIdx, absId)
                            Case "E2" : translatedMessage = ME2.ErrorMessage(stepIdx, absId)

                                ' F 站別
                            Case "F1" : translatedMessage = MF1.ErrorMessage(stepIdx, absId)
                            Case "F2" : translatedMessage = MF2.ErrorMessage(stepIdx, absId)

                                ' G 站別
                            Case "G1" : translatedMessage = MG1.ErrorMessage(stepIdx, absId)
                            Case "G2" : translatedMessage = MG2.ErrorMessage(stepIdx, absId)

                                ' 其他特殊類別
                            Case "TAPETEST" : translatedMessage = MTapeTest.ErrorMessage(stepIdx, absId)
                            Case "MSGTEXT", "MSGBOX" : translatedMessage = MsgBoxText(LangIndex, absId)

                            Case Else
                                ' 如果找不到對應的 Zone，則顯示 CSV 裡原本記錄的訊息內容 (fields(6))
                                translatedMessage = fields(6).Trim()
                        End Select

                        ' 如果字典裡沒這筆 ID 的翻譯，顯示原始訊息
                        If String.IsNullOrEmpty(translatedMessage) Then
                            translatedMessage = fields(6)
                        End If

                        ' 存入 SubItem 與 Tag
                        lvi.SubItems.Add(translatedMessage)
                        lvi.Tag = zone & "," & id.ToString() & "," & fields(6)

                        ListView1.Items.Add(lvi)
                    End If
                End While
            End Using

        Catch ex As Exception
            MessageBox.Show("讀取 Log 發生錯誤: " & ex.Message)
        Finally
            ListView1.EndUpdate()
        End Try
    End Sub

    Private Sub DateTimePicker1_ValueChanged(sender As Object, e As EventArgs) Handles DateTimePicker1.ValueChanged       '2026/01/30 Elliott
        LoadLogByDate(DateTimePicker1.Value)
    End Sub

    Private Sub ListView1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ListView1.SelectedIndexChanged
        ' 1. 檢查是否有選取任何項目
        If ListView1.SelectedItems.Count > 0 Then
            Dim selectedItem As ListViewItem = ListView1.SelectedItems(0)

            ' 2. 從 Tag 中取出原始資料 (格式: "Zone,ID,RawMsg")
            If selectedItem.Tag IsNot Nothing Then
                Try
                    ' 拆解資料
                    Dim parts As String() = selectedItem.Tag.ToString().Split(","c)
                    If parts.Length >= 3 Then
                        Dim zone As String = parts(0).Trim().ToUpper()
                        Dim id As Integer = 0
                        Integer.TryParse(parts(1), id)
                        Dim rawMsg As String = parts(2)

                        ' 3. 重新進行翻譯計算 (確保與當前語系同步)
                        Dim translatedMsg As String = ""
                        Dim absId As Integer = Math.Abs(id)
                        Dim stepIdx As Integer = If(id < 0, 1 + (LangIndex * 2), 0 + (LangIndex * 2))

                        Select Case zone
                            Case "MAINRUN" : translatedMsg = MainRun1.ErrorMessage(stepIdx, absId)
                            Case "A1" : translatedMsg = MA1.ErrorMessage(stepIdx, absId)
                            Case "A2" : translatedMsg = MA2.ErrorMessage(stepIdx, absId)
                            Case "B11" : translatedMsg = MB11.ErrorMessage(stepIdx, absId)
                            Case "B12" : translatedMsg = MB12.ErrorMessage(stepIdx, absId)
                            Case "B2" : translatedMsg = MB2.ErrorMessage(stepIdx, absId)
                            Case "B3" : translatedMsg = MB3.ErrorMessage(stepIdx, absId)
                            Case "B4" : translatedMsg = MB4.ErrorMessage(stepIdx, absId)
                            Case "B5" : translatedMsg = MB5.ErrorMessage(stepIdx, absId)
                            Case "C1" : translatedMsg = MC1.ErrorMessage(stepIdx, absId)
                            Case "C2" : translatedMsg = MC2.ErrorMessage(stepIdx, absId)
                            Case "D1" : translatedMsg = MD1.ErrorMessage(stepIdx, absId)
                            Case "D2" : translatedMsg = MD2.ErrorMessage(stepIdx, absId)
                            Case "E1" : translatedMsg = ME1.ErrorMessage(stepIdx, absId)
                            Case "E2" : translatedMsg = ME2.ErrorMessage(stepIdx, absId)
                            Case "F1" : translatedMsg = MF1.ErrorMessage(stepIdx, absId)
                            Case "F2" : translatedMsg = MF2.ErrorMessage(stepIdx, absId)
                            Case "G1" : translatedMsg = MG1.ErrorMessage(stepIdx, absId)
                            Case "G2" : translatedMsg = MG2.ErrorMessage(stepIdx, absId)
                            Case "TAPETEST" : translatedMsg = MTapeTest.ErrorMessage(stepIdx, absId)
                            Case "MSGTEXT", "MSGBOX" : translatedMsg = MsgBoxText(LangIndex, absId)
                            Case Else : translatedMsg = rawMsg
                        End Select

                        ' 若沒翻譯到則回歸原始訊息
                        If String.IsNullOrEmpty(translatedMsg) Then translatedMsg = rawMsg

                        ' 4. 顯示在 RichTextBox
                        rtbDetail.Text = translatedMsg
                    Else
                        ' 如果格式不對，顯示 Tag 原內容
                        rtbDetail.Text = selectedItem.Tag.ToString()
                    End If
                Catch ex As Exception
                    rtbDetail.Text = "Error parsing log detail."
                End Try
            Else
                rtbDetail.Text = "No detail message available."
            End If
        Else
            rtbDetail.Clear()
        End If
    End Sub
    Public Sub UpdateListViewLanguage()
        ListView1.BeginUpdate() ' 停止重繪，加速更新
        Try
            For Each lvi As ListViewItem In ListView1.Items
                ' 1. 檢查 Tag 是否有我們存入的原始資訊
                If lvi.Tag IsNot Nothing AndAlso lvi.Tag.ToString().Contains(",") Then
                    Dim parts As String() = lvi.Tag.ToString().Split(","c)
                    If parts.Length >= 3 Then
                        Dim zone As String = parts(0).Trim().ToUpper()
                        Dim id As Integer = 0
                        Integer.TryParse(parts(1), id)
                        Dim rawMsg As String = parts(2)

                        ' 2. 重新計算翻譯 (這裡必須跟 LoadLogByDate 的邏輯一模一樣)
                        Dim translatedMsg As String = ""
                        Dim absId As Integer = Math.Abs(id)
                        Dim stepIdx As Integer = If(id < 0, 1 + (LangIndex * 2), 0 + (LangIndex * 2))

                        Select Case zone
                            Case "A1" : translatedMsg = MA1.ErrorMessage(stepIdx, absId)
                            Case "A2" : translatedMsg = MA2.ErrorMessage(stepIdx, absId)
                            Case "B11" : translatedMsg = MB11.ErrorMessage(stepIdx, absId)
                            Case "B12" : translatedMsg = MB12.ErrorMessage(stepIdx, absId)
                            Case "B2" : translatedMsg = MB2.ErrorMessage(stepIdx, absId)
                            Case "B3" : translatedMsg = MB3.ErrorMessage(stepIdx, absId)
                            Case "B4" : translatedMsg = MB4.ErrorMessage(stepIdx, absId)
                            Case "B5" : translatedMsg = MB5.ErrorMessage(stepIdx, absId)
                            Case "C1" : translatedMsg = MC1.ErrorMessage(stepIdx, absId)
                            Case "C2" : translatedMsg = MC2.ErrorMessage(stepIdx, absId)
                            Case "D1" : translatedMsg = MD1.ErrorMessage(stepIdx, absId)
                            Case "D2" : translatedMsg = MD2.ErrorMessage(stepIdx, absId)
                            Case "E1" : translatedMsg = ME1.ErrorMessage(stepIdx, absId)
                            Case "E2" : translatedMsg = ME2.ErrorMessage(stepIdx, absId)
                            Case "F1" : translatedMsg = MF1.ErrorMessage(stepIdx, absId)
                            Case "F2" : translatedMsg = MF2.ErrorMessage(stepIdx, absId)
                            Case "G1" : translatedMsg = MG1.ErrorMessage(stepIdx, absId)
                            Case "G2" : translatedMsg = MG2.ErrorMessage(stepIdx, absId)
                            Case "TAPETEST" : translatedMsg = MTapeTest.ErrorMessage(stepIdx, absId)
                            Case "MSGTEXT", "MSGBOX" : translatedMsg = MsgBoxText(LangIndex, absId)
                            Case Else : translatedMsg = rawMsg
                        End Select

                        If String.IsNullOrEmpty(translatedMsg) Then translatedMsg = rawMsg

                        ' 3. 更新 ListView 上的顯示
                        ' 你的 LoadLogByDate 中，翻譯是最後一個 Add 進去的 SubItem
                        ' 所以索引應該是 lvi.SubItems.Count - 1
                        lvi.SubItems(lvi.SubItems.Count - 1).Text = translatedMsg
                    End If
                End If
            Next

            ' 4. 如果當前有選取的項目，順便更新 RichTextBox (rtbDetail)
            If ListView1.SelectedItems.Count > 0 Then
                ' 直接觸發一次 IndexChanged 事件或手動調用更新
                ListView1_SelectedIndexChanged(Nothing, Nothing)
            End If

        Catch ex As Exception
            ' 避免更新失敗導致程式當掉
        Finally
            ListView1.EndUpdate()
        End Try
    End Sub
End Class