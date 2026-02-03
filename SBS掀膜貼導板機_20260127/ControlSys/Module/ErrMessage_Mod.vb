Module ErrMessage_Mod

    Public Class Message
        '2018/03/26 Rex
        Public ErrorMessage(5, 2000) As String
        Public SolveMessage(5, 2000) As String

    End Class

    Public MVis = New Message   '2018/01/23
    Public MainRun1 = New Message '2022/04/21
   
    Public MA1 = New Message
    Public MA2 = New Message
    Public MB11 = New Message
    Public MB12 = New Message
    Public MB2 = New Message
    Public MB3 = New Message
    Public MC1 = New Message
    Public MC2 = New Message
    Public MD1 = New Message
    Public MD2 = New Message
    Public ME1 = New Message
    Public ME2 = New Message
    Public MF1 = New Message
    Public MF2 = New Message
    Public MG1 = New Message
    Public MG2 = New Message
    Public MB4 = New Message
    Public MB5 = New Message
    Public MTapeTest = New Message

    Public Sub MessageIniLoad()

        Try '2014/6/6
            LoadIniFile(MainRun1, "Main")
            LoadIniFile(MA1, "A1")
            LoadIniFile(MA2, "A2")
            LoadIniFile(MB11, "B11")
            LoadIniFile(MB12, "B12")
            LoadIniFile(MB2, "B2")
            LoadIniFile(MB3, "B3")
            LoadIniFile(MC1, "C1")
            LoadIniFile(MC2, "C2")
            LoadIniFile(MD1, "D1")
            LoadIniFile(MD2, "D2")
            LoadIniFile(ME1, "E1")
            LoadIniFile(ME2, "E2")
            LoadIniFile(MF1, "F1")
            LoadIniFile(MF2, "F2")
            LoadIniFile(MG1, "G1")
            LoadIniFile(MG2, "G2")
            LoadIniFile(MB4, "B4")
            LoadIniFile(MB5, "B5")
            'LoadIniFile(MVis, "VisErMsg")  '2018/01/23 Rex

        Catch ex As Exception
            Throw ex
        End Try

    End Sub

    Public Sub LoadIniFile(ByVal Zone As Message, ByVal ZoneName As String)
        Dim IniPath(1) As String
        Dim i, j As Integer

        IniPath(0) = AppPath & "\Language\Ch.ini"
        IniPath(1) = AppPath & "\Language\Eng.ini"

        Dim bufString1 As String = ""
        Dim bufString2 As String = ""

        For j = 0 To 1
            For i = -100 To 1000
                bufString1 = ReadINI(ZoneName & "_Err", i, "N/A", IniPath(j))
                bufString2 = ReadINI(ZoneName & "_Solution", i, "N/A", IniPath(j))
                If i < 0 Then
                    Zone.ErrorMessage(1 + (j * 2), Math.Abs(i)) = bufString1
                    Zone.SolveMessage(1 + (j * 2), Math.Abs(i)) = bufString2
                Else
                    Zone.ErrorMessage(0 + (j * 2), i) = bufString1
                    Zone.SolveMessage(0 + (j * 2), i) = bufString2
                End If

            Next
        Next

    End Sub

    Public Sub ShowMessage(ByVal ZoneName As String, ByVal Zone As Message, ByVal Code As Integer)

        Try
            Dim ZoneText As String = ""
            Select Case ZoneName
                Case "A1"
                    ZoneText = "產品入料區"
                Case "A2"
                    ZoneText = "取隔板站"
                Case "B2"
                    ZoneText = "產品作業區"
                Case "B3"
                    ZoneText = "產品作業區"
                Case "B4"
                    ZoneText = "成品出料匣"
                Case "B5"
                    ZoneText = "成品出料匣"
                Case "B11"
                    ZoneText = "線性馬達"
                Case "B12"
                    ZoneText = "線性馬達"
                Case "C1"
                    ZoneText = "導板入料匣"
                Case "C2"
                    ZoneText = "導板入料匣"
                Case "D1"
                    ZoneText = "取導板汽缸"
                Case "D2"
                    ZoneText = "取導板汽缸"
                Case "E1"
                    ZoneText = "導板作業區"
                Case "E2"
                    ZoneText = "導板作業區"
                Case "F1"
                    ZoneText = "導板作業區"
                Case "F2"
                    ZoneText = "導板作業區"
                Case "G1"
                    ZoneText = "隔板入料匣"
                Case "G2"
                    ZoneText = "隔板入料匣"
                Case "MainRun"
                    ZoneText = "主站"
            End Select

            'RB_.LblStation.Text = ZoneName & " (" & Code & ") " & ZoneText  'Rex
            Mainform.LblStation.Text = ZoneName & ZoneText & " (" & Code & ") " '2022/06/28 Elliott
            Mainform.LblStation3.Text = ZoneName & ZoneText & " (" & Code & ") " '2024/04/24 Elliott

            If Code < 0 Then
                Mainform.LblMessage.Text = Zone.ErrorMessage(1 + (LangIndex * 2), Math.Abs(Code)) & vbCrLf & Now
                Mainform.LblMessage3.Text = Zone.ErrorMessage(1 + (LangIndex * 2), Math.Abs(Code)) & "  " & Now   '2024/04/24 Elliott
                Mainform.LblSlove.Text = Zone.SolveMessage(1 + (LangIndex * 2), Math.Abs(Code)) & vbCrLf & Now
                '2026/01/28 Elliott
                Log.Message = Zone.ErrorMessage(1 + (0 * 2), Math.Abs(Code))
                '2026/01/28 Elliott Mark
                'Log.Message = Zone.ErrorMessage(1 + (LangIndex * 2), Math.Abs(Code))
            Else
                Mainform.LblSlove.Text = Zone.SolveMessage(0 + (LangIndex * 2), Code) & vbCrLf & Now
                Mainform.LblMessage.Text = Zone.ErrorMessage(0 + (LangIndex * 2), Code) & vbCrLf & Now  '2024/04/24 Elliott
                Mainform.LblMessage3.Text = Zone.ErrorMessage(0 + (LangIndex * 2), Code) & "  " & Now
                '2026/01/28 Elliott
                Log.Message = Zone.ErrorMessage(0 + (0 * 2), Math.Abs(Code))
                '2026/01/28 Elliott Mark
                'Log.Message = Zone.ErrorMessage(0 + (LangIndex * 2), Code)
            End If
            '2026/01/30 Elliott
            Select Case UserPermission
                Case 0, 3
                    Log.OperatorID = "OP"
                Case 1
                    Log.OperatorID = "鉅侖"
                Case 2
                    Log.OperatorID = "設備工程師"
                Case 4
                    Log.OperatorID = "參數設定"
            End Select
            Log.Barcode = PDData.RecipeID
            '//////////////////////
            Log.Zone = ZoneName
            Log.Code = Code
            Log.BTime = Now
            ErrMsgLog_WriteToFile(AppPath & "\Log\" & Now.Year & "\" & IIf(Now.Month.ToString.Length = 2, Now.Month, "0" & Now.Month) & "\" & Log.DataFileName)

            Try
                Mainform.PictureBox4.Image = Image.FromFile(AppPath & ErrFolderS2 & ZoneName & "\" & "Error_" & ZoneName & "(" & Code & ")" & ".JPG")
                Mainform.PictureBox4.SizeMode = PictureBoxSizeMode.StretchImage
            Catch ex As Exception
                Mainform.PictureBox4.Image = Image.FromFile(AppPath & ErrFolderS2 & "Logo.JPG")
            End Try

            Try
                Mainform.PictureBox2.Image = Image.FromFile(AppPath & ErrFolderS2 & ZoneName & "\" & "Slove_" & ZoneName & "(" & Code & ")" & ".JPG")
                Mainform.PictureBox2.SizeMode = PictureBoxSizeMode.StretchImage
            Catch ex As Exception
                Mainform.PictureBox2.Image = Image.FromFile(AppPath & ErrFolderS2 & "Logo.JPG")
            End Try

            

           

        Catch ex As Exception
            Exit Sub
        End Try

    End Sub


#Region "Record Result To File"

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

    'Error Message(將結果寫入檔案)
    Public Sub ErrMsgLog_WriteToFile(ByVal DataSaveToFileName As String)
        Dim sB As New System.Text.StringBuilder
        Const Comma As String = ","
        Const lineEnd As String = vbCrLf

        Try
            If ErrLogSavePath = "" Then
                If Not CheckFileExist(AppPath & "\Log\" & Now.Year & "\" & IIf(Now.Month.ToString.Length = 2, Now.Month, "0" & Now.Month) & "\" & Log.DataFileName) Then
                    ErrMsgLogTitle_WriteToFile(AppPath & "\Log\" & Now.Year & "\" & IIf(Now.Month.ToString.Length = 2, Now.Month, "0" & Now.Month) & "\" & Log.DataFileName)
                End If
            Else
                If Not CheckErrLogFileExist(ErrLogSavePath & "\Log\" & Now.Year & "\" & IIf(Now.Month.ToString.Length = 2, Now.Month, "0" & Now.Month) & "\" & Log.DataFileName) Then
                    ErrMsgLogTitle_WriteToFile(ErrLogSavePath & "\Log\" & Now.Year & "\" & IIf(Now.Month.ToString.Length = 2, Now.Month, "0" & Now.Month) & "\" & Log.DataFileName)
                End If
            End If

            With sB
                '.Append(Alarm_UserID)   'OPID
                .Append(OPID)   'OPID
                .Append(Comma)
                .Append(Log.Barcode)
                .Append(Comma)
                .Append(Log.Zone)
                .Append(Comma)
                .Append(Log.Code)
                .Append(Comma)
                .Append(Log.Message)
                .Append(Comma)
                .Append(Log.BTime.Date.ToString("yyyy/M/dd"))
                .Append(Comma)
                .Append(Format(Log.BTime, "HH:mm:ss")) '("T", System.Globalization.DateTimeFormatInfo.InvariantInfo))
                '.Append(Comma)
                '.Append(Log.ETime.ToString("T", System.Globalization.DateTimeFormatInfo.InvariantInfo))
                '.Append(Comma)
                '.Append(GetShowTimeInterval(Log.DTime))
                '.Append(Comma)
                ' .Append(IIf(SystemFile.SystemFunction.C2 = False, "綜合模式", "貼膜模式")) '2014/2/6
                .Append(lineEnd)

            End With
            TextData_WriteToTextFile(DataSaveToFileName, sB.ToString, True)
        Catch ex As Exception
            Throw ex
        End Try

    End Sub

    'Step Log Message
    Public Sub StepLogTitle_WriteToFile(ByVal DataSaveToFileName As String)
        Dim sB As New System.Text.StringBuilder
        Const Comma As String = ","
        Const lineEnd As String = vbCrLf

        Try
            With sB
                .Append("Station")
                .Append(Comma)
                .Append("Step Log")
                .Append(Comma)
                .Append("Time")
                .Append(lineEnd)
            End With

            TextData_WriteToTextFile(DataSaveToFileName, sB.ToString)
        Catch ex As Exception
            Throw ex
        End Try

    End Sub
    Public Sub UserLogTitle_WriteToFile(ByVal DataSaveToFileName As String) '2022/05/13 Elliott
        Dim sB As New System.Text.StringBuilder
        Const Comma As String = ","
        Const lineEnd As String = vbCrLf

        Try
            With sB
                .Append("使用者:工號")
                .Append(Comma)
                .Append("操作紀錄")
                .Append(Comma)
                .Append("時間")
                .Append(lineEnd)
            End With

            TextData_WriteToTextFile(DataSaveToFileName, sB.ToString)
        Catch ex As Exception
            Throw ex
        End Try

    End Sub

    'Step Log Message(將結果寫入檔案)
    Public Sub StepLog_WriteToFile(ByVal DataSaveToFileName As String, ByVal Data As String())
        Dim sB As New System.Text.StringBuilder
        Const Comma As String = ","
        Const lineEnd As String = vbCrLf

        Try
            If StepLogSavePath = "" Then
                If Not CheckFileExist(AppPath & "\Record\" & Now.Year & "\" & IIf(Now.Month.ToString.Length = 2, Now.Month, "0" & Now.Month) & "\" & StepLogFileName) Then
                    StepLogTitle_WriteToFile(AppPath & "\Record\" & Now.Year & "\" & IIf(Now.Month.ToString.Length = 2, Now.Month, "0" & Now.Month) & "\" & StepLogFileName)
                End If
            Else
                If Not CheckStepLogFileExist(StepLogSavePath & "\Record\" & Now.Year & "\" & IIf(Now.Month.ToString.Length = 2, Now.Month, "0" & Now.Month) & "\" & StepLogFileName) Then
                    StepLogTitle_WriteToFile(StepLogSavePath & "\Record\" & Now.Year & "\" & IIf(Now.Month.ToString.Length = 2, Now.Month, "0" & Now.Month) & "\" & StepLogFileName)
                End If
            End If

            With sB
                .Append(Data(0))
                .Append(Comma)
                .Append(Data(1))
                .Append(Comma)
                .Append(Data(2))
                .Append(lineEnd)

            End With
            TextData_WriteToTextFile(DataSaveToFileName, sB.ToString, True)
        Catch ex As Exception
            Throw ex
        End Try

    End Sub
    'User Log Message(將結果寫入檔案)
    Public Sub UserLog_WriteToFile(ByVal DataSaveToFileName As String, ByVal Data As String())
        Dim sB As New System.Text.StringBuilder
        Const Comma As String = ","
        Const lineEnd As String = vbCrLf

        Try
            If UserLogSavePath = "" Then
                If Not CheckFileExist(AppPath & "\UserLog\" & Now.Year & "\" & IIf(Now.Month.ToString.Length = 2, Now.Month, "0" & Now.Month) & "\" & UserLogFileName) Then
                    UserLogTitle_WriteToFile(AppPath & "\UserLog\" & Now.Year & "\" & IIf(Now.Month.ToString.Length = 2, Now.Month, "0" & Now.Month) & "\" & UserLogFileName)
                End If
            Else
                If Not CheckUserLogFileExist(UserLogSavePath & "\UserLog\" & Now.Year & "\" & IIf(Now.Month.ToString.Length = 2, Now.Month, "0" & Now.Month) & "\" & UserLogFileName) Then
                    UserLogTitle_WriteToFile(UserLogSavePath & "\UserLog\" & Now.Year & "\" & IIf(Now.Month.ToString.Length = 2, Now.Month, "0" & Now.Month) & "\" & UserLogFileName)
                End If
            End If

            With sB
                .Append(Data(0))
                .Append(Comma)
                .Append(Data(1))
                .Append(Comma)
                .Append(Data(2))
                .Append(lineEnd)

            End With
            TextData_WriteToTextFile(DataSaveToFileName, sB.ToString, True)
        Catch ex As Exception
            Throw ex
        End Try

    End Sub

    'Barcode
    Public Sub BarcodeTitle_WriteToFile(ByVal DataSaveToFileName As String)
        Dim sB As New System.Text.StringBuilder
        Const Comma As String = ","
        Const lineEnd As String = vbCrLf

        Try
            With sB
                .Append("No.")
                .Append(Comma)
                .Append("Barcode")
                .Append(Comma)
                .Append("Time")
                .Append(lineEnd)
            End With

            TextData_WriteToTextFile(DataSaveToFileName, sB.ToString)
        Catch ex As Exception
            Throw ex
        End Try

    End Sub

    'UPH
    Public Sub RecordUphTitle_WriteToFile(ByVal DataSaveToFileName As String) '2014/3/14
        Dim sB As New System.Text.StringBuilder
        Const Comma As String = ","
        Const lineEnd As String = vbCrLf

        Try
            With sB
                .Append("Date")
                .Append(Comma)
                .Append("Time")
                .Append(Comma)
                .Append("UPH")
                .Append(Comma)
                .Append("Mode")
                .Append(lineEnd)
            End With

            TextData_WriteToTextFile(DataSaveToFileName, sB.ToString)
        Catch ex As Exception
            Throw ex
        End Try

    End Sub

    'UPH(將結果寫入檔案)
    Public Sub RecordUph_WriteToFile(ByVal DataSaveToFileName As String) '2014/3/14
        Dim sB As New System.Text.StringBuilder
        Const Comma As String = ","
        Const lineEnd As String = vbCrLf

        Try
            If Not CheckFileExist("UPH\" & Now.Year & "\" & IIf(Now.Month.ToString.Length = 2, Now.Month, "0" & Now.Month) & "\" & RecordUphFileName) Then
                RecordUphTitle_WriteToFile("UPH\" & Now.Year & "\" & IIf(Now.Month.ToString.Length = 2, Now.Month, "0" & Now.Month) & "\" & RecordUphFileName)
            End If

            With sB
                .Append(Now.ToString("yyyy/M/dd"))
                .Append(Comma)
                .Append(Now.ToString("T", System.Globalization.DateTimeFormatInfo.InvariantInfo))
                .Append(Comma)
                .Append(Record.UPH)
                '.Append(Comma)
                '.Append(IIf(SystemFile.SystemFunction.C2 = False, "綜合模式", "貼膜模式"))
                .Append(lineEnd)

            End With
            TextData_WriteToTextFile(DataSaveToFileName, sB.ToString, True)
        Catch ex As Exception
            Throw ex
        End Try

    End Sub

    ''CycleTime
    'Public Sub CycleTimeTitle_WriteToFile(ByVal DataSaveToFileName As String) '2014/4/16
    '    Dim sB As New System.Text.StringBuilder
    '    Const Comma As String = ","
    '    Const lineEnd As String = vbCrLf

    '    Try
    '        With sB
    '            .Append("MainRun Cycle Time")
    '            .Append(Comma)
    '            .Append("Main_Step")
    '            .Append(Comma)
    '            .Append("A1_Step")
    '            .Append(Comma)
    '            .Append("A2_Step")
    '            .Append(Comma)
    '            .Append("A3_Step")
    '            .Append(Comma)
    '            .Append("A4_Step")
    '            .Append(Comma)
    '            .Append("A5_Step")
    '            .Append(Comma)
    '            .Append("B1_Step")
    '            .Append(Comma)
    '            .Append("B2_Step")
    '            .Append(Comma)
    '            .Append("B3_Step")
    '            .Append(Comma)
    '            .Append("C1_Step")
    '            .Append(Comma)
    '            .Append("C2_Step")
    '            .Append(Comma)
    '            .Append("C3_Step")
    '            .Append(Comma)
    '            .Append("C4_Step")
    '            .Append(Comma)
    '            .Append("C5_Step")
    '            .Append(Comma)
    '            .Append("D1_Step")
    '            .Append(Comma)
    '            .Append("D2_Step")
    '            .Append(Comma)
    '            .Append("E1_Step")
    '            .Append(Comma)
    '            .Append("E2_Step")
    '            .Append(Comma)
    '            .Append("E3_Step")
    '            .Append(lineEnd)
    '        End With

    '        TextData_WriteToTextFile(DataSaveToFileName, sB.ToString)
    '    Catch ex As Exception
    '        Throw ex
    '    End Try

    'End Sub

    ''CycleTime(將結果寫入檔案)
    'Public Sub CycleTime_WriteToFile(ByVal DataSaveToFileName As String) '2014/4/16
    '    Dim sB As New System.Text.StringBuilder
    '    Const Comma As String = ","
    '    Const lineEnd As String = vbCrLf

    '    Try
    '        If Not CheckFileExist("CycleTime\" & CycleTimeFileName) Then
    '            cycletimeTitle_WriteToFile("CycleTime\" & CycleTimeFileName)
    '        End If

    '        With sB
    '            .Append(GTime.Milliseconds)
    '            .Append(Comma)
    '            .Append(MainRun.Run_Step)
    '            .Append(Comma)
    '            .Append(A1.Run_Step)
    '            .Append(Comma)
    '            .Append(A2.Run_Step)
    '            .Append(Comma)
    '            .Append(A3.Run_Step)
    '            .Append(Comma)
    '            .Append(A4.Run_Step)
    '            .Append(Comma)

    '            .Append(B1.Run_Step)
    '            .Append(Comma)
    '            .Append(B2.Run_Step)
    '            .Append(Comma)

    '            .Append(C1.Run_Step)
    '            .Append(lineEnd)


    '        End With
    '        TextData_WriteToTextFile(DataSaveToFileName, sB.ToString, True)
    '    Catch ex As Exception
    '        Throw ex
    '    End Try

    'End Sub

    'MachineTime
    Public Sub MachineTimeTitle_WriteToFile(ByVal DataSaveToFileName As String) '2014/7/18
        Dim sB As New System.Text.StringBuilder
        Const Comma As String = ","
        Const lineEnd As String = vbCrLf

        Try
            With sB
                .Append("Up Time")
                .Append(Comma)
                .Append("Down Time")
                .Append(Comma)
                .Append("Run Time")
                .Append(Comma)
                .Append("Alarm Time")
                .Append(Comma)
                .Append("Idle Time")
                .Append(lineEnd)
            End With

            TextData_WriteToTextFile(DataSaveToFileName, sB.ToString)
        Catch ex As Exception
            Throw ex
        End Try

    End Sub

#End Region

    '2016/08/06 秒數轉換為時分秒function
    Private Function SEC_To_hms(ByVal ToChange As String) As String
        Dim h As Integer = Int(ToChange / 3600)
        Dim m As Integer = Int(((ToChange / 3600) - h) * 60)
        Dim s As Integer = Int(((((ToChange / 3600) - h) * 60) - m) * 60)
        Dim hmsMode As String = h & ":" & m & ":" & s
        Return hmsMode
    End Function
    
    Public Sub OpLogData(ByVal Variable As String, ByVal PreVal As String, ByVal NewVal As String)
        Dim DataStr(5) As String

        DataStr(0) = Now.Date
        DataStr(1) = Format(Now, "HH:mm:ss")
        DataStr(2) = OPID
        DataStr(3) = Variable
        DataStr(4) = PreVal
        DataStr(5) = NewVal

        WriteOpLogFileByWeek(DataStr)

    End Sub
    ''' <summary>
    ''' Operator Modify Log (變數名稱文字, 修改前變數, 修改後變數, 變數)
    ''' </summary>
    ''' <param name="Variable">變數名稱文字</param>
    ''' <param name="PreVal">修改前變數值(String)</param>
    ''' <param name="NewVal">修改後變數值(String)</param>
    ''' <param name="ParamStr">變數</param>
    ''' <remarks></remarks>
    Public Sub OpLogData(ByVal Variable As String, ByRef PreVal As String, ByRef NewVal As String, ByVal ParamStr As String)
        Dim DataStr(5) As String

        NewVal = ParamStr

        DataStr(0) = Now.Date
        DataStr(1) = Format(Now, "HH:mm:ss")
        DataStr(2) = OPID
        DataStr(3) = Variable
        DataStr(4) = PreVal
        DataStr(5) = NewVal

        WriteOpLogFileByWeek(DataStr)

        PreVal = NewVal
    End Sub
    
    
    Public Sub FixedLogTitle_WriteToFile(ByVal DataSaveToFileName As String)
        Dim sB As New System.Text.StringBuilder
        Const Comma As String = ","
        Const lineEnd As String = vbCrLf

        Try
            With sB
                .Append("Date")
                .Append(Comma)
                .Append("Time")
                .Append(Comma)
                .Append("Operator")
                .Append(Comma)
                .Append("Item")
                .Append(Comma)
                .Append("Prev Value")
                .Append(Comma)
                .Append("New Value")
                .Append(lineEnd)
            End With

            TextData_WriteToTextFile(DataSaveToFileName, sB.ToString)
        Catch ex As Exception
            Throw ex
        End Try

    End Sub

    'Step Log Message(將結果寫入檔案)
    Public Sub FixedLog_WriteToFile(ByVal DataSaveToFileName As String, ByVal Data As String())
        Dim sB As New System.Text.StringBuilder
        Const Comma As String = ","
        Const lineEnd As String = vbCrLf

        Try

            With sB
                .Append(Data(0))
                .Append(Comma)
                .Append(Data(1))
                .Append(Comma)
                .Append(Data(2))
                .Append(Comma)
                .Append(Data(3))
                .Append(Comma)
                .Append(Data(4))
                .Append(Comma)
                .Append(Data(5))
                .Append(lineEnd)

            End With
            TextData_WriteToTextFile(DataSaveToFileName, sB.ToString, True)
        Catch ex As Exception
            Throw ex
        End Try

    End Sub
    Public Sub WriteOpLogFileByWeek(ByVal LogData As String())
        Try
            '搜尋本月1日是星期幾, 然後建立一個檔案
            '找出本月每個星期一的日期, 然後分別建立檔案
            '若檔案存在則無須建立
            '
            '判斷本日日期位於哪兩個星期一日期之間, 將修改紀錄寫入日期較小的檔案
            Dim i, j As Integer
            Dim DayWeek(5) As Date
            Dim YearMonthStr As String

            DayWeek(0) = CDate("# " & Now.Month & "/1/" & Now.Year & " #")
            If DayWeek(0).DayOfWeek <> 0 Then
                DayWeek(1) = CDate("# " & Now.Month & "/1/" & Now.Year & " #")                                      '第一周: # 月/日/年 #
                DayWeek(2) = CDate("# " & Now.Month & "/" & (7 - DayWeek(1).DayOfWeek + 2) & "/" & Now.Year & " #") '第二周: # 月/日/年 #
            Else
                DayWeek(1) = CDate("# " & Now.Month & "/2/" & Now.Year & " #")                                      '第一周: # 月/日/年 #
                DayWeek(2) = CDate("# " & Now.Month & "/" & (8 - DayWeek(1).DayOfWeek + 2) & "/" & Now.Year & " #") '第二周: # 月/日/年 #
            End If

            j = 3
            Do While (DayWeek(j - 1).Day + 7) <= Date.DaysInMonth(Now.Year, Now.Month)    'Date.DaysInMonth(Now.Year, Now.Month) 取得當月天數
                DayWeek(j) = CDate("# " & Now.Month & "/" & DayWeek(j - 1).Day + 7 & "/" & Now.Year & " #")         '第N 周: # 月/日/年 #

                j += 1
            Loop
            '
            'CreateLogTitleFileByWeek
            For i = 1 To j - 1
                If DayWeek(i).Year = Now.Year Then
                    YearMonthStr = DayWeek(i).Year & "\" & IIf(DayWeek(i).Month.ToString.Length = 2, DayWeek(i).Month, "0" & DayWeek(i).Month)
                    FixedLogFileName = "FixedLog_" & DayWeek(i).Year _
                                       & IIf(DayWeek(i).Month.ToString.Length = 2, DayWeek(i).Month, "0" & DayWeek(i).Month) _
                                       & IIf(DayWeek(i).Day.ToString.Length = 2, DayWeek(i).Day, "0" & DayWeek(i).Day) & ".csv"
                    '若檔案不存在則須建立新檔
                    If Not CheckFileExist(AppPath & "\Record\" & YearMonthStr & "\" & FixedLogFileName) Then
                        FixedLogTitle_WriteToFile(AppPath & "\Record\" & YearMonthStr & "\" & FixedLogFileName)
                    End If
                    '若檔案存在則準備寫入該周紀錄檔
                    If CheckFileExist(AppPath & "\Record\" & YearMonthStr & "\" & FixedLogFileName) Then
                        If i < j - 1 Then
                            If Now.Date >= DayWeek(i) And Now.Date < DayWeek(i + 1) Then
                                '
                                FixedLog_WriteToFile(AppPath & "\Record\" & YearMonthStr & "\" & FixedLogFileName, LogData)
                            End If
                        Else
                            If Now.Date >= DayWeek(i) Then
                                '
                                FixedLog_WriteToFile(AppPath & "\Record\" & YearMonthStr & "\" & FixedLogFileName, LogData)
                            End If
                        End If
                    End If
                End If
            Next
            '
        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    ''' <summary>
    ''' Activation Record Log Title
    ''' </summary>
    ''' <param name="DataSaveToFileName">PU Record Log FileName</param>
    ''' <remarks></remarks>
    Public Sub ActivationLogTitle_WriteToFile(ByVal DataSaveToFileName As String)           '2021/04/08 Rex
        Dim sB As New System.Text.StringBuilder
        Const Comma As String = ","
        Const lineEnd As String = vbCrLf

        Try
            With sB
                .Append("系統開啟時間")            '系統開啟時間 Begin Time
                .Append(Comma)
                .Append("稼動率結算時間")          '稼動率結算時間 End Time
                .Append(Comma)
                .Append("累積作業總時間")              '累積作業總時間 PrevWorkTime       '2021/04/21 Rex
                .Append(Comma)
                .Append("累積待機時間")            '累積待機時間 Acc. Idle Time
                .Append(Comma)
                .Append("累積異常時間")           '累積異常時間 Acc. AlarmPC Time
                '.Append(Comma)
                '.Append("送模機累積異常時間")           '累積異常時間 Acc. AlarmCoat Time
                .Append(Comma)
                .Append("稼動率")                  '稼動率 Activation
                .Append(Comma)
                .Append("生產數量")                '生產數量    '2021/04/12 Rex
                .Append(Comma)
                .Append("異常次數")                '異常次數    '2022/10/27 Elliott
                .Append(lineEnd)
            End With

            TextData_WriteToTextFile(DataSaveToFileName, sB.ToString, False)    '2021/06/25-1 Rex
        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    ''' <summary>
    ''' Activation Record Log (將結果寫入檔案)
    ''' </summary>
    ''' <param name="TimeData">Time Record </param>
    ''' <remarks></remarks>
    Public Sub ActivationLog_WriteToFile(ByVal TimeData As TimeRecord)        '2021/04/07 Rex
        Dim sB As New System.Text.StringBuilder
        Const Comma As String = ","
        Const lineEnd As String = vbCrLf
        ActivationLogFileNameStr = "ActivationLog_" & Now.Year & IIf(Now.Month.ToString.Length = 2, Now.Month, "0" & Now.Month) & IIf(Now.Day.ToString.Length = 2, Now.Day, "0" & Now.Day) & ".csv"
        Dim Path As String = AppPath & "\Log\" & Now.Year & "\" & IIf(Now.Month.ToString.Length = 2, Now.Month, "0" & Now.Month) & "\" & ActivationLogFileNameStr

        Try
            If Not CheckFileExist(Path) Then
                ActivationLogTitle_WriteToFile(Path)
            End If

            With sB
                .Append(TimeData.BegTime)
                .Append(Comma)
                .Append(TimeData.EndTime)
                .Append(Comma)
                '.Append(Format(TimeData.EndTimeSpan.TotalMinutes, "###0.0"))          '2021/04/08 Rex
                .Append(Format(TimeData.PrevWorkTime, "#0.0"))                    '2021/04/21 Rex
                .Append(Comma)
                .Append(Format(TimeData.IdleTime / 1000 / 60, "#0.0"))        '2021/04/08 Rex
                .Append(Comma)
                .Append(Format(TimeData.AlarmPCTime / 1000 / 60, "#0.0"))     '2021/04/08 Rex
                '.Append(Comma)
                '.Append(Format(TimeData.AlarmCoatTime / 1000 / 60, "#0.0"))   '2021/04/08 Rex
                .Append(Comma)
                .Append(Format(TimeData.Ratio, "#0.0"))            '2021/04/08 Rex
                .Append(Comma)
                .Append(PDData.FinishedAmount.ToString)            '2021/04/12 Rex
                .Append(Comma)
                .Append(Record.AlarmCount)            '2022/10/27 Elliott
                .Append(lineEnd)

            End With
            TextData_WriteToTextFile(Path, sB.ToString, True)
        Catch ex As Exception
            Throw ex
        End Try

    End Sub
End Module
