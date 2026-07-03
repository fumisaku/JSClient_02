<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class SendDialog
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
        Me.LB_Msg = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'LB_Msg
        '
        Me.LB_Msg.AutoSize = True
        Me.LB_Msg.Font = New System.Drawing.Font("MS UI Gothic", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.LB_Msg.Location = New System.Drawing.Point(79, 63)
        Me.LB_Msg.Name = "LB_Msg"
        Me.LB_Msg.Size = New System.Drawing.Size(203, 40)
        Me.LB_Msg.TabIndex = 0
        Me.LB_Msg.Text = "送信中・・・"
        '
        'SendDialog
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(376, 171)
        Me.Controls.Add(Me.LB_Msg)
        Me.Name = "SendDialog"
        Me.Text = "SendDialog"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents LB_Msg As Label
End Class
