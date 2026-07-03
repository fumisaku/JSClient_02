Public Class F112_PDJ減点画面

    Private S_採点結果 As S_採点結果_V2_J


    Private LB_減点_list(10) As Label

    Private LB_背番号_list(8) As Label
    Private LB_得点_list(8) As Label
    Private 点数ボタンList(80) As Button


    Private 区分番号 As String
    Private ラウンド番号 As String
    Private 種目記号 As String
    Private ヒート番号 As Integer
    Private ジャッジ記号 As String

    Private 減点項目数 As Integer

    '各選手、各減点項目の結果
    Private 減点結果(8, 10) As Double

    Private BM番号 As Integer
    Private Sub F112_PDJ減点画面_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        タイマ初期設定()

        Helpステータス = False
        減点確認ステータス = False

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


        減点項目数 = S_採点結果.減点項目数

        '表題データセット

        Me.LB_区分名.Text = S_採点結果.区分名
        Me.LB_種目名.Text = S_採点結果.現種目名
        Me.LB_Heat.Text = "Heat " & S_採点結果.現ヒート番号 & "/" & S_採点結果.ヒート数
        Me.LB_Judge.Text = S_採点結果.ジャッジ記号 & " " & S_採点結果.ジャッジ名


        '減点項目のセット
        '一旦全部非表示
        For r = 1 To 10
            LB_減点_list(r).Text = ""
            LB_減点_list(r).Visible = False
        Next r


        For r = 1 To S_採点結果.減点項目数
            If S_採点結果.減点設定_J(r) Is Nothing Then

                LB_減点_list(r).Text = ""
                LB_減点_list(r).Visible = False

            Else
                LB_減点_list(r).Text = S_採点結果.減点設定_J(r).減点略称
                LB_減点_list(r).Visible = True

            End If
        Next r

        '点数ボタンの初期化
        点数ボタン初期化()


        '背番号のセット
        Dim temp As Control()


        '一旦全部非表示
        For i = 1 To 8
            LB_背番号_list(i).Text = ""
            LB_背番号_list(i).Visible = False
            LB_得点_list(i).Visible = False

            'ボタンを非表示
            For r = 1 To 10
                temp = Me.Controls.Find("PB" & r.ToString("00") & "_" & i.ToString("00"), True)
                CType(temp(0), Button).Visible = False
            Next r

        Next i


        If S_採点結果.SG種別 = "S" Or S_採点結果.SG種別 = "G" Or S_採点結果.SG種別 = "D" Then
            'ソロ競技、グループ競技の時



            Dim ss As Integer = 0
            For s = 1 To S_採点結果.選手数
                If S_採点結果.S_採点結果_選手_J(s).ヒート番号 = ヒート番号 Then

                    ss = ss + 1

                    LB_背番号_list(ss).Text = S_採点結果.S_採点結果_選手_J(s).背番号

                    LB_背番号_list(ss).Visible = True
                    LB_得点_list(ss).Visible = True

                    'ボタンを表示
                    Dim 得点 As Decimal = 0
                    For r = 1 To 10
                        temp = Me.Controls.Find("PB" & r.ToString("00") & "_" & ss.ToString("00"), True)

                        '該当選手分のボタンの内、減点項目が無いものは非表示
                        Dim LB_Temp = Me.Controls.Find("LB_REDU_" & r.ToString("00"), True)

                        If r <= CInt(S_採点結果.減点項目数) Then
                            If LB_Temp(0).Text <> "" Then
                                CType(temp(0), Button).Visible = True
                            Else
                                CType(temp(0), Button).Visible = False
                            End If
                        Else
                            CType(temp(0), Button).Visible = False
                        End If


                        'If r <= CInt(S_採点結果.減点項目数) Then
                        'CType(temp(0), Button).Visible = True
                        'Else
                        ' CType(temp(0), Button).Visible = False
                        ' End If

                        '過去得点を設定
                        If UBound(S_採点結果.S_採点結果_選手_J(s).減点_J) >= r Then

                            If S_採点結果.S_採点結果_選手_J(s).減点_J(r) IsNot Nothing Then
                                CType(temp(0), Button).Text = S_採点結果.S_採点結果_選手_J(s).減点_J(r).減点.ToString("G4")

                                If S_採点結果.S_採点結果_選手_J(s).減点_J(r).減点.ToString("G4") <> "0" Then

                                    '過去得点が0ではない時は赤に色付け
                                    CType(temp(0), Button).ForeColor = Color.Red
                                End If


                            End If
                        End If


                        If r >= 2 And r <= UBound(S_採点結果.S_採点結果_選手_J(s).減点_J) Then  '失格FLAGを除く

                            得点 = 得点 + S_採点結果.S_採点結果_選手_J(s).減点_J(r).減点

                        End If

                    Next r

                    '過去得点を表示
                    If S_採点結果.S_採点結果_選手_J(s).減点_J(1).減点 = 1 Then
                        LB_得点_list(ss).Text = "LOST"
                        LB_得点_list(ss).BackColor = Color.LightPink
                    Else
                        LB_得点_list(ss).Text = 得点.ToString("G4")

                        If 得点 <> CDec(0) Then
                            LB_得点_list(ss).BackColor = Color.LightPink
                        End If
                    End If

                End If


            Next s


        End If

        '減点ジャッジは、いつでもSend可能
        PB_Send.Enabled = True
        Me.PB_Send.BackColor = Color.Green

    End Sub


    ''' コントロールを配列に格納
    ''' 
    Private Sub Control配列作成()

        Dim p
        Dim temp As Control()

        For p = 1 To 8

            '減点項目名ラベル配列の作成
            temp = Me.Controls.Find("LB_REDU_0" & p, True)
            LB_減点_list(p) = CType(temp(0), Label)
            LB_減点_list(9) = CType(Me.Controls.Find("LB_REDU_09", True)(0), Label)
            LB_減点_list(10) = CType(Me.Controls.Find("LB_REDU_10", True)(0), Label)


            '背番号ラベル配列の作成
            temp = Me.Controls.Find("LB_背番号_0" & p, True)
            LB_背番号_list(p) = CType(temp(0), Label)

            '得点ラベル配列の作成
            temp = Me.Controls.Find("LB_得点0" & p, True)
            LB_得点_list(p) = CType(temp(0), Label)

        Next p


    End Sub

    Private Sub 点数ボタン初期化()


        '10 x 8 =80 個のボタン
        Dim temp As Control()


        Dim i As Integer = 1
        For s = 1 To 8  '選手数
            For r = 1 To 10  '減点項目数
                temp = Me.Controls.Find("PB" & r.ToString("00") & "_" & s.ToString("00"), True)
                点数ボタンList(i) = CType(temp(0), Button)

                点数ボタンList(i).Text = "0"
                '点数ボタンが押された時にイベントを発生
                AddHandler 点数ボタンList(i).Click, AddressOf PB_点数_Button_Click

                If LB_減点_list(r).Text = "" Then
                    '減点項目が無い場合
                    点数ボタンList(i).Visible = False
                Else
                    点数ボタンList(i).Visible = True
                End If

                i = i + 1
            Next r
        Next s


    End Sub


    ''' 点数ボタンが押された時の処理
    ''' 
    Private Sub PB_点数_Button_Click(sender As Object, e As EventArgs)

        'どのボタンが押されたか特定
        Dim 選手番号 As Integer = CInt(Strings.Right(sender.name.ToString, 2))
        Dim 減点番号 As Integer = CInt(Strings.Mid(sender.name.ToString, 3, 2))


        'ボタンの表示を変更
        Dim 減点ボタン As Control()
        減点ボタン = Me.Controls.Find("PB" & 減点番号.ToString("00") & "_" & 選手番号.ToString("00"), True)

        Dim 得点LB As Control()
        得点LB = Me.Controls.Find("LB_得点0" & 選手番号, True)


        'STEP値が、プラスかマイナスかで処理を変える
        If S_採点結果.減点設定_J(減点番号).STEP値 >= 0 Then

            'STEP値がプラスの時（失格判定など）
            If CDec(減点ボタン(0).Text) + S_採点結果.減点設定_J(減点番号).STEP値 > S_採点結果.減点設定_J(減点番号).STEP値 Then
                'MAX値よりも大きくなるときは、ゼロに戻る
                減点ボタン(0).Text = 0
                減点ボタン(0).ForeColor = Color.Black

                減点結果(選手番号, 減点番号) = 0


            Else
                '通常時は、STEP値を加算した値をセットする
                減点ボタン(0).Text = (CDec(減点ボタン(0).Text) + S_採点結果.減点設定_J(減点番号).STEP値).ToString("G4")
                減点ボタン(0).ForeColor = Color.Red

                減点結果(選手番号, 減点番号) = CDec(減点ボタン(0).Text)

            End If

        Else
            'STEP値がマイナスの場合、通常の減点
            If CDec(減点ボタン(0).Text) + S_採点結果.減点設定_J(減点番号).STEP値 < S_採点結果.減点設定_J(減点番号).MAX値 Then
                'MAX値よりも小さくなるときは、ゼロに戻る
                減点ボタン(0).Text = 0
                減点ボタン(0).ForeColor = Color.Black

                減点結果(選手番号, 減点番号) = 0

            Else
                '通常時は、STEP値を加算した値をセットする
                減点ボタン(0).Text = (CDec(減点ボタン(0).Text) + S_採点結果.減点設定_J(減点番号).STEP値).ToString("G4")
                減点ボタン(0).ForeColor = Color.Red

                減点結果(選手番号, 減点番号) = CDec(減点ボタン(0).Text)

            End If
        End If



        '現在の得点を 得点に保管
        Dim 得点 As Double = 0
        Dim temp As Control()

        For r = 2 To S_採点結果.減点項目数
            temp = Me.Controls.Find("PB" & r.ToString("00") & "_" & 選手番号.ToString("00"), True)
            得点 = 得点 + CDec(temp(0).Text)
        Next r


        '新減点を計算して表示

        '失格があるかどうかを判定
        Dim LOST判定 = False

        For r = 1 To 減点項目数
            If 減点結果(選手番号, r) = 1 Then
                LOST判定 = True
                r = 減点項目数
            End If
        Next r



        'If 減点結果(選手番号, 1) = 1 Then
        If LOST判定 = True Then

            'LOSTの時

            得点LB(0).Text = "LOST"
            得点LB(0).BackColor = Color.LightPink

        Else
            If 得点 = 0 Then
                得点LB(0).BackColor = Color.LemonChiffon
            Else
                '減点がある時はピンク
                得点LB(0).BackColor = Color.LightPink
            End If
            得点LB(0).Text = 得点.ToString("G4")
        End If


        'サーバーにデータSEND
        Send_SendTemp()


    End Sub


    '********  Delegate メソッド **********************
    Delegate Sub DisposeMe()

    ''' 自分をDisposeにする
    '''  
    Sub DoDisposeMe()
        Me.Dispose()
    End Sub


    '****** イベントの定義
    Public Event PushSendButton(ByVal sender As Object, ByVal e As EventArgs)
    Public Event PushCloseButton(ByVal sender As Object, ByVal e As EventArgs)
    Public Event PushTimerButton(ByVal sender As Object, ByVal e As EventArgs)
    Public Event Push減点確認Button(ByVal sender As Object, ByVal e As EventArgs)
    Public Event PushHELPButton(ByVal sender As Object, ByVal e As EventArgs)
    Public Event PushBMButton(ByVal sender As Object, ByVal e As EventArgs)

    Public Event SendTemp(ByVal sender As Object, ByVal e As EventArgs)

    Private Sub PB_Send_Click(sender As Object, e As EventArgs) Handles PB_Send.Click
        'Sendボタンが押された時の対応



        'Sendボタンが押された時の対応
        JSONセット("SEND")

        PB_Send.Enabled = False

        'ヒート毎のSEND_FLAGをONにする必要がある



        '先にタイマーを止めて
        Stopタイマー()


        '減点確認ボタンの イベントは、F102をそのまま使う

        Dim F102_SendDataEventArgs As F102_SendDataEventArgs
        F102_SendDataEventArgs = New F102_SendDataEventArgs(区分番号, ラウンド番号, ジャッジ記号, 種目記号, ヒート番号)


        F102_SendDataEventArgs.タイマカテゴリ = "N"
        F102_SendDataEventArgs.カウントダウン時間 = ""

        'RaiseEvent PushTimerButton(Me, F102_SendDataEventArgs)

        '減点確認ステータスを止めて
        減点確認ステータス = False
        F102_SendDataEventArgs.減点確認中 = "END"
        F102_SendDataEventArgs.SENDボタン_FLAG = True
        RaiseEvent Push減点確認Button(Me, F102_SendDataEventArgs)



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

    Private Sub JSONセット(SNDTYPE As String)

        'JSONに値をセット
        'SNDTYPEが"SEND"の時は、SEND_FLAGをONにする

        '＊＊＊＊＊　得点でJSON　更新

        For p = 1 To 8
            If LB_背番号_list(p).Visible = True Then

                '選手番号の特定
                Dim 選手番号 As Integer = 0
                For s = 1 To S_採点結果.選手数
                    If S_採点結果.S_採点結果_選手_J(s).背番号 = LB_背番号_list(p).Text Then
                        選手番号 = s
                        s = S_採点結果.選手数
                    End If
                Next s

                Dim 減点ボタン As Control()
                For r = 1 To S_採点結果.減点項目数
                    減点ボタン = Me.Controls.Find("PB" & r.ToString("00") & "_" & p.ToString("00"), True)
                    S_採点結果.S_採点結果_選手_J(選手番号).減点_J(r).減点 = CDec(減点ボタン(0).Text)

                Next r

                If SNDTYPE = "SEND" Then
                    S_採点結果.S_採点結果_選手_J(選手番号).SEND_FLAG = "1"
                End If


            End If
        Next p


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


    '****BookMarkボタンが押された時の制御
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

    '=======================================
    '======タイマー処理=====================
    '=======================================

    Private TimerStartTime As Date    'タイマーの開始時刻
    Private TimerStatus As String      'タイマーのステータス P D J N
    Private CoundDownTime As TimeSpan  'カウントダウンの時間数


    Private Sub タイマ初期設定()
        TimerStatus = "N"

        Me.LB_タイマー.Text = "  00:00"
        Me.LB_タイマー.BackColor = SystemColors.Control


        For i = 2 To S_採点結果.タイマー設定数

            If S_採点結果.タイマー設定(i) IsNot Nothing Then
                Me.CB_カウントDown.Items.Add(S_採点結果.タイマー設定(i).タイマー時間)
            End If
        Next i

        Me.CB_カウントDown.Text = S_採点結果.タイマー設定(1).タイマー時間


        'Me.CB_カウントDown.Items.Add("00:15")

        'Me.CB_カウントDown.Items.Add("01:00")
        'Me.CB_カウントDown.Items.Add("01:20")
        'Me.CB_カウントDown.Items.Add("01:45")

        'Me.CB_カウントDown.Text = ("01:00")

        Me.RB_Up.Checked = True


        Timer1.Interval = 1000
        Timer1.Enabled = True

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

        Timer1.Enabled = True

        TimerStartTime = System.DateTime.Now

        AddHandler Me.Closing,
      Sub()
          ' 画面が閉じられるときに、タイマを停止して破棄
          Timer1.Enabled = False
      End Sub

        ' タイマ開始ボタンをONに（＝タイマがスタートする）
        Me.Invoke(TimerDelegate, New Object() {"P 00:00", Color.Aqua})


        TimerStatus = "P"

    End Sub

    'タイマーの開始　カウントDown
    Private Sub StartカウントDOWN(カウントダウン時間 As String)

        Timer1.Enabled = True

        TimerStartTime = System.DateTime.Now

        Dim min As Integer = Strings.Split(カウントダウン時間, ":")(0)
        Dim sec As Integer = Strings.Split(カウントダウン時間, ":")(1)

        CoundDownTime = New TimeSpan(0, min, sec + 1)


        AddHandler Me.Closing,
      Sub()
          ' 画面が閉じられるときに、タイマを停止して破棄
          Timer1.Enabled = False
      End Sub

        ' タイマ開始ボタンをONに（＝タイマがスタートする）
        Me.Invoke(TimerDelegate, New Object() {"D " & カウントダウン時間, Color.Aqua})


        TimerStatus = "D"

    End Sub

    'ジャッジタイマーのスタート
    Private Sub StartJudgTime()

        Timer1.Enabled = True

        TimerStartTime = System.DateTime.Now

        Me.Invoke(TimerDelegate, New Object() {"J 00:00", Color.PeachPuff})

        TimerStatus = "J"

    End Sub

    'タイマーのストップ
    Private Sub Stopタイマー()

        Me.Invoke(TimerDelegate, New Object() {"  00:00", SystemColors.Control})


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


    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick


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

    Private Sub LB_タイマー_Click(sender As Object, e As EventArgs) Handles LB_タイマー.Click

        Dim F102_SendDataEventArgs As F102_SendDataEventArgs
        F102_SendDataEventArgs = New F102_SendDataEventArgs(区分番号, ラウンド番号, ジャッジ記号, 種目記号, ヒート番号)



        If TimerStatus = "N" Then

            If Me.RB_Up.Checked = True Then
                'カウントUPの時
                StartカウントUP()

                F102_SendDataEventArgs.タイマカテゴリ = "P"
                F102_SendDataEventArgs.カウントダウン時間 = ""

            Else
                'カウントダウンの時
                StartカウントDOWN(Me.CB_カウントDown.Text)

                F102_SendDataEventArgs.タイマカテゴリ = "D"
                F102_SendDataEventArgs.カウントダウン時間 = Me.CB_カウントDown.Text


            End If


        ElseIf TimerStatus = "P" Or TimerStatus = "D" Then
            'ジャッジタイムのスタート

            StartJudgTime()

            F102_SendDataEventArgs.タイマカテゴリ = "J"
            F102_SendDataEventArgs.カウントダウン時間 = ""

        ElseIf TimerStatus = "J" Then
            'タイマーのストップ

            Stopタイマー()
            F102_SendDataEventArgs.タイマカテゴリ = "N"
            F102_SendDataEventArgs.カウントダウン時間 = ""

        End If

        'イベントの発生
        RaiseEvent PushTimerButton(Me, F102_SendDataEventArgs)


    End Sub

    Private 減点確認ステータス As Boolean

    Private Sub PB_減点確認_Click(sender As Object, e As EventArgs) Handles PB_減点確認.Click

        Dim F102_SendDataEventArgs As F102_SendDataEventArgs
        F102_SendDataEventArgs = New F102_SendDataEventArgs(区分番号, ラウンド番号, ジャッジ記号, 種目記号, ヒート番号)

        If 減点確認ステータス = False Then
            F102_SendDataEventArgs.減点確認中 = "START"

            Me.PB_減点確認.Text = "減点確認中"
            Me.PB_減点確認.BackColor = Color.Magenta
            Me.PB_減点確認.ForeColor = Color.White

            減点確認ステータス = True
        Else
            F102_SendDataEventArgs.減点確認中 = "END"

            Me.PB_減点確認.Text = "減点確認"
            Me.PB_減点確認.BackColor = Color.Khaki
            Me.PB_減点確認.ForeColor = Color.Black

            減点確認ステータス = False
        End If




        'イベントの発生
        F102_SendDataEventArgs.SENDボタン_FLAG = False
        RaiseEvent Push減点確認Button(Me, F102_SendDataEventArgs)


    End Sub






    '========タイマー処理ここまで ==================

    Dim Helpステータス As Boolean

    Private Sub PB_HELP_Click(sender As Object, e As EventArgs) Handles PB_HELP.Click

        Dim F102_SendDataEventArgs As F102_SendDataEventArgs
        F102_SendDataEventArgs = New F102_SendDataEventArgs(区分番号, ラウンド番号, ジャッジ記号, 種目記号, ヒート番号)

        If Helpステータス = False Then
            F102_SendDataEventArgs.HELP = "START"

            Me.PB_HELP.BackColor = Color.Red
            Me.PB_HELP.ForeColor = Color.White

            Helpステータス = True

        Else
            F102_SendDataEventArgs.HELP = "END"

            Me.PB_HELP.BackColor = Color.LightSalmon
            Me.PB_HELP.ForeColor = Color.Black

            Helpステータス = False

        End If


        'イベントの発生
        RaiseEvent PushHELPButton(Me, F102_SendDataEventArgs)

    End Sub


    'ブックマーク有りの場合、減点確認ボタンの外枠を赤くする

    Public Sub ブックマーク有色変更()

        Me.LB_減点確認.BackColor = Color.Red

    End Sub


End Class