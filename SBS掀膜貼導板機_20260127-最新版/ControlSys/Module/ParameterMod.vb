Module ParameterMod
    ''' <summary>
    ''' 成品生產資訊物件
    ''' </summary>
    ''' <remarks></remarks>
    Public Structure ModRecord
        ''' <summary>
        ''' 資訊紀錄：啟用狀態
        ''' </summary>
        ''' <remarks></remarks>
        Public Active As Boolean
        ''' <summary>
        ''' 資訊紀錄：入料時間
        ''' </summary>
        ''' <remarks></remarks>
        Public MoveInTime As Date
        ''' <summary>
        ''' 資訊紀錄：出料時間
        ''' </summary>
        ''' <remarks></remarks>
        Public MoveOutTime As Date
        ''' <summary>
        ''' 資訊紀錄：控制流程編號
        ''' </summary>
        ''' <remarks></remarks>
        Public Run_Step As Integer
        ''' <summary>
        ''' 資訊紀錄：異常流程編號
        ''' </summary>
        ''' <remarks></remarks>
        Public Error_Step As Integer
        ''' <summary>
        ''' 資訊紀錄：料件編號
        ''' </summary>
        ''' <remarks></remarks>
        Public ID As Integer
        ''' <summary>
        ''' 資訊紀錄：站號
        ''' </summary>
        ''' <remarks></remarks>
        Public Station_NO As String
        ''' <summary>
        ''' 資訊紀錄：產品作業中
        ''' </summary>
        ''' <remarks></remarks>
        Public Product_Working As Boolean
        ''' <summary>
        ''' 資訊紀錄：貼膠狀態
        ''' </summary>
        ''' <remarks></remarks>
        Public Tape_Paste As Boolean
        ''' <summary>
        ''' 資訊紀錄：掀膜次數
        ''' </summary>
        ''' <remarks></remarks>
        Public Lift_Count As Integer
        Sub clear()
            Active = False
            MoveInTime = New Date
            MoveOutTime = New Date
            Run_Step = 0
            Error_Step = 0
            ID = 0
            Station_NO = ""
            Product_Working = False
        End Sub


    End Structure
    Public PD(100) As ModRecord
    Public A1Plate As ModRecord
    Public A2Plate As ModRecord
    Public B11Servo As ModRecord
    Public B12Servo As ModRecord
    Public B2Plate As ModRecord
    Public B3Plate As ModRecord
    Public B4Plate As ModRecord
    Public B5Plate As ModRecord
    Public C1Plate As ModRecord
    Public C2Plate As ModRecord
    Public D1Servo As ModRecord
    Public D2Servo As ModRecord
    Public E1Plate As ModRecord
    Public E2Plate As ModRecord
    Public F1Tape As ModRecord
    Public F2Tape As ModRecord
    Public G1Plate As ModRecord
    Public G2Plate As ModRecord

    Public Sub WriteModRecord(ByVal TargetR As ModRecord, ByVal ModRecordName As String)        '2021/01/19 Rex
        Dim s1 As Integer = TargetR.ID

        'WriteINI(s1.ToString + "_" + ModRecordName, "DmcNo", s3.ToString, RecordFilename)
        WriteINI(s1.ToString + "_" + ModRecordName, "ID", TargetR.ID.ToString, RecordFilename)
        'WriteINI(s1.ToString + "_" + ModRecordName, "Station_NO", TargetR.Station_NO.ToString, RecordFilename)
        WriteINI(s1.ToString + "_" + ModRecordName, "Active", TargetR.Active.ToString, RecordFilename)
        WriteINI(s1.ToString + "_" + ModRecordName, "MoveInTime", TargetR.MoveInTime.ToString, RecordFilename)
        WriteINI(s1.ToString + "_" + ModRecordName, "MoveOutTime", TargetR.MoveOutTime.ToString, RecordFilename)
        'WriteINI(s1.ToString + "_" + ModRecordName, "Product_Working", TargetR.Product_Working.ToString, RecordFilename)
        'WriteINI(s1.ToString + "_" + ModRecordName, "Run_Step", TargetR.Run_Step.ToString, RecordFilename)
        'WriteINI(s1.ToString + "_" + ModRecordName, "Tape_Paste", TargetR.Tape_Paste.ToString, RecordFilename)


    End Sub

    Public Structure RecipeData
        Public RecipeID As String
        Public RecipeLength As Integer
        Public RecipeWidth As Integer
        Public GuideLength As Integer
        Public GuideWidth As Integer
        Public TapePart As Integer
        Public TapeGap As Integer
        Public TapeLength As Integer
        Public TapeEnd As Integer
        Public TapeStart As Integer
        Public FinishedAmount As Integer
        Public B2FinishedAmount, B3FinishedAmount As Integer
        Public RecipeAmount As Integer
        Public A1ClapBoard As Boolean
        Public Lift_Mylar As Boolean
        Public TapeSize As Integer
        Public Exposure As Boolean
        Public ClapBoard_Color As String
        Public GClapBoard As Boolean
        Public FingerLift As String
        Public RepeatVacuum As String
        Public RecipeWeight As Integer
        Public LoadCell_State As Boolean
        Public Sub Clear()
            RecipeID = Nothing
            RecipeLength = Nothing
            RecipeWidth = Nothing
            GuideLength = Nothing
            GuideWidth = Nothing
            TapePart = Nothing
            TapeGap = Nothing
            TapeLength = Nothing
            TapeEnd = Nothing
            TapeStart = Nothing
            RecipeWeight = Nothing
            TapeSize = Nothing
        End Sub
    End Structure
    Public PDData As RecipeData
    ''' <summary>
    ''' 送模機數量
    ''' </summary>
    ''' <remarks></remarks>
    Public Const Num_SMold = 2
    ''' <summary>
    ''' 送模機元件
    ''' </summary>
    ''' <remarks></remarks>
    Public Send_Mold(Num_SMold - 1) As SendMold
    ''' <summary>
    ''' 熱壓機數量
    ''' </summary>
    ''' <remarks></remarks>
    Public Const Num_PU = 24
    ''' <summary>
    ''' 熱壓機元件
    ''' </summary>
    ''' <remarks></remarks>
    Public PU(Num_PU - 1) As PU_Machine

    Public Structure Cmd
        ''' <summary>
        ''' Start of Trigger
        ''' </summary>
        ''' <remarks></remarks>
        Public SOT As Boolean
        ''' <summary>
        ''' End of Trigger
        ''' </summary>
        ''' <remarks></remarks>
        Public EOT As Boolean
    End Structure

    '送模機資訊
    Public Class SendMold
        ''' <summary>
        ''' 通訊站號
        ''' </summary>
        ''' <remarks></remarks>
        Public ID As Integer
        ''' <summary>
        ''' 上膠狀態，Input Signal
        ''' </summary>
        ''' <remarks></remarks>
        Public In_Coating As Cmd
        ''' <summary>
        ''' 模具號碼，Input Signal
        ''' </summary>
        ''' <remarks></remarks>
        Public In_MatrixCode As String
        ''' <summary>
        ''' 已點膠數量
        ''' </summary>
        ''' <remarks></remarks>
        Public GluedNum As Integer

        Sub New()

        End Sub
    End Class

    '熱壓機資訊
    Public Class PU_Machine
        ''' <summary>
        ''' 通訊站號
        ''' </summary>
        ''' <remarks></remarks>
        Public ID As Integer

        Sub New()

        End Sub
    End Class

    '分配機
    Public Class Divider


        Sub New()

        End Sub
    End Class

    '輸送帶
    Public Class Converyor
        ''' <summary>
        ''' 通訊站號
        ''' </summary>
        ''' <remarks></remarks>
        Public ID As Integer

        Sub New()

        End Sub
    End Class

    ''' <summary>
    ''' 訊號上緣觸發次數計數 +1。
    ''' </summary>
    ''' <param name="Command">訊號名稱</param>
    ''' <param name="Count">計數值</param>
    ''' <remarks></remarks>
    Public Sub U_EdgeNum(ByVal Command As Cmd, ByRef Count As Integer)
        If Command.SOT = True Then
            If Command.EOT = False Then Command.EOT = True
        Else
            If Command.EOT = True Then
                Command.EOT = False
                Count += 1
            End If
        End If
    End Sub
    '
    '
    Public Structure Function_Size
        ' Public E2 As Boolean
        Public C1_Enable As Boolean
        Public A1_Read1 As Boolean
        Public C1_Print As Boolean
        Public C1_Dir As Boolean
    End Structure
    Public Structure C1_Function_Size
        Public BarCode_Dir As Boolean
        Public BarCode_Bit As Integer
        Public BarCode_Bit_Min As Integer
        Public BarCode_Bit_Max As Integer
        Public Offset_X As Long
        Public Offset_X_Min As Long
        Public Offset_X_Max As Long
        Public Offset_Y As Long
        Public Offset_Y_Min As Long
        Public Offset_Y_Max As Long
        Public C1_Print As Boolean
    End Structure
    Public Structure A1_Function_Size
        Public BarCode_Bit As Integer
        Public BarCode_Bit_Min As Integer
        Public BarCode_Bit_Max As Integer
    End Structure
    Public Structure A2_Function_Size
        Public BarCode_Bit As Integer
        Public BarCode_Bit_Min As Integer
        Public BarCode_Bit_Max As Integer
    End Structure
    Public Structure A3_Function_Size
        Public BarCode_Bit As Integer
        Public BarCode_Bit_Min As Integer
        Public BarCode_Bit_Max As Integer
    End Structure
    Public Structure A4_Function_Size
        Public BarCode_Bit As Integer
        Public BarCode_Bit_Min As Integer
        Public BarCode_Bit_Max As Integer
    End Structure
    Public Structure B1_Function_Size
        Public BarCode_Bit As Integer
        Public BarCode_Bit_Min As Integer
        Public BarCode_Bit_Max As Integer
    End Structure
    Public Structure B2_Function_Size
        Public BarCode_Bit As Integer
        Public BarCode_Bit_Min As Integer
        Public BarCode_Bit_Max As Integer
    End Structure
    Public Structure Parameter
        Public SystemFunction As Function_Size
        Public A1 As A1_Function_Size
        Public A2 As A2_Function_Size
        Public A3 As A3_Function_Size
        Public A4 As A4_Function_Size
        Public B1 As B1_Function_Size
        Public B2 As B2_Function_Size
        Public C1 As C1_Function_Size
    End Structure
    Public SystemFile As Parameter

End Module
