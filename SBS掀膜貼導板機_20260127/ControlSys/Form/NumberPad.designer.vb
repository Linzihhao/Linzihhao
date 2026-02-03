<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class NumberPad
    Inherits System.Windows.Forms.Form

    'Form 覆寫 Dispose 以清除元件清單。
    <System.Diagnostics.DebuggerNonUserCode()> _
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
    '請不要使用程式碼編輯器進行修改。
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(NumberPad))
        Me.btnNum0 = New System.Windows.Forms.Button()
        Me.btnNum1 = New System.Windows.Forms.Button()
        Me.btnPoint = New System.Windows.Forms.Button()
        Me.btnEnter = New System.Windows.Forms.Button()
        Me.btnBackspace = New System.Windows.Forms.Button()
        Me.btnDash = New System.Windows.Forms.Button()
        Me.txtInputData = New System.Windows.Forms.TextBox()
        Me.TableLayoutPanel1 = New System.Windows.Forms.TableLayoutPanel()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.lblMin = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.lblMax = New System.Windows.Forms.Label()
        Me.btnNum6 = New System.Windows.Forms.Button()
        Me.btnNum5 = New System.Windows.Forms.Button()
        Me.btnNum7 = New System.Windows.Forms.Button()
        Me.btnNum4 = New System.Windows.Forms.Button()
        Me.btnNum8 = New System.Windows.Forms.Button()
        Me.btnNum3 = New System.Windows.Forms.Button()
        Me.btnNum9 = New System.Windows.Forms.Button()
        Me.btnNum2 = New System.Windows.Forms.Button()
        Me.TableLayoutPanel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'btnNum0
        '
        Me.btnNum0.Font = New System.Drawing.Font("Verdana", 36.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnNum0.Location = New System.Drawing.Point(10, 582)
        Me.btnNum0.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.btnNum0.Name = "btnNum0"
        Me.btnNum0.Size = New System.Drawing.Size(120, 120)
        Me.btnNum0.TabIndex = 0
        Me.btnNum0.Text = "0"
        Me.btnNum0.UseVisualStyleBackColor = True
        '
        'btnNum1
        '
        Me.btnNum1.Font = New System.Drawing.Font("Verdana", 36.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnNum1.Location = New System.Drawing.Point(10, 453)
        Me.btnNum1.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.btnNum1.Name = "btnNum1"
        Me.btnNum1.Size = New System.Drawing.Size(120, 120)
        Me.btnNum1.TabIndex = 1
        Me.btnNum1.Tag = ""
        Me.btnNum1.Text = "1"
        Me.btnNum1.UseVisualStyleBackColor = True
        '
        'btnPoint
        '
        Me.btnPoint.Font = New System.Drawing.Font("Verdana", 36.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnPoint.Location = New System.Drawing.Point(140, 582)
        Me.btnPoint.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.btnPoint.Name = "btnPoint"
        Me.btnPoint.Size = New System.Drawing.Size(120, 120)
        Me.btnPoint.TabIndex = 10
        Me.btnPoint.Text = "."
        Me.btnPoint.UseVisualStyleBackColor = True
        '
        'btnEnter
        '
        Me.btnEnter.Font = New System.Drawing.Font("Verdana", 27.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnEnter.Location = New System.Drawing.Point(398, 324)
        Me.btnEnter.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.btnEnter.Name = "btnEnter"
        Me.btnEnter.Size = New System.Drawing.Size(272, 378)
        Me.btnEnter.TabIndex = 13
        Me.btnEnter.Text = "Enter"
        Me.btnEnter.UseVisualStyleBackColor = True
        '
        'btnBackspace
        '
        Me.btnBackspace.Font = New System.Drawing.Font("Verdana", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnBackspace.Location = New System.Drawing.Point(398, 195)
        Me.btnBackspace.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.btnBackspace.Name = "btnBackspace"
        Me.btnBackspace.Size = New System.Drawing.Size(272, 120)
        Me.btnBackspace.TabIndex = 12
        Me.btnBackspace.Text = "<- Backspace"
        Me.btnBackspace.UseVisualStyleBackColor = True
        '
        'btnDash
        '
        Me.btnDash.Font = New System.Drawing.Font("Verdana", 36.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDash.Location = New System.Drawing.Point(268, 582)
        Me.btnDash.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.btnDash.Name = "btnDash"
        Me.btnDash.Size = New System.Drawing.Size(120, 120)
        Me.btnDash.TabIndex = 11
        Me.btnDash.Text = "-"
        Me.btnDash.UseVisualStyleBackColor = True
        '
        'txtInputData
        '
        Me.txtInputData.Font = New System.Drawing.Font("Verdana", 36.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtInputData.Location = New System.Drawing.Point(15, 87)
        Me.txtInputData.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.txtInputData.Name = "txtInputData"
        Me.txtInputData.Size = New System.Drawing.Size(652, 95)
        Me.txtInputData.TabIndex = 12
        Me.txtInputData.Text = "1234567890"
        Me.txtInputData.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'TableLayoutPanel1
        '
        Me.TableLayoutPanel1.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.[Single]
        Me.TableLayoutPanel1.ColumnCount = 4
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30.0!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20.0!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30.0!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20.0!))
        Me.TableLayoutPanel1.Controls.Add(Me.Label1, 0, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.lblMin, 1, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.Label3, 2, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.lblMax, 3, 0)
        Me.TableLayoutPanel1.Location = New System.Drawing.Point(15, 18)
        Me.TableLayoutPanel1.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.TableLayoutPanel1.Name = "TableLayoutPanel1"
        Me.TableLayoutPanel1.RowCount = 1
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TableLayoutPanel1.Size = New System.Drawing.Size(654, 60)
        Me.TableLayoutPanel1.TabIndex = 13
        '
        'Label1
        '
        Me.Label1.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Verdana", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(15, 12)
        Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(166, 35)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Minimum"
        '
        'lblMin
        '
        Me.lblMin.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.lblMin.AutoSize = True
        Me.lblMin.Font = New System.Drawing.Font("新細明體", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lblMin.ForeColor = System.Drawing.Color.Blue
        Me.lblMin.Location = New System.Drawing.Point(245, 14)
        Me.lblMin.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblMin.Name = "lblMin"
        Me.lblMin.Size = New System.Drawing.Size(30, 32)
        Me.lblMin.TabIndex = 1
        Me.lblMin.Text = "0"
        '
        'Label3
        '
        Me.Label3.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Verdana", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(336, 12)
        Me.Label3.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(173, 35)
        Me.Label3.TabIndex = 2
        Me.Label3.Text = "Maximum"
        '
        'lblMax
        '
        Me.lblMax.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.lblMax.AutoSize = True
        Me.lblMax.Font = New System.Drawing.Font("新細明體", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.lblMax.ForeColor = System.Drawing.Color.Blue
        Me.lblMax.Location = New System.Drawing.Point(534, 14)
        Me.lblMax.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblMax.Name = "lblMax"
        Me.lblMax.Size = New System.Drawing.Size(105, 32)
        Me.lblMax.TabIndex = 3
        Me.lblMax.Text = "999999"
        '
        'btnNum6
        '
        Me.btnNum6.Font = New System.Drawing.Font("Verdana", 36.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnNum6.Location = New System.Drawing.Point(268, 324)
        Me.btnNum6.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.btnNum6.Name = "btnNum6"
        Me.btnNum6.Size = New System.Drawing.Size(120, 120)
        Me.btnNum6.TabIndex = 6
        Me.btnNum6.Text = "6"
        Me.btnNum6.UseVisualStyleBackColor = True
        '
        'btnNum5
        '
        Me.btnNum5.Font = New System.Drawing.Font("Verdana", 36.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnNum5.Location = New System.Drawing.Point(140, 324)
        Me.btnNum5.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.btnNum5.Name = "btnNum5"
        Me.btnNum5.Size = New System.Drawing.Size(120, 120)
        Me.btnNum5.TabIndex = 5
        Me.btnNum5.Text = "5"
        Me.btnNum5.UseVisualStyleBackColor = True
        '
        'btnNum7
        '
        Me.btnNum7.Font = New System.Drawing.Font("Verdana", 36.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnNum7.Location = New System.Drawing.Point(10, 195)
        Me.btnNum7.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.btnNum7.Name = "btnNum7"
        Me.btnNum7.Size = New System.Drawing.Size(120, 120)
        Me.btnNum7.TabIndex = 7
        Me.btnNum7.Text = "7"
        Me.btnNum7.UseVisualStyleBackColor = True
        '
        'btnNum4
        '
        Me.btnNum4.Font = New System.Drawing.Font("Verdana", 36.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnNum4.Location = New System.Drawing.Point(10, 324)
        Me.btnNum4.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.btnNum4.Name = "btnNum4"
        Me.btnNum4.Size = New System.Drawing.Size(120, 120)
        Me.btnNum4.TabIndex = 14
        Me.btnNum4.Text = "4"
        Me.btnNum4.UseVisualStyleBackColor = True
        '
        'btnNum8
        '
        Me.btnNum8.Font = New System.Drawing.Font("Verdana", 36.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnNum8.Location = New System.Drawing.Point(140, 195)
        Me.btnNum8.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.btnNum8.Name = "btnNum8"
        Me.btnNum8.Size = New System.Drawing.Size(120, 120)
        Me.btnNum8.TabIndex = 15
        Me.btnNum8.Text = "8"
        Me.btnNum8.UseVisualStyleBackColor = True
        '
        'btnNum3
        '
        Me.btnNum3.Font = New System.Drawing.Font("Verdana", 36.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnNum3.Location = New System.Drawing.Point(268, 453)
        Me.btnNum3.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.btnNum3.Name = "btnNum3"
        Me.btnNum3.Size = New System.Drawing.Size(120, 120)
        Me.btnNum3.TabIndex = 16
        Me.btnNum3.Tag = ""
        Me.btnNum3.Text = "3"
        Me.btnNum3.UseVisualStyleBackColor = True
        '
        'btnNum9
        '
        Me.btnNum9.Font = New System.Drawing.Font("Verdana", 36.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnNum9.Location = New System.Drawing.Point(268, 195)
        Me.btnNum9.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.btnNum9.Name = "btnNum9"
        Me.btnNum9.Size = New System.Drawing.Size(120, 120)
        Me.btnNum9.TabIndex = 17
        Me.btnNum9.Text = "9"
        Me.btnNum9.UseVisualStyleBackColor = True
        '
        'btnNum2
        '
        Me.btnNum2.Font = New System.Drawing.Font("Verdana", 36.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnNum2.Location = New System.Drawing.Point(140, 453)
        Me.btnNum2.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.btnNum2.Name = "btnNum2"
        Me.btnNum2.Size = New System.Drawing.Size(120, 120)
        Me.btnNum2.TabIndex = 18
        Me.btnNum2.Tag = ""
        Me.btnNum2.Text = "2"
        Me.btnNum2.UseVisualStyleBackColor = True
        '
        'NumberPad
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 18.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(682, 717)
        Me.Controls.Add(Me.btnNum2)
        Me.Controls.Add(Me.btnNum9)
        Me.Controls.Add(Me.btnNum3)
        Me.Controls.Add(Me.btnNum8)
        Me.Controls.Add(Me.btnNum4)
        Me.Controls.Add(Me.btnNum7)
        Me.Controls.Add(Me.btnNum5)
        Me.Controls.Add(Me.btnNum6)
        Me.Controls.Add(Me.TableLayoutPanel1)
        Me.Controls.Add(Me.btnNum0)
        Me.Controls.Add(Me.btnPoint)
        Me.Controls.Add(Me.btnDash)
        Me.Controls.Add(Me.txtInputData)
        Me.Controls.Add(Me.btnNum1)
        Me.Controls.Add(Me.btnBackspace)
        Me.Controls.Add(Me.btnEnter)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.MaximizeBox = False
        Me.Name = "NumberPad"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "NumbePad"
        Me.TableLayoutPanel1.ResumeLayout(False)
        Me.TableLayoutPanel1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents btnNum0 As System.Windows.Forms.Button
    Friend WithEvents btnNum1 As System.Windows.Forms.Button
    Friend WithEvents btnDash As System.Windows.Forms.Button
    Friend WithEvents btnPoint As System.Windows.Forms.Button
    Friend WithEvents btnEnter As System.Windows.Forms.Button
    Friend WithEvents btnBackspace As System.Windows.Forms.Button
    Friend WithEvents txtInputData As System.Windows.Forms.TextBox
    Friend WithEvents TableLayoutPanel1 As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents lblMin As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents lblMax As System.Windows.Forms.Label
    Friend WithEvents btnNum6 As System.Windows.Forms.Button
    Friend WithEvents btnNum5 As System.Windows.Forms.Button
    Friend WithEvents btnNum7 As System.Windows.Forms.Button
    Friend WithEvents btnNum4 As System.Windows.Forms.Button
    Friend WithEvents btnNum8 As System.Windows.Forms.Button
    Friend WithEvents btnNum3 As System.Windows.Forms.Button
    Friend WithEvents btnNum9 As System.Windows.Forms.Button
    Friend WithEvents btnNum2 As System.Windows.Forms.Button
End Class
