Module API_Module
    Declare Function WritePrivateProfileString Lib "kernel32" Alias "WritePrivateProfileStringA" (ByVal lpApplicationName As String, ByVal lpKeyName As String, ByVal lpString As String, ByVal lpFileName As String) As Long
    Declare Function GetPrivateProfileString Lib "kernel32" Alias "GetPrivateProfileStringA" (ByVal lpApplicationName As String, ByVal lpKeyName As String, ByVal lpDefault As String, ByVal lpReturnedString As String, ByVal nSize As Int32, ByVal lpFileName As String) As Int32
    Declare Function ExitWindowsEx Lib "user32" (ByVal uFlags As Long, ByVal dwReserved As Long) As Long

    Public Function ReadINI(ByVal Section As String, ByVal AppName As String, ByVal lpDefault As String, ByVal FileName As String) As String
        Dim Str As String = ""
        Str = LSet(Str, 512)
        '//调用第一个API
        Dim aa As Integer = GetPrivateProfileString(Section, AppName, lpDefault, Str, Len(Str), FileName)
        If Left(Str, InStr(Str, Chr(0)) - 1) = Nothing Then Return "Error"
        Return Left(Str, InStr(Str, Chr(0)) - 1)

    End Function

    Public Sub WriteINI(ByVal Section As String, ByVal AppName As String, ByVal lpDefault As String, ByVal FileName As String)
        Dim Str As String = ""
        Str = LSet(Str, 512)
        '//调用第一个API
        WritePrivateProfileString(Section, AppName, lpDefault, FileName)
        'Return Microsoft.VisualBasic.Left(Str, InStr(Str, Chr(0)) - 1)
    End Sub

End Module
