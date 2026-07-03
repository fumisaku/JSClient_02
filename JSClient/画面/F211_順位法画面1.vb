Public Class F211_順位法画面1

    Private S_採点結果_J As S_採点結果_J


    Dim 結果パネル位置(,)
    Dim Original位置(,)

    Dim 選手ボタン() As Button


    Const Btn_Size_横 = 100
    Const Btn_Size_縦 = 70

    Const Btn_横空白 = 30

    Const 結果Pnl_Top = 170

    Dim 選手数 As Integer = 0

    Private Panel1 As Panel



    Private Sub F201_チェック法画面_Load(sender As Object, e As EventArgs) Handles MyBase.Load


        タイマ初期設定()

        Helpステータス = False

        Me.WindowState = FormWindowState.Maximized

        SENDボタンステータス()


    End Sub


    Public Sub 初期化(S_採点結果_J_ As S_採点結果_J)

        S_採点結果_J = S_採点結果_J_

        Me.LB_区分名.Text = S_採点結果_J.区分名 & " " & S_採点結果_J.ラウンド名
        Me.LB_種目名.Text = S_採点結果_J.種目名
        Me.LB_Judge.Text = S_採点結果_J.ジャッジ記号 & " " & S_採点結果_J.ジャッジ名

        Me.LB_出場組数.Text = S_採点結果_J.Get_選手数 & "組"
        Me.LB_ヒート数.Text = S_採点結果_J.Get_ヒート数 & "H"

        Me.LB_種目01.Text = S_採点結果_J.種目記号リスト_1
        Me.LB_種目02.Text = S_採点結果_J.種目記号リスト_2
        Me.LB_種目03.Text = S_採点結果_J.種目記号リスト_3
        Me.LB_種目04.Text = S_採点結果_J.種目記号リスト_4
        Me.LB_種目05.Text = S_採点結果_J.種目記号リスト_5

        '色付け
        If S_採点結果_J.種目記号 = Me.LB_種目01.Text Then
            Me.LB_種目01.BackColor = Color.Cyan
        End If
        If S_採点結果_J.種目記号 = Me.LB_種目02.Text Then
            Me.LB_種目02.BackColor = Color.Cyan
        End If
        If S_採点結果_J.種目記号 = Me.LB_種目03.Text Then
            Me.LB_種目03.BackColor = Color.Cyan
        End If
        If S_採点結果_J.種目記号 = Me.LB_種目04.Text Then
            Me.LB_種目04.BackColor = Color.Cyan
        End If
        If S_採点結果_J.種目記号 = Me.LB_種目05.Text Then
            Me.LB_種目05.BackColor = Color.Cyan
        End If


        Me.LB_UP予定数.Text = S_採点結果_J.UP予定数 & "組"
        Me.LB_H毎UP数.Text = (S_採点結果_J.UP予定数 / S_採点結果_J.Get_ヒート数).ToString("0.0") & "組"


        選手数 = S_採点結果_J.Get_選手数

        初期設定()



        初期チェック(S_採点結果_J)


    End Sub


    Private Sub 初期設定()


        ReDim 結果パネル位置(選手数, 2)
        ReDim Original位置(選手数, 2)
        ReDim 選手ボタン(選手数)


        'パネル作成

        Panel1 = New Panel
        Panel1.Name = "Panel1"
        Panel1.Width = 900
        Panel1.Height = 250
        Panel1.BackColor = SystemColors.Info
        Panel1.Location = New Point(50, 210)
        Panel1.AutoScroll = True
        Panel1.AutoScrollMinSize = New Size(900, 250)
        Panel1.AutoSize = True
        Panel1.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right

        Me.Controls.Add(Panel1)

        Panel1.Visible = True



        '選手ボタン作成

        Dim Btn As Button

        '        Dim 背番号() As String
        '       ReDim 背番号(選手数)


        Dim LBL = New Label
        LBL.AutoSize = False
        LBL.Width = 30
        LBL.Height = Btn_Size_縦
        LBL.Text = "順位"
        LBL.Font = New Font("MS UI Gothic", 16.2, FontStyle.Bold)
        LBL.TextAlign = ContentAlignment.MiddleCenter
        LBL.Top = 結果Pnl_Top
        LBL.Left = 10
        LBL.Visible = True
        Me.Panel1.Controls.Add(LBL)


        For s = 1 To 選手数

            '選手背番号ボタン
            Btn = New Button
            'FlowLayoutPanel1.Controls.Add(Btn)
            AddHandler Btn.MouseDown, AddressOf btn_MouseDown   '動的にイベントを関連付ける 
            AddHandler Btn.MouseUp, AddressOf Btn_MouseUp   '動的にイベントを関連付ける 
            AddHandler Btn.MouseMove, AddressOf Btn_MouseMove '動的にイベントを関連付ける 

            Btn.Name = "BTN_" & s
            Btn.Width = Btn_Size_横
            Btn.Height = Btn_Size_縦
            Btn.Text = S_採点結果_J.S_採点結果_選手_J(s).背番号
            Btn.Font = New Font("MS UI Gothic", 16.2, FontStyle.Bold)
            Btn.BackColor = Color.LimeGreen
            Btn.BringToFront()

            Btn.Left = 50 + (Btn_Size_横 + Btn_横空白) * (s - 1)
            Btn.Top = 80

            Me.Panel1.Controls.Add(Btn)

            選手ボタン(s) = Btn

        Next s


        '選手Original パネル作成


        For s = 1 To 選手数

            'ボタン
            Btn = New Button

            Btn.Name = "BTN_O_" & s
            Btn.Width = Btn_Size_横
            Btn.Height = Btn_Size_縦
            'Btn.Text = CStr(s)
            Btn.Font = New Font("MS UI Gothic", 16.2, FontStyle.Bold)
            Btn.BackColor = Color.LightYellow
            Btn.BringToFront()

            Btn.Left = 50 + (Btn_Size_横 + Btn_横空白) * (s - 1)
            Btn.Top = 80

            Me.Panel1.Controls.Add(Btn)

            Original位置(s, 1) = Btn.Left
            Original位置(s, 2) = Btn.Top
            AddHandler Btn.MouseDown, AddressOf pnl_MouseDown   '動的にイベントを関連付ける 


        Next s


        '結果 パネル作成


        For s = 1 To 選手数

            'ボタン
            Btn = New Button

            Btn.Name = "BTN_R_" & s
            Btn.Width = Btn_Size_横
            Btn.Height = Btn_Size_縦
            Btn.Text = CStr(s)
            Btn.Font = New Font("MS UI Gothic", 16.2, FontStyle.Bold)
            Btn.BackColor = Color.LightYellow
            Btn.BringToFront()

            Btn.Left = 50 + (Btn_Size_横 + Btn_横空白) * (s - 1)
            Btn.Top = 結果Pnl_Top

            Me.Panel1.Controls.Add(Btn)

            結果パネル位置(s, 1) = Btn.Left
            結果パネル位置(s, 2) = Btn.Top

            AddHandler Btn.MouseDown, AddressOf pnl_MouseDown   '動的にイベントを関連付ける 


            LBL = New Label
            LBL.AutoSize = False
            LBL.Width = Btn_Size_横
            LBL.Height = 30
            LBL.Text = s
            LBL.Font = New Font("MS UI Gothic", 16.2, FontStyle.Bold)
            LBL.Top = 結果Pnl_Top + Btn_Size_縦 + 10
            LBL.TextAlign = ContentAlignment.MiddleCenter
            LBL.Left = 50 + (Btn_Size_横 + Btn_横空白) * (s - 1)
            Me.Panel1.Controls.Add(LBL)
        Next s




    End Sub




    Private Sub 初期チェック(S_採点結果_J_ As S_採点結果_J)
        'サーバーからもらったデータで、チェックを付ける

        For s = 1 To S_採点結果_J.Get_選手数

            If S_採点結果_J.S_採点結果_選手_J(s).点数 <> 0 Then
                '順位が付いているときは、背番号ボタンを順位に移す

                選手ボタン(s).Left = 50 + (Btn_Size_横 + Btn_横空白) * (S_採点結果_J.S_採点結果_選手_J(s).点数 - 1)
                選手ボタン(s).Top = 結果Pnl_Top

            Else
                '0点の時　順位が付いていない場合

            End If

        Next s

        SENDボタンステータス()

    End Sub


    '====ドラッグ＆ドロップコントロール=======

    Dim IsDragging As Boolean 'ドラッグ中の場合True
    Dim DiffPoint As Point 'ドラッグ開始地点とドラッグ開始時のボタンの位置とのずれ

    Dim 初期位置X, 初期位置Y

    'ボタンクリックで移動するためのパラメータ
    Dim 選択状態 As Button = Nothing

    Private Sub btn_MouseDown(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) 'Handles Button1.MouseDown

        初期位置X = sender.Location.X
        初期位置Y = sender.Location.Y

        sender.BringToFront()



        If e.Button = MouseButtons.Left Then
            IsDragging = True
            DiffPoint = New Point(e.X, e.Y)

            選択状態 = sender
        End If

    End Sub

    Private Sub pnl_MouseDown(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) '
        'パネル側が選択された時

        If e.Button = MouseButtons.Left Then

            If 選択状態 IsNot Nothing Then
                'パネルがからっぽか、確認


                'パネルが空の時には、背番号を移す。
                選択状態.Location = New Point(sender.Location.X, sender.Location.Y)

            End If

            選択状態 = Nothing
        End If

        Dim 結果背番号リスト() As String = Nothing

        結果確認(結果背番号リスト)

        結果のセット(結果背番号リスト)

        Send_SendTemp()

        SENDボタンステータス()

    End Sub


    Private Sub Btn_MouseUp(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) 'Handles Button1.MouseUp

        If e.Button = MouseButtons.Left Then

            IsDragging = False

            'どの結果Panelの上にあるか？
            Dim パネル番号 As Integer = 0

            For p = 1 To 選手数
                If sender.Location.X >= 結果パネル位置(p - 1, 1) And sender.Location.X <= 結果パネル位置(p, 1) + Btn_Size_横 And
                   sender.Location.Y >= 結果パネル位置(p, 2) Then 'And sender.Location.Y <= 結果パネル位置(p, 2) + Btn_Size_縦 Then

                    パネル番号 = p

                    '背番号が移動してきたか？
                    If sender.Location.X = 結果パネル位置(p, 1) And
                       sender.Location.Y = 結果パネル位置(p, 2) Then
                        '移動していない


                    Else
                        '移動してきた
                        sender.Location = New Point(結果パネル位置(p, 1), 結果パネル位置(p, 2))
                        選択状態 = Nothing

                    End If

                    並べ替え(パネル番号, sender.text)

                    p = 選手数
                End If
            Next p

            'どのオリジナルパネルの上にあるか？
            For p = 1 To 選手数
                If sender.Location.X >= Original位置(p - 1, 1) And sender.Location.X <= Original位置(p, 1) + Btn_Size_横 And
                                                               sender.Location.Y <= Original位置(p, 2) + Btn_Size_縦 Then
                    'sender.Location.Y >= Original位置(p, 2) And sender.Location.Y <= Original位置(p, 2) + Btn_Size_縦 Then

                    パネル番号 = p

                    '背番号が移動してきたか？
                    If sender.Location.X = Original位置(p, 1) And
                       sender.Location.Y = Original位置(p, 2) Then
                        '移動していない


                    Else
                        '移動してきた
                        sender.Location = New Point(Original位置(p, 1), Original位置(p, 2))
                        選択状態 = Nothing

                    End If



                    p = 選手数
                End If
            Next p



            If パネル番号 = 0 Then

                sender.Location = New Point(初期位置X, 初期位置Y)


            End If


            Dim 結果背番号リスト() As String = Nothing

            結果確認(結果背番号リスト)

            結果のセット(結果背番号リスト)

            Send_SendTemp()

            SENDボタンステータス()
        End If

    End Sub

    Private Sub Btn_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) 'Handles Button1.MouseMove

        If IsDragging Then

            Dim DestX As Integer = sender.Location.X + e.X - DiffPoint.X
            Dim DestY As Integer = sender.Location.Y + e.Y - DiffPoint.Y

            sender.Location = New Point(DestX, DestY)

        End If

    End Sub

    Private Function 並べ替え(結果パネル番号 As Integer, Sender背番号 As String) As Boolean
        '結果パネル番号を渡す。

        Dim 結果パネル() As String
        ReDim 結果パネル(選手数)
        'パネルの埋まり具合を確認 
        For i = 1 To 選手数
            If 選手ボタン(i).Location.Y > 結果Pnl_Top - 10 And 選手ボタン(i).Text <> Sender背番号 Then
                Dim 順位 As Integer = 選手ボタン(i).Location.X / (Btn_Size_横 + Btn_横空白) + 1
                結果パネル(順位) = 選手ボタン(i).Text
            End If
        Next i




        If 結果パネル(結果パネル番号) <> "" Then
            'そのパネル番号に背番号が既に入っている場合

            'もし、後ろの空白のパネルがある時は、そこまでずらす
            Dim To結果パネル番号 As Integer = 0
            Dim 動かした背番号 As String = ""


            For p = 結果パネル番号 + 1 To 選手数
                If 結果パネル(p) = "" Then
                    To結果パネル番号 = p
                    p = 選手数
                End If
            Next p


            If To結果パネル番号 > 0 Then
                動かした背番号 = Sender背番号
                For p = 結果パネル番号 To To結果パネル番号 - 1
                    動かした背番号 = Move背番号(p, 動かした背番号, "後")
                Next p


            Else
                'もし、前に空白のパネルがある時は、前にずらす
                For p = 結果パネル番号 - 1 To 1 Step -1
                    If 結果パネル(p) = "" Then
                        To結果パネル番号 = p
                        p = 1
                    End If
                Next p

                動かした背番号 = ""

                If To結果パネル番号 > 0 Then
                    動かした背番号 = Sender背番号
                    For p = 結果パネル番号 To To結果パネル番号 + 1 Step -1
                        動かした背番号 = Move背番号(p, 動かした背番号, "前")
                    Next p

                End If

                'それ以外のケースはあり得ない。。。


            End If




            'Move背番号(結果パネル番号, Sender背番号)

        End If


        Return True
    End Function

    Private Function Move背番号(パネル番号 As Integer, Sender背番号 As String, 前後指定 As String) As String
        '指定されたパネル番号にセットされている背番号を、一つ後ろにずらす。
        '動かした背番号を返す　一番後ろの時は、""を返す。

        Dim rc As String = ""

        Dim Btn As Button = Nothing
        For i = 1 To 選手数
            If 選手ボタン(i).Location.Y > 結果Pnl_Top - 10 And 選手ボタン(i).Text <> Sender背番号 Then
                If 選手ボタン(i).Location.X = 結果パネル位置(パネル番号, 1) Then
                    Btn = 選手ボタン(i)
                    i = 選手数
                End If
            End If
        Next i

        'Btnを後ろに一つずらす
        If Btn IsNot Nothing Then

            If 前後指定 = "前" Then
                Btn.Location = New Point(結果パネル位置(パネル番号 - 1, 1), 結果Pnl_Top)

                rc = Btn.Text



            Else
                Btn.Location = New Point(結果パネル位置(パネル番号 + 1, 1), 結果Pnl_Top)

                rc = Btn.Text

            End If


        End If





        Return rc


    End Function





    Private Function 結果確認(ByRef 結果背番号リスト() As String)

        '結果パネルを確認。
        '全部埋まっているときは、True　そうじゃない時はFalseを返す
        '結果背番号を順位順に返す。
        Dim rc As Boolean = True

        ReDim 結果背番号リスト(選手数)


        'パネルの埋まり具合を確認 
        For i = 1 To 選手数
            If 選手ボタン(i).Location.Y > 結果Pnl_Top - 10 Then
                Dim 順位 As Integer = 選手ボタン(i).Location.X / (Btn_Size_横 + Btn_横空白) + 1
                結果背番号リスト(順位) = 選手ボタン(i).Text

            Else
                rc = False
            End If
        Next i



        If rc = True Then
            Me.Panel1.BackColor = Color.Cyan

        Else
            Me.Panel1.BackColor = SystemColors.Info

        End If


        Return rc



    End Function


    Private Sub 結果のセット(結果背番号リスト() As String)
        '結果を、S_採点結果_Jにセットする。
        '入力　結果の背番号リスト()  --- 順位順になっている結果の背番号

        For j = 1 To UBound(結果背番号リスト)
            For s = 1 To S_採点結果_J.Get_選手数
                If S_採点結果_J.S_採点結果_選手_J(s).背番号 = 結果背番号リスト(j) Then
                    S_採点結果_J.S_採点結果_選手_J(s).点数 = j
                    s = S_採点結果_J.Get_選手数
                End If
            Next s
        Next j


    End Sub





    ' *****  イベント **************************
    '





    Private Sub PB_Send_Click(sender As Object, e As EventArgs) Handles PB_Send.Click

        'Sendボタンが押された時の対応

        PB_Send.Enabled = False

        S_採点結果_J.SEND_FLAG = "1"

        'イベントの発生
        RaiseEvent PushSendButton(Me, S_採点結果_J)

    End Sub

    Private Sub Send_SendTemp()



        'イベントの発生
        RaiseEvent SendTemp(Me, S_採点結果_J)
    End Sub







    Private Sub SENDボタンステータス()
        'Sendボタンのステータスを確認



        If Me.Panel1.BackColor = Color.Cyan Then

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
        F101_SendDataEventArgs = New F101_SendDataEventArgs(S_採点結果_J.区分番号, S_採点結果_J.ラウンド番号, S_採点結果_J.ジャッジ記号, S_採点結果_J.種目記号, 1)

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


End Class