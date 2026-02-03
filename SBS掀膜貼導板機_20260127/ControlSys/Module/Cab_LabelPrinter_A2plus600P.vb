Imports System.IO.Ports
Imports System.IO
Imports System.Text
Imports VB = Microsoft.VisualBasic

Module Cab_LabelPrinter_A2plus600P

    Public LPrinter As New A2plus
    Public d_FileName As String = ""

    Public Class A2plus

        'RS232 Function 參數
        Public WithEvents rs232 As System.IO.Ports.SerialPort
        Public ErrorMessage As String '狀態說明
        Public SolveMessage As String '狀態解決方式
        Public StateMessage As String
        Public X_Char As String
        Public Y_Char As String
        Public N_Char As String
        Public Z_Char As String

        'Lpr Function 參數
        Public Print_Name As String
        Public Print_IP As String

        Public V(6) As String


#Region "Class level function"

        '        Public Sub New()

        '            Try
        '                rs232 = New System.IO.Ports.SerialPort

        '            Catch ex As Exception
        '                Throw New Exception(ex.ToString)
        '            End Try

        '        End Sub

        '        Public Function RemoteConnect() As Boolean

        '            Try
        '                If Not rs232.IsOpen Then
        '                    rs232.Open()
        '                    Return True
        '                Else
        '                    Return False
        '                End If
        '            Catch ex As Exception
        '                Throw New Exception(ex.ToString)
        '                Return False
        '            End Try

        '        End Function

        '        Public Sub RemoteDisconnect()

        '            If Not rs232 Is Nothing Then
        '                If rs232.IsOpen Then rs232.Close()
        '            End If

        '        End Sub

        '#End Region


        '#Region "A2plus RS232 Function"

        '        Enum EnumDirection As Byte
        '            Up = 0
        '            Down = 1
        '            Left = 2
        '            Right = 3

        '        End Enum

        ' <summary>
        ' 控制面板功能
        ' </summary>
        ' <param name="Direction"></param>
        ' <remarks></remarks>
        'Public Sub PanelButton(ByVal Direction As EnumDirection)
        '    Select Case Direction
        '        Case EnumDirection.Up
        '            Write = "p1"
        '        Case EnumDirection.Down
        '            Write = Chr(Keys.Escape) & "c"
        '        Case EnumDirection.Left

        '        Case EnumDirection.Right
        '            Write = Chr(Keys.Escape) & "f"
        '    End Select

        'End Sub

        ' <summary>
        ' 重新開機功能
        ' </summary>
        ' <remarks></remarks>
        'Public Sub PanelReset()

        '    Write = Chr(Keys.Escape) & "!" & Chr(Keys.Escape) & "!"

        'End Sub

        ' <summary>
        ' 目前狀態詢問
        ' </summary>
        ' <returns></returns>
        ' <remarks></remarks>
        ''Public Function State() As Boolean
        ''    Dim bufString As String = ""

        ''    bufString = Query(Chr(Keys.Escape) & "s")
        ''    X_Char = Mid(bufString, 1, 1)
        ''    Y_Char = Mid(bufString, 2, 1)
        ''    N_Char = Mid(bufString, 3, 6)
        ''    Z_Char = Mid(bufString, 9, 1)

        ''    Select Case Y_Char
        ''        Case "-"
        ''            StateMessage = "正常運行中"
        ''            SolveMessage = ""

        ''        Case "B"
        ''            StateMessage = "通訊協議錯誤!"
        ''            SolveMessage = "確定電腦與條碼機的通訊協定!"

        ''        Case "C"
        ''            StateMessage = "記憶卡錯誤!"
        ''            SolveMessage = "重新格式化記憶卡,再存入標籤檔案!"

        ''        Case "D"
        ''            StateMessage = "印字頭為開啟狀態!"
        ''            SolveMessage = "關閉印字頭!"

        ''        Case "E"
        ''            StateMessage = "同步化錯誤(無標籤)!"
        ''            SolveMessage = "檢查標籤紙與標籤感應器是否對準標籤與標籤之間的間距位置!"

        ''        Case "F"
        ''            StateMessage = "碳帶用完!"
        ''            SolveMessage = "更換碳帶!"

        ''        Case "H"
        ''            StateMessage = "印字頭加熱電壓問題!"
        ''            SolveMessage = "關閉電源再重開機，若無法排除請聯絡專業人員服務!"

        ''        Case "O"
        ''            StateMessage = "記憶體不足!"
        ''            SolveMessage = "清除記憶體或重新開機!"

        ''        Case "P"
        ''            StateMessage = "標籤紙用完!"
        ''            SolveMessage = "更換標籤紙捲!"

        ''        Case "V"
        ''            StateMessage = "輸入緩衝溢位!"
        ''            SolveMessage = "重新開機!"

        ''        Case "W"
        ''            StateMessage = "印字頭過熱!"
        ''            SolveMessage = "暫停列印一段時間!"

        ''        Case "X"
        ''            StateMessage = "外部 輸入/輸出 錯誤!"
        ''            SolveMessage = "檢查外接裝置!"

        ''        Case "Z"
        ''            StateMessage = "印字頭損毀!"
        ''            SolveMessage = "清潔或更換印字頭!"

        ''        Case "n"
        ''            StateMessage = "網路錯誤!"
        ''            SolveMessage = "檢查網路設定與硬體安裝!"

        ''        Case "u"
        ''            StateMessage = "USB錯誤!"
        ''            SolveMessage = "檢查USB裝置與連接!"

        ''    End Select

        ''    'If Z_Char = "Y" Then
        ''    '    StateMessage = "正在處理列印"
        ''    'Else
        ''    '    StateMessage = "條碼處於待機狀態"
        ''    'End If

        ''    If X_Char = "Y" Then
        ''        Return True
        ''    Else
        ''        Return False
        ''    End If

        ''End Function

        ' <summary>
        ' 使條碼機完全取消所有列印，並清除條碼機緩衝區的資料
        ' </summary>
        ' <remarks></remarks>
        'Public Sub CancelPrint()

        '    Write = Chr(Keys.Escape) & "t"

        '    'If State() = True Then

        '    'End If
        'End Sub

#End Region


#Region "RS232 R/W Function"

        'Public ReadOnly Property Query(ByVal Command As String, Optional ByVal DelayTime As Integer = 100) As String

        '    Get
        '        Try
        '            rs232.DiscardInBuffer()
        '            rs232.Write(Command & ControlChars.Cr)
        '            TimeDelay(DelayTime)
        '            Return rs232.ReadExisting.ToString.Trim
        '        Catch ex As Exception
        '            Throw ex
        '        End Try

        '    End Get

        'End Property

        'Public ReadOnly Property Query(ByVal DelayTime As Integer) As String

        '    Get
        '        Dim InString As String = ""

        '        Try
        '            rs232.ReadTimeout = DelayTime
        '            InString = rs232.ReadExisting
        '            Return InString.Trim
        '        Catch ex As Exception
        '            Return Nothing
        '            Throw ex
        '        End Try

        '    End Get

        'End Property

        'Public WriteOnly Property Write() As String

        '    Set(ByVal value As String)

        '        Try
        '            rs232.DiscardInBuffer()
        '            rs232.Write(value & ControlChars.Cr)
        '            TimeDelay(300)
        '        Catch ex As Exception
        '            Throw ex
        '        End Try
        '    End Set

        'End Property

#End Region


#Region "A2plus Lpr Function"

        Public Function lprLabel() As Integer
            Dim str As String = "lpr -S " & Print_IP & " -P LP " & Print_Name

            Try
                'Return Shell("lpr -S " & Print_IP & " -P LP " & Print_Name)
                Return Shell(str)
            Catch ex As Exception
                Return 0
            End Try
        End Function

        

        Public Sub WriteTempLbl()

            '讀取Label參數檔
TwiceWrite: Dim myReadStream As StreamReader = New StreamReader(Print_Name)
            Dim fields(21) As String

            Try
                For i As Integer = 0 To 21
                    fields(i) = myReadStream.ReadLine
                Next

                myReadStream.Close()

                'Dim tempStr As String

                'If Label_R = True Then '2014/11/15
                '    fields(3) = "O S,P"
                'Else
                '    fields(3) = "O R,S,P"
                'End If

                'tempStr = Mid(fields(8), 1, InStrRev(fields(8), ";")) 'Type 上
                'fields(8) = tempStr & V(1)

                'tempStr = Mid(fields(17), 1, InStrRev(fields(17), ";")) 'Type 下
                'fields(17) = tempStr & V(5)

                'tempStr = Mid(fields(10), 1, InStrRev(fields(10), ";")) 'BinCode(BINSPEC)
                'fields(10) = tempStr & V(2)

                'tempStr = Mid(fields(12), 1, InStrRev(fields(12), ";")) 'QTY(QUANTITY)
                'fields(12) = tempStr & V(3)

                'tempStr = Mid(fields(13), 1, InStrRev(fields(13), ";")) 'TAPEID
                'fields(13) = tempStr

                ''tempStr = Mid(fields(15), 1, InStrRev(fields(15), ";")) 'BARCODEID
                ''fields(15) = tempStr & V(4)

                'tempStr = fields(16) '條碼下顯示字段 2016/06/02
                'fields(16) = tempStr

                'tempStr = Mid(fields(19), 1, InStrRev(fields(19), ";")) 'Lot ID 2016/06/08
                'fields(19) = tempStr & V(6)

                ' tempStr = Mid(fields(20), 1, InStrRev(fields(20), ";")) 'Counter 20161227
                ' fields(20) = tempStr & C1_Result

                '寫入暫存Lable檔
                Dim myWriteStream As StreamWriter = New StreamWriter("E:\Temp.lbl")
                For i As Integer = 0 To 21
                    myWriteStream.Write(fields(i) & ControlChars.NewLine)
                Next
                myWriteStream.Close()

                '2016/09/08 檢查寫入Temp檔的資料是否為空白 
                Dim CheckReadStream As New StreamReader("E:\Temp.lbl")
                Dim CheckStr(21) As String
                Dim TryNum As Integer
                For i As Integer = 0 To 21
                    CheckStr(i) = CheckReadStream.ReadLine
                Next
                CheckReadStream.Close()
                If CheckStr(16).Contains(d_FileName) = False And TryNum < 4 Then
                    TryNum += 1
                    GoTo TwiceWrite
                Else
                    TryNum = 0
                    Exit Try
                End If

            Catch ex As Exception
                Exit Sub
            End Try

        End Sub

#End Region

        Private Sub TimeDelay(ByVal DT As Integer)

            Dim StartTick As Integer

            StartTick = Environment.TickCount

            Do
                If Environment.TickCount - StartTick >= DT Then Exit Do
            Loop
        End Sub

    End Class

    'Public Sub Initialize_Printer()

    '    Try '2014/6/
    '        LPrinter.rs232.PortName = "COM6"
    '        LPrinter.rs232.BaudRate = 115200
    '        LPrinter.rs232.Parity = IO.Ports.Parity.None
    '        LPrinter.rs232.DataBits = 8
    '        LPrinter.rs232.StopBits = IO.Ports.StopBits.One
    '        LPrinter.rs232.Encoding = System.Text.Encoding.ASCII
    '        LPrinter.RemoteConnect()
    '        LPrinter.PanelReset()
    '    Catch ex As Exception
    '        Throw ex
    '    End Try

    'End Sub

End Module
