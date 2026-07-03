Public Class F113_PDJ技術画面
    Private S_採点結果 As S_採点結果_V2_J



    Private 区分番号 As String
    Private ラウンド番号 As String
    Private 種目記号 As String
    Private ヒート番号 As Integer
    Private ジャッジ記号 As String


    Private 点数Panel_list(3) As Panel

    Private TB_課題_list(3) As TextBox
    Private LB_Total_list(3) As Label

    Private LB_減点_list(18) As Label
    Private PB_減点_list(18) As Button

    Private LB_BV_List(3) As Label
    Private PB_BV_List(3) As Button

    Private PB_UP_List(3) As Button
    Private PB_DW_List(3) As Button

    Private BM番号 As Integer

    Private Sub F113_PDJ技術画面_Load(sender As Object, e As EventArgs) Handles MyBase.Load


        タイマ初期設定()

        Helpステータス = False

        Me.WindowState = FormWindowState.Maximized

        BM番号 = 0
    End Sub



    Public Sub 初期化(S_採点結果_ As S_採点結果_V2_J)

        S_採点結果 = S_採点結果_



        Control配列作成()


        区分番号 = S_採点結果.区分番号
        ラウンド番号 = S_採点結果.ラウンド番号
        種目記号 = S_採点結果.現種目記号
        ヒート番号 = S_採点結果.現ヒート番号
        ジャッジ記号 = S_採点結果.ジャッジ記号


        '選手番号を検索
        Dim 選手番号 As Integer = 0

        If S_採点結果.SG種別 = "S" Then
            For s = 1 To S_採点結果.選手数
                If S_採点結果.S_採点結果_選手_J(s).ヒート番号 = S_採点結果.現ヒート番号 Then

                    Me.LB_背番号.Text = S_採点結果.S_採点結果_選手_J(s).背番号

                    選手番号 = s

                End If
            Next s
        End If




        '表題データセット
        Try

            Me.LB_区分名.Text = S_採点結果.区分名
            Me.LB_種目名.Text = S_採点結果.現種目名
            Me.LB_Heat.Text = "Heat " & S_採点結果.現ヒート番号 & "/" & S_採点結果.ヒート数
            Me.LB_Judge.Text = S_採点結果.ジャッジ記号 & " " & S_採点結果.ジャッジ名



            '一旦すべてのパネルを隠す
            For pa = 1 To 3
                点数Panel_list(pa).Visible = False
            Next pa




            If S_採点結果.SG種別 = "S" Then

                Dim i = 0
                For k = 1 To 3

                    If k <= S_採点結果.課題数 Then

                        点数Panel_list(k).Visible = True


                        '課題フィガー名をセット
                        TB_課題_list(k).Text = S_採点結果.課題設定_J(k).フィガー名

                        'BV 
                        LB_BV_List(k).Text = S_採点結果.TES設定_J(k).Base点.ToString("G4")
                        LB_BV_List(k).BackColor = Color.White


                        'Total ポイントにもBVをにセット
                        LB_Total_list(k).Text = S_採点結果.TES設定_J(k).Base点.ToString("G4")
                        LB_Total_list(k).BackColor = Color.White


                        '減点項目名をセット
                        For r = 1 To 6
                            i = i + 1
                            If S_採点結果.TES減点数 >= r Then

                                PB_減点_list(i).Text = S_採点結果.TES減点_J(r).TES減点略称
                                PB_減点_list(i).BackColor = SystemColors.Control

                                '減点点数は一旦ゼロ点をセット
                                LB_減点_list(i).Text = "0"
                                LB_減点_list(i).ForeColor = Color.Black

                            End If
                        Next r
                    End If

                Next k




                '過去得点をセット
                i = 0
                For k = 1 To 3
                    If k <= S_採点結果.課題数 Then
                        If S_採点結果.S_採点結果_選手_J(選手番号) IsNot Nothing Then
                            If S_採点結果.S_採点結果_選手_J(選手番号).TES_J(k) IsNot Nothing Then

                                'Baseのセット
                                LB_BV_List(k).Text = S_採点結果.S_採点結果_選手_J(選手番号).TES_J(k).Base.ToString("G4")

                                Dim Total得点 As Decimal = S_採点結果.S_採点結果_選手_J(選手番号).TES_J(k).Base

                                For r = 1 To 6
                                    i = i + 1

                                    If r <= S_採点結果.TES減点数 Then

                                        '減点点数は一旦ゼロ点をセット
                                        LB_減点_list(i).Text = S_採点結果.S_採点結果_選手_J(選手番号).TES_J(k).TES減点_J(r).TES減点.ToString("G4")

                                        If LB_減点_list(i).Text <> "0" Then
                                            LB_減点_list(i).ForeColor = Color.Red

                                            PB_減点_list(i).BackColor = Color.Pink

                                            Total得点 = Total得点 + S_採点結果.S_採点結果_選手_J(選手番号).TES_J(k).TES減点_J(r).TES減点

                                        End If
                                    End If
                                Next r

                                'Total得点のセット
                                LB_Total_list(k).Text = Total得点.ToString("G4")

                            End If
                        End If
                    End If

                    'BVの値に応じで、UP DW ボタンの色を変更
                    If LB_BV_List(k).Text = "5.5" Then
                        PB_UP_List(k).BackColor = Color.Yellow
                    ElseIf LB_BV_List(k).Text = "4.5" Then
                        PB_DW_List(k).BackColor = Color.Yellow
                    Else
                        PB_UP_List(k).BackColor = Color.White
                    End If

                Next k
            End If





        Catch ex As Exception
            MsgBox(ex.ToString)
        End Try


        'Application.DoEvents()
        'Me.TopMost = True
        Me.Enabled = True
        Me.Activate()


        '技術判定員は、いつでもSend可能
        PB_Send.Enabled = True
        Me.PB_Send.BackColor = Color.Green

    End Sub



    ''' コントロールを配列に格納
    ''' 
    Private Sub Control配列作成()

        Dim p
        Dim temp As Control()

        Dim i = 0


        For p = 1 To 3
            'パネルリスト配列の作成
            temp = Me.Controls.Find("PA_K" & p, True)
            点数Panel_list(p) = CType(temp(0), Panel)

            '課題フィガーラベル配列
            temp = Me.Controls.Find("TB_K" & p, True)
            TB_課題_list(p) = CType(temp(0), TextBox)


            'Total得点ラベル配列
            temp = Me.Controls.Find("LB_Total_K" & p, True)
            LB_Total_list(p) = CType(temp(0), Label)


            'BV得点ラベル配列
            temp = Me.Controls.Find("LB_BV_K" & p, True)
            LB_BV_List(p) = CType(temp(0), Label)

            'BV N/Aボタン配列
            temp = Me.Controls.Find("PB_BV_K" & p, True)
            PB_BV_List(p) = CType(temp(0), Button)
            AddHandler PB_BV_List(p).Click, AddressOf PB_減点_Button_Click


            'UP ボタン配列
            temp = Me.Controls.Find("PB_UP_K" & p, True)
            PB_UP_List(p) = CType(temp(0), Button)
            AddHandler PB_UP_List(p).Click, AddressOf PB_UP_Button_Click

            'Down ボタン配列
            temp = Me.Controls.Find("PB_DW_K" & p, True)
            PB_DW_List(p) = CType(temp(0), Button)
            AddHandler PB_DW_List(p).Click, AddressOf PB_DW_Button_Click



            For r = 1 To 6

                i = i + 1
                '減点得点ラベル配列
                temp = Me.Controls.Find("LB_R" & r & "_K" & p, True)
                LB_減点_list(i) = CType(temp(0), Label)


                '減点得点ボタン配列
                temp = Me.Controls.Find("PB_R" & r & "_K" & p, True)
                PB_減点_list(i) = CType(temp(0), Button)

                '点数ボタンが押された時にイベントを発生
                AddHandler PB_減点_list(i).Click, AddressOf PB_減点_Button_Click


                '減点項目が6項目以下の場合は非表示
                If r > S_採点結果.TES減点数 Then
                    LB_減点_list(i).Visible = False
                    PB_減点_list(i).Visible = False
                End If
            Next r

        Next p





    End Sub




    ' *****  イベント **************************
    '


    ''' 点数ボタンが押された時の処理
    ''' 
    Private Sub PB_減点_Button_Click(sender As Object, e As EventArgs)

        'PB_R1_K1

        '課題番号と減点番号を確認
        Dim 課題番号 As Integer = CInt(Strings.Right(sender.name.ToString, 1))
        Dim 減点番号 As String = CStr(Strings.Mid(sender.name.ToString, 5, 1))


        If 減点番号 = "V" Then
            'BVボタンが押された            '

            'ボタンの表示を変更
            Dim BVボタン As Control()
            BVボタン = Me.Controls.Find("PB_BV_K" & 課題番号.ToString("0"), True)

            Dim BVLB As Control()
            BVLB = Me.Controls.Find("LB_BV_K" & 課題番号.ToString("0"), True)

            If BVLB(0).Text = "0" Then
                '元々ゼロだったら　Baseを入れる

                BVボタン(0).BackColor = SystemColors.Control

                BVLB(0).Text = S_採点結果.TES設定_J(課題番号).Base点
                BVLB(0).BackColor = Color.White

            Else


                BVボタン(0).BackColor = Color.Red

                BVLB(0).Text = 0
                BVLB(0).BackColor = Color.Red

            End If


        Else
            '減点ボタンが押された



            'ボタンの表示を変更
            Dim 減点ボタン As Control()
            減点ボタン = Me.Controls.Find("PB_R" & 減点番号 & "_K" & 課題番号.ToString("0"), True)

            Dim 得点LB As Control()
            得点LB = Me.Controls.Find("LB_R" & 減点番号 & "_K" & 課題番号.ToString("0"), True)


            'STEP値が、プラスかマイナスかで処理を変える
            If S_採点結果.TES減点_J(CInt(減点番号)).STEP値 >= 0 Then

                If CDec(得点LB(0).Text) + S_採点結果.TES減点_J(CInt(減点番号)).STEP値 > S_採点結果.TES減点_J(CInt(減点番号)).STEP値 Then
                    'MAX値よりも大きくなるときは、ゼロに戻る
                    得点LB(0).Text = 0
                    得点LB(0).ForeColor = Color.Black

                    減点ボタン(0).BackColor = Color.Red


                Else
                    '通常時は、STEP値を加算した値をセットする
                    得点LB(0).Text = (CDec(得点LB(0).Text) + S_採点結果.TES減点_J(CInt(減点番号)).STEP値).ToString("G4")
                    得点LB(0).ForeColor = Color.Red

                    減点ボタン(0).BackColor = Color.Red


                End If

            Else
                'STEP値がマイナスの場合、通常の減点
                If CDec(得点LB(0).Text) + S_採点結果.TES減点_J(CInt(減点番号)).STEP値 < S_採点結果.TES減点_J(CInt(減点番号)).MAX値 Then
                    'MAX値よりも小さくなるときは、ゼロに戻る
                    得点LB(0).Text = 0
                    得点LB(0).ForeColor = Color.Black

                    減点ボタン(0).BackColor = SystemColors.Control


                Else
                    '通常時は、STEP値を加算した値をセットする
                    得点LB(0).Text = (CDec(得点LB(0).Text) + S_採点結果.TES減点_J(CInt(減点番号)).STEP値).ToString("G4")
                    得点LB(0).ForeColor = Color.Red

                    減点ボタン(0).BackColor = Color.Red

                End If
            End If

        End If


        '現在の得点を 得点に保管
        Dim 得点 As Decimal = 0
        Dim temp As Control()

        For r = 1 To S_採点結果.TES減点数
            temp = Me.Controls.Find("LB_R" & r.ToString("0") & "_K" & 課題番号.ToString("0"), True)
            得点 = 得点 + CDec(temp(0).Text)
        Next r

        得点 = 得点 + CDec(LB_BV_List(課題番号).Text)


        '新減点を計算して表示
        If 得点 < 0 Then
            LB_Total_list(課題番号).Text = "0"

        Else
            LB_Total_list(課題番号).Text = 得点.ToString("G4")

        End If



        'サーバーにデータSEND
        Send_SendTemp()


    End Sub


    '****** Up ボタンが押されたとき

    Private Sub PB_UP_Button_Click(sender As Object, e As EventArgs)


        '課題番号を確認
        Dim 課題番号 As Integer = CInt(Strings.Right(sender.name.ToString, 1))


        '現在の得点を 得点に保管
        Dim 得点 As Decimal = 0
        Dim temp As Control()

        For r = 1 To S_採点結果.TES減点数
            temp = Me.Controls.Find("LB_R" & r.ToString("0") & "_K" & 課題番号.ToString("0"), True)
            得点 = 得点 + CDec(temp(0).Text)
        Next r


        If LB_BV_List(課題番号).Text = "5.5" Then
            '5.5でボタンを押されたら、5.0に戻す

            得点 = 得点 + 5.0

            LB_BV_List(課題番号).Text = "5.0"

        Else
            'それ以外は5.5にする。

            得点 = 得点 + 5.5

            LB_BV_List(課題番号).Text = "5.5"

        End If


        If LB_BV_List(課題番号).Text = "5.5" Then
            sender.BackColor = Color.Yellow
            PB_DW_List(課題番号).BackColor = Color.White
        Else
            sender.BackColor = Color.White
            PB_DW_List(課題番号).BackColor = Color.White
        End If



        '新減点を計算して表示
        If 得点 < 0 Then
            LB_Total_list(課題番号).Text = "0"

        Else
            LB_Total_list(課題番号).Text = 得点.ToString("G4")

        End If

        Send_SendTemp()

    End Sub

    '****** Down ボタンが押されたとき

    Private Sub PB_DW_Button_Click(sender As Object, e As EventArgs)


        '課題番号を確認
        Dim 課題番号 As Integer = CInt(Strings.Right(sender.name.ToString, 1))


        '現在の得点を 得点に保管
        Dim 得点 As Decimal = 0
        Dim temp As Control()

        For r = 1 To S_採点結果.TES減点数
            temp = Me.Controls.Find("LB_R" & r.ToString("0") & "_K" & 課題番号.ToString("0"), True)
            得点 = 得点 + CDec(temp(0).Text)
        Next r


        If LB_BV_List(課題番号).Text = "4.5" Then
            '4.5でボタンを押されたら、5.0に戻す
            得点 = 得点 + 5.0
            LB_BV_List(課題番号).Text = "5.0"

        Else
            'それ以外は4.5にする。
            得点 = 得点 + 4.5
            LB_BV_List(課題番号).Text = "4.5"

        End If


        If LB_BV_List(課題番号).Text = "4.5" Then
            sender.BackColor = Color.Yellow
            PB_UP_List(課題番号).BackColor = Color.White
        Else
            sender.BackColor = Color.White
            PB_UP_List(課題番号).BackColor = Color.White
        End If




        '新減点を計算して表示
        If 得点 < 0 Then
            LB_Total_list(課題番号).Text = "0"

        Else
            LB_Total_list(課題番号).Text = 得点.ToString("G4")

        End If

        Send_SendTemp()

    End Sub





    Private Sub JSONセット(SNDTYPE As String)
        'JSONに値をセット
        'SNDTYPEが"SEND"の時は、SEND_FLAGをONにする

        '＊＊＊＊＊　得点でJSON　更新

        '選手番号の特定
        Dim 選手番号 As Integer = 0
        For s = 1 To S_採点結果.選手数
            If S_採点結果.S_採点結果_選手_J(s).背番号 = Me.LB_背番号.Text Then
                選手番号 = s
                s = S_採点結果.選手数
            End If
        Next s


        For k = 1 To 3
            If 点数Panel_list(k).Visible = True Then

                'BVの登録
                S_採点結果.S_採点結果_選手_J(選手番号).TES_J(k).Base = LB_BV_List(k).Text

                '減点の登録
                For r = 1 To S_採点結果.TES減点数
                    Dim temp As Control()
                    temp = Me.Controls.Find("LB_R" & r.ToString("0") & "_K" & k.ToString("0"), True)
                    S_採点結果.S_採点結果_選手_J(選手番号).TES_J(k).TES減点_J(r).TES減点 = CDec(temp(0).Text)
                Next r
            End If
        Next k


        If SNDTYPE = "SEND" Then
            S_採点結果.S_採点結果_選手_J(選手番号).SEND_FLAG = "1"
        End If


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