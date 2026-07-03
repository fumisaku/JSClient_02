<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class F011_Judge選択画面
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
        Me.PBJ_01 = New System.Windows.Forms.Button()
        Me.PB_選択 = New System.Windows.Forms.Button()
        Me.PB_再読込 = New System.Windows.Forms.Button()
        Me.PB_終了 = New System.Windows.Forms.Button()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.PBJ_21 = New System.Windows.Forms.Button()
        Me.PBJ_18 = New System.Windows.Forms.Button()
        Me.PBJ_20 = New System.Windows.Forms.Button()
        Me.PBJ_17 = New System.Windows.Forms.Button()
        Me.PBJ_16 = New System.Windows.Forms.Button()
        Me.PBJ_19 = New System.Windows.Forms.Button()
        Me.PBJ_15 = New System.Windows.Forms.Button()
        Me.PBJ_14 = New System.Windows.Forms.Button()
        Me.PBJ_13 = New System.Windows.Forms.Button()
        Me.PBJ_12 = New System.Windows.Forms.Button()
        Me.PBJ_11 = New System.Windows.Forms.Button()
        Me.PBJ_10 = New System.Windows.Forms.Button()
        Me.PBJ_09 = New System.Windows.Forms.Button()
        Me.PBJ_08 = New System.Windows.Forms.Button()
        Me.PBJ_07 = New System.Windows.Forms.Button()
        Me.PBJ_06 = New System.Windows.Forms.Button()
        Me.PBJ_05 = New System.Windows.Forms.Button()
        Me.PBJ_04 = New System.Windows.Forms.Button()
        Me.PBJ_03 = New System.Windows.Forms.Button()
        Me.PBJ_02 = New System.Windows.Forms.Button()
        Me.TB_競技会名 = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Panel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'PBJ_01
        '
        Me.PBJ_01.BackColor = System.Drawing.Color.WhiteSmoke
        Me.PBJ_01.Font = New System.Drawing.Font("HG丸ｺﾞｼｯｸM-PRO", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.PBJ_01.Location = New System.Drawing.Point(23, 20)
        Me.PBJ_01.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.PBJ_01.Name = "PBJ_01"
        Me.PBJ_01.Size = New System.Drawing.Size(203, 51)
        Me.PBJ_01.TabIndex = 1
        Me.PBJ_01.Text = "Button1"
        Me.PBJ_01.UseVisualStyleBackColor = False
        '
        'PB_選択
        '
        Me.PB_選択.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.PB_選択.Font = New System.Drawing.Font("HG丸ｺﾞｼｯｸM-PRO", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.PB_選択.Location = New System.Drawing.Point(537, 510)
        Me.PB_選択.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.PB_選択.Name = "PB_選択"
        Me.PB_選択.Size = New System.Drawing.Size(165, 82)
        Me.PB_選択.TabIndex = 1
        Me.PB_選択.Text = "選択" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Select"
        Me.PB_選択.UseVisualStyleBackColor = True
        '
        'PB_再読込
        '
        Me.PB_再読込.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.PB_再読込.Font = New System.Drawing.Font("HG丸ｺﾞｼｯｸM-PRO", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.PB_再読込.Location = New System.Drawing.Point(775, 74)
        Me.PB_再読込.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.PB_再読込.Name = "PB_再読込"
        Me.PB_再読込.Size = New System.Drawing.Size(180, 91)
        Me.PB_再読込.TabIndex = 1
        Me.PB_再読込.Text = "再読込(Reload)"
        Me.PB_再読込.UseVisualStyleBackColor = True
        '
        'PB_終了
        '
        Me.PB_終了.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.PB_終了.Font = New System.Drawing.Font("HG丸ｺﾞｼｯｸM-PRO", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.PB_終了.Location = New System.Drawing.Point(761, 549)
        Me.PB_終了.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.PB_終了.Name = "PB_終了"
        Me.PB_終了.Size = New System.Drawing.Size(208, 62)
        Me.PB_終了.TabIndex = 1
        Me.PB_終了.Text = "終了(Quit)"
        Me.PB_終了.UseVisualStyleBackColor = True
        '
        'Panel1
        '
        Me.Panel1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Panel1.AutoScroll = True
        Me.Panel1.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.Panel1.Controls.Add(Me.PBJ_21)
        Me.Panel1.Controls.Add(Me.PBJ_18)
        Me.Panel1.Controls.Add(Me.PBJ_20)
        Me.Panel1.Controls.Add(Me.PBJ_17)
        Me.Panel1.Controls.Add(Me.PBJ_16)
        Me.Panel1.Controls.Add(Me.PBJ_19)
        Me.Panel1.Controls.Add(Me.PBJ_15)
        Me.Panel1.Controls.Add(Me.PBJ_14)
        Me.Panel1.Controls.Add(Me.PBJ_13)
        Me.Panel1.Controls.Add(Me.PBJ_12)
        Me.Panel1.Controls.Add(Me.PBJ_11)
        Me.Panel1.Controls.Add(Me.PBJ_10)
        Me.Panel1.Controls.Add(Me.PBJ_09)
        Me.Panel1.Controls.Add(Me.PBJ_08)
        Me.Panel1.Controls.Add(Me.PBJ_07)
        Me.Panel1.Controls.Add(Me.PBJ_06)
        Me.Panel1.Controls.Add(Me.PBJ_05)
        Me.Panel1.Controls.Add(Me.PBJ_04)
        Me.Panel1.Controls.Add(Me.PBJ_03)
        Me.Panel1.Controls.Add(Me.PBJ_02)
        Me.Panel1.Controls.Add(Me.PBJ_01)
        Me.Panel1.Location = New System.Drawing.Point(12, 74)
        Me.Panel1.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(739, 430)
        Me.Panel1.TabIndex = 2
        '
        'PBJ_21
        '
        Me.PBJ_21.BackColor = System.Drawing.Color.WhiteSmoke
        Me.PBJ_21.Font = New System.Drawing.Font("HG丸ｺﾞｼｯｸM-PRO", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PBJ_21.Location = New System.Drawing.Point(483, 362)
        Me.PBJ_21.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.PBJ_21.Name = "PBJ_21"
        Me.PBJ_21.Size = New System.Drawing.Size(203, 51)
        Me.PBJ_21.TabIndex = 21
        Me.PBJ_21.Text = "Button1"
        Me.PBJ_21.UseVisualStyleBackColor = False
        '
        'PBJ_18
        '
        Me.PBJ_18.BackColor = System.Drawing.Color.WhiteSmoke
        Me.PBJ_18.Font = New System.Drawing.Font("HG丸ｺﾞｼｯｸM-PRO", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PBJ_18.Location = New System.Drawing.Point(483, 305)
        Me.PBJ_18.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.PBJ_18.Name = "PBJ_18"
        Me.PBJ_18.Size = New System.Drawing.Size(203, 51)
        Me.PBJ_18.TabIndex = 18
        Me.PBJ_18.Text = "Button1"
        Me.PBJ_18.UseVisualStyleBackColor = False
        '
        'PBJ_20
        '
        Me.PBJ_20.BackColor = System.Drawing.Color.WhiteSmoke
        Me.PBJ_20.Font = New System.Drawing.Font("HG丸ｺﾞｼｯｸM-PRO", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PBJ_20.Location = New System.Drawing.Point(251, 362)
        Me.PBJ_20.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.PBJ_20.Name = "PBJ_20"
        Me.PBJ_20.Size = New System.Drawing.Size(203, 51)
        Me.PBJ_20.TabIndex = 20
        Me.PBJ_20.Text = "Button1"
        Me.PBJ_20.UseVisualStyleBackColor = False
        '
        'PBJ_17
        '
        Me.PBJ_17.BackColor = System.Drawing.Color.WhiteSmoke
        Me.PBJ_17.Font = New System.Drawing.Font("HG丸ｺﾞｼｯｸM-PRO", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PBJ_17.Location = New System.Drawing.Point(251, 305)
        Me.PBJ_17.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.PBJ_17.Name = "PBJ_17"
        Me.PBJ_17.Size = New System.Drawing.Size(203, 51)
        Me.PBJ_17.TabIndex = 17
        Me.PBJ_17.Text = "Button1"
        Me.PBJ_17.UseVisualStyleBackColor = False
        '
        'PBJ_16
        '
        Me.PBJ_16.BackColor = System.Drawing.Color.WhiteSmoke
        Me.PBJ_16.Font = New System.Drawing.Font("HG丸ｺﾞｼｯｸM-PRO", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PBJ_16.Location = New System.Drawing.Point(23, 305)
        Me.PBJ_16.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.PBJ_16.Name = "PBJ_16"
        Me.PBJ_16.Size = New System.Drawing.Size(203, 51)
        Me.PBJ_16.TabIndex = 16
        Me.PBJ_16.Text = "Button1"
        Me.PBJ_16.UseVisualStyleBackColor = False
        '
        'PBJ_19
        '
        Me.PBJ_19.BackColor = System.Drawing.Color.WhiteSmoke
        Me.PBJ_19.Font = New System.Drawing.Font("HG丸ｺﾞｼｯｸM-PRO", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PBJ_19.Location = New System.Drawing.Point(23, 362)
        Me.PBJ_19.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.PBJ_19.Name = "PBJ_19"
        Me.PBJ_19.Size = New System.Drawing.Size(203, 51)
        Me.PBJ_19.TabIndex = 19
        Me.PBJ_19.Text = "Button1"
        Me.PBJ_19.UseVisualStyleBackColor = False
        '
        'PBJ_15
        '
        Me.PBJ_15.BackColor = System.Drawing.Color.WhiteSmoke
        Me.PBJ_15.Font = New System.Drawing.Font("HG丸ｺﾞｼｯｸM-PRO", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PBJ_15.Location = New System.Drawing.Point(483, 248)
        Me.PBJ_15.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.PBJ_15.Name = "PBJ_15"
        Me.PBJ_15.Size = New System.Drawing.Size(203, 51)
        Me.PBJ_15.TabIndex = 15
        Me.PBJ_15.Text = "Button1"
        Me.PBJ_15.UseVisualStyleBackColor = False
        '
        'PBJ_14
        '
        Me.PBJ_14.BackColor = System.Drawing.Color.WhiteSmoke
        Me.PBJ_14.Font = New System.Drawing.Font("HG丸ｺﾞｼｯｸM-PRO", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PBJ_14.Location = New System.Drawing.Point(251, 248)
        Me.PBJ_14.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.PBJ_14.Name = "PBJ_14"
        Me.PBJ_14.Size = New System.Drawing.Size(203, 51)
        Me.PBJ_14.TabIndex = 14
        Me.PBJ_14.Text = "Button1"
        Me.PBJ_14.UseVisualStyleBackColor = False
        '
        'PBJ_13
        '
        Me.PBJ_13.BackColor = System.Drawing.Color.WhiteSmoke
        Me.PBJ_13.Font = New System.Drawing.Font("HG丸ｺﾞｼｯｸM-PRO", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PBJ_13.Location = New System.Drawing.Point(23, 248)
        Me.PBJ_13.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.PBJ_13.Name = "PBJ_13"
        Me.PBJ_13.Size = New System.Drawing.Size(203, 51)
        Me.PBJ_13.TabIndex = 13
        Me.PBJ_13.Text = "Button1"
        Me.PBJ_13.UseVisualStyleBackColor = False
        '
        'PBJ_12
        '
        Me.PBJ_12.BackColor = System.Drawing.Color.WhiteSmoke
        Me.PBJ_12.Font = New System.Drawing.Font("HG丸ｺﾞｼｯｸM-PRO", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PBJ_12.Location = New System.Drawing.Point(483, 191)
        Me.PBJ_12.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.PBJ_12.Name = "PBJ_12"
        Me.PBJ_12.Size = New System.Drawing.Size(203, 51)
        Me.PBJ_12.TabIndex = 12
        Me.PBJ_12.Text = "Button1"
        Me.PBJ_12.UseVisualStyleBackColor = False
        '
        'PBJ_11
        '
        Me.PBJ_11.BackColor = System.Drawing.Color.WhiteSmoke
        Me.PBJ_11.Font = New System.Drawing.Font("HG丸ｺﾞｼｯｸM-PRO", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PBJ_11.Location = New System.Drawing.Point(251, 191)
        Me.PBJ_11.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.PBJ_11.Name = "PBJ_11"
        Me.PBJ_11.Size = New System.Drawing.Size(203, 51)
        Me.PBJ_11.TabIndex = 11
        Me.PBJ_11.Text = "Button1"
        Me.PBJ_11.UseVisualStyleBackColor = False
        '
        'PBJ_10
        '
        Me.PBJ_10.BackColor = System.Drawing.Color.WhiteSmoke
        Me.PBJ_10.Font = New System.Drawing.Font("HG丸ｺﾞｼｯｸM-PRO", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PBJ_10.Location = New System.Drawing.Point(23, 191)
        Me.PBJ_10.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.PBJ_10.Name = "PBJ_10"
        Me.PBJ_10.Size = New System.Drawing.Size(203, 51)
        Me.PBJ_10.TabIndex = 10
        Me.PBJ_10.Text = "Button1"
        Me.PBJ_10.UseVisualStyleBackColor = False
        '
        'PBJ_09
        '
        Me.PBJ_09.BackColor = System.Drawing.Color.WhiteSmoke
        Me.PBJ_09.Font = New System.Drawing.Font("HG丸ｺﾞｼｯｸM-PRO", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PBJ_09.Location = New System.Drawing.Point(483, 134)
        Me.PBJ_09.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.PBJ_09.Name = "PBJ_09"
        Me.PBJ_09.Size = New System.Drawing.Size(203, 51)
        Me.PBJ_09.TabIndex = 9
        Me.PBJ_09.Text = "Button1"
        Me.PBJ_09.UseVisualStyleBackColor = False
        '
        'PBJ_08
        '
        Me.PBJ_08.BackColor = System.Drawing.Color.WhiteSmoke
        Me.PBJ_08.Font = New System.Drawing.Font("HG丸ｺﾞｼｯｸM-PRO", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PBJ_08.Location = New System.Drawing.Point(251, 134)
        Me.PBJ_08.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.PBJ_08.Name = "PBJ_08"
        Me.PBJ_08.Size = New System.Drawing.Size(203, 51)
        Me.PBJ_08.TabIndex = 8
        Me.PBJ_08.Text = "Button1"
        Me.PBJ_08.UseVisualStyleBackColor = False
        '
        'PBJ_07
        '
        Me.PBJ_07.BackColor = System.Drawing.Color.WhiteSmoke
        Me.PBJ_07.Font = New System.Drawing.Font("HG丸ｺﾞｼｯｸM-PRO", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PBJ_07.Location = New System.Drawing.Point(23, 134)
        Me.PBJ_07.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.PBJ_07.Name = "PBJ_07"
        Me.PBJ_07.Size = New System.Drawing.Size(203, 51)
        Me.PBJ_07.TabIndex = 7
        Me.PBJ_07.Text = "Button1"
        Me.PBJ_07.UseVisualStyleBackColor = False
        '
        'PBJ_06
        '
        Me.PBJ_06.BackColor = System.Drawing.Color.WhiteSmoke
        Me.PBJ_06.Font = New System.Drawing.Font("HG丸ｺﾞｼｯｸM-PRO", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PBJ_06.Location = New System.Drawing.Point(483, 78)
        Me.PBJ_06.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.PBJ_06.Name = "PBJ_06"
        Me.PBJ_06.Size = New System.Drawing.Size(203, 51)
        Me.PBJ_06.TabIndex = 6
        Me.PBJ_06.Text = "Button1"
        Me.PBJ_06.UseVisualStyleBackColor = False
        '
        'PBJ_05
        '
        Me.PBJ_05.BackColor = System.Drawing.Color.WhiteSmoke
        Me.PBJ_05.Font = New System.Drawing.Font("HG丸ｺﾞｼｯｸM-PRO", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PBJ_05.Location = New System.Drawing.Point(251, 78)
        Me.PBJ_05.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.PBJ_05.Name = "PBJ_05"
        Me.PBJ_05.Size = New System.Drawing.Size(203, 51)
        Me.PBJ_05.TabIndex = 5
        Me.PBJ_05.Text = "Button1"
        Me.PBJ_05.UseVisualStyleBackColor = False
        '
        'PBJ_04
        '
        Me.PBJ_04.BackColor = System.Drawing.Color.WhiteSmoke
        Me.PBJ_04.Font = New System.Drawing.Font("HG丸ｺﾞｼｯｸM-PRO", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PBJ_04.Location = New System.Drawing.Point(23, 78)
        Me.PBJ_04.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.PBJ_04.Name = "PBJ_04"
        Me.PBJ_04.Size = New System.Drawing.Size(203, 51)
        Me.PBJ_04.TabIndex = 4
        Me.PBJ_04.Text = "Button1"
        Me.PBJ_04.UseVisualStyleBackColor = False
        '
        'PBJ_03
        '
        Me.PBJ_03.BackColor = System.Drawing.Color.WhiteSmoke
        Me.PBJ_03.Font = New System.Drawing.Font("HG丸ｺﾞｼｯｸM-PRO", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PBJ_03.Location = New System.Drawing.Point(483, 20)
        Me.PBJ_03.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.PBJ_03.Name = "PBJ_03"
        Me.PBJ_03.Size = New System.Drawing.Size(203, 51)
        Me.PBJ_03.TabIndex = 3
        Me.PBJ_03.Text = "Button1"
        Me.PBJ_03.UseVisualStyleBackColor = False
        '
        'PBJ_02
        '
        Me.PBJ_02.BackColor = System.Drawing.Color.WhiteSmoke
        Me.PBJ_02.Font = New System.Drawing.Font("HG丸ｺﾞｼｯｸM-PRO", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.PBJ_02.Location = New System.Drawing.Point(251, 20)
        Me.PBJ_02.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.PBJ_02.Name = "PBJ_02"
        Me.PBJ_02.Size = New System.Drawing.Size(203, 51)
        Me.PBJ_02.TabIndex = 2
        Me.PBJ_02.Text = "Button1"
        Me.PBJ_02.UseVisualStyleBackColor = False
        '
        'TB_競技会名
        '
        Me.TB_競技会名.BackColor = System.Drawing.Color.PaleTurquoise
        Me.TB_競技会名.Font = New System.Drawing.Font("HG丸ｺﾞｼｯｸM-PRO", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.TB_競技会名.ForeColor = System.Drawing.Color.Blue
        Me.TB_競技会名.Location = New System.Drawing.Point(16, 18)
        Me.TB_競技会名.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.TB_競技会名.Name = "TB_競技会名"
        Me.TB_競技会名.Size = New System.Drawing.Size(1020, 37)
        Me.TB_競技会名.TabIndex = 3
        Me.TB_競技会名.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label1
        '
        Me.Label1.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("MS UI Gothic", 13.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.DodgerBlue
        Me.Label1.Location = New System.Drawing.Point(12, 588)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(125, 23)
        Me.Label1.TabIndex = 4
        Me.Label1.Text = "Ver1.01.16"
        '
        'F011_Judge選択画面
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.WhiteSmoke
        Me.ClientSize = New System.Drawing.Size(981, 624)
        Me.ControlBox = False
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.TB_競技会名)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.PB_再読込)
        Me.Controls.Add(Me.PB_終了)
        Me.Controls.Add(Me.PB_選択)
        Me.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Name = "F011_Judge選択画面"
        Me.Text = "F011_Judge選択画面"
        Me.Panel1.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents PBJ_01 As Button
    Friend WithEvents PB_選択 As Button
    Friend WithEvents PB_再読込 As Button
    Friend WithEvents PB_終了 As Button
    Friend WithEvents Panel1 As Panel
    Friend WithEvents PBJ_02 As Button
    Friend WithEvents PBJ_03 As Button
    Friend WithEvents PBJ_05 As Button
    Friend WithEvents PBJ_04 As Button
    Friend WithEvents TB_競技会名 As TextBox
    Friend WithEvents PBJ_18 As Button
    Friend WithEvents PBJ_17 As Button
    Friend WithEvents PBJ_16 As Button
    Friend WithEvents PBJ_15 As Button
    Friend WithEvents PBJ_14 As Button
    Friend WithEvents PBJ_13 As Button
    Friend WithEvents PBJ_12 As Button
    Friend WithEvents PBJ_11 As Button
    Friend WithEvents PBJ_10 As Button
    Friend WithEvents PBJ_09 As Button
    Friend WithEvents PBJ_08 As Button
    Friend WithEvents PBJ_07 As Button
    Friend WithEvents PBJ_06 As Button
    Friend WithEvents PBJ_21 As Button
    Friend WithEvents PBJ_20 As Button
    Friend WithEvents PBJ_19 As Button
    Friend WithEvents Label1 As Label
End Class
