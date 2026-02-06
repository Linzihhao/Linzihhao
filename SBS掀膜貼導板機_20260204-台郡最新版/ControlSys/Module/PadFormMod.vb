Module PadFormMod

    Public Class NumberParameters

        Public MaxValue As Integer
        Public MinValue As Integer
        Public FormName As String

        Public Function NumberPadInput() As String

            NumberPad.Text = FormName
            NumberPad.lblMin.Text = MinValue
            NumberPad.lblMax.Text = MaxValue
            NumberPad.ShowDialog()
            Return InputString

        End Function


    End Class

    Public Class AlphaParameters

        Public FormName As String
        Public Function AlphaPadInput() As String

            AlphaPad.Text = FormName
            AlphaPad.ShowDialog()
            Return InputString

        End Function
    End Class



End Module
