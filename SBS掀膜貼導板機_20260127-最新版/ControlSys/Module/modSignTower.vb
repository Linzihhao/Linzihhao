Module modSignTower
    ''' <summary>
    ''' 三色燈數量/生產線
    ''' </summary>
    ''' <remarks></remarks>
    Public Const Num_Tower = 1
    Public TowerLightSign(Num_Tower - 1) As LightTower  '2020/09/21 Rex
    Public TowerRunState(Num_Tower - 1) As SysStatus
    Public RunState As SysStatus
    Public Enum SysStatus
        ''' <summary>
        ''' 待機狀態
        ''' </summary>
        ''' <remarks></remarks>
        Idle = 0
        ''' <summary>
        ''' 執行狀態
        ''' </summary>
        ''' <remarks></remarks>
        Run = 1
        ''' <summary>
        ''' 停止狀態
        ''' </summary>
        ''' <remarks></remarks>
        Stoped = 3
        ''' <summary>
        ''' 異常狀態
        ''' </summary>
        ''' <remarks></remarks>
        Alarm = 2
        ''' <summary>
        ''' 緊急停止狀態
        ''' </summary>
        ''' <remarks></remarks>
        EmergencyStop = 4
        ''' <summary>
        ''' 自動停止狀態
        ''' </summary>
        ''' <remarks></remarks>
        Autostop = 5
        ''' <summary>
        ''' 手動控制狀態
        ''' </summary>
        ''' <remarks></remarks>
        CMPForm = 6


        



        Total = 7
    End Enum

    Public Class LightTower
        ''' <summary>
        ''' 機台狀態燈號
        ''' </summary>
        ''' <remarks></remarks>
        Public Status() As TLightParam

        Public Sub SignTowerReflash(ByVal CardNo As Integer, ByVal idx As Integer)                  '2020/09/21 Rex
            If Status(TowerRunState(CardNo)).Disp = TLightParam.DispWay.NormalOn Then
                FlashOut(CardNo, idx, True)
                Exit Sub
            End If
            T(160 + idx).SOT = True
            T(160 + idx).Interval = Status(RunState).Interval * 10

            If T(160 + idx).Count >= T(160 + idx).Interval Then
                T(160 + idx).Count = 0
                T(160 + idx).EOT = Not T(160 + idx).EOT

                If T(160 + idx).EOT = False Then
                    FlashOut(CardNo, idx, False)
                Else
                    FlashOut(CardNo, idx, True)
                End If
            End If

        End Sub
        Public Sub FlashOut(ByVal CardNo As Integer, ByVal idx As Integer, ByVal State As Boolean)  '2020/09/21 Rex
            Select Case idx
                Case 0
                    Select Case Status(TowerRunState(CardNo)).Color
                        Case TLightParam.LightColor.Yellow
                            DMCard(NodeType.IOIdx).D_OUT.Status_B(3) = False  'Green Output
                            DMCard(NodeType.IOIdx).D_OUT.Status_B(4) = State 'Yellow Output
                            DMCard(NodeType.IOIdx).D_OUT.Status_B(5) = False 'Red Output
                        Case TLightParam.LightColor.Green
                            DMCard(NodeType.IOIdx).D_OUT.Status_B(3) = State  'Green Output
                            DMCard(NodeType.IOIdx).D_OUT.Status_B(4) = False  'Yellow Output
                            DMCard(NodeType.IOIdx).D_OUT.Status_B(5) = False 'Red Output
                        Case TLightParam.LightColor.Red
                            DMCard(NodeType.IOIdx).D_OUT.Status_B(3) = False  'Green Output
                            DMCard(NodeType.IOIdx).D_OUT.Status_B(4) = False  'Yellow Output
                            DMCard(NodeType.IOIdx).D_OUT.Status_B(5) = State  'Red Output
                        Case TLightParam.LightColor.All
                            DMCard(NodeType.IOIdx).D_OUT.Status_B(3) = State  'Green Output
                            DMCard(NodeType.IOIdx).D_OUT.Status_B(4) = State  'Yellow Output
                            DMCard(NodeType.IOIdx).D_OUT.Status_B(5) = State  'Red Output
                    End Select

                    If Status(TowerRunState(CardNo)).Buzzer = TLightParam.BeepStatus.BeepON And Check.Beep = 1 Then      '2021/01/04 Rex
                        DMCard(NodeType.IOIdx).D_OUT.Status_B(6) = State    'Beep Output
                    Else
                        DMCard(NodeType.IOIdx).D_OUT.Status_B(6) = False    'Beep Output
                    End If

            End Select

        End Sub
    End Class
    '
    Public Sub LoadTowerLightParams()
        Dim i, j As Integer
        For i = 0 To SysStatus.Total - 1
            Dim s As SysStatus = i
            TowerLightSign(0).Status(s).Color = ReadINI("SignalTower", s.ToString & "Color", TempString, Filename)
            TowerLightSign(0).Status(s).Disp = ReadINI("SignalTower", s.ToString & "Disp", TempString, Filename)
            TowerLightSign(0).Status(s).Buzzer = ReadINI("SignalTower", s.ToString & "Buzzer", TempString, Filename)
            TowerLightSign(0).Status(s).Interval = ReadINI("SignalTower", s.ToString & "Interval", TempString, Filename)

            If Num_Tower > 1 Then
                For j = 0 To Num_Tower - 1              '2020/09/21 Rex
                    TowerLightSign(j).Status(s).Color = TowerLightSign(0).Status(s).Color
                    TowerLightSign(j).Status(s).Disp = TowerLightSign(0).Status(s).Disp
                    TowerLightSign(j).Status(s).Buzzer = TowerLightSign(0).Status(s).Buzzer
                    TowerLightSign(j).Status(s).Interval = TowerLightSign(0).Status(s).Interval
                Next
            End If
        Next

    End Sub

    Public Sub SaveParams()
        Dim i As Integer
        For i = 0 To SysStatus.Total - 1
            Dim s As SysStatus = i
            WriteINI("SignalTower", s.ToString & "Color", TowerLightSign(0).Status(s).Color, Filename)
            WriteINI("SignalTower", s.ToString & "Disp", TowerLightSign(0).Status(s).Disp, Filename)
            WriteINI("SignalTower", s.ToString & "Buzzer", TowerLightSign(0).Status(s).Buzzer, Filename)
            WriteINI("SignalTower", s.ToString & "Interval", TowerLightSign(0).Status(s).Interval, Filename)
        Next

    End Sub
    '
    Public Class TLightParam
        ''' <summary>
        ''' 燈號顏色
        ''' </summary>
        ''' <remarks></remarks>
        Public Color As LightColor
        ''' <summary>
        ''' 燈號顯示
        ''' </summary>
        ''' <remarks></remarks>
        Public Disp As DispWay
        ''' <summary>
        ''' 間隔時間
        ''' </summary>
        ''' <remarks></remarks>
        Public Interval As Double
        ''' <summary>
        ''' 蜂鳴器
        ''' </summary>
        ''' <remarks></remarks>
        Public Buzzer As BeepStatus

        Public Enum LightColor
            Yellow = 0
            Green = 1
            Red = 2
            ''' <summary>
            ''' 所有燈號
            ''' </summary>
            ''' <remarks></remarks>
            All = 3
            Total = 4
        End Enum

        Public Enum DispWay
            ''' <summary>
            ''' 燈號常ON
            ''' </summary>
            ''' <remarks></remarks>
            NormalOn = 0
            ''' <summary>
            ''' 燈號閃爍
            ''' </summary>
            ''' <remarks></remarks>
            Flash = 1
            Total = 2
        End Enum

        Public Enum BeepStatus
            ''' <summary>
            ''' Buzzer OFF
            ''' </summary>
            ''' <remarks></remarks>
            BeepOFF = 0
            ''' <summary>
            ''' Buzzer ON
            ''' </summary>
            ''' <remarks></remarks>
            BeepON = 1
            Total = 2
        End Enum

        Public Sub New()
            Me.Color = LightColor.Yellow
            Me.Disp = DispWay.NormalOn
            Me.Buzzer = BeepStatus.BeepOFF
            Me.Interval = 0.5
        End Sub

    End Class

End Module