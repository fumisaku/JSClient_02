<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class F001_Main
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
        Me.components = New System.ComponentModel.Container()
        Me.LB_LABEL = New System.Windows.Forms.Label()
        Me.PB_Reconnect = New System.Windows.Forms.Button()
        Me.Timer_sendTimeout = New System.Windows.Forms.Timer(Me.components)
        Me.Button1 = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'LB_LABEL
        '
        Me.LB_LABEL.AutoSize = True
        Me.LB_LABEL.Font = New System.Drawing.Font("MS UI Gothic", 24.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.LB_LABEL.Location = New System.Drawing.Point(205, 47)
        Me.LB_LABEL.Name = "LB_LABEL"
        Me.LB_LABEL.Size = New System.Drawing.Size(328, 40)
        Me.LB_LABEL.TabIndex = 0
        Me.LB_LABEL.Text = "サーバーとの接続中"
        '
        'PB_Reconnect
        '
        Me.PB_Reconnect.Font = New System.Drawing.Font("MS UI Gothic", 24.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.PB_Reconnect.Location = New System.Drawing.Point(202, 131)
        Me.PB_Reconnect.Name = "PB_Reconnect"
        Me.PB_Reconnect.Size = New System.Drawing.Size(320, 59)
        Me.PB_Reconnect.TabIndex = 1
        Me.PB_Reconnect.Text = "Reconnect"
        Me.PB_Reconnect.UseVisualStyleBackColor = True
        '
        'Timer_sendTimeout
        '
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(659, 108)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(70, 39)
        Me.Button1.TabIndex = 2
        Me.Button1.Text = "Button1"
        Me.Button1.UseVisualStyleBackColor = True
        Me.Button1.Visible = False
        '
        'F001_Main
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(766, 216)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.PB_Reconnect)
        Me.Controls.Add(Me.LB_LABEL)
        Me.Name = "F001_Main"
        Me.Text = "F001_Main"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents LB_LABEL As Label
    Friend WithEvents PB_Reconnect As Button
    Friend WithEvents Timer_sendTimeout As Timer
    Friend WithEvents Button1 As Button
End Class
