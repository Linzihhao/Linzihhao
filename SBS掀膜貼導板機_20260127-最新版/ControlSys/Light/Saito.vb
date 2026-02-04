'Imports UProg = CuttingStationAOI_V2.Program
Imports System.Threading

''' <summary>
''' 西藤
''' </summary>
''' <remarks></remarks>
Public Class Saito
    Public Rs232 As New System.IO.Ports.SerialPort
    Public Channel As Integer
    Public Brightness() As Integer

    ''' <summary>
    ''' 初始化光源母版
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub iniLight()
        If Not Rs232.IsOpen Then
            Rs232.BaudRate = 57600
            Rs232.Handshake = IO.Ports.Handshake.None
            Rs232.Open()
        End If
    End Sub

    ''' <summary>
    ''' 寫入數值至指定通道中的指定暫存器，並致能。
    ''' </summary>
    ''' <param name="ch">通道</param>
    ''' <param name="Buf">暫存器</param>
    ''' <param name="Lig">亮度</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function WriteLigToChannelBufferRun(ByVal ch As Integer, ByVal Buf As Integer, ByVal Lig As Integer) As String
        Dim s1 As String = "", s2() As String
        Dim b As Boolean = True
        Dim i As Integer
        Try
            Do
                b = True
                Rs232.Write("WA " & ch.ToString & " " & Buf.ToString & " " & Lig.ToString & " " & ControlChars.Cr)
                TimeDelay(10)
                '
                s1 = Rs232.ReadExisting
                s2 = s1.Split
                For i = 0 To s2.Length - 1
                    If s2(i) = "ER" Then b = False
                Next
                If b = True Then
                    For i = 0 To s2.Length - 1
                        If s2(i) = ":" Then Exit Do
                    Next
                End If
                Thread.Sleep(10)
            Loop

        Catch ex As Exception

        End Try
        Return s1
    End Function

    ''' <summary>
    ''' 寫入數值至指定通道中的0暫存器
    ''' </summary>
    ''' <param name="Ch">通道</param>
    ''' <param name="Lig">亮度</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function WriteLigToChannelBuffer(ByVal Ch As Integer, ByVal Lig As Integer) As String
        Dim s1 As String, s2() As String
        Dim b As Boolean = True
        Dim i As Integer
        Do
            b = True
            Rs232.Write("WT " & Ch.ToString & " 0 " & Lig.ToString & " " & ControlChars.Cr)
            TimeDelay(15)
            s1 = Rs232.ReadExisting
            s2 = s1.Split
            For i = 0 To s2.Length - 1
                If s2(i) = "ER" Then b = False
            Next
            If b = True Then
                For i = 0 To s2.Length - 1
                    If s2(i) = ":" Then Exit Do
                Next
            End If
            Exit Do
            Thread.Sleep(10)
        Loop
        Return s1
    End Function

    ''' <summary>
    ''' 寫入數值至指定通道中的指定暫存器
    ''' </summary>
    ''' <param name="ch">通道</param>
    ''' <param name="Buf">暫存器</param>
    ''' <param name="Lig">亮度</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function WriteLigToChannelBuffer(ByVal ch As Integer, ByVal Buf As Integer, ByVal Lig As Integer) As String
        Dim s1 As String, s2 As String
        Do
            Rs232.Write("WT " & ch.ToString & " " & Buf.ToString & " " & Lig.ToString & " " & ControlChars.Cr)
            TimeDelay(20)
            s1 = Rs232.ReadExisting
            s2 = "WT " & ch.ToString & " " & Buf.ToString & " " & Lig.ToString & " : " & ControlChars.Cr
            If s1 = s2 Then Exit Do
            Thread.Sleep(20)
        Loop
        Return s1
    End Function

    Public Function Pr() As String
        Rs232.Write("PR 0")
        TimeDelay(20)
        Dim s2 As String = Rs232.ReadExisting
        Return s2
    End Function

    Public Sub SetUpLigMode(ByVal Ch As Integer, ByVal x As Integer, ByVal n As Integer)
        Rs232.Write("WT " & Ch.ToString & " " & x.ToString & " " & n.ToString & " " & ControlChars.Cr)
        TimeDelay(20)
        Dim s As String = Rs232.ReadExisting
    End Sub

    ''' <summary>
    ''' 寫入光源組合命令
    ''' </summary>
    ''' <param name="Group">組別</param>
    ''' <param name="ch">通道</param>
    ''' <param name="Buf">暫存器</param>
    ''' <remarks></remarks>
    Public Sub WriteCombineCommand(ByVal Group As Integer, ByVal ch As Integer, ByVal Buf As Integer)
        Dim s1 As String, s2() As String
        Dim b As Boolean = True
        Dim i As Integer
        Do
            b = True
r:          'HPF
            Rs232.Write("WC " & Group.ToString & " " & ch.ToString & " " & Buf.ToString & " " & ControlChars.Cr)
            TimeDelay(10)
            ' Thread.Sleep(10)'HPF
            'Rs232.ReadTimeout = 500
            s1 = Rs232.ReadExisting
            s2 = s1.Split
            For i = 0 To s2.Length - 1
                If s2(i) = "ER" Then b = False : GoTo r 'HPF
            Next
            If b = True Then
                For i = 0 To s2.Length - 1
                    If s2(i) = ":" Then Exit Do
                Next
            End If
            Thread.Sleep(10)
        Loop
    End Sub

    ''' <summary>
    ''' 設定光源組合命令數
    ''' </summary>
    ''' <param name="n">數量</param>
    ''' <remarks></remarks>
    Public Sub SetUpN(ByVal n As Integer)
        Dim s1 As String
r:
        Rs232.Write("NC " & n.ToString)
        TimeDelay(20) 'HPF
        ' Thread.Sleep(10) 'HPF
        s1 = Rs232.ReadExisting

        Do
            If s1 = "NC " & n.ToString Then Exit Do Else GoTo r

            Rs232.Write("NC " & n.ToString)
            TimeDelay(20) 'HPF
            'Thread.Sleep(1) 'HPF
            s1 = Rs232.ReadExisting
            Thread.Sleep(20) 'HPF
        Loop
    End Sub

    Public Sub SetDL(ByVal n As Integer)
        Dim s1 As String
        Rs232.Write("DL " & n.ToString)
        TimeDelay(15) 'HPF
        'Thread.Sleep(10) 'HPF
        s1 = Rs232.ReadExisting
        Do
            If s1 = "DL " & n.ToString Then Exit Do
            Rs232.Write("DL " & n.ToString)
            TimeDelay(20) 'HPF
            ' Thread.Sleep(10) 'HPF
            s1 = Rs232.ReadExisting
            Thread.Sleep(20) 'HPF
        Loop
    End Sub

    Public Sub Save()

        Rs232.Write("SV ")
        TimeDelay(15)
        Dim s As String = Rs232.ReadExisting
    End Sub

    ''' <summary>
    ''' 關閉RS-232
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub CloseLight()
        If Rs232.IsOpen Then Rs232.Close()
    End Sub
End Class
