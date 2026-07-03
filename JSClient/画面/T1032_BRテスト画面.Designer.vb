<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class T1032_BRテスト画面
    Inherits System.Windows.Forms.Form

    'フォームがコンポーネントの一覧をクリーンアップするために dispose をオーバーライドします。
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

    'Windows フォーム デザイナーで必要です。
    Private components As System.ComponentModel.IContainer

    'メモ: 以下のプロシージャは Windows フォーム デザイナーで必要です。
    'Windows フォーム デザイナーを使用して変更できます。  
    'コード エディターを使って変更しないでください。
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.TB_区分 = New System.Windows.Forms.TextBox()
        Me.TB_ラウンド = New System.Windows.Forms.TextBox()
        Me.PB_SEND = New System.Windows.Forms.Button()
        Me.DGV_01 = New System.Windows.Forms.DataGridView()
        Me.TB_FileName = New System.Windows.Forms.TextBox()
        Me.PB_READ = New System.Windows.Forms.Button()
        Me.PB_A = New System.Windows.Forms.Button()
        Me.PB_B = New System.Windows.Forms.Button()
        Me.PB_C = New System.Windows.Forms.Button()
        Me.PB_D = New System.Windows.Forms.Button()
        Me.PB_E = New System.Windows.Forms.Button()
        CType(Me.DGV_01, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'TB_区分
        '
        Me.TB_区分.Font = New System.Drawing.Font("MS UI Gothic", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.TB_区分.Location = New System.Drawing.Point(83, 12)
        Me.TB_区分.Name = "TB_区分"
        Me.TB_区分.Size = New System.Drawing.Size(772, 30)
        Me.TB_区分.TabIndex = 0
        '
        'TB_ラウンド
        '
        Me.TB_ラウンド.Font = New System.Drawing.Font("MS UI Gothic", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.TB_ラウンド.Location = New System.Drawing.Point(881, 12)
        Me.TB_ラウンド.Name = "TB_ラウンド"
        Me.TB_ラウンド.Size = New System.Drawing.Size(293, 30)
        Me.TB_ラウンド.TabIndex = 1
        '
        'PB_SEND
        '
        Me.PB_SEND.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.PB_SEND.Font = New System.Drawing.Font("MS UI Gothic", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.PB_SEND.Location = New System.Drawing.Point(985, 599)
        Me.PB_SEND.Name = "PB_SEND"
        Me.PB_SEND.Size = New System.Drawing.Size(189, 73)
        Me.PB_SEND.TabIndex = 2
        Me.PB_SEND.Text = "SEND"
        Me.PB_SEND.UseVisualStyleBackColor = True
        '
        'DGV_01
        '
        Me.DGV_01.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DGV_01.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DGV_01.Location = New System.Drawing.Point(74, 61)
        Me.DGV_01.Name = "DGV_01"
        Me.DGV_01.RowHeadersWidth = 51
        Me.DGV_01.RowTemplate.Height = 24
        Me.DGV_01.Size = New System.Drawing.Size(1100, 464)
        Me.DGV_01.TabIndex = 3
        '
        'TB_FileName
        '
        Me.TB_FileName.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.TB_FileName.Font = New System.Drawing.Font("MS UI Gothic", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.TB_FileName.Location = New System.Drawing.Point(74, 599)
        Me.TB_FileName.Name = "TB_FileName"
        Me.TB_FileName.Size = New System.Drawing.Size(498, 30)
        Me.TB_FileName.TabIndex = 4
        Me.TB_FileName.Text = "BRTestData_01.csv"
        '
        'PB_READ
        '
        Me.PB_READ.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.PB_READ.Font = New System.Drawing.Font("MS UI Gothic", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.PB_READ.Location = New System.Drawing.Point(450, 647)
        Me.PB_READ.Name = "PB_READ"
        Me.PB_READ.Size = New System.Drawing.Size(122, 34)
        Me.PB_READ.TabIndex = 5
        Me.PB_READ.Text = "READ"
        Me.PB_READ.UseVisualStyleBackColor = True
        '
        'PB_A
        '
        Me.PB_A.Font = New System.Drawing.Font("MS UI Gothic", 16.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.PB_A.Location = New System.Drawing.Point(766, 543)
        Me.PB_A.Name = "PB_A"
        Me.PB_A.Size = New System.Drawing.Size(74, 43)
        Me.PB_A.TabIndex = 6
        Me.PB_A.Text = "A"
        Me.PB_A.UseVisualStyleBackColor = True
        '
        'PB_B
        '
        Me.PB_B.Font = New System.Drawing.Font("MS UI Gothic", 16.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.PB_B.Location = New System.Drawing.Point(846, 543)
        Me.PB_B.Name = "PB_B"
        Me.PB_B.Size = New System.Drawing.Size(74, 43)
        Me.PB_B.TabIndex = 7
        Me.PB_B.Text = "B"
        Me.PB_B.UseVisualStyleBackColor = True
        '
        'PB_C
        '
        Me.PB_C.Font = New System.Drawing.Font("MS UI Gothic", 16.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.PB_C.Location = New System.Drawing.Point(926, 543)
        Me.PB_C.Name = "PB_C"
        Me.PB_C.Size = New System.Drawing.Size(74, 43)
        Me.PB_C.TabIndex = 8
        Me.PB_C.Text = "C"
        Me.PB_C.UseVisualStyleBackColor = True
        '
        'PB_D
        '
        Me.PB_D.Font = New System.Drawing.Font("MS UI Gothic", 16.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.PB_D.Location = New System.Drawing.Point(1006, 543)
        Me.PB_D.Name = "PB_D"
        Me.PB_D.Size = New System.Drawing.Size(74, 43)
        Me.PB_D.TabIndex = 9
        Me.PB_D.Text = "D"
        Me.PB_D.UseVisualStyleBackColor = True
        '
        'PB_E
        '
        Me.PB_E.Font = New System.Drawing.Font("MS UI Gothic", 16.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.PB_E.Location = New System.Drawing.Point(1086, 543)
        Me.PB_E.Name = "PB_E"
        Me.PB_E.Size = New System.Drawing.Size(74, 43)
        Me.PB_E.TabIndex = 10
        Me.PB_E.Text = "E"
        Me.PB_E.UseVisualStyleBackColor = True
        '
        'T1032_BRテスト画面
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.Info
        Me.ClientSize = New System.Drawing.Size(1249, 721)
        Me.Controls.Add(Me.PB_E)
        Me.Controls.Add(Me.PB_D)
        Me.Controls.Add(Me.PB_C)
        Me.Controls.Add(Me.PB_B)
        Me.Controls.Add(Me.PB_A)
        Me.Controls.Add(Me.PB_READ)
        Me.Controls.Add(Me.TB_FileName)
        Me.Controls.Add(Me.DGV_01)
        Me.Controls.Add(Me.PB_SEND)
        Me.Controls.Add(Me.TB_ラウンド)
        Me.Controls.Add(Me.TB_区分)
        Me.Name = "T1032_BRテスト画面"
        Me.Text = "T1032_BRテスト画面"
        CType(Me.DGV_01, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents TB_区分 As TextBox
    Friend WithEvents TB_ラウンド As TextBox
    Friend WithEvents PB_SEND As Button
    Friend WithEvents DGV_01 As DataGridView
    Friend WithEvents TB_FileName As TextBox
    Friend WithEvents PB_READ As Button
    Friend WithEvents PB_A As Button
    Friend WithEvents PB_B As Button
    Friend WithEvents PB_C As Button
    Friend WithEvents PB_D As Button
    Friend WithEvents PB_E As Button
End Class
