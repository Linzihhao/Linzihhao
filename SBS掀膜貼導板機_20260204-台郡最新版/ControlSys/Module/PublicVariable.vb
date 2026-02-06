Module PublicVariable
    '2018/03/28 Rex E
    Class OPLogRecord       '修改紀錄功能
        Public Log_ReciptName As LogItems
        Public Log_2DCode As LogItems
        Public Log_rbITmode As LogItems
        Public Log_Light1 As LogItems
        Public Log_Light2 As LogItems
        Public Log_StartPos As LogItems
        Public Log_EndPos As LogItems
        Public Log_ProductWidth As LogItems
        Public Log_TeachThresh As LogItems
        Public Log_AcceptThresh As LogItems
        Public Log_InnerThresh As LogItems      '2018/05/01
        Public Log_rows As LogItems
        Public Log_columns As LogItems
        Public Log_btnUploadXml As LogItems
        Public Log_StripID_Count As LogItems
        Public Log_FuncFlagSum As LogItems
        Public Log_LotNo As LogItems
        Public Log_InspRlt As LogItems          '2018/08/07

        Structure LogItems
            Public Item As String
            Public Prev As String
            Public Newv As String
        End Structure
    End Class
    '
    Public OpLogStr As New OPLogRecord
    Public DO_72_Open As Boolean
    'AlphaPad
    Public InputString As String
    Public bufTextbox As Object

    '2018/01/22 Rex B
    'CMP
    Public BigWidth As String = "258"
    Public SmallWidth As String = "250"
    Public ProductParam As INIParams
    Structure INIParams
        Public Width As String
        Public value As String
    End Structure

    '2018/01/22 Rex E
    'Public AppPath As String = My.Computer.FileSystem.CurrentDirectory & "\SysInfo"
    Public AppPath As String = "D:\Gilliontec\313SBS\SysInfo"
    Public ErrLogSavePath As String  '2022/04/20 Elliott 讓使用者設定儲存位置
    Public StepLogSavePath As String '20220725 Elliott
    Public UserLogSavePath As String '20220725 Elliott
    Public Filename As String = AppPath & "\Machine.ini"
    Public Ch_Filename As String = AppPath & "\Language\Ch.ini"
    Public ErrMsgFileName As String = AppPath & "\Language\ErrorMessage.ini"
    Public SolutionFileName As String = AppPath & "\Language\Solution.ini"
    Public RecordFilename As String = AppPath & "\PD_Record.ini"
    Public FixedLogFileName As String
    Public StepLogFileName As String
    Public UserLogFileName As String
    Public RecordUphFileName As String '2014/3/14
    Public ActivationLogFileNameStr As String
    Public B2PortName As String
    Public B3PortName As String
    Public B2BaudRate As Integer
    Public B3BaudRate As Integer
    Public frmVisionShown As Boolean = False
    Public OPID As String
    Public LotNo As String
    Public P_Count As Integer '正壓極限計數
    Public N_Count As Integer '負壓極限計數
    Public B2_ModbusTCP_IP As String '2022/08/29
    Public B3_ModbusTCP_IP As String '2022/08/29
    ''' <summary>
    ''' 使用權限(Gillion=1，Engineer=2，OP=3，RecipeSetting=4)
    ''' </summary>
    ''' <remarks></remarks>
    Public UserPermission As Integer

    ''' <summary>
    ''' (0=Idle, 1=Run, 2=Alarm, 3=Stop, 4=Emergency_Stop, 5=Auto_Stop)
    ''' </summary>
    Public Run_State As Integer '(0=Idle, 1=Run, 2=Alarm, 3=Stop, 4=Emergency_Stop, 5=Auto_Stop)
    Public RefreshTime As Integer '2014/9/25 

    Public ErrFolder As String = "ErrMsg"
    Public ErrFolderS1 As String = ErrFolder & "\"
    Public ErrFolderS2 As String = "\" & ErrFolderS1
    Public Structure RecipeSetting
        Public Product_amount As Integer '2022/06/01 產品數量
        Public RecipeLength As Double
        Public RecipeWidth As Double
        Public GuidLength As Double
        Public GuideWidth As Double
        Public TapePart As Double
        Public TapeLength As Double
        Public TapeGap As Double
        Public TapeStart As Double
        Public TapeEnd As Double
    End Structure

    Public Temp_Main As Integer = 9999, Temp_A1 As Integer = 9999, Temp_A2 As Integer = 9999, Temp_B11 As Integer = 9999, Temp_B12 As Integer = 9999, Temp_B2 As Integer = 9999,
        Temp_B3 As Integer = 9999, Temp_C1 As Integer = 9999, Temp_C2 As Integer = 9999, Temp_D1 As Integer = 9999, Temp_D2 As Integer = 9999, Temp_E1 As Integer = 9999, Temp_E2 As Integer = 9999,
        Temp_F1 As Integer = 9999, Temp_F2 As Integer = 9999, Temp_G1 As Integer = 9999, Temp_G2 As Integer = 9999, Temp_B4 As Integer = 9999, Temp_B5 As Integer = 9999, Temp_TapeTest As Integer = 9999
    Public Err_Main, Err_A1, Err_A2, Err_B11, Err_B12, Err_B2, Err_B3, Err_C1, Err_C2, Err_D1, Err_D2, Err_E1, Err_E2, Err_F1, Err_F2, Err_G1, Err_G2, Err_B5, Err_B4, Err_TapeTest As Integer

    Public OpenAirCount As Integer '用來給B11.B12讀取該開幾組吸嘴                 Elliott 20220725
    Public F1TapeTest, F2TapeTest As Boolean '2022/10/27 Elliott
    Public B11CostTime, B12CostTime As Integer '2022/10/31 Elliott
    Public EndBatch As Boolean '2022/11/02 Elliott
    Public All_initial_finished As Boolean '2022/11/02 Elliott
    Public TempStep As Integer '2022/11/03 Elliott
    Public PD_Num As Integer = 1 '2022/11/07 Elliott
    Public B2_TapePaste_Offset, B3_TapePaste_Offset As Integer '2022/11/09 Elliott
    Public Lift_Mylar_Count As Integer '2022/11/14 Elliott
    Public B3SkipStep, B2SkipStep As Boolean '2022/11/17 Elliott 
    Public Help_B3_Press, Help_B2_Press As Boolean '2022/12/09 Elliott
    Public B3_Need_Press, B2_Need_Press As Boolean '2022/12/12 Elliott 
    Public Can_EndBatch As Boolean '2022/12/13 Elliott
    Public B2_Offset, B3_Offset As Double '2022/12/16 Elliott
    Public A1_Offset As Integer
    Public Homing_End As Boolean
    Public F1_Clean, F2_Clean As Boolean '2022/12/29 Elliott
    Public All_Stop As Boolean '2023/01/02 Elliott
    Public CardNo As Integer ' 2023/01/03 Elliott
    Public Temp_Run_State As Integer '2023/01/04 Elliott
    Public Finished_Work As Boolean '2023/01/04 Elliott
    Public Not_TakeOut_Product As Boolean '2023/01/04 Elliott
    Public B2_BackOffset, B3_BackOffset As Double '2023/01/11 Elliott
    Public TotalCostTime As Integer '2023/02/01 Elliott
    Public B2RepeatAmount, B3RepeatAmount As Integer '2023/02/02 Elliott
    Public B2AutoRecover, B3AutoRecover As Boolean '2023/02/07 Elliott
    Public B2AutoRecoverCount, B3AutoRecoverCount As Integer '2023/02/07 Elliott
    Public EmgRecover As Boolean = False '自動復歸
    Public ShakeProduct As Boolean '2023/02/13 Elliott
    Public CheckB2_DoubleProduct, CheckB3_DoubleProduct As Boolean ' 2023/02/16 Elliott
    Public ShakeTime As Integer '2023/02/22 Elliott
    Public Emergency_Stop_Click As Boolean '2023/02/23 Elliott
    Public F1_Total_Roll_Count, F2_Total_Roll_Count, F1_Total_Roll_Count_Compare, F2_Total_Roll_Count_Compare As Integer '2023/02/24 Elliott
    Public hexString As String = "01 03 00 52 00 02 65 DA" '2023/03/28 Elliott
    Public hexBytes As Byte() = hexString.Split(" ").Select(Function(hex) Convert.ToByte(hex, 16)).ToArray() '2023/03/28 Elliott
    Public LoadCellData As String '2023/03/29 Elliott
    Public LoadCellPreData, LoadCellAftData As Integer '2023/03/29 Elliott
    Public LoadCellDataAverage(100) As Integer '2023/03/29 Elliott
    Public A1_Up, A1Up As Boolean  '2023/04/10 Elliott
    Public LoadCellMaximum, LoadCellMinimum As Double '2023/04/12 Elliott
    Public LoadCellRptCount, LoadCellRpt As Integer '2023/04/12 Elliott
    Public B11LoadCellOK, B12LoadCellOK As Boolean '2023/04/12 Elliott
    Public LoadCellsubtract As Integer '2023/04/12 Elliott
    Public LoadCellTime As Integer '2023/04/17 Elliott
    Public F1TapePasteError, F2TapePasteError As Boolean '2023/04/26 Elliott
    Public A1UpTime As Integer '2023/04/28 Elliott
    Public NoClearRecipe As Boolean '2023/05/04 Elliott
    Public VacuumDelay As Boolean '2023/05/22 Elliott
    Public A1_blow_Time As Integer '2023/05/26 Elliott
    Public B2_Press_Count, B3_Press_Count As Integer '2023/07/12 Elliott 記錄用
    Public B2Press_Count, B3Press_Count As Integer '2023/07/12 Elliott 讀取用
    Public AddGuides As Integer
    Public F2_Total_Clean_Count, F1_Total_Clean_Count As Integer '2023/09/21 Elliott 紀錄清潔次數
    Public B2_Rolling_Forward_Count, B3_Rolling_Forward_Count As Integer '2023/10/16 Elliott
    Public B2_Rolling_Forward_Compare_Count, B3_Rolling_Forward_Compare_Count As Integer '2023/10/16 Elliott
    Public A1_Wait As Boolean '2023/12/20 Elliott
    Public ITV_B2_Value, ITV_B3_Value As Integer '2023/12/21 Elliott
    Public B2_Wheel_Count, B3_Wheel_Count As Integer '2024/01/19 Elliott
    Public Help_Press As Boolean '2024/01/19 Elliott
    Public LoadCell_Zero_ini As Boolean '2024/03/01 Elliott
    Public A1_PreShake As Boolean '2024/03/28 Elliott
    Public A1_WaitTime As Integer '2024/04/22 Elliott

    ''' <summary>
    ''' 掀膜失敗，給A1判斷用
    ''' </summary>
    ''' <remarks></remarks>
    Public Lift_Mylar_Error As Boolean      '2025/03/13 Elliott
    ''' <summary>
    ''' B2掀膜失敗，給B12判斷用
    ''' </summary>
    ''' <remarks></remarks>
    Public B2_Lift_Mylar_Error As Boolean      '2025/03/13 Elliott
    ''' <summary>
    ''' B3掀膜失敗，給B11判斷用
    ''' </summary>
    ''' <remarks></remarks>
    Public B3_Lift_Mylar_Error As Boolean      '2025/03/13 Elliott
    ''' <summary>
    ''' 是否開啟掀膜失敗取至暫存區功能
    ''' </summary>
    ''' <remarks></remarks>
    Public Lift_Mylar_Error_Enable As Boolean   '2025/03/13 Elliott
    ''' <summary>
    ''' 膠帶起始位置增加(1mm=100)
    ''' </summary>
    ''' <remarks></remarks>
    Public F1_TapeAddLength, F2_TapeAddLength As Double  '2025/03/31 Elloitt
    ''' <summary>
    ''' 膠帶結束位置增加(1mm=100)
    ''' </summary>
    ''' <remarks></remarks>
    Public F1_TapeEndAddLength, F2_TapeEndAddLength As Double  '2025/03/31 Elloitt
    ''' <summary>
    ''' 膠帶回輾長度(1mm=100)
    ''' </summary>
    ''' <remarks></remarks>
    Public F1_TapeBackRoll, F2_TapeBackRoll As Double  '2025/03/31 Elloitt
    ''' <summary>
    ''' 膠帶緊繃長度(1mm=100)
    ''' </summary>
    ''' <remarks></remarks>
    Public F1_TapeTight, F2_TapeTight As Double   '2025/03/31 Elloitt
    ''' <summary>
    ''' 膠帶往後輾壓長度(1mm=100)
    ''' </summary>
    ''' <remarks></remarks>
    Public F1_TapeRoll, F2_TapeRoll As Double  '2025/03/31 Elloitt
    ''' <summary>
    ''' 作業前記錄前次Alarm總時間
    ''' </summary>
    ''' <remarks></remarks>
    Public AlarmPrevTime As Double  '2025/04/01 Elliott
    ''' <summary>
    ''' 總作業時間(扣除異常後)
    ''' </summary>
    ''' <remarks></remarks>
    Public TotalWorkTime As Integer     '2025/04/07 Elliott
    ''' <summary>
    ''' 掀膜連續失敗次數
    ''' </summary>
    ''' <remarks></remarks>
    Public Lift_Mylar_Error_Count As Integer    '2025/04/07 Elliott
    ''' <summary>
    ''' 掀膜連續失敗次數(讀取ini用)
    ''' </summary>
    ''' <remarks></remarks>
    Public Lift_Mylar_Error_Count_Compare As Integer    '2025/04/07 Elliott
    ''' <summary>
    ''' 掀膜連續失敗後結束批次
    ''' </summary>
    ''' <remarks></remarks>
    Public Lift_Mylar_Error_EndBatch As Boolean     '2025/04/07 Elliott

    Public Clean_Roll_Option As Boolean '2025/06/06 Elliott
    Public Clean_Roll_Option_Temp As String '2025/06/06 Elliott

    Public Paste_Press As Boolean   '2026/06/17 Elliott 貼膠後用POM壓Mylar膜
    Public Paste_Press_Temp As String

    Public Beep_Stop_5_Min As Boolean   '2026/02/04 Elliott
    Public Beep_ReChk As Boolean        '2026/02/04 Elliott
End Module
