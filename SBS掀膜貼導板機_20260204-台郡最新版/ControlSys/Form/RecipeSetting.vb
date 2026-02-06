Imports System.IO
Imports System.Collections
Imports System.Text

Public Class RecipeSetting
    Dim Alpha As New AlphaParameters
    Dim fileName As String
    Dim RecipeArray(6) As String
    Dim RecipeSettingShownState As Boolean
    Dim Bypass As Boolean '2023/05/04 Elliott
    Private AllFiles As New List(Of FileInfo)
    Private Sub RecipeSetting_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        '2026/01/27 Elliott
        Select Case UserPermission
            Case 0, 2, 3
                GroupBox1.Enabled = False
                btn_Add.Enabled = False
                btn_Save.Enabled = False
                btn_Delete.Enabled = False

            Case 4
                NumericUpDown6.Enabled = False
                NumericUpDown3.Enabled = False
                NumericUpDown4.Enabled = False
                NumericUpDown5.Enabled = False
                NumericUpDown7.Enabled = False
                GroupBox1.Enabled = True
                btn_Add.Enabled = True
                btn_Save.Enabled = True
                btn_Delete.Enabled = True

            Case Else
                NumericUpDown6.Enabled = True
                NumericUpDown3.Enabled = True
                NumericUpDown4.Enabled = True
                NumericUpDown5.Enabled = True
                NumericUpDown7.Enabled = True
                GroupBox1.Enabled = True
                btn_Add.Enabled = True
                btn_Save.Enabled = True
                btn_Delete.Enabled = True
        End Select
        '2026/01/27 Elliott Mark
        'If UserPermission = 3 Or UserPermission = 0 Then
        '    txtName.Enabled = False
        '    NumericUpDown1.Enabled = False
        '    CB_RecipeWidth.Enabled = False
        '    CB_GuideWidth.Enabled = False
        '    CB_GuideLength.Enabled = False
        '    NumericUpDown3.Enabled = False
        '    NumericUpDown4.Enabled = False
        '    NumericUpDown5.Enabled = False
        '    NumericUpDown6.Enabled = False
        '    NumericUpDown7.Enabled = False
        '    btn_Add.Enabled = False
        '    btn_Save.Enabled = False
        '    btn_Delete.Enabled = False
        'Else
        '    txtName.Enabled = True
        '    NumericUpDown1.Enabled = True
        '    CB_RecipeWidth.Enabled = True
        '    CB_GuideWidth.Enabled = True
        '    CB_GuideLength.Enabled = True
        '    NumericUpDown3.Enabled = True
        '    NumericUpDown4.Enabled = True
        '    NumericUpDown6.Enabled = True
        '    NumericUpDown7.Enabled = True
        '    btn_Add.Enabled = True
        '    btn_Save.Enabled = True
        '    btn_Delete.Enabled = True
        'End If
        Dim d As New DirectoryInfo(AppPath & "\Parameter\")
        Dim a() As FileInfo = d.GetFiles

        AllFiles.Clear()        '2026/01/27 Elliott
        ListBox1.Items.Clear()
        For i As Integer = 0 To a.Length - 1
            AllFiles.Add(a(i)) ' 備份到全域清單        '2026/01/27 Elliott
            ListBox1.Items.Add(a(i))
        Next
        RecipeSettingShownState = True
        Timer1.Start()
        'NumericUpDown4.Value = NumericUpDown7.Value - NumericUpDown6.Value
    End Sub

    Private Sub GetFileListData(ByVal fileName As String)
        Dim A1ClapBoard, Lift_Mylar, GClapBoard As Boolean
        Dim TapeSize, ClapBoard_Color As String
        If fileName = Nothing Then Exit Sub
        Dim name() As String
        name = fileName.Split(".")
        txtName.Text = name(0)

        NumericUpDown1.Value = ReadINI("Recipe", "Recipelength", TempString, AppPath & "\Parameter\" & fileName)
        CB_GuideLength.Text = ReadINI("Recipe", "Guidelength", TempString, AppPath & "\Parameter\" & fileName)
        NumericUpDown3.Value = ReadINI("Recipe", "TapePart", TempString, AppPath & "\Parameter\" & fileName)
        NumericUpDown4.Value = ReadINI("Recipe", "TapeLength", TempString, AppPath & "\Parameter\" & fileName)
        NumericUpDown5.Value = ReadINI("Recipe", "TapeGap", TempString, AppPath & "\Parameter\" & fileName)
        NumericUpDown6.Value = ReadINI("Recipe", "TapeStart", TempString, AppPath & "\Parameter\" & fileName)
        NumericUpDown7.Value = ReadINI("Recipe", "TapeEnd", TempString, AppPath & "\Parameter\" & fileName)
        CB_RecipeWidth.Text = ReadINI("Recipe", "RecipeWidth", TempString, AppPath & "\Parameter\" & fileName)
        CB_GuideWidth.Text = ReadINI("Recipe", "GuideWidth", TempString, AppPath & "\Parameter\" & fileName)
        A1ClapBoard = ReadINI("Recipe", "A1ClapBoard", TempString, AppPath & "\Parameter\" & fileName)
        Lift_Mylar = ReadINI("Recipe", "Lift_Mylar", TempString, AppPath & "\Parameter\" & fileName)
        TapeSize = ReadINI("Recipe", "TapeSize", TempString, AppPath & "\Parameter\" & fileName)
        'Exposure = ReadINI("Recipe", "Exposure", TempString, AppPath & "\Parameter\" & fileName)
        ClapBoard_Color = ReadINI("Recipe", "ClapBoard_Color", TempString, AppPath & "\Parameter\" & fileName)
        GClapBoard = ReadINI("Recipe", "GClapBoard", TempString, AppPath & "\Parameter\" & fileName)
        NumericUpDown8.Value = ReadINI("Recipe", "Weight", TempString, AppPath & "\Parameter\" & fileName)
        If A1ClapBoard = True Then
            Chb_A1ClapBoard.Checked = True
            Chb_A1NoClapBoard.Checked = False
        Else
            Chb_A1ClapBoard.Checked = False
            Chb_A1NoClapBoard.Checked = True
        End If
        If Lift_Mylar = True Then
            ChB_Lift_Mylar.Checked = True
            ChB_NoLift_Mylar.Checked = False
        Else
            ChB_Lift_Mylar.Checked = False
            ChB_NoLift_Mylar.Checked = True
        End If

        If TapeSize = "7" Then
            Chb_7mmTape.Checked = True
        Else
            Chb_10mmTape.Checked = True
        End If

        'If Exposure = True Then
        '    Chb_exposed.Checked = True
        'Else
        '    Chb_Unexposed.Checked = True
        'End If

        If GClapBoard = True Then
            Chb_GClapBoard.Checked = True
        Else
            Chb_GClapBoard.Checked = False
        End If
        Select Case ClapBoard_Color
            Case "Green"
                Cbo_ClapBoard_Color.SelectedIndex = 0
            Case "Pink"
                Cbo_ClapBoard_Color.SelectedIndex = 1
            Case "White"
                Cbo_ClapBoard_Color.SelectedIndex = 2
            Case "Blue"
                Cbo_ClapBoard_Color.SelectedIndex = 3
        End Select
    End Sub

    Private Sub ListBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ListBox1.SelectedIndexChanged
        Dim SelectName As String = ""
        SelectName = ListBox1.Text.ToString
        'NumericUpDown1.Value = NumericUpDown1.Minimum
        'CB_GuideLength.Text = ""
        'NumericUpDown3.Value = 0
        'NumericUpDown4.Value = 0
        'NumericUpDown5.Value = 0
        'NumericUpDown6.Value = 0
        'NumericUpDown7.Value = 0
        'CB_RecipeWidth.Text = ""
        'CB_GuideWidth.Text = ""
        GetFileListData(SelectName)


    End Sub

    Private Sub btn_Add_Click(sender As Object, e As EventArgs) Handles btn_Add.Click

        Try
            If NumericUpDown6.Value + (NumericUpDown3.Value * NumericUpDown4.Value) + ((NumericUpDown3.Value - 1) * NumericUpDown5.Value) <= CB_GuideLength.Text - 10 Then
                fileName = txtName.Text
                If fileName = "" Then
                    MessageBox.Show("請輸入參數名稱!!...", "Error Messagr...", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Exit Sub
                End If
                If Dir(AppPath & "\Parameter\" & fileName & ".ini", 0) <> "" Then
                    MessageBox.Show("參數名稱重複!!...", "Error Messagr...", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Exit Sub

                End If

                WriteINI("Recipe", "Recipelength", NumericUpDown1.Value, AppPath & "\Parameter\" & fileName & ".ini")
                WriteINI("Recipe", "RecipeWidth", CB_RecipeWidth.Text, AppPath & "\Parameter\" & fileName & ".ini")
                WriteINI("Recipe", "Guidelength", CB_GuideLength.Text, AppPath & "\Parameter\" & fileName & ".ini")
                WriteINI("Recipe", "GuideWidth", CB_GuideWidth.Text, AppPath & "\Parameter\" & fileName & ".ini")
                WriteINI("Recipe", "TapePart", NumericUpDown3.Value, AppPath & "\Parameter\" & fileName & ".ini")
                WriteINI("Recipe", "TapeLength", NumericUpDown4.Value, AppPath & "\Parameter\" & fileName & ".ini")
                WriteINI("Recipe", "TapeGap", NumericUpDown5.Value, AppPath & "\Parameter\" & fileName & ".ini")
                WriteINI("Recipe", "TapeStart", NumericUpDown6.Value, AppPath & "\Parameter\" & fileName & ".ini")
                WriteINI("Recipe", "TapeEnd", NumericUpDown7.Value, AppPath & "\Parameter\" & fileName & ".ini")
                WriteINI("Recipe", "A1ClapBoard", Chb_A1ClapBoard.Checked, AppPath & "\Parameter\" & fileName & ".ini")
                WriteINI("Recipe", "Lift_Mylar", ChB_Lift_Mylar.Checked, AppPath & "\Parameter\" & fileName & ".ini")
                WriteINI("Recipe", "GClapBoard", Chb_GClapBoard.Checked, AppPath & "\Parameter\" & fileName & ".ini")
                WriteINI("Recipe", "Weight", NumericUpDown2.Value, AppPath & "\Parameter\" & fileName & ".ini")
                If Chb_7mmTape.Checked = True Then
                    WriteINI("Recipe", "TapeSize", "7", AppPath & "\Parameter\" & fileName & ".ini")
                Else
                    WriteINI("Recipe", "TapeSize", "10", AppPath & "\Parameter\" & fileName & ".ini")
                End If
                'WriteINI("Recipe", "Exposure", Chb_exposed.Checked, AppPath & "\Parameter\" & fileName & ".ini")

                Dim d As New DirectoryInfo(AppPath & "\Parameter\")
                Dim a() As FileInfo = d.GetFiles

                ListBox1.Items.Clear()
                For i As Integer = 0 To a.Length - 1
                    ListBox1.Items.Add(a(i))
                Next
                'Select Case Cbo_ClapBoard_Color.SelectedItem
                '    Case "綠色"
                '        WriteINI("Recipe", "ClapBoard_Color", "Green", AppPath & "\Parameter\" & fileName & ".ini")
                '    Case "粉色"
                '        WriteINI("Recipe", "ClapBoard_Color", "Pink", AppPath & "\Parameter\" & fileName & ".ini")
                '    Case "白色"
                '        WriteINI("Recipe", "ClapBoard_Color", "White", AppPath & "\Parameter\" & fileName & ".ini")
                '    Case "藍色"
                '        WriteINI("Recipe", "ClapBoard_Color", "Blue", AppPath & "\Parameter\" & fileName & ".ini")
                'End Select
            Else
                MessageBox.Show("計算結果超出導板長度，請重新設定!", MsgBoxText(LangIndex, 1), MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        Catch ex As Exception

        End Try


    End Sub

    Private Sub btn_Save_Click(sender As Object, e As EventArgs) Handles btn_Save.Click


        Try
            If NumericUpDown6.Value + (NumericUpDown3.Value * NumericUpDown4.Value) + ((NumericUpDown3.Value - 1) * NumericUpDown5.Value) <= CB_GuideLength.Text - 10 Then
                fileName = txtName.Text
                If fileName = "" Then
                    MessageBox.Show("請輸入參數名稱!!...", "Error Messagr...", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Exit Sub
                End If
                If Dir(AppPath & "\Parameter\" & fileName & ".ini", 0) = "" Then
                    MessageBox.Show("未建立此參數名稱!!...", "Error Messagr...", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Exit Sub
                Else
                    WriteINI("Recipe", "Recipelength", NumericUpDown1.Value, AppPath & "\Parameter\" & fileName & ".ini")
                    WriteINI("Recipe", "Guidelength", CB_GuideLength.Text, AppPath & "\Parameter\" & fileName & ".ini")
                    WriteINI("Recipe", "TapePart", NumericUpDown3.Value, AppPath & "\Parameter\" & fileName & ".ini")
                    WriteINI("Recipe", "TapeLength", NumericUpDown4.Value, AppPath & "\Parameter\" & fileName & ".ini")
                    WriteINI("Recipe", "TapeGap", NumericUpDown5.Value, AppPath & "\Parameter\" & fileName & ".ini")
                    WriteINI("Recipe", "TapeStart", NumericUpDown6.Value, AppPath & "\Parameter\" & fileName & ".ini")
                    WriteINI("Recipe", "TapeEnd", NumericUpDown7.Value, AppPath & "\Parameter\" & fileName & ".ini")
                    WriteINI("Recipe", "RecipeWidth", CB_RecipeWidth.Text, AppPath & "\Parameter\" & fileName & ".ini")
                    WriteINI("Recipe", "GuideWidth", CB_GuideWidth.Text, AppPath & "\Parameter\" & fileName & ".ini")
                    WriteINI("Recipe", "A1ClapBoard", Chb_A1ClapBoard.Checked, AppPath & "\Parameter\" & fileName & ".ini")
                    WriteINI("Recipe", "Lift_Mylar", ChB_Lift_Mylar.Checked, AppPath & "\Parameter\" & fileName & ".ini")
                    WriteINI("Recipe", "GClapBoard", Chb_GClapBoard.Checked, AppPath & "\Parameter\" & fileName & ".ini")
                    WriteINI("Recipe", "Weight", NumericUpDown8.Value, AppPath & "\Parameter\" & fileName & ".ini")
                    If Chb_7mmTape.Checked = True Then
                        WriteINI("Recipe", "TapeSize", "7", AppPath & "\Parameter\" & fileName & ".ini")
                    Else
                        WriteINI("Recipe", "TapeSize", "10", AppPath & "\Parameter\" & fileName & ".ini")
                    End If
                    'WriteINI("Recipe", "Exposure", Chb_exposed.Checked, AppPath & "\Parameter\" & fileName & ".ini")
                    Dim d As New DirectoryInfo(AppPath & "\Parameter\")
                    Dim a() As FileInfo = d.GetFiles

                    ListBox1.Items.Clear()
                    For i As Integer = 0 To a.Length - 1
                        ListBox1.Items.Add(a(i))
                    Next
                    'Select Case Cbo_ClapBoard_Color.SelectedItem
                    '    Case "綠色"
                    '        WriteINI("Recipe", "ClapBoard_Color", "Green", AppPath & "\Parameter\" & fileName & ".ini")
                    '    Case "粉色"
                    '        WriteINI("Recipe", "ClapBoard_Color", "Pink", AppPath & "\Parameter\" & fileName & ".ini")
                    '    Case "白色"
                    '        WriteINI("Recipe", "ClapBoard_Color", "White", AppPath & "\Parameter\" & fileName & ".ini")
                    '    Case "藍色"
                    '        WriteINI("Recipe", "ClapBoard_Color", "Blue", AppPath & "\Parameter\" & fileName & ".ini")
                    'End Select
                End If
            Else
                MessageBox.Show("計算結果超出導板長度，請重新設定!", MsgBoxText(LangIndex, 1), MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub btn_Delete_Click(sender As Object, e As EventArgs) Handles btn_Delete.Click
        Dim bufString As String

        Try
            bufString = txtName.Text
            If MessageBox.Show("確定刪除" & txtName.Text & ".ini ?", "Delete Message...", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.Yes Then
                If bufString = "22" Then
                    MessageBox.Show("請勿刪除此檔案" & txtName.Text & ".ini", "Delete Message...", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Else
                    Kill(AppPath & "\Parameter\" & bufString & ".ini")
                    Dim d As New DirectoryInfo(AppPath & "\Parameter") '2022/04/26
                    Dim a() As FileInfo = d.GetFiles
                    ListBox1.Items.Clear()
                    For i As Integer = 0 To a.Length - 1
                        ListBox1.Items.Add(a(i))
                    Next

                End If
            Else
                Exit Sub
            End If
        Catch ex As Exception
            MessageBox.Show("執行過程錯誤，請重試或是通知工程人員處理!" & ControlChars.CrLf & "Error Message: " & ex.Message, "Error Message...", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub


    Private Sub NumericUpDown1_ValueChanged(sender As Object, e As EventArgs) Handles NumericUpDown1.ValueChanged



    End Sub

    Private Sub CB_RecipeWidth_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CB_RecipeWidth.SelectedIndexChanged
        If CB_RecipeWidth.Text = "250" Then
            CB_GuideLength.Text = "250"
            'NumericUpDown7.Maximum = 250
        Else
            CB_GuideLength.Text = "270"
            'NumericUpDown7.Maximum = 270

        End If
        '2026/02/04 Elliott Mark
        'NumericUpDown7.Value = CB_RecipeWidth.Text - 10 '2022/06/15 Elliott
        'If NumericUpDown3.Value = "2" Then '2022/07/26 Elliott
        '    NumericUpDown4.Value = ((NumericUpDown7.Value - NumericUpDown6.Value) - NumericUpDown5.Value) / 2
        'ElseIf NumericUpDown3.Value = "3" Then
        '    NumericUpDown4.Value = ((NumericUpDown7.Value - NumericUpDown6.Value) - 2 * NumericUpDown5.Value) / 3
        'Else
        '    NumericUpDown4.Value = NumericUpDown7.Value - NumericUpDown6.Value
        'End If

    End Sub
    '2022/06/16 Elliott
    Private Sub Btn_Exit_Click(sender As Object, e As EventArgs) Handles Btn_Exit.Click
        If PDData.RecipeID = Nothing Then
            If MessageBox.Show("尚未選擇參數，是否確定離開此頁面?", MsgBoxText(LangIndex, 1), MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = Windows.Forms.DialogResult.Yes Then
                Me.Close()
            End If
        Else
            Me.Close()
        End If
    End Sub
    '2022/06/16 Elliott
    Private Sub Btn_OK_Click(sender As Object, e As EventArgs) Handles Btn_OK.Click
        If MessageBox.Show("是否確定使用此參數?", "提示視窗", MessageBoxButtons.YesNo, MessageBoxIcon.Information) = Windows.Forms.DialogResult.Yes Then
            'If NumericUpDown8.Value <> 0 And NumericUpDown2.Value <> 0 And NumericUpDown2.Value = NumericUpDown8.Value Or Bypass = True Then
            '2026/01/29 Elliott Mark
            'If NumericUpDown8.Value <> 0 And NumericUpDown2.Value <> 0 Or Bypass = True Then
            '2026/01/29 Elliott
            If NumericUpDown8.Value <> 0 Or Bypass = True Then
                PDData.RecipeID = txtName.Text
                PDData.RecipeLength = NumericUpDown1.Value
                PDData.RecipeWidth = CB_RecipeWidth.Text
                PDData.GuideLength = CB_GuideLength.Text
                PDData.GuideWidth = CB_GuideWidth.Text
                PDData.TapePart = NumericUpDown3.Value
                PDData.TapeGap = NumericUpDown5.Value
                PDData.TapeLength = NumericUpDown4.Value
                PDData.TapeEnd = NumericUpDown7.Value
                PDData.TapeStart = NumericUpDown6.Value


                Mainform.ShowUserLogDGView_AddData(Mainform.DataGridView10, Mainform.ToolStriplblUser.Text & "," & MsgBoxText(LangIndex, 88) & txtName.Text & ".ini" & "," & Now)
                If Chb_A1ClapBoard.Checked = True Then
                    FuncFlag.A1ClapBoardMode = 1
                Else
                    FuncFlag.A1ClapBoardMode = 0
                End If
                If ChB_Lift_Mylar.Checked = True Then
                    FuncFlag.Lift_Mylar = 1
                Else
                    FuncFlag.Lift_Mylar = 0
                End If
                PDData.A1ClapBoard = FuncFlag.A1ClapBoardMode
                PDData.Lift_Mylar = FuncFlag.Lift_Mylar
                If Chb_7mmTape.Checked = True Then
                    PDData.TapeSize = 7
                Else
                    PDData.TapeSize = 10
                End If
                'If Chb_exposed.Checked = True Then
                '    PDData.Exposure = True
                'Else
                '    PDData.Exposure = False
                'End If
                If Chb_GClapBoard.Checked = True Then
                    FuncFlag.GClapBoardMode = 1
                Else
                    FuncFlag.GClapBoardMode = 0
                End If
                PDData.GClapBoard = FuncFlag.GClapBoardMode
                'Select Case Cbo_ClapBoard_Color.SelectedItem
                '    Case "綠色"
                '        SetOffline()
                '        Read()
                '        SetJob("01")
                '        Read()
                '        SetOnline()
                '        Read()
                '        PDData.ClapBoard_Color = "Green"
                '    Case "粉色"
                '        SetOffline()
                '        Read()
                '        SetJob("02")
                '        Read()
                '        SetOnline()
                '        Read()
                '        PDData.ClapBoard_Color = "Pink"
                '    Case "白色"
                '        SetOffline()
                '        Read()
                '        SetJob("03")
                '        Read()
                '        SetOnline()
                '        Read()
                '        PDData.ClapBoard_Color = "White"
                '    Case "藍色"
                '        SetOffline()
                '        Read()
                '        SetJob("04")
                '        Read()
                '        SetOnline()
                '        Read()
                '        PDData.ClapBoard_Color = "Blue"
                'End Select
                Mainform.TabMsg1.SelectedIndex = 1
                If Bypass = True Then
                    PDData.RecipeWeight = NumericUpDown8.Value
                Else
                    PDData.RecipeWeight = NumericUpDown2.Value
                End If

                Bypass = False


                Me.Close()
            Else
                MessageBox.Show("請先測量單張重量!", "提示視窗", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
            End If

        End If


    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CB_GuideLength.SelectedIndexChanged
        If CB_GuideLength.Text = "250" Then
            CB_RecipeWidth.Text = "250"
            '    CB_GuideWidth.Text = "70"
        Else
            CB_RecipeWidth.Text = "270"
            'CB_GuideWidth.Text = "100"
        End If
        '2026/02/04 Elliott Mark
        'If NumericUpDown3.Value = "2" Then '2022/07/26 Elliott
        '    NumericUpDown4.Value = ((NumericUpDown7.Value - NumericUpDown6.Value) - NumericUpDown5.Value) / 2
        'ElseIf NumericUpDown3.Value = "3" Then
        '    NumericUpDown4.Value = ((NumericUpDown7.Value - NumericUpDown6.Value) - 2 * NumericUpDown5.Value) / 3
        'Else
        '    NumericUpDown4.Value = NumericUpDown7.Value - NumericUpDown6.Value
        'End If
    End Sub

    Private Sub ComboBox2_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CB_GuideWidth.SelectedIndexChanged
        'If CB_GuideWidth.Text = "70" Then
        '    CB_GuideLength.Text = "250"
        'Else
        '    CB_GuideLength.Text = "270"
        'End If
    End Sub

    Private Sub NumericUpDown3_ValueChanged(sender As Object, e As EventArgs) Handles NumericUpDown3.ValueChanged
        If NumericUpDown3.Value <> "1" Then
            NumericUpDown5.Enabled = True
        Else
            NumericUpDown5.Enabled = False
            NumericUpDown5.Value = 0
        End If
        '2026/02/04 Elliott Mark
        'If NumericUpDown3.Value = "2" Then '2022/07/26 Elliott
        '    NumericUpDown4.Value = ((NumericUpDown7.Value - NumericUpDown6.Value) - NumericUpDown5.Value) / 2
        'ElseIf NumericUpDown3.Value = "3" Then
        '    NumericUpDown4.Value = ((NumericUpDown7.Value - NumericUpDown6.Value) - 2 * NumericUpDown5.Value) / 3
        'Else
        '    NumericUpDown4.Value = NumericUpDown7.Value - NumericUpDown6.Value
        'End If
    End Sub

    Private Sub NumericUpDown5_ValueChanged(sender As Object, e As EventArgs) Handles NumericUpDown5.ValueChanged
        'Dim sum As Integer = NumericUpDown6.Value + (NumericUpDown3.Value * NumericUpDown4.Value) + (NumericUpDown3.Value - 1) * NumericUpDown5.Value
        'If sum > CB_GuideLength.Text Then
        '    NumericUpDown5.Value = 0
        '    Exit Sub
        'End If
        'If NumericUpDown3.Value = "2" Then
        '    'NumericUpDown7.Value = NumericUpDown6.Value + (2 * NumericUpDown4.Value) + NumericUpDown5.Value
        '    NumericUpDown4.Value = ((NumericUpDown7.Value - 10) - ((NumericUpDown3.Value - 1) * NumericUpDown5.Value)) / NumericUpDown3.Value
        'ElseIf NumericUpDown3.Value = "3" Then
        '    'NumericUpDown7.Value = NumericUpDown6.Value + (3 * NumericUpDown4.Value) + (2 * NumericUpDown5.Value)
        '    NumericUpDown4.Value = ((NumericUpDown7.Value - 10) - ((NumericUpDown3.Value - 1) * NumericUpDown5.Value)) / NumericUpDown3.Value
        'Else
        '    NumericUpDown7.Value = NumericUpDown6.Value + NumericUpDown4.Value
        'End If

    End Sub

    Private Sub NumericUpDown1_Click(sender As Object, e As EventArgs) Handles NumericUpDown1.Click
        'bufTextbox = sender
        'Alpha.FormName = MsgBoxText(LangIndex, 76)
        'Dim s1 As String = Alpha.AlphaPadInput

        'If s1 < 250 Or s1 > 450 Then
        '    NumericUpDown1.Value = 250
        'Else
        '    NumericUpDown1.Value = s1
        'End If
    End Sub


    Private Sub NumericUpDown6_ValueChanged(sender As Object, e As EventArgs) Handles NumericUpDown6.ValueChanged
        'If NumericUpDown3.Value = "2" Then
        '    NumericUpDown4.Value = ((NumericUpDown7.Value - NumericUpDown6.Value) - NumericUpDown5.Value) / 2
        'ElseIf NumericUpDown3.Value = "3" Then
        '    NumericUpDown4.Value = ((NumericUpDown7.Value - NumericUpDown6.Value) - 2 * NumericUpDown5.Value) / 3
        'Else
        '    NumericUpDown4.Value = NumericUpDown7.Value - NumericUpDown6.Value
        'End If
        'If NumericUpDown3.Value = "2" Then
        '    NumericUpDown7.Value = NumericUpDown6.Value + (2 * NumericUpDown4.Value) + NumericUpDown5.Value
        'ElseIf NumericUpDown3.Value = "3" Then
        '    NumericUpDown7.Value = NumericUpDown6.Value + (3 * NumericUpDown4.Value) + (2 * NumericUpDown5.Value)
        'Else
        '    NumericUpDown7.Value = NumericUpDown6.Value + NumericUpDown4.Value
        'End If
    End Sub

    Private Sub Chb_A1ClapBoard_CheckedChanged(sender As Object, e As EventArgs) Handles Chb_A1ClapBoard.CheckedChanged
        'If RecipeSettingShownState = True Then
        '    If Chb_A1ClapBoard.Checked = True Then
        '        'Chb_A1NoClapBoard.Checked = False
        '        ChB_Lift_Mylar.Checked = False
        '        Chb_GClapBoard.Checked = True
        '    Else
        '        Chb_GClapBoard.Checked = False
        '        'Chb_A1NoClapBoard.Checked = True
        '    End If
        'End If
    End Sub

    Private Sub Chb_A1NoClapBoard_CheckedChanged(sender As Object, e As EventArgs) Handles Chb_A1NoClapBoard.CheckedChanged
        Chb_A1NoClapBoard.Checked = True
        'If RecipeSettingShownState = True Then
        '    If Chb_A1NoClapBoard.Checked = True Then
        '        Chb_A1ClapBoard.Checked = False
        '    Else
        '        Chb_A1ClapBoard.Checked = True
        '    End If
        'End If
    End Sub

    Private Sub ChB_Lift_Mylar_CheckedChanged(sender As Object, e As EventArgs) Handles ChB_Lift_Mylar.CheckedChanged
        ChB_Lift_Mylar.Checked = True
        'If RecipeSettingShownState = True Then
        '    If ChB_Lift_Mylar.Checked = True Then
        '        ChB_NoLift_Mylar.Checked = False
        '    Else
        '        ChB_NoLift_Mylar.Checked = True
        '    End If
        'End If
    End Sub

    Private Sub ChB_NoLift_Mylar_CheckedChanged(sender As Object, e As EventArgs) Handles ChB_NoLift_Mylar.CheckedChanged
        If RecipeSettingShownState = True Then
            If ChB_NoLift_Mylar.Checked = True Then
                ChB_Lift_Mylar.Checked = False
            Else
                ChB_Lift_Mylar.Checked = True
            End If
        End If
    End Sub

    Private Sub NumericUpDown7_ValueChanged(sender As Object, e As EventArgs) Handles NumericUpDown7.ValueChanged
        'If NumericUpDown3.Value = "2" Then
        '    NumericUpDown4.Value = ((NumericUpDown7.Value - NumericUpDown6.Value) - NumericUpDown5.Value) / 2
        'ElseIf NumericUpDown3.Value = "3" Then
        '    NumericUpDown4.Value = ((NumericUpDown7.Value - NumericUpDown6.Value) - 2 * NumericUpDown5.Value) / 3
        'Else
        '    NumericUpDown4.Value = NumericUpDown7.Value - NumericUpDown6.Value
        'End If
        If RecipeSettingShownState = True Then
            If CB_GuideLength.SelectedItem = 250 Then
                'If NumericUpDown7.Value > 240 Then
                '    NumericUpDown7.Value = 240
                'End If
            Else
                'If NumericUpDown7.Value > 260 Then
                '    NumericUpDown7.Value = 260
                'End If
            End If
        End If
    End Sub

    Private Sub NumericUpDown4_ValueChanged(sender As Object, e As EventArgs) Handles NumericUpDown4.ValueChanged
        'If NumericUpDown3.Value = "2" Then
        '    NumericUpDown7.Value = NumericUpDown6.Value + (2 * NumericUpDown4.Value) + NumericUpDown5.Value
        'ElseIf NumericUpDown3.Value = "3" Then
        '    NumericUpDown7.Value = NumericUpDown6.Value + (3 * NumericUpDown4.Value) + (2 * NumericUpDown5.Value)
        'Else
        '    NumericUpDown7.Value = NumericUpDown6.Value + NumericUpDown4.Value
        'End If
    End Sub

    Private Sub Chb_7mmTape_CheckedChanged(sender As Object, e As EventArgs) Handles Chb_7mmTape.CheckedChanged
        Chb_7mmTape.Checked = True
        'If RecipeSettingShownState = True Then
        '    If Chb_7mmTape.Checked = True Then
        '        Chb_10mmTape.Checked = False
        '    Else
        '        Chb_10mmTape.Checked = True
        '    End If
        'End If
    End Sub

    Private Sub Chb_10mmTape_CheckedChanged(sender As Object, e As EventArgs) Handles Chb_10mmTape.CheckedChanged
        If RecipeSettingShownState = True Then
            If Chb_10mmTape.Checked = True Then
                Chb_7mmTape.Checked = False
            Else
                Chb_7mmTape.Checked = True
            End If
        End If
    End Sub


    
    Private Sub Chb_GClapBoard_CheckedChanged(sender As Object, e As EventArgs) Handles Chb_GClapBoard.CheckedChanged
        'If RecipeSettingShownState = True Then
        '    If Chb_GClapBoard.Checked = True Then
        '        Chb_GNoClapBoard.Checked = False
        '    Else
        '        Chb_GNoClapBoard.Checked = True
        '    End If
        'End If
    End Sub

    Private Sub Chb_GNoClapBoard_CheckedChanged(sender As Object, e As EventArgs) Handles Chb_GNoClapBoard.CheckedChanged
        If RecipeSettingShownState = True Then
            If Chb_GNoClapBoard.Checked = True Then
                Chb_GClapBoard.Checked = False
            Else
                Chb_GClapBoard.Checked = True
            End If
        End If
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        Timer1.Enabled = False
        'If NumericUpDown7.Value + 10 > CB_GuideLength.Text Then
        '    NumericUpDown7.Value = CB_GuideLength.Text - 10
        'End If
        Try
            NumericUpDown7.Value = NumericUpDown6.Value + (NumericUpDown3.Value * NumericUpDown4.Value) + ((NumericUpDown3.Value - 1) * NumericUpDown5.Value)

            NumericUpDown2.Value = LoadCellData
        Catch ex As Exception
        End Try
        If UserPermission = 1 Or UserPermission = 2 Then
            Button3.Enabled = True
        End If
        'Select Case NumericUpDown3.Value
        '    Case 1

        '    Case 2

        '    Case 3

        'End Select

        

        Timer1.Interval = 50
        Timer1.Enabled = True
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        ReturnToZero()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        NumericUpDown8.Value = NumericUpDown2.Value
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Bypass = True
    End Sub

    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles TextBox1.TextChanged
        ' 取得輸入的字串並轉大寫 (或是依您的檔名規則決定是否轉大寫)
        Dim searchText As String = TextBox1.Text.Trim().ToUpper()

        ListBox1.BeginUpdate()
        ListBox1.Items.Clear()

        ' 遍歷先前存好的檔案清單
        For Each f As FileInfo In AllFiles
            ' 檢查檔名開頭是否完全符合輸入的字串
            ' StringComparison.OrdinalIgnoreCase 表示忽略大小寫差異
            If f.Name.ToUpper().StartsWith(searchText) Then
                ListBox1.Items.Add(f.Name)
            End If
        Next

        ' 如果搜尋框被清空，自動顯示所有檔案
        If searchText = "" Or searchText = RecipeSettingText(LangIndex, 24) Then
            ListBox1.Items.Clear()
            For Each f As FileInfo In AllFiles
                ListBox1.Items.Add(f.Name)
            Next
        End If

        ListBox1.EndUpdate()
    End Sub
    

    Private Sub TextBox1_Click(sender As Object, e As EventArgs) Handles TextBox1.Click
        If TextBox1.Text = RecipeSettingText(LangIndex, 24) Then
            TextBox1.Text = ""
        End If
    End Sub


    Private Sub TextBox1_Leave(sender As Object, e As EventArgs) Handles TextBox1.Leave
        If TextBox1.Text = "" Or TextBox1.Text = Nothing Then
            TextBox1.Text = RecipeSettingText(LangIndex, 24)
        End If
    End Sub
End Class