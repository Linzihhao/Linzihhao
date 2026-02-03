Imports System.IO

Public Class DataDeleteSetting  '2022/05/11 Elliott
    'Dim Path As String = "C:\Users\系控部_系控二課Elliott\Desktop\待刪除檔案\"
    Dim Path As String = "C:\Users\USER\Desktop\Log\2022\"
    Dim newPath As String
    Dim DataCount, DelectCount As Integer
    Dim FileDate, FileToDelete, f As String
    Dim d1, d2 As System.DateTime
    Dim filename As String
    Dim filenamelens As Integer
    Dim Alpha As New AlphaParameters
    Private Sub DataDeleteSetting_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim df As New DirectoryInfo(Path)
        For Each dfn As DirectoryInfo In df.GetDirectories
            newPath = Path + dfn.Name + "\"
            Dim ds As New DirectoryInfo(newPath) '尋找資料夾位置
            Dim ad() As FileInfo = ds.GetFiles      '取得資料夾資訊
            DataCount = DataCount + ds.GetFiles.Count
            For i As Integer = 0 To ad.Length - 1
                ListBox1.Items.Add(ad(i))
            Next
        Next
        'Dim d As New DirectoryInfo(AppPath & "\Log\" & Now.Year & "\" & IIf(Now.Month.ToString.Length = 2, Now.Month, "0" & Now.Month))
        'Dim a() As FileInfo = d.GetFiles      '取得資料夾資訊
        'ListBox1.Items.Clear()                '清除Listbox內容
        'For i As Integer = 0 To a.Length - 1  '迴圈 0 to 資料夾內檔案總數
        '    filenamelens = a(i).Name.Length
        '    filename = a(i).Name.Substring(4, filenamelens - 8)
        '    ListBox1.Items.Add(filename)
        '    ListBox1.Items.Add(a(i))          '新增Listbox內容
        'Next
        'DataCount = d.GetFiles.Count          '紀錄檔案總數
        Label1.Text = DataCount       '顯示檔案總數
        Label2.Text = ""                      '先清空Label2的文字
        '前面比後面早=-1，前面=後面=0，前面比後面晚=1
        Label9.Text = [DateTime].Compare(Now.ToShortDateString, MonthCalendar1.SelectionRange.Start.Date.ToShortDateString)  '2022/05/05


        Label10.Text = CheckFileExist(AppPath & "\Log\" & Now.Year & "\" & IIf(Now.Month.ToString.Length = 2, Now.Month, "0" & Now.Month))
        'txtName.Text = Filename.Substring(0, fileNameLens - 4)
        ScanFile()
    End Sub
    Private Sub DataDeleteSetting_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        Label1.Text = 0
    End Sub
    Private Sub MonthCalendar1_DateSelected(sender As Object, e As DateRangeEventArgs) Handles MonthCalendar1.DateSelected
        Label2.Text = MonthCalendar1.SelectionRange.Start.Date.ToShortDateString() '顯示所選日期(開始)
        'Label2.Text = MonthCalendar1.SelectionRange.Start.Date.ToShortDateString() '顯示所選日期(結束)
        Label9.Text = [DateTime].Compare(Now.ToShortDateString, MonthCalendar1.SelectionRange.Start.Date.ToShortDateString)
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        For i As Integer = 0 To DataCount - 1           '迴圈 0 to 資料夾內檔案總數
            f = ListBox1.Items(i).ToString              '取得檔案名稱
            FileToDelete = Path + f                     '指向檔案
            FileDate = FileDateTime(FileToDelete)       '取得檔案建檔日期
            If FileDate < Label2.Text Then              '刪除「設定的日期前」的檔案
                Kill(FileToDelete)                      '刪除檔案
            End If
        Next
        DateAdd("m", 1, Now)  '計算日期
        Dim d As New DirectoryInfo("C:\Users\系控部_系控二課Elliott\Desktop\待刪除檔案")  '尋找資料夾位置
        Dim a() As FileInfo = d.GetFiles                                                  '取得資料夾資訊
        ListBox1.Items.Clear()                                                            '清除Listbox內容
        For i As Integer = 0 To a.Length - 1                                              '迴圈 0 to 資料夾內檔案總數
            ListBox1.Items.Add(a(i))                                                      '新增Listbox內容
        Next
        DataCount = d.GetFiles.Count                                                      '紀錄檔案總數
        Label1.Text = DataCount                                                   '顯示檔案總數
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        DelectCount = 0
        ScanFile()
        '    Dim df As New DirectoryInfo(Path)
        '    For Each dfn As DirectoryInfo In df.GetDirectories
        '        newPath = Path + dfn.Name + "\"
        '        Dim d As New DirectoryInfo(newPath) '尋找資料夾位置
        '        Dim a() As FileInfo = d.GetFiles      '取得資料夾資訊
        '        DataCount = DataCount + d.GetFiles.Count
        '    Next
        '
        If TextBox1.Text <> "" Then
            Dim dff As New DirectoryInfo(Path) '尋找路徑位置
            For Each dfn As DirectoryInfo In dff.GetDirectories '取得資料夾資訊
                newPath = Path + dfn.Name + "\"
                Dim d As New DirectoryInfo(newPath) '尋找資料夾位置
                Dim a() As FileInfo = d.GetFiles      '取得資料夾內檔案資訊
                If DataCount <> TextBox1.Text Then
                    If DataCount - a.Length >= TextBox1.Text Then
                        System.IO.Directory.Delete(newPath, True)
                        DataCount = DataCount - a.Length
                    Else
                        For i As Integer = 0 To a.Length - 1
                            f = a(i).Name '取得檔案名稱
                            FileToDelete = newPath + f '指向檔案
                            FileDate = FileDateTime(FileToDelete) '取得檔案建檔日期
                            Kill(FileToDelete) '刪除檔案
                            DataCount = DataCount - 1
                            If DataCount = TextBox1.Text Then
                                Exit For
                            End If
                        Next
                    End If
                End If
            Next
        End If
        ScanFile()
        'Dim d As New DirectoryInfo("C:\Users\系控部_系控二課Elliott\Desktop\待刪除檔案")  '尋找資料夾位置
        'Dim a() As FileInfo = d.GetFiles                                                  '取得資料夾資訊
        'ListBox1.Items.Clear()                                                            '清除Listbox內容
        'For i As Integer = 0 To a.Length - 1                                              '迴圈 0 to 資料夾內檔案總數
        '    ListBox1.Items.Add(a(i))                                                      '新增Listbox內容
        'Next
        'DataCount = d.GetFiles.Count                                                      '紀錄檔案總數
        'Label1.Text = DataCount & "筆"                                                    '顯示檔案總數
    End Sub

    Private Sub TextBox2_TextChanged(sender As Object, e As EventArgs) Handles TextBox2.TextChanged



    End Sub

    Private Sub TextBox2_Click(sender As Object, e As EventArgs) Handles TextBox2.Click
        bufTextbox = sender
        Alpha.FormName = MsgBoxText(LangIndex, 76)
        TextBox2.Text = Alpha.AlphaPadInput
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        If TextBox2.Text <> "" Then
            Label8.Text = DateAdd("d", -(TextBox2.Text), Now.Date)
            d1 = Label8.Text
            'Label8.Text = IIf(d1.Month.ToString.Length = 2, d1.Month, "0" & d1.Month)
        End If
        Dim df As New DirectoryInfo(Path)
        For Each dfn As DirectoryInfo In df.GetDirectories
            If dfn.Name < IIf(d1.Month.ToString.Length = 2, d1.Month, "0" & d1.Month) Then
                newPath = Path + dfn.Name + "\"
                System.IO.Directory.Delete(newPath, True)   '2022/05/10 Elliott 刪除路徑資料夾
            End If
            If dfn.Name = IIf(d1.Month.ToString.Length = 2, d1.Month, "0" & d1.Month) Then
                newPath = Path + dfn.Name + "\"
                Dim d As New DirectoryInfo(newPath) '尋找資料夾位置
                Dim a() As FileInfo = d.GetFiles      '取得資料夾資訊
                ListBox1.Items.Clear()
                DataCount = d.GetFiles.Count
                For i As Integer = 0 To a.Length - 1
                    f = a(i).Name
                    filename = a(i).Name.Substring(8, 8)
                    d2 = CDate(Format(CInt(filename), "0000/00/00"))
                    If [DateTime].Compare(d1, d2) > 0 Then
                        FileToDelete = newPath & f
                        FileDate = FileDateTime(FileToDelete)
                        ListBox1.Items.Add(f)
                        Kill(FileToDelete)
                    End If
                    'ListBox1.Items.Add(filename)
                Next
            End If
        Next
    End Sub
    Private Sub ScanFile()
        DataCount = 0
        ListBox1.Items.Clear()
        Dim df As New DirectoryInfo(Path)
        For Each dfn As DirectoryInfo In df.GetDirectories
            newPath = Path + dfn.Name + "\"
            Dim ds As New DirectoryInfo(newPath) '尋找資料夾位置
            Dim ad() As FileInfo = ds.GetFiles      '取得資料夾資訊
            DataCount = DataCount + ds.GetFiles.Count
            For i As Integer = 0 To ad.Length - 1
                ListBox1.Items.Add(ad(i))
            Next
        Next
        Label1.Text = DataCount
    End Sub


End Class