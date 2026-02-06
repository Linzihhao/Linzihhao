Imports System.Threading

Module Module1
    'DMC Parameter
    ''' <summary>
    ''' 軸卡數量 = 生產線數量
    ''' </summary>
    ''' <remarks></remarks>
    Public gDMCExistCards As Short
    Public gpDMCCardNoList(15) As Short
    Public gpDeviceInfo(15) As Short
    Public gpNodeID(31) As Short
    Public gpSlaveTable(3, 15) As Integer

    'Public DMC1 As New DMC
    'Public DMC2 As New DMC
    ''' <summary>
    ''' 最大軸卡數量 = 最大生產線數量
    ''' </summary>
    ''' <remarks></remarks>
    Public Const Num_DMCard = 2
    Public DMCard(Num_DMCard - 1) As DMC                        '2020/09/21 Rex
    Public threadWork As New IO_Work()
    Public IO_Thread As New Thread(AddressOf threadWork.DoWork)

    Public IO_Watch As New Stopwatch
    ''' <summary>
    ''' 伺服軸代號
    ''' </summary>
    ''' <remarks></remarks>
    Enum AxisIndex As Integer       '2018/09/11
        A1 = 0
        B3 = 3
        B2 = 1
        B3A = 4
        B2A = 2
        F1 = 5
        F2 = 6
        B11 = 7
        B12 = 8

        ''' <summary>
        ''' 啟用控制軸數
        ''' </summary>
        Total = 9
    End Enum

    Public Enum NodeType
        ServoIdx = 1
        IOIdx = 0
    End Enum




#Region "Class DMC"
    Public Class DMC
        Public D_IN As New Input
        Public D_OUT As New Output
        Public CardNo As Integer
        ''' <summary>
        ''' DI32模組數量
        ''' </summary>
        ''' <remarks></remarks>
        Public Num_IN32 As Integer
        ''' <summary>
        ''' DI64模組數量,混合使用時優先配置
        ''' </summary>
        ''' <remarks></remarks>
        Public Num_IN64 As Integer
        ''' <summary>
        ''' DO32模組數量
        ''' </summary>
        ''' <remarks></remarks>
        Public Num_OUT32 As Integer
        ''' <summary>
        ''' DO64模組數量,混合使用時優先配置
        ''' </summary>
        ''' <remarks></remarks>
        Public Num_OUT64 As Integer
        ''' <summary>
        ''' DI模組點位
        ''' </summary>
        ''' <remarks></remarks>
        Enum emIO_Type As Integer
            RM32 = 32       '不可修改
            RM64 = 64       '不可修改
        End Enum

        Public AxisName(AxisIndex.Total - 1) As Axis              '2020/10/06 Rex
        Public TowerLightSign(1) As LightTower
    End Class
#End Region

#Region "Class Input"
    Public Class Input

        Public CardNo As Integer
        Public Status(256) As Integer
        Public Status_B(256) As Boolean
        Public NodeID As Integer
        Public SlotID As Integer
        Public Quantity As Short

#Region "DIN_Refresh"
        ''' <summary>
        ''' DI status Refresh (模組點位, DI模組數量, DI模組起始站號, DI點位起始編號)
        ''' </summary>
        ''' <param name="IO_BitNum">32bit DI模組 or 64bit DI模組</param>
        ''' <param name="DI_ModuleNum">此類模組數量</param>
        ''' <param name="DI_StartNodeID">DI模組起始站號</param>
        ''' <param name="DI_StartAddr">DI點位起始編號</param>
        ''' <remarks></remarks>
        Public Sub DIN_Refresh(ByVal IO_BitNum As Integer, ByVal DI_ModuleNum As Integer, ByVal DI_StartNodeID As Integer, ByVal DI_StartAddr As Integer)
            Dim i, j, k As Integer
            Dim rt As Integer
            Dim lMask As Long
            Dim u32val As Long

            If IO_BitNum = DMC.emIO_Type.RM32 Or IO_BitNum = DMC.emIO_Type.RM64 Then

                Dim input_value(0 To (IO_BitNum / 16 - 1)) As Integer
                For k = 0 To (IO_BitNum / 16 - 1)
                    input_value(k) = 0
                Next

                For i = 0 To DI_ModuleNum - 1
                    ' Port0 & Port1 for 32bit DI , Port0 & Port3 for 64bit DI
                    For k = 0 To (IO_BitNum / 16 - 1)      'k = Port Number
                        'rt = B_DMC_01_get_rm_input_value(DMCard(0).D_IN.CardNo, DI_StartNodeID + i, DMCard(0).D_IN.SlotID, k, input_value(k))
                        rt = B_DMC_01_get_rm_input_value(CardNo, DI_StartNodeID + i, SlotID, k, input_value(k))     '2020/09/21 Rex
                        If rt <> 0 Then
                            MsgBox("DMC通訊異常!(DIN_Refresh)" + "Code=" + Str(rt))
                            Exit Sub
                        Else
                            lMask = &H1&
                            u32val = input_value(k)
                            '
                            For j = 0 To (16 - 1)
                                'DMCard(0).D_IN.Status_B(DI_StartAddr + i * IO_BitNum + k * 16 + j) = (u32val And lMask)
                                Status_B(DI_StartAddr + i * IO_BitNum + k * 16 + j) = (u32val And lMask)        '2020/09/21 Rex

                                lMask = lMask * 2   '2進位位移
                            Next j
                        End If
                    Next k
                Next i
            Else
                MsgBox("DI模組點位指令異常! 只能選擇設定 32 or 64 bit")
                If IO_Thread.IsAlive = True Then
                    IO_Thread.Abort()
                End If
            End If

        End Sub
#End Region

    End Class
#End Region
#Region "Class Output"

    Public Class Output
        Public CardNo As Integer
        Public Status(256) As Integer
        Public Status_B(256) As Boolean
        Public NodeID As Integer
        Public SlotID As Integer
        Public Quantity As Short

#Region "DOUT_Refresh"
        ''' <summary>
        ''' DO status Refresh (模組點位, DO模組數量, DO模組起始站號, DO點位起始編號)
        ''' </summary>
        ''' <param name="IO_BitNum">32bit DO模組 or 64bit DO模組</param>
        ''' <param name="DO_ModuleNum">此類模組數量</param>
        ''' <param name="DO_StartNodeID">DO模組起始站號</param>
        ''' <param name="DO_StartAddr">DO點位起始編號</param>
        ''' <remarks></remarks>
        Public Sub DOUT_Refresh(ByVal IO_BitNum As Integer, ByVal DO_ModuleNum As Integer, ByVal DO_StartNodeID As Integer, ByVal DO_StartAddr As Integer)
            Dim i, j, k As Short
            Dim rt As Integer
            Dim output_value(0 To (IO_BitNum / 16 - 1)) As Integer
            Dim u32val As Long

            If IO_BitNum = DMC.emIO_Type.RM32 Or IO_BitNum = DMC.emIO_Type.RM64 Then

                For k = 0 To (IO_BitNum / 16 - 1)
                    output_value(k) = 0
                Next

                For i = 0 To DO_ModuleNum - 1
                    ' Port0 ~ Port1 for 32bit DO , Port0 ~ Port3 for 64bit DO
                    For k = 0 To (IO_BitNum / 16 - 1)      'k = Port Number
                        For j = 0 To 15
                            'If DMCard(0).D_OUT.Status_B(DO_StartAddr + i * IO_BitNum + k * 16 + j) = True Then
                            If Status_B(DO_StartAddr + i * IO_BitNum + k * 16 + j) = True Then      '2020/09/21 Rex
                                u32val = u32val + 2 ^ j
                            End If
                        Next j

                        output_value(k) = CInt(u32val)
                        If output_value(k) > 65535 Then
                            output_value(k) -= 65536
                        End If

                        'rt = B_DMC_01_set_rm_output_value(DMCard(0).D_OUT.CardNo, DO_StartNodeID + i, DMCard(0).D_OUT.SlotID, k, output_value(k))
                        rt = B_DMC_01_set_rm_output_value(CardNo, DO_StartNodeID + i, SlotID, k, output_value(k))       '2020/09/21 Rex

                        If rt <> 0 Then
                            MsgBox("DMC通訊異常!(DOUT_Refresh)" + "Code=" + Str(rt))
                            Exit Sub
                        End If
                        u32val = 0
                    Next
                    'rt = B_DMC_01_set_rm_output_active(DMCard(0).D_OUT.CardNo, DO_StartNodeID + i, DMCard(0).D_OUT.SlotID, 1)
                    rt = B_DMC_01_set_rm_output_active(CardNo, DO_StartNodeID + i, SlotID, 1)       '2020/09/21 Rex
                Next
            Else
                MsgBox("DI模組點位指令異常! 只能選擇設定 32 or 64 bit")
                If IO_Thread.IsAlive = True Then
                    IO_Thread.Abort()
                End If
            End If

        End Sub
#End Region

    End Class

#End Region

    Public Sub CardOpen()
        Dim rt As Short
        Dim i As Integer
        Dim running As Short
        Dim CardNo As Short

        rt = B_DMC_01_open(gDMCExistCards) ' 找出安插在PC上得PCI-DMC卡片數量
        ReDim gpDMCCardNoList(gDMCExistCards - 1)

        If gDMCExistCards = 0 Then
            MsgBox("No DMC-01 card can be found!")
        Else
            For i = 0 To gDMCExistCards - 1
                rt = B_DMC_01_get_CardNo_seq(i, CardNo)

                gpDMCCardNoList(i) = CardNo

                rt = B_DMC_01_check_card_running(gpDMCCardNoList(i), running)
                If running = 0 Then
                    rt = B_DMC_01_pci_initial(gpDMCCardNoList(i))
                    If (rt <> 0) Then MsgBox("Can't boot PCI_DMC_01 Master Card!")
                End If
                rt = B_DMC_01_initial_bus(gpDMCCardNoList(i))

                If rt <> 0 Then                     '2020/10/06 Rex
                    MsgBox("Initial Failed!")
                Else
                    rt = B_DMC_01_start_ring(gpDMCCardNoList(i), 0)
                    rt = B_DMC_01_get_device_table(gpDMCCardNoList(i), gpDeviceInfo(gpDMCCardNoList(i)))
                    'rt = B_DMC_01_get_node_table(gpDMCCardNoList(i), gpSlaveTable(0, gpDMCCardNoList(i)))
                End If
            Next i
        End If

    End Sub
    Public Sub FindSlave()
        Dim rt As Short
        Dim j, i, lMask As Integer
        Dim DeviceType As Integer
        Dim p As Short
        Dim NumDMCCard As Integer = gpDMCCardNoList.Length      '2018/08/30 Rex

        For CardNoIndex As Integer = 0 To NumDMCCard - 1          '2018/08/30 Rex

            'If gpSlaveTable(0, gpDMCCardNoList(CardNoIndex)) = 0 Then
            If gpSlaveTable(0, gpDMCCardNoList(CardNoIndex) - 1) = 0 Then       '2022/03/16 Rex
                MsgBox("CardNo: " & CStr(gpDMCCardNoList(CardNoIndex)) & " No slave found!")
            Else
                For i = 0 To 31
                    gpNodeID(i) = 0
                Next i
                lMask = &H1

                j = 0
                For i = 0 To 31 '找出哪幾個Node有連結成功
                    'If (gpSlaveTable(0, gpDMCCardNoList(CardNoIndex)) And lMask) Or (gpSlaveTable(0, gpDMCCardNoList(CardNoIndex)) < 0) Then
                    If (gpSlaveTable(0, gpDMCCardNoList(CardNoIndex) - 1) And lMask) Or (gpSlaveTable(0, gpDMCCardNoList(CardNoIndex) - 1) < 0) Then    '2022/03/16 Rex
                        gpNodeID(j) = i + 1
                        j = j + 1

                        '2022/03/15 Rex
                        rt = B_DMC_01_get_devicetype(gpDMCCardNoList(CardNoIndex), i + 1, 0, DeviceType, 0)
                        If (rt <> 0) Then
                            MsgBox("get_devicetype failed - code=" & CStr(rt))
                        Else
                            Select Case (DeviceType)
                                Case &H14100191 'Remote Module 04PI
                                    'cmbNodeID.Items.Add(CStr(i + 1))
                                    rt = B_DMC_01_set_rm_04pi_ipulser_mode(gpDMCCardNoList(CardNoIndex), i + 1, 0, 1)
                                    rt = B_DMC_01_set_rm_04pi_opulser_mode(gpDMCCardNoList(CardNoIndex), i + 1, 0, 1)
                                    p = p + 1

                            End Select
                        End If
                    End If

                    If i < 30 Then lMask = lMask * 2 'i<30 避免overflow
                Next i
                If p = 0 Then       '2022/03/15 Rex
                    MsgBox("No 04PI Mode 2 Found!")
                End If
            End If
        Next
    End Sub


    Public Class IO_Work
        Sub New()

        End Sub

        Sub DoWork()
            Do
                IO_Watch.Start() '2014/9/25

                Dim i, j As Integer
                'For i = 0 To gDMCExistCards - 1
                '2018/08/10 Rex B **************************************************************************************************************
                'DI更新函式參數內容(模組點位, DI模組數量, DI模組起始站號, DI點位起始編號)
                i = NodeType.IOIdx
                If DMCard(i).Num_IN64 > 0 Then
                    DMCard(i).D_IN.DIN_Refresh(DMC.emIO_Type.RM64, DMCard(i).Num_IN64, DMCard(i).D_IN.NodeID, 0)
                End If
                If DMCard(i).Num_IN32 > 0 Then
                    DMCard(i).D_IN.DIN_Refresh(DMC.emIO_Type.RM32, DMCard(i).Num_IN32, DMCard(i).D_IN.NodeID + DMCard(i).Num_IN64, DMCard(i).Num_IN64 * DMC.emIO_Type.RM64)
                End If

                'DO更新函式參數內容(模組點位, DO模組數量, DO模組起始站號, DO點位起始編號)
                If DMCard(i).Num_OUT64 > 0 Then
                    DMCard(i).D_OUT.DOUT_Refresh(DMC.emIO_Type.RM64, DMCard(i).Num_OUT64, DMCard(i).D_OUT.NodeID, 0)
                End If
                If DMCard(i).Num_OUT32 > 0 Then
                    DMCard(i).D_OUT.DOUT_Refresh(DMC.emIO_Type.RM32, DMCard(i).Num_OUT32, DMCard(i).D_OUT.NodeID + DMCard(i).Num_OUT64, DMCard(i).Num_OUT64 * DMC.emIO_Type.RM64)
                End If

                '2018/08/30 Rex B **************************************************************************************************************
                If Software > 1 Then    '確認已連結伺服驅動器
                    i = NodeType.ServoIdx
                    Try
                        For j = 0 To AxisIndex.Total - 1
                            GetMotionInfo(DMCard(i).AxisName(j))    '2018/09/11 Rex
                        Next
                    Catch ex As Exception

                    End Try
                End If
                'Next
                IO_Watch.Stop() '2014/9/25
                RefreshTime = IO_Watch.ElapsedMilliseconds '2014/9/25
                IO_Watch.Reset()
                Application.DoEvents()
            Loop
        End Sub
        Sub GetMotionInfo(ByVal TargetAxis As Axis)
            If TargetAxis.NodeID <> 0 Then
                '讀取伺服馬達目前位置
                TargetAxis.Now_POS = TargetAxis.DMC_GET_POS()
                '讀取伺服馬達目前狀態
                TargetAxis.Get_motion_status()
            End If
        End Sub
    End Class

    Public Sub IO_Polling()

        'DI更新函式參數內容(模組點位, DI模組數量, DI模組起始站號, DI點位起始編號)
        If DMCard(NodeType.IOIdx).Num_IN64 > 0 Then
            DMCard(NodeType.IOIdx).D_IN.DIN_Refresh(DMC.emIO_Type.RM64, DMCard(NodeType.IOIdx).Num_IN64, DMCard(NodeType.IOIdx).D_IN.NodeID, 0)
        End If
        If DMCard(NodeType.IOIdx).Num_IN32 > 0 Then
            DMCard(NodeType.IOIdx).D_IN.DIN_Refresh(DMC.emIO_Type.RM32, DMCard(NodeType.IOIdx).Num_IN32, DMCard(NodeType.IOIdx).D_IN.NodeID + DMCard(NodeType.IOIdx).Num_IN64, DMCard(NodeType.IOIdx).Num_IN64 * DMC.emIO_Type.RM64)
        End If

        'DO更新函式參數內容(模組點位, DO模組數量, DO模組起始站號, DO點位起始編號)
        If DMCard(NodeType.IOIdx).Num_OUT64 > 0 Then
            DMCard(NodeType.IOIdx).D_OUT.DOUT_Refresh(DMC.emIO_Type.RM64, DMCard(NodeType.IOIdx).Num_OUT64, DMCard(NodeType.IOIdx).D_OUT.NodeID, 0)
        End If
        If DMCard(NodeType.IOIdx).Num_OUT32 > 0 Then
            DMCard(NodeType.IOIdx).D_OUT.DOUT_Refresh(DMC.emIO_Type.RM32, DMCard(NodeType.IOIdx).Num_OUT32, DMCard(NodeType.IOIdx).D_OUT.NodeID + DMCard(NodeType.IOIdx).Num_OUT64, DMCard(NodeType.IOIdx).Num_OUT64 * DMC.emIO_Type.RM64)
        End If

        '2018/08/30 Rex B **************************************************************************************************************
        If Software > 1 Then    '確認已連結伺服驅動器
            Try
                For i As Integer = 0 To AxisIndex.Total - 1
                    threadWork.GetMotionInfo(DMCard(NodeType.ServoIdx).AxisName(i))    '2018/09/11 Rex
                Next
            Catch ex As Exception

            End Try
        End If

    End Sub

End Module
