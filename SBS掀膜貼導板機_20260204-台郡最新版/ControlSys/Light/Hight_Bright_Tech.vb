
Public Class Hight_Bright_Tech
    Public Rs232 As New System.IO.Ports.SerialPort
    Public Channel As Integer
    Public Ch1, Ch2 As Integer
    Public Brightness1, Brightness2 As Integer
    Public Brightness() As Integer

    ''' <summary>
    ''' Muti-CH 光源參數陣列
    ''' </summary>
    ''' <remarks></remarks>
    Public AllCH() As Hight_Bright_Params       '2020/02/18 Rex
    Structure Hight_Bright_Params
        Dim CH As Integer
        Dim Lig As Integer
    End Structure

    Public Enum EnumLigCH                       '2020/02/18 Rex
        TrayLig = 0
        DomLig = 1
        CalLig = 2

        TOTAL = 3
    End Enum

    Public Function iniLight() As Boolean
        Try
            If Not Rs232.IsOpen Then
                Rs232.BaudRate = 9600
                Rs232.Parity = IO.Ports.Parity.None
                Rs232.DataBits = 8
                Rs232.StopBits = 1
                Rs232.Open()

            End If
            Return True

        Catch ex As Exception
            MessageBox.Show("COM Port created fail")
            Return False
        End Try

    End Function
    Public Sub LightClose()
        If Rs232.IsOpen Then
            Rs232.Close()
            Rs232.Dispose()
        End If
    End Sub
    ''' <summary>
    ''' 寫入數值至指定通道中，並改變亮度。
    ''' </summary>
    ''' <param name="ch">通道</param>
    ''' <param name="Lig">亮度</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function AdjLight(ByVal ch As Integer, ByVal Lig As Integer) As Boolean
        Dim cmdState As Boolean
        Dim s1 As String, s2() As String
        Dim LightCmdStr As String = ch.ToString & "," & Lig.ToString
        Dim i, RetryTimes As Integer

        Try
            Do
                Rs232.DiscardInBuffer()             '2020/02/18 Rex
                Rs232.Write(LightCmdStr & vbCrLf)
                Application.DoEvents()
                TimeDelay(100)                      '2020/02/18 Rex
                '
                s1 = Rs232.ReadExisting
                s2 = s1.Split(vbCrLf)
                For i = 0 To s2.Length - 1
                    If s2(i) = "E" Or (s2(i) = "" And RetryTimes > 50) Then
                        cmdState = False
                        Exit Do
                    End If

                    If s2(i) = LightCmdStr Then
                        cmdState = True
                        Application.DoEvents()
                        TimeDelay(100)              '2020/02/18 Rex
                        Exit Do
                    End If
                    '
                    RetryTimes += 1
                Next
            Loop

            If cmdState = False Then
                Return False
            Else
                Return True
            End If
        Catch ex As Exception
            MessageBox.Show("Light Command lost!")
            Return False
        End Try
    End Function
    ''' <summary>
    ''' 寫入數值至指定通道中，並改變亮度。
    ''' </summary>
    ''' <param name="ch1">通道1</param>
    ''' <param name="Lig1">亮度1</param>
    ''' ''' <param name="ch2">通道2</param>
    ''' <param name="Lig2">亮度2</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function AdjLight(ByVal ch1 As Integer, ByVal Lig1 As Integer, ByVal ch2 As Integer, ByVal Lig2 As Integer) As Boolean
        Dim cmdState As Boolean
        Dim s1 As String, s2() As String
        Dim LightCmdStr As String = ch1.ToString & "," & Lig1.ToString & "," & ch2.ToString & "," & Lig2.ToString
        Dim i, RetryTimes As Integer

        T(550).SOT = True
        Try
            Do
                Rs232.DiscardInBuffer()             '2020/02/18 Rex
                Rs232.Write(LightCmdStr & vbCrLf)
                Application.DoEvents()
                TimeDelay(100)                      '2020/02/18 Rex
                '
                s1 = Rs232.ReadExisting
                s2 = s1.Split(vbCrLf)
                For i = 0 To s2.Length - 1
                    If s2(i) = "E" Or (s2(i) = "" And RetryTimes > 7) Then
                        cmdState = False
                        Exit Do
                    End If

                    If s2(i) = LightCmdStr Then
                        cmdState = True
                        Application.DoEvents()
                        TimeDelay(100)              '2020/02/18 Rex
                        Exit Do
                    End If
                    '
                    RetryTimes += 1
                Next
                Application.DoEvents()
            Loop

            If cmdState = False Then
                Return False
            Else
                Return True
            End If
        Catch ex As Exception
            MessageBox.Show("Light Command lost!")
            Return False
        End Try
    End Function

    ''' <summary>
    ''' 寫入光源多通道數值，並改變各別亮度。
    ''' </summary>
    ''' <param name="Params">通道集合</param>
    ''' <param name="EndIndex">寫入通道終點索引</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function AdjLight(ByVal Params() As Hight_Bright_Params, ByVal EndIndex As Integer) As Boolean
        Dim cmdState As Boolean
        Dim s1 As String, s2() As String
        Dim LightCmdStr As String = ""
        Dim i, RetryTimes As Integer

        If EndIndex >= Params.Length Then EndIndex = Hight_Bright_Tech.EnumLigCH.DomLig '限制控制通道為0 ~ 1
        Try
            Do
                For i = 0 To EndIndex
                    If i = EndIndex Then
                        LightCmdStr &= (Params(i).CH + 1).ToString & "," & Params(i).Lig.ToString
                    Else
                        LightCmdStr &= (Params(i).CH + 1).ToString & "," & Params(i).Lig.ToString & ","
                    End If
                Next
                Rs232.DiscardInBuffer()
                Rs232.Write(LightCmdStr & vbCrLf)
                Application.DoEvents()
                TimeDelay(100)      '2019/08/26 Rex
                '
                s1 = Rs232.ReadExisting
                s2 = s1.Split(vbCrLf)
                For i = 0 To s2.Length - 1
                    If s2(i) = "E" Or (s2(i) = "" And RetryTimes > 100) Then  '2018/06/07
                        cmdState = False
                        'Dim App As String = mp.AlarmPath & "\" & selp.BasicInfo.StationType.ToString & "\" & selp.QueryInfo.AssyLotNo   '2019/12/12 Rex
                        'RecTriggerAlarm(App, "AdjLight", "Idle over 10 sec") '2019/12/12 Rex
                        Exit Do
                    End If

                    If s2(i) = LightCmdStr Then
                        cmdState = True
                        Application.DoEvents()
                        TimeDelay(100)      '2019/08/26 Rex
                        Exit Do
                    End If
                    '
                    RetryTimes += 1                                         '2018/06/07
                Next
                LightCmdStr = ""    'Clear String
            Loop
            '
            If cmdState = False Then
                Return False
            Else
                Return True
            End If
        Catch ex As Exception
            Return False
        End Try
    End Function

    ''' <summary>
    ''' 寫入光源多通道數值，並改變相同亮度。
    ''' </summary>
    ''' <param name="Params">通道集合</param>
    ''' <param name="EndIndex">寫入通道終點索引</param>
    ''' <param name="sameVal">相同亮度</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function AdjLightSame(ByVal Params() As Hight_Bright_Params, ByVal EndIndex As Integer, ByVal SameVal As Integer) As Boolean
        Dim cmdState As Boolean
        Dim s1 As String, s2() As String
        Dim LightCmdStr As String = ""
        Dim i, RetryTimes As Integer

        If EndIndex >= Params.Length Then EndIndex = Hight_Bright_Tech.EnumLigCH.TOTAL - 1 '限制過多控制通道
        Try
            Do
                For i = 0 To EndIndex
                    If i = EndIndex Then
                        LightCmdStr += (Params(i).CH + 1).ToString & "," & SameVal.ToString
                    Else
                        LightCmdStr += (Params(i).CH + 1).ToString & "," & SameVal.ToString & ","
                    End If
                Next
                Rs232.DiscardInBuffer()
                Rs232.Write(LightCmdStr & vbCrLf)
                Application.DoEvents()
                TimeDelay(100)      '2019/08/26 Rex
                '
                s1 = Rs232.ReadExisting
                s2 = s1.Split(vbCrLf)
                For i = 0 To s2.Length - 1
                    If s2(i) = "E" Or (s2(i) = "" And RetryTimes > 200) Then  '2018/06/07
                        cmdState = False
                        Exit Do
                    End If

                    If s2(i) = LightCmdStr Then
                        cmdState = True
                        Application.DoEvents()
                        TimeDelay(100)
                        Exit Do
                    End If
                    '
                    RetryTimes += 1                                         '2018/06/07
                Next
                LightCmdStr = ""    'Clear String
            Loop

            If cmdState = False Then
                Return False
            Else
                Return True
            End If
        Catch ex As Exception
            Return False
        End Try
    End Function
End Class
