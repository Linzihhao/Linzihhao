Imports System.Threading

Module DMC_SV_Mod
    'Public threadWork1 As New SV_Work()
    'Public SV_Thread As New Thread(AddressOf threadWork1.DoWork)

    Structure IOStatus
        Public Mode0 As Integer
        Public Mode1 As Integer
        Public Mode2 As Integer
        Public Mode3 As Integer
        Public DI3 As Integer
        Public WR As Integer
        Public DR As Integer
        Public TG As Integer
        Public Svon As Integer
        Public DriveEr As Integer
        ''' <summary>
        ''' 軸的目的地 1=到達 0=未到達
        ''' </summary>
        ''' <remarks></remarks>
        Public Target As Integer
        Public nA As Integer
        ''' <summary>
        ''' 馬達軸的原點
        ''' </summary>
        ''' <remarks></remarks>
        Public MDS0 As Integer
        Public MDS1 As Integer
        Public PE1 As Integer
        Public ME1 As Integer

    End Structure

    Structure SA_size
        ''' <summary>
        ''' 設定座標點
        ''' </summary>
        ''' <remarks></remarks>
        Public Drst As Long
        Public StrVel As Long
        Public MaxVel As Long
        Public Tacc As Double
        Public Tdac As Double
        Public Name As String '2022/04/27

    End Structure

    Public Class Axis
        Public Name As String
        Public NodeID As Integer
        Public SlotID As Integer
        Public CardNo As Integer
        Public Tacc As Double
        Public Tdec As Double
        Public HomeMode As Integer
        Public HomeStartSpeed As Integer
        Public HomeMaxSpeed As Integer
        Public HomeOffset As Integer
        Public Homeacc As Double
        Public StepRatio As Integer                 '2022/03/15 Rex
        Public P44 As Long
        Public P45 As Long
        Public P57 As Integer

        Public UpperLimit As Integer                '2019/02/13 Rex
        Public LowerLimit As Integer                '2019/02/13 Rex

        Public IO_Status As New IOStatus
        Public IO(16) As Integer
        Public SA_1 As SA_size

        Public jog_speed As Integer
        Public jog_MaxSpeed As Integer = 5000       '2018/08/10 Rex
        Public jog_SpeedPitch As Integer            '2018/08/10 Rex
        ''' <summary>
        ''' 軸現在位置
        ''' </summary>
        ''' <remarks></remarks>
        Public Now_POS As Long
        ''' <summary>
        ''' 各軸縝定位置範圍，單位是pps
        ''' </summary>
        ''' <remarks></remarks>
        Public PosRange As Long = 50
        Public CMP_POS(16) As Long
        Public POS_Param(10) As SA_size              '2018/09/06 Rex

        Public Function Get_motion_status() As Integer
            Dim rt As Integer
            Dim status As UInteger
            ' Dim IO(16) As Integer
            Dim I As Integer

            rt = B_DMC_01_motion_status(CardNo, NodeID, SlotID, status) '軸卡狀態

            If rt <> 0 Then
                MsgBox("DMC通訊異常!(Get_motion_status)" + "Code=" + Str(rt))

            End If

            For I = 1 To 16
                IO(I) = status Mod 2
                status = status \ 2
            Next I

            IO_Status.Mode0 = IO(1)
            IO_Status.Mode1 = IO(2)
            IO_Status.Mode2 = IO(3)
            IO_Status.Mode3 = IO(4)
            IO_Status.DI3 = IO(5)
            IO_Status.WR = IO(6)
            IO_Status.DR = IO(7)
            IO_Status.TG = IO(8)
            IO_Status.Svon = IO(9)
            IO_Status.DriveEr = IO(10)
            IO_Status.Target = IO(11)
            IO_Status.nA = IO(12)
            IO_Status.MDS0 = IO(13)
            IO_Status.MDS1 = IO(14)
            IO_Status.PE1 = IO(15)
            IO_Status.ME1 = IO(16)

            Get_motion_status = rt

        End Function

        Public Function DMC_GET_POS() As Long

            Dim rt As Integer
            Dim pos As Long

            rt = B_DMC_01_get_position(CardNo, NodeID, SlotID, pos)

            If rt <> 0 Then
                MsgBox("DMC通訊異常!(DMC_GET_POS)" + "Code=" + Str(rt))

            End If

            DMC_GET_POS = pos

        End Function

        Public Function DMC_Get_Alm_Code() As Long '2014/1/23
            Dim rt As Integer
            Dim code As Long
            rt = B_DMC_01_get_alm_code(CardNo, NodeID, SlotID, code)
            Return code

        End Function

        Public Sub SV_set_ralm()

            Dim rt As Integer

            rt = B_DMC_01_set_ralm(CardNo, NodeID, SlotID)

            If rt <> 0 Then
                MsgBox("DMC通訊異常!(SV_set_ralm)" + "Code=" + Str(rt))
            End If

        End Sub

        Public Sub Write_Servo_Parameter(ByVal group As Integer, ByVal idx As Integer, ByVal data As Integer)

            Dim rt As Integer

            rt = B_DMC_01_write_servo_parameter(CardNo, NodeID, SlotID, group, idx, data)

            If rt <> 0 Then
                MsgBox("DMC通訊異常!(Write_Servo_Parameter)" + "Code=" + Str(rt))

            End If

        End Sub
        Public Sub Step_JOG(ByVal dir As Boolean, ByVal rpm As Integer)     '2022/03/15 Rex
            Dim rt As Integer
            If dir = True Then
                SA_1.Drst = 128000000
            Else
                SA_1.Drst = -128000000
            End If

            SA_1.StrVel = 0
            SA_1.MaxVel = rpm * StepRatio * 200 / 60
            SA_1.Tacc = 0.1
            SA_1.Tdac = 0.1

            rt = B_DMC_01_start_sr_move(CardNo, NodeID, SlotID, SA_1.Drst, SA_1.StrVel, SA_1.MaxVel, SA_1.Tacc, SA_1.Tdac) '相對位置
            If rt <> 0 Then
                MsgBox("DMC通訊異常!(SV_SA)" + "Code=" + Str(rt))
            End If
        End Sub
        Public Sub Step_JOG_Stop()     '2022/03/17 Aruti 步進停止動作
            Dim StopTrg As Integer = 1
            Dim rt As Integer

            rt = B_DMC_01_set_velocity_stop(CardNo, NodeID, SlotID, StopTrg)
            If rt <> 0 Then
                MsgBox("DMC通訊異常!(Step_JOG_Stop)" + "Code=" + Str(rt))
            End If

        End Sub
        Public Function Step_JOG_feedback() As Integer      '2022/03/23 Aruti 步進回傳命令或Encoder
            Dim pos As Integer
            Dim rt As Integer

            rt = B_DMC_01_get_command(CardNo, NodeID, 0, pos)
            'rt = B_DMC_01_get_position(CardNo, NodeID, 0, pos)
            If rt <> 0 Then
                MsgBox("DMC通訊異常!(Step_JOG_Stop)" + "Code=" + Str(rt))
            End If
            Return pos
        End Function

   

        Public Sub SV_JOG(ByVal dir As Boolean, ByVal rpm As Integer)

            Dim rt As Integer
            rt = B_DMC_01_set_velocity_mode(CardNo, NodeID, SlotID, 0.1, 0.1)

            If dir = True Then
                rt = B_DMC_01_set_velocity(CardNo, NodeID, SlotID, rpm)
                'rt = B_DMC_01_sv_move(CardNo, NodeID, SlotID, 0, rpm, 0.1, 0)
            Else
                rt = B_DMC_01_set_velocity(CardNo, NodeID, SlotID, -rpm)
                'rt = B_DMC_01_sv_move(CardNo, NodeID, SlotID, 0, rpm, 0.1, 1)
            End If

            If rt <> 0 Then
                MsgBox("DMC通訊異常!(SV_JOG)" + "Code=" + Str(rt))
            End If

        End Sub

        Public Sub SV_JOG_Stop()
            Dim StopTrg As Integer = 1  '停止速度運動
            Dim rt As Integer

            rt = B_DMC_01_set_velocity_stop(CardNo, NodeID, SlotID, StopTrg)
            If rt <> 0 Then
                MsgBox("DMC通訊異常!(SV_JOG_Stop)" + "Code=" + Str(rt))
            End If
        End Sub
        ''' <summary>
        ''' 移動馬達指令
        ''' </summary>
        ''' <remarks></remarks>
        Public Sub SV_SA() '絕對位置

            Dim rt As Integer


            rt = B_DMC_01_start_sa_move(CardNo, NodeID, SlotID, SA_1.Drst, SA_1.StrVel, SA_1.MaxVel, SA_1.Tacc, SA_1.Tdac)
            If rt <> 0 Then
                MsgBox("DMC通訊異常!(SV_SA)" + "Code=" + Str(rt))
            End If

            'System.Threading.Thread.Sleep(100)
            ' Call TimeDelay(0.01)

        End Sub
        Public Sub SV_SR() '相對位置2022/03/23 Aruti

            Dim rt As Integer

            rt = B_DMC_01_start_sr_move(CardNo, NodeID, SlotID, SA_1.Drst, SA_1.StrVel, SA_1.MaxVel, SA_1.Tacc, SA_1.Tdac)
            If rt <> 0 Then
                MsgBox("DMC通訊異常!(SV_SR)" + "Code=" + Str(rt))
            End If

            System.Threading.Thread.Sleep(100)
            ' Call TimeDelay(0.01)

        End Sub

        Public Sub SV_Sd_Stop(ByVal Tdac As Double)
            Dim rt As Integer

            rt = B_DMC_01_sd_stop(CardNo, NodeID, SlotID, Tdac)
            If rt <> 0 Then
                MsgBox("DMC通訊異常!(SV_Sd_Stop)" + "Code=" + Str(rt))
            End If

        End Sub
        ''' <summary>
        ''' 設定軸座標位置
        ''' </summary>
        ''' <param name="pos"></param>
        ''' <remarks></remarks>
        Public Sub Set_Pos(ByVal pos As Long)

            Dim rt As Integer
            rt = B_DMC_01_set_position(CardNo, NodeID, SlotID, pos)

            If rt <> 0 Then
                MsgBox("DMC通訊異常!(Set_Pos)" + "Code=" + Str(rt))
            End If

        End Sub

        Public Sub cmdHoming()

            Dim rt As Integer

            '設定原點復歸的模式:1~35, offset值, 以及速度參數
            rt = B_DMC_01_set_home_config(CardNo, NodeID, SlotID, HomeMode, HomeOffset, HomeStartSpeed, HomeMaxSpeed, 0.1)

            '開始進行原點復歸的動作
            rt = B_DMC_01_set_home_move(CardNo, NodeID, SlotID)

            If rt <> 0 Then
                MsgBox("DMC通訊異常!(cmdHoming)" + "Code=" + Str(rt))

            End If

        End Sub

        Public Sub chkSVON(ByVal Svon As Integer)
            Dim rt As Integer

            '將伺服啟動/關閉
            rt = B_DMC_01_ipo_set_svon(CardNo, NodeID, SlotID, Svon)

        End Sub

        Public Function ChkArrival() As Boolean     '2020/02/04 Rex
            If Me.IO_Status.Target = 1 Then         '2020/10/06 Rex
                If Math.Abs(Me.Now_POS - Me.SA_1.Drst) < 100 Then
                    Return True
                Else
                    Me.SV_SA()
                End If
            End If
            'If Me.IO_Status.Target = 1 And Math.Abs(Me.Now_POS - Me.SA_1.Drst) < 1 Then Return True
            Return False
        End Function
    End Class

    

End Module

