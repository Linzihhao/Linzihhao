Imports System.IO.Ports
Imports System.Text

Module Barcode_Mod

    Public Matrixcode1 As New SR_710_A2
    Public Barcode2 As New SR_710_C1
    'Public Serialport3 As System.IO.Ports.SerialPort = New System.IO.Ports.SerialPort
    'Public Serialport21 As System.IO.Ports.SerialPort = New System.IO.Ports.SerialPort
    Public ITVCom(1) As COMPORT_CONNECT
    Public LoadCell As System.IO.Ports.SerialPort '2023/03/24 Elliott
    Public comBuffer As Byte()

    Delegate Sub SetTextCallback(ByVal bufString As String)

    Public Class SR_710_A2

        Public WithEvents RS232 As System.IO.Ports.SerialPort



#Region "Class level function"

        Public Sub New()

            Try
                RS232 = New System.IO.Ports.SerialPort

            Catch ex As Exception
                Throw New Exception(ex.ToString)
            End Try

        End Sub

        Public Function RemoteConnect() As Boolean

            Try
                If Not RS232.IsOpen Then
                    RS232.Open()
                    Return True
                Else
                    Return False
                End If
            Catch ex As Exception
                Throw New Exception(ex.ToString)
                Return False
            End Try

        End Function

        Public Sub RemoteDisconnect()

            If Not RS232 Is Nothing Then
                If RS232.IsOpen Then RS232.Close()
            End If

        End Sub

#End Region


#Region "SR_710_A2"

        Public Sub LON()

            Try
                RS232.DiscardInBuffer()
                RS232.Write("LON" & ControlChars.Cr)
                'RS232.Write("LON" & ",01" & ControlChars.Cr)
            Catch ex As Exception
                Throw ex
            End Try

        End Sub

        Public Sub LOFF()

            Try
                RS232.Write("LOFF" & ControlChars.Cr)
            Catch ex As Exception
                Throw ex
            End Try

        End Sub

#End Region


#Region "RS232 R/W Function"

        Public ReadOnly Property Query(ByVal Command As String, Optional ByVal DelayTime As Integer = 100) As String

            Get
                Try
                    RS232.DiscardInBuffer()
                    RS232.Write(Command & ControlChars.Cr)
                    TimeDelay(DelayTime)
                    Return RS232.ReadExisting.ToString.Trim
                Catch ex As Exception
                    Throw ex
                End Try

            End Get

        End Property


        Public ReadOnly Property Query(ByVal DelayTime As Integer) As String

            Get
                Dim InString As String = ""

                Try
                    RS232.ReadTimeout = DelayTime
                    InString = RS232.ReadExisting
                    Return InString.Trim
                    RS232.DiscardOutBuffer()
                    'Do
                    '    RS232.ReadTimeout = DelayTime
                    '    InString = RS232.ReadExisting

                    '    If InString <> "" Then
                    '        Return InString.Trim
                    '        RS232.DiscardOutBuffer()
                    '        Exit Do
                    '    End If

                    '    Application.DoEvents()
                    'Loop

                Catch ex As Exception
                    Return Nothing
                    Throw ex
                End Try

            End Get

        End Property


        Public WriteOnly Property Write() As String

            Set(ByVal value As String)

                Try
                    RS232.DiscardInBuffer()
                    RS232.Write(value & ControlChars.Cr)
                    TimeDelay(300)
                Catch ex As Exception
                    Throw ex
                End Try
            End Set

        End Property

#End Region

        Private Sub TimeDelay(ByVal DT As Integer)

            Dim StartTick As Integer

            StartTick = Environment.TickCount

            Do
                If Environment.TickCount - StartTick >= DT Then Exit Do
            Loop
        End Sub

    End Class

    Public Class SR_710_C1

        Public WithEvents RS232 As System.IO.Ports.SerialPort

#Region "Class level function"

        Public Sub New()

            Try
                RS232 = New System.IO.Ports.SerialPort

                'If Not RS232.IsOpen Then
                '    RS232.Open()
                'Else
                '    MessageBox.Show("通訊埠開啟錯誤(通訊埠已被開啟)...", "Port Open Error...", MessageBoxButtons.OK, MessageBoxIcon.Error)
                'End If

            Catch ex As Exception
                Throw New Exception(ex.ToString)
            End Try

        End Sub

        Public Function RemoteConnect() As Boolean

            Try
                If Not RS232.IsOpen Then
                    RS232.Open()
                    Return True
                Else
                    Return False
                End If
            Catch ex As Exception
                Throw New Exception(ex.ToString)
                Return False
            End Try

        End Function

        Public Sub RemoteDisconnect()

            If Not RS232 Is Nothing Then
                If RS232.IsOpen Then RS232.Close()
            End If

        End Sub

#End Region

#Region "SR_710_C1"
        Public Sub LON()

            Try
                RS232.DiscardInBuffer()
                RS232.Write("LON" & ControlChars.Cr)
            Catch ex As Exception
                Throw ex
            End Try

        End Sub

        Public Sub LOFF()

            Try
                RS232.Write("LOFF" & ControlChars.Cr)
            Catch ex As Exception
                Throw ex
            End Try

        End Sub


#End Region

#Region "RS232 R/W Function"

        Public ReadOnly Property Query(ByVal Command As String, Optional ByVal DelayTime As Integer = 100) As String

            Get
                Try
                    RS232.DiscardInBuffer()
                    RS232.Write(Command & ControlChars.Cr)
                    TimeDelay(DelayTime)
                    Return RS232.ReadExisting.ToString.Trim
                Catch ex As Exception
                    Throw ex
                End Try

            End Get

        End Property


        Public ReadOnly Property Query(ByVal DelayTime As Integer) As String

            Get
                Dim InString As String = ""

                Try
                    RS232.ReadTimeout = DelayTime
                    InString = RS232.ReadExisting
                    Return InString.Trim
                    RS232.DiscardOutBuffer()
                Catch ex As Exception
                    Return Nothing
                    Throw ex
                End Try

            End Get

        End Property


        Public WriteOnly Property Write() As String

            Set(ByVal value As String)
                Try
                    RS232.DiscardInBuffer()
                    RS232.Write(value & ControlChars.Cr)
                    TimeDelay(300)
                Catch ex As Exception
                    Throw ex
                End Try
            End Set

        End Property

#End Region

        Private Sub TimeDelay(ByVal DT As Integer)

            Dim StartTick As Integer

            StartTick = Environment.TickCount

            Do
                If Environment.TickCount - StartTick >= DT Then Exit Do
            Loop
        End Sub

    End Class

    Public Sub Initialize_SR_710()

        Matrixcode1.RS232.PortName = "COM1"
        Matrixcode1.RS232.BaudRate = 115200
        Matrixcode1.RS232.Parity = IO.Ports.Parity.Even
        Matrixcode1.RS232.DataBits = 8
        Matrixcode1.RS232.StopBits = IO.Ports.StopBits.One
        'Matrixcode1.RS232.Encoding = System.Text.Encoding.Default

        Matrixcode1.RemoteConnect()

    End Sub

    Public Sub Initialize_SR_710_C1()

        Barcode2.RS232.PortName = "COM2"
        Barcode2.RS232.BaudRate = 115200
        Barcode2.RS232.Parity = IO.Ports.Parity.Even
        Barcode2.RS232.DataBits = 8
        Barcode2.RS232.StopBits = IO.Ports.StopBits.One
        Barcode2.RS232.Encoding = System.Text.Encoding.Default

        Barcode2.RemoteConnect()

    End Sub

    Public Function Get_SR_710_A2_Data() As String

        Dim bufString As String = ""

        Try
            bufString = Matrixcode1.Query(4000) '2018/06/21
            If bufString.Length = 0 Then
                Return Nothing
                Exit Function
            Else
                Return bufString
            End If
        Catch ex As Exception
            Return Nothing
        End Try


    End Function


#Region "COMPORT3連線"

    Public Class COMPORT_CONNECT
        Public SerialPort As New System.IO.Ports.SerialPort
        Public SendData As String
        Public ComBufferT As String
        Public CommT_DataArrival As Boolean

        Sub New() '2022/08/09 Elliott

        End Sub

        Public Function OpenCom(ByVal Comm As System.IO.Ports.SerialPort) As Boolean
            Try
                If Not Comm.IsOpen Then
                    With Comm
                        .Parity = Parity.None
                        .DataBits = 8
                        .StopBits = StopBits.One
                        .Open()
                    End With
                End If

                OpenCom = Comm.IsOpen
            Catch ex As Exception

            End Try
            Return OpenCom
        End Function

        Public Sub SendToCommT(ByVal Cmd As String)
            Try
                SerialPort.Write(Cmd & VbCrLf)
            Catch ex As Exception
                MessageBox.Show(ex.Message)
            End Try
        End Sub
        Public Sub SerialPort_DataReceive()
            ComBufferT = SerialPort.ReadExisting.ToString
            CommT_DataArrival = True
        End Sub

    End Class
#End Region
    Public Sub ComPortOpen()
        '電控比例閥
        '2023/12/21 Elliott
        For i As Integer = 0 To 1
            ITVCom(i) = New COMPORT_CONNECT
            ITVCom(i).SerialPort.PortName = ReadINI("SMC_ITV", "B" + (i + 2).ToString + "ComPortName", TempString, Filename)
            ITVCom(i).SerialPort.BaudRate = ReadINI("SMC_ITV", "B" + (i + 2).ToString + "BaudRate", TempString, Filename)

            ITVCom(i).OpenCom(ITVCom(i).SerialPort)
            AddHandler ITVCom(i).SerialPort.DataReceived, AddressOf ITVCom(i).SerialPort_DataReceive
        Next
        '************************

        
    End Sub
    Public Sub ComPortOpen1()
        '2023/03/24 Elliott LoadCell通訊
        LoadCell = New System.IO.Ports.SerialPort
        LoadCell.PortName = ReadINI("LoadCell", "ComPortName", TempString, Filename)
        LoadCell.BaudRate = ReadINI("LoadCell", "BaudRate", TempString, Filename)
        LoadCell.Parity = Parity.None
        LoadCell.DataBits = 8
        LoadCell.StopBits = IO.Ports.StopBits.One
        LoadCell.Open()
        AddHandler LoadCell.DataReceived, AddressOf LoadCell_DataReceive
        'ReturnToZero()
        '******************************
    End Sub
    Public Sub ReturnToZero()
        Dim hexString As String = "01 06 00 5E 00 01 29 D8"
        Dim hexBytes As Byte() = hexString.Split(" ").Select(Function(hex) Convert.ToByte(hex, 16)).ToArray()
        LoadCell.Write(hexBytes, 0, hexBytes.Length)
    End Sub

    Public Sub SendToLoadCell()
        Try
            LoadCell.Write(hexBytes, 0, hexBytes.Length)

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Public Sub LoadCell_DataReceive(ByVal sender As Object, ByVal e As SerialDataReceivedEventArgs)

        Dim n As Integer = LoadCell.BytesToRead
        Dim c, d As String
        Dim a, b As String
        If n > 8 Then
            comBuffer = New Byte(n - 1) {}

            LoadCell.Read(comBuffer, 0, n)
            If comBuffer(0) = 1 And comBuffer(1) = 3 Then
                'a = Conversion.Hex(comBuffer(3))
                'b = comBuffer(4)
                'If comBuffer(3) <> "0" Then
                '    If CInt(comBuffer(3)) < 10 Then
                '        a = comBuffer(3)
                '    Else
                '        a = Conversion.Hex(comBuffer(3))
                '    End If
                '    b = Conversion.Hex(comBuffer(4))
                'Else
                '    If CInt(comBuffer(4)) > 10 Then
                '        b = Conversion.Hex(comBuffer(4))
                '    Else
                '        b = comBuffer(4)
                '    End If
                'End If
                a = Conversion.Hex(comBuffer(3))
                b = Conversion.Hex(comBuffer(4))

                If Len(b) < 2 Then
                    b = "0" + b
                End If
                If Len(a) < 2 Then
                    a = "0" + a
                End If
                c = a + b

                d = Convert.ToInt32(c, 16)


                LoadCellData = d
                'd = Convert.ToDecimal(c)

            End If
            End If
    End Sub
End Module
