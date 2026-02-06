Imports System.IO
Imports System.Text
Imports VB = Microsoft.VisualBasic


Public Class UserForm
    Dim ImageFile As String = ""
    Dim WithEvents txtBox As New TextBox
    Dim ImageList As New ImageList
    Dim formShow As Boolean
    Dim Alpha As New AlphaParameters
    Dim MinFormHeight As Integer = 350  '2019/03/15 Rex
    Dim MaxFormHeight As Integer = 730
    Dim Name As String      '2026/02/04 Elliott
    '2026/02/04 Elli
    Public Class UserItem
        Public Property FileName As String
        Public Property DisplayName As String
        Public Overrides Function ToString() As String
            Return DisplayName
        End Function
    End Class

#Region "Form Event"

    Private Sub UserForm_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.Text = "使用者選擇"
        Me.Height = MinFormHeight

        If Not CheckFileExist("User") Then
            CreateNewFolder("User")
        End If

        '2020/09/21 Rex
        Dim d As New DirectoryInfo(AppPath & "\User")
        Dim a() As FileInfo = d.GetFiles
        lb_User.Items.Clear()
        For i As Integer = 0 To a.Length - 1
            Dim item As New UserItem()
            item.FileName = a(i).Name ' 儲存原始檔名 (例如 GILLION.Use)
            '2026/02/04 Elliott
            Select Case a(i).Name
                Case "GILLION.Use" : item.DisplayName = UserText(LangIndex, 16)
                Case "ENGINEER.Use" : item.DisplayName = UserText(LangIndex, 17)
                Case "RecipeSetting.Use" : item.DisplayName = UserText(LangIndex, 18)
                Case "OP.Use" : item.DisplayName = UserText(LangIndex, 19)
                Case Else : item.DisplayName = a(i).Name
            End Select

            lb_User.Items.Add(item) ' 這裡加入的是物件，ListBox 會顯示它的 ToString()
        Next

        '2026/02/04 Elliott Mark
        'For i As Integer = 0 To a.Length - 1
        '    Select Case a(i).ToString
        '        Case "GILLION.Use"
        '            Name = UserText(LangIndex, 16)
        '        Case "ENGINEER.Use"
        '            Name = UserText(LangIndex, 17)
        '        Case "RecipeSetting.Use"
        '            Name = UserText(LangIndex, 18)
        '        Case "OP.Use"
        '            Name = UserText(LangIndex, 19)
        '    End Select
        '    lb_User.Items.Add(Name)
        '    'lb_User.Items.Add(a(i))
        'Next
        '
        lb_User.Focus()
        '
        '2022/04/26 Elliott
        'btnSave.Enabled = False
        'btnModify.Enabled = False
        'btnDelete.Enabled = False
        If UserPermission = 1 Then
            txtModify.Enabled = True
        Else
            txtModify.Enabled = False
        End If
        txtPassword.Text = ""
        'If Not formShow Then TextBoxAction()

        'SwitchLanguage(LangIndex)

    End Sub

    Public Sub TextBoxAction()

        For Each c As Control In TableLayoutPanel1.Controls

            If TypeOf c Is TextBox Then
                txtBox = DirectCast(c, TextBox)
                AddHandler txtBox.Click, AddressOf txtBox_Click
            End If
        Next

        For Each c As Control In TableLayoutPanel4.Controls

            If TypeOf c Is TextBox Then
                txtBox = DirectCast(c, TextBox)
                AddHandler txtBox.Click, AddressOf txtBox_Click
            End If
        Next

        formShow = True

    End Sub

#End Region


    Private Sub txtBox_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtBox.Click
        'txtName.Click, txtPassword.Click, txtPS.Click, txtModify.Click

        If sender.Name = "txtModify" Then Exit Sub

        If Me.Height = MinFormHeight And Not sender.name = "txtPassword" Then Exit Sub

        bufTextbox = sender
        'Alpha.FormName = "請輸入密碼" ' 2022/03/24
        Alpha.FormName = MsgBoxText(LangIndex, 24)
        CType(bufTextbox, TextBox).Text = Alpha.AlphaPadInput

    End Sub
    Private Sub txtName_Click(sender As Object, e As EventArgs) Handles txtName.Click
        bufTextbox = sender
        Alpha.FormName = MsgBoxText(LangIndex, 79)
        txtName.Text = Alpha.AlphaPadInput
    End Sub
    Private Sub txtPassword_Click(sender As Object, e As System.EventArgs) Handles txtPassword.Click

        bufTextbox = sender
        Alpha.FormName = MsgBoxText(LangIndex, 24)
        'Alpha.FormName = "請輸入密碼"
        txtPassword.Text = Alpha.AlphaPadInput

    End Sub
    Private Sub txtPS_Click(sender As Object, e As EventArgs) Handles txtPS.Click
        bufTextbox = sender
        Alpha.FormName = MsgBoxText(LangIndex, 80)
        txtPS.Text = Alpha.AlphaPadInput
    End Sub

    Private Sub txtModify_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtModify.Click

        bufTextbox = sender
        'Alpha.FormName = "請輸入欲修改密碼"
        Alpha.FormName = MsgBoxText(LangIndex, 25)
        CType(bufTextbox, TextBox).Text = Alpha.AlphaPadInput

    End Sub

    Private Sub btnSystem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSystem.Click
        If UserPermission = 1 Or UserPermission = 2 Then '2022/04/26 
            If Me.Height < MaxFormHeight Then
                Me.Height = MaxFormHeight
                txtPassword.PasswordChar = ""
                GroupBox2.Visible = True
                GroupBox3.Visible = True
            Else
                Me.Height = MinFormHeight
                txtPassword.PasswordChar = "*"
            End If
        End If
        
    End Sub

    'Private Sub lb_User_Click(sender As Object, e As EventArgs) Handles lb_User.Click   '2020/09/21 Rex
    '    btnSave.Enabled = True
    '    btnModify.Enabled = True
    '    btnDelete.Enabled = True
    'End Sub
    Private Sub lb_User_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lb_User.SelectedIndexChanged '2022/04/26 Elliott
        '2026/02/04 Elliott Mark
        'Dim SelectName As String = ""
        'SelectName = lb_User.SelectedItem.ToString
        'New_GetFileListData(SelectName)
        '
        '2026/02/04 Elliott
        If lb_User.SelectedItem Is Nothing Then Exit Sub
        ' 將選中的項目轉回 UserItem 物件
        Dim selectedUser As UserItem = DirectCast(lb_User.SelectedItem, UserItem)
        ' 傳入實際的檔名而非翻譯名稱
        New_GetFileListData(selectedUser.FileName)
        '

        If UserPermission = 1 Then
            cboPermission.Enabled = True
            btnSystem.PerformClick()
            GroupBox2.Enabled = True
            GroupBox3.Enabled = True
        Else
            cboPermission.Enabled = False
            GroupBox2.Enabled = False
            GroupBox3.Enabled = False
        End If


    End Sub
    Private Sub New_GetFileListData(ByVal fileName As String)   '2026/01/30 Elliott
        If String.IsNullOrEmpty(fileName) Then Exit Sub

        Dim fullPath As String = AppPath & "\User\" & fileName
        If Not File.Exists(fullPath) Then Exit Sub

        Try
            ' 使用純文字方式讀取
            Dim content As String = File.ReadAllText(fullPath, System.Text.Encoding.Default)

            ' 用逗號拆分欄位
            Dim fields As String() = content.Split(","c)

            ' 確保欄位數量正確 (對應你的 5 個變數)
            If fields.Length >= 5 Then
                '2026/02/04 Elliott Mark
                'txtName.Text = fields(0).Trim()          ' 1. 名稱
                '2026/02/04 Elliott         1. 名稱
                Select Case fields(0).Trim()
                    Case "GILLION"
                        txtName.Text = UserText(LangIndex, 16)
                    Case "ENGINEER"
                        txtName.Text = UserText(LangIndex, 17)
                    Case "RecipeSetting"
                        txtName.Text = UserText(LangIndex, 18)
                    Case "OP"
                        txtName.Text = UserText(LangIndex, 19)
                End Select



                txtPassword.Text = ""
                txtModify.PasswordChar = "*"c
                txtModify.Text = fields(1).Trim()        ' 2. 密碼

                cboPermission.Text = fields(2).Trim()    ' 3. 權限
                txtPS.Text = fields(3).Trim()           ' 4. 備註
                ImageFile = fields(4).Trim()            ' 5. 圖片檔名
            End If

            ' 處理圖片顯示
            If String.IsNullOrEmpty(ImageFile) Then
                UserPic.Image = Nothing
            Else
                Dim picPath As String = AppPath & "\User\Picture\" & ImageFile
                If File.Exists(picPath) Then
                    ' 建議使用 Stream 讀取，避免圖片檔案被程式鎖定
                    Using fs As New FileStream(picPath, FileMode.Open, FileAccess.Read)
                        UserPic.Image = System.Drawing.Image.FromStream(fs)
                    End Using
                Else
                    UserPic.Image = Nothing
                End If
            End If

        Catch ex As Exception
            MessageBox.Show("讀取使用者 CSV 失敗: " & ex.Message)
        End Try

        UserPic.SizeMode = PictureBoxSizeMode.StretchImage
    End Sub
    'Private Sub GetFileListData(ByVal fileName As String)

    '    If fileName = Nothing Then Exit Sub

    '    Dim bufString As String = ""
    '    Dim myStream As FileStream = File.OpenRead(AppPath & "\User\" & fileName)
    '    Dim myReader As New BinaryReader(myStream)

    '    txtName.Text = myReader.ReadString
    '    txtPassword.Text = ""
    '    txtModify.PasswordChar = "*"
    '    txtModify.Text = myReader.ReadString
    '    txtModify.Text = txtModify.Text
    '    cboPermission.Text = myReader.ReadString
    '    txtPS.Text = myReader.ReadString
    '    ImageFile = myReader.ReadString

    '    myReader.Close()
    '    myStream.Close()

    '    'If cboPermission.Text = 1 Then '2022/3/24

    '    'Else   2022/04/26
    '    '    If cboPermission.Text = 2 Then
    '    '        If UserPermission = 1 Or UserPermission = 2 Then
    '    '            txtModify.Enabled = True
    '    '        Else
    '    '            txtModify.Enabled = False
    '    '        End If
    '    '    Else
    '    '        txtModify.Enabled = True
    '    '    End If
    '    'End If

    '    Try
    '        If ImageFile = Nothing Then
    '            UserPic.Image = Nothing
    '        Else
    '            UserPic.Image = System.Drawing.Image.FromFile(AppPath & "\User\Picture\" & ImageFile)
    '        End If
    '    Catch ex As Exception
    '        UserPic.Image = Nothing
    '    End Try


    '    UserPic.SizeMode = PictureBoxSizeMode.StretchImage

    'End Sub



    Private Sub UserPic_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles UserPic.Click
        Dim OpenImageFile As New OpenFileDialog
        Dim bufString As String = ""
        Dim CurrentWorkPath As String = My.Computer.FileSystem.CurrentDirectory
        If Me.Height = MinFormHeight Then Exit Sub
        ImageFile = ""

        Try
            OpenImageFile.Filter = "圖片檔(*.*)|*.*"

            If OpenImageFile.ShowDialog = Windows.Forms.DialogResult.OK Then
                UserPic.Image = System.Drawing.Image.FromFile(OpenImageFile.FileName)
                bufString = OpenImageFile.FileName
                bufString = VB.Right(bufString, bufString.Length - InStrRev(bufString, "\"))
                ImageFile = bufString
                UserPic.SizeMode = PictureBoxSizeMode.StretchImage
            End If

            My.Computer.FileSystem.CurrentDirectory = CurrentWorkPath
        Catch ex As Exception
            MessageBox.Show(MsgBoxText(LangIndex, 26) & ControlChars.CrLf & "Error Message: " & ex.Message, MsgBoxText(LangIndex, 1), MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try


    End Sub

#Region "User Edit Function"

    Private Sub btnAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAdd.Click
        Dim fileName As String
        Dim UserArray(4) As String

        Try
            fileName = txtName.Text

            If fileName = "" Then
                MessageBox.Show("請輸入使用者名稱!!...", "Error Message...", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If

            If Dir(AppPath & "\User\" & fileName & ".Use", 0) <> "" Then
                MessageBox.Show("使用者重複!!...", "Error Message...", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If

            UserArray(0) = txtName.Text
            UserArray(1) = txtPassword.Text
            UserArray(2) = cboPermission.Text
            UserArray(3) = txtPS.Text
            UserArray(4) = ImageFile

            fileName = txtName.Text

            Dim myStream As FileStream = File.OpenWrite(AppPath & "\User\" & fileName & ".Use")
            Dim myWrite As New BinaryWriter(myStream)

            For i As Integer = 0 To 4
                myWrite.Write(UserArray(i))
            Next

            myWrite.Close()
            myStream.Close()

            'flbUser.Refresh()
            Dim d As New DirectoryInfo(AppPath & "\User") '2022/04/26
            Dim a() As FileInfo = d.GetFiles
            lb_User.Items.Clear()
            For i As Integer = 0 To a.Length - 1
                lb_User.Items.Add(a(i))
            Next

            'lb_User.Refresh()
        Catch ex As Exception
            MessageBox.Show("執行過程錯誤，請重試或是通知工程人員處理!" & ControlChars.CrLf & "Error Message: " & ex.Message, "Error Message...", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub

    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Dim fileName As String
        Dim UserArray(4) As String

        Try
            fileName = txtName.Text

            If fileName = "" Then
                MessageBox.Show("請輸入使用者名稱!!...", "Error Message...", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If

            UserArray(0) = txtName.Text
            UserArray(1) = txtPassword.Text
            UserArray(2) = cboPermission.Text
            UserArray(3) = txtPS.Text
            UserArray(4) = ImageFile

            Dim myStream As FileStream = File.OpenWrite(AppPath & "\User\" & fileName & ".Use")
            Dim myWrite As New BinaryWriter(myStream)

            For i As Integer = 0 To 4
                myWrite.Write(UserArray(i))
            Next

            myWrite.Close()
            myStream.Close()

            'flbUser.Refresh()
            'lb_User.Refresh()
            Dim d As New DirectoryInfo(AppPath & "\User") '2022/04/26
            Dim a() As FileInfo = d.GetFiles
            lb_User.Items.Clear()
            For i As Integer = 0 To a.Length - 1
                lb_User.Items.Add(a(i))
            Next
        Catch ex As Exception
            MessageBox.Show("執行過程錯誤，請重試或是通知工程人員處理!" & ControlChars.CrLf & "Error Message: " & ex.Message, "Error Message...", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub

    Private Sub btnDelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDelete.Click
        Dim bufString As String

        Try
            bufString = txtName.Text
            If MessageBox.Show("確定刪除" & txtName.Text & ".Use ?", "Delete Message...", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.Yes Then
                Kill(AppPath & "\User\" & bufString & ".Use")
                'flbUser.Refresh()
                'lb_User.Refresh()
                Dim d As New DirectoryInfo(AppPath & "\User") '2022/04/26
                Dim a() As FileInfo = d.GetFiles
                lb_User.Items.Clear()
                For i As Integer = 0 To a.Length - 1
                    lb_User.Items.Add(a(i))
                Next
            Else
                Exit Sub
            End If
        Catch ex As Exception
            MessageBox.Show("執行過程錯誤，請重試或是通知工程人員處理!" & ControlChars.CrLf & "Error Message: " & ex.Message, "Error Message...", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub



#End Region

    Private Sub btnModify_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnModify.Click

        Dim fileName As String
        Dim UserArray(4) As String

        fileName = txtName.Text

        Try
            UserArray(0) = txtName.Text
            UserArray(1) = txtModify.Text
            UserArray(2) = cboPermission.Text
            UserArray(3) = txtPS.Text
            UserArray(4) = ImageFile

            fileName = txtName.Text

            Dim myStream As FileStream = File.OpenWrite(AppPath & "\User\" & fileName & ".Use")
            Dim myWrite As New BinaryWriter(myStream)

            For i As Integer = 0 To 4
                myWrite.Write(UserArray(i))
            Next

            myWrite.Close()
            myStream.Close()

            MessageBox.Show(MsgBoxText(LangIndex, 28), MsgBoxText(LangIndex, 27), MessageBoxButtons.OK, MessageBoxIcon.Information)
            'flbUser.Refresh()
            lb_User.Refresh()
        Catch ex As Exception
            MessageBox.Show(MsgBoxText(LangIndex, 26) & ControlChars.CrLf & "Error Message: " & ex.Message, MsgBoxText(LangIndex, 1), MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try


    End Sub


    Private Sub btnOK_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnOK.Click

        If txtPassword.Text = txtModify.Text Then
            Mainform.ShowUserLogDGView_AddData(Mainform.DataGridView10, Mainform.ToolStriplblUser.Text & "," & MsgBoxText(0, 82) & txtName.Text & "," & Now)
            Mainform.ToolStriplblUser.Text = txtName.Text
            Mainform.ToolStripBtnUser.Image = UserPic.Image
            '
            UserPermission = cboPermission.Text
            T(995).Count = 0
            Me.Close()


            Else
                MessageBox.Show(MsgBoxText(LangIndex, 29), MsgBoxText(LangIndex, 1), MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If

            If UserPermission = 1 Then '2022/04/26 Elliott
                GroupBox2.Enabled = True
                GroupBox3.Enabled = True
            Else
                GroupBox2.Enabled = False
                GroupBox3.Enabled = False
            End If
    End Sub

    Private Sub btnExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnExit.Click
        Me.Close()

    End Sub

    Private Sub UserPic_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles UserPic.Paint

        If UserPic.Image Is Nothing Then
            Select Case cboPermission.Text
                Case 1
                    ImageFile = "Logo.bmp"
                Case 2
                    ImageFile = "Engineer.png"
                Case 3
                    ImageFile = "User.png"
                Case Else
                    ImageFile = "User.png"
            End Select

            UserPic.Image = System.Drawing.Image.FromFile(AppPath & "\User\Picture\" & ImageFile)
            UserPic.SizeMode = PictureBoxSizeMode.StretchImage

        End If

    End Sub

    Private Sub cboPermission_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboPermission.SelectedIndexChanged

        Try


            Select Case cboPermission.Text
                Case 1
                    ImageFile = "Logo.bmp"
                Case 2
                    ImageFile = "Engineer.png"
                Case 3
                    ImageFile = "User.png"
                Case Else
                    ImageFile = "User.png"
            End Select

            UserPic.Image = System.Drawing.Image.FromFile(AppPath & "\User\Picture\" & ImageFile)
            UserPic.SizeMode = PictureBoxSizeMode.StretchImage

        Catch ex As Exception
            MessageBox.Show(MsgBoxText(LangIndex, 26) & ControlChars.CrLf & "Error Message: " & ex.Message, MsgBoxText(LangIndex, 1), MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub

   
    
End Class