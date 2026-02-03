<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class SignalTower
    Inherits System.Windows.Forms.Form

    'Form 覆寫 Dispose 以清除元件清單。
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    '為 Windows Form 設計工具的必要項
    Private components As System.ComponentModel.IContainer

    '注意: 以下為 Windows Form 設計工具所需的程序
    '可以使用 Windows Form 設計工具進行修改。
    '請勿使用程式碼編輯器進行修改。
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.TableLayoutPanel1 = New System.Windows.Forms.TableLayoutPanel()
        Me.Cbo_RunDisp = New System.Windows.Forms.ComboBox()
        Me.Cbo_IdleDisp = New System.Windows.Forms.ComboBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Lab_Idle = New System.Windows.Forms.Label()
        Me.Cbo_RunColor = New System.Windows.Forms.ComboBox()
        Me.BtnIdleTest = New System.Windows.Forms.Button()
        Me.BtnRunTest = New System.Windows.Forms.Button()
        Me.Cbo_IdleBuzzer = New System.Windows.Forms.ComboBox()
        Me.Cbo_RunBuzzer = New System.Windows.Forms.ComboBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Cbo_IdleColor = New System.Windows.Forms.ComboBox()
        Me.Lab_AlarmFront = New System.Windows.Forms.Label()
        Me.Cbo_AlarmFBuzzer = New System.Windows.Forms.ComboBox()
        Me.Cbo_StopBuzzer = New System.Windows.Forms.ComboBox()
        Me.Cbo_AlarmFDisp = New System.Windows.Forms.ComboBox()
        Me.Cbo_StopDisp = New System.Windows.Forms.ComboBox()
        Me.Cbo_AlarmFColor = New System.Windows.Forms.ComboBox()
        Me.Cbo_StopColor = New System.Windows.Forms.ComboBox()
        Me.NumIdleInterval = New System.Windows.Forms.NumericUpDown()
        Me.NumRunInterval = New System.Windows.Forms.NumericUpDown()
        Me.NumStopInterval = New System.Windows.Forms.NumericUpDown()
        Me.NumAlarmFInterval = New System.Windows.Forms.NumericUpDown()
        Me.Lab_Run = New System.Windows.Forms.Label()
        Me.Lab_Stop = New System.Windows.Forms.Label()
        Me.BtnStopTest = New System.Windows.Forms.Button()
        Me.BtnAlarmFrontTest = New System.Windows.Forms.Button()
        Me.BtnSet = New System.Windows.Forms.Button()
        Me.BtnExit = New System.Windows.Forms.Button()
        Me.Lab_emergency_stop = New System.Windows.Forms.Label()
        Me.Lab_Auto_Stop = New System.Windows.Forms.Label()
        Me.Cbo_EmergencyStopColor = New System.Windows.Forms.ComboBox()
        Me.Cbo_AutoStopColor = New System.Windows.Forms.ComboBox()
        Me.Cbo_EmergencyStopDisp = New System.Windows.Forms.ComboBox()
        Me.Cbo_AutoStopDisp = New System.Windows.Forms.ComboBox()
        Me.Cbo_EmergencyStopBuzzer = New System.Windows.Forms.ComboBox()
        Me.Cbo_AutoStopBuzzer = New System.Windows.Forms.ComboBox()
        Me.NumEmergencyStopInterval = New System.Windows.Forms.NumericUpDown()
        Me.NumAutoStopInterval = New System.Windows.Forms.NumericUpDown()
        Me.BtnEmergencyStopTest = New System.Windows.Forms.Button()
        Me.BtnAutoStopTest = New System.Windows.Forms.Button()
        Me.Scantimer1 = New System.Timers.Timer()
        Me.TableLayoutPanel1.SuspendLayout()
        CType(Me.NumIdleInterval, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.NumRunInterval, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.NumStopInterval, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.NumAlarmFInterval, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.NumEmergencyStopInterval, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.NumAutoStopInterval, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Scantimer1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'TableLayoutPanel1
        '
        Me.TableLayoutPanel1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TableLayoutPanel1.ColumnCount = 6
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66667!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66667!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66667!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66667!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66667!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66667!))
        Me.TableLayoutPanel1.Controls.Add(Me.Cbo_RunDisp, 2, 2)
        Me.TableLayoutPanel1.Controls.Add(Me.Cbo_IdleDisp, 2, 1)
        Me.TableLayoutPanel1.Controls.Add(Me.Label6, 2, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.Label5, 1, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.Label1, 0, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.Lab_Idle, 0, 1)
        Me.TableLayoutPanel1.Controls.Add(Me.Cbo_RunColor, 1, 2)
        Me.TableLayoutPanel1.Controls.Add(Me.BtnIdleTest, 5, 1)
        Me.TableLayoutPanel1.Controls.Add(Me.BtnRunTest, 5, 2)
        Me.TableLayoutPanel1.Controls.Add(Me.Cbo_IdleBuzzer, 3, 1)
        Me.TableLayoutPanel1.Controls.Add(Me.Cbo_RunBuzzer, 3, 2)
        Me.TableLayoutPanel1.Controls.Add(Me.Label7, 4, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.Label8, 3, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.Cbo_IdleColor, 1, 1)
        Me.TableLayoutPanel1.Controls.Add(Me.Lab_AlarmFront, 0, 4)
        Me.TableLayoutPanel1.Controls.Add(Me.Cbo_AlarmFBuzzer, 3, 4)
        Me.TableLayoutPanel1.Controls.Add(Me.Cbo_StopBuzzer, 3, 3)
        Me.TableLayoutPanel1.Controls.Add(Me.Cbo_AlarmFDisp, 2, 4)
        Me.TableLayoutPanel1.Controls.Add(Me.Cbo_StopDisp, 2, 3)
        Me.TableLayoutPanel1.Controls.Add(Me.Cbo_AlarmFColor, 1, 4)
        Me.TableLayoutPanel1.Controls.Add(Me.Cbo_StopColor, 1, 3)
        Me.TableLayoutPanel1.Controls.Add(Me.NumIdleInterval, 4, 1)
        Me.TableLayoutPanel1.Controls.Add(Me.NumRunInterval, 4, 2)
        Me.TableLayoutPanel1.Controls.Add(Me.NumStopInterval, 4, 3)
        Me.TableLayoutPanel1.Controls.Add(Me.NumAlarmFInterval, 4, 4)
        Me.TableLayoutPanel1.Controls.Add(Me.Lab_Run, 0, 2)
        Me.TableLayoutPanel1.Controls.Add(Me.Lab_Stop, 0, 3)
        Me.TableLayoutPanel1.Controls.Add(Me.BtnStopTest, 5, 3)
        Me.TableLayoutPanel1.Controls.Add(Me.BtnAlarmFrontTest, 5, 4)
        Me.TableLayoutPanel1.Controls.Add(Me.BtnSet, 1, 7)
        Me.TableLayoutPanel1.Controls.Add(Me.BtnExit, 3, 7)
        Me.TableLayoutPanel1.Controls.Add(Me.Lab_emergency_stop, 0, 5)
        Me.TableLayoutPanel1.Controls.Add(Me.Lab_Auto_Stop, 0, 6)
        Me.TableLayoutPanel1.Controls.Add(Me.Cbo_EmergencyStopColor, 1, 5)
        Me.TableLayoutPanel1.Controls.Add(Me.Cbo_AutoStopColor, 1, 6)
        Me.TableLayoutPanel1.Controls.Add(Me.Cbo_EmergencyStopDisp, 2, 5)
        Me.TableLayoutPanel1.Controls.Add(Me.Cbo_AutoStopDisp, 2, 6)
        Me.TableLayoutPanel1.Controls.Add(Me.Cbo_EmergencyStopBuzzer, 3, 5)
        Me.TableLayoutPanel1.Controls.Add(Me.Cbo_AutoStopBuzzer, 3, 6)
        Me.TableLayoutPanel1.Controls.Add(Me.NumEmergencyStopInterval, 4, 5)
        Me.TableLayoutPanel1.Controls.Add(Me.NumAutoStopInterval, 4, 6)
        Me.TableLayoutPanel1.Controls.Add(Me.BtnEmergencyStopTest, 5, 5)
        Me.TableLayoutPanel1.Controls.Add(Me.BtnAutoStopTest, 5, 6)
        Me.TableLayoutPanel1.Location = New System.Drawing.Point(9, 10)
        Me.TableLayoutPanel1.Margin = New System.Windows.Forms.Padding(2)
        Me.TableLayoutPanel1.Name = "TableLayoutPanel1"
        Me.TableLayoutPanel1.RowCount = 8
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 12.5!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 12.5!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 12.5!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 12.5!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 12.5!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 12.5!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 12.5!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 12.5!))
        Me.TableLayoutPanel1.Size = New System.Drawing.Size(820, 376)
        Me.TableLayoutPanel1.TabIndex = 0
        '
        'Cbo_RunDisp
        '
        Me.Cbo_RunDisp.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Cbo_RunDisp.Font = New System.Drawing.Font("微軟正黑體", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.Cbo_RunDisp.FormattingEnabled = True
        Me.Cbo_RunDisp.Location = New System.Drawing.Point(274, 101)
        Me.Cbo_RunDisp.Margin = New System.Windows.Forms.Padding(2)
        Me.Cbo_RunDisp.Name = "Cbo_RunDisp"
        Me.Cbo_RunDisp.Size = New System.Drawing.Size(132, 31)
        Me.Cbo_RunDisp.TabIndex = 17
        '
        'Cbo_IdleDisp
        '
        Me.Cbo_IdleDisp.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Cbo_IdleDisp.Font = New System.Drawing.Font("微軟正黑體", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.Cbo_IdleDisp.FormattingEnabled = True
        Me.Cbo_IdleDisp.Location = New System.Drawing.Point(274, 54)
        Me.Cbo_IdleDisp.Margin = New System.Windows.Forms.Padding(2)
        Me.Cbo_IdleDisp.Name = "Cbo_IdleDisp"
        Me.Cbo_IdleDisp.Size = New System.Drawing.Size(132, 31)
        Me.Cbo_IdleDisp.TabIndex = 16
        '
        'Label6
        '
        Me.Label6.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label6.AutoSize = True
        Me.Label6.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Label6.Font = New System.Drawing.Font("微軟正黑體", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.Label6.Location = New System.Drawing.Point(274, 0)
        Me.Label6.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(132, 47)
        Me.Label6.TabIndex = 5
        Me.Label6.Text = "Display"
        Me.Label6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label5
        '
        Me.Label5.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label5.AutoSize = True
        Me.Label5.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Label5.Font = New System.Drawing.Font("微軟正黑體", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.Label5.Location = New System.Drawing.Point(138, 0)
        Me.Label5.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(132, 47)
        Me.Label5.TabIndex = 4
        Me.Label5.Text = "Color"
        Me.Label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label1
        '
        Me.Label1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label1.AutoSize = True
        Me.Label1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Label1.Font = New System.Drawing.Font("微軟正黑體", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.Label1.Location = New System.Drawing.Point(2, 0)
        Me.Label1.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(132, 47)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Status"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Lab_Idle
        '
        Me.Lab_Idle.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Lab_Idle.AutoSize = True
        Me.Lab_Idle.BackColor = System.Drawing.SystemColors.Control
        Me.Lab_Idle.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Lab_Idle.Font = New System.Drawing.Font("微軟正黑體", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.Lab_Idle.Location = New System.Drawing.Point(2, 47)
        Me.Lab_Idle.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Lab_Idle.Name = "Lab_Idle"
        Me.Lab_Idle.Size = New System.Drawing.Size(132, 47)
        Me.Lab_Idle.TabIndex = 1
        Me.Lab_Idle.Text = "Idle"
        Me.Lab_Idle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Cbo_RunColor
        '
        Me.Cbo_RunColor.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Cbo_RunColor.Font = New System.Drawing.Font("微軟正黑體", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.Cbo_RunColor.FormattingEnabled = True
        Me.Cbo_RunColor.Location = New System.Drawing.Point(138, 101)
        Me.Cbo_RunColor.Margin = New System.Windows.Forms.Padding(2)
        Me.Cbo_RunColor.Name = "Cbo_RunColor"
        Me.Cbo_RunColor.Size = New System.Drawing.Size(132, 31)
        Me.Cbo_RunColor.TabIndex = 11
        '
        'BtnIdleTest
        '
        Me.BtnIdleTest.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnIdleTest.Font = New System.Drawing.Font("微軟正黑體", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.BtnIdleTest.Location = New System.Drawing.Point(682, 49)
        Me.BtnIdleTest.Margin = New System.Windows.Forms.Padding(2)
        Me.BtnIdleTest.Name = "BtnIdleTest"
        Me.BtnIdleTest.Size = New System.Drawing.Size(136, 43)
        Me.BtnIdleTest.TabIndex = 1
        Me.BtnIdleTest.Text = "Test"
        Me.BtnIdleTest.UseVisualStyleBackColor = True
        '
        'BtnRunTest
        '
        Me.BtnRunTest.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnRunTest.Font = New System.Drawing.Font("微軟正黑體", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.BtnRunTest.Location = New System.Drawing.Point(682, 96)
        Me.BtnRunTest.Margin = New System.Windows.Forms.Padding(2)
        Me.BtnRunTest.Name = "BtnRunTest"
        Me.BtnRunTest.Size = New System.Drawing.Size(136, 43)
        Me.BtnRunTest.TabIndex = 2
        Me.BtnRunTest.Text = "Test"
        Me.BtnRunTest.UseVisualStyleBackColor = True
        '
        'Cbo_IdleBuzzer
        '
        Me.Cbo_IdleBuzzer.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Cbo_IdleBuzzer.Font = New System.Drawing.Font("微軟正黑體", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.Cbo_IdleBuzzer.FormattingEnabled = True
        Me.Cbo_IdleBuzzer.Location = New System.Drawing.Point(410, 54)
        Me.Cbo_IdleBuzzer.Margin = New System.Windows.Forms.Padding(2)
        Me.Cbo_IdleBuzzer.Name = "Cbo_IdleBuzzer"
        Me.Cbo_IdleBuzzer.Size = New System.Drawing.Size(132, 31)
        Me.Cbo_IdleBuzzer.TabIndex = 22
        '
        'Cbo_RunBuzzer
        '
        Me.Cbo_RunBuzzer.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Cbo_RunBuzzer.Font = New System.Drawing.Font("微軟正黑體", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.Cbo_RunBuzzer.FormattingEnabled = True
        Me.Cbo_RunBuzzer.Location = New System.Drawing.Point(410, 101)
        Me.Cbo_RunBuzzer.Margin = New System.Windows.Forms.Padding(2)
        Me.Cbo_RunBuzzer.Name = "Cbo_RunBuzzer"
        Me.Cbo_RunBuzzer.Size = New System.Drawing.Size(132, 31)
        Me.Cbo_RunBuzzer.TabIndex = 23
        '
        'Label7
        '
        Me.Label7.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label7.AutoSize = True
        Me.Label7.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Label7.Font = New System.Drawing.Font("微軟正黑體", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.Label7.Location = New System.Drawing.Point(546, 0)
        Me.Label7.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(132, 47)
        Me.Label7.TabIndex = 6
        Me.Label7.Text = "Interval(sec)"
        Me.Label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label8
        '
        Me.Label8.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label8.AutoSize = True
        Me.Label8.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Label8.Font = New System.Drawing.Font("微軟正黑體", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.Label8.Location = New System.Drawing.Point(410, 0)
        Me.Label8.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(132, 47)
        Me.Label8.TabIndex = 21
        Me.Label8.Text = "Buzzer"
        Me.Label8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Cbo_IdleColor
        '
        Me.Cbo_IdleColor.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Cbo_IdleColor.Font = New System.Drawing.Font("微軟正黑體", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.Cbo_IdleColor.FormattingEnabled = True
        Me.Cbo_IdleColor.Location = New System.Drawing.Point(138, 54)
        Me.Cbo_IdleColor.Margin = New System.Windows.Forms.Padding(2)
        Me.Cbo_IdleColor.Name = "Cbo_IdleColor"
        Me.Cbo_IdleColor.Size = New System.Drawing.Size(132, 31)
        Me.Cbo_IdleColor.TabIndex = 10
        '
        'Lab_AlarmFront
        '
        Me.Lab_AlarmFront.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Lab_AlarmFront.AutoSize = True
        Me.Lab_AlarmFront.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Lab_AlarmFront.Font = New System.Drawing.Font("微軟正黑體", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.Lab_AlarmFront.Location = New System.Drawing.Point(2, 188)
        Me.Lab_AlarmFront.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Lab_AlarmFront.Name = "Lab_AlarmFront"
        Me.Lab_AlarmFront.Size = New System.Drawing.Size(132, 47)
        Me.Lab_AlarmFront.TabIndex = 4
        Me.Lab_AlarmFront.Text = "Alarm"
        Me.Lab_AlarmFront.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Cbo_AlarmFBuzzer
        '
        Me.Cbo_AlarmFBuzzer.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Cbo_AlarmFBuzzer.Font = New System.Drawing.Font("微軟正黑體", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.Cbo_AlarmFBuzzer.FormattingEnabled = True
        Me.Cbo_AlarmFBuzzer.Location = New System.Drawing.Point(410, 195)
        Me.Cbo_AlarmFBuzzer.Margin = New System.Windows.Forms.Padding(2)
        Me.Cbo_AlarmFBuzzer.Name = "Cbo_AlarmFBuzzer"
        Me.Cbo_AlarmFBuzzer.Size = New System.Drawing.Size(132, 31)
        Me.Cbo_AlarmFBuzzer.TabIndex = 25
        '
        'Cbo_StopBuzzer
        '
        Me.Cbo_StopBuzzer.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Cbo_StopBuzzer.Font = New System.Drawing.Font("微軟正黑體", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.Cbo_StopBuzzer.FormattingEnabled = True
        Me.Cbo_StopBuzzer.Location = New System.Drawing.Point(410, 148)
        Me.Cbo_StopBuzzer.Margin = New System.Windows.Forms.Padding(2)
        Me.Cbo_StopBuzzer.Name = "Cbo_StopBuzzer"
        Me.Cbo_StopBuzzer.Size = New System.Drawing.Size(132, 31)
        Me.Cbo_StopBuzzer.TabIndex = 24
        '
        'Cbo_AlarmFDisp
        '
        Me.Cbo_AlarmFDisp.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Cbo_AlarmFDisp.Font = New System.Drawing.Font("微軟正黑體", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.Cbo_AlarmFDisp.FormattingEnabled = True
        Me.Cbo_AlarmFDisp.Location = New System.Drawing.Point(274, 195)
        Me.Cbo_AlarmFDisp.Margin = New System.Windows.Forms.Padding(2)
        Me.Cbo_AlarmFDisp.Name = "Cbo_AlarmFDisp"
        Me.Cbo_AlarmFDisp.Size = New System.Drawing.Size(132, 31)
        Me.Cbo_AlarmFDisp.TabIndex = 19
        '
        'Cbo_StopDisp
        '
        Me.Cbo_StopDisp.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Cbo_StopDisp.Font = New System.Drawing.Font("微軟正黑體", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.Cbo_StopDisp.FormattingEnabled = True
        Me.Cbo_StopDisp.Location = New System.Drawing.Point(274, 148)
        Me.Cbo_StopDisp.Margin = New System.Windows.Forms.Padding(2)
        Me.Cbo_StopDisp.Name = "Cbo_StopDisp"
        Me.Cbo_StopDisp.Size = New System.Drawing.Size(132, 31)
        Me.Cbo_StopDisp.TabIndex = 18
        '
        'Cbo_AlarmFColor
        '
        Me.Cbo_AlarmFColor.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Cbo_AlarmFColor.Font = New System.Drawing.Font("微軟正黑體", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.Cbo_AlarmFColor.FormattingEnabled = True
        Me.Cbo_AlarmFColor.Location = New System.Drawing.Point(138, 195)
        Me.Cbo_AlarmFColor.Margin = New System.Windows.Forms.Padding(2)
        Me.Cbo_AlarmFColor.Name = "Cbo_AlarmFColor"
        Me.Cbo_AlarmFColor.Size = New System.Drawing.Size(132, 31)
        Me.Cbo_AlarmFColor.TabIndex = 13
        '
        'Cbo_StopColor
        '
        Me.Cbo_StopColor.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Cbo_StopColor.Font = New System.Drawing.Font("微軟正黑體", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.Cbo_StopColor.FormattingEnabled = True
        Me.Cbo_StopColor.Location = New System.Drawing.Point(138, 148)
        Me.Cbo_StopColor.Margin = New System.Windows.Forms.Padding(2)
        Me.Cbo_StopColor.Name = "Cbo_StopColor"
        Me.Cbo_StopColor.Size = New System.Drawing.Size(132, 31)
        Me.Cbo_StopColor.TabIndex = 12
        '
        'NumIdleInterval
        '
        Me.NumIdleInterval.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.NumIdleInterval.DecimalPlaces = 1
        Me.NumIdleInterval.Font = New System.Drawing.Font("新細明體", 13.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.NumIdleInterval.Increment = New Decimal(New Integer() {1, 0, 0, 65536})
        Me.NumIdleInterval.Location = New System.Drawing.Point(546, 55)
        Me.NumIdleInterval.Margin = New System.Windows.Forms.Padding(2)
        Me.NumIdleInterval.Maximum = New Decimal(New Integer() {2, 0, 0, 0})
        Me.NumIdleInterval.Name = "NumIdleInterval"
        Me.NumIdleInterval.Size = New System.Drawing.Size(132, 30)
        Me.NumIdleInterval.TabIndex = 28
        Me.NumIdleInterval.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.NumIdleInterval.Value = New Decimal(New Integer() {5, 0, 0, 65536})
        '
        'NumRunInterval
        '
        Me.NumRunInterval.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.NumRunInterval.DecimalPlaces = 1
        Me.NumRunInterval.Font = New System.Drawing.Font("新細明體", 13.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.NumRunInterval.Increment = New Decimal(New Integer() {1, 0, 0, 65536})
        Me.NumRunInterval.Location = New System.Drawing.Point(546, 102)
        Me.NumRunInterval.Margin = New System.Windows.Forms.Padding(2)
        Me.NumRunInterval.Maximum = New Decimal(New Integer() {2, 0, 0, 0})
        Me.NumRunInterval.Name = "NumRunInterval"
        Me.NumRunInterval.Size = New System.Drawing.Size(132, 30)
        Me.NumRunInterval.TabIndex = 29
        Me.NumRunInterval.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.NumRunInterval.Value = New Decimal(New Integer() {5, 0, 0, 65536})
        '
        'NumStopInterval
        '
        Me.NumStopInterval.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.NumStopInterval.DecimalPlaces = 1
        Me.NumStopInterval.Font = New System.Drawing.Font("新細明體", 13.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.NumStopInterval.Increment = New Decimal(New Integer() {1, 0, 0, 65536})
        Me.NumStopInterval.Location = New System.Drawing.Point(546, 149)
        Me.NumStopInterval.Margin = New System.Windows.Forms.Padding(2)
        Me.NumStopInterval.Maximum = New Decimal(New Integer() {2, 0, 0, 0})
        Me.NumStopInterval.Name = "NumStopInterval"
        Me.NumStopInterval.Size = New System.Drawing.Size(132, 30)
        Me.NumStopInterval.TabIndex = 30
        Me.NumStopInterval.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.NumStopInterval.Value = New Decimal(New Integer() {5, 0, 0, 65536})
        '
        'NumAlarmFInterval
        '
        Me.NumAlarmFInterval.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.NumAlarmFInterval.DecimalPlaces = 1
        Me.NumAlarmFInterval.Font = New System.Drawing.Font("新細明體", 13.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.NumAlarmFInterval.Increment = New Decimal(New Integer() {1, 0, 0, 65536})
        Me.NumAlarmFInterval.Location = New System.Drawing.Point(546, 196)
        Me.NumAlarmFInterval.Margin = New System.Windows.Forms.Padding(2)
        Me.NumAlarmFInterval.Maximum = New Decimal(New Integer() {2, 0, 0, 0})
        Me.NumAlarmFInterval.Name = "NumAlarmFInterval"
        Me.NumAlarmFInterval.Size = New System.Drawing.Size(132, 30)
        Me.NumAlarmFInterval.TabIndex = 31
        Me.NumAlarmFInterval.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.NumAlarmFInterval.Value = New Decimal(New Integer() {5, 0, 0, 65536})
        '
        'Lab_Run
        '
        Me.Lab_Run.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Lab_Run.AutoSize = True
        Me.Lab_Run.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Lab_Run.Font = New System.Drawing.Font("微軟正黑體", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.Lab_Run.Location = New System.Drawing.Point(2, 94)
        Me.Lab_Run.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Lab_Run.Name = "Lab_Run"
        Me.Lab_Run.Size = New System.Drawing.Size(132, 47)
        Me.Lab_Run.TabIndex = 2
        Me.Lab_Run.Text = "Run"
        Me.Lab_Run.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Lab_Stop
        '
        Me.Lab_Stop.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Lab_Stop.AutoSize = True
        Me.Lab_Stop.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Lab_Stop.Font = New System.Drawing.Font("微軟正黑體", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.Lab_Stop.Location = New System.Drawing.Point(2, 141)
        Me.Lab_Stop.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Lab_Stop.Name = "Lab_Stop"
        Me.Lab_Stop.Size = New System.Drawing.Size(132, 47)
        Me.Lab_Stop.TabIndex = 3
        Me.Lab_Stop.Text = "Stop"
        Me.Lab_Stop.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'BtnStopTest
        '
        Me.BtnStopTest.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnStopTest.Font = New System.Drawing.Font("微軟正黑體", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.BtnStopTest.Location = New System.Drawing.Point(682, 143)
        Me.BtnStopTest.Margin = New System.Windows.Forms.Padding(2)
        Me.BtnStopTest.Name = "BtnStopTest"
        Me.BtnStopTest.Size = New System.Drawing.Size(136, 43)
        Me.BtnStopTest.TabIndex = 3
        Me.BtnStopTest.Text = "Test"
        Me.BtnStopTest.UseVisualStyleBackColor = True
        '
        'BtnAlarmFrontTest
        '
        Me.BtnAlarmFrontTest.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnAlarmFrontTest.Font = New System.Drawing.Font("微軟正黑體", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.BtnAlarmFrontTest.Location = New System.Drawing.Point(682, 190)
        Me.BtnAlarmFrontTest.Margin = New System.Windows.Forms.Padding(2)
        Me.BtnAlarmFrontTest.Name = "BtnAlarmFrontTest"
        Me.BtnAlarmFrontTest.Size = New System.Drawing.Size(136, 43)
        Me.BtnAlarmFrontTest.TabIndex = 4
        Me.BtnAlarmFrontTest.Text = "Test"
        Me.BtnAlarmFrontTest.UseVisualStyleBackColor = True
        '
        'BtnSet
        '
        Me.BtnSet.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnSet.Font = New System.Drawing.Font("微軟正黑體", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.BtnSet.Location = New System.Drawing.Point(138, 331)
        Me.BtnSet.Margin = New System.Windows.Forms.Padding(2)
        Me.BtnSet.Name = "BtnSet"
        Me.BtnSet.Size = New System.Drawing.Size(132, 43)
        Me.BtnSet.TabIndex = 16
        Me.BtnSet.Text = "Set"
        Me.BtnSet.UseVisualStyleBackColor = True
        '
        'BtnExit
        '
        Me.BtnExit.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnExit.Font = New System.Drawing.Font("微軟正黑體", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.BtnExit.Location = New System.Drawing.Point(410, 331)
        Me.BtnExit.Margin = New System.Windows.Forms.Padding(2)
        Me.BtnExit.Name = "BtnExit"
        Me.BtnExit.Size = New System.Drawing.Size(132, 43)
        Me.BtnExit.TabIndex = 17
        Me.BtnExit.Text = "Exit"
        Me.BtnExit.UseVisualStyleBackColor = True
        '
        'Lab_emergency_stop
        '
        Me.Lab_emergency_stop.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Lab_emergency_stop.AutoSize = True
        Me.Lab_emergency_stop.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Lab_emergency_stop.Font = New System.Drawing.Font("微軟正黑體", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.Lab_emergency_stop.Location = New System.Drawing.Point(2, 235)
        Me.Lab_emergency_stop.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Lab_emergency_stop.Name = "Lab_emergency_stop"
        Me.Lab_emergency_stop.Size = New System.Drawing.Size(132, 47)
        Me.Lab_emergency_stop.TabIndex = 29
        Me.Lab_emergency_stop.Text = "Emergency_stop"
        Me.Lab_emergency_stop.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Lab_Auto_Stop
        '
        Me.Lab_Auto_Stop.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Lab_Auto_Stop.AutoSize = True
        Me.Lab_Auto_Stop.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Lab_Auto_Stop.Font = New System.Drawing.Font("微軟正黑體", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.Lab_Auto_Stop.Location = New System.Drawing.Point(2, 282)
        Me.Lab_Auto_Stop.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Lab_Auto_Stop.Name = "Lab_Auto_Stop"
        Me.Lab_Auto_Stop.Size = New System.Drawing.Size(132, 47)
        Me.Lab_Auto_Stop.TabIndex = 30
        Me.Lab_Auto_Stop.Text = "Auto_Stop"
        Me.Lab_Auto_Stop.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Cbo_EmergencyStopColor
        '
        Me.Cbo_EmergencyStopColor.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Cbo_EmergencyStopColor.Font = New System.Drawing.Font("微軟正黑體", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.Cbo_EmergencyStopColor.FormattingEnabled = True
        Me.Cbo_EmergencyStopColor.Location = New System.Drawing.Point(138, 242)
        Me.Cbo_EmergencyStopColor.Margin = New System.Windows.Forms.Padding(2)
        Me.Cbo_EmergencyStopColor.Name = "Cbo_EmergencyStopColor"
        Me.Cbo_EmergencyStopColor.Size = New System.Drawing.Size(132, 31)
        Me.Cbo_EmergencyStopColor.TabIndex = 14
        '
        'Cbo_AutoStopColor
        '
        Me.Cbo_AutoStopColor.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Cbo_AutoStopColor.Font = New System.Drawing.Font("微軟正黑體", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.Cbo_AutoStopColor.FormattingEnabled = True
        Me.Cbo_AutoStopColor.Location = New System.Drawing.Point(138, 289)
        Me.Cbo_AutoStopColor.Margin = New System.Windows.Forms.Padding(2)
        Me.Cbo_AutoStopColor.Name = "Cbo_AutoStopColor"
        Me.Cbo_AutoStopColor.Size = New System.Drawing.Size(132, 31)
        Me.Cbo_AutoStopColor.TabIndex = 15
        '
        'Cbo_EmergencyStopDisp
        '
        Me.Cbo_EmergencyStopDisp.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Cbo_EmergencyStopDisp.Font = New System.Drawing.Font("微軟正黑體", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.Cbo_EmergencyStopDisp.FormattingEnabled = True
        Me.Cbo_EmergencyStopDisp.Location = New System.Drawing.Point(274, 242)
        Me.Cbo_EmergencyStopDisp.Margin = New System.Windows.Forms.Padding(2)
        Me.Cbo_EmergencyStopDisp.Name = "Cbo_EmergencyStopDisp"
        Me.Cbo_EmergencyStopDisp.Size = New System.Drawing.Size(132, 31)
        Me.Cbo_EmergencyStopDisp.TabIndex = 20
        '
        'Cbo_AutoStopDisp
        '
        Me.Cbo_AutoStopDisp.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Cbo_AutoStopDisp.Font = New System.Drawing.Font("微軟正黑體", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.Cbo_AutoStopDisp.FormattingEnabled = True
        Me.Cbo_AutoStopDisp.Location = New System.Drawing.Point(274, 289)
        Me.Cbo_AutoStopDisp.Margin = New System.Windows.Forms.Padding(2)
        Me.Cbo_AutoStopDisp.Name = "Cbo_AutoStopDisp"
        Me.Cbo_AutoStopDisp.Size = New System.Drawing.Size(132, 31)
        Me.Cbo_AutoStopDisp.TabIndex = 21
        '
        'Cbo_EmergencyStopBuzzer
        '
        Me.Cbo_EmergencyStopBuzzer.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Cbo_EmergencyStopBuzzer.Font = New System.Drawing.Font("微軟正黑體", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.Cbo_EmergencyStopBuzzer.FormattingEnabled = True
        Me.Cbo_EmergencyStopBuzzer.Location = New System.Drawing.Point(410, 242)
        Me.Cbo_EmergencyStopBuzzer.Margin = New System.Windows.Forms.Padding(2)
        Me.Cbo_EmergencyStopBuzzer.Name = "Cbo_EmergencyStopBuzzer"
        Me.Cbo_EmergencyStopBuzzer.Size = New System.Drawing.Size(132, 31)
        Me.Cbo_EmergencyStopBuzzer.TabIndex = 26
        '
        'Cbo_AutoStopBuzzer
        '
        Me.Cbo_AutoStopBuzzer.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Cbo_AutoStopBuzzer.Font = New System.Drawing.Font("微軟正黑體", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.Cbo_AutoStopBuzzer.FormattingEnabled = True
        Me.Cbo_AutoStopBuzzer.Location = New System.Drawing.Point(410, 289)
        Me.Cbo_AutoStopBuzzer.Margin = New System.Windows.Forms.Padding(2)
        Me.Cbo_AutoStopBuzzer.Name = "Cbo_AutoStopBuzzer"
        Me.Cbo_AutoStopBuzzer.Size = New System.Drawing.Size(132, 31)
        Me.Cbo_AutoStopBuzzer.TabIndex = 27
        '
        'NumEmergencyStopInterval
        '
        Me.NumEmergencyStopInterval.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.NumEmergencyStopInterval.DecimalPlaces = 1
        Me.NumEmergencyStopInterval.Font = New System.Drawing.Font("新細明體", 13.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.NumEmergencyStopInterval.Increment = New Decimal(New Integer() {1, 0, 0, 65536})
        Me.NumEmergencyStopInterval.Location = New System.Drawing.Point(546, 243)
        Me.NumEmergencyStopInterval.Margin = New System.Windows.Forms.Padding(2)
        Me.NumEmergencyStopInterval.Maximum = New Decimal(New Integer() {2, 0, 0, 0})
        Me.NumEmergencyStopInterval.Name = "NumEmergencyStopInterval"
        Me.NumEmergencyStopInterval.Size = New System.Drawing.Size(132, 30)
        Me.NumEmergencyStopInterval.TabIndex = 32
        Me.NumEmergencyStopInterval.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.NumEmergencyStopInterval.Value = New Decimal(New Integer() {5, 0, 0, 65536})
        '
        'NumAutoStopInterval
        '
        Me.NumAutoStopInterval.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.NumAutoStopInterval.DecimalPlaces = 1
        Me.NumAutoStopInterval.Font = New System.Drawing.Font("新細明體", 13.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.NumAutoStopInterval.Increment = New Decimal(New Integer() {1, 0, 0, 65536})
        Me.NumAutoStopInterval.Location = New System.Drawing.Point(546, 290)
        Me.NumAutoStopInterval.Margin = New System.Windows.Forms.Padding(2)
        Me.NumAutoStopInterval.Maximum = New Decimal(New Integer() {2, 0, 0, 0})
        Me.NumAutoStopInterval.Name = "NumAutoStopInterval"
        Me.NumAutoStopInterval.Size = New System.Drawing.Size(132, 30)
        Me.NumAutoStopInterval.TabIndex = 33
        Me.NumAutoStopInterval.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.NumAutoStopInterval.Value = New Decimal(New Integer() {5, 0, 0, 65536})
        '
        'BtnEmergencyStopTest
        '
        Me.BtnEmergencyStopTest.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnEmergencyStopTest.Font = New System.Drawing.Font("微軟正黑體", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.BtnEmergencyStopTest.Location = New System.Drawing.Point(682, 237)
        Me.BtnEmergencyStopTest.Margin = New System.Windows.Forms.Padding(2)
        Me.BtnEmergencyStopTest.Name = "BtnEmergencyStopTest"
        Me.BtnEmergencyStopTest.Size = New System.Drawing.Size(136, 43)
        Me.BtnEmergencyStopTest.TabIndex = 5
        Me.BtnEmergencyStopTest.Text = "Test"
        Me.BtnEmergencyStopTest.UseVisualStyleBackColor = True
        '
        'BtnAutoStopTest
        '
        Me.BtnAutoStopTest.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.BtnAutoStopTest.Font = New System.Drawing.Font("微軟正黑體", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.BtnAutoStopTest.Location = New System.Drawing.Point(682, 284)
        Me.BtnAutoStopTest.Margin = New System.Windows.Forms.Padding(2)
        Me.BtnAutoStopTest.Name = "BtnAutoStopTest"
        Me.BtnAutoStopTest.Size = New System.Drawing.Size(136, 43)
        Me.BtnAutoStopTest.TabIndex = 6
        Me.BtnAutoStopTest.Text = "Test"
        Me.BtnAutoStopTest.UseVisualStyleBackColor = True
        '
        'Scantimer1
        '
        Me.Scantimer1.SynchronizingObject = Me
        '
        'SignalTower
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(836, 389)
        Me.Controls.Add(Me.TableLayoutPanel1)
        Me.Margin = New System.Windows.Forms.Padding(2)
        Me.Name = "SignalTower"
        Me.Text = "SignalTower"
        Me.TableLayoutPanel1.ResumeLayout(False)
        Me.TableLayoutPanel1.PerformLayout()
        CType(Me.NumIdleInterval, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.NumRunInterval, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.NumStopInterval, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.NumAlarmFInterval, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.NumEmergencyStopInterval, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.NumAutoStopInterval, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Scantimer1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents Label7 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Lab_Idle As Label
    Friend WithEvents Lab_AlarmFront As Label
    Friend WithEvents Cbo_AlarmFDisp As ComboBox
    Friend WithEvents Cbo_RunDisp As ComboBox
    Friend WithEvents Cbo_IdleDisp As ComboBox
    Friend WithEvents Cbo_IdleColor As ComboBox
    Friend WithEvents Cbo_RunColor As ComboBox
    Friend WithEvents Cbo_AlarmFColor As ComboBox
    Friend WithEvents BtnSet As Button
    Friend WithEvents BtnExit As Button
    Friend WithEvents BtnIdleTest As Button
    Friend WithEvents BtnRunTest As Button
    Friend WithEvents BtnAlarmFrontTest As Button
    Friend WithEvents Label8 As Label
    Friend WithEvents Cbo_IdleBuzzer As ComboBox
    Friend WithEvents Cbo_RunBuzzer As ComboBox
    Friend WithEvents Cbo_AlarmFBuzzer As ComboBox
    Friend WithEvents Scantimer1 As Timers.Timer
    Friend WithEvents Cbo_StopBuzzer As ComboBox
    Friend WithEvents Cbo_StopDisp As ComboBox
    Friend WithEvents Cbo_StopColor As ComboBox
    Friend WithEvents BtnStopTest As Button
    Friend WithEvents NumIdleInterval As NumericUpDown
    Friend WithEvents NumRunInterval As NumericUpDown
    Friend WithEvents NumStopInterval As NumericUpDown
    Friend WithEvents NumAlarmFInterval As NumericUpDown
    Friend WithEvents Lab_Run As Label
    Friend WithEvents Lab_Stop As Label
    Friend WithEvents Lab_emergency_stop As System.Windows.Forms.Label
    Friend WithEvents Lab_Auto_Stop As System.Windows.Forms.Label
    Friend WithEvents Cbo_EmergencyStopColor As System.Windows.Forms.ComboBox
    Friend WithEvents Cbo_AutoStopColor As System.Windows.Forms.ComboBox
    Friend WithEvents Cbo_EmergencyStopDisp As System.Windows.Forms.ComboBox
    Friend WithEvents Cbo_AutoStopDisp As System.Windows.Forms.ComboBox
    Friend WithEvents Cbo_EmergencyStopBuzzer As System.Windows.Forms.ComboBox
    Friend WithEvents Cbo_AutoStopBuzzer As System.Windows.Forms.ComboBox
    Friend WithEvents NumEmergencyStopInterval As System.Windows.Forms.NumericUpDown
    Friend WithEvents NumAutoStopInterval As System.Windows.Forms.NumericUpDown
    Friend WithEvents BtnEmergencyStopTest As System.Windows.Forms.Button
    Friend WithEvents BtnAutoStopTest As System.Windows.Forms.Button
End Class
