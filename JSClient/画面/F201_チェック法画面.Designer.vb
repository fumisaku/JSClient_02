<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class F201_チェック法画面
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
        Me.PB_HELP = New System.Windows.Forms.Button()
        Me.LB_タイマー = New System.Windows.Forms.Label()
        Me.PB_Send = New System.Windows.Forms.Button()
        Me.LB_残C = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.LB_現在 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.LB_H毎UP数 = New System.Windows.Forms.Label()
        Me.LB_UP予定数 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.LB_種目05 = New System.Windows.Forms.Label()
        Me.LB_種目04 = New System.Windows.Forms.Label()
        Me.LB_種目03 = New System.Windows.Forms.Label()
        Me.LB_種目02 = New System.Windows.Forms.Label()
        Me.LB_ヒート数 = New System.Windows.Forms.Label()
        Me.LB_種目01 = New System.Windows.Forms.Label()
        Me.LB_出場組数 = New System.Windows.Forms.Label()
        Me.LB_種目LB = New System.Windows.Forms.Label()
        Me.LB_出場組数LB = New System.Windows.Forms.Label()
        Me.LB_Judge = New System.Windows.Forms.Label()
        Me.LB_Heat数LB = New System.Windows.Forms.Label()
        Me.LB_種目名 = New System.Windows.Forms.Label()
        Me.LB_区分名 = New System.Windows.Forms.Label()
        Me.FLP_01 = New System.Windows.Forms.FlowLayoutPanel()
        Me.PB_UU = New System.Windows.Forms.Button()
        Me.PB_DD = New System.Windows.Forms.Button()
        Me.PB_前H = New System.Windows.Forms.Button()
        Me.PB_次H = New System.Windows.Forms.Button()
        Me.Timer2 = New System.Windows.Forms.Timer(Me.components)
        Me.SuspendLayout()
        '
        'PB_HELP
        '
        Me.PB_HELP.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.PB_HELP.BackColor = System.Drawing.Color.LightSalmon
        Me.PB_HELP.Font = New System.Drawing.Font("MS UI Gothic", 36.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.PB_HELP.Location = New System.Drawing.Point(1075, 631)
        Me.PB_HELP.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.PB_HELP.Name = "PB_HELP"
        Me.PB_HELP.Size = New System.Drawing.Size(241, 80)
        Me.PB_HELP.TabIndex = 306
        Me.PB_HELP.Text = "HELP"
        Me.PB_HELP.UseVisualStyleBackColor = False
        '
        'LB_タイマー
        '
        Me.LB_タイマー.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.LB_タイマー.BackColor = System.Drawing.Color.DodgerBlue
        Me.LB_タイマー.Font = New System.Drawing.Font("ＭＳ Ｐゴシック", 36.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.LB_タイマー.Location = New System.Drawing.Point(313, 631)
        Me.LB_タイマー.Name = "LB_タイマー"
        Me.LB_タイマー.Size = New System.Drawing.Size(295, 80)
        Me.LB_タイマー.TabIndex = 305
        Me.LB_タイマー.Text = "P:99:99"
        Me.LB_タイマー.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'PB_Send
        '
        Me.PB_Send.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.PB_Send.BackColor = System.Drawing.SystemColors.ButtonShadow
        Me.PB_Send.Enabled = False
        Me.PB_Send.Font = New System.Drawing.Font("MS UI Gothic", 36.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.PB_Send.ForeColor = System.Drawing.Color.Black
        Me.PB_Send.Location = New System.Drawing.Point(49, 631)
        Me.PB_Send.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.PB_Send.Name = "PB_Send"
        Me.PB_Send.Size = New System.Drawing.Size(241, 80)
        Me.PB_Send.TabIndex = 304
        Me.PB_Send.Text = "SEND"
        Me.PB_Send.UseVisualStyleBackColor = False
        '
        'LB_残C
        '
        Me.LB_残C.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.LB_残C.BackColor = System.Drawing.Color.White
        Me.LB_残C.Font = New System.Drawing.Font("HG丸ｺﾞｼｯｸM-PRO", 16.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.LB_残C.Location = New System.Drawing.Point(614, 170)
        Me.LB_残C.Name = "LB_残C"
        Me.LB_残C.Size = New System.Drawing.Size(218, 34)
        Me.LB_残C.TabIndex = 302
        Me.LB_残C.Text = "6チェック"
        Me.LB_残C.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label8
        '
        Me.Label8.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.Label8.BackColor = System.Drawing.Color.LightSteelBlue
        Me.Label8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label8.Font = New System.Drawing.Font("HG丸ｺﾞｼｯｸM-PRO", 16.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label8.Location = New System.Drawing.Point(446, 170)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(162, 34)
        Me.Label8.TabIndex = 301
        Me.Label8.Text = "あと"
        Me.Label8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'LB_現在
        '
        Me.LB_現在.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.LB_現在.BackColor = System.Drawing.Color.White
        Me.LB_現在.Font = New System.Drawing.Font("HG丸ｺﾞｼｯｸM-PRO", 16.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.LB_現在.Location = New System.Drawing.Point(189, 170)
        Me.LB_現在.Name = "LB_現在"
        Me.LB_現在.Size = New System.Drawing.Size(218, 34)
        Me.LB_現在.TabIndex = 300
        Me.LB_現在.Text = "18チェック"
        Me.LB_現在.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label6
        '
        Me.Label6.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.Label6.BackColor = System.Drawing.Color.LightSteelBlue
        Me.Label6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label6.Font = New System.Drawing.Font("HG丸ｺﾞｼｯｸM-PRO", 16.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label6.Location = New System.Drawing.Point(4, 170)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(179, 34)
        Me.Label6.TabIndex = 299
        Me.Label6.Text = "現在"
        Me.Label6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'LB_H毎UP数
        '
        Me.LB_H毎UP数.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.LB_H毎UP数.BackColor = System.Drawing.Color.White
        Me.LB_H毎UP数.Font = New System.Drawing.Font("HG丸ｺﾞｼｯｸM-PRO", 16.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.LB_H毎UP数.Location = New System.Drawing.Point(617, 109)
        Me.LB_H毎UP数.Name = "LB_H毎UP数"
        Me.LB_H毎UP数.Size = New System.Drawing.Size(179, 34)
        Me.LB_H毎UP数.TabIndex = 298
        Me.LB_H毎UP数.Text = "6～7組"
        Me.LB_H毎UP数.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'LB_UP予定数
        '
        Me.LB_UP予定数.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.LB_UP予定数.BackColor = System.Drawing.Color.White
        Me.LB_UP予定数.Font = New System.Drawing.Font("HG丸ｺﾞｼｯｸM-PRO", 16.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.LB_UP予定数.Location = New System.Drawing.Point(189, 109)
        Me.LB_UP予定数.Name = "LB_UP予定数"
        Me.LB_UP予定数.Size = New System.Drawing.Size(171, 34)
        Me.LB_UP予定数.TabIndex = 297
        Me.LB_UP予定数.Text = "24組"
        Me.LB_UP予定数.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label3
        '
        Me.Label3.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.Label3.BackColor = System.Drawing.Color.LightSteelBlue
        Me.Label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label3.Font = New System.Drawing.Font("HG丸ｺﾞｼｯｸM-PRO", 16.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label3.Location = New System.Drawing.Point(4, 109)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(179, 34)
        Me.Label3.TabIndex = 296
        Me.Label3.Text = "UP数"
        Me.Label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label4
        '
        Me.Label4.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.Label4.BackColor = System.Drawing.Color.LightSteelBlue
        Me.Label4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label4.Font = New System.Drawing.Font("HG丸ｺﾞｼｯｸM-PRO", 16.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label4.Location = New System.Drawing.Point(389, 109)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(219, 34)
        Me.Label4.TabIndex = 295
        Me.Label4.Text = "1ヒート当り"
        Me.Label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'LB_種目05
        '
        Me.LB_種目05.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.LB_種目05.BackColor = System.Drawing.Color.White
        Me.LB_種目05.Font = New System.Drawing.Font("HG丸ｺﾞｼｯｸM-PRO", 16.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.LB_種目05.Location = New System.Drawing.Point(1269, 64)
        Me.LB_種目05.Name = "LB_種目05"
        Me.LB_種目05.Size = New System.Drawing.Size(74, 34)
        Me.LB_種目05.TabIndex = 294
        Me.LB_種目05.Text = "W"
        Me.LB_種目05.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'LB_種目04
        '
        Me.LB_種目04.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.LB_種目04.BackColor = System.Drawing.Color.White
        Me.LB_種目04.Font = New System.Drawing.Font("HG丸ｺﾞｼｯｸM-PRO", 16.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.LB_種目04.Location = New System.Drawing.Point(1189, 64)
        Me.LB_種目04.Name = "LB_種目04"
        Me.LB_種目04.Size = New System.Drawing.Size(74, 34)
        Me.LB_種目04.TabIndex = 293
        Me.LB_種目04.Text = "W"
        Me.LB_種目04.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'LB_種目03
        '
        Me.LB_種目03.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.LB_種目03.BackColor = System.Drawing.Color.White
        Me.LB_種目03.Font = New System.Drawing.Font("HG丸ｺﾞｼｯｸM-PRO", 16.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.LB_種目03.Location = New System.Drawing.Point(1109, 64)
        Me.LB_種目03.Name = "LB_種目03"
        Me.LB_種目03.Size = New System.Drawing.Size(74, 34)
        Me.LB_種目03.TabIndex = 292
        Me.LB_種目03.Text = "W"
        Me.LB_種目03.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'LB_種目02
        '
        Me.LB_種目02.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.LB_種目02.BackColor = System.Drawing.Color.White
        Me.LB_種目02.Font = New System.Drawing.Font("HG丸ｺﾞｼｯｸM-PRO", 16.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.LB_種目02.Location = New System.Drawing.Point(1029, 64)
        Me.LB_種目02.Name = "LB_種目02"
        Me.LB_種目02.Size = New System.Drawing.Size(74, 34)
        Me.LB_種目02.TabIndex = 291
        Me.LB_種目02.Text = "W"
        Me.LB_種目02.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'LB_ヒート数
        '
        Me.LB_ヒート数.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.LB_ヒート数.BackColor = System.Drawing.Color.White
        Me.LB_ヒート数.Font = New System.Drawing.Font("HG丸ｺﾞｼｯｸM-PRO", 16.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.LB_ヒート数.Location = New System.Drawing.Point(617, 64)
        Me.LB_ヒート数.Name = "LB_ヒート数"
        Me.LB_ヒート数.Size = New System.Drawing.Size(179, 34)
        Me.LB_ヒート数.TabIndex = 290
        Me.LB_ヒート数.Text = "6H"
        Me.LB_ヒート数.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'LB_種目01
        '
        Me.LB_種目01.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.LB_種目01.BackColor = System.Drawing.Color.White
        Me.LB_種目01.Font = New System.Drawing.Font("HG丸ｺﾞｼｯｸM-PRO", 16.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.LB_種目01.Location = New System.Drawing.Point(949, 64)
        Me.LB_種目01.Name = "LB_種目01"
        Me.LB_種目01.Size = New System.Drawing.Size(74, 34)
        Me.LB_種目01.TabIndex = 289
        Me.LB_種目01.Text = "W"
        Me.LB_種目01.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'LB_出場組数
        '
        Me.LB_出場組数.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.LB_出場組数.BackColor = System.Drawing.Color.White
        Me.LB_出場組数.Font = New System.Drawing.Font("HG丸ｺﾞｼｯｸM-PRO", 16.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.LB_出場組数.Location = New System.Drawing.Point(189, 64)
        Me.LB_出場組数.Name = "LB_出場組数"
        Me.LB_出場組数.Size = New System.Drawing.Size(171, 34)
        Me.LB_出場組数.TabIndex = 288
        Me.LB_出場組数.Text = "76組"
        Me.LB_出場組数.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'LB_種目LB
        '
        Me.LB_種目LB.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.LB_種目LB.BackColor = System.Drawing.Color.LightSteelBlue
        Me.LB_種目LB.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.LB_種目LB.Font = New System.Drawing.Font("HG丸ｺﾞｼｯｸM-PRO", 16.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.LB_種目LB.Location = New System.Drawing.Point(812, 64)
        Me.LB_種目LB.Name = "LB_種目LB"
        Me.LB_種目LB.Size = New System.Drawing.Size(131, 34)
        Me.LB_種目LB.TabIndex = 287
        Me.LB_種目LB.Text = "種目"
        Me.LB_種目LB.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'LB_出場組数LB
        '
        Me.LB_出場組数LB.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.LB_出場組数LB.BackColor = System.Drawing.Color.LightSteelBlue
        Me.LB_出場組数LB.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.LB_出場組数LB.Font = New System.Drawing.Font("HG丸ｺﾞｼｯｸM-PRO", 16.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.LB_出場組数LB.Location = New System.Drawing.Point(4, 64)
        Me.LB_出場組数LB.Name = "LB_出場組数LB"
        Me.LB_出場組数LB.Size = New System.Drawing.Size(179, 34)
        Me.LB_出場組数LB.TabIndex = 286
        Me.LB_出場組数LB.Text = "出場組数"
        Me.LB_出場組数LB.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'LB_Judge
        '
        Me.LB_Judge.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.LB_Judge.BackColor = System.Drawing.Color.White
        Me.LB_Judge.Font = New System.Drawing.Font("HG丸ｺﾞｼｯｸM-PRO", 16.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.LB_Judge.Location = New System.Drawing.Point(934, 10)
        Me.LB_Judge.Name = "LB_Judge"
        Me.LB_Judge.Size = New System.Drawing.Size(410, 34)
        Me.LB_Judge.TabIndex = 285
        Me.LB_Judge.Text = "A 佐倉　文彦"
        Me.LB_Judge.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'LB_Heat数LB
        '
        Me.LB_Heat数LB.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.LB_Heat数LB.BackColor = System.Drawing.Color.LightSteelBlue
        Me.LB_Heat数LB.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.LB_Heat数LB.Font = New System.Drawing.Font("HG丸ｺﾞｼｯｸM-PRO", 16.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.LB_Heat数LB.Location = New System.Drawing.Point(389, 64)
        Me.LB_Heat数LB.Name = "LB_Heat数LB"
        Me.LB_Heat数LB.Size = New System.Drawing.Size(219, 34)
        Me.LB_Heat数LB.TabIndex = 284
        Me.LB_Heat数LB.Text = "Heat数"
        Me.LB_Heat数LB.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'LB_種目名
        '
        Me.LB_種目名.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.LB_種目名.BackColor = System.Drawing.Color.White
        Me.LB_種目名.Font = New System.Drawing.Font("HG丸ｺﾞｼｯｸM-PRO", 16.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.LB_種目名.Location = New System.Drawing.Point(617, 10)
        Me.LB_種目名.Name = "LB_種目名"
        Me.LB_種目名.Size = New System.Drawing.Size(311, 34)
        Me.LB_種目名.TabIndex = 283
        Me.LB_種目名.Text = "Slow foxtrot"
        Me.LB_種目名.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'LB_区分名
        '
        Me.LB_区分名.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.LB_区分名.BackColor = System.Drawing.Color.White
        Me.LB_区分名.Font = New System.Drawing.Font("HG丸ｺﾞｼｯｸM-PRO", 16.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.LB_区分名.Location = New System.Drawing.Point(4, 10)
        Me.LB_区分名.Name = "LB_区分名"
        Me.LB_区分名.Size = New System.Drawing.Size(607, 34)
        Me.LB_区分名.TabIndex = 282
        Me.LB_区分名.Text = "B級戦　決勝"
        Me.LB_区分名.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'FLP_01
        '
        Me.FLP_01.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.FLP_01.AutoScroll = True
        Me.FLP_01.AutoSize = True
        Me.FLP_01.BackColor = System.Drawing.SystemColors.Info
        Me.FLP_01.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.FLP_01.Location = New System.Drawing.Point(74, 233)
        Me.FLP_01.MaximumSize = New System.Drawing.Size(1200, 376)
        Me.FLP_01.Name = "FLP_01"
        Me.FLP_01.Size = New System.Drawing.Size(1200, 376)
        Me.FLP_01.TabIndex = 307
        '
        'PB_UU
        '
        Me.PB_UU.Location = New System.Drawing.Point(4, 233)
        Me.PB_UU.Name = "PB_UU"
        Me.PB_UU.Size = New System.Drawing.Size(59, 70)
        Me.PB_UU.TabIndex = 308
        Me.PB_UU.Text = "▲▲" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "1H"
        Me.PB_UU.UseVisualStyleBackColor = True
        '
        'PB_DD
        '
        Me.PB_DD.Location = New System.Drawing.Point(4, 539)
        Me.PB_DD.Name = "PB_DD"
        Me.PB_DD.Size = New System.Drawing.Size(59, 70)
        Me.PB_DD.TabIndex = 309
        Me.PB_DD.Text = "最終H" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "▼▼"
        Me.PB_DD.UseVisualStyleBackColor = True
        '
        'PB_前H
        '
        Me.PB_前H.Location = New System.Drawing.Point(4, 324)
        Me.PB_前H.Name = "PB_前H"
        Me.PB_前H.Size = New System.Drawing.Size(59, 70)
        Me.PB_前H.TabIndex = 310
        Me.PB_前H.Text = "▲" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "前H"
        Me.PB_前H.UseVisualStyleBackColor = True
        '
        'PB_次H
        '
        Me.PB_次H.Location = New System.Drawing.Point(4, 427)
        Me.PB_次H.Name = "PB_次H"
        Me.PB_次H.Size = New System.Drawing.Size(59, 70)
        Me.PB_次H.TabIndex = 311
        Me.PB_次H.Text = "次H" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "▼"
        Me.PB_次H.UseVisualStyleBackColor = True
        '
        'F201_チェック法画面
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightSteelBlue
        Me.ClientSize = New System.Drawing.Size(1348, 721)
        Me.Controls.Add(Me.PB_次H)
        Me.Controls.Add(Me.PB_前H)
        Me.Controls.Add(Me.PB_DD)
        Me.Controls.Add(Me.PB_UU)
        Me.Controls.Add(Me.FLP_01)
        Me.Controls.Add(Me.PB_HELP)
        Me.Controls.Add(Me.LB_タイマー)
        Me.Controls.Add(Me.PB_Send)
        Me.Controls.Add(Me.LB_残C)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.LB_現在)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.LB_H毎UP数)
        Me.Controls.Add(Me.LB_UP予定数)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.LB_種目05)
        Me.Controls.Add(Me.LB_種目04)
        Me.Controls.Add(Me.LB_種目03)
        Me.Controls.Add(Me.LB_種目02)
        Me.Controls.Add(Me.LB_ヒート数)
        Me.Controls.Add(Me.LB_種目01)
        Me.Controls.Add(Me.LB_出場組数)
        Me.Controls.Add(Me.LB_種目LB)
        Me.Controls.Add(Me.LB_出場組数LB)
        Me.Controls.Add(Me.LB_Judge)
        Me.Controls.Add(Me.LB_Heat数LB)
        Me.Controls.Add(Me.LB_種目名)
        Me.Controls.Add(Me.LB_区分名)
        Me.Name = "F201_チェック法画面"
        Me.Text = "F201_チェック法画面"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents PB_HELP As Button
    Friend WithEvents LB_タイマー As Label
    Friend WithEvents PB_Send As Button
    Friend WithEvents LB_残C As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents LB_現在 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents LB_H毎UP数 As Label
    Friend WithEvents LB_UP予定数 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents LB_種目05 As Label
    Friend WithEvents LB_種目04 As Label
    Friend WithEvents LB_種目03 As Label
    Friend WithEvents LB_種目02 As Label
    Friend WithEvents LB_ヒート数 As Label
    Friend WithEvents LB_種目01 As Label
    Friend WithEvents LB_出場組数 As Label
    Friend WithEvents LB_種目LB As Label
    Friend WithEvents LB_出場組数LB As Label
    Friend WithEvents LB_Judge As Label
    Friend WithEvents LB_Heat数LB As Label
    Friend WithEvents LB_種目名 As Label
    Friend WithEvents LB_区分名 As Label
    Friend WithEvents FLP_01 As FlowLayoutPanel
    Friend WithEvents PB_UU As Button
    Friend WithEvents PB_DD As Button
    Friend WithEvents PB_前H As Button
    Friend WithEvents PB_次H As Button
    Friend WithEvents Timer2 As Timer
End Class
