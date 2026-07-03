Imports System.Threading

Public Class F001_Main

    '********** パラメータ *****************
    Private システム設定 As システム設定ファイル


    Private Parm As Parm_C
    Private LOG As LOG_C
    Private Denbun As Denbun_C

    Private WithEvents TCPClient As TCPClient

    '画面制御（複数画面を表示しないように)
    Private Shared F001_i As F001_Main
    Private Shared F011_i As F011_Judge選択画面
    Private Shared F021_i As F021_区分選択画面

    Private Shared F101_i As F101_AJSジャッジ画面
    Private Shared F102_i As F102_AJS減点画面
    Private Shared F103_i As F103_BRジャッジ画面
    Private Shared F1032_i As F1032_BRジャッジ画面02

    Private Shared F104_i As F104_BRジャッジ画面V3
    Private Shared F105_i As F105_BRジャッジ画面Preselection

    Private Shared F111_i As F111_PDJジャッジ画面
    Private Shared F111A_i As F111A_PDJジャッジ画面

    Private Shared F112_i As F112_PDJ減点画面
    Private Shared F113_i As F113_PDJ技術画面

    Private Shared F102BM_i As F102BM_ブックマーク確認

    Private Shared F201_i As F201_チェック法画面
    Private Shared F211_i As F211_順位法画面1


    Private Shared T1032_i As T1032_BRテスト画面



    Private 端末名 = "JSP01"  'これはデフォルト。プロファイルから読み込む

    Private TimeoutFlag As Boolean

    '***** 画面 *****
    Private SendDialog As SendDialog
    Private WithEvents F011_Judge選択画面 As F011_Judge選択画面
    Private WithEvents F021_区分選択画面 As F021_区分選択画面

    Private WithEvents F101_AJSジャッジ画面 As F101_AJSジャッジ画面
    Private WithEvents F102_AJS減点画面 As F102_AJS減点画面
    Private WithEvents F103_BRジャッジ画面 As F103_BRジャッジ画面
    Private WithEvents F1032_BRジャッジ画面02 As F1032_BRジャッジ画面02

    Private WithEvents F104_BRジャッジ画面V3 As F104_BRジャッジ画面V3
    Private WithEvents F105_BRジャッジ画面PRE As F105_BRジャッジ画面Preselection

    Private WithEvents F111_PDJジャッジ画面 As F111_PDJジャッジ画面
    Private WithEvents F111A_PDJジャッジ画面 As F111A_PDJジャッジ画面
    Private WithEvents F112_PDJ減点画面 As F112_PDJ減点画面
    Private WithEvents F113_PDJ技術画面 As F113_PDJ技術画面


    Private WithEvents F102BM_ブックマーク画面 As F102BM_ブックマーク確認

    Private WithEvents F201_チェック法画面 As F201_チェック法画面
    Private WithEvents F211_順位法画面 As F211_順位法画面1


    Private WithEvents T1032_BRジャッジ画面 As T1032_BRテスト画面




    '******** メソッド *************************************
    ''' 
    ''' コンストラクタ
    ''' 
    <STAThread()>
    Private Sub F001_Main_Load(sender As Object, e As EventArgs) Handles MyBase.Load


        Parm = New Parm_C

        'LOGの開始
        LOG = New LOG_C
        LOG.SetLogLevel(5)
        LOG.Set_ON()
        LOG.CreateFile()

        Parm.LOG = LOG

        '設定ファイルの読込み
        システム設定 = New システム設定ファイル
        端末名 = システム設定.端末名


        'サーバーへの接続
        Dim rc As Integer
        rc = ServerConnect()

        'サーバーへ REQKUBUN　要求
        If rc = 0 Then

            Send_REQKUBUN(False)


        End If

        F001_i = Me

        '=====

        'F101_ジャッジ画面_AJS30J_Jの表示(Denbun)

    End Sub

    ' サーバーへの接続
    ' 
    Private Function ServerConnect() As Integer
        '成功した場合は、0　　失敗した場合は、1を返す

        'TCPCLientの作成
        TCPClient = New TCPClient(Parm)

        'サーバーへの接続
        'Dim host = "localhost"
        'Dim port = 2345

        Dim host = システム設定.GM_IPAddress
        Dim port = システム設定.GM_Port

        Try
            TCPClient.Connect(host, port)

        Catch ex As Exception
            Parm.LOG.LogAdd("Connectに失敗しました。" + vbLf + "(" + ex.Message + ")", Parm.LOG.ERR)

            MessageBox.Show(Me, "Connectに失敗しました。" + vbLf + "(" + ex.Message + ")", "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error)
            TCPClient = Nothing
            Return 1
        End Try

        Return 0

    End Function

    '''  サーバーへREQKUBUNを送信
    '''
    Private Sub Send_REQKUBUN(EndFlag As Boolean)

        'ダイアログを作成して
        SendDialog = New SendDialog

        SendDialog.LB_Msg.Text = "送信中"

        SendDialog.Update()

        ' タイマーの初期化
        Timer_sendTimeout.Enabled = True
        ' ms単位なので 10*1000 を代入
        Timer_sendTimeout.Interval = 60 * 1000  'Timeoutは10秒
        ' フラグを初期化
        TimeoutFlag = False

        'サーバーとの接続が閉じている時は再接続
        If TCPClient.IsClosed = True Then
            Call ServerConnect()
        End If


        'サーバーへ REQKUBUN送信
        TCPClient.Send("JS,REQKUBUN," & 端末名)

        If EndFlag <> True Then
            '送信中ダイアログの表示
            '区分終了時にこのダイアログボックスを表示すると、閉じない限りに先にすすまないため、表示しないことにした。
            SendDialog.ShowDialog()
        End If

    End Sub


    '''  サーバーへREQHEATを送信
    '''
    Private Sub Send_REQHEAT(区分番号, ラウンド番号, ジャッジ記号)
        '最初のヒートデータリクエスト

        'ダイアログを作成して
        SendDialog = New SendDialog

        SendDialog.LB_Msg.Text = "送信中"

        SendDialog.Update()

        ' タイマーの初期化
        Timer_sendTimeout.Enabled = True
        ' ms単位なので 10*1000 を代入
        Timer_sendTimeout.Interval = 10 * 1000  'Timeoutは10秒
        ' フラグを初期化
        TimeoutFlag = False


        'サーバーとの接続が閉じている時は再接続
        If TCPClient.IsClosed = True Then
            Call ServerConnect()
        End If


        'サーバーへ REQKUBUN送信
        TCPClient.Send("JS,REQHEAT," & 端末名 & ",1,1," & 区分番号 & "," & ラウンド番号 & "," & ジャッジ記号)

        '送信中ダイアログの表示
        'SendDialog.ShowDialog(Me)  これはエラー
        SendDialog.ShowDialog()

    End Sub

    Private Sub Send_REQHEAT_ヒート指定(区分番号, ラウンド番号, ジャッジ記号, 種目記号, ヒート番号)
        '最初のヒートデータリクエスト

        'ダイアログを作成して
        SendDialog = New SendDialog

        SendDialog.LB_Msg.Text = "送信中"

        SendDialog.Update()

        ' タイマーの初期化
        Timer_sendTimeout.Enabled = True
        ' ms単位なので 10*1000 を代入
        Timer_sendTimeout.Interval = 10 * 1000  'Timeoutは10秒
        ' フラグを初期化
        TimeoutFlag = False


        'サーバーとの接続が閉じている時は再接続
        If TCPClient.IsClosed = True Then
            Call ServerConnect()
        End If


        'サーバーへ REQKUBUN送信
        TCPClient.Send("JS,REQHEAT_2," & 端末名 & ",1,1," & 区分番号 & "," & ラウンド番号 & "," & ジャッジ記号 & "," & 種目記号 & "," & ヒート番号)

        '送信中ダイアログの表示
        'SendDialog.ShowDialog(Me)  これはエラー
        SendDialog.ShowDialog()

    End Sub


    '''  サーバーへSNDRESLTを送信
    '''
    Private Sub Send_SNDRESLT(e As F101_SendDataEventArgs)
        '

        'ダイアログを作成して
        SendDialog = New SendDialog

        SendDialog.LB_Msg.Text = "送信中"

        SendDialog.Update()

        ' タイマーの初期化
        Timer_sendTimeout.Enabled = True
        ' ms単位なので 10*1000 を代入
        Timer_sendTimeout.Interval = 10 * 1000  'Timeoutは10秒
        ' フラグを初期化
        TimeoutFlag = False

        'サーバーへ REQKUBUN送信
        Dim Denbun As String = ""

        Denbun = Denbun & "JS,"
        Denbun = Denbun & "SNDRESLT,"
        Denbun = Denbun & 端末名 & ","
        Denbun = Denbun & "1,"   '全レコード数
        Denbun = Denbun & "1,"   'レコード番号
        Denbun = Denbun & e.区分番号 & ","            '区分番号
        Denbun = Denbun & e.ラウンド番号 & ","        'ラウンド番号
        Denbun = Denbun & e.ジャッジ記号 & ","        'ジャッジ記号
        Denbun = Denbun & e.種目記号 & ","          　'種目記号
        Denbun = Denbun & CStr(e.ヒート番号) & ","   'ヒート番号
        Denbun = Denbun & "8,"   '出場選手数
        Denbun = Denbun & "4,"   'PCS数

        For i = 1 To 8
            If e.背番号リスト(i) <> "" Then
                Denbun = Denbun & e.背番号リスト(i) & ","
                Denbun = Denbun & e.PCS番号リスト(i) & ","
                Denbun = Denbun & CStr(e.点数リスト(i)) & ","
            Else
                i = 8
            End If

        Next i

        'サーバーとの接続が閉じている時は再接続
        If TCPClient.IsClosed = True Then
            Call ServerConnect()
        End If

        TCPClient.Send(Denbun)

        '送信中ダイアログの表示
        SendDialog.ShowDialog()

    End Sub

    '''
    Private Sub Send_SNDTEMP(e As F101_SendDataEventArgs)
        '

        'サーバーへ REQKUBUN送信
        Dim Denbun As String = ""

        Denbun = Denbun & "JS,"
        Denbun = Denbun & "SNDTEMP,"
        Denbun = Denbun & 端末名 & ","
        Denbun = Denbun & "1,"   '全レコード数
        Denbun = Denbun & "1,"   'レコード番号
        Denbun = Denbun & e.区分番号 & ","            '区分番号
        Denbun = Denbun & e.ラウンド番号 & ","        'ラウンド番号
        Denbun = Denbun & e.ジャッジ記号 & ","        'ジャッジ記号
        Denbun = Denbun & e.種目記号 & ","          　'種目記号
        Denbun = Denbun & CStr(e.ヒート番号) & ","   'ヒート番号
        Denbun = Denbun & "8,"   '出場選手数
        Denbun = Denbun & "4,"   'PCS数

        For i = 1 To 8
            If e.背番号リスト(i) <> "" Then
                Denbun = Denbun & e.背番号リスト(i) & ","
                Denbun = Denbun & e.PCS番号リスト(i) & ","
                Denbun = Denbun & CStr(e.点数リスト(i)) & ","
            Else
                i = 8
            End If

        Next i

        'サーバーとの接続が閉じている時は再接続
        If TCPClient.IsClosed = True Then
            Call ServerConnect()
        End If

        TCPClient.Send(Denbun)


    End Sub

    Private Sub Send_SENDBM(e As F101_SendDataEventArgs)


        'サーバーへ SENDBM送信
        Dim Denbun As String = ""

        Denbun = Denbun & "JS,"
        Denbun = Denbun & "SENDBM,"
        Denbun = Denbun & 端末名 & ","
        Denbun = Denbun & "1,"   '全レコード数
        Denbun = Denbun & "1,"   'レコード番号
        Denbun = Denbun & e.区分番号 & ","            '区分番号
        Denbun = Denbun & e.ラウンド番号 & ","        'ラウンド番号
        Denbun = Denbun & e.種目記号 & ","          　'種目記号
        Denbun = Denbun & CStr(e.ヒート番号) & ","   'ヒート番号
        Denbun = Denbun & e.ジャッジ記号 & ","        'ジャッジ記号


        Denbun = Denbun & CStr(e.BM番号) & ","        'BM番号
        Denbun = Denbun & e.タイマーカテゴリ & ","        'タイマーカテゴリ
        Denbun = Denbun & e.タイマー時間 & ","        'タイマー表示時間



        'サーバーとの接続が閉じている時は再接続
        If TCPClient.IsClosed = True Then
            Call ServerConnect()
        End If

        TCPClient.Send(Denbun)

    End Sub



    Private Sub Send_SNDRESLT減点(e As F102_SendDataEventArgs)
        '

        'ダイアログを作成して
        SendDialog = New SendDialog

        SendDialog.LB_Msg.Text = "送信中"

        SendDialog.Update()

        ' タイマーの初期化
        Timer_sendTimeout.Enabled = True
        ' ms単位なので 10*1000 を代入
        Timer_sendTimeout.Interval = 10 * 1000  'Timeoutは10秒
        ' フラグを初期化
        TimeoutFlag = False

        'サーバーへ REQKUBUN送信
        Dim Denbun As String = ""

        Denbun = Denbun & "JS,"
        Denbun = Denbun & "SNDRESLT,"
        Denbun = Denbun & 端末名 & ","
        Denbun = Denbun & "1,"   '全レコード数
        Denbun = Denbun & "1,"   'レコード番号
        Denbun = Denbun & e.区分番号 & ","            '区分番号
        Denbun = Denbun & e.ラウンド番号 & ","        'ラウンド番号
        Denbun = Denbun & e.ジャッジ記号 & ","        'ジャッジ記号
        Denbun = Denbun & e.種目記号 & ","          　'種目記号
        Denbun = Denbun & CStr(e.ヒート番号) & ","   'ヒート番号
        Denbun = Denbun & e.出場選手数 & ","       '出場選手数
        Denbun = Denbun & e.減点項目数 & ","   '減点項目数

        '背番号リストを送る
        For i = 1 To e.出場選手数
            Denbun = Denbun & e.背番号リスト(i) & ","
        Next i

        For i = 1 To 8
            For r = 1 To 10
                If e.減点点数リスト(i, r) <> 0 Then
                    Denbun = Denbun & e.背番号リスト(i) & ","
                    Denbun = Denbun & r & ","
                    Denbun = Denbun & CStr(e.減点点数リスト(i, r)) & ","

                End If
            Next r

        Next i

            'サーバーとの接続が閉じている時は再接続
            If TCPClient.IsClosed = True Then
            Call ServerConnect()
        End If

        TCPClient.Send(Denbun)

        '送信中ダイアログの表示
        SendDialog.ShowDialog()

    End Sub

    '''
    Private Sub Send_SNDTEMP_減点(e As F102_SendDataEventArgs)
        '

        'サーバーへ REQKUBUN送信
        Dim Denbun As String = ""

        Denbun = Denbun & "JS,"
        Denbun = Denbun & "SNDTEMP,"      'SEND TEMP REDUCTION
        Denbun = Denbun & 端末名 & ","
        Denbun = Denbun & "1,"   '全レコード数
        Denbun = Denbun & "1,"   'レコード番号
        Denbun = Denbun & e.区分番号 & ","            '区分番号
        Denbun = Denbun & e.ラウンド番号 & ","        'ラウンド番号
        Denbun = Denbun & e.ジャッジ記号 & ","        'ジャッジ記号
        Denbun = Denbun & e.種目記号 & ","          　'種目記号
        Denbun = Denbun & CStr(e.ヒート番号) & ","   'ヒート番号
        Denbun = Denbun & e.出場選手数 & ","       '出場選手数
        Denbun = Denbun & e.減点項目数 & ","   '減点項目数

        '背番号リストを送る
        For i = 1 To e.出場選手数
            Denbun = Denbun & e.背番号リスト(i) & ","
        Next i

        For i = 1 To 8
            For r = 1 To 10
                If e.減点点数リスト(i, r) <> 0 Then
                    Denbun = Denbun & e.背番号リスト(i) & ","
                    Denbun = Denbun & r & ","
                    Denbun = Denbun & CStr(e.減点点数リスト(i, r)) & ","

                End If
            Next r

        Next i

        'サーバーとの接続が閉じている時は再接続
        If TCPClient.IsClosed = True Then
            Call ServerConnect()
        End If

        TCPClient.Send(Denbun)


    End Sub


    Private Sub Send_SNDRESLT_BR(e As F103_SendDataEventArgs)
        '

        'ダイアログを作成して
        SendDialog = New SendDialog

        SendDialog.LB_Msg.Text = "送信中"

        SendDialog.Update()

        ' タイマーの初期化
        Timer_sendTimeout.Enabled = True
        ' ms単位なので 10*1000 を代入
        Timer_sendTimeout.Interval = 10 * 1000  'Timeoutは10秒
        ' フラグを初期化
        TimeoutFlag = False

        'サーバーへ REQKUBUN送信
        Dim Denbun As String = ""

        Denbun = Denbun & "JS,"
        Denbun = Denbun & "SNDRESLT,"
        Denbun = Denbun & 端末名 & ","
        Denbun = Denbun & "1,"   '全レコード数
        Denbun = Denbun & "1,"   'レコード番号
        Denbun = Denbun & e.区分番号 & ","            '区分番号
        Denbun = Denbun & e.ラウンド番号 & ","        'ラウンド番号
        Denbun = Denbun & e.ジャッジ記号 & ","        'ジャッジ記号
        Denbun = Denbun & e.種目記号 & ","          　'種目記号
        Denbun = Denbun & CStr(e.ヒート番号) & ","   'ヒート番号
        Denbun = Denbun & "2,"   '出場選手数
        Denbun = Denbun & "4,"   'PCS数

        For i = 1 To 8
            If e.背番号リスト(i) <> "" Then
                Denbun = Denbun & e.背番号リスト(i) & ","
                Denbun = Denbun & e.PCS番号リスト(i) & ","
                Denbun = Denbun & CStr(e.点数リスト(i)) & ","
            Else
                'ソロの時はブランクの部分もあるので。。。
                'i = 8
                Denbun = Denbun & "" & ","
                Denbun = Denbun & "" & ","
                Denbun = Denbun & "" & ","

            End If
        Next i

        '減点部分
        For i = 1 To 2
            For r = 1 To 10
                If e.減点点数リスト(i, r) <> 0 Then
                    Denbun = Denbun & e.背番号リスト(i) & ","
                    Denbun = Denbun & r & ","
                    Denbun = Denbun & CStr(e.減点点数リスト(i, r)) & ","

                End If
            Next r
        Next i


        'サーバーとの接続が閉じている時は再接続
        If TCPClient.IsClosed = True Then
            Call ServerConnect()
        End If

        TCPClient.Send(Denbun)

        '送信中ダイアログの表示
        SendDialog.ShowDialog()

    End Sub

    Private Sub Send_SNDTEMP_BR(e As F103_SendDataEventArgs)
        '

        'サーバーへ REQKUBUN送信
        Dim Denbun As String = ""

        Denbun = Denbun & "JS,"
        Denbun = Denbun & "SNDTEMP,"
        Denbun = Denbun & 端末名 & ","
        Denbun = Denbun & "1,"   '全レコード数
        Denbun = Denbun & "1,"   'レコード番号
        Denbun = Denbun & e.区分番号 & ","            '区分番号
        Denbun = Denbun & e.ラウンド番号 & ","        'ラウンド番号
        Denbun = Denbun & e.ジャッジ記号 & ","        'ジャッジ記号
        Denbun = Denbun & e.種目記号 & ","          　'種目記号
        Denbun = Denbun & CStr(e.ヒート番号) & ","   'ヒート番号
        Denbun = Denbun & "2,"   '出場選手数
        Denbun = Denbun & "4,"   'PCS数

        For i = 1 To 8
            If e.背番号リスト(i) <> "" Then
                Denbun = Denbun & e.背番号リスト(i) & ","
                Denbun = Denbun & e.PCS番号リスト(i) & ","
                Denbun = Denbun & CStr(e.点数リスト(i)) & ","
            Else
                Denbun = Denbun & "" & ","
                Denbun = Denbun & "" & ","
                Denbun = Denbun & "" & ","

                'ソロの時はブランクの部分もあるので。。。
                ' i = 8
            End If

        Next i


        '減点部分
        For i = 1 To 8
            For r = 1 To 10
                If e.減点点数リスト(i, r) <> 0 Then
                    Denbun = Denbun & e.背番号リスト(i) & ","
                    Denbun = Denbun & r & ","
                    Denbun = Denbun & CStr(e.減点点数リスト(i, r)) & ","

                End If
            Next r
        Next i

        'サーバーとの接続が閉じている時は再接続
        If TCPClient.IsClosed = True Then
            Call ServerConnect()
        End If

        TCPClient.Send(Denbun)


    End Sub

    Private Sub Send_SNDRESLT_BR2(e As S_採点結果_BR2_J)


        'ダイアログを作成して
        SendDialog = New SendDialog

        SendDialog.LB_Msg.Text = "送信中"

        SendDialog.Update()

        ' タイマーの初期化
        Timer_sendTimeout.Enabled = True
        ' ms単位なので 10*1000 を代入
        Timer_sendTimeout.Interval = 10 * 1000  'Timeoutは10秒
        ' フラグを初期化
        TimeoutFlag = False

        'サーバーへ REQKUBUN送信
        Dim Denbun As String = ""

        Denbun = Denbun & "JS,"
        Denbun = Denbun & "SNDRESLT_BR2_J,"
        Denbun = Denbun & 端末名 & ","
        Denbun = Denbun & "1,"   '全レコード数
        Denbun = Denbun & "1,"   'レコード番号
        Denbun = Denbun & e.Get_JSON文字列.Replace(Environment.NewLine, "")


        'サーバーとの接続が閉じている時は再接続
        If TCPClient.IsClosed = True Then
            Call ServerConnect()
        End If

        TCPClient.Send(Denbun)

        '送信中ダイアログの表示
        SendDialog.ShowDialog()


    End Sub

    Private Sub Send_SNDTEMP_BR2(e As S_採点結果_BR2_J)


        'サーバーへ REQKUBUN送信
        Dim Denbun As String = ""

        Denbun = Denbun & "JS,"
        Denbun = Denbun & "SNDTEMP_BR2_J,"
        Denbun = Denbun & 端末名 & ","
        Denbun = Denbun & "1,"   '全レコード数
        Denbun = Denbun & "1,"   'レコード番号
        Denbun = Denbun & e.Get_JSON文字列.Replace(Environment.NewLine, "")



        'サーバーとの接続が閉じている時は再接続
        If TCPClient.IsClosed = True Then
            Call ServerConnect()
        End If

        TCPClient.Send(Denbun)

    End Sub



    Private Sub Send_REQTIMSTART(e As F102_SendDataEventArgs)
        '

        'サーバーへ REQTIMSTART送信
        Dim Denbun As String = ""

        Denbun = Denbun & "JS,"
        Denbun = Denbun & "REQTIMSTART,"
        Denbun = Denbun & 端末名 & ","
        Denbun = Denbun & "1,"   '全レコード数
        Denbun = Denbun & "1,"   'レコード番号
        Denbun = Denbun & e.区分番号 & ","            '区分番号
        Denbun = Denbun & e.ラウンド番号 & ","        'ラウンド番号
        Denbun = Denbun & e.種目記号 & ","          　'種目記号
        Denbun = Denbun & CStr(e.ヒート番号) & ","   'ヒート番号
        Denbun = Denbun & e.タイマカテゴリ & ","   '
        Denbun = Denbun & e.カウントダウン時間      '


        'サーバーとの接続が閉じている時は再接続
        If TCPClient.IsClosed = True Then
            Call ServerConnect()
        End If

        TCPClient.Send(Denbun)

    End Sub

    '減点確認中通知
    Private Sub Send_REDUCTION(e As F102_SendDataEventArgs)
        '

        'サーバーへ REDUCTION送信
        Dim Denbun As String = ""

        Denbun = Denbun & "JS,"
        Denbun = Denbun & "REDUCTION,"
        Denbun = Denbun & 端末名 & ","
        Denbun = Denbun & "1,"   '全レコード数
        Denbun = Denbun & "1,"   'レコード番号
        Denbun = Denbun & e.区分番号 & ","            '区分番号
        Denbun = Denbun & e.ラウンド番号 & ","        'ラウンド番号
        Denbun = Denbun & e.種目記号 & ","          　'種目記号
        Denbun = Denbun & CStr(e.ヒート番号) & ","   'ヒート番号
        Denbun = Denbun & e.減点確認中     '


        'サーバーとの接続が閉じている時は再接続
        If TCPClient.IsClosed = True Then
            Call ServerConnect()
        End If

        TCPClient.Send(Denbun)

    End Sub

    'ブックマーク一覧の要求
    Private Sub SEND_REQBMLIST(e As F102_SendDataEventArgs)


        'サーバーへ REDUCTION送信
        Dim Denbun As String = ""

        Denbun = Denbun & "JS,"
        Denbun = Denbun & "REQBMLIST,"
        Denbun = Denbun & 端末名 & ","
        Denbun = Denbun & "1,"   '全レコード数
        Denbun = Denbun & "1,"   'レコード番号
        Denbun = Denbun & e.区分番号 & ","            '区分番号
        Denbun = Denbun & e.ラウンド番号 & ","        'ラウンド番号
        Denbun = Denbun & e.種目記号 & ","          　'種目記号
        Denbun = Denbun & CStr(e.ヒート番号) & ","   'ヒート番号


        'サーバーとの接続が閉じている時は再接続
        If TCPClient.IsClosed = True Then
            Call ServerConnect()
        End If

        TCPClient.Send(Denbun)

    End Sub


    'HELP通知
    Private Sub Send_REQHELP_101(e As F101_SendDataEventArgs)
        '

        'サーバーへ REQHELP送信
        Dim Denbun As String = ""

        Denbun = Denbun & "JS,"
        Denbun = Denbun & "REQHELP,"
        Denbun = Denbun & 端末名 & ","
        Denbun = Denbun & "1,"   '全レコード数
        Denbun = Denbun & "1,"   'レコード番号
        Denbun = Denbun & e.区分番号 & ","            '区分番号
        Denbun = Denbun & e.ラウンド番号 & ","        'ラウンド番号
        Denbun = Denbun & e.ジャッジ記号 & ","        'ジャッジ番号
        Denbun = Denbun & e.種目記号 & ","          　'種目記号
        Denbun = Denbun & CStr(e.ヒート番号) & ","   'ヒート番号
        Denbun = Denbun & e.HELP   '


        'サーバーとの接続が閉じている時は再接続
        If TCPClient.IsClosed = True Then
            Call ServerConnect()
        End If

        TCPClient.Send(Denbun)

    End Sub

    'HELP通知
    Private Sub Send_REQHELP_102(e As F102_SendDataEventArgs)
        '

        'サーバーへ REQHELP送信
        Dim Denbun As String = ""

        Denbun = Denbun & "JS,"
        Denbun = Denbun & "REQHELP,"
        Denbun = Denbun & 端末名 & ","
        Denbun = Denbun & "1,"   '全レコード数
        Denbun = Denbun & "1,"   'レコード番号
        Denbun = Denbun & e.区分番号 & ","            '区分番号
        Denbun = Denbun & e.ラウンド番号 & ","        'ラウンド番号
        Denbun = Denbun & e.ジャッジ記号 & ","        'ジャッジ番号
        Denbun = Denbun & e.種目記号 & ","          　'種目記号
        Denbun = Denbun & CStr(e.ヒート番号) & ","   'ヒート番号
        Denbun = Denbun & e.HELP   '


        'サーバーとの接続が閉じている時は再接続
        If TCPClient.IsClosed = True Then
            Call ServerConnect()
        End If

        TCPClient.Send(Denbun)

    End Sub

    'HELP通知
    Private Sub Send_REQHELP_103(e As F103_SendDataEventArgs)
        '

        'サーバーへ REQHELP送信
        Dim Denbun As String = ""

        Denbun = Denbun & "JS,"
        Denbun = Denbun & "REQHELP,"
        Denbun = Denbun & 端末名 & ","
        Denbun = Denbun & "1,"   '全レコード数
        Denbun = Denbun & "1,"   'レコード番号
        Denbun = Denbun & e.区分番号 & ","            '区分番号
        Denbun = Denbun & e.ラウンド番号 & ","        'ラウンド番号
        Denbun = Denbun & e.ジャッジ記号 & ","        'ジャッジ番号
        Denbun = Denbun & e.種目記号 & ","          　'種目記号
        Denbun = Denbun & CStr(e.ヒート番号) & ","   'ヒート番号
        Denbun = Denbun & e.HELP   '


        'サーバーとの接続が閉じている時は再接続
        If TCPClient.IsClosed = True Then
            Call ServerConnect()
        End If

        TCPClient.Send(Denbun)

    End Sub

    Private Sub Send_REQHELP_1032(e As S_採点結果_BR2_J)
        '

        'サーバーへ REQHELP送信
        Dim Denbun As String = ""

        Denbun = Denbun & "JS,"
        Denbun = Denbun & "REQHELP,"
        Denbun = Denbun & 端末名 & ","
        Denbun = Denbun & "1,"   '全レコード数
        Denbun = Denbun & "1,"   'レコード番号
        Denbun = Denbun & e.区分番号 & ","            '区分番号
        Denbun = Denbun & e.ラウンド番号 & ","        'ラウンド番号
        Denbun = Denbun & e.ジャッジ記号 & ","        'ジャッジ番号
        Denbun = Denbun & e.種目記号 & ","          　'種目記号
        Denbun = Denbun & CStr(e.ヒート番号) & ","   'ヒート番号
        Denbun = Denbun & e.HELP   '


        'サーバーとの接続が閉じている時は再接続
        If TCPClient.IsClosed = True Then
            Call ServerConnect()
        End If

        TCPClient.Send(Denbun)

    End Sub




    '''  サーバーへSNDRESLT_J(JSON)を送信
    '''
    Private Sub Send_SNDRESLT_J(e As S_採点結果_J)
        '

        'ダイアログを作成して
        SendDialog = New SendDialog

        SendDialog.LB_Msg.Text = "送信中"

        SendDialog.Update()

        ' タイマーの初期化
        Timer_sendTimeout.Enabled = True
        ' ms単位なので 10*1000 を代入
        Timer_sendTimeout.Interval = 10 * 1000  'Timeoutは10秒
        ' フラグを初期化
        TimeoutFlag = False

        'サーバーへ REQKUBUN送信
        Dim Denbun As String = ""

        Denbun = Denbun & "JS,"
        Denbun = Denbun & "SNDRESLT_J,"
        Denbun = Denbun & 端末名 & ","
        Denbun = Denbun & "1,"   '全レコード数
        Denbun = Denbun & "1,"   'レコード番号
        Denbun = Denbun & e.Get_JSON文字列.Replace(Environment.NewLine, "")


        'サーバーとの接続が閉じている時は再接続
        If TCPClient.IsClosed = True Then
            Call ServerConnect()
        End If

        TCPClient.Send(Denbun)

        '送信中ダイアログの表示
        SendDialog.ShowDialog()

    End Sub

    Private Sub Send_SNDTEMP_J(e As S_採点結果_J)
        '

        'サーバーへ REQKUBUN送信
        Dim Denbun As String = ""

        Denbun = Denbun & "JS,"
        Denbun = Denbun & "SNDTEMP_J,"
        Denbun = Denbun & 端末名 & ","
        Denbun = Denbun & "1,"   '全レコード数
        Denbun = Denbun & "1,"   'レコード番号
        Denbun = Denbun & e.Get_JSON文字列.Replace(Environment.NewLine, "")



        'サーバーとの接続が閉じている時は再接続
        If TCPClient.IsClosed = True Then
            Call ServerConnect()
        End If

        TCPClient.Send(Denbun)


    End Sub




    '''  サーバーへSNDRESLT_V2_J(JSON)を送信
    '''
    Private Sub Send_SNDRESLT_V2_J(e As S_採点結果_V2_J)
        '

        'ダイアログを作成して
        SendDialog = New SendDialog

        SendDialog.LB_Msg.Text = "送信中"

        SendDialog.Update()

        ' タイマーの初期化
        Timer_sendTimeout.Enabled = True
        ' ms単位なので 10*1000 を代入
        Timer_sendTimeout.Interval = 10 * 1000  'Timeoutは10秒
        ' フラグを初期化
        TimeoutFlag = False

        'サーバーへ REQKUBUN送信
        Dim Denbun As String = ""

        Denbun = Denbun & "JS,"
        Denbun = Denbun & "SNDRESLT_V2_J,"
        Denbun = Denbun & 端末名 & ","
        Denbun = Denbun & "1,"   '全レコード数
        Denbun = Denbun & "1,"   'レコード番号
        Denbun = Denbun & e.Get_JSON文字列.Replace(Environment.NewLine, "")


        'サーバーとの接続が閉じている時は再接続
        If TCPClient.IsClosed = True Then
            Call ServerConnect()
        End If

        TCPClient.Send(Denbun)

        '送信中ダイアログの表示
        SendDialog.ShowDialog()

    End Sub

    Private Sub Send_SNDTEMP_V2_J(e As S_採点結果_V2_J)
        '

        'サーバーへ REQKUBUN送信
        Dim Denbun As String = ""

        Denbun = Denbun & "JS,"
        Denbun = Denbun & "SNDTEMP_V2_J,"
        Denbun = Denbun & 端末名 & ","
        Denbun = Denbun & "1,"   '全レコード数
        Denbun = Denbun & "1,"   'レコード番号
        Denbun = Denbun & e.Get_JSON文字列.Replace(Environment.NewLine, "")



        'サーバーとの接続が閉じている時は再接続
        If TCPClient.IsClosed = True Then
            Call ServerConnect()
        End If

        TCPClient.Send(Denbun)


    End Sub




    ''' Recconectボタンの押下
    '''
    Private Sub PB_Reconnect_Click(sender As Object, e As EventArgs) Handles PB_Reconnect.Click

        'サーバーへの接続
        Dim rc As Integer
        rc = ServerConnect()

        'サーバーへ REQKUBUN　要求
        If rc = 0 Then

            Send_REQKUBUN(False)


        End If


    End Sub


    ''' F011_ジャッジ選択画面の表示
    ''' 
    Private Sub F011_ジャッジ選択画面の表示(Denbun As Denbun_C)

        If F011_i Is Nothing Then

        Else
            '既に存在している場合は一旦消す

            If システム設定.テストモード = True Then
                'テストモードの時は、存在していても何もしない。
                If T1032_i IsNot Nothing Then

                    Exit Sub
                End If

            End If

                F011_画面クローズ()
            'F011_i.Dispose()
            'F011_i = Nothing
        End If

        '既に画面が存在している場合は、何もしない
        F011_Judge選択画面 = New F011_Judge選択画面
        F011_Judge選択画面.初期化(Denbun)

        '既存画面をセット
        F011_i = F011_Judge選択画面


        '自分を非表示にして
        Invoke(New CloseMe(AddressOf DoCloseMe))


        '子画面を表示する
        Invoke(New F011_d(AddressOf F011_表示))

    End Sub

    Delegate Sub F011_d()
    Private Sub F011_表示()
        F011_Judge選択画面.Show()
        F011_Judge選択画面.Refresh()
    End Sub


    Private Sub F011_画面クローズ()

        '子画面を表示する
        Invoke(New F011_Close(AddressOf F011_閉じる))

    End Sub

    Delegate Sub F011_Close()
    Private Sub F011_閉じる()

        F011_i.Dispose()
        F011_i = Nothing

    End Sub





    ''' F021_区分選択画面の表示
    '''
    Private Sub F021_区分選択画面の表示(Denbun As Denbun_C, Judge_kigou As String)

        If F021_i Is Nothing Then

        Else
            '既に存在している場合は一旦消す
            F021_i.Dispose()
            F021_i = Nothing
        End If


        F021_区分選択画面 = New F021_区分選択画面
        F021_区分選択画面.初期化(Denbun, Judge_kigou)

        '既存画面をセット
        F021_i = F021_区分選択画面

        'F011を非表示にして
        If F011_i IsNot Nothing Then
            F011_i.Invoke(New DisposeMe(AddressOf F011_i.DoDisposeMe))
        End If
        '自分を非表示にして
        ' Invoke(New CloseMe(AddressOf DoCloseMe))

        '子画面を表示する
        'F021_区分選択画面.ShowDialog()
        Invoke(New F021_d(AddressOf F021_表示))

    End Sub

    Delegate Sub F021_d()
    Private Sub F021_表示()
        F021_区分選択画面.Show()
        F021_区分選択画面.Refresh()
    End Sub


    ''' F101_AJSジャッジ画面の表示
    ''' 
    Private Sub F101_AJSジャッジ画面の表示(Denbun As Denbun_C)

        '既に画面が存在している場合は、何もしない
        F101_AJSジャッジ画面 = New F101_AJSジャッジ画面
        F101_AJSジャッジ画面.初期化(Denbun)

        'F021を非表示にして
        If F021_i Is Nothing Then

        Else
            Try
                F021_i.Invoke(New DisposeMe(AddressOf F021_i.DoDisposeMe))
                F021_i = Nothing

            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
        End If


        '既存F101画面がある時は消す
        If F101_i Is Nothing Then

        Else
            Try
                '既に存在している場合は一旦消す
                F101_i.Invoke(New DisposeMe(AddressOf F101_i.DoDisposeMe))
                'F101_i.Dispose()

            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
            F101_i = Nothing
        End If


        '既存画面をセット
        F101_i = F101_AJSジャッジ画面



        '子画面を表示する
        Invoke(New F101_d(AddressOf F101_表示))

    End Sub

    Delegate Sub F101_d()
    Private Sub F101_表示()

        F101_i.Show()
        F101_i.Refresh()

    End Sub



    ''' F102_AJS減点画面の表示
    ''' 
    Private Sub F102_AJS減点画面の表示(Denbun As Denbun_C)

        '既に画面が存在している場合は、何もしない
        F102_AJS減点画面 = New F102_AJS減点画面
        F102_AJS減点画面.初期化(Denbun)

        'F021を非表示にして
        If F021_i Is Nothing Then

        Else
            Try
                F021_i.Invoke(New DisposeMe(AddressOf F021_i.DoDisposeMe))
                F021_i = Nothing

            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
        End If


        '既存F102画面がある時は消す
        If F102_i Is Nothing Then

        Else
            Try
                '既に存在している場合は一旦消す
                F102_i.Invoke(New DisposeMe(AddressOf F102_i.DoDisposeMe))


            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
            F102_i = Nothing
        End If


        '既存画面をセット
        F102_i = F102_AJS減点画面



        '子画面を表示する
        Invoke(New F101_d(AddressOf F102_表示))

    End Sub

    Delegate Sub F102_d()
    Private Sub F102_表示()

        F102_i.Show()
        F102_i.Refresh()

    End Sub



    ''' F103_BRジャッジ画面の表示
    ''' 
    Private Sub F103_BRジャッジ画面の表示(Denbun As Denbun_C)

        '既に画面が存在している場合は、何もしない
        F103_BRジャッジ画面 = New F103_BRジャッジ画面
        F103_BRジャッジ画面.初期化(Denbun)

        'F021を非表示にして
        If F021_i Is Nothing Then

        Else
            Try
                F021_i.Invoke(New DisposeMe(AddressOf F021_i.DoDisposeMe))
                F021_i = Nothing

            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
        End If


        '既存F103画面がある時は消す
        If F103_i Is Nothing Then

        Else
            Try
                '既に存在している場合は一旦消す
                F103_i.Invoke(New DisposeMe(AddressOf F103_i.DoDisposeMe))

            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
            F103_i = Nothing
        End If


        '既存画面をセット
        F103_i = F103_BRジャッジ画面



        '子画面を表示する
        Invoke(New F103_d(AddressOf F103_表示))

    End Sub

    Delegate Sub F103_d()
    Private Sub F103_表示()

        F103_i.Show()
        F103_i.Refresh()

    End Sub


    ''' F1032_BRジャッジ画面 Ver2 の表示
    ''' 
    Private Sub F1032_BRジャッジ画面の表示(S_採点結果_BR2_J As S_採点結果_BR2_J)

        '既に画面が存在している場合は、何もしない
        F1032_BRジャッジ画面02 = New F1032_BRジャッジ画面02
        F1032_BRジャッジ画面02.初期化(S_採点結果_BR2_J, システム設定.右赤モード)

        'F021を非表示にして
        If F021_i Is Nothing Then

        Else
            Try
                F021_i.Invoke(New DisposeMe(AddressOf F021_i.DoDisposeMe))
                F021_i = Nothing

            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
        End If


        '既存F1032画面がある時は消す
        If F1032_i Is Nothing Then

        Else
            Try
                '既に存在している場合は一旦消す
                F1032_i.Invoke(New DisposeMe(AddressOf F1032_i.DoDisposeMe))

            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
            F1032_i = Nothing
        End If


        '既存画面をセット
        F1032_i = F1032_BRジャッジ画面02



        '子画面を表示する
        Invoke(New F1032_d(AddressOf F1032_表示))

    End Sub

    Delegate Sub F1032_d()
    Private Sub F1032_表示()

        F1032_i.Show()
        F1032_i.Refresh()

    End Sub





    ''' F104_BRジャッジ画面V3 の表示
    ''' 
    <STAThread()>
    Private Sub F104_BRジャッジ画面V3の表示(S_採点結果_BR2_J As S_採点結果_BR2_J)



        '既に画面が存在している場合は、何もしない
        F104_BRジャッジ画面V3 = New F104_BRジャッジ画面V3

        F104_BRジャッジ画面V3.初期化(S_採点結果_BR2_J, システム設定.右赤モード)

        'F021を非表示にして
        If F021_i Is Nothing Then

        Else
            Try
                F021_i.Invoke(New DisposeMe(AddressOf F021_i.DoDisposeMe))
                F021_i = Nothing

            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
        End If


        '既存F104画面がある時は消す
        If F104_i Is Nothing Then

        Else
            Try
                '既に存在している場合は一旦消す
                F104_i.Invoke(New DisposeMe(AddressOf F104_i.DoDisposeMe))

            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
            F104_i = Nothing
        End If


        '既存画面をセット
        F104_i = F104_BRジャッジ画面V3


        '子画面を表示する
        Invoke(New F104_d(AddressOf F104_表示))

    End Sub

    Delegate Sub F104_d()
    Private Sub F104_表示()

        F104_i.Show()
        ' F104_i.Refresh()

    End Sub




    ''' T1032 ブレイキンテストモード画面の表示
    ''' 

    Private Sub T1032_BRジャッジ画面の表示(S_採点結果_BR2_J As S_採点結果_BR2_J)

        '既に画面が存在している場合は、何もしない
        T1032_BRジャッジ画面 = New T1032_BRテスト画面
        T1032_BRジャッジ画面.初期化(S_採点結果_BR2_J)

        'F021を非表示にして
        If F021_i Is Nothing Then

        Else
            Try
                F021_i.Invoke(New DisposeMe(AddressOf F021_i.DoDisposeMe))
                F021_i = Nothing

            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
        End If


        '既存T1032画面がある時は消す
        If T1032_i Is Nothing Then

        Else
            Try
                '既に存在している場合は一旦消す
                T1032_i.Invoke(New DisposeMe(AddressOf T1032_i.DoDisposeMe))

            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
            T1032_i = Nothing
        End If


        '既存画面をセット
        T1032_i = T1032_BRジャッジ画面



        '子画面を表示する
        Invoke(New T1032_d(AddressOf T1032_表示))

    End Sub

    Delegate Sub T1032_d()
    Private Sub T1032_表示()

        T1032_i.Show()
        T1032_i.Refresh()

    End Sub




    ''' F105_BRジャッジ画面 プレセレクション の表示
    ''' 
    <STAThread()>
    Private Sub F105_BRジャッジ画面PREの表示(S_採点結果_J As S_採点結果_J)



        '既に画面が存在している場合は、何もしない
        F105_BRジャッジ画面PRE = New F105_BRジャッジ画面Preselection

        F105_BRジャッジ画面PRE.初期化(S_採点結果_J)

        'F021を非表示にして
        If F021_i Is Nothing Then

        Else
            Try
                F021_i.Invoke(New DisposeMe(AddressOf F021_i.DoDisposeMe))
                F021_i = Nothing

            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
        End If


        '既存F105画面がある時は消す
        If F105_i Is Nothing Then

        Else
            Try
                '既に存在している場合は一旦消す
                F105_i.Invoke(New DisposeMe(AddressOf F105_i.DoDisposeMe))

            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
            F105_i = Nothing
        End If


        '既存画面をセット
        F105_i = F105_BRジャッジ画面PRE


        '子画面を表示する
        Invoke(New F105_d(AddressOf F105_表示))

    End Sub

    Delegate Sub F105_d()
    Private Sub F105_表示()

        F105_i.Show()
        ' F104_i.Refresh()

    End Sub






    ''' F111_PDJジャッジ画面 の表示
    ''' 
    <STAThread()>
    Private Sub F111_PDJジャッジ画面の表示(S_採点結果_J As S_採点結果_V2_J)



        '既に画面が存在している場合は、何もしない
        F111_PDJジャッジ画面 = New F111_PDJジャッジ画面

        F111_PDJジャッジ画面.初期化(S_採点結果_J)

        'F021を非表示にして
        If F021_i Is Nothing Then

        Else
            Try
                F021_i.Invoke(New DisposeMe(AddressOf F021_i.DoDisposeMe))
                F021_i = Nothing

            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
        End If


        '既存F111画面がある時は消す
        If F111_i Is Nothing Then

        Else
            Try
                '既に存在している場合は一旦消す
                F111_i.Invoke(New DisposeMe(AddressOf F111_i.DoDisposeMe))

            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
            F111_i = Nothing
        End If


        '既存画面をセット
        F111_i = F111_PDJジャッジ画面


        '子画面を表示する
        Invoke(New F111_d(AddressOf F111_表示))

    End Sub

    Delegate Sub F111_d()
    Private Sub F111_表示()

        F111_i.Show()

    End Sub


    ''' F111A_PDJジャッジ画面 の表示

    Private Sub F111A_PDJジャッジ画面の表示(S_採点結果_J As S_採点結果_V2_J)



        '既に画面が存在している場合は、何もしない
        F111A_PDJジャッジ画面 = New F111A_PDJジャッジ画面

        F111A_PDJジャッジ画面.初期化(S_採点結果_J)

        'F021を非表示にして
        If F021_i Is Nothing Then

        Else
            Try
                F021_i.Invoke(New DisposeMe(AddressOf F021_i.DoDisposeMe))
                F021_i = Nothing

            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
        End If


        '既存F111画面がある時は消す
        If F111A_i Is Nothing Then

        Else
            Try
                '既に存在している場合は一旦消す
                F111A_i.Invoke(New DisposeMe(AddressOf F111A_i.DoDisposeMe))

            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
            F111A_i = Nothing
        End If


        '既存画面をセット
        F111A_i = F111A_PDJジャッジ画面


        '子画面を表示する
        Invoke(New F111A_d(AddressOf F111A_表示))

    End Sub

    Delegate Sub F111A_d()
    Private Sub F111A_表示()

        F111A_i.Show()

    End Sub




    ''' F112_PDJ減点画面 の表示
    ''' 
    <STAThread()>
    Private Sub F112_PDJ減点画面の表示(S_採点結果_J As S_採点結果_V2_J)



        '既に画面が存在している場合は、何もしない
        F112_PDJ減点画面 = New F112_PDJ減点画面

        F112_PDJ減点画面.初期化(S_採点結果_J)

        'F021を非表示にして
        If F021_i Is Nothing Then

        Else
            Try
                F021_i.Invoke(New DisposeMe(AddressOf F021_i.DoDisposeMe))
                F021_i = Nothing

            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
        End If


        '既存F112画面がある時は消す
        If F112_i Is Nothing Then

        Else
            Try
                '既に存在している場合は一旦消す
                F112_i.Invoke(New DisposeMe(AddressOf F112_i.DoDisposeMe))

            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
            F112_i = Nothing
        End If


        '既存画面をセット
        F112_i = F112_PDJ減点画面


        '子画面を表示する
        Invoke(New F112_d(AddressOf F112_表示))

    End Sub

    Delegate Sub F112_d()
    Private Sub F112_表示()

        F112_i.Show()

    End Sub






    ''' F113_PDJ技術画面 の表示
    ''' 
    <STAThread()>
    Private Sub F113_PDJ技術画面の表示(S_採点結果_J As S_採点結果_V2_J)



        '既に画面が存在している場合は、何もしない
        F113_PDJ技術画面 = New F113_PDJ技術画面

        F113_PDJ技術画面.初期化(S_採点結果_J)

        'F021を非表示にして
        If F021_i Is Nothing Then

        Else
            Try
                F021_i.Invoke(New DisposeMe(AddressOf F021_i.DoDisposeMe))
                F021_i = Nothing

            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
        End If


        '既存F113がある時は消す
        If F113_i Is Nothing Then

        Else
            Try
                '既に存在している場合は一旦消す
                F113_i.Invoke(New DisposeMe(AddressOf F113_i.DoDisposeMe))

            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
            F113_i = Nothing
        End If


        '既存画面をセット
        F113_i = F113_PDJ技術画面


        '子画面を表示する
        Invoke(New F113_d(AddressOf F113_表示))

    End Sub

    Delegate Sub F113_d()
    Private Sub F113_表示()

        F113_i.Show()

    End Sub







    ''' F102_BM画面の表示
    ''' 
    Private Sub F102BM_ブックマーク画面の表示(Denbun As String)

        '既に画面が存在している場合は、何もしない
        F102BM_ブックマーク画面 = New F102BM_ブックマーク確認
        F102BM_ブックマーク画面.設定(Denbun)


        '既存F102BM画面がある時は消す
        If F102BM_i Is Nothing Then

        Else
            Try
                '既に存在している場合は一旦消す
                F102BM_i.Invoke(New DisposeMe(AddressOf F102BM_i.DoDisposeMe))

            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
            F102BM_i = Nothing
        End If


        '既存画面をセット
        F102BM_i = F102BM_ブックマーク画面



        '子画面を表示する
        Invoke(New F102BM_d(AddressOf F102BM_表示))

    End Sub

    Delegate Sub F102BM_d()
    Private Sub F102BM_表示()

        F102BM_i.Show()
        F102BM_i.Refresh()

    End Sub


    ''' F102でブックマーク有の場合、減点確認中の背景の色を変える
    ''' 
    Private Sub ブックマーク有り通知()

        Invoke(New F102_色変更(AddressOf F102_色変更メソッド))

    End Sub

    Delegate Sub F102_色変更()

    Private Sub F102_色変更メソッド()
        F102_i.ブックマーク有色変更()

    End Sub


    '=======F201 _チェック法画面

    Private Sub F201_チェック法画面の表示(S_採点結果_J As S_採点結果_J)

        '既に画面が存在している場合は、何もしない
        F201_チェック法画面 = New F201_チェック法画面
        F201_チェック法画面.初期化(S_採点結果_J)

        'F021を非表示にして
        If F021_i Is Nothing Then

        Else
            Try
                F021_i.Invoke(New DisposeMe(AddressOf F021_i.DoDisposeMe))
                F021_i = Nothing

            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
        End If


        '既存F201画面がある時は消す
        If F201_i Is Nothing Then

        Else
            Try
                '既に存在している場合は一旦消す
                F201_i.Invoke(New DisposeMe(AddressOf F201_i.DoDisposeMe))
                'F201_i.Dispose()

            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
            F201_i = Nothing
        End If


        '既存画面をセット
        F201_i = F201_チェック法画面



        '子画面を表示する
        Invoke(New F201_d(AddressOf F201_表示))

    End Sub

    Delegate Sub F201_d()
    Private Sub F201_表示()

        F201_i.Show()
        F201_i.Refresh()

    End Sub

    '=======F211 _順位法法画面

    Private Sub F211_順位法画面の表示(S_採点結果_J As S_採点結果_J)

        '既に画面が存在している場合は、何もしない
        F211_順位法画面 = New F211_順位法画面1
        F211_順位法画面.初期化(S_採点結果_J)

        'F021を非表示にして
        If F021_i Is Nothing Then

        Else
            Try
                F021_i.Invoke(New DisposeMe(AddressOf F021_i.DoDisposeMe))
                F021_i = Nothing

            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
        End If


        '既存F211画面がある時は消す
        If F211_i Is Nothing Then

        Else
            Try
                '既に存在している場合は一旦消す
                F211_i.Invoke(New DisposeMe(AddressOf F211_i.DoDisposeMe))
                'F211_i.Dispose()

            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
            F211_i = Nothing
        End If


        '既存画面をセット
        F211_i = F211_順位法画面



        '子画面を表示する
        Invoke(New F211_d(AddressOf F211_表示))

    End Sub

    Delegate Sub F211_d()
    Private Sub F211_表示()

        F211_i.Show()
        F211_i.Refresh()

    End Sub


    '********  Delegate メソッド **********************
    Delegate Sub CloseMe()

    ''' Main画面を非表示にする
    '''  
    Sub DoCloseMe()
        Me.Visible = False
        Me.Enabled = False

    End Sub

    Delegate Sub DisposeMe()

    ''' Main画面をDisposeにする
    '''  
    Sub DoDisposeMe()
        Me.Dispose()
    End Sub


    Delegate Sub CloseDialog()

    ''' SendDialogを閉じる
    '''  
    Sub DoCloseDialog()
        'SendDialog.closewindows()
        'ウィンドウハンドルが作成されていない時に強制的にさくせいするためのおまじない
        If SendDialog.Visible = True Then
            Dim h As Integer = SendDialog.Handle.ToInt32

            SendDialog.Invoke(New DisposeMe(AddressOf SendDialog.DoDisposeMe))
        End If

        'SendDialog.Dispose()
    End Sub







    '********* イベント *****************************

    ''' サーバーからデータを受信した時
    '''
    Private Sub server_ReceivedData(ByVal sender As Object, ByVal e As ReceivedDataEventArgs) Handles TCPClient.ReceivedData
        'Dim str As String = e.Client.RemoteEndPoint.Address.ToString() + " > " + e.ReceivedString
        Dim str As String = e.ReceivedString

        'MsgBox(str)


        If str.Split(",")(4) = 1 Then
            '最初のレコードの時
            Denbun = New Denbun_C
        End If

        '電文セット
        Denbun.AddMsg(str)

        If str.Split(",")(3) = str.Split(",")(4) Then   '全レコードと受信レコード番号が一致したとき

            If SendDialog Is Nothing Then

            Else
                TimeoutFlag = True
                Timer_sendTimeout.Enabled = False

                Invoke(New CloseDialog(AddressOf DoCloseDialog))

            End If

            Select Case str.Split(",")(1)
                Case "ANSKUBUN"
                    F011_ジャッジ選択画面の表示(Denbun)

                Case "ANSHEAT"


                    If Strings.Left(str.Split(",")(9), 3) = "BJS" Then
                        'ブレイキンの時
                        F103_BRジャッジ画面の表示(Denbun)


                    Else
                        'それ以外 AJS30J 等の時

                        If str.Split(",")(12) = "ジャッジ" Then
                            F101_AJSジャッジ画面の表示(Denbun)
                        ElseIf str.Split(",")(12) = "減点" Then
                            F102_AJS減点画面の表示(Denbun)

                        End If
                    End If


                Case "ANSHEAT_J"


                    If Denbun.S_採点結果_J.採点方式 = "チェック法" Then
                        F201_チェック法画面の表示（Denbun.S_採点結果_J）
                    ElseIf Denbun.S_採点結果_J.採点方式 = "順位法" Then
                        F211_順位法画面の表示(Denbun.S_採点結果_J)

                    ElseIf Strings.Left(Denbun.S_採点結果_J.採点方式, 4) = "BJPR" Then
                        'ブレイキンプレセレクション

                        F105_BRジャッジ画面PREの表示(Denbun.S_採点結果_J)

                    End If

                Case "ANSHEAT_V2_J"

                    If Strings.Left(Denbun.S_採点結果_V2_J.採点方式, 3) = "PDJ" Then

                        If Denbun.S_採点結果_V2_J.ジャッジタイプ = "J" Then

                            If Strings.Left(Denbun.S_採点結果_V2_J.採点方式, 4) = "PDJ2" Then

                                F111_PDJジャッジ画面の表示(Denbun.S_採点結果_V2_J)

                            Else

                                F111A_PDJジャッジ画面の表示(Denbun.S_採点結果_V2_J)

                            End If


                        ElseIf Denbun.S_採点結果_V2_J.ジャッジタイプ = "R" Then

                                F112_PDJ減点画面の表示(Denbun.S_採点結果_V2_J)

                            ElseIf Denbun.S_採点結果_V2_J.ジャッジタイプ = "T" Then

                                F113_PDJ技術画面の表示(Denbun.S_採点結果_V2_J)

                        End If



                    End If


                Case "ANSHEAT_BR2_J"

                    Try

                        If システム設定.テストモード = True Then

                            If Strings.Left(Denbun.S_採点結果_BR2_J.採点方式, 4) = "BJS2" Then
                                'BR Ver2の時
                                T1032_BRジャッジ画面の表示(Denbun.S_採点結果_BR2_J)



                            End If



                        Else

                            If Strings.Left(Denbun.S_採点結果_BR2_J.採点方式, 4) = "BJS2" Then
                                'BR Ver2の時
                                F1032_BRジャッジ画面の表示(Denbun.S_採点結果_BR2_J)

                            ElseIf Strings.Left(Denbun.S_採点結果_BR2_J.採点方式, 4) = "BJS3" Then
                                'BR Ver3の時
                                F104_BRジャッジ画面V3の表示(Denbun.S_採点結果_BR2_J)

                            End If


                        End If



                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try



                Case "TIMSTART"

                    If F101_i IsNot Nothing Then
                        F101_i.タイマー更新(str.Split(",")(9), str.Split(",")(10))
                    End If
                    If F102_i IsNot Nothing Then
                        F102_i.タイマー更新(str.Split(",")(9), str.Split(",")(10))
                    End If
                    If F103_i IsNot Nothing Then
                        F103_i.タイマー更新(str.Split(",")(9), str.Split(",")(10))
                    End If
                    If F1032_i IsNot Nothing Then
                        F1032_i.タイマー更新(str.Split(",")(9), str.Split(",")(10))
                    End If
                    If F104_i IsNot Nothing Then
                        F104_i.タイマー更新(str.Split(",")(9), str.Split(",")(10))
                    End If
                    If F105_i IsNot Nothing Then
                        F105_i.タイマー更新(str.Split(",")(9), str.Split(",")(10))
                    End If
                    If F111_i IsNot Nothing Then
                        F111_i.タイマー更新(str.Split(",")(9), str.Split(",")(10))
                    End If
                    If F111A_i IsNot Nothing Then
                        F111A_i.タイマー更新(str.Split(",")(9), str.Split(",")(10))
                    End If
                    If F112_i IsNot Nothing Then
                        F112_i.タイマー更新(str.Split(",")(9), str.Split(",")(10))
                    End If
                    If F113_i IsNot Nothing Then
                        F113_i.タイマー更新(str.Split(",")(9), str.Split(",")(10))
                    End If

                    If F201_i IsNot Nothing Then
                        F201_i.タイマー更新(str.Split(",")(9), str.Split(",")(10))
                    End If
                    If F211_i IsNot Nothing Then
                        F211_i.タイマー更新(str.Split(",")(9), str.Split(",")(10))
                    End If


                Case "DSPMSG"

                    MsgBox(str.Split(",")(3))

                Case "NOTICEBM"

                    If F102_i IsNot Nothing Then
                        F102_i.ブックマーク有色変更()
                    End If
                    If F112_i IsNot Nothing Then
                        F112_i.ブックマーク有色変更()
                    End If

                Case "ANSBMLIST"

                    F102BM_ブックマーク画面の表示(str)


                Case "ENDKUBUN"
                    '採点が終了した時は、メッセージを出して、ジャッジ画面を消して
                    'Judge選択画面に戻る

                    Dim WSH As Object
                    WSH = CreateObject("WScript.Shell")

                    'MsgBox("Thank you! The round end. お疲れ様でした。")
                    WSH.Popup("Thank you! The round end. お疲れ様でした。", 3)

                    WSH = Nothing


                    If F101_i IsNot Nothing Then
                        Try
                            '既に存在している場合は一旦消す
                            F101_i.Invoke(New DisposeMe(AddressOf F101_i.DoDisposeMe))
                        Catch ex As Exception
                            MsgBox(ex.Message)
                        End Try
                        F101_i = Nothing
                    End If

                    If F102_i IsNot Nothing Then
                        Try
                            '既に存在している場合は一旦消す
                            F102_i.Invoke(New DisposeMe(AddressOf F102_i.DoDisposeMe))
                        Catch ex As Exception
                            MsgBox(ex.Message)
                        End Try
                        F102_i = Nothing
                    End If

                    If F103_i IsNot Nothing Then
                        Try
                            '既に存在している場合は一旦消す
                            F103_i.Invoke(New DisposeMe(AddressOf F103_i.DoDisposeMe))
                        Catch ex As Exception
                            MsgBox(ex.Message)
                        End Try
                        F103_i = Nothing
                    End If

                    If F1032_i IsNot Nothing Then
                        Try
                            '既に存在している場合は一旦消す
                            F1032_i.Invoke(New DisposeMe(AddressOf F1032_i.DoDisposeMe))
                        Catch ex As Exception
                            MsgBox(ex.Message)
                        End Try
                        F1032_i = Nothing
                    End If

                    If F104_i IsNot Nothing Then
                        Try
                            '既に存在している場合は一旦消す
                            F104_i.Invoke(New DisposeMe(AddressOf F104_i.DoDisposeMe))
                        Catch ex As Exception
                            MsgBox(ex.Message)
                        End Try
                        F104_i = Nothing
                    End If

                    If F105_i IsNot Nothing Then
                        Try
                            '既に存在している場合は一旦消す
                            F105_i.Invoke(New DisposeMe(AddressOf F105_i.DoDisposeMe))
                        Catch ex As Exception
                            MsgBox(ex.Message)
                        End Try
                        F105_i = Nothing
                    End If

                    If F111_i IsNot Nothing Then
                        Try
                            '既に存在している場合は一旦消す
                            F111_i.Invoke(New DisposeMe(AddressOf F111_i.DoDisposeMe))
                        Catch ex As Exception
                            MsgBox(ex.Message)
                        End Try
                        F111_i = Nothing
                    End If

                    If F111A_i IsNot Nothing Then
                        Try
                            '既に存在している場合は一旦消す
                            F111A_i.Invoke(New DisposeMe(AddressOf F111A_i.DoDisposeMe))
                        Catch ex As Exception
                            MsgBox(ex.Message)
                        End Try
                        F111A_i = Nothing
                    End If


                    If F112_i IsNot Nothing Then
                        Try
                            '既に存在している場合は一旦消す
                            F112_i.Invoke(New DisposeMe(AddressOf F112_i.DoDisposeMe))
                        Catch ex As Exception
                            MsgBox(ex.Message)
                        End Try
                        F112_i = Nothing
                    End If

                    If F113_i IsNot Nothing Then
                        Try
                            '既に存在している場合は一旦消す
                            F113_i.Invoke(New DisposeMe(AddressOf F113_i.DoDisposeMe))
                        Catch ex As Exception
                            MsgBox(ex.Message)
                        End Try
                        F113_i = Nothing
                    End If


                    If F201_i IsNot Nothing Then
                        Try
                            '既に存在している場合は一旦消す
                            F201_i.Invoke(New DisposeMe(AddressOf F201_i.DoDisposeMe))
                        Catch ex As Exception
                            MsgBox(ex.Message)
                        End Try
                        F201_i = Nothing
                    End If

                    If F211_i IsNot Nothing Then
                        Try
                            '既に存在している場合は一旦消す
                            F211_i.Invoke(New DisposeMe(AddressOf F211_i.DoDisposeMe))
                        Catch ex As Exception
                            MsgBox(ex.Message)
                        End Try
                        F211_i = Nothing
                    End If


                    Send_REQKUBUN(True)

            End Select

            Application.DoEvents()

        End If


        'Me.AddLog(str, Color.LightGray)
    End Sub

    ''' 送信タイムアウトが発生した時
    '''
    Private Sub Timer_sendTimeout_Tick(sender As Object, e As EventArgs) Handles Timer_sendTimeout.Tick

        TimeoutFlag = True
        Timer_sendTimeout.Enabled = False

        MsgBox("タイムアウトしました")
        Invoke(New CloseDialog(AddressOf DoCloseDialog))
    End Sub

    ''' F011で、Closeボタンが押された
    '''
    Private Sub F011_CloseButtton(sender As Object, e As EventArgs) Handles F011_Judge選択画面.PushCloseButton

        Invoke(New DisposeMe(AddressOf DoDisposeMe))

    End Sub

    ''' F011で、再読込みボタンが押された
    '''
    Private Sub F011_再読込Buttton(sender As Object, e As EventArgs) Handles F011_Judge選択画面.Push再読込Button

        'Invoke(New DisposeMe(AddressOf DoDisposeMe))
        Invoke(New DisposeMe(AddressOf F011_i.DoDisposeMe))
        Send_REQKUBUN(False)


    End Sub


    ''' F011で、選択ボタンが押された
    '''
    Private Sub F011_選択ボタン(sender As Object, e As F000_選択ButtonEventArgs) Handles F011_Judge選択画面.Push選択Button

        'F021を表示する
        F021_区分選択画面の表示(Denbun, e.Judge_kigo.ToString())

    End Sub


    ''' F021で、Closeボタンが押された
    '''
    Private Sub F021_CloseButtton(sender As Object, e As EventArgs) Handles F021_区分選択画面.PushCloseButton

        'Invoke(New DisposeMe(AddressOf DoDisposeMe))
        F021_i.DoDisposeMe()
        Send_REQKUBUN(False)

    End Sub


    ''' F021で、再読込ボタンが押された
    '''
    Private Sub F021_再読込Buttton(sender As Object, e As EventArgs) Handles F021_区分選択画面.Push再読込Button

        'Invoke(New DisposeMe(AddressOf DoDisposeMe))
        Dim ジャッジ記号 As String = F021_i.ジャッジ記号
        F021_i.DoDisposeMe()
        F021_区分選択画面の表示(Denbun, ジャッジ記号)

    End Sub


    ''' F021で、選択ボタンが押された
    '''
    Private Sub F021_選択ボタン(sender As Object, e As F000_選択ButtonEventArgs) Handles F021_区分選択画面.Push選択Button

        'REQHEAT電文を送信
        Send_REQHEAT(e.kubun_bango.ToString, e.roudb_bango.ToString(), e.Judge_kigo.ToString())

    End Sub




    ''' F101で、Sendボタンが押された
    '''
    Private Sub F101_Sendボタン(sender As Object, e As F101_SendDataEventArgs) Handles F101_AJSジャッジ画面.PushSendButton

        'サーバーにデータを送信する
        Call Send_SNDRESLT(e)

    End Sub


    ''' F101で、点数ボタンが押された
    '''
    Private Sub F101_SendTemp(sender As Object, e As F101_SendDataEventArgs) Handles F101_AJSジャッジ画面.SendTemp

        'サーバーにデータを送信する
        Call Send_SNDTEMP(e)

    End Sub


    ''' F101で、ヘルプボタンが押された
    '''
    Private Sub F101_HELPボタン(sender As Object, e As EventArgs) Handles F101_AJSジャッジ画面.PushHELPButton

        Call Send_REQHELP_101(e)

    End Sub



    ''' F101で、ブックマークボタン押された
    '''
    Private Sub F101_BMボタン(sender As Object, e As EventArgs) Handles F101_AJSジャッジ画面.PushBMButton

        Call Send_SENDBM(e)

    End Sub



    ''' F101で、Closeボタンが押された
    '''
    Private Sub F101_Closeボタン(sender As Object, e As EventArgs) Handles F101_AJSジャッジ画面.PushCloseButton


        F101_i.Dispose()
        F101_i = Nothing

        Call Send_REQKUBUN(False)

    End Sub


    ''' F102（減点）で、Sendボタンが押された
    '''
    Private Sub F102_Sendボタン(sender As Object, e As F102_SendDataEventArgs) Handles F102_AJS減点画面.PushSendButton

        'サーバーにデータを送信する
        Call Send_SNDRESLT減点(e)

    End Sub


    ''' F102（減点）で、ボタンが押された
    '''
    Private Sub F102_SendTemp(sender As Object, e As F102_SendDataEventArgs) Handles F102_AJS減点画面.SendTemp

        'サーバーにデータを送信する
        Call Send_SNDTEMP_減点(e)

    End Sub


    ''' F102（減点）で、Closeボタンが押された
    '''
    Private Sub F102_Closeボタン(sender As Object, e As EventArgs) Handles F102_AJS減点画面.PushCloseButton


        F102_i.Dispose()
        F102_i = Nothing

        Call Send_REQKUBUN(False)

    End Sub

    ''' F102（減点）で、タイマーボタンが押された
    '''
    Private Sub F102_タイマーボタン(sender As Object, e As EventArgs) Handles F102_AJS減点画面.PushTimerButton

        Call Send_REQTIMSTART(e)

    End Sub


    ''' F102（減点）で、減点確認中が押された
    '''
    Private Sub F102_減点確認ボタン(sender As Object, e As F102_SendDataEventArgs) Handles F102_AJS減点画面.Push減点確認Button

        Call Send_REDUCTION(e)


        If e.SENDボタン_FLAG = True Then
            'SENDボタンが押された時

        Else
            'SENDボタンが押されていない時　すなわち減点確認ボタンが押された時
            Call SEND_REQBMLIST(e)
        End If


    End Sub


    ''' F102（減点）で、ヘルプボタンが押された
    '''
    Private Sub F102_HELPボタン(sender As Object, e As EventArgs) Handles F102_AJS減点画面.PushHELPButton

        Call Send_REQHELP_102(e)

    End Sub



    ''' F102BM（減点 ブックマーク画面）で、Closeボタンが押された
    '''
    Private Sub F102BM_Closeボタン(sender As Object, e As EventArgs) Handles F102BM_ブックマーク画面.PushCloseButton


        F102BM_i.Dispose()
        F102BM_i = Nothing

    End Sub


    ''' F103(BR)で、Sendボタンが押された
    '''
    Private Sub F103_Sendボタン(sender As Object, e As F103_SendDataEventArgs) Handles F103_BRジャッジ画面.PushSendButton

        'サーバーにデータを送信する
        Call Send_SNDRESLT_BR(e)

    End Sub


    ''' F103(BR)で、点数ボタンが押された
    '''
    Private Sub F103_SendTemp(sender As Object, e As F103_SendDataEventArgs) Handles F103_BRジャッジ画面.SendTemp

        'サーバーにデータを送信する
        Call Send_SNDTEMP_BR(e)

    End Sub


    ''' F103(BR)で、ヘルプボタンが押された
    '''
    Private Sub F103_HELPボタン(sender As Object, e As EventArgs) Handles F103_BRジャッジ画面.PushHELPButton

        Call Send_REQHELP_103(e)

    End Sub

    ''' F103(BR)で、Closeボタンが押された
    '''
    Private Sub F103_Closeボタン(sender As Object, e As EventArgs) Handles F103_BRジャッジ画面.PushCloseButton


        F103_i.Dispose()
        F103_i = Nothing

        Call Send_REQKUBUN(False)

    End Sub






    ''' F1032(BR)で、Sendボタンが押された
    '''
    Private Sub F1032_Sendボタン(sender As Object, e As S_採点結果_BR2_J) Handles F1032_BRジャッジ画面02.PushSendButton

        'サーバーにデータを送信する
        Call Send_SNDRESLT_BR2(e)

    End Sub


    ''' F1032(BR)で、点数ボタンが押された
    '''
    Private Sub F1032_SendTemp(sender As Object, e As S_採点結果_BR2_J) Handles F1032_BRジャッジ画面02.SendTemp

        'サーバーにデータを送信する
        Call Send_SNDTEMP_BR2(e)

    End Sub


    ''' F1032(BR)で、ヘルプボタンが押された
    '''
    Private Sub F1032_HELPボタン(sender As Object, e As S_採点結果_BR2_J) Handles F1032_BRジャッジ画面02.PushHELPButton

        Call Send_REQHELP_1032(e)

    End Sub

    ''' F1032(BR)で、Closeボタンが押された
    '''
    Private Sub F1032_Closeボタン(sender As Object, e As EventArgs) Handles F1032_BRジャッジ画面02.PushCloseButton


        F1032_i.Dispose()
        F1032_i = Nothing

        Call Send_REQKUBUN(False)

    End Sub



    ''' T1032(BR)で、Sendボタンが押された
    '''
    Private Sub T1032_Sendボタン(sender As Object, e As S_採点結果_BR2_J) Handles T1032_BRジャッジ画面.PushSendButton

        'サーバーにデータを送信する
        Call Send_SNDRESLT_BR2(e)

    End Sub

    ''' T1032(BR)で、Closeボタンが押された
    '''
    Private Sub T1032_Closeボタン(sender As Object, e As EventArgs) Handles T1032_BRジャッジ画面.PushCloseButton


        T1032_i.Dispose()
        T1032_i = Nothing

        Call Send_REQKUBUN(False)

    End Sub





    ''' F104(BR)で、Sendボタンが押された
    '''
    Private Sub F104_Sendボタン(sender As Object, e As S_採点結果_BR2_J) Handles F104_BRジャッジ画面V3.PushSendButton

        'サーバーにデータを送信する
        Call Send_SNDRESLT_BR2(e)

    End Sub


    ''' F104(BR)で、点数ボタンが押された
    '''
    Private Sub F104_SendTemp(sender As Object, e As S_採点結果_BR2_J) Handles F104_BRジャッジ画面V3.SendTemp

        'サーバーにデータを送信する
        Call Send_SNDTEMP_BR2(e)

    End Sub


    ''' F104(BR)で、ヘルプボタンが押された
    '''
    Private Sub F104_HELPボタン(sender As Object, e As S_採点結果_BR2_J) Handles F104_BRジャッジ画面V3.PushHELPButton

        Call Send_REQHELP_1032(e)

    End Sub

    ''' F104(BR)で、Closeボタンが押された
    '''
    Private Sub F104_Closeボタン(sender As Object, e As EventArgs) Handles F104_BRジャッジ画面V3.PushCloseButton


        F104_i.Dispose()
        F104_i = Nothing

        Call Send_REQKUBUN(False)

    End Sub



    ''' F105(BR)で、Sendボタンが押された
    '''
    Private Sub F105_Sendボタン(sender As Object, e As S_採点結果_J) Handles F105_BRジャッジ画面PRE.PushSendButton

        'サーバーにデータを送信する
        Call Send_SNDRESLT_J(e)

    End Sub


    ''' F105(BR)で、点数ボタンが押された
    '''
    Private Sub F105_SendTemp(sender As Object, e As S_採点結果_J) Handles F105_BRジャッジ画面PRE.SendTemp

        'サーバーにデータを送信する
        Call Send_SNDTEMP_J(e)

    End Sub


    ''' F105(BR)で、ヘルプボタンが押された
    '''
    Private Sub F105_HELPボタン(sender As Object, e As EventArgs) Handles F105_BRジャッジ画面PRE.PushHELPButton

        Call Send_REQHELP_101(e)

    End Sub

    ''' F105(BR)で、Closeボタンが押された
    '''
    Private Sub F105_Closeボタン(sender As Object, e As EventArgs) Handles F105_BRジャッジ画面PRE.PushCloseButton


        F105_i.Dispose()
        F105_i = Nothing

        Call Send_REQKUBUN(False)

    End Sub



    ''' F105(BR)で、前ヒートに戻るボタン押された
    '''
    Private Sub F105_SendPreHeat(sender As Object, e As S_採点結果_J) Handles F105_BRジャッジ画面PRE.PushPreHeat

        'サーバーにASKHEATを送信する

        F105_i.Dispose()
        F105_i = Nothing

        Dim 指定ヒート番号 = e.ヒート番号 - 1

        Send_REQHEAT_ヒート指定(e.区分番号, e.ラウンド番号, e.ジャッジ記号, e.種目記号, 指定ヒート番号)


    End Sub






    ''' F111で、Sendボタンが押された
    '''
    Private Sub F111_Sendボタン(sender As Object, e As S_採点結果_V2_J) Handles F111_PDJジャッジ画面.PushSendButton

        'サーバーにデータを送信する
        Call Send_SNDRESLT_V2_J(e)

    End Sub


    ''' F111で、点数ボタンが押された
    '''
    Private Sub F111_SendTemp(sender As Object, e As S_採点結果_V2_J) Handles F111_PDJジャッジ画面.SendTemp

        'サーバーにデータを送信する
        Call Send_SNDTEMP_V2_J(e)

    End Sub


    ''' F1111で、ヘルプボタンが押された
    '''
    Private Sub F111_HELPボタン(sender As Object, e As EventArgs) Handles F111_PDJジャッジ画面.PushHELPButton

        Call Send_REQHELP_101(e)

    End Sub



    ''' F111で、ブックマークボタン押された
    '''
    Private Sub F111_BMボタン(sender As Object, e As EventArgs) Handles F111_PDJジャッジ画面.PushBMButton

        Call Send_SENDBM(e)

    End Sub



    ''' F111で、Closeボタンが押された
    '''
    Private Sub F111_Closeボタン(sender As Object, e As EventArgs) Handles F111_PDJジャッジ画面.PushCloseButton


        F111_i.Dispose()
        F111_i = Nothing

        Call Send_REQKUBUN(False)

    End Sub






    ''' F111Aで、Sendボタンが押された
    '''
    Private Sub F111A_Sendボタン(sender As Object, e As S_採点結果_V2_J) Handles F111A_PDJジャッジ画面.PushSendButton

        'サーバーにデータを送信する
        Call Send_SNDRESLT_V2_J(e)

    End Sub



    ''' F111Aで、点数ボタンが押された
    '''
    Private Sub F111A_SendTemp(sender As Object, e As S_採点結果_V2_J) Handles F111A_PDJジャッジ画面.SendTemp

        'サーバーにデータを送信する
        Call Send_SNDTEMP_V2_J(e)

    End Sub


    ''' F1111Aで、ヘルプボタンが押された
    '''
    Private Sub F111A_HELPボタン(sender As Object, e As EventArgs) Handles F111A_PDJジャッジ画面.PushHELPButton

        Call Send_REQHELP_101(e)

    End Sub



    ''' F111Aで、ブックマークボタン押された
    '''
    Private Sub F111A_BMボタン(sender As Object, e As EventArgs) Handles F111A_PDJジャッジ画面.PushBMButton

        Call Send_SENDBM(e)

    End Sub



    ''' F111Aで、Closeボタンが押された
    '''
    Private Sub F111A_Closeボタン(sender As Object, e As EventArgs) Handles F111A_PDJジャッジ画面.PushCloseButton


        F111A_i.Dispose()
        F111A_i = Nothing

        Call Send_REQKUBUN(False)

    End Sub





    ''' F112で、Sendボタンが押された
    '''
    Private Sub F112_Sendボタン(sender As Object, e As S_採点結果_V2_J) Handles F112_PDJ減点画面.PushSendButton

        'サーバーにデータを送信する
        Call Send_SNDRESLT_V2_J(e)

    End Sub


    ''' F112で、点数ボタンが押された
    '''
    Private Sub F112_SendTemp(sender As Object, e As S_採点結果_V2_J) Handles F112_PDJ減点画面.SendTemp

        'サーバーにデータを送信する
        Call Send_SNDTEMP_V2_J(e)

    End Sub


    ''' F112で、ヘルプボタンが押された
    '''
    Private Sub F112_HELPボタン(sender As Object, e As EventArgs) Handles F112_PDJ減点画面.PushHELPButton

        Call Send_REQHELP_102(e)

    End Sub


    ''' F112（減点）で、タイマーボタンが押された
    '''
    Private Sub F112_タイマーボタン(sender As Object, e As EventArgs) Handles F112_PDJ減点画面.PushTimerButton

        Call Send_REQTIMSTART(e)

    End Sub

    ''' F112で、ブックマークボタン押された
    '''
    Private Sub F112_BMボタン(sender As Object, e As EventArgs) Handles F112_PDJ減点画面.PushBMButton

        Call Send_SENDBM(e)

    End Sub


    ''' F112（減点）で、減点確認中が押された
    '''
    Private Sub F112_減点確認ボタン(sender As Object, e As F102_SendDataEventArgs) Handles F112_PDJ減点画面.Push減点確認Button

        Call Send_REDUCTION(e)


        If e.SENDボタン_FLAG = True Then
            'SENDボタンが押された時

        Else
            'SENDボタンが押されていない時　すなわち減点確認ボタンが押された時
            Call SEND_REQBMLIST(e)
        End If


    End Sub



    ''' F112で、Closeボタンが押された
    '''
    Private Sub F112_Closeボタン(sender As Object, e As EventArgs) Handles F112_PDJ減点画面.PushCloseButton


        F112_i.Dispose()
        F112_i = Nothing

        Call Send_REQKUBUN(False)

    End Sub






    ''' F113で、Sendボタンが押された
    '''
    Private Sub F113_Sendボタン(sender As Object, e As S_採点結果_V2_J) Handles F113_PDJ技術画面.PushSendButton

        'サーバーにデータを送信する
        Call Send_SNDRESLT_V2_J(e)

    End Sub


    ''' F113で、点数ボタンが押された
    '''
    Private Sub F113_SendTemp(sender As Object, e As S_採点結果_V2_J) Handles F113_PDJ技術画面.SendTemp

        'サーバーにデータを送信する
        Call Send_SNDTEMP_V2_J(e)

    End Sub


    ''' F1113で、ヘルプボタンが押された
    '''
    Private Sub F113_HELPボタン(sender As Object, e As EventArgs) Handles F113_PDJ技術画面.PushHELPButton

        Call Send_REQHELP_101(e)

    End Sub



    ''' F113で、ブックマークボタン押された
    '''
    Private Sub F113_BMボタン(sender As Object, e As EventArgs) Handles F113_PDJ技術画面.PushBMButton

        Call Send_SENDBM(e)

    End Sub



    ''' F113で、Closeボタンが押された
    '''
    Private Sub F113_Closeボタン(sender As Object, e As EventArgs) Handles F113_PDJ技術画面.PushCloseButton


        F113_i.Dispose()
        F113_i = Nothing

        Call Send_REQKUBUN(False)

    End Sub




    ''' F201で、Sendボタンが押された
    '''
    Private Sub F201_Sendボタン(sender As Object, e As S_採点結果_J) Handles F201_チェック法画面.PushSendButton

        'サーバーにデータを送信する
        Call Send_SNDRESLT_J(e)

    End Sub


    ''' F201で、点数ボタンが押された
    '''
    Private Sub F201_SendTemp(sender As Object, e As S_採点結果_J) Handles F201_チェック法画面.SendTemp

        'サーバーにデータを送信する
        Call Send_SNDTEMP_J(e)

    End Sub


    ''' F201で、ヘルプボタンが押された
    '''
    Private Sub F201_HELPボタン(sender As Object, e As EventArgs) Handles F201_チェック法画面.PushHELPButton

        Call Send_REQHELP_101(e)

    End Sub



    ''' F201で、Closeボタンが押された
    '''
    Private Sub F201_Closeボタン(sender As Object, e As EventArgs) Handles F201_チェック法画面.PushCloseButton


        F201_i.Dispose()
        F201_i = Nothing

        Call Send_REQKUBUN(False)

    End Sub





    ''' F211で、Sendボタンが押された
    '''
    Private Sub F211_Sendボタン(sender As Object, e As S_採点結果_J) Handles F211_順位法画面.PushSendButton

        'サーバーにデータを送信する
        Call Send_SNDRESLT_J(e)

    End Sub


    ''' F211で、点数ボタンが押された
    '''
    Private Sub F211_SendTemp(sender As Object, e As S_採点結果_J) Handles F211_順位法画面.SendTemp

        'サーバーにデータを送信する
        Call Send_SNDTEMP_J(e)

    End Sub


    ''' F211で、ヘルプボタンが押された
    '''
    Private Sub F211_HELPボタン(sender As Object, e As EventArgs) Handles F211_順位法画面.PushHELPButton

        Call Send_REQHELP_101(e)

    End Sub



    ''' F211で、Closeボタンが押された
    '''
    Private Sub F211_Closeボタン(sender As Object, e As EventArgs) Handles F211_順位法画面.PushCloseButton


        F211_i.Dispose()
        F211_i = Nothing

        Call Send_REQKUBUN(False)

    End Sub






    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        F011_ジャッジ選択画面の表示(Denbun)
    End Sub
End Class
