<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class F021_区分選択画面
    Inherits System.Windows.Forms.Form

    'フォームがコンポーネントの一覧をクリーンアップするために dispose をオーバーライドします。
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

    'Windows フォーム デザイナーで必要です。
    Private components As System.ComponentModel.IContainer

    'メモ: 以下のプロシージャは Windows フォーム デザイナーで必要です。
    'Windows フォーム デザイナーを使用して変更できます。  
    'コード エディターを使って変更しないでください。
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.PB_再読込 = New System.Windows.Forms.Button()
        Me.PB_戻る = New System.Windows.Forms.Button()
        Me.PB_選択 = New System.Windows.Forms.Button()
        Me.PB_区分01 = New System.Windows.Forms.Button()
        Me.PB_区分02 = New System.Windows.Forms.Button()
        Me.PB_区分03 = New System.Windows.Forms.Button()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.PB_区分10 = New System.Windows.Forms.Button()
        Me.PB_区分05 = New System.Windows.Forms.Button()
        Me.PB_区分06 = New System.Windows.Forms.Button()
        Me.PB_区分07 = New System.Windows.Forms.Button()
        Me.PB_区分09 = New System.Windows.Forms.Button()
        Me.PB_区分08 = New System.Windows.Forms.Button()
        Me.PB_区分04 = New System.Windows.Forms.Button()
        Me.TB_JudgeName = New System.Windows.Forms.TextBox()
        Me.Panel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'PB_再読込
        '
        Me.PB_再読込.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.PB_再読込.Font = New System.Drawing.Font("HG丸ｺﾞｼｯｸM-PRO", 16.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.PB_再読込.Location = New System.Drawing.Point(647, 47)
        Me.PB_再読込.Name = "PB_再読込"
        Me.PB_再読込.Size = New System.Drawing.Size(141, 85)
        Me.PB_再読込.TabIndex = 2
        Me.PB_再読込.Text = "再読込" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Reload"
        Me.PB_再読込.UseVisualStyleBackColor = True
        Me.PB_再読込.Visible = False
        '
        'PB_戻る
        '
        Me.PB_戻る.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.PB_戻る.Font = New System.Drawing.Font("HG丸ｺﾞｼｯｸM-PRO", 16.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.PB_戻る.Location = New System.Drawing.Point(647, 521)
        Me.PB_戻る.Name = "PB_戻る"
        Me.PB_戻る.Size = New System.Drawing.Size(141, 79)
        Me.PB_戻る.TabIndex = 3
        Me.PB_戻る.Text = "戻る" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Back"
        Me.PB_戻る.UseVisualStyleBackColor = True
        '
        'PB_選択
        '
        Me.PB_選択.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.PB_選択.Font = New System.Drawing.Font("HG丸ｺﾞｼｯｸM-PRO", 16.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.PB_選択.Location = New System.Drawing.Point(482, 473)
        Me.PB_選択.Name = "PB_選択"
        Me.PB_選択.Size = New System.Drawing.Size(141, 82)
        Me.PB_選択.TabIndex = 4
        Me.PB_選択.Text = "選択" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Select"
        Me.PB_選択.UseVisualStyleBackColor = True
        '
        'PB_区分01
        '
        Me.PB_区分01.Font = New System.Drawing.Font("HG丸ｺﾞｼｯｸM-PRO", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.PB_区分01.Location = New System.Drawing.Point(22, 20)
        Me.PB_区分01.Name = "PB_区分01"
        Me.PB_区分01.Size = New System.Drawing.Size(513, 52)
        Me.PB_区分01.TabIndex = 1
        Me.PB_区分01.Text = "Button1"
        Me.PB_区分01.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.PB_区分01.UseVisualStyleBackColor = True
        '
        'PB_区分02
        '
        Me.PB_区分02.Font = New System.Drawing.Font("HG丸ｺﾞｼｯｸM-PRO", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.PB_区分02.Location = New System.Drawing.Point(22, 78)
        Me.PB_区分02.Name = "PB_区分02"
        Me.PB_区分02.Size = New System.Drawing.Size(513, 52)
        Me.PB_区分02.TabIndex = 2
        Me.PB_区分02.Text = "Button1"
        Me.PB_区分02.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.PB_区分02.UseVisualStyleBackColor = True
        '
        'PB_区分03
        '
        Me.PB_区分03.Font = New System.Drawing.Font("HG丸ｺﾞｼｯｸM-PRO", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.PB_区分03.Location = New System.Drawing.Point(22, 136)
        Me.PB_区分03.Name = "PB_区分03"
        Me.PB_区分03.Size = New System.Drawing.Size(513, 52)
        Me.PB_区分03.TabIndex = 3
        Me.PB_区分03.Text = "Button1"
        Me.PB_区分03.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.PB_区分03.UseVisualStyleBackColor = True
        '
        'Panel1
        '
        Me.Panel1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Panel1.AutoScroll = True
        Me.Panel1.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.Panel1.Controls.Add(Me.PB_区分10)
        Me.Panel1.Controls.Add(Me.PB_区分05)
        Me.Panel1.Controls.Add(Me.PB_区分06)
        Me.Panel1.Controls.Add(Me.PB_区分07)
        Me.Panel1.Controls.Add(Me.PB_区分09)
        Me.Panel1.Controls.Add(Me.PB_区分08)
        Me.Panel1.Controls.Add(Me.PB_区分04)
        Me.Panel1.Controls.Add(Me.PB_区分03)
        Me.Panel1.Controls.Add(Me.PB_区分02)
        Me.Panel1.Controls.Add(Me.PB_区分01)
        Me.Panel1.Location = New System.Drawing.Point(48, 94)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(575, 360)
        Me.Panel1.TabIndex = 8
        '
        'PB_区分10
        '
        Me.PB_区分10.Font = New System.Drawing.Font("HG丸ｺﾞｼｯｸM-PRO", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.PB_区分10.Location = New System.Drawing.Point(22, 556)
        Me.PB_区分10.Name = "PB_区分10"
        Me.PB_区分10.Size = New System.Drawing.Size(513, 52)
        Me.PB_区分10.TabIndex = 10
        Me.PB_区分10.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.PB_区分10.UseVisualStyleBackColor = True
        '
        'PB_区分05
        '
        Me.PB_区分05.Font = New System.Drawing.Font("HG丸ｺﾞｼｯｸM-PRO", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.PB_区分05.Location = New System.Drawing.Point(22, 260)
        Me.PB_区分05.Name = "PB_区分05"
        Me.PB_区分05.Size = New System.Drawing.Size(513, 52)
        Me.PB_区分05.TabIndex = 5
        Me.PB_区分05.Text = "Button6"
        Me.PB_区分05.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.PB_区分05.UseVisualStyleBackColor = True
        '
        'PB_区分06
        '
        Me.PB_区分06.Font = New System.Drawing.Font("HG丸ｺﾞｼｯｸM-PRO", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.PB_区分06.Location = New System.Drawing.Point(22, 318)
        Me.PB_区分06.Name = "PB_区分06"
        Me.PB_区分06.Size = New System.Drawing.Size(513, 52)
        Me.PB_区分06.TabIndex = 6
        Me.PB_区分06.Text = "Button5"
        Me.PB_区分06.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.PB_区分06.UseVisualStyleBackColor = True
        '
        'PB_区分07
        '
        Me.PB_区分07.Font = New System.Drawing.Font("HG丸ｺﾞｼｯｸM-PRO", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.PB_区分07.Location = New System.Drawing.Point(22, 376)
        Me.PB_区分07.Name = "PB_区分07"
        Me.PB_区分07.Size = New System.Drawing.Size(513, 52)
        Me.PB_区分07.TabIndex = 7
        Me.PB_区分07.Text = "Button4"
        Me.PB_区分07.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.PB_区分07.UseVisualStyleBackColor = True
        '
        'PB_区分09
        '
        Me.PB_区分09.Font = New System.Drawing.Font("HG丸ｺﾞｼｯｸM-PRO", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.PB_区分09.Location = New System.Drawing.Point(22, 492)
        Me.PB_区分09.Name = "PB_区分09"
        Me.PB_区分09.Size = New System.Drawing.Size(513, 52)
        Me.PB_区分09.TabIndex = 9
        Me.PB_区分09.Text = "Button3"
        Me.PB_区分09.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.PB_区分09.UseVisualStyleBackColor = True
        '
        'PB_区分08
        '
        Me.PB_区分08.Font = New System.Drawing.Font("HG丸ｺﾞｼｯｸM-PRO", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.PB_区分08.Location = New System.Drawing.Point(22, 434)
        Me.PB_区分08.Name = "PB_区分08"
        Me.PB_区分08.Size = New System.Drawing.Size(513, 52)
        Me.PB_区分08.TabIndex = 8
        Me.PB_区分08.Text = "Button2"
        Me.PB_区分08.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.PB_区分08.UseVisualStyleBackColor = True
        '
        'PB_区分04
        '
        Me.PB_区分04.Font = New System.Drawing.Font("HG丸ｺﾞｼｯｸM-PRO", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.PB_区分04.Location = New System.Drawing.Point(22, 195)
        Me.PB_区分04.Name = "PB_区分04"
        Me.PB_区分04.Size = New System.Drawing.Size(513, 52)
        Me.PB_区分04.TabIndex = 4
        Me.PB_区分04.Text = "Button1"
        Me.PB_区分04.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.PB_区分04.UseVisualStyleBackColor = True
        '
        'TB_JudgeName
        '
        Me.TB_JudgeName.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TB_JudgeName.BackColor = System.Drawing.Color.LightSkyBlue
        Me.TB_JudgeName.Font = New System.Drawing.Font("HG丸ｺﾞｼｯｸM-PRO", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.TB_JudgeName.Location = New System.Drawing.Point(48, 29)
        Me.TB_JudgeName.Name = "TB_JudgeName"
        Me.TB_JudgeName.Size = New System.Drawing.Size(575, 37)
        Me.TB_JudgeName.TabIndex = 9
        '
        'F021_区分選択画面
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.WhiteSmoke
        Me.ClientSize = New System.Drawing.Size(800, 612)
        Me.ControlBox = False
        Me.Controls.Add(Me.TB_JudgeName)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.PB_再読込)
        Me.Controls.Add(Me.PB_戻る)
        Me.Controls.Add(Me.PB_選択)
        Me.Name = "F021_区分選択画面"
        Me.Text = "F021_区分選択画面"
        Me.Panel1.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents PB_再読込 As Button
    Friend WithEvents PB_戻る As Button
    Friend WithEvents PB_選択 As Button
    Friend WithEvents PB_区分01 As Button
    Friend WithEvents PB_区分02 As Button
    Friend WithEvents PB_区分03 As Button
    Friend WithEvents Panel1 As Panel
    Friend WithEvents TB_JudgeName As TextBox
    Friend WithEvents PB_区分05 As Button
    Friend WithEvents PB_区分06 As Button
    Friend WithEvents PB_区分07 As Button
    Friend WithEvents PB_区分09 As Button
    Friend WithEvents PB_区分08 As Button
    Friend WithEvents PB_区分04 As Button
    Friend WithEvents PB_区分10 As Button
End Class
