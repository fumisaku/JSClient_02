Public Class F104_BRジャッジ画面V3

    Private 右赤モード As Boolean

    Private S_採点結果_J As S_採点結果_BR2_J


    Private PCS採点FLAG_11(4) As Boolean
    Private PCS採点FLAG_21(4) As Boolean
    Private PCS採点FLAG_12(4) As Boolean
    Private PCS採点FLAG_22(4) As Boolean

    Private Sub F1032_BRジャッジ画面02_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        タイマ初期設定()

        Helpステータス = False

        Me.WindowState = FormWindowState.Maximized


    End Sub



    Public Sub 初期化(S_採点結果_J_ As S_採点結果_BR2_J, 右赤モード_ As Boolean)

        右赤モード = 右赤モード_

        S_採点結果_J = S_採点結果_J_

        Me.LB_区分名.Text = S_採点結果_J.区分名 & " " & S_採点結果_J.ラウンド名

        If S_採点結果_J.種目記号_2 <> "" Then
            Me.LB_種目名.Text = S_採点結果_J.種目記号 & " ～ " & S_採点結果_J.種目記号_2

        Else
            Me.LB_種目名.Text = S_採点結果_J.種目名
        End If

        Me.LB_Judge.Text = S_採点結果_J.ジャッジ記号 & " " & S_採点結果_J.ジャッジ名


        Me.LB_1R.Text = S_採点結果_J.種目記号
        Me.LB_2R.Text = S_採点結果_J.種目記号_2

        Dim ソロ選手番号 As Integer = 0
        If S_採点結果_J.SG種別 = "S" Then
            'ソロの時　　　ソロの時は全ヒート分のデータを受け取って該当のヒート分だけを更新して返す。

            'ヒート番号表示
            Me.LB_種目名.Text = Me.LB_種目名.Text & " " & S_採点結果_J.ヒート番号 & "H"

            'ソロ選手番号を検索
            For s = 1 To S_採点結果_J.選手数
                If S_採点結果_J.BR2_種目結果_J(1).BR2_選手結果_J(s).ヒート番号 = S_採点結果_J.ヒート番号 Then
                    ソロ選手番号 = s
                    s = S_採点結果_J.選手数
                End If
            Next s

            Me.LB_背番号_01.Text = S_採点結果_J.BR2_種目結果_J(1).BR2_選手結果_J(ソロ選手番号).背番号
            Me.LB_背番号_01.BackColor = Color.Red


        Else
            'ソロ以外

            If 右赤モード = False Then

                Me.LB_背番号_01.Text = S_採点結果_J.BR2_種目結果_J(1).BR2_選手結果_J(1).背番号
                Me.LB_背番号_01.BackColor = Color.Red

                If S_採点結果_J.選手数 >= 2 Then
                    Me.LB_背番号_02.Text = S_採点結果_J.BR2_種目結果_J(1).BR2_選手結果_J(2).背番号
                    Me.LB_背番号_02.BackColor = Color.Cyan
                End If

            Else

                Me.LB_背番号_02.Text = S_採点結果_J.BR2_種目結果_J(1).BR2_選手結果_J(1).背番号
                Me.LB_背番号_02.BackColor = Color.Red

                If S_採点結果_J.選手数 >= 2 Then

                    Me.LB_背番号_01.Text = S_採点結果_J.BR2_種目結果_J(1).BR2_選手結果_J(2).背番号
                    Me.LB_背番号_01.BackColor = Color.Cyan
                End If

            End If
        End If


        PCSボタン初期化()

        減点ボタン初期化()

        トラックバー初期化()

        上下ボタン初期化()

        If S_採点結果_J.種目記号_2 <> "" Then
            '２ラウンドの時
            If S_採点結果_J.SG種別 <> "S" And S_採点結果_J.選手数 >= 2 Then
                '選手2人の時
                Panel_11.Visible = True
                Panel_12.Visible = True

                Panel_21.Visible = True
                Panel_22.Visible = True

                LB_背番号_02.Visible = True
            Else
                'ソロの時
                Panel_11.Visible = True
                Panel_12.Visible = False

                Panel_21.Visible = True
                Panel_22.Visible = False

                LB_背番号_02.Visible = False

            End If
        Else
            '1ラウンドだけ
            If S_採点結果_J.SG種別 <> "S" And S_採点結果_J.選手数 >= 2 Then
                '選手2人の時
                Panel_11.Visible = True
                Panel_12.Visible = True

                Panel_21.Visible = False
                Panel_22.Visible = False

                LB_背番号_02.Visible = True

            Else
                'ソロの時
                Panel_11.Visible = True
                Panel_12.Visible = False

                Panel_21.Visible = False
                Panel_22.Visible = False

                LB_背番号_02.Visible = False
            End If

        End If


        For s = 1 To 2
            For d = 1 To 2
                Total計算(s, d)
            Next d
        Next s

    End Sub

    Private Sub PCSボタン初期化()

        'PCSのラベル　LB_PCS_01_11
        For s = 1 To 2
            For d = 1 To 2
                For p = 1 To S_採点結果_J.PCS数
                    CType(Me.Controls.Find("LB_PCS_0" & p & "_" & d & s, True)(0), Label).Text = S_採点結果_J.BR2_PCS設定_J(p).PCS略称
                Next p
            Next d
        Next s

        'PCS点数のコンボボックス  PB_1_11
        If S_採点結果_J.SG種別 = "S" Then

            'ソロの時


            '該当ヒートの選手を探す
            Dim 選手番号 As Integer = 0
            Dim s As Integer = 0
            For s = 1 To S_採点結果_J.選手数
                If S_採点結果_J.BR2_種目結果_J(S_採点結果_J.種目番号).BR2_選手結果_J(s).ヒート番号 = S_採点結果_J.ヒート番号 Then
                    選手番号 = s
                    s = S_採点結果_J.選手数
                End If
            Next s

            s = 選手番号
            For d = 1 To 2  'ラウンド   'ラウンドは1個しかないはずだが。。。。
                For p = 1 To S_採点結果_J.PCS数

                    Dim BTN As Button = CType(Me.Controls.Find("PB_" & p & "_" & d & "1", True)(0), Button)

                    '  AddHandler BTN.Click, AddressOf PCS_PB_Click   '動的にイベントを関連付ける 

                    'ソロの時は右赤モードは無効にする。
                    If d = 1 Then
                        BTN.Text = S_採点結果_J.BR2_種目結果_J(1).BR2_選手結果_J(s).PCS得点(p).PCS素点.ToString
                    Else
                        If S_採点結果_J.種目記号_2 <> "" Then
                            BTN.Text = S_採点結果_J.BR2_種目結果_J(2).BR2_選手結果_J(s).PCS得点(p).PCS素点.ToString
                        End If
                    End If


                    If BTN.Text > 0 Then
                        BTN.BackColor = Color.LightSkyBlue

                        If d = 1 Then
                            PCS採点FLAG_11(p) = True
                        ElseIf d = 2 Then
                            PCS採点FLAG_12(p) = True
                        End If
                    Else
                        BTN.BackColor = Color.Pink

                        If d = 1 Then
                            PCS採点FLAG_11(p) = False
                        ElseIf d = 2 Then
                            PCS採点FLAG_12(p) = False
                        End If
                    End If

                    BTN.Font = New Font("MS UI Gothic", 24, FontStyle.Bold)


                Next p
            Next d

        Else
            'ソロ以外の時

            For s = 1 To S_採点結果_J.選手数
                '選手
                For d = 1 To 2  'ラウンド
                    For p = 1 To S_採点結果_J.PCS数

                        Dim BTN As Button = CType(Me.Controls.Find("PB_" & p & "_" & d & s, True)(0), Button)

                        '  AddHandler BTN.Click, AddressOf PCS_PB_Click   '動的にイベントを関連付ける 

                        If 右赤モード = False Then

                            'If S_採点結果_J.種目番号 = 1 Then
                            If S_採点結果_J.種目記号_2 <> "" Then
                                BTN.Text = S_採点結果_J.BR2_種目結果_J(d).BR2_選手結果_J(s).PCS得点(p).PCS素点.ToString
                            Else
                                BTN.Text = S_採点結果_J.BR2_種目結果_J(1).BR2_選手結果_J(s).PCS得点(p).PCS素点.ToString
                            End If

                        Else
                            If s = 1 Then
                                If S_採点結果_J.種目記号_2 <> "" Then
                                    BTN.Text = S_採点結果_J.BR2_種目結果_J(d).BR2_選手結果_J(2).PCS得点(p).PCS素点.ToString
                                Else
                                    BTN.Text = S_採点結果_J.BR2_種目結果_J(1).BR2_選手結果_J(2).PCS得点(p).PCS素点.ToString
                                End If
                            Else
                                If S_採点結果_J.種目記号_2 <> "" Then
                                    BTN.Text = S_採点結果_J.BR2_種目結果_J(d).BR2_選手結果_J(1).PCS得点(p).PCS素点.ToString
                                Else
                                    BTN.Text = S_採点結果_J.BR2_種目結果_J(1).BR2_選手結果_J(1).PCS得点(p).PCS素点.ToString
                                End If

                            End If
                        End If


                        If BTN.Text > 0 Then
                            BTN.BackColor = Color.LightSkyBlue

                            If s = 1 And d = 1 Then
                                PCS採点FLAG_11(p) = True
                            ElseIf s = 1 And d = 2 Then
                                PCS採点FLAG_12(p) = True
                            ElseIf s = 2 And d = 1 Then
                                PCS採点FLAG_21(p) = True
                            ElseIf s = 2 And d = 2 Then
                                PCS採点FLAG_22(p) = True
                            End If
                        Else
                            BTN.BackColor = Color.Pink


                            If s = 1 And d = 1 Then
                                PCS採点FLAG_11(p) = False
                            ElseIf s = 1 And d = 2 Then
                                PCS採点FLAG_12(p) = False
                            ElseIf s = 2 And d = 1 Then
                                PCS採点FLAG_21(p) = False
                            ElseIf s = 2 And d = 2 Then
                                PCS採点FLAG_22(p) = False
                            End If
                        End If

                        BTN.Font = New Font("MS UI Gothic", 24, FontStyle.Bold)


                    Next p
                Next d
            Next s


        End If


    End Sub


    Private Sub CB用()

        Dim p = 0, s = 0, d = 0


        Dim CB As ComboBox = CType(Me.Controls.Find("CB_" & p & "_" & d & s, True)(0), ComboBox)

        'CB.BeginUpdate()
        CB.SuspendLayout()

        'AddHandler CB.TextChanged, AddressOf PCS_CB_Click   '動的にイベントを関連付ける 
        'AddHandler CB.Click, AddressOf PCS_CB_Click   '動的にイベントを関連付ける 

        'TextChanged

        If S_採点結果_J.種目番号 = 1 Then
            CB.Text = S_採点結果_J.BR2_種目結果_J(d).BR2_選手結果_J(s).PCS得点(p).PCS素点.ToString
        Else
            CB.Text = S_採点結果_J.BR2_種目結果_J(S_採点結果_J.種目番号).BR2_選手結果_J(s).PCS得点(p).PCS素点.ToString
        End If


        If CB.Text > 0 Then
            CB.BackColor = Color.LightSkyBlue

            If s = 1 And d = 1 Then
                PCS採点FLAG_11(p) = True
            ElseIf s = 1 And d = 2 Then
                PCS採点FLAG_12(p) = True
            ElseIf s = 2 And d = 1 Then
                PCS採点FLAG_21(p) = True
            ElseIf s = 2 And d = 2 Then
                PCS採点FLAG_22(p) = True
            End If
        Else
            CB.BackColor = Color.Pink


            If s = 1 And d = 1 Then
                PCS採点FLAG_11(p) = False
            ElseIf s = 1 And d = 2 Then
                PCS採点FLAG_12(p) = False
            ElseIf s = 2 And d = 1 Then
                PCS採点FLAG_21(p) = False
            ElseIf s = 2 And d = 2 Then
                PCS採点FLAG_22(p) = False
            End If
        End If


        CB.Font = New Font("MS UI Gothic", 16.2, FontStyle.Bold)

        '
        'For pt = S_採点結果_J.BR2_PCS設定_J(p).PCS最大点 To 0 Step -1
        'CB.Items.Add(pt)        'Item追
        'Next pt

        'CB.EndUpdate()
        CB.ResumeLayout(False)

    End Sub

    Private Sub 減点ボタン初期化()

        Dim 選手数 As Integer = 0

        If S_採点結果_J.SG種別 = "S" Then
            選手数 = 1
        Else
            選手数 = S_採点結果_J.選手数
        End If


        '減点のラベル　LB_減点01_11
        For s = 1 To 選手数
            For d = 1 To 2
                For r = 1 To S_採点結果_J.減点項目数
                    Dim 減点Label As Label = CType(Me.Controls.Find("LB_減点0" & r & "_" & d & s, True)(0), Label)

                    減点Label.Text = S_採点結果_J.BR2_減点設定_J(r).減点略称

                    減点Label.Font = New Font("MS UI Gothic", 14.25, FontStyle.Bold)


                    If 減点Label.Text = "LOST" Then
                        減点Label.Font = New Font("MS UI Gothic", 14.25, FontStyle.Bold)
                        減点Label.BackColor = Color.Fuchsia
                    ElseIf 減点Label.Text = "Surprise" Then
                        減点Label.Font = New Font("MS UI Gothic", 14.25, FontStyle.Bold)
                        減点Label.BackColor = Color.Aqua
                    ElseIf 減点Label.Text = "Misbehavior" Then
                        減点Label.Font = New Font("MS UI Gothic", 10, FontStyle.Bold)
                        減点Label.BackColor = Color.LightGreen
                    Else
                        減点Label.Font = New Font("MS UI Gothic", 14.25, FontStyle.Bold)
                        減点Label.BackColor = Color.LightGreen
                    End If
                Next r
            Next d
        Next s


        '減点点数  PBD01_11

        If S_採点結果_J.SG種別 = "S" Then

            'ソロの時


            '該当ヒートの選手を探す
            Dim ソロ選手番号 As Integer = 0
            Dim s As Integer = 0
            For s = 1 To S_採点結果_J.選手数
                If S_採点結果_J.BR2_種目結果_J(S_採点結果_J.種目番号).BR2_選手結果_J(s).ヒート番号 = S_採点結果_J.ヒート番号 Then
                    ソロ選手番号 = s
                    s = S_採点結果_J.選手数
                End If
            Next s

            s = ソロ選手番号


            For d = 1 To 2　　　'ソロの時は1種目だけのはずだから、d=2は無いはずだが。。。
                For r = 1 To S_採点結果_J.減点項目数
                    Dim 減点BTN As Button = CType(Me.Controls.Find("PBD0" & r & "_" & d & "1", True)(0), Button)


                    'ソロの時は右赤モードは無効にする。
                    If d = 1 Then
                        減点BTN.Text = S_採点結果_J.BR2_種目結果_J(d).BR2_選手結果_J(s).減点(r).減点.ToString
                    Else
                        If S_採点結果_J.種目記号_2 <> "" Then
                            減点BTN.Text = S_採点結果_J.BR2_種目結果_J(d).BR2_選手結果_J(s).減点(r).減点.ToString
                        End If
                    End If


                    AddHandler 減点BTN.Click, AddressOf 減点btn_Click   '動的にイベントを関連付ける 

                Next r
            Next d


        Else

            'ソロ以外の時



            For s = 1 To 選手数

                For d = 1 To 2
                    For r = 1 To S_採点結果_J.減点項目数
                        Dim 減点BTN As Button = CType(Me.Controls.Find("PBD0" & r & "_" & d & s, True)(0), Button)


                        If 右赤モード = False Then
                            'If S_採点結果_J.種目番号 = 1 Then
                            If S_採点結果_J.種目記号_2 <> "" Then
                                減点BTN.Text = S_採点結果_J.BR2_種目結果_J(d).BR2_選手結果_J(s).減点(r).減点.ToString

                            Else
                                減点BTN.Text = S_採点結果_J.BR2_種目結果_J(1).BR2_選手結果_J(s).減点(r).減点.ToString

                            End If
                        Else
                            If s = 1 Then
                                If S_採点結果_J.種目記号_2 <> "" Then
                                    減点BTN.Text = S_採点結果_J.BR2_種目結果_J(d).BR2_選手結果_J(2).減点(r).減点.ToString
                                Else
                                    減点BTN.Text = S_採点結果_J.BR2_種目結果_J(1).BR2_選手結果_J(2).減点(r).減点.ToString
                                End If

                            Else
                                If S_採点結果_J.種目記号_2 <> "" Then
                                    減点BTN.Text = S_採点結果_J.BR2_種目結果_J(d).BR2_選手結果_J(1).減点(r).減点.ToString
                                Else
                                    減点BTN.Text = S_採点結果_J.BR2_種目結果_J(1).BR2_選手結果_J(1).減点(r).減点.ToString
                                End If
                            End If
                        End If


                        AddHandler 減点BTN.Click, AddressOf 減点btn_Click   '動的にイベントを関連付ける 

                    Next r
                Next d
            Next s


        End If


    End Sub

    Private Sub トラックバー初期化()

        Dim 全てゼロFLAG As Boolean = True

        Dim 選手数 As Integer = 0

        Dim ソロ選手番号 As Integer = 0

        If S_採点結果_J.SG種別 = "S" Then
            選手数 = 1

            'ソロ選手番号を検索
            For s = 1 To S_採点結果_J.選手数
                If S_採点結果_J.BR2_種目結果_J(1).BR2_選手結果_J(s).ヒート番号 = S_採点結果_J.ヒート番号 Then
                    ソロ選手番号 = s
                    s = S_採点結果_J.選手数
                End If
            Next s

        Else
            選手数 = S_採点結果_J.選手数
        End If


        For s = 1 To 選手数   '選手
            For d = 1 To 2　　'ラウンド
                For p = 1 To 3  'PCS数

                    Dim TBAR As TrackBar = CType(Me.Controls.Find("TBAR_0" & p & "_" & d & s, True)(0), TrackBar)

                    '// 最小値、最大値を設定

                    TBAR.Minimum = 0
                    TBAR.Maximum = 40

                    '// 初期値を設定
                    TBAR.Value = 0

                    '// 描画される目盛りの刻みを設定
                    TBAR.TickFrequency = 1

                    '// スライダーをキーボードやマウス、
                    '// PageUp,Downキーで動かした場合の移動量設定
                    TBAR.SmallChange = 1
                    TBAR.LargeChange = 5

                    AddHandler TBAR.ValueChanged, AddressOf PCS_TBAR_Changed   '動的にイベントを関連付ける 


                    If S_採点結果_J.SG種別 = "S" Then
                        'ソロの時

                        If d = 1 Then
                            TBAR.Value = S_採点結果_J.BR2_種目結果_J(1).BR2_選手結果_J(ソロ選手番号).PCS得点(p).PCS素点
                        Else
                            If S_採点結果_J.種目記号_2 <> "" Then
                                TBAR.Value = S_採点結果_J.BR2_種目結果_J(d).BR2_選手結果_J(ソロ選手番号).PCS得点(p).PCS素点
                            End If
                        End If

                    Else
                        'ソロ以外の時

                        '初期値
                        If 右赤モード = False Then

                            'If S_採点結果_J.種目番号 = 1 Then
                            If S_採点結果_J.種目記号_2 <> "" Then
                                TBAR.Value = S_採点結果_J.BR2_種目結果_J(d).BR2_選手結果_J(s).PCS得点(p).PCS素点
                            Else
                                TBAR.Value = S_採点結果_J.BR2_種目結果_J(1).BR2_選手結果_J(s).PCS得点(p).PCS素点
                            End If

                        Else
                            If s = 1 Then
                                If S_採点結果_J.種目記号_2 <> "" Then
                                    TBAR.Value = S_採点結果_J.BR2_種目結果_J(d).BR2_選手結果_J(2).PCS得点(p).PCS素点
                                Else
                                    TBAR.Value = S_採点結果_J.BR2_種目結果_J(1).BR2_選手結果_J(2).PCS得点(p).PCS素点
                                End If
                            Else
                                If S_採点結果_J.種目記号_2 <> "" Then
                                    TBAR.Value = S_採点結果_J.BR2_種目結果_J(d).BR2_選手結果_J(1).PCS得点(p).PCS素点
                                Else
                                    TBAR.Value = S_採点結果_J.BR2_種目結果_J(1).BR2_選手結果_J(1).PCS得点(p).PCS素点
                                End If

                            End If
                        End If


                    End If


                    If TBAR.Value > 0 Then
                        全てゼロFLAG = False
                    End If


                Next p
            Next d
        Next s


        'すべてゼロだった時には、デフォルトで２０を設定する。
        If 全てゼロFLAG = True Then

            初期設定中FLAG = True

            For s = 1 To 2   '選手
                For d = 1 To 2  'ラウンド
                    For p = 1 To 3  'PCS数

                        Dim TBAR As TrackBar = CType(Me.Controls.Find("TBAR_0" & p & "_" & d & s, True)(0), TrackBar)

                        TBAR.Value = 20


                    Next p
                Next d
            Next s

            初期設定中FLAG = False

        End If


    End Sub

    Private 初期設定中FLAG As Boolean = False


    Private Sub 上下ボタン初期化()



        'PCS点数のコンボボックス  PB_1_11
        For s = 1 To 2   '選手
            For d = 1 To 2　　'ラウンド
                For p = 1 To S_採点結果_J.PCS数

                    Dim BTN_D As Button = CType(Me.Controls.Find("PB_D_0" & p & "_" & d & s, True)(0), Button)
                    Dim BTN_U As Button = CType(Me.Controls.Find("PB_U_0" & p & "_" & d & s, True)(0), Button)

                    AddHandler BTN_D.Click, AddressOf PB_UD_Click   '動的にイベントを関連付ける 
                    AddHandler BTN_U.Click, AddressOf PB_UD_Click   '動的にイベントを関連付ける 


                Next p
            Next d
        Next s

    End Sub

    Private Sub PB_UD_Click(ByVal sender As Object, ByVal e As EventArgs)
        '1点UP/DOWN落とすボタンを押した時

        'PB_D_01_11
        'TBAR_01_11

        Dim UD区分 As String = Strings.Mid(sender.name, 4, 1)
        Dim 選手番号 As Integer = Strings.Mid(sender.name, 10, 1)
        Dim ラウンド番号 As Integer = Strings.Mid(sender.name, 9, 1)
        Dim PCS番号 As Integer = Strings.Mid(sender.name, 7, 1)

        'Dim BTN As Button = CType(Me.Controls.Find("PB_" & UD区分 & "_0" & PCS番号 & "_" & ラウンド番号 & 選手番号, True)(0), Button)

        Dim TBAR As TrackBar = CType(Me.Controls.Find("TBAR_0" & PCS番号 & "_" & ラウンド番号 & 選手番号, True)(0), TrackBar)

        'Dim 現在のPCS点数 As Integer = TBAR.Value

        If UD区分 = "U" Then
            If TBAR.Value < TBAR.Maximum Then
                TBAR.Value = TBAR.Value + 1
            End If

        Else
            If TBAR.Value > TBAR.Minimum Then
                TBAR.Value = TBAR.Value - 1
            End If

        End If



    End Sub



    Private Sub PCS_TBAR_Changed(ByVal sender As Object, ByVal e As EventArgs)
        'トラックバーの値が変更された時  TBAR_01_11

        Dim 選手番号 As Integer = Strings.Mid(sender.name, 10, 1)
        Dim ラウンド番号 As Integer = Strings.Mid(sender.name, 9, 1)
        Dim PCS番号 As Integer = Strings.Mid(sender.name, 7, 1)

        Dim TBAR As TrackBar = CType(sender, TrackBar)

        Dim BTN As Button = CType(Me.Controls.Find("PB_" & PCS番号 & "_" & ラウンド番号 & 選手番号, True)(0), Button)

        BTN.Text = TBAR.Value.ToString

        Total計算(選手番号, ラウンド番号)


        If S_採点結果_J.SG種別 = "S" Then
            'ソロ競技の時
            Dim ソロ選手番号 As Integer = 0

            'ソロ選手番号を検索
            For s = 1 To S_採点結果_J.選手数
                If S_採点結果_J.BR2_種目結果_J(1).BR2_選手結果_J(s).ヒート番号 = S_採点結果_J.ヒート番号 Then
                    ソロ選手番号 = s
                    s = S_採点結果_J.選手数
                End If
            Next s

            S_採点結果_J.BR2_種目結果_J(ラウンド番号).BR2_選手結果_J(ソロ選手番号).PCS得点(PCS番号).PCS素点 = BTN.Text

        Else
            'ソロ以外のの時

            If 右赤モード = False Then
                S_採点結果_J.BR2_種目結果_J(ラウンド番号).BR2_選手結果_J(選手番号).PCS得点(PCS番号).PCS素点 = BTN.Text
            Else
                If 選手番号 = 1 Then
                    S_採点結果_J.BR2_種目結果_J(ラウンド番号).BR2_選手結果_J(2).PCS得点(PCS番号).PCS素点 = BTN.Text
                Else
                    S_採点結果_J.BR2_種目結果_J(ラウンド番号).BR2_選手結果_J(1).PCS得点(PCS番号).PCS素点 = BTN.Text
                End If
            End If
        End If




        '初期設定中は点数を送らない。
        If 初期設定中FLAG = False Then

            Send_SendTemp()

        End If

        BTN.BackColor = Color.LightSkyBlue

        If ラウンド番号 = 1 And 選手番号 = 1 Then
            PCS採点FLAG_11(PCS番号) = True
        ElseIf ラウンド番号 = 2 And 選手番号 = 1 Then
            PCS採点FLAG_21(PCS番号) = True
        ElseIf ラウンド番号 = 1 And 選手番号 = 2 Then
            PCS採点FLAG_12(PCS番号) = True
        ElseIf ラウンド番号 = 2 And 選手番号 = 2 Then
            PCS採点FLAG_22(PCS番号) = True
        End If



    End Sub


    Private Sub PCS_PB_Click(ByVal sender As Object, ByVal e As EventArgs)
        'CB_1_11

        Dim 選手番号 As Integer = Strings.Mid(sender.name, 7, 1)
        Dim ラウンド番号 As Integer = Strings.Mid(sender.name, 6, 1)
        Dim PCS番号 As Integer = Strings.Mid(sender.name, 4, 1)

        Dim PCS_PB As Button = CType(sender, Button)


        Dim 点数画面 As F1032_BR_PCS
        点数画面 = New F1032_BR_PCS

        Dim 背番号 As String
        Dim 選手色 As Color

        If 選手番号 = 1 Then
            背番号 = Me.LB_背番号_01.Text
            選手色 = Me.LB_背番号_01.BackColor
        Else
            背番号 = Me.LB_背番号_02.Text
            選手色 = Me.LB_背番号_02.BackColor

        End If

        点数画面.初期設定(S_採点結果_J.BR2_PCS設定_J(PCS番号), PCS_PB.Text, 背番号, 選手色)

        点数画面.ShowDialog()

        Dim 点数 = 点数画面.点数

        点数画面.Dispose()

        'MsgBox(点数)
        PCS_PB.Text = 点数


        Dim ソロ選手番号 As Integer = 0
        If S_採点結果_J.SG種別 = "S" Then
            'ソロの時

            'ソロ選手番号を検索
            For s = 1 To S_採点結果_J.選手数
                If S_採点結果_J.BR2_種目結果_J(1).BR2_選手結果_J(s).ヒート番号 = S_採点結果_J.ヒート番号 Then
                    ソロ選手番号 = s
                    s = S_採点結果_J.選手数
                End If
            Next s
            S_採点結果_J.BR2_種目結果_J(ラウンド番号).BR2_選手結果_J(ソロ選手番号).PCS得点(PCS番号).PCS素点 = 点数

        Else
            'ソロ以外の時

            If 右赤モード = False Then
                S_採点結果_J.BR2_種目結果_J(ラウンド番号).BR2_選手結果_J(選手番号).PCS得点(PCS番号).PCS素点 = 点数
            Else
                If 選手番号 = 1 Then
                    S_採点結果_J.BR2_種目結果_J(ラウンド番号).BR2_選手結果_J(2).PCS得点(PCS番号).PCS素点 = 点数
                Else
                    S_採点結果_J.BR2_種目結果_J(ラウンド番号).BR2_選手結果_J(1).PCS得点(PCS番号).PCS素点 = 点数
                End If
            End If
        End If





        PCS_PB.BackColor = Color.LightSkyBlue

        If S_採点結果_J.SG種別 = "S" Then
            If ラウンド番号 = 1 Then
                PCS採点FLAG_11(PCS番号) = True
            ElseIf ラウンド番号 = 2 Then
                PCS採点FLAG_21(PCS番号) = True
            Else

            End If

        Else

                If ラウンド番号 = 1 And 選手番号 = 1 Then
                PCS採点FLAG_11(PCS番号) = True
            ElseIf ラウンド番号 = 2 And 選手番号 = 1 Then
                PCS採点FLAG_21(PCS番号) = True
            ElseIf ラウンド番号 = 1 And 選手番号 = 2 Then
                PCS採点FLAG_12(PCS番号) = True
            ElseIf ラウンド番号 = 2 And 選手番号 = 2 Then
                PCS採点FLAG_22(PCS番号) = True
            End If


        End If

        Total計算(選手番号, ラウンド番号)

        Send_SendTemp()

    End Sub


    Private Sub 減点btn_Click(ByVal sender As Object, ByVal e As EventArgs)
        'PBD01_11

        Dim 選手番号 As Integer = Strings.Mid(sender.name, 8, 1)
        Dim ラウンド番号 As Integer = Strings.Mid(sender.name, 7, 1)
        Dim 減点番号 As Integer = Strings.Mid(sender.name, 5, 1)

        Dim 減点BTN As Button = CType(sender, Button)


        For r = 0 To S_採点結果_J.BR2_減点設定_J(減点番号).減点値数
            If CDec(減点BTN.Text) = S_採点結果_J.BR2_減点設定_J(減点番号).減点値リスト(r) Then

                If r >= S_採点結果_J.BR2_減点設定_J(減点番号).減点値数 Then
                    減点BTN.Text = 0
                Else
                    減点BTN.Text = S_採点結果_J.BR2_減点設定_J(減点番号).減点値リスト(r + 1).ToString
                End If

                r = S_採点結果_J.BR2_減点設定_J(減点番号).減点値数
            End If

        Next r


        Dim ソロ選手番号 As Integer = 0
        If S_採点結果_J.SG種別 = "S" Then
            'ソロの時

            'ソロ選手番号を検索
            For s = 1 To S_採点結果_J.選手数
                If S_採点結果_J.BR2_種目結果_J(1).BR2_選手結果_J(s).ヒート番号 = S_採点結果_J.ヒート番号 Then
                    ソロ選手番号 = s
                    s = S_採点結果_J.選手数
                End If
            Next s
            S_採点結果_J.BR2_種目結果_J(ラウンド番号).BR2_選手結果_J(ソロ選手番号).減点(減点番号).減点 = CDec(減点BTN.Text)

        Else
            'ソロ以外の時


            If 右赤モード = False Then
                S_採点結果_J.BR2_種目結果_J(ラウンド番号).BR2_選手結果_J(選手番号).減点(減点番号).減点 = CDec(減点BTN.Text)
            Else
                If 選手番号 = 1 Then
                    S_採点結果_J.BR2_種目結果_J(ラウンド番号).BR2_選手結果_J(2).減点(減点番号).減点 = CDec(減点BTN.Text)
                Else
                    S_採点結果_J.BR2_種目結果_J(ラウンド番号).BR2_選手結果_J(1).減点(減点番号).減点 = CDec(減点BTN.Text)
                End If
            End If
        End If



        Total計算(選手番号, ラウンド番号)

        Send_SendTemp()

    End Sub

    Private Sub Total計算(選手番号 As Integer, ラウンド番号 As Integer)   'ラウンド番号は１か２

        Dim Total As Decimal = 0

        For p = 1 To S_採点結果_J.PCS数
            Total = Total + CDec(CType(Me.Controls.Find("PB_" & p & "_" & ラウンド番号 & 選手番号, True)(0), Button).Text)
        Next p

        For r = 1 To S_採点結果_J.減点項目数
            Total = Total + CDec(CType(Me.Controls.Find("PBD0" & r & "_" & ラウンド番号 & 選手番号, True)(0), Button).Text)

        Next r


        'LB_Total_11
        CType(Me.Controls.Find("LB_Total_" & ラウンド番号 & 選手番号, True)(0), Label).Text = Total.ToString

        入力チェック()

    End Sub

    Private Function 入力チェック() As Boolean
        'PCSが全て設定されていれば True を返す

        Dim rc As Boolean = True

        Dim PCS数 As Integer = S_採点結果_J.PCS数
        If PCS数 > 3 Then
            PCS数 = 3
        End If

        If S_採点結果_J.種目記号_2 <> "" Then
            '2ラウンドの時
            If S_採点結果_J.SG種別 <> "S" And S_採点結果_J.選手数 >= 2 Then
                '選手2人の時

                For p = 1 To PCS数
                    If PCS採点FLAG_11(p) = False Then
                        rc = False
                        p = PCS数
                    End If
                    If PCS採点FLAG_12(p) = False Then
                        rc = False
                        p = PCS数
                    End If
                    If PCS採点FLAG_21(p) = False Then
                        rc = False
                        p = PCS数
                    End If
                    If PCS採点FLAG_22(p) = False Then
                        rc = False
                        p = PCS数
                    End If
                Next p

            Else
                '選手1人の時　ソロ
                For p = 1 To PCS数
                    If PCS採点FLAG_11(p) = False Then
                        rc = False
                        p = PCS数
                    End If
                    If PCS採点FLAG_21(p) = False Then
                        rc = False
                        p = PCS数
                    End If
                Next p

            End If


        Else
            '1ラウンドの時
            If S_採点結果_J.SG種別 <> "S" And S_採点結果_J.選手数 >= 2 Then
                '選手2人の時


                For p = 1 To PCS数
                    If PCS採点FLAG_11(p) = False Then
                        rc = False
                        p = PCS数
                    End If
                    If PCS採点FLAG_12(p) = False Then
                        rc = False
                        p = PCS数
                    End If
                Next p

            Else
                '選手1人の時　ソロ

                For p = 1 To PCS数
                    If PCS採点FLAG_11(p) = False Then
                        rc = False
                        p = PCS数
                    End If
                Next p
            End If
        End If


        'Sendボタンステータス更新
        If rc = True Then
            Me.PB_Send.Enabled = True
            Me.PB_Send.BackColor = Color.LightCyan
        Else
            Me.PB_Send.Enabled = False
            Me.PB_Send.BackColor = Color.LightGray
        End If


        Return rc



    End Function



    Private Sub PB_Send_Click(sender As Object, e As EventArgs) Handles PB_Send.Click


        'Sendボタンが押された時の対応

        PB_Send.Enabled = False

        S_採点結果_J.SEND_FLAG = "1"

        'イベントの発生
        RaiseEvent PushSendButton(Me, S_採点結果_J)


    End Sub


    Private 前回送付時刻 As DateTime = Nothing

    Private Sub Send_SendTemp()

        If 前回送付時刻 = Nothing Then

            'イベントの発生
            RaiseEvent SendTemp(Me, S_採点結果_J)

            前回送付時刻 = System.DateTime.Now

        Else
            Dim 差分 As New TimeSpan

            差分 = System.DateTime.Now - 前回送付時刻

            If 差分.TotalSeconds > 1 Then
                'イベントの発生
                RaiseEvent SendTemp(Me, S_採点結果_J)

                前回送付時刻 = System.DateTime.Now

            End If

        End If

    End Sub






    '=======================================
    '======タイマー処理=====================
    '=======================================

    Private TimerStartTime As Date    'タイマーの開始時刻
    Private TimerStatus As String      'タイマーのステータス P D J N
    Private CoundDownTime As TimeSpan  'カウントダウンの時間数

    Private Timer1 As Timer

    Private Sub タイマ初期設定()
        TimerStatus = "N"

        Me.LB_タイマー.Text = "  00:00"
        Me.LB_タイマー.BackColor = SystemColors.Control



        Timer1 = New Timer
        Timer1.Start()
        Timer1.Interval = 1000

        AddHandler Timer1.Tick, New EventHandler(AddressOf Timer1_Tick)

        Timer2.Interval = 1000
        Timer2.Enabled = True

    End Sub


    Public Sub タイマー更新(タイマカテゴリ As String, カウントダウン時間 As String)


        If タイマカテゴリ = "P" Then
            'カウントUPの時
            StartカウントUP()

        ElseIf タイマカテゴリ = "D" Then

            'カウントダウンの時
            StartカウントDOWN(カウントダウン時間)

        ElseIf タイマカテゴリ = "J" Then
            'ジャッジタイムのスタート

            StartJudgTime()

        Else

            'タイマーのストップ

            Stopタイマー()

        End If






    End Sub

    'タイマーの開始　カウントUP
    Private Sub StartカウントUP()

        TimerStartTime = System.DateTime.Now

        AddHandler Me.Closing,
      Sub()
          ' 画面が閉じられるときに、タイマを停止して破棄
          Timer2.Enabled = False
      End Sub

        ' タイマ開始ボタンをONに（＝タイマがスタートする）
        Me.Invoke(TimerDelegate, New Object() {"P 00:00", Color.Aqua})


        TimerStatus = "P"

    End Sub

    'タイマーの開始　カウントDown
    Private Sub StartカウントDOWN(カウントダウン時間 As String)


        TimerStartTime = System.DateTime.Now

        Dim min As Integer = Strings.Split(カウントダウン時間, ":")(0)
        Dim sec As Integer = Strings.Split(カウントダウン時間, ":")(1)

        CoundDownTime = New TimeSpan(0, min, sec + 1)


        AddHandler Me.Closing,
      Sub()
          ' 画面が閉じられるときに、タイマを停止して破棄
          Timer2.Enabled = False
      End Sub

        ' タイマ開始ボタンをONに（＝タイマがスタートする）
        Me.Invoke(TimerDelegate, New Object() {"D " & カウントダウン時間, Color.Aqua})


        TimerStatus = "D"

    End Sub

    'ジャッジタイマーのスタート
    Private Sub StartJudgTime()


        TimerStartTime = System.DateTime.Now

        Me.Invoke(TimerDelegate, New Object() {"J 00:00", Color.PeachPuff})

        TimerStatus = "J"

    End Sub

    'タイマーのストップ
    Private Sub Stopタイマー()

        Me.Invoke(TimerDelegate, New Object() {"  00:00", SystemColors.Control})

        Timer1.Enabled = False

        TimerStatus = "N"


    End Sub


    '=====タイマー画面の更新=======
    'デリゲート宣言
    Delegate Sub TimerUpdateDelegate(ByVal srt As String, カラー As Color)
    'デリゲート宣言をデータ型とした変数を作成
    Private TimerDelegate As New TimerUpdateDelegate(AddressOf Timer更新)



    Private Sub Timer更新(str As String, カラー As Color)

        Me.LB_タイマー.Text = str
        Me.LB_タイマー.BackColor = カラー

        If str = "D 00:00" Then
            'カウントダウンがゼロになったら、自動的にジャッジタイムのスタート
            StartJudgTime()
        End If

        'Dで、10秒以下の時はピンクに変更
        If Strings.Left(str, 4) = "D 00" Then
            If CInt(Strings.Right(str, 2)) <= 10 Then
                Me.LB_タイマー.BackColor = Color.Pink
            End If
        End If

    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs)

    End Sub

    Private Sub Timer2_Tick(sender As Object, e As EventArgs) Handles Timer2.Tick


        Dim str As String = ""

        If TimerStatus = "P" Then

            Dim diff = System.DateTime.Now - TimerStartTime

            Dim diff2 = Format(diff.Minutes, "00") & ":" & Format(diff.Seconds, "00")

            str = TimerStatus & " " & diff2

            Me.Invoke(TimerDelegate, New Object() {str, Color.Aqua})

        ElseIf TimerStatus = "J" Then

            Dim diff = System.DateTime.Now - TimerStartTime

            Dim diff2 = Format(diff.Minutes, "00") & ":" & Format(diff.Seconds, "00")


            str = TimerStatus & " " & diff2

            Me.Invoke(TimerDelegate, New Object() {str, Color.PeachPuff})

        ElseIf TimerStatus = "D" Then
            'カウントダウンの時

            Dim diff = CoundDownTime - (System.DateTime.Now - TimerStartTime)

            Dim diff2 = Format(diff.Minutes, "00") & ":" & Format(diff.Seconds, "00")

            str = TimerStatus & " " & diff2

            Me.Invoke(TimerDelegate, New Object() {str, Color.Aqua})


        End If


    End Sub
    '========タイマー処理ここまで ==================



    '****** イベントの定義
    Public Event PushSendButton(ByVal sender As Object, ByVal e As EventArgs)
    Public Event PushCloseButton(ByVal sender As Object, ByVal e As EventArgs)
    Public Event PushHELPButton(ByVal sender As Object, ByVal e As EventArgs)

    Public Event SendTemp(ByVal sender As Object, ByVal e As EventArgs)


    '********  Delegate メソッド **********************
    Delegate Sub DisposeMe()

    ''' 自分をDisposeにする
    '''  
    Sub DoDisposeMe()
        Me.Dispose()
    End Sub



    '****閉じるボタンが押された時の制御
    '<SecurityPermission(SecurityAction.Demand,   Flags:=SecurityPermissionFlag.UnmanagedCode)>
    Protected Overrides Sub WndProc(ByRef m As System.Windows.Forms.Message)
        Const WM_SYSCOMMAND As Integer = &H112
        Const SC_CLOSE As Long = &HF060L

        If m.Msg = WM_SYSCOMMAND AndAlso
            (m.WParam.ToInt64() And &HFFF0L) = SC_CLOSE Then

            Dim result As DialogResult = MessageBox.Show("Are you sure?", "Close", MessageBoxButtons.YesNo)
            If result = DialogResult.No Then
                Return
            Else
                RaiseEvent PushCloseButton(Me, New EventArgs)
            End If

        End If

        MyBase.WndProc(m)
    End Sub


    'ヘルプボタンの処理
    Private Helpステータス As Boolean
    Private Sub PB_HELP_Click(sender As Object, e As EventArgs) Handles PB_HELP.Click



        If Helpステータス = False Then
            S_採点結果_J.HELP = "START"

            Me.PB_HELP.BackColor = Color.Red
            Me.PB_HELP.ForeColor = Color.White

            Helpステータス = True

        Else
            S_採点結果_J.HELP = "END"

            Me.PB_HELP.BackColor = Color.LightSalmon
            Me.PB_HELP.ForeColor = Color.Black

            Helpステータス = False

        End If


        'イベントの発生
        RaiseEvent PushHELPButton(Me, S_採点結果_J)

    End Sub


End Class