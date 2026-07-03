Public Class F111A_PDJジャッジ画面


    Private S_採点結果 As S_採点結果_V2_J



    Private CaliMax As Double = 7.25
    Private CaliMin As Double = 4.0
    Private Cali有効FALG As Boolean = False


    Private 区分番号 As String
    Private ラウンド番号 As String
    Private 種目記号 As String
    Private ヒート番号 As Integer
    Private ジャッジ記号 As String

    Private 担当PCS_Global(8) As String  '1とか2とか 12 とか。。　各パネル毎

    '''PCSの色
    '''
    Private PCS色() As Color
    Private Shared PCSボタン() As Button

    Private 点数Panel_list(8) As Panel

    Private LB_背番号_list(8) As Label
    Private LB_PCS_list(8) As Label
    Private LB_得点_list(8) As Label

    'GOE用
    Private Tab_GOEList(3) As TabControl
    Private TB_課題List(3) As TextBox
    Private Shared GOEボタン() As Button
    Private GOE得点List(3) As TextBox



    Private 更新FLAG(8) As Boolean    'Sendボタン　パネル色の変更用

    Private BM番号 As Integer

    Private Sub F111_PDJジャッジ画面_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        点数ボタンの色付け()

        タイマ初期設定()

        Helpステータス = False

        Me.WindowState = FormWindowState.Maximized

        SENDボタンステータス()

        BM番号 = 0
    End Sub



    Public Sub 初期化(S_採点結果_ As S_採点結果_V2_J)

        S_採点結果 = S_採点結果_


        For i = 1 To 8
            更新FLAG(i) = False
        Next i



        Control配列作成()


        区分番号 = S_採点結果.区分番号
        ラウンド番号 = S_採点結果.ラウンド番号
        種目記号 = S_採点結果.現種目記号
        ヒート番号 = S_採点結果.現ヒート番号
        ジャッジ記号 = S_採点結果.ジャッジ記号



        '表題データセット
        Try

            Me.LB_区分名.Text = S_採点結果.区分名
            Me.LB_種目名.Text = S_採点結果.現種目名
            Me.LB_Heat.Text = "Heat " & S_採点結果.現ヒート番号 & "/" & S_採点結果.ヒート数
            Me.LB_Judge.Text = S_採点結果.ジャッジ記号 & " " & S_採点結果.ジャッジ名

            'キャリブレーション
            Me.LB_CALMAX.Text = S_採点結果.Cali_MAX
            Me.LB_CALMIN.Text = S_採点結果.Cali_MIN

            If S_採点結果.Cali_MAX <> 0 Then
                Cali有効FALG = True
                CaliMax = CDbl(S_採点結果.Cali_MAX)
            End If
            If S_採点結果.Cali_MIN <> 0 Then
                CaliMin = CDbl(S_採点結果.Cali_MIN)
            End If

            '点数ボタンの初期化
            点数ボタン初期化()



            'PCSボタンの有効化
            Dim 対象PCS数 = 0
            For p = 1 To S_採点結果.PCS数
                If 対象PCS数 <= 5 Then  'ボタンの最大数は5
                    If S_採点結果.担当PCS_J(ヒート番号).担当PCS(p).担当 = True Then

                        対象PCS数 = 対象PCS数 + 1

                        'ボタンの名前をPCS名にセット
                        PCSボタン(対象PCS数).Text = S_採点結果.PCS設定_J(p).PCS略称
                        'ボタンの色をセット
                        PCSボタン(対象PCS数).BackColor = PCS色(p)
                        'ボタンを表示
                        PCSボタン(対象PCS数).Visible = True


                    End If
                End If
            Next p


            '背番号、PCSのセット
            If S_採点結果.SG種別 = "S" Then
                '====ソロの時　PCS１つづつ採点する =====

                Dim PanelNo As Integer = 0

                'PCS数分のパネルにセットする。

                '現ヒートの出場選手　背番号を探す
                Dim 背番号 As String = ""
                Dim 選手番号 As Integer = 0
                For s = 1 To S_採点結果.選手数
                    If S_採点結果.S_採点結果_選手_J(s).ヒート番号 = S_採点結果.現ヒート番号 Then

                        背番号 = S_採点結果.S_採点結果_選手_J(s).背番号
                        選手番号 = s

                        s = S_採点結果.選手数
                    End If
                Next s

                '一旦すべてのパネルを隠す
                For pa = 1 To 8
                    点数Panel_list(pa).Visible = False
                Next pa


                For p = 1 To S_採点結果.PCS数
                    If S_採点結果.担当PCS_J(S_採点結果.現ヒート番号).担当PCS(p).担当 = True Then
                        PanelNo = PanelNo + 1

                        点数Panel_list(PanelNo).Visible = True

                        'PCSの名称をセット
                        LB_PCS_list(PanelNo).Text = S_採点結果.PCS設定_J(p).PCS略称


                        'PCS番号をGlobal PCSリストにセット
                        担当PCS_Global(PanelNo) = CStr(p)

                        '背番号をセット
                        LB_背番号_list(PanelNo).Text = 背番号

                        '得点が入っている時は、その値をセット
                        If S_採点結果.S_採点結果_選手_J(選手番号).PCS得点_J(p).PCS素点 = 0 Then
                            LB_得点_list(PanelNo).Text = ""

                        Else
                            LB_得点_list(PanelNo).Text = Format(CDbl(S_採点結果.S_採点結果_選手_J(選手番号).PCS得点_J(p).PCS素点), "0.00")

                            If LB_得点_list(PanelNo).Text <> "0.00" Then
                                更新FLAG(PanelNo) = True
                                点数Panel_list(PanelNo).BackColor = Color.LightCyan
                            End If

                        End If
                    End If

                Next p

            ElseIf S_採点結果.SG種別 = "G" Then
                '====グループの時　PCS２つづつ採点する =====


                Dim PanelNo As Integer = 0

                '出場選手分のパネルにセットする。

                '現ヒートの出場選手　背番号を探す
                Dim 背番号(8) As String
                Dim 選手番号(8) As Integer

                Dim HT選手数 As Integer = 0
                For s = 1 To S_採点結果.選手数
                    If HT選手数 <= 8 Then
                        If S_採点結果.S_採点結果_選手_J(s).ヒート番号 = S_採点結果.現ヒート番号 Then

                            HT選手数 = HT選手数 + 1

                            背番号(HT選手数) = S_採点結果.S_採点結果_選手_J(s).背番号
                            選手番号(HT選手数) = s

                        End If
                    Else
                        MsgBox(S_採点結果.現ヒート番号 & "ヒートの出場選手数が8組を超えています。")
                    End If
                Next s

                '担当PCSを作成

                Dim 担当PCS As String = ""
                Dim 担当PCS番号 As Integer = 0

                Dim 担当PCS_Global_Temp As String = ""
                For p = 1 To S_採点結果.PCS数
                    If S_採点結果.担当PCS_J(S_採点結果.現ヒート番号).担当PCS(p).担当 = True Then

                        If 担当PCS = "" Then
                            担当PCS = S_採点結果.PCS設定_J(p).PCS略称
                        Else
                            担当PCS = 担当PCS & "/" & S_採点結果.PCS設定_J(p).PCS略称
                        End If

                        担当PCS_Global_Temp = 担当PCS_Global_Temp & CStr(p)

                        担当PCS番号 = p
                    End If
                Next p



                '一旦すべてのパネルを隠す
                For pa = 1 To 8
                    点数Panel_list(pa).Visible = False
                Next pa


                For s = 1 To HT選手数
                    PanelNo = PanelNo + 1

                    点数Panel_list(PanelNo).Visible = True

                    'PCSの名称をセット
                    LB_PCS_list(PanelNo).Text = 担当PCS

                    'PCS番号をGlobal PCSリストにセット
                    担当PCS_Global(PanelNo) = CStr(担当PCS_Global_Temp)



                    '背番号をセット
                    LB_背番号_list(PanelNo).Text = 背番号(s)

                    '得点が入っている時は、その値をセット  （担当PCSの得点は全て同じ値が入っているという前提）
                    If S_採点結果.S_採点結果_選手_J(選手番号(s)).PCS得点_J(担当PCS番号).PCS素点 = 0 Then
                        LB_得点_list(PanelNo).Text = ""

                    Else
                        LB_得点_list(PanelNo).Text = Format(CDbl(S_採点結果.S_採点結果_選手_J(選手番号(s)).PCS得点_J(担当PCS番号).PCS素点), "0.00")

                        If LB_得点_list(PanelNo).Text <> "0.00" Then
                            更新FLAG(PanelNo) = True
                            点数Panel_list(PanelNo).BackColor = Color.LightCyan
                        End If

                    End If

                Next s

            ElseIf S_採点結果.SG種別 = "D" Then
                '====DUELの時　2組or1組でPCSを１つづつ採点する =====


                Dim PanelNo As Integer = 0

                '出場選手分のパネルにセットする。

                '現ヒートの出場選手　背番号を探す
                Dim 背番号(2) As String
                Dim 選手番号(2) As Integer

                Dim HT選手数 As Integer = 0
                For s = 1 To S_採点結果.選手数
                    If HT選手数 <= 8 Then
                        If S_採点結果.S_採点結果_選手_J(s).ヒート番号 = S_採点結果.現ヒート番号 Then

                            HT選手数 = HT選手数 + 1

                            背番号(HT選手数) = S_採点結果.S_採点結果_選手_J(s).背番号
                            選手番号(HT選手数) = s

                        End If
                    Else
                        MsgBox(S_採点結果.現ヒート番号 & "ヒートの出場選手数が2組を超えています。")
                    End If
                Next s

                '担当PCSを作成

                Dim 担当PCS(4) As String
                Dim 担当PCS番号(4) As Integer
                Dim 担当PCS数 As Integer = 0


                For p = 1 To S_採点結果.PCS数
                    If S_採点結果.担当PCS_J(S_採点結果.現ヒート番号).担当PCS(p).担当 = True Then
                        担当PCS数 = 担当PCS数 + 1

                        担当PCS(担当PCS数) = S_採点結果.PCS設定_J(p).PCS略称

                        担当PCS番号(担当PCS数) = p
                    End If
                Next p



                '一旦すべてのパネルを隠す
                For pa = 1 To 8
                    点数Panel_list(pa).Visible = False
                Next pa


                For s = 1 To HT選手数
                    For p = 1 To 担当PCS数


                        PanelNo = PanelNo + 1

                        点数Panel_list(PanelNo).Visible = True

                        'PCSの名称をセット
                        LB_PCS_list(PanelNo).Text = 担当PCS(p)

                        'PCS番号をGlobal PCSリストにセット
                        担当PCS_Global(PanelNo) = CStr(担当PCS番号(p))


                        '背番号をセット
                        LB_背番号_list(PanelNo).Text = 背番号(s)

                        '得点が入っている時は、その値をセット  
                        If S_採点結果.S_採点結果_選手_J(選手番号(s)).PCS得点_J(担当PCS番号(p)).PCS素点 = 0 Then
                            LB_得点_list(PanelNo).Text = ""

                        Else
                            LB_得点_list(PanelNo).Text = Format(CDbl(S_採点結果.S_採点結果_選手_J(選手番号(s)).PCS得点_J(担当PCS番号(p)).PCS素点), "0.00")

                            If LB_得点_list(PanelNo).Text <> "0.00" Then
                                更新FLAG(PanelNo) = True
                                点数Panel_list(PanelNo).BackColor = Color.LightCyan
                            End If

                        End If

                    Next p

                Next s


            End If


            'TESパネルの初期化　点数を配置
            If S_採点結果.課題数 > 0 Then
                For k = 1 To S_採点結果.課題数
                    Tab_GOEList(k).Visible = True

                    Dim 選手番号 As Integer = 0
                    For s = 1 To S_採点結果.選手数
                        If S_採点結果.S_採点結果_選手_J(s).ヒート番号 = S_採点結果.現ヒート番号 Then

                            選手番号 = s

                            s = S_採点結果.選手数
                        End If
                    Next s


                    '初期 点数をセット
                    GOE得点List(k).Text = CStr(S_採点結果.S_採点結果_選手_J(選手番号).GOE_J(k).GOE)


                    'フィガー名をセット
                    TB_課題List(k).Text = S_採点結果.課題設定_J(k).フィガー名

                    'ボタンの色を変更

                    For Each Button In Tab_GOEList(k).TabPages(0).Controls
                        If Button.GetType.Name = "Button" Then

                            If CDec(Button.text) = S_採点結果.S_採点結果_選手_J(選手番号).GOE_J(k).GOE Then
                                Button.BackColor = Color.Pink
                            Else
                                Button.BackColor = SystemColors.Control
                            End If
                        End If
                    Next


                Next k
            Else
                For k = 1 To 3
                    Tab_GOEList(k).Visible = False
                Next k


            End If




        Catch ex As Exception
            MsgBox(ex.ToString)
        End Try


        'Application.DoEvents()
        'Me.TopMost = True
        Me.Enabled = True
        Me.Activate()

    End Sub



    ''' コントロールを配列に格納
    ''' 
    Private Sub Control配列作成()

        Dim p
        Dim temp As Control()

        For p = 1 To 8
            'パネルリスト配列の作成
            temp = Me.Controls.Find("Panel_0" & p, True)
            点数Panel_list(p) = CType(temp(0), Panel)

            '背番号ラベル配列の作成
            temp = Me.Controls.Find("LB_背番号_0" & p, True)
            LB_背番号_list(p) = CType(temp(0), Label)

            'PCSラベル配列の作成
            temp = Me.Controls.Find("LB_PCS_0" & p, True)
            LB_PCS_list(p) = CType(temp(0), Label)

            '得点ラベル配列の作成
            temp = Me.Controls.Find("LB_得点0" & p, True)
            LB_得点_list(p) = CType(temp(0), Label)

        Next p


        'PCSの色をセット
        ReDim PCS色(10)
        PCS色(1) = Color.LemonChiffon
        PCS色(2) = Color.SpringGreen
        PCS色(3) = Color.Aqua
        PCS色(4) = Color.Pink
        PCS色(5) = Color.LightSalmon
        PCS色(6) = Color.LemonChiffon
        PCS色(7) = Color.SpringGreen
        PCS色(8) = Color.Aqua
        PCS色(9) = Color.Pink
        PCS色(10) = Color.LightSalmon

        'PCSボタンを配列にセット
        ReDim PCSボタン(5)
        PCSボタン(1) = Me.PB_PCS01
        PCSボタン(2) = Me.PB_PCS02
        PCSボタン(3) = Me.PB_PCS03
        PCSボタン(4) = Me.PB_PCS04
        PCSボタン(5) = Me.PB_PCS05


        'GOEパネル
        Tab_GOEList(1) = Me.Tab_K1
        Tab_GOEList(2) = Me.Tab_K2
        Tab_GOEList(3) = Me.Tab_K3

        For k = 1 To 3
            '課題ラベル配列の作成
            temp = Me.Controls.Find("TB_K" & k, True)
            TB_課題List(k) = CType(temp(0), TextBox)

        Next k

        GOE得点List(1) = Me.TB_GOE1
        GOE得点List(2) = Me.TB_GOE2
        GOE得点List(3) = Me.TB_GOE3


    End Sub

    '''  点数ボタンを配列に格納
    ''' 
    Private PB_点数_List() As Button = New Button(16) {}
    Private PB_パネル毎(8) As Array

    Private Sub 点数ボタン初期化()


        '16 x 8 =128 個のボタン
        '17 x 8 = 136
        '23 x 8 = 184

        Dim 点数ボタンList(184) As Button
        Dim PanelConrtol As Object

        Dim i As Integer = 0
        For p = 1 To 8
            For Each PanelConrtol In 点数Panel_list(p).Controls
                If PanelConrtol.GetType.Name = "Button" Then

                    点数ボタンList(i) = CType(PanelConrtol, Button)

                    '点数ボタンが押された時にイベントを発生
                    AddHandler 点数ボタンList(i).Click, AddressOf PB_点数_Button_Click

                    i = i + 1

                ElseIf PanelConrtol.GetType.Name = "Label" Then
                    If Strings.Left(PanelConrtol.name, 5) = "LB_得点" Then
                        '得点Labelが更新された時にイベントを発生
                        AddHandler CType(PanelConrtol, Label).TextChanged, AddressOf LB_得点_Changed
                    End If
                End If

            Next
        Next p


        'GOEボタンの初期化
        'PB_K1_M3
        Dim GOEボタンList(21) As Button

        i = 0
        For k = 1 To 3
            For Each TabControl In Tab_GOEList(k).TabPages(0).Controls

                If TabControl.GetType.Name = "Button" Then
                    GOEボタンList(i) = CType(TabControl, Button)

                    'GOEボタンが押された時にイベントを発生
                    AddHandler GOEボタンList(i).Click, AddressOf PB_GOE_Button_Click

                    i = i + 1


                End If

            Next
        Next k



    End Sub


    ' *****  イベント **************************
    '


    ''' 点数ボタンが押された時の処理
    ''' 
    Private Sub PB_点数_Button_Click(sender As Object, e As EventArgs)

        'MsgBox(sender.name.ToString)

        'パネル番号を確認
        Dim パネル番号 As Integer
        パネル番号 = CInt(Strings.Right(sender.name.ToString, 2))

        '現在の得点を 得点に保管
        Dim 得点 As String
        Dim 得点LB As Control()
        得点LB = Me.Controls.Find("LB_得点0" & パネル番号, True)

        If 得点LB(0).Text = "" Then
            '初期値は、ブランク
            得点 = "0.00"
        Else
            得点 = 得点LB(0).Text
        End If

        '新得点を計算して表示
        Dim temp得点 As Double
        Select Case Strings.Mid(sender.name.ToString, 3, 1)
            Case "U"
                'UP ボタン
                temp得点 = CDbl(得点) + 0.1
                If temp得点 >= 10.0 Then
                    得点LB(0).Text = "10.00"
                Else
                    得点LB(0).Text = temp得点.ToString("0.00")
                End If

            Case "D"
                'Down ボタン
                temp得点 = CDbl(得点) - 0.1
                If temp得点 <= 0.00 Then
                    得点LB(0).Text = "0.00"
                Else
                    得点LB(0).Text = temp得点.ToString("0.00")
                End If

            Case "P"
                '小数点ボタン
                得点LB(0).Text = Strings.Left(得点, 2) & Strings.Mid(sender.name.ToString, 4, 2)

            Case Else
                '整数ボタン
                If Strings.Mid(sender.name.ToString, 3, 2) = "10" Then
                    得点LB(0).Text = Strings.Mid(sender.name.ToString, 3, 2) & Strings.Right(得点, 3)
                Else
                    得点LB(0).Text = Strings.Mid(sender.name.ToString, 4, 1) & Strings.Right(得点, 3)
                End If

        End Select


        '更新されたらパネルカラーを変更
        更新FLAG(パネル番号) = True
        点数Panel_list(パネル番号).BackColor = Color.LightCyan


        SENDボタンステータス()

        'SendTempの送信
        Send_SendTemp()

    End Sub

    ''' 得点が更新されたときの処理
    ''' 
    Private Sub LB_得点_Changed(sender As Object, e As EventArgs)

        'パネル番号を確認
        Dim パネル番号 As Integer
        パネル番号 = CInt(Strings.Right(sender.name.ToString, 2))

        '元のパネルのカラー
        Dim パネルカラー As Color
        パネルカラー = Me.Controls.Find("Panel_0" & パネル番号, True)(0).BackColor

        '点数の範囲を確認
        '10点を超えたときは10点に変更
        If sender.text = "" Then

        ElseIf CDbl(sender.text) > 10 Then
            sender.text = "10.00"
        Else

        End If

        '10点超えのときは、バックを赤に
        If sender.text = "" Then
            sender.backcolor = パネルカラー
        ElseIf CDbl(sender.text) > 10 Then
            sender.backcolor = Color.Magenta
        ElseIf sender.text <> "" Then
            sender.backcolor = Color.LightCyan
        Else
            sender.backcolor = パネルカラー
        End If

        'キャリブレーション超・下の時は、文字を赤に
        If sender.text <> "" And Cali有効FALG = True Then
            '1.5超外れている場合
            If CDbl(sender.text) > CaliMax + 1.5 Then
                sender.forecolor = Color.Red
                sender.backcolor = Color.Pink
            ElseIf CDbl(sender.text) < CaliMin - 1.5 Then
                sender.forecolor = Color.Red
                sender.backcolor = Color.Pink

                '乖離が1.5以下の場合
            ElseIf CDbl(sender.text) > CaliMax Then
                sender.forecolor = Color.Red
                sender.backcolor = Color.LemonChiffon
            ElseIf CDbl(sender.text) < CaliMin Then
                sender.forecolor = Color.Red
                sender.backcolor = Color.LemonChiffon

            Else
                sender.forecolor = Color.Black
                sender.backcolor = Color.LightCyan
            End If
        End If


        '点数ボタンの色付け
        点数ボタンの色付け()

        'SENDボタンステータス()



    End Sub

    Private Sub JSONセット(SNDTYPE As String)
        'JSONに値をセット
        'SNDTYPEが"SEND"の時は、SEND_FLAGをONにする

        '＊＊＊＊＊　得点でJSON　更新

        'PCS

        For pa = 1 To 8
            If 点数Panel_list(pa).Visible = True Then

                '選手番号の特定
                Dim 選手番号 As Integer = 0
                For s = 1 To S_採点結果.選手数
                    If S_採点結果.S_採点結果_選手_J(s).背番号 = LB_背番号_list(pa).Text Then
                        選手番号 = s
                        s = S_採点結果.選手数
                    End If
                Next s

                'PCS番号の特定  1つのケースも2つのケースもある
                For p = 1 To S_採点結果.PCS数
                    If InStr(担当PCS_Global(pa), CStr(p)) > 0 Then

                        If LB_得点_list(pa).Text = "" Then
                            S_採点結果.S_採点結果_選手_J(選手番号).PCS得点_J(p).PCS素点 = 0
                        Else
                            S_採点結果.S_採点結果_選手_J(選手番号).PCS得点_J(p).PCS素点 = CDec(LB_得点_list(pa).Text)
                        End If


                    End If
                Next p

                If SNDTYPE = "SEND" Then
                    S_採点結果.S_採点結果_選手_J(選手番号).SEND_FLAG = "1"
                End If

            End If


        Next pa

        'GOE
        If S_採点結果.課題数 > 0 Then

            Dim 選手番号 As Integer = 0
            For s = 1 To S_採点結果.選手数
                If S_採点結果.S_採点結果_選手_J(s).背番号 = LB_背番号_list(1).Text Then
                    選手番号 = s
                    s = S_採点結果.選手数
                End If
            Next s


            For k = 1 To S_採点結果.課題数
                S_採点結果.S_採点結果_選手_J(選手番号).GOE_J(k).GOE = CDec(GOE得点List(k).Text)

            Next k
        End If





    End Sub



    Private Sub 点数ボタンの色付け()
        '表示されている得点に合わせて、点数ボタンの色付けをする。

        For p = 1 To 8  '最大８パネル
            If 点数Panel_list(p).Visible = True Then
                If LB_得点_list(p).Text <> "" Then

                    Dim 整数部 As String = Fix(CDbl(LB_得点_list(p).Text)).ToString
                    Dim 小数部 As String = ((CDbl(LB_得点_list(p).Text) - Fix(CDbl(LB_得点_list(p).Text))) * 100).ToString

                    For Each PanelConrtol In 点数Panel_list(p).Controls
                        If PanelConrtol.GetType.Name = "Button" Then
                            If Strings.Mid(CType(PanelConrtol, Button).Name, 3, 1) = "P" Then '小数点ボタン
                                If CInt(Strings.Mid(CType(PanelConrtol, Button).Name, 4, 2)) = CInt(小数部) Then
                                    CType(PanelConrtol, Button).BackColor = Color.Pink
                                Else
                                    CType(PanelConrtol, Button).BackColor = SystemColors.Control
                                End If
                            ElseIf IsNumeric(Strings.Mid(CType(PanelConrtol, Button).Name, 3, 1)) Then  '整数部ボタン
                                If CInt(Strings.Mid(CType(PanelConrtol, Button).Name, 3, 2)) = CInt(整数部) Then
                                    CType(PanelConrtol, Button).BackColor = Color.Pink
                                Else
                                    CType(PanelConrtol, Button).BackColor = SystemColors.Control
                                End If
                            End If

                        End If


                    Next
                End If
            End If
        Next p

    End Sub


    ''' GOEボタンが押された時の処理
    ''' 
    Private Sub PB_GOE_Button_Click(sender As Object, e As EventArgs)

        'PB_K1_M3
        'MsgBox(sender.name.ToString)

        'GOE番号を確認
        Dim GOE番号 As Integer
        GOE番号 = CInt(Strings.Mid(sender.name.ToString, 5, 1))



        'ボタンの色を変更
        For Each TabConrtol In Tab_GOEList(GOE番号).TabPages(0).Controls
            If TabConrtol.GetType.Name = "Button" Then

                If sender.Text = CType(TabConrtol, Button).Text Then
                    '押されたボタン
                    CType(TabConrtol, Button).BackColor = Color.Pink

                    GOE得点List(GOE番号).Text = CType(TabConrtol, Button).Text


                Else

                    CType(TabConrtol, Button).BackColor = SystemColors.Control

                End If

            End If
        Next



        SENDボタンステータス()

        'SendTempの送信
        Send_SendTemp()

    End Sub




    Private Sub SENDボタンステータス()
        'Sendボタンのステータスを確認

        Dim OKFLAG = True

        For i = 1 To 8
            If 点数Panel_list(i).Visible = True Then
                If 更新FLAG(i) = False Then
                    OKFLAG = False
                    i = 8
                End If
            End If
        Next i

        If OKFLAG = True Then

            Me.PB_Send.Enabled = True
            Me.PB_Send.BackColor = Color.LightCyan

        Else
            Me.PB_Send.Enabled = False
            Me.PB_Send.BackColor = Color.LightGray


        End If

        'GOE Tabのチェック
        For k = 1 To 3
            If GOE得点List(k).Text = "" Then
                OKFLAG = False
                k = 3
            End If
        Next k


    End Sub


    Private Sub PB_Send_Click(sender As Object, e As EventArgs) Handles PB_Send.Click


        'Sendボタンが押された時の対応
        JSONセット("SEND")

        PB_Send.Enabled = False

        'ヒート毎のSEND_FLAGをONにする必要がある

        'S_採点結果.SEND_FLAG = "1"

        'イベントの発生
        RaiseEvent PushSendButton(Me, S_採点結果)


    End Sub


    Private 前回送付時刻 As DateTime = Nothing

    Private Sub Send_SendTemp()

        If 前回送付時刻 = Nothing Then

            'イベントの発生
            JSONセット("TEMP")

            RaiseEvent SendTemp(Me, S_採点結果)

            前回送付時刻 = System.DateTime.Now

        Else
            Dim 差分 As New TimeSpan

            差分 = System.DateTime.Now - 前回送付時刻

            If 差分.TotalSeconds > 1 Then
                'イベントの発生
                JSONセット("TEMP")

                RaiseEvent SendTemp(Me, S_採点結果)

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
    Public Event PushBMButton(ByVal sender As Object, ByVal e As EventArgs)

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

        Dim F101_SendDataEventArgs As F101_SendDataEventArgs
        F101_SendDataEventArgs = New F101_SendDataEventArgs(区分番号, ラウンド番号, ジャッジ記号, 種目記号, ヒート番号)

        If Helpステータス = False Then
            F101_SendDataEventArgs.HELP = "START"

            Me.PB_HELP.BackColor = Color.Red
            Me.PB_HELP.ForeColor = Color.White

            Helpステータス = True

        Else
            F101_SendDataEventArgs.HELP = "END"

            Me.PB_HELP.BackColor = Color.LightSalmon
            Me.PB_HELP.ForeColor = Color.Black

            Helpステータス = False

        End If


        'イベントの発生
        RaiseEvent PushHELPButton(Me, F101_SendDataEventArgs)

    End Sub

    'ブックマークボタンの処理
    Private Sub PB_BookMark_Click(sender As Object, e As EventArgs) Handles PB_BookMark.Click

        BM番号 = BM番号 + 1

        Dim タイマーカテゴリ As String
        Dim タイマー時間 As String

        タイマーカテゴリ = Strings.Left(Me.LB_タイマー.Text, 1)
        タイマー時間 = Strings.Right(Me.LB_タイマー.Text, 5)


        Dim F101_SendDataEventArgs As F101_SendDataEventArgs
        F101_SendDataEventArgs = New F101_SendDataEventArgs(区分番号, ラウンド番号, ジャッジ記号, 種目記号, ヒート番号, BM番号, タイマーカテゴリ, タイマー時間)

        PB_BookMark.Text = "BookMark " & BM番号


        'イベントの発生
        RaiseEvent PushBMButton(Me, F101_SendDataEventArgs)
    End Sub





End Class