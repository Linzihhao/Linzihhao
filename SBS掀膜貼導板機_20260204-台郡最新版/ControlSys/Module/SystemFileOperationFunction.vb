'for xml
Imports System
Imports System.Xml
Module SystemFileOperationFunction
    Public xmlLocalPath, xmlRmUploadPath, xmlRmDnloadPath, XmlSecName, XmlOper As String     '副檔名須為 .xml , 路徑定義於machine.ini
    Public xml As New XML_NodesAttribute
    Public XmlInfo As New XmlDocument
    Public MaxPcs As Integer = 60
    ' 0 ~ MaxPcs*1 = Used to lock for InspState=0 , 
    ' MaxPcs*1 ~ MaxPcs*2 = Used to unlock InspState
    ' MaxPcs*2 ~ MaxPcs*3 = Used to backup              '2018/07/24
    Public getRowinfo(MaxPcs * 3, 50, 170) As String    '170 = Columns in Block(4)
    Public targetStripID_Got As Boolean         '目標StripID獲取
    Public StripID_Count As Integer = 0         '檔案中StripID組數
    Public ReciptID As String                   '產品代號須透過 WebServer 命令取得 , 使用於影像教導結果存檔檔名
    '2018/06/21
    Public ReciptIDRevbyte() As Byte            '產品代號須透過 WebServer 命令取得
    Public ReciptIDRevbyteLenght As Integer     '產品代號須透過 WebServer 命令取得
    Public ReciptIDRevCode As String

    Public Class XML_NodesAttribute
        Public ID As XMLParams
        Public LotID As XMLParams
        Public Rows As XMLParams
        Public Columns As XMLParams
        Public Blocks As XMLParams
        Public NOTCH As XMLParams
        Public BOX_NO As XMLParams
        Public StripID(50) As XMLParams
        Structure XMLParams
            Public name As String
            Public value As String
            Public InspState As Boolean
        End Structure
    End Class

    ''' <summary>
    ''' 新建XML文件
    ''' </summary>
    ''' <remarks></remarks>
    Public Function CreateXML(ByVal Index As Integer, ByVal FileName As String) As Boolean
        Dim wr As XmlWriter
        Dim i, j, k As Integer
        Dim Rowdata As String = ""

        Try
            Dim setXml As New XmlWriterSettings ' 輸出 XML的設定 , 
            setXml.Indent = True                ' 使用預設即可符合大部份需求
            setXml.IndentChars = " "
            setXml.NewLineOnAttributes = False

            wr = XmlWriter.Create(FileName, setXml)
            wr.WriteStartDocument()                         '會輸出Title <?xml version="1.0" encoding="utf-8" ?> 
            '<Lot>
            wr.WriteStartElement("Lot")                     'root 不用 WriteEndElement
            'ID="S3598" LotID="722ABAK14" Rows="25" Columns="64" Blocks="4" NOTCH="DOWN" BOX_NO="P0886"
            If Not xml.ID.value Is Nothing Then
                wr.WriteAttributeString(xml.ID.name, xml.ID.value.ToString)
            End If

            wr.WriteAttributeString(xml.LotID.name, xml.LotID.value.ToString)
            wr.WriteAttributeString(xml.Rows.name, xml.Rows.value.ToString)
            wr.WriteAttributeString(xml.Columns.name, xml.Columns.value.ToString)
            wr.WriteAttributeString(xml.Blocks.name, xml.Blocks.value.ToString)
            wr.WriteAttributeString(xml.NOTCH.name, xml.NOTCH.value.ToString)

            If Not xml.BOX_NO.value Is Nothing Then
                wr.WriteAttributeString(xml.BOX_NO.name, xml.BOX_NO.value.ToString)
            End If

            '<StripMaps>
            wr.WriteStartElement("StripMaps")

            For i = Index To Index + (StripID_Count - 1)
                '<StripMap>
                wr.WriteStartElement("StripMap")        '有Start (StripMaps)
                'StripID
                If Index = 0 Then
                    wr.WriteAttributeString(xml.StripID(i).name, xml.StripID(i).value.ToString)
                Else
                    wr.WriteAttributeString(xml.StripID(i - Index).name, xml.StripID(i - Index).value.ToString)
                End If


                For k = 0 To xml.Rows.value - 1
                    '<Row>
                    wr.WriteStartElement("Row")         '有Start (Row)
                    'Row Data
                    For j = 0 To xml.Columns.value - 1
                        If Not getRowinfo(i, j, k) Is Nothing Then
                            Rowdata += getRowinfo(i, j, k) + " "
                        Else
                            Rowdata = Strings.Trim(Strings.Left(Rowdata, Rowdata.Length - 1))
                            Exit For
                        End If
                    Next
                    'wr.WriteString(Rowdata.ToString)
                    '2018/05/09 避免因讀取空白資料造成轉錄空白資料
                    wr.WriteString(Strings.Trim(Rowdata))
                    Rowdata = ""
                    '
                    wr.WriteEndElement()                '就有End (Row)  
                Next
                '
                wr.WriteEndElement()                    '就有End (StripMap)
            Next

            wr.WriteEndElement()                        '就有End (StripMaps)
            wr.WriteEndDocument()                       'XML文件結尾

            wr.Close()

            If FuncFlag.DispXML = True Then
                System.Diagnostics.Process.Start("IEXPLORE.EXE", FileName)
            End If

            Return True

        Catch ex As Exception
            'MessageBox.Show("XML Created fail")
            Return False
        End Try
    End Function
    ''' <summary>
    ''' 讀取XML文件
    ''' </summary>
    ''' <remarks></remarks>
    Public Function ReadXML(ByVal FileName As String) As Boolean
        Dim rd As XmlReader
        Dim i, j, k, n As Integer
        Dim Attributeinfo(50, 2) As String
        Dim Rowdata() As String
        Dim Outinfo As String = ""
        Dim tmp As String = ""
        Dim xmltmp As New XML_NodesAttribute

        Try
            rd = XmlReader.Create(FileName)             '載入xml檔

            rd.ReadToFollowing("Lot")                   '尋找有指定名稱的元素
            If rd.HasAttributes Then                    '若此節點有屬性項目
                For i = 0 To (rd.AttributeCount - 1)
                    rd.MoveToNextAttribute()            '移至屬性項目
                    Attributeinfo(i, 0) = rd.Name             '取得屬性名稱
                    Attributeinfo(i, 1) = rd.Value            '取得屬性值

                    Select Case rd.Name
                        Case "ID"
                            xmltmp.ID.name = rd.Name                   '取得屬性名稱
                            xmltmp.ID.value = rd.Value                 '取得屬性值
                            Outinfo += Attributeinfo(i, 0) + " = " + Attributeinfo(i, 1) + vbCrLf
                            j += 1
                        Case "LotID"
                            xmltmp.LotID.name = rd.Name                   '取得屬性名稱
                            xmltmp.LotID.value = rd.Value                 '取得屬性值
                            Outinfo += Attributeinfo(i, 0) + " = " + Attributeinfo(i, 1) + vbCrLf
                            j += 1
                        Case "Rows"
                            xmltmp.Rows.name = rd.Name                   '取得屬性名稱
                            xmltmp.Rows.value = rd.Value                 '取得屬性值
                            Outinfo += Attributeinfo(i, 0) + " = " + Attributeinfo(i, 1) + vbCrLf
                            j += 1
                        Case "Columns"
                            xmltmp.Columns.name = rd.Name                   '取得屬性名稱
                            xmltmp.Columns.value = rd.Value                 '取得屬性值
                            Outinfo += Attributeinfo(i, 0) + " = " + Attributeinfo(i, 1) + vbCrLf
                            j += 1
                        Case "Blocks"
                            xmltmp.Blocks.name = rd.Name                   '取得屬性名稱
                            xmltmp.Blocks.value = rd.Value                 '取得屬性值
                            Outinfo += Attributeinfo(i, 0) + " = " + Attributeinfo(i, 1) + vbCrLf
                            j += 1
                        Case "NOTCH"
                            xmltmp.NOTCH.name = rd.Name                   '取得屬性名稱
                            xmltmp.NOTCH.value = rd.Value                 '取得屬性值
                            Outinfo += Attributeinfo(i, 0) + " = " + Attributeinfo(i, 1) + vbCrLf
                            j += 1
                        Case "BOX_NO"
                            xmltmp.BOX_NO.name = rd.Name                   '取得屬性名稱
                            xmltmp.BOX_NO.value = rd.Value                 '取得屬性值
                            Outinfo += Attributeinfo(i, 0) + " = " + Attributeinfo(i, 1) + vbCrLf
                            j += 1

                    End Select
                Next i
            End If

            rd.ReadToFollowing("StripMaps")                         '尋找有指定名稱的元素
            StripID_Count = 0
            targetStripID_Got = False

            'ReDim getRowinfo(MaxPcs * 2, xmltmp.Columns.value, xmltmp.Rows.value)
            ReDim getRowinfo(MaxPcs * 3, xmltmp.Columns.value, xmltmp.Rows.value)           '2018/07/24

            While rd.Read = True
                If rd.ReadToFollowing("StripMap") Then              '尋找有指定名稱的元素
                    If rd.HasAttributes Then                        '若此節點有屬性項目
                        For i = 0 To (rd.AttributeCount - 1)
                            rd.MoveToNextAttribute()                '移至屬性項目
                            Attributeinfo(i + j, 0) = rd.Name             '取得屬性名稱
                            Attributeinfo(i + j, 1) = rd.Value            '取得屬性值
                            xmltmp.StripID(StripID_Count).name = rd.Name                   '取得屬性名稱
                            xmltmp.StripID(StripID_Count).value = rd.Value                 '取得屬性值

                            Outinfo += Attributeinfo(i + j, 0) + " = " + Attributeinfo(i + j, 1) + vbCrLf
                        Next
                    End If

                    '讀取StripID中的 ROW data
                    For n = 0 To xmltmp.Rows.value - 1
                        rd.ReadToFollowing("Row")                   '尋找有指定名稱的元素

                        'tmp = rd.ReadElementContentAsString()       '讀取當前元素的內容並傳回
                        '2018/05/09 避免讀取資料兩端的空白資料
                        tmp = Strings.Trim(rd.ReadElementContentAsString())       '讀取當前元素的內容並傳回
                        Rowdata = tmp.Split(" ")

                        For k = 0 To Rowdata.Length - 1
                            getRowinfo(StripID_Count, k, n) = Rowdata(k)
                            getRowinfo(StripID_Count + MaxPcs, k, n) = Rowdata(k)
                            getRowinfo(StripID_Count + MaxPcs * 2, k, n) = Rowdata(k)       '2018/07/24
                        Next

                        Outinfo += tmp + vbCrLf
                    Next

                    StripID_Count += 1
                End If
            End While

            xml = xmltmp

            Return True

        Catch ex As Exception
            'MessageBox.Show("XML Readed fail")
            'Throw New Exception(ex.Message.ToString())
            Return False
        End Try
    End Function
    ''' <summary>
    ''' 上傳XML文件
    ''' </summary>
    ''' <remarks></remarks>
    Public Sub RunUploadXml()
        
        '複製本地XML檔上傳至遠端位置
        Dim sourcefile, destnationfile As String
        sourcefile = xmlLocalPath & xml.LotID.value.ToString & XmlSecName & ".xml"
        destnationfile = xmlRmUploadPath & xml.LotID.value.ToString & XmlSecName & ".xml"
        'sourcefile = xmlLocalPath & xml.LotID.value.ToString & XmlSecName & ".xml"
        'destnationfile = xmlRmUploadPath & XmlOper & XmlSecName & ".xml"

        CopyFile(sourcefile, destnationfile, True)
        FuncFlag.XmlUploaded = True
    End Sub

    ''' <summary>
    ''' 取得工作路徑
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function GetWorkingPath() As String
            Return AppPath
        'Return AppPath
        'Return My.Computer.FileSystem.CurrentDirectory

    End Function
    ''' <summary>
    ''' 取得存檔路徑
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function GetErrLogSavePath() As String

        Return ErrLogSavePath
        'Return My.Computer.FileSystem.CurrentDirectory

    End Function
    Public Function GetStepLogSavePath() As String

        Return StepLogSavePath
        'Return My.Computer.FileSystem.CurrentDirectory

    End Function
    Public Function GetUserLogSavePath() As String

        Return UserLogSavePath
        'Return My.Computer.FileSystem.CurrentDirectory

    End Function

    ''' <summary>
    ''' 在工作路徑中建立新的指定資料夾，參數未指定則建立工作路徑資料夾
    ''' </summary>
    ''' <param name="FolderName"></param>
    ''' <remarks></remarks>
    Public Sub CreateNewFolder(Optional ByVal FolderName As String = "")
        Dim WorkingPath As String

        WorkingPath = GetWorkingPath() & "\"
        Try
            My.Computer.FileSystem.CreateDirectory(WorkingPath & FolderName)
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical + MsgBoxStyle.OkOnly)
        End Try

    End Sub

    ''' <summary>
    ''' 在工作路徑中建立新的指定資料夾，參數未指定則建立工作路徑資料夾
    ''' </summary>
    ''' <param name="FolderName"></param>
    ''' <remarks></remarks>
    Public Sub CreateErrLogFolder(Optional ByVal FolderName As String = "")
        Dim WorkingPath As String

        WorkingPath = GetErrLogSavePath() & "\"
        Try
            My.Computer.FileSystem.CreateDirectory(WorkingPath & FolderName)
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical + MsgBoxStyle.OkOnly)
        End Try

    End Sub
    ''' <summary>
    ''' 在工作路徑中建立新的指定資料夾，參數未指定則建立工作路徑資料夾
    ''' </summary>
    ''' <param name="FolderName"></param>
    ''' <remarks></remarks>
    Public Sub CreateStepLogFolder(Optional ByVal FolderName As String = "")
        Dim WorkingPath As String

        WorkingPath = GetStepLogSavePath() & "\"
        Try
            My.Computer.FileSystem.CreateDirectory(WorkingPath & FolderName)
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical + MsgBoxStyle.OkOnly)
        End Try

    End Sub
    ''' <summary>
    ''' 在工作路徑中建立新的指定資料夾，參數未指定則建立工作路徑資料夾
    ''' </summary>
    ''' <param name="FolderName"></param>
    ''' <remarks></remarks>
    Public Sub CreateUSerLogFolder(Optional ByVal FolderName As String = "")
        Dim WorkingPath As String

        WorkingPath = GetUserLogSavePath() & "\"
        Try
            My.Computer.FileSystem.CreateDirectory(WorkingPath & FolderName)
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical + MsgBoxStyle.OkOnly)
        End Try

    End Sub
    ''' <summary>
    ''' 檢查工作路徑中指定資料夾是否存在
    ''' </summary>
    ''' <param name="FolderName"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function CheckFolderExist(ByVal FolderName As String) As Boolean
        Dim WorkingPath As String

        WorkingPath = GetWorkingPath() & "\"
        Return My.Computer.FileSystem.DirectoryExists(WorkingPath & FolderName)

    End Function

    ''' <summary>
    ''' 檢查工作路徑中指定資料夾是否存在
    ''' </summary>
    ''' <param name="FolderName"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function CheckSaveFolderExist(ByVal FolderName As String) As Boolean
        Dim WorkingPath As String

        WorkingPath = GetErrLogSavePath() & "\"
        Return My.Computer.FileSystem.DirectoryExists(WorkingPath & FolderName)

    End Function

    ''' <summary>
    ''' 檢查工作路徑中指定檔案是否存在
    ''' </summary>
    ''' <param name="FileName"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function CheckFileExist(ByVal FileName As String) As Boolean
        Dim WorkingPath As String
        Dim path As String = ""

        path = My.Computer.FileSystem.GetParentPath(FileName)
        If path = "" Then
            WorkingPath = GetWorkingPath() & "\"
            Return My.Computer.FileSystem.FileExists(WorkingPath & FileName)
        Else
            Return My.Computer.FileSystem.FileExists(FileName)
        End If

    End Function

    ''' <summary>
    ''' 檢查工作路徑中指定檔案是否存在
    ''' </summary>
    ''' <param name="FileName"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function CheckErrLogFileExist(ByVal FileName As String) As Boolean
        Dim WorkingPath As String
        Dim path As String = ""

        path = My.Computer.FileSystem.GetParentPath(FileName)
        If path = "" Then
            WorkingPath = GetWorkingPath() & "\"
            Return My.Computer.FileSystem.FileExists(WorkingPath & FileName)
        Else
            Return My.Computer.FileSystem.FileExists(FileName)
        End If

    End Function
    ''' <summary>
    ''' 檢查工作路徑中指定檔案是否存在
    ''' </summary>
    ''' <param name="FileName"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function CheckStepLogFileExist(ByVal FileName As String) As Boolean
        Dim WorkingPath As String
        Dim path As String = ""

        path = My.Computer.FileSystem.GetParentPath(FileName)
        If path = "" Then
            WorkingPath = GetWorkingPath() & "\"
            Return My.Computer.FileSystem.FileExists(WorkingPath & FileName)
        Else
            Return My.Computer.FileSystem.FileExists(FileName)
        End If

    End Function
    ''' <summary>
    ''' 檢查工作路徑中指定檔案是否存在
    ''' </summary>
    ''' <param name="FileName"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function CheckUserLogFileExist(ByVal FileName As String) As Boolean
        Dim WorkingPath As String
        Dim path As String = ""

        path = My.Computer.FileSystem.GetParentPath(FileName)
        If path = "" Then
            WorkingPath = GetWorkingPath() & "\"
            Return My.Computer.FileSystem.FileExists(WorkingPath & FileName)
        Else
            Return My.Computer.FileSystem.FileExists(FileName)
        End If

    End Function
    ''' <summary>
    ''' 取得工作路徑中指定檔案的最後存取時間
    ''' </summary>
    ''' <param name="FileName"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function GetFileLastAccessTime(ByVal FileName As String) As String
        Dim WorkingPath As String

        WorkingPath = GetWorkingPath() & "\"
        Return My.Computer.FileSystem.GetFileInfo(WorkingPath & FileName).LastAccessTime

    End Function

    ''' <summary>
    ''' 將工作路徑中指定檔案直接刪除
    ''' </summary>
    ''' <param name="FileName"></param>
    ''' <remarks></remarks>
    Public Sub DeleteFile(ByVal FileName As String)
        Dim WorkingPath As String

        WorkingPath = GetWorkingPath() & "\"
        Try
            'My.Computer.FileSystem.DeleteFile(WorkingPath & FileName, FileIO.UIOption.OnlyErrorDialogs, FileIO.RecycleOption.DeletePermanently, FileIO.UICancelOption.DoNothing)
            My.Computer.FileSystem.DeleteFile(FileName, FileIO.UIOption.OnlyErrorDialogs, FileIO.RecycleOption.DeletePermanently, FileIO.UICancelOption.DoNothing)
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical + MsgBoxStyle.OkOnly)
        End Try

    End Sub

    ''' <summary>
    ''' 複製指定路徑來源檔案將工作路徑中指定檔案，並選擇是否覆蓋
    ''' </summary>
    ''' <param name="SourceFileName"></param>
    ''' <param name="DestinnationFileName"></param>
    ''' <param name="OverWrite"></param>
    ''' <remarks></remarks>
    Public Sub CopyFile(ByVal SourceFileName As String, ByVal DestinnationFileName As String, Optional ByVal OverWrite As Boolean = True)
        'Dim WorkingPath As String

        'WorkingPath = GetWorkingPath() & "\"
        Try
            My.Computer.FileSystem.CopyFile(SourceFileName, DestinnationFileName, OverWrite)
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical + MsgBoxStyle.OkOnly)
        End Try

    End Sub

    ''' <summary>
    ''' 將文字資料寫入指定文字檔
    ''' </summary>
    ''' <param name="file_Path_Name"></param> 檔案名稱
    ''' <param name="writeTextData"></param> 資料字串
    ''' <param name="DataIsAppendToFile"></param> 資料加在檔案尾部
    ''' <remarks></remarks>
    Public Sub TextData_WriteToTextFile(ByVal file_Path_Name As String, ByVal writeTextData As String, Optional ByVal DataIsAppendToFile As Boolean = True)
        If file_Path_Name Is Nothing Or writeTextData Is Nothing Then
            Exit Sub
        End If
        My.Computer.FileSystem.WriteAllText(file_Path_Name, writeTextData, DataIsAppendToFile, System.Text.Encoding.Default)

    End Sub
End Module
