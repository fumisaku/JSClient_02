Public Class F103_BRジャッジ画面

    Private Denbun As Denbun_C

    Private CaliMax As Double = 7.25
    Private CaliMin As Double = 4.0
    Private Cali有効FALG As Boolean = False


    Private 区分番号 As String
    Private ラウンド番号 As String
    Private 種目記号 As String
    Private ヒート番号 As Integer
    Private ジャッジ記号 As String
    Private PCS番号リスト(8) As String


    '''PCSの色
    '''
    Private PCS色() As Color
    Private Shared PCSボタン() As Button

    Private 点数Panel_list(10) As Panel

    Private LB_背番号_list(10) As Label
    Private LB_PCS_list(10) As Label
    Private LB_得点_list(10) As Label

    Private LB_減点_list(10) As Label

    Private 更新FLAG(8) As Boolean    'Sendボタン　パネル色の変更用

    '各選手、各減点項目の結果
    Private 減点結果(8, 10) As Double


    Private Sub F103_BRジャッジ画面_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        点数ボタンの色付け()

        タイマ初期設定()

        Helpステータス = False

        Me.WindowState = FormWindowState.Maximized

        SENDボタンステータス()

    End Sub

    Private Sub PB_Send_Click(sender As Object, e As EventArgs) Handles PB_Send.Click

        'Sendボタンが押された時の対応

        PB_Send.Enabled = False

        Dim F103_SendDataEventArgs As F103_SendDataEventArgs
        F103_SendDataEventArgs = New F103_SendDataEventArgs(区分番号, ラウンド番号, ジャッジ記号, 種目記号, ヒート番号)

        For i = 1 To 8
            F103_SendDataEventArgs.背番号リスト(i) = Me.LB_背番号_list(i).Text
            F103_SendDataEventArgs.PCS番号リスト(i) = Me.PCS番号リスト(i)

            If IsNumeric(Me.LB_得点_list(i).Text) Then
                F103_SendDataEventArgs.点数リスト(i) = CDbl(Me.LB_得点_list(i).Text)
            End If
        Next i

        '減点結果の更新
        Dim 減点ボタン As Control()
        For 選手番号 = 1 To 2
            For 減点番号 = 1 To 6

                減点ボタン = Me.Controls.Find("PBD" & 減点番号.ToString("00") & "_" & 選手番号.ToString("00"), True)


                減点結果(選手番号, 減点番号) = CDbl(減点ボタン(0).Text)

            Next 減点番号

        Next 選手番号


        F103_SendDataEventArgs.減点点数リスト = 減点結果


        'イベントの発生
        RaiseEvent PushSendButton(Me, F103_SendDataEventArgs)

    End Sub

    Private Sub Send_SendTemp()

        Dim F103_SendDataEventArgs As F103_SendDataEventArgs
        F103_SendDataEventArgs = New F103_SendDataEventArgs(区分番号, ラウンド番号, ジャッジ記号, 種目記号, ヒート番号)

        For i = 1 To 8
            F103_SendDataEventArgs.背番号リスト(i) = Me.LB_背番号_list(i).Text
            F103_SendDataEventArgs.PCS番号リスト(i) = Me.PCS番号リスト(i)

            If IsNumeric(Me.LB_得点_list(i).Text) Then
                F103_SendDataEventArgs.点数リスト(i) = CDbl(Me.LB_得点_list(i).Text)
            End If
        Next i

        '減点結果の更新
        Dim 減点ボタン As Control()
        For 選手番号 = 1 To 2
            For 減点番号 = 1 To 6

                減点ボタン = Me.Controls.Find("PBD" & 減点番号.ToString("00") & "_" & 選手番号.ToString("00"), True)


                減点結果(選手番号, 減点番号) = CDbl(減点ボタン(0).Text)

            Next 減点番号

        Next 選手番号

        F103_SendDataEventArgs.減点点数リスト = 減点結果

        'イベントの発生
        RaiseEvent SendTemp(Me, F103_SendDataEventArgs)
    End Sub


    Public Sub 初期化(_Denbun As Denbun_C)


        For i = 1 To 8
            更新FLAG(i) = False
        Next i


        Denbun = _Denbun

        Control配列作成()


        区分番号 = Denbun.ANSHEAT_区分番号
        ラウンド番号 = Denbun.ANSHEAT_ラウンド番号
        種目記号 = Denbun.ANSHEAT_種目記号
        ヒート番号 = Denbun.ANSHEAT_A_ヒート番号(1)
        ジャッジ記号 = Denbun.ANSHEAT_ジャッジ記号

        For i = 1 To 8
            PCS番号リスト(i) = Denbun.ヒート情報.PCS番号(i)
        Next i

        '表題データセット
        Try

            Me.LB_区分名.Text = Denbun.ANSHEAT_区分名
            Me.LB_種目名.Text = Denbun.ANSHEAT_種目名
            Me.LB_Heat.Text = "Heat " & Denbun.ANSHEAT_A_ヒート番号(1) & "/" & Denbun.ANSHEAT_ヒート数
            Me.LB_Judge.Text = Denbun.ANSHEAT_ジャッジ記号 & " " & Denbun.ANSHEAT_ジャッジ名

            'キャリブレーション
            Me.LB_CALMAX.Text = Denbun.ANSHEAT_Cali_最大値
            Me.LB_CALMIN.Text = Denbun.ANSHEAT_Cali_最小値

            If Denbun.ANSHEAT_Cali_最大値 <> "" Then
                Cali有効FALG = True
                CaliMax = CDbl(Denbun.ANSHEAT_Cali_最大値)
            End If
            If Denbun.ANSHEAT_Cali_最小値 <> "" Then
                CaliMin = CDbl(Denbun.ANSHEAT_Cali_最小値)
            End If

            '点数ボタンの初期化
            点数ボタン初期化()

            減点ボタン初期化()


            'PCSボタン
            'どのPCSがあるか確認

            Dim i, j, 対象PCS数 As Integer
            Dim PCSリスト(10) As String

            'どのPCSが含まれているか確認
            For i = 1 To 8
                For j = 1 To 9
                    If InStr(Denbun.ヒート情報.PCS番号(i), (CStr(j))) > 0 Then
                        PCSリスト(j) = Denbun.ANSHEAT_A_PCS名(j)
                    End If
                Next j
                If InStr(Denbun.ヒート情報.PCS番号(i), "0") > 0 Then
                    PCSリスト(10) = Denbun.ANSHEAT_A_PCS名(10)
                End If
            Next i

            'PCSボタンの有効化


            '背番号、PCSのセット

            If Denbun.ANSHEAT_ソログループ区分 = "S" Or Denbun.ANSHEAT_ソログループ区分 = "G" Then
                'ソロ競技、グループ競技の時

                For i = 1 To 8  '最大８パネル
                    If Denbun.ヒート情報.背番号(i) = "" Then
                        '受け取った背番号がブランクの時は、パネルを非表示にする
                        点数Panel_list(i).Visible = False

                        LB_背番号_list(i).Text = ""

                    Else
                        '背番号があるとき
                        LB_背番号_list(i).Text = Denbun.ヒート情報.背番号(i)

                        'PCSの名称をセット
                        LB_PCS_list(i).Text = Get_PCSText(Denbun.ヒート情報.PCS番号(i))

                        '得点が入っている時は、その値をセット
                        If Denbun.ヒート情報.点数(i) = "" Then
                            LB_得点_list(i).Text = ""
                        Else
                            LB_得点_list(i).Text = Format(CDbl(Denbun.ヒート情報.点数(i)), "0.00")

                            If LB_得点_list(i).Text <> "0.00" Then
                                更新FLAG(i) = True
                                点数Panel_list(i).BackColor = Color.LightCyan
                            End If

                        End If

                        点数Panel_list(i).Visible = True
                    End If



                Next i

            Else
                'マッチの時



                Dim 選手数 As Integer = Denbun.ANSHEAT_A_ヒート毎出場選手数(Denbun.ANSHEAT_A_ヒート番号(1))
                Dim PCS数 As Integer = 対象PCS数 - 1
                PCS数 = 4


                For i = 1 To 8  '最大８パネル
                    If Denbun.ヒート情報.背番号(i) = "" Then
                        '受け取った背番号がブランクの時は、パネルを非表示にする
                        点数Panel_list(i).Visible = False

                        LB_背番号_list(i).Text = ""

                    Else
                        '背番号があるとき
                        LB_背番号_list(i).Text = Denbun.ヒート情報.背番号(i)


                        '背番号に色を付ける（対戦用）

                        If PCS数 = 4 And 選手数 = 2 Then
                            If i Mod 2 = 0 Then
                                LB_背番号_list(i).BackColor = Color.Cyan

                            Else
                                LB_背番号_list(i).BackColor = Color.Red

                            End If

                        End If


                        'PCSの名称をセット
                        LB_PCS_list(i).Text = Get_PCSText(Denbun.ヒート情報.PCS番号(i))

                        '得点が入っている時は、その値をセット
                        If Denbun.ヒート情報.点数(i) = "" Then
                            LB_得点_list(i).Text = ""
                        Else
                            LB_得点_list(i).Text = Format(CDbl(Denbun.ヒート情報.点数(i)), "0.00")

                            If LB_得点_list(i).Text <> "0.00" Then
                                更新FLAG(i) = True
                                点数Panel_list(i).BackColor = Color.LightCyan
                            End If

                        End If

                        点数Panel_list(i).Visible = True
                    End If



                Next i


            End If



            '減点項目のセット 　パネル９と１０
            For i = 9 To 10
                If Denbun.ヒート情報.背番号(i) = "" Then
                    '受け取った背番号がブランクの時は、パネルを非表示にする
                    点数Panel_list(i).Visible = False

                    LB_背番号_list(i).Text = ""

                Else
                    '背番号があるとき
                    LB_背番号_list(i).Text = Denbun.ヒート情報.背番号(i)

                    '背番号に色を付ける（対戦用）
                    If i Mod 2 = 0 Then
                        LB_背番号_list(i).BackColor = Color.Cyan

                    Else
                        LB_背番号_list(i).BackColor = Color.Red

                    End If

                    点数Panel_list(i).Visible = True

                End If

                '点数Panel_list(i).Visible = True

            Next i

            '減点項目名の設定
            For r = 1 To 6
                If Denbun.ANSHEAT_減点項目名(r) = "" Then
                    LB_減点_list(r).Text = ""
                    LB_減点_list(r).Visible = False

                Else
                    LB_減点_list(r).Text = Denbun.ANSHEAT_減点項目名(r)
                    LB_減点_list(r).Visible = True

                End If
            Next r



            Dim temp As Control()
            'ボタンを表示
            Dim 得点 As Double = 0
            For i = 1 To 2    '選手数　　BRは２組のみ

                得点 = 0

                For r = 1 To 6  '減点項目番号 1-6

                    temp = Me.Controls.Find("PBD" & r.ToString("00") & "_" & i.ToString("00"), True)

                    '該当選手分のボタンの内、減点項目が無いものは非表示
                    If r <= CInt(Denbun.ANSHEAT_減点項目数) Then
                        CType(temp(0), Button).Visible = True
                    Else
                        CType(temp(0), Button).Visible = False
                    End If

                    '過去得点を設定
                    If Denbun.ヒート情報.減点詳細(i, r) IsNot Nothing Then
                        CType(temp(0), Button).Text = Denbun.ヒート情報.減点詳細(i, r)

                        If Denbun.ヒート情報.減点詳細(i, r) <> "0" Then
                            '過去得点が0ではない時は赤に色付け
                            CType(temp(0), Button).ForeColor = Color.Red
                        End If

                    End If

                    If r >= 2 Then
                        If Denbun.ヒート情報.減点詳細(i, r) IsNot Nothing Then
                            得点 = 得点 + CDbl(Denbun.ヒート情報.減点詳細(i, r))
                        End If

                    End If

                Next r

                '過去得点を表示
                If Denbun.ヒート情報.減点詳細(i, 1) = "1" Then
                    LB_得点_list(i + 8).Text = "LOST"
                    LB_得点_list(i + 8).BackColor = Color.LightPink
                Else
                    LB_得点_list(i + 8).Text = 得点

                    If 得点 <> 0 Then
                        LB_得点_list(i + 8).BackColor = Color.LightPink
                    End If
                End If

            Next i



        Catch ex As Exception
            MsgBox(ex.ToString)
        End Try


        'Application.DoEvents()
        'Me.TopMost = True
        Me.Enabled = True
        Me.Activate()

    End Sub

    ''' PCS番号を渡すと、PCSの文字列を返す（８つのパネル用）
    ''' 
    ''' 
    Private Function Get_PCSText(PCS番号 As String)

        Dim p As Integer
        Dim PCSText As String = ""


        For p = 1 To 9
            If InStr(PCS番号, CStr(p)) > 0 Then

                If PCSText = "" Then
                    PCSText = Denbun.ANSHEAT_A_PCS名(p)
                Else
                    PCSText = PCSText & "/" & Denbun.ANSHEAT_A_PCS名(p)
                End If
            End If
        Next p

        If InStr(PCS番号, "0") > 0 Then

            If PCSText = "" Then
                PCSText = Denbun.ANSHEAT_A_PCS名(10)
            Else
                PCSText = PCSText & "/" & Denbun.ANSHEAT_A_PCS名(10)
            End If
        End If

        Return PCSText

    End Function

    ''' コントロールを配列に格納
    ''' 
    Private Sub Control配列作成()

        Dim p As Integer
        Dim temp As Control()

        For p = 1 To 10
            'パネルリスト配列の作成
            temp = Me.Controls.Find("Panel_" & p.ToString("00"), True)
            点数Panel_list(p) = CType(temp(0), Panel)

            '背番号ラベル配列の作成
            temp = Me.Controls.Find("LB_背番号_" & p.ToString("00"), True)
            LB_背番号_list(p) = CType(temp(0), Label)

            'PCSラベル配列の作成
            temp = Me.Controls.Find("LB_PCS_" & p.ToString("00"), True)
            LB_PCS_list(p) = CType(temp(0), Label)

            '得点ラベル配列の作成
            temp = Me.Controls.Find("LB_得点" & p.ToString("00"), True)
            LB_得点_list(p) = CType(temp(0), Label)

        Next p


        '減点項目名ラベル配列の作成
        For p = 1 To 6
            temp = Me.Controls.Find("LB_減点0" & p, True)
            LB_減点_list(p) = CType(temp(0), Label)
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




    End Sub

    '''  点数ボタンを配列に格納
    ''' 
    Private PB_点数_List() As Button = New Button(16) {}
    Private PB_パネル毎(8) As Array

    Private Sub 点数ボタン初期化()


        '16 x 8 =128 個のボタン
        '17 x 8 = 136
        Dim 点数ボタンList(136) As Button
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

    End Sub


    Private Sub 減点ボタン初期化()


        '10 x 8 =80 個のボタン
        Dim temp As Control()
        Dim 減点ボタンList(80) As Button



        Dim i As Integer = 1
        For s = 1 To 2  '選手数
            For r = 1 To 6 '減点項目数
                temp = Me.Controls.Find("PBD" & r.ToString("00") & "_" & s.ToString("00"), True)
                減点ボタンList(i) = CType(temp(0), Button)

                減点ボタンList(i).Text = "0"
                '点数ボタンが押された時にイベントを発生
                AddHandler 減点ボタンList(i).Click, AddressOf PB_減点_Button_Click

                If LB_減点_list(r).Text = "" Then
                    '減点項目が無い場合
                    減点ボタンList(i).Visible = False
                Else
                    減点ボタンList(i).Visible = True
                End If

                i = i + 1
            Next r
        Next s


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
            得点 = " 0.00"
        Else
            得点 = 得点LB(0).Text
        End If

        '新得点を計算して表示
        Dim temp得点 As Double
        Select Case Strings.Mid(sender.name.ToString, 3, 1)
            Case "U"
                'UP ボタン
                temp得点 = CDbl(得点) + 0.25
                If temp得点 >= 10.0 Then
                    得点LB(0).Text = "10.00"
                Else
                    得点LB(0).Text = " " & temp得点.ToString("0.00")
                End If

            Case "D"
                'Down ボタン
                temp得点 = CDbl(得点) - 0.25
                If temp得点 <= 0.00 Then
                    得点LB(0).Text = " 0.00"
                Else
                    得点LB(0).Text = " " & temp得点.ToString("0.00")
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


        'ブレイキンの場合、他のPCSに同じ得点を反映する。
        'Dim 今回得点 As Double = CDbl(得点LB(0).Text)
        'If パネル番号 Mod 2 = 1 Then
        ' ''奇数の特
        ' For p = 1 To 7 Step 2
        '得点LB = Me.Controls.Find("LB_得点0" & p, True)
        '
        'If CDbl(得点LB(0).Text) < 1 Then
        '得点LB(0).Text = 今回得点.ToString("0.00")
        'End If

        'If 今回得点 >= 1 Then
        ''SENDOKに変更
        '更新FLAG(p) = True
        '点数Panel_list(p).BackColor = Color.LightCyan
        'End If

        'Next p

        'Else
        ''偶数の時
        'For p = 2 To 8 Step 2
        '得点LB = Me.Controls.Find("LB_得点0" & p, True)
        '
        'If CDbl(得点LB(0).Text) < 1 Then
        '得点LB(0).Text = 今回得点.ToString("0.00")
        'End If

        'If 今回得点 >= 1 Then
        ''SENDOKに変更
        '更新FLAG(p) = True
        '点数Panel_list(p).BackColor = Color.LightCyan
        'End If


        'Next p

        'End If



        SENDボタンステータス()

        'SendTempの送信
        Send_SendTemp()

    End Sub


    '===減点ボタンが押されたときの処理

    Private Sub PB_減点_Button_Click(sender As Object, e As EventArgs)

        'どのボタンが押されたか特定
        Dim 選手番号 As Integer = CInt(Strings.Right(sender.name.ToString, 2))
        Dim 減点番号 As Integer = CInt(Strings.Mid(sender.name.ToString, 4, 2))


        'ボタンの表示を変更
        Dim 減点ボタン As Control()
        減点ボタン = Me.Controls.Find("PBD" & 減点番号.ToString("00") & "_" & 選手番号.ToString("00"), True)

        Dim 得点LB As Control()
        得点LB = Me.Controls.Find("LB_得点" & (選手番号 + 8).ToString("00"), True)


        'STEP値が、プラスかマイナスかで処理を変える
        If CDbl(Denbun.ANSHEAT_減点STEP値(減点番号)) >= 0 Then
            'STEP値がプラスの時（失格判定など）
            If CDbl(減点ボタン(0).Text) + CDbl(Denbun.ANSHEAT_減点STEP値(減点番号)) > CDbl(Denbun.ANSHEAT_減点MAX値(減点番号)） Then
                'MAX値よりも大きくなるときは、ゼロに戻る
                減点ボタン(0).Text = 0
                減点ボタン(0).ForeColor = Color.Black

                減点結果(選手番号, 減点番号) = 0


            Else
                '通常時は、STEP値を加算した値をセットする
                減点ボタン(0).Text = CDbl(減点ボタン(0).Text) + CDbl(Denbun.ANSHEAT_減点STEP値(減点番号))
                減点ボタン(0).ForeColor = Color.Red

                減点結果(選手番号, 減点番号) = CDbl(減点ボタン(0).Text)

            End If

        Else
            'STEP値がマイナスの場合、通常の減点
            If CDbl(減点ボタン(0).Text) + CDbl(Denbun.ANSHEAT_減点STEP値(減点番号)) < CDbl(Denbun.ANSHEAT_減点MAX値(減点番号)） Then
                'MAX値よりも小さくなるときは、ゼロに戻る
                減点ボタン(0).Text = 0
                減点ボタン(0).ForeColor = Color.Black

                減点結果(選手番号, 減点番号) = 0

            Else
                '通常時は、STEP値を加算した値をセットする
                減点ボタン(0).Text = CDbl(減点ボタン(0).Text) + CDbl(Denbun.ANSHEAT_減点STEP値(減点番号))
                減点ボタン(0).ForeColor = Color.Red

                減点結果(選手番号, 減点番号) = CDbl(減点ボタン(0).Text)

            End If
        End If



        '現在の得点を 得点に保管
        Dim 得点 As Double = 0
        Dim temp As Control()

        For r = 2 To CInt(Denbun.ANSHEAT_減点項目数）
            temp = Me.Controls.Find("PBD" & r.ToString("00") & "_" & 選手番号.ToString("00"), True)
            得点 = 得点 + CDbl(temp(0).Text)
        Next r


        '新減点を計算して表示
        If 減点結果(選手番号, 1) = 1 Then
            'LOSTの時

            'LB_得点09'

            得点LB(0).Text = "LOST"
            得点LB(0).BackColor = Color.LightPink

        Else
            If 得点 = 0 Then
                得点LB(0).BackColor = Color.LemonChiffon
            Else
                '減点がある時はピンク
                得点LB(0).BackColor = Color.LightPink
            End If
            得点LB(0).Text = 得点
        End If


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
            If CDbl(sender.text) > CaliMax Then
                sender.forecolor = Color.Red
            ElseIf CDbl(sender.text) < CaliMin Then
                sender.forecolor = Color.Red
            Else
                sender.forecolor = Color.Black
            End If
        End If


        '点数ボタンの色付け
        点数ボタンの色付け()

        'SENDボタンステータス()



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

        Dim F103_SendDataEventArgs As F103_SendDataEventArgs
        F103_SendDataEventArgs = New F103_SendDataEventArgs(区分番号, ラウンド番号, ジャッジ記号, 種目記号, ヒート番号)

        If Helpステータス = False Then
            F103_SendDataEventArgs.HELP = "START"

            Me.PB_HELP.BackColor = Color.Red
            Me.PB_HELP.ForeColor = Color.White

            Helpステータス = True

        Else
            F103_SendDataEventArgs.HELP = "END"

            Me.PB_HELP.BackColor = Color.LightSalmon
            Me.PB_HELP.ForeColor = Color.Black

            Helpステータス = False

        End If


        'イベントの発生
        RaiseEvent PushHELPButton(Me, F103_SendDataEventArgs)

    End Sub





End Class