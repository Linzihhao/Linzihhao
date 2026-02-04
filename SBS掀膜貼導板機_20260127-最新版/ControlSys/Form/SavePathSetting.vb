
Public Class SavePathSetting
    Dim Schedule As Integer
    Private Sub SavePathSetting_Load(sender As Object, e As EventArgs) Handles MyBase.Load  '2022/05/04 Elliott
        Lbl_Now_ErrLogSavePath.Text = ReadINI("SavePath", "ErrLogSavePath", TempString, Filename)
        Lbl_Now_StepLogSavePath.Text = ReadINI("SavePath", "StepLogSavePath", TempString, Filename)
        Lbl_Now_UserLogSavePath.Text = ReadINI("SavePath", "UserLogSavePath", TempString, Filename)
        If Lbl_Now_ErrLogSavePath.Text = "Error" Then
            Lbl_Now_ErrLogSavePath.Text = AppPath
        End If
        If Lbl_Now_StepLogSavePath.Text = "Error" Then
            Lbl_Now_StepLogSavePath.Text = AppPath
        End If
        If Lbl_Now_UserLogSavePath.Text = "Error" Then
            Lbl_Now_UserLogSavePath.Text = AppPath
        End If
        For i As Integer = 0 To 24
            ComboBox1.Items.Add(i.ToString.PadLeft(2, "0"))
            ComboBox4.Items.Add(i.ToString.PadLeft(2, "0"))
            ComboBox7.Items.Add(i.ToString.PadLeft(2, "0"))
            ComboBox10.Items.Add(i.ToString.PadLeft(2, "0"))
            ComboBox13.Items.Add(i.ToString.PadLeft(2, "0"))
            ComboBox16.Items.Add(i.ToString.PadLeft(2, "0"))
        Next

        For i As Integer = 0 To 60
            ComboBox2.Items.Add(i.ToString.PadLeft(2, "0"))
            ComboBox3.Items.Add(i.ToString.PadLeft(2, "0"))
            ComboBox5.Items.Add(i.ToString.PadLeft(2, "0"))
            ComboBox6.Items.Add(i.ToString.PadLeft(2, "0"))
            ComboBox8.Items.Add(i.ToString.PadLeft(2, "0"))
            ComboBox9.Items.Add(i.ToString.PadLeft(2, "0"))
            ComboBox11.Items.Add(i.ToString.PadLeft(2, "0"))
            ComboBox12.Items.Add(i.ToString.PadLeft(2, "0"))
            ComboBox14.Items.Add(i.ToString.PadLeft(2, "0"))
            ComboBox15.Items.Add(i.ToString.PadLeft(2, "0"))
            ComboBox17.Items.Add(i.ToString.PadLeft(2, "0"))
            ComboBox18.Items.Add(i.ToString.PadLeft(2, "0"))
        Next
        For i As Integer = 1 To 6
            Dim combo As ComboBox = Me.GroupBox1.Controls("ComboBox" & i)
            combo.SelectedIndex = 0
        Next
        For i As Integer = 7 To 12
            Dim combo As ComboBox = Me.GroupBox2.Controls("ComboBox" & i)
            combo.SelectedIndex = 0
        Next
        For i As Integer = 13 To 18
            Dim combo As ComboBox = Me.GroupBox3.Controls("ComboBox" & i)
            combo.SelectedIndex = 0
        Next

    End Sub

    Private Sub SaveFileDialog1_FileOk(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles SaveFileDialog1.FileOk
        Me.Show()

    End Sub

    Private Sub BtnErrLogSavePath_Click(sender As Object, e As EventArgs) Handles BtnErrLogSavePath.Click
        FolderBrowserDialog1.ShowDialog()
        Lbl_Now_ErrLogSavePath.Text = FolderBrowserDialog1.SelectedPath
    End Sub
    Private Sub BtnStepLogSavePath_Click(sender As Object, e As EventArgs) Handles BtnStepLogSavePath.Click
        FolderBrowserDialog2.ShowDialog()
        Lbl_Now_StepLogSavePath.Text = FolderBrowserDialog2.SelectedPath
    End Sub
    Private Sub BtnUserLogSavePath_Click(sender As Object, e As EventArgs) Handles BtnUserLogSavePath.Click
        FolderBrowserDialog3.ShowDialog()
        Lbl_Now_UserLogSavePath.Text = FolderBrowserDialog3.SelectedPath
    End Sub

    Private Sub Btn_Exit_Click(sender As Object, e As EventArgs) Handles Btn_Exit.Click, Btn_Exit1.Click, Btn_Exit2.Click
        Me.Close()
    End Sub

    Private Sub Btn_ErrLogSave_Click(sender As Object, e As EventArgs) Handles Btn_ErrLogSave.Click
        If Lbl_Now_ErrLogSavePath.Text <> "" Then
            If MessageBox.Show("是否確定設置" & Lbl_Now_ErrLogSavePath.Text & "為新儲存路徑?", "提示視窗", MessageBoxButtons.YesNo, MessageBoxIcon.Information) = Windows.Forms.DialogResult.Yes Then
                WriteINI("SavePath", "ErrLogSavePath", FolderBrowserDialog1.SelectedPath, Filename)
                ErrLogSavePath = FolderBrowserDialog1.SelectedPath
                'SavePath = ReadINI("SavePath", "SavePath", TempString, Filename)
                CreatFolder()
            End If
        End If
    End Sub
    Private Sub Btn_StepLogSave_Click(sender As Object, e As EventArgs) Handles Btn_StepLogSave.Click
        If Lbl_Now_StepLogSavePath.Text <> "" Then
            If MessageBox.Show("是否確定設置" & Lbl_Now_StepLogSavePath.Text & "為新儲存路徑?", "提示視窗", MessageBoxButtons.YesNo, MessageBoxIcon.Information) = Windows.Forms.DialogResult.Yes Then
                WriteINI("SavePath", "StepLogSavePath", FolderBrowserDialog2.SelectedPath, Filename)
                StepLogSavePath = FolderBrowserDialog2.SelectedPath
                'SavePath = ReadINI("SavePath", "SavePath", TempString, Filename)
                CreatFolder()
            End If
        End If
    End Sub

    Private Sub Btn_UserLogSave_Click(sender As Object, e As EventArgs) Handles Btn_UserLogSave.Click
        If Lbl_Now_UserLogSavePath.Text <> "" Then
            If MessageBox.Show("是否確定設置" & Lbl_Now_UserLogSavePath.Text & "為新儲存路徑?", "提示視窗", MessageBoxButtons.YesNo, MessageBoxIcon.Information) = Windows.Forms.DialogResult.Yes Then
                WriteINI("SavePath", "UserLogSavePath", FolderBrowserDialog3.SelectedPath, Filename)
                UserLogSavePath = FolderBrowserDialog3.SelectedPath
                'SavePath = ReadINI("SavePath", "SavePath", TempString, Filename)
                CreatFolder()
            End If
        End If
    End Sub

    Private Sub btn_DayShift_Click(sender As Object, e As EventArgs) Handles btn_DayShift.Click
        Dim DayShiftBeg, DayShiftEnd As String
        Dim col As String = ":"
        If ComboBox4.SelectedItem < ComboBox1.SelectedItem Then
            MsgBox("結束時間早於開始時間!", MsgBoxStyle.OkOnly, "警告!")
        ElseIf ComboBox4.SelectedItem = ComboBox1.SelectedItem And ComboBox5.SelectedItem < ComboBox2.SelectedItem Then
            MsgBox("結束時間早於開始時間!", MsgBoxStyle.OkOnly, "警告!")
        ElseIf ComboBox4.SelectedItem = ComboBox1.SelectedItem And ComboBox5.SelectedItem = ComboBox2.SelectedItem And ComboBox6.SelectedItem < ComboBox3.SelectedItem Then
            MsgBox("結束時間早於開始時間!", MsgBoxStyle.OkOnly, "警告!")
        Else
            DayShiftBeg = ComboBox1.SelectedItem & col & ComboBox2.SelectedItem & col & ComboBox3.SelectedItem
            DayShiftEnd = ComboBox4.SelectedItem & col & ComboBox5.SelectedItem & col & ComboBox6.SelectedItem
            WriteINI("ActivationTime", "DayShiftBeg", DayShiftBeg, Filename)
            WriteINI("ActivationTime", "DayShiftEnd", DayShiftEnd, Filename)
            'Schedule = NumericUpDown1.Value
            'WriteINI("ActivationTime", "Schedule", Schedule, Filename)
            MsgBox("早班時間寫入完成!", MsgBoxStyle.OkOnly, "提醒!")
        End If
    End Sub

    Private Sub btn_AfterNoon_Click(sender As Object, e As EventArgs) Handles btn_AfterNoon.Click
        Dim AfternoonBeg, AfternoonEnd As String
        Dim col As String = ":"
        If ComboBox10.SelectedItem < ComboBox7.SelectedItem Then
            MsgBox("結束時間早於開始時間!", MsgBoxStyle.OkOnly, "警告!")
        ElseIf ComboBox10.SelectedItem = ComboBox7.SelectedItem And ComboBox11.SelectedItem < ComboBox8.SelectedItem Then
            MsgBox("結束時間早於開始時間!", MsgBoxStyle.OkOnly, "警告!")
        ElseIf ComboBox10.SelectedItem = ComboBox7.SelectedItem And ComboBox11.SelectedItem < ComboBox8.SelectedItem And ComboBox12.SelectedItem < ComboBox9.SelectedItem Then
            MsgBox("結束時間早於開始時間!", MsgBoxStyle.OkOnly, "警告!")
        Else
            AfternoonBeg = ComboBox7.SelectedItem & col & ComboBox8.SelectedItem & col & ComboBox9.SelectedItem
            AfternoonEnd = ComboBox10.SelectedItem & col & ComboBox11.SelectedItem & col & ComboBox12.SelectedItem
            WriteINI("ActivationTime", "AfternoonBeg", AfternoonBeg, Filename)
            WriteINI("ActivationTime", "AfternoonEnd", AfternoonEnd, Filename)
            'Schedule = NumericUpDown1.Value
            'WriteINI("ActivationTime", "Schedule", Schedule, Filename)
            MsgBox("中班時間寫入完成!", MsgBoxStyle.OkOnly, "提醒!")
        End If
    End Sub

    Private Sub btn_NightShift_Click(sender As Object, e As EventArgs) Handles btn_NightShift.Click
        Dim NightShiftBeg, NightShiftEnd As String
        Dim col As String = ":"
        If ComboBox16.SelectedItem < ComboBox13.SelectedItem Then
            MsgBox("結束時間早於開始時間!", MsgBoxStyle.OkOnly, "警告!")
        ElseIf ComboBox16.SelectedItem = ComboBox13.SelectedItem And ComboBox17.SelectedItem < ComboBox14.SelectedItem Then
            MsgBox("結束時間早於開始時間!", MsgBoxStyle.OkOnly, "警告!")
        ElseIf ComboBox16.SelectedItem = ComboBox13.SelectedItem And ComboBox17.SelectedItem < ComboBox14.SelectedItem And ComboBox18.SelectedItem < ComboBox15.SelectedItem Then
            MsgBox("結束時間早於開始時間!", MsgBoxStyle.OkOnly, "警告!")
        Else
            NightShiftBeg = ComboBox13.SelectedItem & col & ComboBox14.SelectedItem & col & ComboBox15.SelectedItem
            NightShiftEnd = ComboBox16.SelectedItem & col & ComboBox17.SelectedItem & col & ComboBox18.SelectedItem
            WriteINI("ActivationTime", "NightShiftBeg", NightShiftBeg, Filename)
            WriteINI("ActivationTime", "NightShiftEnd", NightShiftEnd, Filename)
            'Schedule = NumericUpDown1.Value
            'WriteINI("ActivationTime", "Schedule", Schedule, Filename)
            MsgBox("晚班時間寫入完成!", MsgBoxStyle.OkOnly, "提醒!")
        End If
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        Select Case NumericUpDown1.Value
            Case 1
                GroupBox2.Enabled = False
                GroupBox3.Enabled = False
                btn_AfterNoon.Enabled = False
                btn_NightShift.Enabled = False
            Case 2
                GroupBox2.Enabled = True
                GroupBox3.Enabled = False
                btn_AfterNoon.Enabled = True
                btn_NightShift.Enabled = False
            Case 3
                GroupBox2.Enabled = True
                GroupBox3.Enabled = True
                btn_AfterNoon.Enabled = True
                btn_NightShift.Enabled = True
        End Select
    End Sub

    Private Sub ComboBox1_SelectedValueChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedValueChanged

    End Sub

    Private Sub ComboBox4_SelectedValueChanged(sender As Object, e As EventArgs) Handles ComboBox4.SelectedValueChanged
        'If ComboBox4.SelectedItem < ComboBox1.SelectedItem Then
        '    MsgBox("結束時間早於開始時間!", MsgBoxStyle.OkOnly, "警告!")
        'ElseIf ComboBox4.SelectedItem = ComboBox1.SelectedItem And ComboBox5.SelectedItem < ComboBox2.SelectedItem Then
        '    MsgBox("結束時間早於開始時間!", MsgBoxStyle.OkOnly, "警告!")
        'End If
    End Sub

    Private Sub ComboBox4_TextChanged(sender As Object, e As EventArgs) Handles ComboBox4.TextChanged
        
    End Sub

    Private Sub ComboBox4_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox4.SelectedIndexChanged

    End Sub

    Private Sub ComboBox5_SelectedValueChanged(sender As Object, e As EventArgs) Handles ComboBox5.SelectedValueChanged
        'If ComboBox4.SelectedItem = ComboBox1.SelectedItem And ComboBox5.SelectedItem < ComboBox2.SelectedItem Then
        '    MsgBox("結束時間早於開始時間!", MsgBoxStyle.OkOnly, "警告!")
        'End If
    End Sub

    
End Class