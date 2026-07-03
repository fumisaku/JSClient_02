Public Class F201_チェック法画面

    Private S_採点結果_J As S_採点結果_J

    Private Btn As Button
    Private Combo As Button
    Private GPB As Panel

    Private LB_ヒート番号() As Label


    Private Comboitems（） As String = {"", "★", "◎", "〇", "▲", "▼", "×"}

    Private LB_ヒート番号_Init位置()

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


        ヒート表作成()

        チェック数更新()

        初期チェック(S_採点結果_J)


    End Sub

    Private Sub チェック数更新()

        Me.LB_現在.Text = S_採点結果_J.Get_現在チェック数 & "チェック"

        Dim 残チェック数 = S_採点結果_J.UP予定数 - S_採点結果_J.Get_現在チェック数

        If 残チェック数 > 0 Then
            Me.LB_残C.Text = 残チェック数 & "チェック"
            Me.LB_残C.BackColor = Color.White

            Me.FLP_01.BackColor = SystemColors.Info

        ElseIf 残チェック数 = 0 Then
            Me.LB_残C.Text = 残チェック数 & "チェック"
            Me.LB_残C.BackColor = Color.Cyan

            Me.FLP_01.BackColor = Color.Cyan
        Else
            Me.LB_残C.Text = -残チェック数 & "オーバー"
            Me.LB_残C.BackColor = Color.Pink

            Me.FLP_01.BackColor = Color.Pink

        End If
        SENDボタンステータス()

        ヒートチェック数更新()
    End Sub

    Private Sub ヒートチェック数更新()

        For h = 1 To S_採点結果_J.Get_ヒート数
            Dim ヒート As Label = CType(Me.Controls.Find("H_" & h, True)(0), Label)

            ヒート.Text = h & " H" & vbCrLf & "(" & S_採点結果_J.Get_ヒートチェック数(h) & "p)"


        Next h


    End Sub


    Private Sub ヒート表作成()


        'Dim FLP As FlowLayoutPanel = CType(Me.Controls.Find("FLP_01", True)(0), FlowLayoutPanel)

        Me.FLP_01.SuspendLayout()
        Me.SuspendLayout()
        '動的にコントロールを配置する 


        ReDim LB_ヒート番号(S_採点結果_J.Get_ヒート数 + 2)
        ReDim LB_ヒート番号_Init位置(S_採点結果_J.Get_ヒート数 + 1)

        For h = 1 To S_採点結果_J.Get_ヒート数

            'ヒート番号
            LB_ヒート番号(h) = New Label
            LB_ヒート番号(h).Name = "H_" & h
            LB_ヒート番号(h).Text = h & " H"
            LB_ヒート番号(h).Font = New Font("MS UI Gothic", 16.2, FontStyle.Bold)
            LB_ヒート番号(h).Width = 50
            LB_ヒート番号(h).BackColor = Color.White
            LB_ヒート番号(h).Size = New Size(50, 70)
            Me.FLP_01.Controls.Add(LB_ヒート番号(h))

            LB_ヒート番号_Init位置(h) = 106 * (h - 1)

            Dim ヒート毎の出場者数 As Integer = 0

            For s = 1 To S_採点結果_J.Get_選手数

                If S_採点結果_J.S_採点結果_選手_J(s).ヒート番号 = h Then

                    ヒート毎の出場者数 = ヒート毎の出場者数 + 1

                    '選手のボタン
                    Btn = New Button

                    AddHandler Btn.Click, AddressOf btn_Click   '動的にイベントを関連付ける 

                    Btn.Name = "BTN_" & S_採点結果_J.S_採点結果_選手_J(s).背番号
                    Btn.Width = 50
                    Btn.Height = 50
                    Btn.Text = S_採点結果_J.S_採点結果_選手_J(s).背番号
                    Btn.Font = New Font("MS UI Gothic", 16.2, FontStyle.Bold)
                    Btn.Top = 30
                    Btn.BackColor = Color.White


                    '補助ボタン
                    Combo = New Button
                    'Combo.BeginUpdate()
                    Combo.SuspendLayout()

                    AddHandler Combo.Click, AddressOf Combo_Click   '動的にイベントを関連付ける 


                    'Combo.Items.AddRange(Comboitems)
                    Combo.Font = New Font("MS UI Gothic", 16.2, FontStyle.Bold)

                    Combo.Name = "CMB_" & S_採点結果_J.S_採点結果_選手_J(s).背番号
                    Combo.Text = ""
                    Combo.Width = 50
                    Combo.Height = 30
                    'Combo.DropDownStyle = ComboBoxStyle.DropDownList
                    Combo.BackColor = Color.White

                    'Combo.EndUpdate()
                    Combo.ResumeLayout(False)


                    'Groupbox
                    GPB = New Panel
                    GPB.Name = "GPB_" & S_採点結果_J.S_採点結果_選手_J(s).背番号
                    GPB.Width = 60
                    GPB.Height = 100

                    GPB.Left = GPB.Width * ヒート毎の出場者数 + 10
                    GPB.Top = 20

                    GPB.Controls.Add(Btn)
                    GPB.Controls.Add(Combo)

                    Me.FLP_01.Controls.Add(GPB)


                End If

                If s = S_採点結果_J.Get_選手数 Then

                    '改行を入れる
                    Me.FLP_01.SetFlowBreak(GPB, True)

                End If

            Next s


            If h = S_採点結果_J.Get_ヒート数 Then

                'ヒート番号
                LB_ヒート番号(h + 1) = New Label
                LB_ヒート番号(h + 1).Text = ""
                LB_ヒート番号(h + 1).Width = 50
                LB_ヒート番号(h + 1).BackColor = Color.Transparent
                LB_ヒート番号(h + 1).Size = New Size(50, 70)

                Me.FLP_01.Controls.Add(LB_ヒート番号(h + 1))
                Me.FLP_01.SetFlowBreak(LB_ヒート番号(h + 1), True)


                'ヒート番号
                LB_ヒート番号(h + 2) = New Label
                LB_ヒート番号(h + 2).Text = ""
                LB_ヒート番号(h + 2).Width = 50
                LB_ヒート番号(h + 2).BackColor = Color.Transparent
                LB_ヒート番号(h + 2).Size = New Size(50, 70)

                Me.FLP_01.Controls.Add(LB_ヒート番号(h + 2))

                Me.FLP_01.SetFlowBreak(LB_ヒート番号(h + 2), True)

            End If

        Next h

        Me.FLP_01.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Private Sub 初期チェック(S_採点結果_J_ As S_採点結果_J)
        'サーバーからもらったデータで、チェックを付ける

        For s = 1 To S_採点結果_J.Get_選手数
            Dim Btn As Button = CType(Me.Controls.Find("BTN_" & S_採点結果_J.S_採点結果_選手_J(s).背番号, True)(0), Button)

            If S_採点結果_J.S_採点結果_選手_J(s).点数 = 1 Then
                Btn.BackColor = Color.SpringGreen
            Else
                Btn.BackColor = Color.White
            End If

            Dim Combo As Button = CType(Me.Controls.Find("CMB_" & S_採点結果_J.S_採点結果_選手_J(s).背番号, True)(0), Button)

            Combo.Text = S_採点結果_J.S_採点結果_選手_J(s).備考

        Next s



    End Sub



    ' *****  イベント **************************
    '



    Private Sub btn_Click(ByVal sender As Object, ByVal e As EventArgs)
        'MsgBox(sender.name)

        Dim 背番号 As String = CType(sender, Button).Text

        Dim 選手結果 As S_採点結果_選手_J = S_採点結果_J.Get_選手結果(背番号)

        If CType(sender, Button).BackColor = Color.White Then
            CType(sender, Button).BackColor = Color.SpringGreen
            選手結果.点数 = 1

        Else
            CType(sender, Button).BackColor = Color.White
            選手結果.点数 = 0
        End If

        チェック数更新()

        Send_SendTemp()

    End Sub

    Private Sub Combo_Click(ByVal sender As Object, ByVal e As EventArgs)

        Dim 背番号 As String = sender.name.Substring(4)

        Dim 選手結果 As S_採点結果_選手_J = S_採点結果_J.Get_選手結果(背番号)

        '今Comboitemsの何番が選択されているか？
        Dim 選択番号 As Integer = 0

        For i = 0 To UBound(Comboitems)
            If Comboitems(i) = CType(sender, Button).Text Then
                選択番号 = i
                i = UBound(Comboitems)
            End If
        Next i

        If 選択番号 = UBound(Comboitems) Then
            選択番号 = 0
        Else
            選択番号 = 選択番号 + 1
        End If

        CType(sender, Button).Text = Comboitems(選択番号）

        選手結果.備考 = Comboitems(選択番号）

        'Send_SendTemp()

    End Sub

    Private Sub PB_UU_Click(sender As Object, e As EventArgs) Handles PB_UU.Click
        '１Hに戻る
        Me.FLP_01.AutoScrollPosition = New Point(0, 0)
    End Sub

    Private Sub PB_前H_Click(sender As Object, e As EventArgs) Handles PB_前H.Click
        '前H
        Dim 現在ヒート As Integer = Get_現在ヒート（Me.FLP_01.VerticalScroll.Value）

        If 現在ヒート > 1 Then
            'Me.FLP_01.AutoScrollPosition = New Point(0, LB_ヒート番号(現在ヒート - 1).Top)
            Me.FLP_01.AutoScrollPosition = New Point(0, LB_ヒート番号_Init位置(現在ヒート - 1))
        Else
            Me.FLP_01.AutoScrollPosition = New Point(0, 0)
        End If

    End Sub

    Private Sub PB_次H_Click(sender As Object, e As EventArgs) Handles PB_次H.Click
        '次H

        Dim 現在ヒート As Integer = Get_現在ヒート（Me.FLP_01.VerticalScroll.Value）

        If 現在ヒート <= S_採点結果_J.Get_ヒート数 Then
            'Me.FLP_01.AutoScrollPosition = New Point(0, LB_ヒート番号(現在ヒート + 1).Top)
            Me.FLP_01.AutoScrollPosition = New Point(0, LB_ヒート番号_Init位置(現在ヒート + 1))
        Else
            Me.FLP_01.AutoScrollPosition = New Point(0, LB_ヒート番号(S_採点結果_J.Get_ヒート数).Top)
        End If

    End Sub

    Private Sub PB_DD_Click(sender As Object, e As EventArgs) Handles PB_DD.Click
        '最終H

        'Me.FLP_01.AutoScrollPosition = New Point(0, LB_ヒート番号(S_採点結果_J.Get_ヒート数).Top)
        Me.FLP_01.AutoScrollPosition = New Point(0, LB_ヒート番号_Init位置(S_採点結果_J.Get_ヒート数))

    End Sub

    Private Function Get_現在ヒート(位置 As Integer)
        'スクロールバーの現在位置を渡すと現在のヒート番号を返す

        Dim rc As Integer = 0

        For h = 1 To UBound(LB_ヒート番号)
            If LB_ヒート番号(h).Top >= 0 Then
                rc = h
                h = UBound(LB_ヒート番号)
            End If

        Next h


        Return rc


    End Function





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

        Dim OKFLAG = True

        If Me.LB_残C.BackColor = Color.Cyan Then
            OKFLAG = True
        Else
            OKFLAG = False
        End If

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