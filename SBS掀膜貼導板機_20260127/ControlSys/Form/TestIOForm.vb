Imports VB = Microsoft.VisualBasic

Public Class TestIO_Form
    Public Filename As String
    Public TempString As String
    '2018/08/10 Rex
    Private BtnJogTrig As Boolean
    Private JogDir As Integer
    Private CardIdx As Integer          '2020/10/06 Rex

    Private Sub TestIO_Form_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Dim i As Short
        Dim TempString1 As String

        Me.Text = "IO Display"
        '
        Dim In_Sum As Integer = DMCard(CardIdx).Num_IN64 * DMC.emIO_Type.RM64 + DMCard(CardIdx).Num_IN32 * DMC.emIO_Type.RM32       '2020/10/06 Rex
        Dim Out_Sum As Integer = DMCard(CardIdx).Num_OUT64 * DMC.emIO_Type.RM64 + DMCard(CardIdx).Num_OUT32 * DMC.emIO_Type.RM32    '2020/10/06 Rex

        '寫入[IO_Form_IN]   '2020/10/06 Rex
        For i = 0 To In_Sum - 1
            TempString1 = "Check1" + "(" + Trim(i) + ")"
            TempString1 = ReadINI("IO_Form_IN", TempString1, TempString, Ch_Filename)

            Dim check As CheckBox = Me.TabControl1.TabPages.Item(i \ 32).Controls("CheckBox" & (i + 1).ToString)
            check.Text = TempString1
        Next
        '
        '寫入[IO_Form_Out]  '2020/10/06 Rex
        For i = 0 To Out_Sum - 1
            TempString1 = "Check2" + "(" + Trim(i) + ")"
            TempString1 = ReadINI("IO_Form_Out", TempString1, TempString, Ch_Filename)

            Dim check As CheckBox = Me.TabControl2.TabPages.Item(i \ 32).Controls("CheckBox" & (i + 1 + 192).ToString)
            check.Text = TempString1
        Next
        '
        If Software > 0 Then
            Scantimer1.Interval = 50
            Scantimer1.Enabled = True
        End If

    End Sub
    Private Sub Scantimer1_Elapsed(sender As Object, e As Timers.ElapsedEventArgs) Handles Scantimer1.Elapsed
        Dim In_Sum As Integer = DMCard(CardIdx).Num_IN64 * DMC.emIO_Type.RM64 + DMCard(CardIdx).Num_IN32 * DMC.emIO_Type.RM32       '2020/10/06 Rex
        Dim Out_Sum As Integer = DMCard(CardIdx).Num_OUT64 * DMC.emIO_Type.RM64 + DMCard(CardIdx).Num_OUT32 * DMC.emIO_Type.RM32    '2020/10/06 Rex

        Scantimer1.Stop()       '2021/08/06 Rex

        'Reflash In. State   '2020/10/06 Rex
        For i As Integer = 0 To In_Sum - 1
            Dim check As CheckBox = Me.TabControl1.TabPages.Item(i \ 32).Controls("CheckBox" & (i + 1).ToString)
            check.Checked = DMCard(CardIdx).D_IN.Status_B(i)
            If check.Checked Then
                check.BackColor = Color.LawnGreen
            Else
                check.BackColor = Color.White
            End If
        Next
        'Reflash Out. State  '2020/10/06 Rex
        For i As Integer = 0 To Out_Sum - 1
            Dim check As CheckBox = Me.TabControl2.TabPages.Item(i \ 32).Controls("CheckBox" & (i + 1 + 192).ToString)

            If UserPermission = 1 Then          '2020/10/06 Rex
                check.Enabled = True
            Else
                check.Enabled = False
            End If

            DMCard(CardIdx).D_OUT.Status_B(i) = check.Checked
            If check.Checked Then
                check.BackColor = Color.LawnGreen
            Else
                check.BackColor = Color.White
            End If
        Next

        Scantimer1.Start()      '2021/08/06 Rex

    End Sub

    Private Sub btn_exit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_exit.Click
        Scantimer1.Enabled = False
        Me.Close()
    End Sub

    Private Sub BtnPrevIdx_Click(sender As Object, e As EventArgs) Handles BtnPrevIdx.Click     '2020/10/06 Rex
        If CardIdx > 0 Then
            CardIdx -= 1
            lbl_LineName.Text = "Product Line：" + (CardIdx + 1).ToString
        End If
    End Sub

    Private Sub BtnNextIdx_Click(sender As Object, e As EventArgs) Handles BtnNextIdx.Click     '2020/10/06 Rex
        If CardIdx < Num_DMCard - 1 Then
            CardIdx += 1
            lbl_LineName.Text = "Product Line：" + (CardIdx + 1).ToString
        End If
    End Sub

End Class