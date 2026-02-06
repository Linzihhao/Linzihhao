Imports VB = Microsoft.VisualBasic

Module MainFormMod

    Public TempString As String
    ''' <summary>
    ''' 0：Offline；
    ''' 1：I/O；
    ''' 2：I/O+Server；
    ''' </summary>
    Public Software As Integer
    '2018/03/21 Rex B
    Public Main_Step(5, 2000) As String
    Public Vision_Step(5, 2000) As String
    Public A0_Step(5, 2000) As String
    Public A1_Step(5, 2000) As String '2022/04/26 Elliott
    Public A2_Step(5, 2000) As String
    Public B11_Step(5, 2000) As String
    Public B12_Step(5, 2000) As String
    Public B2_Step(5, 2000) As String
    Public B3_Step(5, 2000) As String
    Public C1_Step(5, 2000) As String
    Public C2_Step(5, 2000) As String
    Public D1_Step(5, 2000) As String
    Public D2_Step(5, 2000) As String
    Public E1_Step(5, 2000) As String
    Public E2_Step(5, 2000) As String
    Public F1_Step(5, 2000) As String
    Public F2_Step(5, 2000) As String
    Public G1_Step(5, 2000) As String
    Public G2_Step(5, 2000) As String
    Public B4_Step(5, 2000) As String
    Public B5_Step(5, 2000) As String
    Public TapeTest_Step(5, 2000) As String

    Public A3_Step(5, 2000) As String
    Public B45_Step(5, 2000) As String
    Public C90_Step(5, 2000) As String
    Public D135_Step(5, 2000) As String
    Public MainText(2, 200) As String
    Public CMPText(2, 200) As String
    Public VisionText(2, 200) As String
    Public UserText(2, 200) As String
    Public MsgBoxText(2, 2000) As String
    Public RecipeSettingText(2, 2000) As String
    Public FuncFlag As New Flag
    Public Class Flag
        ''' <summary>
        ''' True:語系檔案已讀取
        ''' </summary>
        Public LangIniLoaded As Boolean
        ''' <summary>
        ''' True:Recipt 路徑檔案存在
        ''' </summary>
        Public ReciptExist As Boolean
        ''' <summary>
        ''' True:Recipt 讀取完成
        ''' </summary>
        Public ReciptLd As Boolean
        ''' <summary>
        ''' True:讀取2D Code失敗次數
        ''' </summary>
        Public ReadCodeFailTickets As Integer   '2018/06/27
        ''' <summary>
        ''' True:產品2D Code 已讀取
        ''' </summary>
        Public CodeGeted As Boolean
        ''' <summary>
        ''' True:XML 路徑檔案存在
        ''' </summary>
        Public XmlExist As Boolean
        ''' <summary>
        ''' True:XML 部分產品已檢測
        ''' </summary>
        Public XmlInsp As Boolean
        ''' <summary>
        ''' True:XML 讀取完成
        ''' </summary>
        Public XmlReaded As Boolean
        ''' <summary>
        ''' True:結批上傳
        ''' </summary>
        Public XmlUploaded As Boolean
        ''' <summary>
        ''' True:顯示Xml陣列結果
        ''' </summary>
        Public GridViewXml As Boolean
        ''' <summary>
        ''' (0=Online, 1=Offline)
        ''' </summary>
        Public ITmode As Integer
        ''' <summary>
        ''' 產品重新檢測(0=Idle, 1=Yes, 2=No, 3=Check)
        ''' </summary>
        Public ReInspect As Integer
        ''' <summary>
        ''' 批號中已檢測數量
        ''' </summary>
        Public sum As Integer
        ''' <summary>
        ''' 檢測索引
        ''' </summary>
        Public InspTarget As Integer
        ''' <summary>
        ''' 向 Web 提出 XML 要求次數
        ''' </summary>
        Public ReqWebCmdTickets As Integer
        ''' <summary>
        ''' 顯示XML內容
        ''' </summary>
        Public DispXML As Boolean
        ''' <summary>
        ''' 啟用手動輸入2D Code
        ''' </summary>
        Public EnableKeyIn2D As Boolean
        ''' <summary>
        ''' 手動輸入2D Code
        ''' </summary>
        Public KeyIn2D As Boolean
        ''' <summary>
        ''' True:結批上傳詢問啟動
        ''' </summary>
        Public XmlUploadTrig As Boolean  '2018/06/13
        ''' <summary>
        ''' 確認結批上傳狀態  0:Wait, 1:Yes, 2:No
        ''' </summary>
        Public XmlUploadConfirm As Integer   '2018/06/13
        ''' <summary>
        ''' True:檢測完成
        ''' </summary>
        Public InspRunState As Boolean
        ''' <summary>
        ''' True:允許修改檢測結果
        ''' </summary>
        Public FixedEnable As Boolean
        ''' <summary>
        ''' AutoRun(自動模式) or StepRun(單步模式)
        ''' </summary>
        Public RunMode As CtrlType                  '2019/02/14 Rex
        Public Enum CtrlType
            AutoRun = 0
            StepRun = 1
            TestRun = 2
        End Enum
        ''' <summary>
        ''' 運作模式:
        ''' 0=TwinLine(雙線) 1=RightLine(單右線) 2=LeftLine(單左線) 
        ''' </summary>
        ''' <remarks></remarks>
        Public LineActive As RunType
        Public Enum RunType
            TwinLine = 0
            RightLine = 1
            LeftLine = 2
        End Enum
        ''' <summary>
        ''' True:單步執行
        ''' </summary>
        Public StepTrig As Boolean                  '2019/02/14 Rex
        ''' <summary>
        ''' 全線停止鍵
        ''' </summary>
        Public StopClick As Boolean                     '2019/11/18 Rex
        ''' <summary>
        ''' 塔燈設定頁面開啟
        ''' </summary>
        Public SigTowerForm As Boolean                  '2019/11/18 Rex
        ''' <summary>
        ''' 成品大小:
        ''' 0=大片 1=小片
        ''' </summary>
        ''' <remarks></remarks>
        Public Recipe_Size As Integer
        ''' <summary>
        ''' 導版大小:
        ''' 0=大片 1=小片
        ''' </summary>
        ''' <remarks></remarks>
        Public Guides_Size As Integer
        ''' <summary>
        ''' 膠帶段數:
        ''' 0=一段 1=兩段
        ''' </summary>
        ''' <remarks></remarks>
        Public Tape_amount As Integer
        ''' <summary>
        ''' 復歸鍵
        ''' </summary>
        ''' <remarks></remarks>
        Public ResetClick As Boolean = False
        ''' <summary>
        ''' A1隔板模式判斷(0無隔板;1有隔板)
        ''' </summary>
        ''' <remarks></remarks>
        Public A1ClapBoardMode As Integer
        ''' <summary>
        ''' G站隔板模式判斷(0無隔板;1有隔板)
        ''' </summary>
        ''' <remarks></remarks>
        Public GClapBoardMode As Integer
        ''' <summary>
        ''' 成品隔板模式判斷(0無隔板;1有隔板)
        ''' </summary>
        ''' <remarks></remarks>
        Public ClapBoardMode As Integer
        ''' <summary>
        ''' 掀膜模式(0不掀膜;1須掀膜)
        ''' </summary>
        ''' <remarks></remarks>
        Public Lift_Mylar As Integer
        ''' <summary>
        ''' 控制設定頁面開啟
        ''' </summary>
        ''' <remarks></remarks>
        Public CMPForm As Boolean
        ''' <summary>
        ''' 是否可以關閉程式
        ''' </summary>
        ''' <remarks></remarks>
        Public CloseForm As Boolean
        ''' <summary>
        ''' 是否為空跑
        ''' </summary>
        ''' <remarks></remarks>
        Public TestRun As Boolean
        ''' <summary>
        ''' 離開按鍵
        ''' </summary>
        ''' <remarks></remarks>
        Public ExitForm As Boolean
        ''' <summary>
        ''' 滾輪黏度(0中黏度;1高黏度)
        ''' </summary>
        ''' <remarks></remarks>
        Public Roll_Type As Integer
        ''' <summary>
        ''' 擋料升降
        ''' </summary>
        ''' <remarks></remarks>
        Public Block As Boolean
        ''' <summary>
        ''' 重複掀膜
        ''' </summary>
        ''' <remarks></remarks>
        Public Repeat_Lift_Mylar As Boolean
        ''' <summary>
        ''' 指套撥料
        ''' </summary>
        ''' <remarks></remarks>
        Public Finger_Lift As Boolean
        ''' <summary>
        ''' 重複掀膜後重複真空檢知
        ''' </summary>
        ''' <remarks></remarks>
        Public RepeatVacuum As Boolean
        ''' <summary>
        ''' 開始鍵
        ''' </summary>
        ''' <remarks></remarks>
        Public StartClick As Boolean
        ''' <summary>
        ''' LoadCell是否判斷
        ''' </summary>
        ''' <remarks></remarks>
        Public LoadCell As Boolean
        ''' <summary>
        ''' B2.B3是否自動復歸
        ''' </summary>
        ''' <remarks></remarks>
        Public AutoRecover As Boolean
        ''' <summary>
        ''' B11.B12真空延遲
        ''' </summary>
        ''' <remarks></remarks>
        Public VacuumDelay As Boolean
        ''' <summary>
        ''' A1吹氣
        ''' </summary>
        ''' <remarks></remarks>
        Public A1_Blow As Boolean
        ''' <summary>
        ''' 掀膜模式(0:直接衝1:由外往內衝2:重複滾壓衝)
        ''' </summary>
        ''' <remarks></remarks>
        Public Lift_Mode As Integer
    End Class






#Region "中英文變數宣告區"
    ''' <summary>
    ''' (0=Chinese, 1=English﹐2=Vietnam)
    ''' </summary>
    Public LangIndex As Integer = 0
#End Region


#Region "Record  Result To File"

    'Error Message
    Public Sub ErrMsgLogTitle_WriteToFile(ByVal DataSaveToFileName As String)
        Dim sB As New System.Text.StringBuilder
        Const Comma As String = ","
        Const lineEnd As String = vbCrLf

        Try
            With sB
                .Append("Operator ID")
                .Append(Comma)
                .Append("Barcode")
                .Append(Comma)
                .Append("Error Zone")
                .Append(Comma)
                .Append("Error Code")
                .Append(Comma)
                .Append("Error Message")
                .Append(Comma)
                .Append("Log Date")
                .Append(Comma)
                .Append("Start Time")
                '.Append(Comma)
                '.Append("End Time")
                '.Append(Comma)
                '.Append("Total Time")
                '.Append(Comma)
                '.Append("Mode") '2014/2/6
                .Append(lineEnd)
            End With

            TextData_WriteToTextFile(DataSaveToFileName, sB.ToString)
        Catch ex As Exception
            Throw ex
        End Try

    End Sub




#End Region
    ''' <summary>
    ''' 創建資料夾
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub CreatFolder()
        Try '2014/6/6
            ErrLogSavePath = ReadINI("SavePath", "ErrLogSavePath", TempString, Filename)
            If ErrLogSavePath = "Error" Then
                ErrLogSavePath = ""
            End If
            If ErrLogSavePath = "" Then
                '建立Error Message Log存檔
                If Not CheckFileExist("Log") Then
                    CreateNewFolder("Log")
                End If

                If Not CheckFileExist("Log\" & Now.Year) Then
                    CreateNewFolder("Log\" & Now.Year)
                End If

                If Not CheckFileExist("Log\" & Now.Year & "\" & IIf(Now.Month.ToString.Length = 2, Now.Month, "0" & Now.Month)) Then
                    CreateNewFolder("Log\" & Now.Year & "\" & IIf(Now.Month.ToString.Length = 2, Now.Month, "0" & Now.Month))
                End If

                Log.DataFileName = "Log_" & Now.Year & IIf(Now.Month.ToString.Length = 2, Now.Month, "0" & Now.Month) & IIf(Now.Day.ToString.Length = 2, Now.Day, "0" & Now.Day) & ".csv"


                If Not CheckFileExist(AppPath & "\Log\" & Now.Year & "\" & IIf(Now.Month.ToString.Length = 2, Now.Month, "0" & Now.Month) & "\" & Log.DataFileName) Then
                    ErrMsgLogTitle_WriteToFile(AppPath & "\Log\" & Now.Year & "\" & IIf(Now.Month.ToString.Length = 2, Now.Month, "0" & Now.Month) & "\" & Log.DataFileName)
                    'ErrMsgLogTitle_WriteToFile(AppPath & "\Log\" & Now.Year & "\" & IIf(Now.Month.ToString.Length = 2, Now.Month, "0" & Now.Month) & "\" & ActivationLogFileNameStr)

                End If
            Else
                '建立Error Message Log存檔
                If Not CheckErrLogFileExist("Log") Then
                    CreateErrLogFolder("Log")
                End If

                If Not CheckErrLogFileExist("Log\" & Now.Year) Then
                    CreateErrLogFolder("Log\" & Now.Year)
                End If

                If Not CheckErrLogFileExist("Log\" & Now.Year & "\" & IIf(Now.Month.ToString.Length = 2, Now.Month, "0" & Now.Month)) Then
                    CreateErrLogFolder("Log\" & Now.Year & "\" & IIf(Now.Month.ToString.Length = 2, Now.Month, "0" & Now.Month))
                End If

                Log.DataFileName = "Log_" & Now.Year & IIf(Now.Month.ToString.Length = 2, Now.Month, "0" & Now.Month) & IIf(Now.Day.ToString.Length = 2, Now.Day, "0" & Now.Day) & ".csv"
                If Not CheckErrLogFileExist(ErrLogSavePath & "\Log\" & Now.Year & "\" & IIf(Now.Month.ToString.Length = 2, Now.Month, "0" & Now.Month) & "\" & Log.DataFileName) Then
                    ErrMsgLogTitle_WriteToFile(ErrLogSavePath & "\Log\" & Now.Year & "\" & IIf(Now.Month.ToString.Length = 2, Now.Month, "0" & Now.Month) & "\" & Log.DataFileName)
                    'ErrMsgLogTitle_WriteToFile(ErrLogSavePath & "\Log\" & Now.Year & "\" & IIf(Now.Month.ToString.Length = 2, Now.Month, "0" & Now.Month) & "\" & ActivationLogFileNameStr)
                End If
            End If

            ActivationLogFileNameStr = "ActivationLog_" & Now.Year & IIf(Now.Month.ToString.Length = 2, Now.Month, "0" & Now.Month) & IIf(Now.Day.ToString.Length = 2, Now.Day, "0" & Now.Day) & ".csv"

            If StepLogSavePath = "Error" Then
                StepLogSavePath = ""
            End If

            If StepLogSavePath = "" Then
                '建立 Step Log 存檔
                If Not CheckFileExist("Record") Then
                    CreateNewFolder("Record")
                End If

                If Not CheckFileExist("Record\" & Now.Year) Then
                    CreateNewFolder("Record\" & Now.Year)
                End If

                If Not CheckFileExist("Record\" & Now.Year & "\" & IIf(Now.Month.ToString.Length = 2, Now.Month, "0" & Now.Month)) Then
                    CreateNewFolder("Record\" & Now.Year & "\" & IIf(Now.Month.ToString.Length = 2, Now.Month, "0" & Now.Month))
                End If
                If Not CheckFileExist(AppPath & "\Record\" & Now.Year & "\" & IIf(Now.Month.ToString.Length = 2, Now.Month, "0" & Now.Month)) Then
                    CreateNewFolder("\Record\" & Now.Year & "\" & IIf(Now.Month.ToString.Length = 2, Now.Month, "0" & Now.Month))
                End If
            Else
                '建立 Step Log 存檔
                If Not CheckStepLogFileExist("Record") Then
                    CreateStepLogFolder("Record")
                End If

                If Not CheckStepLogFileExist("Record\" & Now.Year) Then
                    CreateStepLogFolder("Record\" & Now.Year)
                End If

                If Not CheckStepLogFileExist("Record\" & Now.Year & "\" & IIf(Now.Month.ToString.Length = 2, Now.Month, "0" & Now.Month)) Then
                    CreateStepLogFolder("Record\" & Now.Year & "\" & IIf(Now.Month.ToString.Length = 2, Now.Month, "0" & Now.Month))
                End If
                If Not CheckStepLogFileExist(StepLogSavePath & "\Record\" & Now.Year & "\" & IIf(Now.Month.ToString.Length = 2, Now.Month, "0" & Now.Month)) Then
                    CreateStepLogFolder("\Record\" & Now.Year & "\" & IIf(Now.Month.ToString.Length = 2, Now.Month, "0" & Now.Month))
                End If
            End If
            StepLogFileName = "StepLog_" & Now.Year & IIf(Now.Month.ToString.Length = 2, Now.Month, "0" & Now.Month) & IIf(Now.Day.ToString.Length = 2, Now.Day, "0" & Now.Day) & ".csv"
            If UserLogSavePath = "Error" Then
                UserLogSavePath = ""
            End If
            '建立 User Log 存檔

            If UserLogSavePath = "" Then
                If Not CheckFileExist("UserLog") Then
                    CreateNewFolder("UserLog")
                End If

                If Not CheckFileExist("UserLog\" & Now.Year) Then
                    CreateNewFolder("UserLog\" & Now.Year)
                End If

                If Not CheckFileExist("UserLog\" & Now.Year & "\" & IIf(Now.Month.ToString.Length = 2, Now.Month, "0" & Now.Month)) Then
                    CreateNewFolder("UserLog\" & Now.Year & "\" & IIf(Now.Month.ToString.Length = 2, Now.Month, "0" & Now.Month))
                End If
                If Not CheckFileExist(AppPath & "\UserLog\" & Now.Year & "\" & IIf(Now.Month.ToString.Length = 2, Now.Month, "0" & Now.Month)) Then
                    CreateNewFolder("\UserLog\" & Now.Year & "\" & IIf(Now.Month.ToString.Length = 2, Now.Month, "0" & Now.Month))
                End If

            Else
                If Not CheckUserLogFileExist("UserLog") Then
                    CreateUSerLogFolder("UserLog")
                End If

                If Not CheckUserLogFileExist("UserLog\" & Now.Year) Then
                    CreateUSerLogFolder("UserLog\" & Now.Year)
                End If

                If Not CheckUserLogFileExist("UserLog\" & Now.Year & "\" & IIf(Now.Month.ToString.Length = 2, Now.Month, "0" & Now.Month)) Then
                    CreateUSerLogFolder("UserLog\" & Now.Year & "\" & IIf(Now.Month.ToString.Length = 2, Now.Month, "0" & Now.Month))
                End If
                If Not CheckUserLogFileExist(UserLogSavePath & "\UserLog\" & Now.Year & "\" & IIf(Now.Month.ToString.Length = 2, Now.Month, "0" & Now.Month)) Then
                    CreateUSerLogFolder("\UserLog\" & Now.Year & "\" & IIf(Now.Month.ToString.Length = 2, Now.Month, "0" & Now.Month))
                End If
            End If
            UserLogFileName = "UserLog_" & Now.Year & IIf(Now.Month.ToString.Length = 2, Now.Month, "0" & Now.Month) & IIf(Now.Day.ToString.Length = 2, Now.Day, "0" & Now.Day) & ".csv"




            '建立Error Message Log存檔至使用者選擇位置 2022/04/27
            'If SavePath <> "" Then
            '    If Not CheckSaveFolderExist("Log") Then
            '        CreateSaveFolder("Log")
            '    End If
            '    If Not CheckSaveFolderExist("Log\" & Now.Year) Then
            '        CreateSaveFolder("Log\" & Now.Year)
            '    End If
            '    If Not CheckSaveFolderExist("Log\" & Now.Year & "\" & IIf(Now.Month.ToString.Length = 2, Now.Month, "0" & Now.Month)) Then
            '        CreateSaveFolder("Log\" & Now.Year & "\" & IIf(Now.Month.ToString.Length = 2, Now.Month, "0" & Now.Month))
            '    End If
            '    Log.DataFileName = "Log_" & Now.Year & IIf(Now.Month.ToString.Length = 2, Now.Month, "0" & Now.Month) & IIf(Now.Day.ToString.Length = 2, Now.Day, "0" & Now.Day) & ".csv"
            '    If Not CheckSaveFolderExist(SavePath & "\Log\" & Now.Year & "\" & IIf(Now.Month.ToString.Length = 2, Now.Month, "0" & Now.Month) & "\" & Log.DataFileName) Then
            '        ErrMsgLogTitle_WriteToFile(SavePath & "\Log\" & Now.Year & "\" & IIf(Now.Month.ToString.Length = 2, Now.Month, "0" & Now.Month) & "\" & Log.DataFileName)
            '    End If
            'End If

            ''建立 Count 存檔
            'If Not CheckFileExist("Count") Then '2014/3/6
            '    CreateNewFolder("Count")
            'End If

            'RecordCountFileName = "Record_Count" & ".csv" '2014/3/6

            ''建立 UPH 存檔
            'If Not CheckFileExist("UPH") Then '2014/3/14
            '    CreateNewFolder("UPH")
            'End If

            'If Not CheckFileExist("UPH\" & Now.Year) Then
            '    CreateNewFolder("UPH\" & Now.Year)
            'End If

            'If Not CheckFileExist("UPH\" & Now.Year & "\" & IIf(Now.Month.ToString.Length = 2, Now.Month, "0" & Now.Month)) Then
            '    CreateNewFolder("UPH\" & Now.Year & "\" & IIf(Now.Month.ToString.Length = 2, Now.Month, "0" & Now.Month))
            'End If

            'RecordUphFileName = "Record_UPH" & Now.Year & IIf(Now.Month.ToString.Length = 2, Now.Month, "0" & Now.Month) & IIf(Now.Day.ToString.Length = 2, Now.Day, "0" & Now.Day) & ".csv"

        Catch ex As Exception
            Throw ex
        End Try

    End Sub
    Public Sub DelectFolder()

    End Sub




    Public Sub Machine_Initial()
        Dim i, j As Short

        '=== DMC Card Params
        gDMCExistCards = 0
        For i = 0 To 15
            gpDMCCardNoList(i) = 0
        Next i
        '
        For i = 0 To 31
            gpNodeID(i) = 0
        Next i
        CardOpen()
        'FindSlave()

        For i = 0 To gDMCExistCards - 1
            DMCard(i) = New DMC
        Next

        '=== TowerLight Params      '2020/09/21 Rex
        For j = 0 To Num_Tower - 1
            TowerLightSign(j) = New LightTower

            ReDim TowerLightSign(j).Status(SysStatus.Total - 1)
            For i = 0 To SysStatus.Total - 1
                TowerLightSign(j).Status(i) = New TLightParam
            Next
        Next
        'Read TowerLight parameters
        Call LoadTowerLightParams()     '2020/09/22 Rex
        '
        Machine_INI_Read() 'Machine.ini 參數載入系統
        'LoadLightBoard()    '2020/02/17 Rex

        '***********************************************************
        'If Software > 0 Then
        'IO_Thread.Start()           'Read I/O State
        'End If

        If Software > 1 Then
            'For j = 0 To gDMCExistCards - 1
            j = NodeType.ServoIdx
            For i = 0 To AxisIndex.Total - 1
                '清除異常狀態
                DMCard(j).AxisName(i).SV_set_ralm()
                '設定電子齒輪比, 必須 Servo Off
                DMCard(j).AxisName(i).chkSVON(0)
                DMCard(j).AxisName(i).Write_Servo_Parameter(1, 44, DMCard(j).AxisName(i).P44)
                DMCard(j).AxisName(i).Write_Servo_Parameter(1, 45, DMCard(j).AxisName(i).P45)
                '啟動伺服馬達
                DMCard(j).AxisName(i).chkSVON(1)
            Next
            'Next

            'Initialize_SR_710()         '啟用Keyence Barcode Reader COM Port
            'Initialize_SR_710_C1()


            'MainRun.Run_Step = -100
            Check.SafeDoor = 0          '安全門選項
            '
            Main_Thread.Start()
            'AcqImg_Thread.Start()
            'MILAcqImg_Thread.Start()    '2019/03/14 Rex
        End If

    End Sub

    Public Sub Homeing()
        Dim i As Integer
        Dim CheckTrig As Boolean
        For i = 0 To AxisIndex.Total - 1            '2019/01/10 Rex
            DMCard(0).AxisName(i).SV_set_ralm()
            DMCard(0).AxisName(i).cmdHoming()
        Next

        T(0).SOT = True
        Do
            If T(0).Count > 5 * 10 Then
                CheckTrig = True
            End If
            If CheckTrig = True Then
                Dim checksum As Integer = 0
                For i = 0 To AxisIndex.Total - 1            '2019/01/10 Rex
                    If DMCard(0).AxisName(i).IO_Status.MDS0 = 1 Then
                        DMCard(0).AxisName(i).Set_Pos(0)
                    End If
                    '
                    If DMCard(0).AxisName(i).Now_POS = 0 Then
                        checksum = checksum + (2 ^ i)
                    End If
                    '
                    If checksum = 2 ^ AxisIndex.Total - 1 Then
                        T(0).SOT = False
                        Exit Do
                    End If
                Next
            End If
            My.Application.DoEvents()
        Loop
    End Sub

    Public Sub Machine_INI_Read()
        Dim i, j, k As Integer
        Try
            Software = ReadINI("System", "SoftWare", TempString, Filename)
            ErrLogSavePath = ReadINI("SavePath", "ErrLogSavePath", TempString, Filename) '20220726 Elliott
            StepLogSavePath = ReadINI("SavePath", "StepLogSavePath", TempString, Filename) '20220726 Elliott
            UserLogSavePath = ReadINI("SavePath", "UserLogSavePath", TempString, Filename) '20220726 Elliott
            'TapeTight = ReadINI("F2Setting", "TapeTight", TempString, Filename)
            'TapeBackRoll = ReadINI("F2Setting", "TapeBackRoll", TempString, Filename)
            'TapeRoll = ReadINI("F2Setting", "TapeRoll", TempString, Filename)
            'TapeAddLength = ReadINI("F2Setting", "TapeAddLength", TempString, Filename)
            'F2_Roll_Compare_Count = ReadINI("F2Setting", "Roll_Compare_Count", TempString, Filename)
            'F1_Roll_Compare_Count = ReadINI("F2Setting", "Roll_Compare_Count", TempString, Filename)

            Lift_Mylar_Error_Count_Compare = ReadINI("System", "Lift_Mylar_Error_Count_Compare", TempString, Filename) '2025/04/07 Elliott

            '2025/03/31 Elloitt
            F1_TapeTight = ReadINI("FSetting", "F1_TapeTight", TempString, Filename)
            F1_TapeBackRoll = ReadINI("FSetting", "F1_TapeBackRoll", TempString, Filename)
            F1_TapeRoll = ReadINI("FSetting", "F1_TapeRoll", TempString, Filename)
            F1_TapeAddLength = ReadINI("FSetting", "F1_TapeAddLength", TempString, Filename)
            F1_Roll_Compare_Count = ReadINI("FSetting", "F1_Roll_Compare_Count", TempString, Filename)
            F1_TapeEndAddLength = ReadINI("FSetting", "F1_TapeEndAddLength", TempString, Filename)

            F2_TapeTight = ReadINI("FSetting", "F2_TapeTight", TempString, Filename)
            F2_TapeBackRoll = ReadINI("FSetting", "F2_TapeBackRoll", TempString, Filename)
            F2_TapeRoll = ReadINI("FSetting", "F2_TapeRoll", TempString, Filename)
            F2_TapeAddLength = ReadINI("FSetting", "F2_TapeAddLength", TempString, Filename)
            F2_Roll_Compare_Count = ReadINI("FSetting", "F2_Roll_Compare_Count", TempString, Filename)
            F2_TapeEndAddLength = ReadINI("FSetting", "F2_TapeEndAddLength", TempString, Filename)

            '***************************

            F2Roll_Count = ReadINI("System", "F2_Roll_Count", TempString, Filename)
            F1Roll_Count = ReadINI("System", "F1_Roll_Count", TempString, Filename)
            B2RepeatAmount = ReadINI("System", "B2RepeatAmount", TempString, Filename)
            B3RepeatAmount = ReadINI("System", "B3RepeatAmount", TempString, Filename)
            ShakeTime = ReadINI("System", "ShakeTime", TempString, Filename)
            F2_Total_Roll_Count = ReadINI("System", "F2_Total_Roll_Count", TempString, Filename)
            F1_Total_Roll_Count = ReadINI("System", "F1_Total_Roll_Count", TempString, Filename)
            F2_Total_Roll_Count_Compare = ReadINI("System", "F2_Total_Roll_Count_Compare", TempString, Filename)
            F1_Total_Roll_Count_Compare = ReadINI("System", "F1_Total_Roll_Count_Compare", TempString, Filename)
            PDData.B2FinishedAmount = ReadINI("ActivationTime", "B2FinishedAmount", TempString, Filename) '2023/02/09 Elliott
            PDData.B3FinishedAmount = ReadINI("ActivationTime", "B3FinishedAmount", TempString, Filename) '2023/02/09 Elliott
            B2Press_Count = ReadINI("System", "B2Press_Count", TempString, Filename) '2023/07/12 Elliott
            B3Press_Count = ReadINI("System", "B3Press_Count", TempString, Filename) '2023/07/12 Elliott
            B2_Rolling_Forward_Compare_Count = ReadINI("System", "B2_Rolling_Forward_Compare_Count", TempString, Filename) '2023/10/16 Elliott
            B3_Rolling_Forward_Compare_Count = ReadINI("System", "B3_Rolling_Forward_Compare_Count", TempString, Filename) '2023/10/16 Elliott
            B2_Wheel_Count = ReadINI("System", "B2_Wheel_Count", TempString, Filename)  '2024/01/19 Elliott
            B3_Wheel_Count = ReadINI("System", "B3_Wheel_Count", TempString, Filename)  '2024/01/19 Elliott
            A1_WaitTime = ReadINI("System", "A1_WaitTime", TempString, Filename)  '2024/04/22 Elliott

            B2_ModbusTCP_IP = ReadINI("Modbus_TCP", "B2_IP", TempString, Filename)
            B3_ModbusTCP_IP = ReadINI("Modbus_TCP", "B3_IP", TempString, Filename)

            If ErrLogSavePath = "Error" Then
                ErrLogSavePath = ""
            End If
            If StepLogSavePath = "Error" Then
                StepLogSavePath = ""
            End If
            If UserLogSavePath = "Error" Then
                UserLogSavePath = ""
            End If
            FuncFlag.LineActive = ReadINI("System", "LineActive", TempString, Filename)
            FuncFlag.AutoRecover = ReadINI("System", "AutoRecover", TempString, Filename) '2023/04/17 Elliott
            PDData.FingerLift = ReadINI("System", "FingerLift", TempString, Filename)
            PDData.RepeatVacuum = ReadINI("System", "RepeatVacuum", TempString, Filename)
            PDData.LoadCell_State = ReadINI("System", "LoadCell", TempString, Filename)
            B2_Offset = ReadINI("System", "B2Offset", TempString, Filename)
            B3_Offset = ReadINI("System", "B3Offset", TempString, Filename)
            A1Up = ReadINI("System", "A1_Up", TempString, Filename)
            Try
                LoadCellMaximum = ReadINI("LoadCell", "Maximum", TempString, Filename) '2023/04/12 Elliott
                LoadCellMinimum = ReadINI("LoadCell", "Minimum", TempString, Filename) '2023/04/12 Elliott
            Catch ex As Exception
                WriteINI("LoadCell", "Maximum", "1.7", Filename)
                WriteINI("LoadCell", "Minimum", "0.7", Filename)
            End Try
            LoadCellRptCount = ReadINI("LoadCell", "RepeatCount", TempString, Filename) '2023/04/12 Elliott
            LoadCellTime = ReadINI("LoadCell", "Time", TempString, Filename) '2023/04/17 Elliott
            A1UpTime = ReadINI("System", "A1UpTime", TempString, Filename) '2023/04/28 Elliott
            FuncFlag.VacuumDelay = ReadINI("System", "VacuumDelay", TempString, Filename) '2023/05/22 Elliott
            FuncFlag.A1_Blow = ReadINI("System", "A1_Blow", TempString, Filename) '2023/05/23 Elliott
            FuncFlag.Lift_Mode = ReadINI("System", "Lift_Mode", TempString, Filename) '2023/05/23 Elliott
            B2_BackOffset = ReadINI("System", "B2BackOffset", TempString, Filename) '2023/05/23 Elliott
            B3_BackOffset = ReadINI("System", "B3BackOffset", TempString, Filename) '2023/05/23 Elliott
            A1_blow_Time = ReadINI("System", "A1_blow_Time", TempString, Filename) '2023/05/26 Elliott
            Help_Press = ReadINI("System", "Help_Press", TempString, Filename) '2024/01/19 Elliott
            Front_Vacuum_ByPass = ReadINI("System", "Front_Vacuum_ByPass", TempString, Filename) '2024/01/19 Elliott
            Back_Vacuum_ByPass = ReadINI("System", "Back_Vacuum_ByPass", TempString, Filename) '2024/01/19 Elliott
            Lift_Mylar_Error_Enable = ReadINI("System", "Lift_Mylar_Error_Enable", TempString, Filename) '2025/03/19 Elliott
            Clean_Roll_Option_Temp = ReadINI("FSetting", "Clean_Roll_Option", TempString, Filename) '2025/06/06 Elliott

            Paste_Press_Temp = ReadINI("System", "Paste_Press", TempString, Filename)


            'B2PortName = ReadINI("SMC_ITV", "B2ComPortName", TempString, Filename)
            'B2BaudRate = Val(ReadINI("SMC_ITV", "B2BaudRate", TempString, Filename))
            'B3PortName = ReadINI("SMC_ITV", "B3ComPortName", TempString, Filename)
            'B3BaudRate = Val(ReadINI("SMC_ITV", "B3BaudRate", TempString, Filename))

            '2023/12/21 Elliott
            ITV_B2_Value = ReadINI("SMC_ITV", "ITV_B2_Value", TempString, Filename)
            ITV_B3_Value = ReadINI("SMC_ITV", "ITV_B3_Value", TempString, Filename)
            '********************
            'For i = 0 To gDMCExistCards - 1     '2020/10/06 Rex
            i = NodeType.IOIdx
            'DMC1_IN
            DMCard(i).D_IN.CardNo = ReadINI("DMC" + Trim(i + 1) + "_IN", "CardNo", TempString, Filename)
            DMCard(i).D_IN.NodeID = ReadINI("DMC" + Trim(i + 1) + "_IN", "NodeID", TempString, Filename)
            DMCard(i).D_IN.SlotID = ReadINI("DMC" + Trim(i + 1) + "_IN", "SlotID", TempString, Filename)
            '2018/08/10 Rex
            DMCard(i).Num_IN64 = ReadINI("DMC" + Trim(i + 1) + "_IN", "Qty64", TempString, Filename)
            DMCard(i).Num_IN32 = ReadINI("DMC" + Trim(i + 1) + "_IN", "Qty32", TempString, Filename)

            'DMC1_OUT
            DMCard(i).D_OUT.CardNo = ReadINI("DMC" + Trim(i + 1) + "_OUT", "CardNo", TempString, Filename)
            DMCard(i).D_OUT.NodeID = ReadINI("DMC" + Trim(i + 1) + "_OUT", "NodeID", TempString, Filename)
            DMCard(i).D_OUT.SlotID = ReadINI("DMC" + Trim(i + 1) + "_OUT", "SlotID", TempString, Filename)
            '2018/08/10 Rex
            DMCard(i).Num_OUT64 = ReadINI("DMC" + Trim(i + 1) + "_OUT", "Qty64", TempString, Filename)
            DMCard(i).Num_OUT32 = ReadINI("DMC" + Trim(i + 1) + "_OUT", "Qty32", TempString, Filename)
            i = NodeType.ServoIdx
            For j = 0 To AxisIndex.Total - 1
                DMCard(i).AxisName(j) = New Axis
                'DMCard(i).AxisName(j).Name = ReadINI("Axis" & j, "AxisName", TempString, Filename) '2022/04/27
            Next
            'Next

            'DMC_All Axis Name 
            DMCard(NodeType.ServoIdx).AxisName(AxisIndex.A1).Name = "AxisA1"
            DMCard(NodeType.ServoIdx).AxisName(AxisIndex.B3).Name = "AxisB3"
            DMCard(NodeType.ServoIdx).AxisName(AxisIndex.B2).Name = "AxisB2"
            DMCard(NodeType.ServoIdx).AxisName(AxisIndex.B3A).Name = "AxisB3A"
            DMCard(NodeType.ServoIdx).AxisName(AxisIndex.B2A).Name = "AxisB2A"
            DMCard(NodeType.ServoIdx).AxisName(AxisIndex.F1).Name = "AxisF1"
            DMCard(NodeType.ServoIdx).AxisName(AxisIndex.F2).Name = "AxisF2"
            DMCard(NodeType.ServoIdx).AxisName(AxisIndex.B11).Name = "AxisB11"
            DMCard(NodeType.ServoIdx).AxisName(AxisIndex.B12).Name = "AxisB12"
            'DMCard(0).AxisName(AxisIndex.Tape_Z).Name = ReadINI("Axis" & "2", "AxisName", TempString, Filename)


            'DMCard(0).AxisName(AxisIndex.Step45).Name = "Step45"

            '
            'For k = 0 To gDMCExistCards - 1
            k = NodeType.ServoIdx
            For j = 1 To 10
                For i = 0 To AxisIndex.Total - 1
                    DMCard(k).AxisName(i).CardNo = ReadINI(DMCard(k).AxisName(i).Name, "CardNo", TempString, Filename)
                    DMCard(k).AxisName(i).NodeID = ReadINI(DMCard(k).AxisName(i).Name, "NodeID", TempString, Filename)
                    DMCard(k).AxisName(i).SlotID = ReadINI(DMCard(k).AxisName(i).Name, "SlotID", TempString, Filename)
                    DMCard(k).AxisName(i).P44 = ReadINI(DMCard(k).AxisName(i).Name, "P44", TempString, Filename)
                    DMCard(k).AxisName(i).P45 = ReadINI(DMCard(k).AxisName(i).Name, "P45", TempString, Filename)
                    DMCard(k).AxisName(i).HomeMode = ReadINI(DMCard(k).AxisName(i).Name, "HomeMode", TempString, Filename)
                    DMCard(k).AxisName(i).HomeStartSpeed = ReadINI(DMCard(k).AxisName(i).Name, "HomeStartSpeed", TempString, Filename)
                    DMCard(k).AxisName(i).HomeMaxSpeed = ReadINI(DMCard(k).AxisName(i).Name, "HomeMaxSpeed", TempString, Filename)
                    DMCard(k).AxisName(i).HomeOffset = ReadINI(DMCard(k).AxisName(i).Name, "HomeOffset", TempString, Filename)
                    DMCard(k).AxisName(i).Tacc = ReadINI(DMCard(k).AxisName(i).Name, "Tacc", TempString, Filename)
                    DMCard(k).AxisName(i).Tdec = ReadINI(DMCard(k).AxisName(i).Name, "Tdec", TempString, Filename)
                    DMCard(k).AxisName(i).LowerLimit = ReadINI(DMCard(k).AxisName(i).Name, "POS_LowLimit", TempString, Filename)
                    DMCard(k).AxisName(i).UpperLimit = ReadINI(DMCard(k).AxisName(i).Name, "POS_UpperLimit", TempString, Filename)      '2022/03/17 Rex

                    'If i = AxisIndex.Step45 Or i = AxisIndex.Step90 Or i = AxisIndex.Step135 Then
                    '    DMCard(k).AxisName(i).StepRatio = ReadINI(DMCard(k).AxisName(i).Name, "StepRatio", TempString, Filename)
                    'End If
                    'Server Position
                    DMCard(k).AxisName(i).CMP_POS(j) = ReadINI(DMCard(k).AxisName(i).Name, "POS" & Trim(j), TempString, Filename)
                    DMCard(k).AxisName(i).POS_Param(j).Drst = DMCard(k).AxisName(i).CMP_POS(j)
                    DMCard(k).AxisName(i).POS_Param(j).StrVel = ReadINI(DMCard(k).AxisName(i).Name, "POS" & Trim(j) & "_StrVel", TempString, Filename)
                    DMCard(k).AxisName(i).POS_Param(j).MaxVel = ReadINI(DMCard(k).AxisName(i).Name, "POS" & Trim(j) & "_MaxVel", TempString, Filename)
                    DMCard(k).AxisName(i).POS_Param(j).Tacc = ReadINI(DMCard(k).AxisName(i).Name, "POS" & Trim(j) & "_Tacc", TempString, Filename)          '2020/10/06 Rex
                    DMCard(k).AxisName(i).POS_Param(j).Tdac = ReadINI(DMCard(k).AxisName(i).Name, "POS" & Trim(j) & "_Tdec", TempString, Filename)          '2020/10/06 Rex
                    DMCard(k).AxisName(i).POS_Param(j).Name = ReadINI(DMCard(k).AxisName(i).Name, "POS" & Trim(j) & "_Name", TempString, Filename)   '2022/04/27
                Next
            Next
            'Next

            'Read TowerLight parameters
            'Call LoadTowerLightParams()         '2020/09/22 Rex


        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Public Sub LoadLightBoard()     '2020/02/17 Rex
        Try
            'VisLight.Rs232.PortName = ReadINI("VisLight", "PortName", , TempString, Filename)
            'VisLight.Channels = ReadINI("VisLight", "Channels", , TempString, Filename)
            Dim i As Integer
            ReDim LightBoard(ReadINI("System", "LightBoard", TempString, Filename) - 1)
            For i = 0 To LightBoard.Length - 1
                LightBoard(i) = New Saito
                LightBoard(i).Rs232.PortName = ReadINI("LightBoard" & i.ToString, "PortName", TempString, Filename)
                LightBoard(i).Channel = ReadINI("LightBoard" & i.ToString, "Channel", TempString, Filename)
            Next

            ReDim LightBox(ReadINI("System", "LightBox", TempString, Filename) - 1)
            For i = 0 To LightBox.Length - 1
                LightBox(i) = New Hight_Bright_Tech
                LightBox(i).Rs232.PortName = ReadINI("LightBox" & i.ToString, "PortName", TempString, Filename)
                LightBox(i).Channel = ReadINI("LightBox" & i.ToString, "Channel", TempString, Filename)
            Next
        Catch ex As Exception
            MessageBox.Show("讀取光源系統檔錯誤")
        End Try
    End Sub
    'Public Sub CSVImport()
    '    Dim CsvImport As New OpenFileDialog()

    '    If CsvImport.ShowDialog = Windows.Forms.DialogResult.OK Then

    '        '先把CSV變成TXT檔，再去Parse
    '        'My.Computer.FileSystem.CopyFile(CsvImport.FileName, CsvImport.FileName.Replace("Vietnamese.csv", "Vietnamese.txt"))
    '        Dim input = My.Computer.FileSystem.OpenTextFieldParser(CsvImport.FileName.Replace("Vietnamese.csv", "Vietnamese.txt"))

    '        '原本的CSV是用欄位隔開的不過轉成Txt後就自動用，號分隔，所以要用這行判斷
    '        input.SetDelimiters(",")

    '        '把資料讀進去ArrayList
    '        Dim rows As New ArrayList

    '        '先把第一列Title讀掉
    '        'Dim title() As String
    '        'title = input.ReadFields()

    '        While (Not input.endofdata)
    '            rows.Add(input.ReadFields)

    '        End While
    '    End If
    'End Sub

    Public Sub LoadAllLanguage()     '2026/01/29 Elliott
        Dim csvPath As String = AppPath & "\Language\MultiLang.csv"

        If Not IO.File.Exists(csvPath) Then
            MessageBox.Show("找不到語言整合檔: " & csvPath)
            Return
        End If

        Try
            ' 使用系統預設編碼 (ANSI) 讀取，確保中、越文顯示正常
            Using myreader As New Microsoft.VisualBasic.FileIO.TextFieldParser(csvPath, System.Text.Encoding.Default)
                myreader.TextFieldType = Microsoft.VisualBasic.FileIO.FieldType.Delimited
                myreader.SetDelimiters(",")
                myreader.HasFieldsEnclosedInQuotes = True

                While Not myreader.EndOfData
                    Dim fields() As String = myreader.ReadFields()
                    If fields.Length < 5 Then Continue While ' 欄位不足則跳過

                    Dim category As String = fields(0).Trim()
                    Dim id As Integer = 0
                    If Not Integer.TryParse(fields(1), id) Then Continue While

                    ' 取得三種語言內容 (2:繁中, 3:英文, 4:越南文)
                    Dim langs() As String = {fields(2), fields(3), fields(4)}

                    ' 遍歷三種語系 (j: 0=中, 1=英, 2=越)
                    For j As Integer = 0 To 2
                        ' 針對 Step/Err 類型的 Offset 計算 (0,2,4 或 1,3,5)
                        Dim stepIdx As Integer = If(id < 0, 1 + (j * 2), 0 + (j * 2))
                        Dim absId As Integer = Math.Abs(id)

                        Select Case category
                            ' ===== 1. UI 文字類別 (使用 0, 1, 2 索引) =====
                            Case "MainText" : MainText(j, id) = langs(j)
                            Case "CMPText" : CMPText(j, id) = langs(j)
                            Case "VisionText" : VisionText(j, id) = langs(j)
                            Case "UserText" : UserText(j, id) = langs(j)
                            Case "MsgBox" : MsgBoxText(j, id) = langs(j)
                            Case "RecipeText" : RecipeSettingText(j, id) = langs(j)

                                ' ===== 2. Step 動作類別 (使用 stepIdx) =====
                            Case "MainSTEP" : Main_Step(stepIdx, absId) = langs(j)
                            Case "VisionSTEP" : Vision_Step(stepIdx, absId) = langs(j)
                            Case "A1STEP" : A1_Step(stepIdx, absId) = langs(j)
                            Case "A2STEP" : A2_Step(stepIdx, absId) = langs(j)
                            Case "B11STEP" : B11_Step(stepIdx, absId) = langs(j)
                            Case "B12Step" : B12_Step(stepIdx, absId) = langs(j)
                            Case "B2Step" : B2_Step(stepIdx, absId) = langs(j)
                            Case "B3Step" : B3_Step(stepIdx, absId) = langs(j)
                            Case "B4Step" : B4_Step(stepIdx, absId) = langs(j)
                            Case "B5Step" : B5_Step(stepIdx, absId) = langs(j)
                            Case "C1Step" : C1_Step(stepIdx, absId) = langs(j)
                            Case "C2Step" : C2_Step(stepIdx, absId) = langs(j)
                            Case "D1Step" : D1_Step(stepIdx, absId) = langs(j)
                            Case "D2Step" : D2_Step(stepIdx, absId) = langs(j)
                            Case "E1Step" : E1_Step(stepIdx, absId) = langs(j)
                            Case "E2Step" : E2_Step(stepIdx, absId) = langs(j)
                            Case "F1Step" : F1_Step(stepIdx, absId) = langs(j)
                            Case "F2Step" : F2_Step(stepIdx, absId) = langs(j)
                            Case "G1Step" : G1_Step(stepIdx, absId) = langs(j)
                            Case "G2Step" : G2_Step(stepIdx, absId) = langs(j)

                                ' ===== 3. Error 報警類別 (使用 stepIdx) =====
                            Case "MainErr" : MainRun1.ErrorMessage(stepIdx, absId) = langs(j)
                            Case "A1Err" : MA1.ErrorMessage(stepIdx, absId) = langs(j)
                            Case "A2Err" : MA2.ErrorMessage(stepIdx, absId) = langs(j)
                            Case "B11Err" : MB11.ErrorMessage(stepIdx, absId) = langs(j)
                            Case "B12Err" : MB12.ErrorMessage(stepIdx, absId) = langs(j)
                            Case "B2Err" : MB2.ErrorMessage(stepIdx, absId) = langs(j)
                            Case "B3Err" : MB3.ErrorMessage(stepIdx, absId) = langs(j)
                            Case "B4Err" : MB4.ErrorMessage(stepIdx, absId) = langs(j)
                            Case "B5Err" : MB5.ErrorMessage(stepIdx, absId) = langs(j)
                            Case "C1Err" : MC1.ErrorMessage(stepIdx, absId) = langs(j)
                            Case "C2Err" : MC2.ErrorMessage(stepIdx, absId) = langs(j)
                            Case "D1Err" : MD1.ErrorMessage(stepIdx, absId) = langs(j)
                            Case "D2Err" : MD2.ErrorMessage(stepIdx, absId) = langs(j)
                            Case "E1Err" : ME1.ErrorMessage(stepIdx, absId) = langs(j)
                            Case "E2Err" : ME2.ErrorMessage(stepIdx, absId) = langs(j)
                            Case "F1Err" : MF1.ErrorMessage(stepIdx, absId) = langs(j)
                            Case "F2Err" : MF2.ErrorMessage(stepIdx, absId) = langs(j)
                            Case "G1Err" : MG1.ErrorMessage(stepIdx, absId) = langs(j)
                            Case "G2Err" : MG2.ErrorMessage(stepIdx, absId) = langs(j)

                                ' ===== 4. Solution 解決方案類別 (使用 stepIdx) =====
                            Case "MainSolution" : MainRun1.SolveMessage(stepIdx, absId) = langs(j)
                            Case "A1Solution" : MA1.SolveMessage(stepIdx, absId) = langs(j)
                            Case "A2Solution" : MA2.SolveMessage(stepIdx, absId) = langs(j)
                            Case "B11Solution" : MB11.SolveMessage(stepIdx, absId) = langs(j)
                            Case "B12Solution" : MB12.SolveMessage(stepIdx, absId) = langs(j)
                            Case "B2Solution" : MB2.SolveMessage(stepIdx, absId) = langs(j)
                            Case "B3Solution" : MB3.SolveMessage(stepIdx, absId) = langs(j)
                            Case "B4Solution" : MB4.SolveMessage(stepIdx, absId) = langs(j)
                            Case "B5Solution" : MB5.SolveMessage(stepIdx, absId) = langs(j)
                            Case "C1Solution" : MC1.SolveMessage(stepIdx, absId) = langs(j)
                            Case "C2Solution" : MC2.SolveMessage(stepIdx, absId) = langs(j)
                            Case "D1Solution" : MD1.SolveMessage(stepIdx, absId) = langs(j)
                            Case "D2Solution" : MD2.SolveMessage(stepIdx, absId) = langs(j)
                            Case "E1Solution" : ME1.SolveMessage(stepIdx, absId) = langs(j)
                            Case "E2Solution" : ME2.SolveMessage(stepIdx, absId) = langs(j)
                            Case "F1Solution" : MF1.SolveMessage(stepIdx, absId) = langs(j)
                            Case "F2Solution" : MF2.SolveMessage(stepIdx, absId) = langs(j)
                            Case "G1Solution" : MG1.SolveMessage(stepIdx, absId) = langs(j)
                            Case "G2Solution" : MG2.SolveMessage(stepIdx, absId) = langs(j)
                        End Select
                    Next
                End While
            End Using

            FuncFlag.LangIniLoaded = True
            SwitchLanguage(LangIndex)

        Catch ex As Exception
            MessageBox.Show("語言載入異常: " & ex.Message)
        End Try
    End Sub
    

    Public Sub LoadStepIni()
        Dim IniPath(2) As String
        Dim bufString As String
        Dim i, j As Integer

        IniPath(0) = AppPath & "\Language\Ch.ini"
        IniPath(1) = AppPath & "\Language\Eng.ini"
        'IniPath(2) = AppPath & "\Language\Vietnamese.ini"

        Try '2014/6/6   
            For j = 0 To 1
                For i = -100 To 1000
                    bufString = "STEP(" & i & ")"

                    If i < 0 Then
                        Main_Step(1 + (j * 2), Math.Abs(i)) = ReadINI("Main_Step", bufString, "N/A", IniPath(j))
                        Vision_Step(1 + (j * 2), Math.Abs(i)) = ReadINI("Vision_Step", bufString, "N/A", IniPath(j))
                        A1_Step(1 + (j * 2), Math.Abs(i)) = ReadINI("A1_Step", bufString, "N/A", IniPath(j))
                        A2_Step(1 + (j * 2), Math.Abs(i)) = ReadINI("A2_Step", bufString, "N/A", IniPath(j))
                        B11_Step(1 + (j * 2), Math.Abs(i)) = ReadINI("B11_Step", bufString, "N/A", IniPath(j))
                        B12_Step(1 + (j * 2), Math.Abs(i)) = ReadINI("B12_Step", bufString, "N/A", IniPath(j))
                        B2_Step(1 + (j * 2), Math.Abs(i)) = ReadINI("B2_Step", bufString, "N/A", IniPath(j))
                        B3_Step(1 + (j * 2), Math.Abs(i)) = ReadINI("B3_Step", bufString, "N/A", IniPath(j))
                        C1_Step(1 + (j * 2), Math.Abs(i)) = ReadINI("C1_Step", bufString, "N/A", IniPath(j))
                        C2_Step(1 + (j * 2), Math.Abs(i)) = ReadINI("C2_Step", bufString, "N/A", IniPath(j))
                        D1_Step(1 + (j * 2), Math.Abs(i)) = ReadINI("D1_Step", bufString, "N/A", IniPath(j))
                        D2_Step(1 + (j * 2), Math.Abs(i)) = ReadINI("D2_Step", bufString, "N/A", IniPath(j))
                        E1_Step(1 + (j * 2), Math.Abs(i)) = ReadINI("E1_Step", bufString, "N/A", IniPath(j))
                        E2_Step(1 + (j * 2), Math.Abs(i)) = ReadINI("E2_Step", bufString, "N/A", IniPath(j))
                        F1_Step(1 + (j * 2), Math.Abs(i)) = ReadINI("F1_Step", bufString, "N/A", IniPath(j))
                        F2_Step(1 + (j * 2), Math.Abs(i)) = ReadINI("F2_Step", bufString, "N/A", IniPath(j))
                        G1_Step(1 + (j * 2), Math.Abs(i)) = ReadINI("G1_Step", bufString, "N/A", IniPath(j))
                        G2_Step(1 + (j * 2), Math.Abs(i)) = ReadINI("G2_Step", bufString, "N/A", IniPath(j))
                        B4_Step(1 + (j * 2), Math.Abs(i)) = ReadINI("B4_Step", bufString, "N/A", IniPath(j))
                        B5_Step(1 + (j * 2), Math.Abs(i)) = ReadINI("B5_Step", bufString, "N/A", IniPath(j))
                    Else
                        Main_Step(0 + (j * 2), Math.Abs(i)) = ReadINI("Main_Step", bufString, "N/A", IniPath(j))
                        Vision_Step(0 + (j * 2), Math.Abs(i)) = ReadINI("Vision_Step", bufString, "N/A", IniPath(j))
                        A1_Step(0 + (j * 2), Math.Abs(i)) = ReadINI("A1_Step", bufString, "N/A", IniPath(j))
                        A2_Step(0 + (j * 2), Math.Abs(i)) = ReadINI("A2_Step", bufString, "N/A", IniPath(j))
                        B11_Step(0 + (j * 2), Math.Abs(i)) = ReadINI("B11_Step", bufString, "N/A", IniPath(j))
                        B12_Step(0 + (j * 2), Math.Abs(i)) = ReadINI("B12_Step", bufString, "N/A", IniPath(j))
                        B2_Step(0 + (j * 2), Math.Abs(i)) = ReadINI("B2_Step", bufString, "N/A", IniPath(j))
                        B3_Step(0 + (j * 2), Math.Abs(i)) = ReadINI("B3_Step", bufString, "N/A", IniPath(j))
                        C1_Step(0 + (j * 2), Math.Abs(i)) = ReadINI("C1_Step", bufString, "N/A", IniPath(j))
                        C2_Step(0 + (j * 2), Math.Abs(i)) = ReadINI("C2_Step", bufString, "N/A", IniPath(j))
                        D1_Step(0 + (j * 2), Math.Abs(i)) = ReadINI("D1_Step", bufString, "N/A", IniPath(j))
                        D2_Step(0 + (j * 2), Math.Abs(i)) = ReadINI("D2_Step", bufString, "N/A", IniPath(j))
                        E1_Step(0 + (j * 2), Math.Abs(i)) = ReadINI("E1_Step", bufString, "N/A", IniPath(j))
                        E2_Step(0 + (j * 2), Math.Abs(i)) = ReadINI("E2_Step", bufString, "N/A", IniPath(j))
                        F1_Step(0 + (j * 2), Math.Abs(i)) = ReadINI("F1_Step", bufString, "N/A", IniPath(j))
                        F2_Step(0 + (j * 2), Math.Abs(i)) = ReadINI("F2_Step", bufString, "N/A", IniPath(j))
                        G1_Step(0 + (j * 2), Math.Abs(i)) = ReadINI("G1_Step", bufString, "N/A", IniPath(j))
                        G2_Step(0 + (j * 2), Math.Abs(i)) = ReadINI("G2_Step", bufString, "N/A", IniPath(j))
                        B4_Step(0 + (j * 2), Math.Abs(i)) = ReadINI("B4_Step", bufString, "N/A", IniPath(j))
                        B5_Step(0 + (j * 2), Math.Abs(i)) = ReadINI("B5_Step", bufString, "N/A", IniPath(j))
                    End If
                Next
            Next

       
            Dim myreader As Microsoft.VisualBasic.FileIO.TextFieldParser '2022/07/01 Elliott
            myreader = New Microsoft.VisualBasic.FileIO.TextFieldParser("D:\Gilliontec\313SBS\SysInfo\Language\Vietnamese.csv", System.Text.Encoding.Default)
            Dim readerdelimiters As String() = {","} '分隔字元
            myreader.Delimiters = readerdelimiters
            Dim ArrayData() As String
            Dim Ar1() As String
            Dim Ar2() As String
            Do While Not myreader.EndOfData
                ArrayData = myreader.ReadFields()
                Ar1 = Split(ArrayData(0), "=")
                Ar2 = Split(Ar1(0), "_")
                For i = -100 To 999
                    Select Case Ar2(0)
                        Case "MainSTEP"
                            If Ar2(1) < 0 Then
                                Main_Step(1 + (2 * 2), Math.Abs(CInt(Ar2(1)))) = Ar1(1)
                            Else
                                Main_Step(0 + (2 * 2), Ar2(1)) = Ar1(1)
                            End If
                        Case "A1STEP"
                            If Ar2(1) < 0 Then
                                A1_Step(1 + (2 * 2), Math.Abs(CInt(Ar2(1)))) = Ar1(1)
                            Else
                                A1_Step(0 + (2 * 2), Ar2(1)) = Ar1(1)
                            End If
                        Case "A1Err"
                            If Ar2(1) < 0 Then
                                MA1.ErrorMessage(1 + (2 * 2), Math.Abs(CInt(Ar2(1)))) = Ar1(1)
                            Else
                                MA1.ErrorMessage(0 + (2 * 2), Ar2(1)) = Ar1(1)
                            End If
                        Case "A1Solution"
                            If Ar2(1) < 0 Then
                                MA1.SolveMessage(1 + (2 * 2), Math.Abs(CInt(Ar2(1)))) = Ar1(1)
                            Else
                                MA1.SolveMessage(0 + (2 * 2), Ar2(1)) = Ar1(1)
                            End If
                        Case "A2STEP"
                            If Ar2(1) < 0 Then
                                A2_Step(1 + (2 * 2), Math.Abs(CInt(Ar2(1)))) = Ar1(1)
                            Else
                                A2_Step(0 + (2 * 2), Ar2(1)) = Ar1(1)
                            End If
                        Case "A2Err"
                            If Ar2(1) < 0 Then
                                MA2.ErrorMessage(1 + (2 * 2), Math.Abs(CInt(Ar2(1)))) = Ar1(1)
                            Else
                                MA2.ErrorMessage(0 + (2 * 2), Ar2(1)) = Ar1(1)
                            End If
                        Case "A2Solution"
                            If Ar2(1) < 0 Then
                                MA2.SolveMessage(1 + (2 * 2), Math.Abs(CInt(Ar2(1)))) = Ar1(1)
                            Else
                                MA2.SolveMessage(0 + (2 * 2), Ar2(1)) = Ar1(1)
                            End If
                        Case "B2STEP"
                            If Ar2(1) < 0 Then
                                B2_Step(1 + (2 * 2), Math.Abs(CInt(Ar2(1)))) = Ar1(1)
                            Else
                                B2_Step(0 + (2 * 2), Ar2(1)) = Ar1(1)
                            End If
                        Case "B2Err"
                            If Ar2(1) < 0 Then
                                MB2.ErrorMessage(1 + (2 * 2), Math.Abs(CInt(Ar2(1)))) = Ar1(1)
                            Else
                                MB2.ErrorMessage(0 + (2 * 2), Ar2(1)) = Ar1(1)
                            End If
                        Case "B2Solution"
                            If Ar2(1) < 0 Then
                                MB2.SolveMessage(1 + (2 * 2), Math.Abs(CInt(Ar2(1)))) = Ar1(1)
                            Else
                                MB2.SolveMessage(0 + (2 * 2), Ar2(1)) = Ar1(1)
                            End If
                        Case "B3STEP"
                            If Ar2(1) < 0 Then
                                B3_Step(1 + (2 * 2), Math.Abs(CInt(Ar2(1)))) = Ar1(1)
                            Else
                                B3_Step(0 + (2 * 2), Ar2(1)) = Ar1(1)
                            End If
                        Case "B3Err"
                            If Ar2(1) < 0 Then
                                MB3.ErrorMessage(1 + (2 * 2), Math.Abs(CInt(Ar2(1)))) = Ar1(1)
                            Else
                                MB3.ErrorMessage(0 + (2 * 2), Ar2(1)) = Ar1(1)
                            End If
                        Case "B3Solution"
                            If Ar2(1) < 0 Then
                                MB3.SolveMessage(1 + (2 * 2), Math.Abs(CInt(Ar2(1)))) = Ar1(1)
                            Else
                                MB3.SolveMessage(0 + (2 * 2), Ar2(1)) = Ar1(1)
                            End If
                        Case "B4STEP"
                            If Ar2(1) < 0 Then
                                B4_Step(1 + (2 * 2), Math.Abs(CInt(Ar2(1)))) = Ar1(1)
                            Else
                                B4_Step(0 + (2 * 2), Ar2(1)) = Ar1(1)
                            End If
                        Case "B4Err"
                            If Ar2(1) < 0 Then
                                MB4.ErrorMessage(1 + (2 * 2), Math.Abs(CInt(Ar2(1)))) = Ar1(1)
                            Else
                                MB4.ErrorMessage(0 + (2 * 2), Ar2(1)) = Ar1(1)
                            End If
                        Case "B4Solution"
                            If Ar2(1) < 0 Then
                                MB4.SolveMessage(1 + (2 * 2), Math.Abs(CInt(Ar2(1)))) = Ar1(1)
                            Else
                                MB4.SolveMessage(0 + (2 * 2), Ar2(1)) = Ar1(1)
                            End If
                        Case "B5STEP"
                            If Ar2(1) < 0 Then
                                B5_Step(1 + (2 * 2), Math.Abs(CInt(Ar2(1)))) = Ar1(1)
                            Else
                                B5_Step(0 + (2 * 2), Ar2(1)) = Ar1(1)
                            End If
                        Case "B5Err"
                            If Ar2(1) < 0 Then
                                MB5.ErrorMessage(1 + (2 * 2), Math.Abs(CInt(Ar2(1)))) = Ar1(1)
                            Else
                                MB5.ErrorMessage(0 + (2 * 2), Ar2(1)) = Ar1(1)
                            End If
                        Case "B5Solution"
                            If Ar2(1) < 0 Then
                                MB5.SolveMessage(1 + (2 * 2), Math.Abs(CInt(Ar2(1)))) = Ar1(1)
                            Else
                                MB5.SolveMessage(0 + (2 * 2), Ar2(1)) = Ar1(1)
                            End If
                        Case "C1STEP"
                            If Ar2(1) < 0 Then
                                C1_Step(1 + (2 * 2), Math.Abs(CInt(Ar2(1)))) = Ar1(1)
                            Else
                                C1_Step(0 + (2 * 2), Ar2(1)) = Ar1(1)
                            End If
                        Case "C1Err"
                            If Ar2(1) < 0 Then
                                MC1.ErrorMessage(1 + (2 * 2), Math.Abs(CInt(Ar2(1)))) = Ar1(1)
                            Else
                                MC1.ErrorMessage(0 + (2 * 2), Ar2(1)) = Ar1(1)
                            End If
                        Case "C1Solution"
                            If Ar2(1) < 0 Then
                                MC1.SolveMessage(1 + (2 * 2), Math.Abs(CInt(Ar2(1)))) = Ar1(1)
                            Else
                                MC1.SolveMessage(0 + (2 * 2), Ar2(1)) = Ar1(1)
                            End If
                        Case "C2STEP"
                            If Ar2(1) < 0 Then
                                C2_Step(1 + (2 * 2), Math.Abs(CInt(Ar2(1)))) = Ar1(1)
                            Else
                                C2_Step(0 + (2 * 2), Ar2(1)) = Ar1(1)
                            End If
                        Case "C2Err"
                            If Ar2(1) < 0 Then
                                MC2.ErrorMessage(1 + (2 * 2), Math.Abs(CInt(Ar2(1)))) = Ar1(1)
                            Else
                                MC2.ErrorMessage(0 + (2 * 2), Ar2(1)) = Ar1(1)
                            End If
                        Case "C2Solution"
                            If Ar2(1) < 0 Then
                                MC2.SolveMessage(1 + (2 * 2), Math.Abs(CInt(Ar2(1)))) = Ar1(1)
                            Else
                                MC2.SolveMessage(0 + (2 * 2), Ar2(1)) = Ar1(1)
                            End If
                        Case "D1STEP"
                            If Ar2(1) < 0 Then
                                D1_Step(1 + (2 * 2), Math.Abs(CInt(Ar2(1)))) = Ar1(1)
                            Else
                                D1_Step(0 + (2 * 2), Ar2(1)) = Ar1(1)
                            End If
                        Case "D1Err"
                            If Ar2(1) < 0 Then
                                MD1.ErrorMessage(1 + (2 * 2), Math.Abs(CInt(Ar2(1)))) = Ar1(1)
                            Else
                                MD1.ErrorMessage(0 + (2 * 2), Ar2(1)) = Ar1(1)
                            End If
                        Case "D1Solution"
                            If Ar2(1) < 0 Then
                                MD1.SolveMessage(1 + (2 * 2), Math.Abs(CInt(Ar2(1)))) = Ar1(1)
                            Else
                                MD1.SolveMessage(0 + (2 * 2), Ar2(1)) = Ar1(1)
                            End If
                        Case "D2STEP"
                            If Ar2(1) < 0 Then
                                D2_Step(1 + (2 * 2), Math.Abs(CInt(Ar2(1)))) = Ar1(1)
                            Else
                                D2_Step(0 + (2 * 2), Ar2(1)) = Ar1(1)
                            End If
                        Case "D2Err"
                            If Ar2(1) < 0 Then
                                MD2.ErrorMessage(1 + (2 * 2), Math.Abs(CInt(Ar2(1)))) = Ar1(1)
                            Else
                                MD2.ErrorMessage(0 + (2 * 2), Ar2(1)) = Ar1(1)
                            End If
                        Case "D2Solution"
                            If Ar2(1) < 0 Then
                                MD2.SolveMessage(1 + (2 * 2), Math.Abs(CInt(Ar2(1)))) = Ar1(1)
                            Else
                                MD2.SolveMessage(0 + (2 * 2), Ar2(1)) = Ar1(1)
                            End If
                        Case "E1STEP"
                            If Ar2(1) < 0 Then
                                E1_Step(1 + (2 * 2), Math.Abs(CInt(Ar2(1)))) = Ar1(1)
                            Else
                                E1_Step(0 + (2 * 2), Ar2(1)) = Ar1(1)
                            End If
                        Case "E1Err"
                            If Ar2(1) < 0 Then
                                ME1.ErrorMessage(1 + (2 * 2), Math.Abs(CInt(Ar2(1)))) = Ar1(1)
                            Else
                                ME1.ErrorMessage(0 + (2 * 2), Ar2(1)) = Ar1(1)
                            End If
                        Case "E1Solution"
                            If Ar2(1) < 0 Then
                                ME1.SolveMessage(1 + (2 * 2), Math.Abs(CInt(Ar2(1)))) = Ar1(1)
                            Else
                                ME1.SolveMessage(0 + (2 * 2), Ar2(1)) = Ar1(1)
                            End If
                        Case "E2STEP"
                            If Ar2(1) < 0 Then
                                E2_Step(1 + (2 * 2), Math.Abs(CInt(Ar2(1)))) = Ar1(1)
                            Else
                                E2_Step(0 + (2 * 2), Ar2(1)) = Ar1(1)
                            End If
                        Case "E2Err"
                            If Ar2(1) < 0 Then
                                ME2.ErrorMessage(1 + (2 * 2), Math.Abs(CInt(Ar2(1)))) = Ar1(1)
                            Else
                                ME2.ErrorMessage(0 + (2 * 2), Ar2(1)) = Ar1(1)
                            End If
                        Case "E2Solution"
                            If Ar2(1) < 0 Then
                                ME2.SolveMessage(1 + (2 * 2), Math.Abs(CInt(Ar2(1)))) = Ar1(1)
                            Else
                                ME2.SolveMessage(0 + (2 * 2), Ar2(1)) = Ar1(1)
                            End If
                        Case "F1STEP"
                            If Ar2(1) < 0 Then
                                F1_Step(1 + (2 * 2), Math.Abs(CInt(Ar2(1)))) = Ar1(1)
                            Else
                                F1_Step(0 + (2 * 2), Ar2(1)) = Ar1(1)
                            End If
                        Case "F1Err"
                            If Ar2(1) < 0 Then
                                MF1.ErrorMessage(1 + (2 * 2), Math.Abs(CInt(Ar2(1)))) = Ar1(1)
                            Else
                                MF1.ErrorMessage(0 + (2 * 2), Ar2(1)) = Ar1(1)
                            End If
                        Case "F1Solution"
                            If Ar2(1) < 0 Then
                                MF1.SolveMessage(1 + (2 * 2), Math.Abs(CInt(Ar2(1)))) = Ar1(1)
                            Else
                                MF1.SolveMessage(0 + (2 * 2), Ar2(1)) = Ar1(1)
                            End If
                        Case "F2STEP"
                            If Ar2(1) < 0 Then
                                F2_Step(1 + (2 * 2), Math.Abs(CInt(Ar2(1)))) = Ar1(1)
                            Else
                                F2_Step(0 + (2 * 2), Ar2(1)) = Ar1(1)
                            End If
                        Case "F2Err"
                            If Ar2(1) < 0 Then
                                MF2.ErrorMessage(1 + (2 * 2), Math.Abs(CInt(Ar2(1)))) = Ar1(1)
                            Else
                                MF2.ErrorMessage(0 + (2 * 2), Ar2(1)) = Ar1(1)
                            End If
                        Case "F2Solution"
                            If Ar2(1) < 0 Then
                                MF2.SolveMessage(1 + (2 * 2), Math.Abs(CInt(Ar2(1)))) = Ar1(1)
                            Else
                                MF2.SolveMessage(0 + (2 * 2), Ar2(1)) = Ar1(1)
                            End If
                        Case "G1STEP"
                            If Ar2(1) < 0 Then
                                G1_Step(1 + (2 * 2), Math.Abs(CInt(Ar2(1)))) = Ar1(1)
                            Else
                                G1_Step(0 + (2 * 2), Ar2(1)) = Ar1(1)
                            End If
                        Case "G1Err"
                            If Ar2(1) < 0 Then
                                MG1.ErrorMessage(1 + (2 * 2), Math.Abs(CInt(Ar2(1)))) = Ar1(1)
                            Else
                                MG1.ErrorMessage(0 + (2 * 2), Ar2(1)) = Ar1(1)
                            End If
                        Case "G1Solution"
                            If Ar2(1) < 0 Then
                                MG1.SolveMessage(1 + (2 * 2), Math.Abs(CInt(Ar2(1)))) = Ar1(1)
                            Else
                                MG1.SolveMessage(0 + (2 * 2), Ar2(1)) = Ar1(1)
                            End If
                        Case "G2STEP"
                            If Ar2(1) < 0 Then
                                G2_Step(1 + (2 * 2), Math.Abs(CInt(Ar2(1)))) = Ar1(1)
                            Else
                                G2_Step(0 + (2 * 2), Ar2(1)) = Ar1(1)
                            End If
                        Case "G2Err"
                            If Ar2(1) < 0 Then
                                MG2.ErrorMessage(1 + (2 * 2), Math.Abs(CInt(Ar2(1)))) = Ar1(1)
                            Else
                                MG2.ErrorMessage(0 + (2 * 2), Ar2(1)) = Ar1(1)
                            End If
                        Case "G2Solution"
                            If Ar2(1) < 0 Then
                                MG2.SolveMessage(1 + (2 * 2), Math.Abs(CInt(Ar2(1)))) = Ar1(1)
                            Else
                                MG2.SolveMessage(0 + (2 * 2), Ar2(1)) = Ar1(1)
                            End If
                        Case "B11STEP"
                            If Ar2(1) < 0 Then
                                B11_Step(1 + (2 * 2), Math.Abs(CInt(Ar2(1)))) = Ar1(1)
                            Else
                                B11_Step(0 + (2 * 2), Ar2(1)) = Ar1(1)
                            End If
                        Case "B11Err"
                            If Ar2(1) < 0 Then
                                MB11.ErrorMessage(1 + (2 * 2), Math.Abs(CInt(Ar2(1)))) = Ar1(1)
                            Else
                                MB11.ErrorMessage(0 + (2 * 2), Ar2(1)) = Ar1(1)
                            End If
                        Case "B11Solution"
                            If Ar2(1) < 0 Then
                                MB11.SolveMessage(1 + (2 * 2), Math.Abs(CInt(Ar2(1)))) = Ar1(1)
                            Else
                                MB11.SolveMessage(0 + (2 * 2), Ar2(1)) = Ar1(1)
                            End If
                        Case "B12STEP"
                            If Ar2(1) < 0 Then
                                B12_Step(1 + (2 * 2), Math.Abs(CInt(Ar2(1)))) = Ar1(1)
                            Else
                                B12_Step(0 + (2 * 2), Ar2(1)) = Ar1(1)
                            End If
                        Case "B12Err"
                            If Ar2(1) < 0 Then
                                MB12.ErrorMessage(1 + (2 * 2), Math.Abs(CInt(Ar2(1)))) = Ar1(1)
                            Else
                                MB12.ErrorMessage(0 + (2 * 2), Ar2(1)) = Ar1(1)
                            End If
                        Case "B12Solution"
                            If Ar2(1) < 0 Then
                                MB12.SolveMessage(1 + (2 * 2), Math.Abs(CInt(Ar2(1)))) = Ar1(1)
                            Else
                                MB12.SolveMessage(0 + (2 * 2), Ar2(1)) = Ar1(1)
                            End If
                    End Select

                Next
            Loop
            

        Catch ex As Exception
            Throw ex
        End Try

    End Sub
    
    Public Sub LoadLangIni()
        Dim IniPath(2) As String
        Dim i, j, k, l, m, n As Integer

        IniPath(0) = AppPath & "\Language\Ch.ini"
        IniPath(1) = AppPath & "\Language\Eng.ini"
        'IniPath(2) = AppPath & "\Language\Vietnamese.ini"

        Try
            For i = 0 To 1
                For j = 1 To 200
                    MainText(i, j) = ReadINI("Main_Form", "MainText_" & j, "N/A", IniPath(i))
                    CMPText(i, j) = ReadINI("CMP_Form", "CMPText_" & j, "N/A", IniPath(i))
                    VisionText(i, j) = ReadINI("Vision_Form", "VisionText_" & j, "N/A", IniPath(i))
                    UserText(i, j) = ReadINI("User_Form", "UserText_" & j, "N/A", IniPath(i))
                    MsgBoxText(i, j) = ReadINI("MsgBox", "MsgText_" & j, "N/A", IniPath(i))
                    RecipeSettingText(i, j) = ReadINI("RecipeSetting_Form", "RecipeText_" & j, "N/A", IniPath(i))
                Next
            Next


            j = 1
            k = 1
            l = 1
            m = 1
            n = 1
            Dim myreader As Microsoft.VisualBasic.FileIO.TextFieldParser '2022/07/01 Elliott
            myreader = New Microsoft.VisualBasic.FileIO.TextFieldParser("D:\Gilliontec\313SBS\SysInfo\Language\Vietnamese.csv", System.Text.Encoding.Default)
            Dim readerdelimiters As String() = {","} '分隔字元
            myreader.Delimiters = readerdelimiters
            Dim ArrayData() As String
            Dim Ar1() As String
            Dim Ar2() As String
            Do While Not myreader.EndOfData
                ArrayData = myreader.ReadFields()
                Ar1 = Split(ArrayData(0), "=")
                Ar2 = Split(Ar1(0), "_")

                Select Case Ar2(0)
                    Case "MainText"
                        MainText(2, Ar2(1)) = Ar1(1)
                    Case "CMPText"
                        CMPText(2, Ar2(1)) = Ar1(1)
                    Case "UserText"
                        UserText(2, Ar2(1)) = Ar1(1)
                    Case "MsgText"
                        MsgBoxText(2, Ar2(1)) = Ar1(1)
                    Case "RecipeText"
                        RecipeSettingText(2, Ar2(1)) = Ar1(1)


                End Select
                'If Ar2(0) = "MainText" Then
                '    If j + 1 = Ar2(1) Then
                '        MainText(2, j) = Ar1(1)
                '    End If
                'End If

            Loop


            FuncFlag.LangIniLoaded = True
            SwitchLanguage(LangIndex)

        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Public Sub SwitchLanguage(ByVal Index As Integer)
        Mainform.lbl_SysName.Text = MainText(Index, 1)
        Mainform.lbl_LotID.Text = MainText(Index, 2)
        'Mainform.lbl_wkpcs.Text = MainText(Index, 3)
        Mainform.lbl_OP.Text = MainText(Index, 4)
        Mainform.lbl_Sum.Text = MainText(Index, 35)
        'Mainform.lbl_2D.Text = MainText(Index, 5)
        'Mainform.lbl_ReciptName.Text = MainText(Index, 6)
        Mainform.btn_Start.Text = MainText(Index, 7)
        Mainform.btn_Stop.Text = MainText(Index, 8)
        Mainform.btn_recover.Text = MainText(Index, 9)
        Mainform.btn_reset.Text = MainText(Index, 53)
        'MainForm1.btnUploadXml.Text = MainText(Index, 10)
        'MainForm1.btn_retest.Text = MainText(Index, 11)
        'MainForm1.btn_SaveImg.Text = MainText(Index, 12)
        Mainform.GroupBox4.Text = MainText(Index, 13)
        Mainform.TabControl2.TabPages.Item(0).Text = MainText(Index, 14)
        Mainform.TabControl2.TabPages.Item(1).Text = MainText(Index, 15)
        Mainform.TabControl2.TabPages.Item(2).Text = MainText(Index, 16)
        Mainform.TabControl2.TabPages.Item(3).Text = MainText(Index, 17)
        Mainform.TabControl2.TabPages.Item(4).Text = MainText(Index, 18)
        Mainform.TabControl2.TabPages.Item(5).Text = MainText(Index, 70)        '2026/01/29 Elliott
        Mainform.TabControl2.TabPages.Item(6).Text = MainText(Index, 49)
        Mainform.TabControl2.TabPages.Item(7).Text = MainText(Index, 71)
        Mainform.GB_Lang.Text = MainText(Index, 19)
        Mainform.Mainform_Cht.Text = MainText(Index, 20)
        Mainform.Mainform_Eng.Text = MainText(Index, 21)
        Mainform.ToolStriplblUser.Text = MainText(Index, 22)
        Mainform.ToolStriplblCMP.Text = MainText(Index, 23)
        Mainform.ToolStriplblIO.Text = MainText(Index, 24)
        Mainform.ToolStripLblTowerSetup.Text = MainText(Index, 25)
        Mainform.ToolStripLblRecipeSetting.Text = MainText(Index, 50)
        Mainform.ToolStripLblSavePath.Text = MainText(Index, 51)
        Mainform.GB_LineActive.Text = MainText(Index, 52)
        Mainform.ToolStriplblExit.Text = MainText(Index, 26)
        'MainForm1.GroupBox2.Text = MainText(Index, 27)
        'MainForm1.chkGetTeachImg.Text = MainText(Index, 28)
        Mainform.LblStation2.Text = MainText(Index, 29)
        Mainform.LblStation.Text = MainText(Index, 30)
        Mainform.LblMessage.Text = MainText(Index, 31)
        Mainform.LblMessage2.Text = MainText(Index, 31)
        Mainform.LblSlove.Text = MainText(Index, 32)
        Mainform.LblSlove2.Text = MainText(Index, 32)
        'RB_.DataGridView1.Columns(0).HeaderText = MainText(Index, 33)
        'RB_.DataGridView1.Columns(2).HeaderText = MainText(Index, 34)
        Mainform.lbl_Sum.Text = MainText(Index, 35)
        Mainform.chk_DispXML.Text = MainText(Index, 36)
        Mainform.lbl_Permission1.Text = MainText(Index, 37)
        Mainform.lbl_Permission2.Text = MainText(Index, 38)
        Mainform.chkCodeManual.Text = MainText(Index, 39)
        'MainForm1.gb_LightCtl.Text = MainText(Index, 40)
        'MainForm1.Label14.Text = MainText(Index, 41)
        'MainForm1.Label16.Text = MainText(Index, 42)
        Mainform.lbl_State2.Text = MainText(Index, 43)
        Mainform.Label5.Text = MainText(Index, 54)
        Mainform.Label6.Text = MainText(Index, 55)
        Mainform.Label7.Text = MainText(Index, 56)
        Mainform.Label8.Text = MainText(Index, 57)
        Mainform.Label9.Text = MainText(Index, 58)
        Mainform.Label10.Text = MainText(Index, 59)
        Mainform.Label11.Text = MainText(Index, 60)
        Mainform.Label12.Text = MainText(Index, 61)
        Mainform.Label30.Text = MainText(Index, 62)
        Mainform.Label31.Text = MainText(Index, 63)
        Mainform.Label36.Text = MainText(Index, 64)
        Mainform.Label4.Text = MainText(Index, 65)
        Mainform.Label3.Text = MainText(Index, 66)
        Mainform.Btn_AddGuides.Text = MainText(Index, 67)
        Mainform.Btn_LoadCellToZero.Text = MainText(Index, 68)
        Mainform.btn_EndBatch.Text = MainText(Index, 69)
        Mainform.Mainform_Vietnamese.Text = MainText(Index, 72)
        Mainform.Label40.Text = MainText(Index, 73)
        Mainform.lbl_B11CostTime.Text = MainText(Index, 74)
        Mainform.lbl_B12CostTime.Text = MainText(Index, 75)
        Mainform.Label79.Text = MainText(Index, 76)
        Mainform.Label80.Text = MainText(Index, 77)
        Mainform.Label83.Text = MainText(Index, 80)
        '生產紀錄
        'Mainform.Label1.Text = MainText(Index, 70)
        'Mainform.Label130.Text = MainText(Index, 71)
        'Mainform.Label151.Text = MainText(Index, 72)
        'Mainform.Label131.Text = MainText(Index, 73)
        'Mainform.Label132.Text = MainText(Index, 74)
        'Mainform.Label143.Text = MainText(Index, 75)
        'Mainform.Label32.Text = MainText(Index, 76)
        'Mainform.Label29.Text = MainText(Index, 77)
        'Mainform.Label145.Text = MainText(Index, 78)
        '目前參數

        '滾輪掀膜次數

        'LoadCell

        '電控比例閥



   
        ''MainForm1.GroupBox11.Text = MainText(Index, 46)
        ''MainForm1.Label47.Text = MainText(Index, 47)
        ''MainForm1.Label48.Text = MainText(Index, 48)
        '
        'CMP_Form.GroupBox1.Text = CMPText(Index, 1)
        'CMP_Form.GroupBox2.Text = CMPText(Index, 2)
        'CMP_Form.Button62.Text = CMPText(Index, 3)
        'CMP_Form.Button63.Text = CMPText(Index, 4)
        'CMP_Form.Button137.Text = CMPText(Index, 5)
        'CMP_Form.GB_SelectType.Text = CMPText(Index, 6)
        'CMP_Form.TabControl1.TabPages.Item(0).Text = CMPText(Index, 7)
        'CMP_Form.Button138.Text = CMPText(Index, 8)
        'CMP_Form.Button139.Text = CMPText(Index, 9)
        '
        'Teach260Form.GroupBox8.Text = VisionText(Index, 1)
        'Teach260Form.Label18.Text = VisionText(Index, 2)
        'Teach260Form.Label3.Text = VisionText(Index, 3)
        'Teach260Form.cb_ReciptRW.Items.Clear()
        'Teach260Form.cb_ReciptRW.Items.Add(VisionText(Index, 4))
        'Teach260Form.cb_ReciptRW.Items.Add(VisionText(Index, 5))
        'Teach260Form.Label4.Text = VisionText(Index, 6)
        'Teach260Form.cb_ImgType.Items.Clear()
        'Teach260Form.cb_ImgType.Items.Add(VisionText(Index, 7))
        'Teach260Form.cb_ImgType.Items.Add(VisionText(Index, 8))
        'Teach260Form.Label13.Text = VisionText(Index, 9)
        'Teach260Form.cb_DetectMode.Items.Clear()
        'Teach260Form.cb_DetectMode.Items.Add(VisionText(Index, 10))
        'Teach260Form.cb_DetectMode.Items.Add(VisionText(Index, 11))
        'Teach260Form.Label14.Text = VisionText(Index, 12)
        'Teach260Form.chkTeachRef.Text = VisionText(Index, 13)
        'Teach260Form.chkTeachChip.Text = VisionText(Index, 14)
        'Teach260Form.Label17.Text = VisionText(Index, 15)
        'Teach260Form.Label16.Text = VisionText(Index, 16)
        'Teach260Form.Label15.Text = VisionText(Index, 17)
        'Teach260Form.btnRun.Text = VisionText(Index, 18)
        'Teach260Form.btn_ShowRlts.Text = VisionText(Index, 19)
        'Teach260Form.btnExit.Text = VisionText(Index, 20)
        'Teach260Form.GroupBox2.Text = VisionText(Index, 21)
        'Teach260Form.radRecDisp.Text = VisionText(Index, 22)
        'Teach260Form.radF_ToolDisp.Text = VisionText(Index, 23)
        'Teach260Form.GroupBox4.Text = VisionText(Index, 24)
        'Teach260Form.chkInnerEnable.Text = VisionText(Index, 27)
        'Teach260Form.chkTeachInner.Text = VisionText(Index, 28)
        'Teach260Form.Label19.Text = VisionText(Index, 29)
        'Teach260Form.Label20.Text = VisionText(Index, 30)
        'Teach260Form.TabControl1.TabPages.Item(0).Text = VisionText(Index, 31)
        'Teach260Form.TabControl1.TabPages.Item(1).Text = VisionText(Index, 32)
        'Teach260Form.Label21.Text = VisionText(Index, 33)
        'Teach260Form.Label22.Text = VisionText(Index, 34)
        '
        UserForm.GroupBox1.Text = UserText(Index, 1)
        UserForm.GroupBox4.Text = UserText(Index, 2)
        UserForm.Label1.Text = UserText(Index, 3)
        UserForm.Label2.Text = UserText(Index, 4)
        UserForm.Label3.Text = UserText(Index, 5)
        UserForm.Label4.Text = UserText(Index, 6)
        UserForm.btnOK.Text = UserText(Index, 7)
        UserForm.btnExit.Text = UserText(Index, 8)
        UserForm.GroupBox2.Text = UserText(Index, 9)
        UserForm.Label5.Text = UserText(Index, 10)
        UserForm.btnModify.Text = UserText(Index, 11)
        UserForm.GroupBox3.Text = UserText(Index, 12)
        UserForm.btnAdd.Text = UserText(Index, 13)
        UserForm.btnSave.Text = UserText(Index, 14)
        UserForm.btnDelete.Text = UserText(Index, 15)

        RecipeSetting.Text = RecipeSettingText(Index, 1)
        RecipeSetting.GroupBox2.Text = RecipeSettingText(Index, 2)
        RecipeSetting.GroupBox1.Text = RecipeSettingText(Index, 3)
        RecipeSetting.Label1.Text = RecipeSettingText(Index, 4)
        RecipeSetting.Label2.Text = RecipeSettingText(Index, 5)
        RecipeSetting.Label3.Text = RecipeSettingText(Index, 6)
        RecipeSetting.Label4.Text = RecipeSettingText(Index, 7)
        RecipeSetting.Label5.Text = RecipeSettingText(Index, 8)
        RecipeSetting.Label21.Text = RecipeSettingText(Index, 9)
        RecipeSetting.Label6.Text = RecipeSettingText(Index, 10)
        RecipeSetting.Label7.Text = RecipeSettingText(Index, 11)
        RecipeSetting.Label22.Text = RecipeSettingText(Index, 12)
        RecipeSetting.Label23.Text = RecipeSettingText(Index, 13)
        RecipeSetting.Label27.Text = RecipeSettingText(Index, 23)
        RecipeSetting.Chb_A1ClapBoard.Text = RecipeSettingText(Index, 14)
        RecipeSetting.Chb_A1NoClapBoard.Text = RecipeSettingText(Index, 15)
        RecipeSetting.ChB_Lift_Mylar.Text = RecipeSettingText(Index, 16)
        RecipeSetting.ChB_NoLift_Mylar.Text = RecipeSettingText(Index, 17)
        RecipeSetting.Btn_OK.Text = RecipeSettingText(Index, 18)
        RecipeSetting.Btn_Exit.Text = RecipeSettingText(Index, 19)
        RecipeSetting.btn_Add.Text = RecipeSettingText(Index, 20)
        RecipeSetting.btn_Save.Text = RecipeSettingText(Index, 21)
        RecipeSetting.btn_Delete.Text = RecipeSettingText(Index, 22)
        '2026/01/30 Elliott
        RecipeSetting.TextBox1.Text = RecipeSettingText(Index, 24)
        RecipeSetting.Button2.Text = "<-" & vbCrLf & RecipeSettingText(Index, 25)
        RecipeSetting.Label24.Text = RecipeSettingText(Index, 26)
        RecipeSetting.Label25.Text = RecipeSettingText(Index, 27)
        '*******************
    End Sub
    Public Sub RecordActivation()       '2021/04/08 Rex
        ActivationRec.EndTimeSpan = ActivationRec.EndTime - ActivationRec.BegTime

        '2021/04/20 Rex
        ActivationRec.Ratio = ((ActivationRec.EndTimeSpan.TotalMilliseconds + (ActivationRec.PrevWorkTime * 60 * 1000) - ActivationRec.IdleTime _
                               - ActivationRec.AlarmCoatTime - ActivationRec.AlarmPCTime) _
                               / ((ScheduleShiftTime(ActivationRec.PrevSchedule, 1) - ScheduleShiftTime(ActivationRec.PrevSchedule, 0)).TotalMilliseconds _
                               - Val(ScheduleShiftStr(ActivationRec.PrevSchedule, 2)) * 60 * 1000)) * 100    '2021/04/27 Rex
        '2021/05/19 Rex
        ActivationRec.PrevWorkTime += ActivationRec.EndTimeSpan.TotalMinutes
        If ActivationRec.PrevWorkTime > 960 Then ActivationRec.PrevWorkTime = 0

        ActivationLog_WriteToFile(ActivationRec)
    End Sub
    Public Sub LoadScheduleShift()      '2021/04/20 Rex
        Dim i As Integer
        For i = 0 To ScheduleCode.Total - 1         '2021/04/22 Rex
            Dim s1 As ScheduleCode = i              '2021/04/22 Rex
            '載入各班次所屬時間段
            ScheduleShiftStr(i, 0) = ReadINI("ActivationTime", s1.ToString + "Beg", TempString, Filename)
            ScheduleShiftStr(i, 1) = ReadINI("ActivationTime", s1.ToString + "End", TempString, Filename)
            ScheduleShiftStr(i, 2) = ReadINI("ActivationTime", s1.ToString + "Rest", TempString, Filename)  '2021/04/27 Rex

            ScheduleShiftTime(i, 0) = Convert.ToDateTime(ScheduleShiftStr(i, 0))
            ScheduleShiftTime(i, 1) = Convert.ToDateTime(ScheduleShiftStr(i, 1))
            If i > 0 Then                           '2021/04/28 Rex
                CheckDate(ScheduleShiftTime(i, 0))  '班別的起始時間換日判斷
                CheckDate(ScheduleShiftTime(i, 1))  '班別的終止時間換日判斷
            End If
        Next
        ActivationRec.PrevSchedule = ReadINI("ActivationTime", "Schedule", TempString, Filename)            '載入前次紀錄班次
        ActivationRec.PrevWorkTime = ReadINI("ActivationTime", "PrevWorkTime", TempString, Filename)        '載入前次待機時間紀錄
        ActivationRec.PrevIdleTime = ReadINI("ActivationTime", "IdleTime", TempString, Filename)            '載入前次待機時間紀錄
        ActivationRec.PrevAlarmPCTime = ReadINI("ActivationTime", "AlarmPCTime", TempString, Filename)      '載入前次PC異常累積時間紀錄
        Record.AlarmCount = ReadINI("ActivationTime", "AlarmCount", TempString, Filename)      '載入前次作業異常次數
        PDData.FinishedAmount = ReadINI("ActivationTime", "FinishedAmount", TempString, Filename)      '載入完成數量
        PDData.B2FinishedAmount = ReadINI("ActivationTime", "B2FinishedAmount", TempString, Filename)      '載入完成數量
        PDData.B3FinishedAmount = ReadINI("ActivationTime", "B3FinishedAmount", TempString, Filename)      '載入完成數量

        'ActivationRec.PrevAlarmCoatTime = ReadINI("ActivationTime", "AlarmCoatTime", TempString, Filename)  '載入前次送模機異常累積時間紀錄
        '2021/05/05 Rex
        'Record.WorkModCount(0) = ReadINI("ActivationTime", "Yield", TempString, Filename)            '載入前次產量紀錄
        '********************************************************************************************************************************************
        '2021/04/29-1 Rex
        ActivationRec.LastTime = Convert.ToDateTime(ReadINI("ActivationTime", "LastTime", TempString, Filename))             '載入關機前時間紀錄     '2021/05/03-2 Rex

        '判斷現在時間所屬班次
        If [DateTime].Compare(Now, ScheduleShiftTime(ScheduleCode.DayShift, 0)) >= 0 And [DateTime].Compare(Now, ScheduleShiftTime(ScheduleCode.DayShift, 1)) < 0 Then
            ActivationRec.NowSchedule = 0
            'ElseIf [DateTime].Compare(Now, ScheduleShiftTime(ScheduleCode.AfternoonShift, 0)) >= 0 And [DateTime].Compare(Now, ScheduleShiftTime(ScheduleCode.AfternoonShift, 1)) < 0 Then
            '    ActivationRec.NowSchedule = 1
        ElseIf [DateTime].Compare(Now, ScheduleShiftTime(ScheduleCode.NightShift, 0)) >= 0 And [DateTime].Compare(Now, ScheduleShiftTime(ScheduleCode.NightShift, 1)) < 0 Then              '2021/10/07 Rex
            ActivationRec.NowSchedule = 1
        End If

        '若目前時間所屬班次與記錄不同，或非中班且已換日，表示已換班，則各項累積時間應歸零
        If ActivationRec.NowSchedule <> ActivationRec.PrevSchedule Or _
            (ActivationRec.NowSchedule <> 1 And [DateTime].Compare(Now.ToShortDateString, ActivationRec.LastTime.ToShortDateString) > 0) Then

            IniActivationRec()
        End If
        ActivationRec.BegTime = Now
        '********************************************************************************************************************************************
    End Sub
    ''' <summary>
    ''' 檢查班次時間是否換日。
    ''' </summary>
    ''' <param name="ScheduleTime">班次時間</param>
    ''' <remarks></remarks>
    Public Sub CheckDate(ByRef ScheduleTime As Date)    '2021/04/28 Rex
        Dim ChkDay As Date
        If [DateTime].Compare(ScheduleTime, ScheduleShiftTime(ScheduleCode.DayShift, 1)) < 0 Then
            ChkDay = ScheduleTime.AddDays(1)
            ScheduleTime = ChkDay
        End If
    End Sub

    Public Sub IniActivationRec()                   '2021/04/29-2 Rex
        ActivationRec.PrevSchedule = ActivationRec.NowSchedule
        ActivationRec.PrevWorkTime = 0
        ActivationRec.IdleTime = 0
        ActivationRec.AlarmPCTime = 0
        ActivationRec.AlarmCoatTime = 0
        Record.AlarmCount = 0                              '2022/10/27 Elliott
        'Record.WorkModCount(0) = 0                  '2021/05/05 Rex
        'PDData.FinishedAmount = 0
        '2021/04/22 Rex
        ActivationRec.PrevIdleTime = 0
        ActivationRec.PrevAlarmCoatTime = 0
        ActivationRec.PrevAlarmPCTime = 0

        If Idle_Watch.IsRunning = True Then         '2021/04/26 Rex
            Idle_Watch.Restart()
        Else
            Idle_Watch.Reset()
        End If

        If AlarmCoat_Watch.IsRunning = True Then    '2021/04/26 Rex
            AlarmCoat_Watch.Restart()
        Else
            AlarmCoat_Watch.Reset()
        End If

        If AlarmPC_Watch.IsRunning = True Then      '2021/04/26 Rex
            AlarmPC_Watch.Restart()
        Else
            AlarmPC_Watch.Reset()
        End If

        ActivationRec.BegTime = Now
    End Sub
End Module
