Public Class F021_区分選択画面

    Private Kubun_List(10)
    Private denbun As Denbun_C
    Private 選択されたボタン番号 = 0
    Public ジャッジ記号 As String


    Private Sub F021_区分選択画面_Load(sender As Object, e As EventArgs) Handles MyBase.Load


        Me.StartPosition = FormStartPosition.Manual
        Me.DesktopLocation = New Point(100, 100)

    End Sub

    Private Sub PB_再読込_Click(sender As Object, e As EventArgs) Handles PB_再読込.Click

        RaiseEvent Push再読込Button（Me, e)

    End Sub

    Private Sub PB_選択_Click(sender As Object, e As EventArgs) Handles PB_選択.Click

        If 選択されたボタン番号 = 0 Then
            MsgBox("kubunを選択してください。")
            Exit Sub
        End If

        'どのボタンが押されたか、ボタンに表示されている区分名で探す。
        Dim 区分ボタン As Control()

        'PB_区分01
        区分ボタン = Me.Controls.Find("PB_区分" & CInt(選択されたボタン番号).ToString("00"), True)

        Dim 選択された区分名 As String = 区分ボタン(0).Text

        Dim 選択区分番号 As Integer = 0
        For i = 1 To UBound(denbun.ANSKUBUN_区分名)
            If denbun.ANSKUBUN_区分名(i) & " " & denbun.ANSKUBUN_ラウンド名(i) = 選択された区分名 Then
                選択区分番号 = i
                i = 10
            End If
        Next i

        Dim kubun_bango = denbun.ANSKUBUN_区分番号(選択区分番号)
        Dim round_bango = denbun.ANSKUBUN_ラウンド番号(選択区分番号）
        Dim Judge_kigo = ジャッジ記号

        'Me.Visible = False
        RaiseEvent Push選択Button（Me, New F000_選択ButtonEventArgs(kubun_bango, round_bango, Judge_kigo))

    End Sub



    Public Sub 初期化(_denbun As Denbun_C, judge_kigou As String)

        denbun = _denbun

        Dim i, j, k As Integer
        Dim judge_name = ""

        'ジャッジ名の検索
        For j = 1 To UBound(denbun.ANSKUBUN_ジャッジ記号)
            If denbun.ANSKUBUN_ジャッジ記号(j) = judge_kigou Then
                judge_name = denbun.ANSKUBUN_ジャッジ名(j)
                i = UBound(denbun.ANSKUBUN_ジャッジ記号)
            End If

        Next j

        Me.TB_JudgeName.Text = judge_kigou & " " & judge_name
        ジャッジ記号 = judge_kigou

        k = 1
        For i = 1 To UBound(denbun.ANSKUBUN_区分番号)
            If denbun.ANSKUBUN_区分番号(i) = "" Then
                i = 100
            Else
                For j = 1 To UBound(denbun.ANSKUBUN_ジャッジリスト(i).ジャッジ記号)
                    If denbun.ANSKUBUN_ジャッジリスト(i).ジャッジ記号(j) = judge_kigou And k <= 10 Then
                        Kubun_List(k) = denbun.ANSKUBUN_区分名(i) & " " & denbun.ANSKUBUN_ラウンド名(i)
                        k = k + 1
                        j = 100
                    ElseIf denbun.ANSKUBUN_ジャッジリスト(i).ジャッジ記号(j) = "" Then
                        j = 100
                    ElseIf k > 10 Then
                        j = 100
                    End If
                Next j

            End If

        Next i


        Dim panelItem As Button
        For Each panelItem In Panel1.Controls

            If Kubun_List(panelItem.TabIndex) <> "" Then
                panelItem.Text = Kubun_List(panelItem.TabIndex)
                panelItem.Visible = True
            Else
                panelItem.Visible = False
            End If
        Next

        'Me.PB_区分01.Text = denbun.ANSKUBUN_区分番号(1) & " " & denbun.ANSKUBUN_区分名(1)
        'Me.PB_区分02.Text = denbun.ANSKUBUN_区分番号(2) & " " & denbun.ANSKUBUN_区分名(2)
        'Me.PB_区分03.Text = denbun.ANSKUBUN_区分番号(3) & " " & denbun.ANSKUBUN_区分名(3)


    End Sub

    Private Sub PB_戻る_Click(sender As Object, e As EventArgs) Handles PB_戻る.Click

        RaiseEvent PushCloseButton（Me, e)


    End Sub




    '****** イベントの定義
    Public Event PushCloseButton(ByVal sender As Object, ByVal e As EventArgs)
    Public Event Push再読込Button(ByVal sender As Object, ByVal e As EventArgs)

    Public Event Push選択Button(ByVal sender As Object, ByVal e As EventArgs)

    Private Sub PBJ_Button_Click(sender As Object, e As EventArgs) Handles PB_区分01.Click, PB_区分02.Click, PB_区分03.Click, PB_区分04.Click, PB_区分05.Click,
            PB_区分06.Click, PB_区分07.Click, PB_区分08.Click, PB_区分09.Click, PB_区分10.Click

        Dim panelItem As Button

        For Each panelItem In Panel1.Controls
            If panelItem.TabIndex = sender.tabindex Then
                panelItem.BackColor = Color.Yellow

            Else
                panelItem.BackColor = Color.WhiteSmoke

            End If
        Next

        選択されたボタン番号 = sender.tabindex


    End Sub



    '********  Delegate メソッド **********************
    Delegate Sub DisposeMe()

    ''' 自分をDisposeにする
    '''  
    Sub DoDisposeMe()
        Me.Dispose()

    End Sub


End Class