Public Class F011_Judge選択画面

    Private denbun As Denbun_C
    Private 選択されたボタン番号 = 0

    Private システム設定 As システム設定ファイル

    Private Sub F011_Judge選択画面_Load(sender As Object, e As EventArgs) Handles MyBase.Load


        Me.StartPosition = FormStartPosition.Manual
        Me.DesktopLocation = New Point(100, 100)


    End Sub

    Private Sub PB_選択_Click(sender As Object, e As EventArgs) Handles PB_選択.Click

        If 選択されたボタン番号 = 0 Then
            MsgBox("ジャッジを選択してください。")
            Exit Sub
        End If

        Dim Judge_kigou = denbun.ANSKUBUN_ジャッジ記号(選択されたボタン番号)

        'システム設定に書き込み
        システム設定.Updateジャッジボタン番号(選択されたボタン番号)


        Me.Visible = False
        RaiseEvent Push選択Button（Me, New F000_選択ButtonEventArgs("", "", Judge_kigou))

    End Sub

    Private Sub PB_再読込_Click(sender As Object, e As EventArgs) Handles PB_再読込.Click

        RaiseEvent Push再読込Button（Me, e)

    End Sub

    Private Sub PB_終了_Click(sender As Object, e As EventArgs) Handles PB_終了.Click

        If MsgBox("終了しますか?", vbYesNo) = vbYes Then
            RaiseEvent PushCloseButton（Me, New EventArgs)

        End If

    End Sub

    Public Sub 初期化(_denbun As Denbun_C)

        '設定ファイルの読込み
        システム設定 = New システム設定ファイル


        denbun = _denbun

        Me.TB_競技会名.Text = denbun.競技会名

        'Me.PBJ_01.Text = denbun.ANSKUBUN_ジャッジ記号(1) & " " & denbun.ANSKUBUN_ジャッジ名(1)
        'Me.PBJ_02.Text = denbun.ANSKUBUN_ジャッジ記号(2) & " " & denbun.ANSKUBUN_ジャッジ名(2)
        'Me.PBJ_03.Text = denbun.ANSKUBUN_ジャッジ記号(3) & " " & denbun.ANSKUBUN_ジャッジ名(3)

        'ボタンにジャッジ名を表示して、不要なボタンを非表示
        Dim panelItem As Button
        For Each panelItem In Panel1.Controls

            If denbun.ANSKUBUN_ジャッジ記号(panelItem.TabIndex) <> "" Then
                panelItem.Text = denbun.ANSKUBUN_ジャッジ記号(panelItem.TabIndex) & " " & denbun.ANSKUBUN_ジャッジ名(panelItem.TabIndex)
                panelItem.Visible = True
            Else
                panelItem.Visible = False
            End If
        Next

        'デフォルトのジャッジ選択をファイルから読み込む
        Dim Defaultジャッジ番号 As Integer = システム設定.ジャッジボタン番号

        Try
            If Defaultジャッジ番号 > 0 Then

                For Each panelItem In Panel1.Controls
                    If panelItem.TabIndex = Defaultジャッジ番号 Then
                        panelItem.BackColor = Color.Yellow

                    Else
                        panelItem.BackColor = Color.WhiteSmoke

                    End If
                Next

                選択されたボタン番号 = Defaultジャッジ番号

            End If
        Catch
        End Try


    End Sub



    '****** イベントの定義
    Public Event PushCloseButton(ByVal sender As Object, ByVal e As EventArgs)
    Public Event Push再読込Button(ByVal sender As Object, ByVal e As EventArgs)

    Public Event Push選択Button(ByVal sender As Object, ByVal e As EventArgs)

    Private Sub PBJ_Button_Click(sender As Object, e As EventArgs) Handles PBJ_01.Click, PBJ_02.Click, PBJ_03.Click, PBJ_04.Click, PBJ_05.Click, PBJ_06.Click, PBJ_07.Click, PBJ_08.Click, PBJ_09.Click, PBJ_10.Click,
            PBJ_11.Click, PBJ_12.Click, PBJ_13.Click, PBJ_14.Click, PBJ_15.Click, PBJ_16.Click, PBJ_17.Click, PBJ_18.Click, PBJ_19.Click, PBJ_20.Click, PBJ_21.Click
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