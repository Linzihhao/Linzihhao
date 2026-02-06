Imports System.Threading
Imports System.Net.Sockets
Imports System.Text
Imports System.Net

Module DT_Mod

    Public DT_threadWork As New DT_Work()
    Public DT_Thread As New Thread(AddressOf DT_threadWork.DoWork)
    Public T(1000) As TimerCount
    Public client As New TcpClient()
    Public NS As NetworkStream = Nothing
    Public returndata As String
    Public readdata As String = Nothing
    Public logindata As String
    Public outString As String
    Public outstream As Byte()
    Public IsRead As Boolean
    Public TcpClient As TcpClient
    Public Structure TimerCount

        Public SOT As Boolean
        Public EOT As Boolean
        Public Clr As Boolean
        Public Interval As Integer
        ''' <summary>
        ''' 單位為 0.1 秒
        ''' </summary>
        Public Count As Integer
        ''' <summary>
        ''' 單位為次數
        ''' </summary>
        Public ElapsedCount As Double   '2022/03/16
        ''' <summary>
        ''' 延時次數，單位為次數
        ''' </summary>
        Public TagCount As Double       '2021/03/25

    End Structure

    Public Sub TimeDelay(ByVal DT As Integer)   '2020/02/17 Rex
        Dim StartTick As Integer = Environment.TickCount

        Do
            If Environment.TickCount - StartTick >= DT Then Exit Do
            Application.DoEvents()
        Loop
    End Sub

    Public Class DT_Work

        Sub New()

        End Sub

        Sub DoWork()
            Dim i As Integer
            Do
                For i = 1 To 1000
                    If T(i).SOT = True Then
                        T(i).Count = T(i).Count + 1
                    Else
                        T(i).Count = 0
                        T(i).EOT = False
                    End If

                    If T(i).Count = T(i).Interval Then
                        T(i).EOT = True
                    End If

                    If T(i).Clr = True Then
                        T(i).Count = 0
                        T(i).EOT = False
                    End If
                Next
                Thread.Sleep(100)
            Loop

        End Sub

    End Class
    Public Sub TcpConnect()
        TcpClient = New TcpClient
        Dim IEP As New IPEndPoint(IPAddress.Parse("192.168.1.111"), CInt(23))
        'Dim Miss As Integer
        Dim State As Boolean = TcpClient.Connected

        TcpClient.Connect(IEP)
        'Do
        '    If TcpClient.Connected = True Then
        '        State = True
        '        Exit Do
        '        'Miss += 1
        '        'If Miss > 2 Then
        '        '    State = False
        '        '    Exit Do
        '        'End If
        '        Application.DoEvents()
        '    End If
        'Loop

        Dim NStemp As NetworkStream
        NStemp = TcpClient.GetStream()

        Read()
        Dim outString As String
        outString = "admin" & vbCrLf
        send(outString)
        TimeDelay(1000)
        If NStemp.CanRead = True Then
            Read()
        End If
        outString = "" & vbCrLf
        send(outString)
        TimeDelay(1000)
        If NStemp.CanRead = True Then
            Read()
        End If
        Dim re As String = LSet(returndata, 14)
        
        SetOnline()
        Read()
    End Sub
    Public Sub send(ByVal outString As String)
        Dim outstream As Byte() = Encoding.ASCII.GetBytes(outString)
        NS.Write(outstream, 0, outstream.Length)
        NS.Flush()
    End Sub
    Public Sub Read()
        NS = TcpClient.GetStream()
        Dim buffSize = TcpClient.ReceiveBufferSize
        Dim instream As Byte() = New Byte(buffSize - 1) {}
        NS.Flush()
        Try
            NS.Read(instream, 0, buffSize)
            returndata = System.Text.Encoding.ASCII.GetString(instream)

        Catch ex As Exception

        End Try
       
        'Dim s2() As String = returndata.Split(vbCrLf)
    End Sub

    Public Sub Trigger()
        outString = "SE8" & vbCrLf
        send(outString)
    End Sub
    Public Sub SetOnline()
        outString = "SO1" & vbCrLf
        send(outString)
    End Sub
    Public Sub SetOffline()
        outString = "SO0" & vbCrLf
        send(outString)
    End Sub
    Public Sub GVJob()
        outString = "GVjob.formatstring" & vbCrLf
        send(outString)
    End Sub
    Public Sub SetJob(ByVal num As String)
        outString = "SJ" & num & vbCrLf
        send(outString)
    End Sub

End Module
