Imports System.IO

Public Class T1032_BRテスト画面

    Private S_採点結果_J As S_採点結果_BR2_J

    Private Sub T1032_BRテスト画面_Load(sender As Object, e As EventArgs) Handles MyBase.Load




    End Sub

    Public Sub 初期化(S_採点結果_J_ As S_採点結果_BR2_J)


        S_採点結果_J = S_採点結果_J_

        Me.TB_区分.Text = S_採点結果_J.区分番号 & " " & S_採点結果_J.区分名
        Me.TB_ラウンド.Text = S_採点結果_J.ラウンド番号 & " " & S_採点結果_J.ラウンド名




    End Sub


    Private Sub DGV更新(Fデータ As Fデータ)



        'データクリア
        Me.DGV_01.DataSource = Nothing
        Me.DGV_01.Rows.Clear()


        '===列幅の自動調整
        Me.DGV_01.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells
        Me.DGV_01.AllowUserToResizeColumns = True

        'DGVのデフォルトフォント変更
        Me.DGV_01.DefaultCellStyle.Font = New Font("ＭＳ Ｐゴシック", 11, FontStyle.Regular)


        '列タイトル設定

        '// データテーブルの作成
        Dim tbl As New DataTable

        tbl.Columns.Add(New DataColumn("Round", GetType(String)))
        tbl.Columns.Add(New DataColumn("Judge", GetType(String)))

        tbl.Columns.Add(New DataColumn("PCS_A1", GetType(String)))
        tbl.Columns.Add(New DataColumn("PCS_A2", GetType(String)))
        tbl.Columns.Add(New DataColumn("PCS_A3", GetType(String)))
        tbl.Columns.Add(New DataColumn("PCS_A4", GetType(String)))

        tbl.Columns.Add(New DataColumn("Red_A1", GetType(String)))
        tbl.Columns.Add(New DataColumn("Red_A2", GetType(String)))
        tbl.Columns.Add(New DataColumn("Red_A3", GetType(String)))
        tbl.Columns.Add(New DataColumn("Red_A4", GetType(String)))
        tbl.Columns.Add(New DataColumn("Red_A5", GetType(String)))
        tbl.Columns.Add(New DataColumn("Red_A6", GetType(String)))

        tbl.Columns.Add(New DataColumn("PCS_B1", GetType(String)))
        tbl.Columns.Add(New DataColumn("PCS_B2", GetType(String)))
        tbl.Columns.Add(New DataColumn("PCS_B3", GetType(String)))
        tbl.Columns.Add(New DataColumn("PCS_B4", GetType(String)))

        tbl.Columns.Add(New DataColumn("Red_B1", GetType(String)))
        tbl.Columns.Add(New DataColumn("Red_B2", GetType(String)))
        tbl.Columns.Add(New DataColumn("Red_B3", GetType(String)))
        tbl.Columns.Add(New DataColumn("Red_B4", GetType(String)))
        tbl.Columns.Add(New DataColumn("Red_B5", GetType(String)))
        tbl.Columns.Add(New DataColumn("Red_B6", GetType(String)))


        'データ行の追加
        Dim idx As Integer

        For r = 1 To UBound(Fデータ.種目採点)
            For j = 1 To UBound(Fデータ.種目採点(r).ジャッジ採点)

                tbl.Rows.Add()
                idx = tbl.Rows.Count - 1
                tbl.Rows(idx).Item(0) = Fデータ.種目採点(r).種目記号
                tbl.Rows(idx).Item(1) = Fデータ.種目採点(r).ジャッジ採点(j).ジャッジ記号

                For p = 1 To 4
                    tbl.Rows(idx).Item(1 + p) = Fデータ.種目採点(r).ジャッジ採点(j).PCS_A(p)
                Next p
                For red = 1 To 6
                    tbl.Rows(idx).Item(5 + red) = Fデータ.種目採点(r).ジャッジ採点(j).RED_A(red)
                Next red

                For p = 1 To 4
                    tbl.Rows(idx).Item(11 + p) = Fデータ.種目採点(r).ジャッジ採点(j).PCS_B(p)
                Next p
                For red = 1 To 6
                    tbl.Rows(idx).Item(15 + red) = Fデータ.種目採点(r).ジャッジ採点(j).RED_B(red)
                Next red

            Next j
        Next r



        '// DataGridViewにデータセットを設定
        Me.DGV_01.DataSource = tbl


        '列幅の設定

        '===列幅の自動調整
        Me.DGV_01.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells
        Me.DGV_01.AllowUserToResizeColumns = True


        '合計点は右寄せ
        'Me.DGV_01.Columns(4).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight

        '合計点は小数点以下3桁表示
        'Me.DGV_01.Columns("Total").DefaultCellStyle.Format = "0.000"


        '順位は真ん中寄席
        Me.DGV_01.Columns(0).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        Me.DGV_01.Columns(1).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter

        Me.DGV_01.Columns(2).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Me.DGV_01.Columns(3).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Me.DGV_01.Columns(4).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Me.DGV_01.Columns(5).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight

        Me.DGV_01.Columns(6).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        Me.DGV_01.Columns(7).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        Me.DGV_01.Columns(8).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        Me.DGV_01.Columns(9).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        Me.DGV_01.Columns(10).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        Me.DGV_01.Columns(11).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter


    End Sub


    Private Sub PB_READ_Click(sender As Object, e As EventArgs) Handles PB_READ.Click
        '
        Dim Fデータ As Fデータ = ファイル読み込み()

        If Fデータ IsNot Nothing Then

            DGV更新(Fデータ)
        End If

    End Sub

    Private Function ファイル読み込み() As Fデータ
        'ファイル名は、　TB_FileName  これを読み込んで、Fデータとして返す
        Dim rc As Fデータ = Nothing



        Dim filename As String
        Dim filepath As String = System.IO.Directory.GetCurrentDirectory()  '現行パス

        filename = Me.TB_FileName.Text

        If Dir(filepath & "\" & filename).ToUpper <> filename.ToUpper Then
            'ファイルが存在しない

            MsgBox(filename & "が存在しません。")
        Else
            'ファイルが存在した

            rc = New Fデータ

            ' StreamReader の新しいインスタンスを生成する
            Using stream As New FileStream(filepath & "\" & filename, FileMode.Open, FileAccess.Read)

                Dim cReader As New System.IO.StreamReader(stream, System.Text.Encoding.Default)

                ' 読み込んだ結果をすべて格納するための変数を宣言する
                Dim stResult() As String

                '全行を取得し改行で区切り
                stResult = Split(cReader.ReadToEnd, vbCrLf)

                '行数を取得
                Dim 行数 As Integer = stResult.Count - 1

                ' cReader を閉じる (正しくは オブジェクトの破棄を保証する を参照)
                cReader.Close()

                rc.種目数 = Split(stResult(0), ",")(0)
                rc.ジャッジ人数 = Split(stResult(0), ",")(1)


                ReDim rc.種目採点(rc.種目数)

                For d = 1 To rc.種目数
                    rc.種目採点(d) = New 種目採点

                    ReDim rc.種目採点(d).ジャッジ採点(rc.ジャッジ人数)

                    For j = 1 To rc.ジャッジ人数
                        rc.種目採点(d).ジャッジ採点(j) = New ジャッジ採点
                    Next j
                Next d



                For i = 1 To 行数

                    Dim stデータ()

                    stデータ = Split(stResult(i), ",")




                    Dim j As Integer = i Mod rc.ジャッジ人数
                    If j = 0 Then
                        j = 5
                    End If

                    If UBound(stデータ) > 10 Then

                        rc.種目採点(CInt(stデータ(0))).種目記号 = stデータ(0) & "R"

                        rc.種目採点(CInt(stデータ(0))).ジャッジ採点(j).ジャッジ記号 = stデータ(1)

                        For p = 1 To 4
                            rc.種目採点(CInt(stデータ(0))).ジャッジ採点(j).PCS_A(p) = stデータ(1 + p)
                        Next p

                        For r = 1 To 6
                            rc.種目採点(CInt(stデータ(0))).ジャッジ採点(j).RED_A(r) = stデータ(5 + r)
                        Next r


                        For p = 1 To 4
                            rc.種目採点(CInt(stデータ(0))).ジャッジ採点(j).PCS_B(p) = stデータ(11 + p)
                        Next p

                        For r = 1 To 6
                            rc.種目採点(CInt(stデータ(0))).ジャッジ採点(j).RED_B(r) = stデータ(15 + r)
                        Next r

                    End If
                Next i


            End Using


        End If

        Return rc

    End Function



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

    Private Sub PB_SEND_Click(sender As Object, e As EventArgs) Handles PB_SEND.Click

        'Sendボタンが押された時の対応

        'PB_SEND.Enabled = False

        S_採点結果_J.SEND_FLAG = "1"

        'イベントの発生
        RaiseEvent PushSendButton(Me, S_採点結果_J)
    End Sub


    Private Sub PB_A_Click(sender As Object, e As EventArgs) Handles PB_A.Click
        'Aボタンが押された時
        結果セット("A")

        S_採点結果_J.SEND_FLAG = "1"

        'イベントの発生
        RaiseEvent PushSendButton(Me, S_採点結果_J)

    End Sub

    Private Sub PB_B_Click(sender As Object, e As EventArgs) Handles PB_B.Click
        'Aボタンが押された時
        結果セット("B")

        S_採点結果_J.SEND_FLAG = "1"

        'イベントの発生
        RaiseEvent PushSendButton(Me, S_採点結果_J)

    End Sub

    Private Sub PB_C_Click(sender As Object, e As EventArgs) Handles PB_C.Click
        'Aボタンが押された時
        結果セット("C")

        S_採点結果_J.SEND_FLAG = "1"

        'イベントの発生
        RaiseEvent PushSendButton(Me, S_採点結果_J)

    End Sub

    Private Sub PB_D_Click(sender As Object, e As EventArgs) Handles PB_D.Click
        'Aボタンが押された時
        結果セット("D")

        S_採点結果_J.SEND_FLAG = "1"

        'イベントの発生
        RaiseEvent PushSendButton(Me, S_採点結果_J)

    End Sub

    Private Sub PB_E_Click(sender As Object, e As EventArgs) Handles PB_E.Click
        'Aボタンが押された時
        結果セット("E")

        S_採点結果_J.SEND_FLAG = "1"

        'イベントの発生
        RaiseEvent PushSendButton(Me, S_採点結果_J)

    End Sub




    Private Sub 結果セット(ジャッジ記号 As String)

        S_採点結果_J.ジャッジ記号 = ジャッジ記号

        Dim 行 As Integer = 0


        Dim 種目数 = UBound(S_採点結果_J.BR2_種目結果_J)

        For d = 1 To 種目数


            '行番号
            For k = 0 To Me.DGV_01.RowCount - 1
                If Me.DGV_01.Rows(k).Cells(0).Value = d & "R" And
                   Me.DGV_01.Rows(k).Cells(1).Value = ジャッジ記号 Then

                    行 = k
                    k = Me.DGV_01.RowCount - 1
                End If
            Next k




            For s = 1 To 2  '選手数
                For p = 1 To 4
                    S_採点結果_J.BR2_種目結果_J(d).BR2_選手結果_J(s).PCS得点(p).PCS素点 = Me.DGV_01.Rows(行).Cells(1 + p + (s - 1) * 10).Value
                Next p

                For r = 1 To 6
                    S_採点結果_J.BR2_種目結果_J(d).BR2_選手結果_J(s).減点(r).減点 = Me.DGV_01.Rows(行).Cells(5 + r + (s - 1) * 10).Value
                Next r

            Next s

        Next d


        'S_採点結果_J.BR2_種目結果_J(ラウンド番号).BR2_選手結果_J(選手番号).PCS得点(PCS番号).PCS素点 = 点数



    End Sub



    '============================================
    '  Fデータ（ファイルから読み込んだデータ）用CLASS

    Private Class Fデータ
        'ファイルから読み込んだデータ

        Public Property 種目数 As Integer
        Public Property ジャッジ人数 As Integer



        Public 種目採点() As 種目採点

    End Class

    Private Class 種目採点

        Public Property 種目記号 As String　　'1Rとか2Rとか

        Public ジャッジ採点() As ジャッジ採点



    End Class


    Private Class ジャッジ採点

        Public Property ジャッジ記号 As String

        Public PCS_A(4) As String

        Public RED_A(6) As String

        Public PCS_B(4) As String

        Public RED_B(6) As String

    End Class

End Class