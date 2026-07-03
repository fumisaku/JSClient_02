Imports Newtonsoft.Json
Imports Newtonsoft.Json.Linq

Public Class Denbun_C
    '************ パラメータ *****************************
    Public 競技会名

    '====区分データ
    Public ANSKUBUN_区分番号()
    Public ANSKUBUN_区分名()
    Public ANSKUBUN_ラウンド番号()
    Public ANSKUBUN_ラウンド名()
    Public ANSKUBUN_ジャッジ数()
    Public ANSKUBUN_ジャッジリスト()

    Public ANSKUBUN_ジャッジ記号(100) As String  '区分毎ではない
    Public ANSKUBUN_ジャッジ名(100) As String    '区分毎ではない

    Public ジャッジリスト As ジャッジリスト_C

    '***** ANSHEAT *************************************
    '====ヒート表
    Public ANSHEAT_区分番号
    Public ANSHEAT_区分名
    Public ANSHEAT_ラウンド番号
    Public ANSHEAT_ラウンド名
    Public ANSHEAT_採点方式
    Public ANSHEAT_ジャッジ記号
    Public ANSHEAT_ジャッジ名
    Public ANSHEAT_ジャッジ区分
    Public ANSHEAT_種目記号
    Public ANSHEAT_種目名
    Public ANSHEAT_ソログループ区分
    Public ANSHEAT_ヒート数

    '     新審判用データ
    Public ANSHEAT_Cali_最大値
    Public ANSHEAT_Cali_最小値
    Public ANSHEAT_A_PCS名(10)

    Public ANSHEAT_タイマー設定(10)

    Public ANSHEAT_減点項目数
    Public ANSHEAT_減点項目名(20)
    Public ANSHEAT_減点初期値(20)
    Public ANSHEAT_減点STEP値(20)
    Public ANSHEAT_減点MAX値(20)


    '     ヒート毎のデータ
    Public ANSHEAT_A_ヒート番号()
    Public ANSHEAT_A_ヒート毎出場選手数()

    Public ヒート情報 As ヒート情報_C
    '   背番号、PCS番号, 点数　は、ヒート情報に格納


    Public S_採点結果_J As S_採点結果_J
    Public S_採点結果_V2_J As S_採点結果_V2_J

    Public S_採点結果_BR2_J As S_採点結果_BR2_J


    '************ メソッド *******************************
    ''' 電文を受け取る>
    '''  
    Public Sub AddMsg(msg As String)

        Dim 配列 = msg.Split(",")

        If 配列(0) = "JS" Then

            Select Case 配列(1)
                Case "ANSKUBUN"
                    ANSKUBUN(配列)
                Case "ANSHEAT"
                    ANSHEAT(配列）
                Case "ANSHEAT_J"
                    ANSHEAT_J(msg)
                Case "ANSHEAT_BR2_J"
                    ANSHEAT_BR2_J(msg)
                Case "ANSHEAT_V2_J"
                    ANSHEAT_V2_J(msg)


            End Select




        Else
            '不正電文の場合
            Exit Sub
        End If

    End Sub

    ''' 
    ''' 現在採点可能な区分とジャッジリストの要求
    ''' 
    Private Sub ANSKUBUN(配列)

        Dim レコード番号 = CInt(配列(4))
        Dim 全レコード数 = CInt(配列(3))

        If レコード番号 = 1 Then
            競技会名 = 配列(5)
            ReDim ANSKUBUN_区分番号(全レコード数)
            ReDim ANSKUBUN_区分名(全レコード数)
            ReDim ANSKUBUN_ラウンド番号(全レコード数)
            ReDim ANSKUBUN_ラウンド名(全レコード数)
            ReDim ANSKUBUN_ジャッジ数(全レコード数)
            ReDim ANSKUBUN_ジャッジリスト(全レコード数)

        End If

        ANSKUBUN_区分番号(レコード番号) = 配列(6)
        ANSKUBUN_区分名(レコード番号) = 配列(7)
        ANSKUBUN_ラウンド番号(レコード番号) = 配列(8)
        ANSKUBUN_ラウンド名(レコード番号) = 配列(9)
        ANSKUBUN_ジャッジ数(レコード番号) = CInt(配列(10))

        ジャッジリスト = New ジャッジリスト_C（CInt(配列(10))）

        ANSKUBUN_ジャッジリスト(レコード番号) = ジャッジリスト

        Dim i, j, k, 空白行 As Integer
        空白行 = 1
        j = 11
        For i = 1 To ANSKUBUN_ジャッジ数(レコード番号)

            ジャッジリスト.ジャッジ記号(i) = 配列(j)
            j = j + 1
            ジャッジリスト.ジャッジ名(i) = 配列(j)
            j = j + 1

            'ANSKUBUN_ジャッジ記号,ジャッジ名の更新
            Dim 発見FLAG = False
            For k = 1 To 100
                If ANSKUBUN_ジャッジ記号(k) = ジャッジリスト.ジャッジ記号(i) Then
                    発見FLAG = True
                    k = 100
                ElseIf ANSKUBUN_ジャッジ記号(k) = "" Then
                    空白行 = k
                    k = 100
                End If
            Next k
            If 発見FLAG = False Then
                ANSKUBUN_ジャッジ記号(空白行) = ジャッジリスト.ジャッジ記号(i)
                ANSKUBUN_ジャッジ名(空白行) = ジャッジリスト.ジャッジ名(i)
            End If


        Next i

    End Sub

    ''' 
    ''' 採点用ヒート表
    ''' 
    Private Sub ANSHEAT(配列)

        Dim レコード番号 = CInt(配列(4))
        Dim 全レコード数 = CInt(配列(3))

        ANSHEAT_区分番号 = 配列(5)
        ANSHEAT_区分名 = 配列(6)
        ANSHEAT_ラウンド番号 = 配列(7)
        ANSHEAT_ラウンド名 = 配列(8)
        ANSHEAT_採点方式 = 配列(9)
        ANSHEAT_ジャッジ記号 = 配列(10)
        ANSHEAT_ジャッジ名 = 配列(11)
        ANSHEAT_ジャッジ区分 = 配列(12)
        ANSHEAT_種目記号 = 配列(13)
        ANSHEAT_種目名 = 配列(14)
        ANSHEAT_ソログループ区分 = 配列(15)
        ANSHEAT_ヒート数 = 配列(16)




        If レコード番号 = 1 Then
            ReDim ANSHEAT_A_ヒート番号(ANSHEAT_ヒート数)
            ReDim ANSHEAT_A_ヒート毎出場選手数(ANSHEAT_ヒート数)
        End If

        ANSHEAT_A_ヒート番号(レコード番号) = 配列(17)
        ANSHEAT_A_ヒート毎出場選手数(レコード番号) = 配列(18)

        '採点方式の判別
        Dim i As Integer

        If Strings.Left(ANSHEAT_採点方式, 3) = "BJS" Then
            'ブレイキンの時

            ANSHEAT_Cali_最大値 = 配列(19)
            ANSHEAT_Cali_最小値 = 配列(20)


            'PCS情報　21-30
            For i = 1 To 10
                ANSHEAT_A_PCS名(i) = 配列(20 + i)
            Next i

            'ヒート情報の作成  31-54
            ヒート情報 = New ヒート情報_C（10）
            For i = 1 To 8　　　'最大８パネル
                If UBound(配列) >= 33 + (i - 1) * 3 Then
                    If 配列(31 + (i - 1) * 3) <> "" Then
                        ヒート情報.背番号(i) = 配列(31 + (i - 1) * 3)
                        ヒート情報.PCS番号(i) = 配列(32 + (i - 1) * 3)
                        ヒート情報.点数(i) = 配列(33 + (i - 1) * 3)
                    End If
                End If
            Next i


            '減点情報作成  55

            ANSHEAT_減点項目数 = 配列(55)

            '減点情報作成  56- 79       減点６項目の時

            For r = 1 To CInt(ANSHEAT_減点項目数)
                ANSHEAT_減点項目名(r) = 配列(56 + (r - 1) * 4)
                ANSHEAT_減点初期値(r) = 配列(57 + (r - 1) * 4)
                ANSHEAT_減点STEP値(r) = 配列(58 + (r - 1) * 4)
                ANSHEAT_減点MAX値(r) = 配列(59 + (r - 1) * 4)
            Next r

            Dim 開始配列番号 As Integer = 59 + (CInt(ANSHEAT_減点項目数） - 1) * 4 + 1


            '背番号と過去の減点得点
            For i = 1 To ANSHEAT_A_ヒート毎出場選手数(1)
                ヒート情報.背番号(i + 8) = 配列(開始配列番号 + (i - 1) * 2)
                ヒート情報.点数(i + 8) = 配列(開始配列番号 + 1 + (i - 1) * 2)
            Next i


            開始配列番号 = 開始配列番号 + 2 + (ANSHEAT_A_ヒート毎出場選手数(1) - 1) * 2

            '減点があった場合の過去得点  背番号、減点項目番号,減点点数
            Dim 選手番号 As Integer = 0
            For h = 開始配列番号 To UBound(配列) Step 3
                If 配列（h） <> "" Then

                    '背番号から、選手番号を検索
                    For s = 1 To UBound(ヒート情報.背番号)
                        If ヒート情報.背番号(s) = 配列(h) Then
                            選手番号 = s
                            s = UBound(ヒート情報.背番号)
                        End If
                    Next s

                    ヒート情報.減点詳細(選手番号, 配列(h + 1)) = 配列(h + 2)  '（選手番号, 減点項目番号)= 減点点数

                End If
            Next h



        Else
            'ブレイキン以外の場合

            If ANSHEAT_採点方式 <> "順位法" And ANSHEAT_採点方式 <> "チェック法" Then
                '新審判の場合

                If ANSHEAT_ジャッジ区分 = "ジャッジ" Then

                    ANSHEAT_Cali_最大値 = 配列(19)
                    ANSHEAT_Cali_最小値 = 配列(20)
                    For i = 1 To 10
                        ANSHEAT_A_PCS名(i) = 配列(20 + i)
                    Next i

                    'ヒート情報の作成
                    ヒート情報 = New ヒート情報_C（8）
                    For i = 1 To 8
                        If UBound(配列) >= 33 + (i - 1) * 3 Then
                            If 配列(31 + (i - 1) * 3) <> "" Then
                                ヒート情報.背番号(i) = 配列(31 + (i - 1) * 3)
                                ヒート情報.PCS番号(i) = 配列(32 + (i - 1) * 3)
                                ヒート情報.点数(i) = 配列(33 + (i - 1) * 3)
                            End If
                        End If
                    Next i

                ElseIf ANSHEAT_ジャッジ区分 = "減点" Then

                    Dim t As Integer = 1
                    For i = 19 To 28
                        '配列番号１は、デフォルト値　２～１０はリスト値

                        ANSHEAT_タイマー設定(t) = 配列(i)
                        t = t + 1
                    Next i



                    ANSHEAT_減点項目数 = 配列(29)

                    For r = 1 To CInt(ANSHEAT_減点項目数)
                        ANSHEAT_減点項目名(r) = 配列(30 + (r - 1) * 4)
                        ANSHEAT_減点初期値(r) = 配列(31 + (r - 1) * 4)
                        ANSHEAT_減点STEP値(r) = 配列(32 + (r - 1) * 4)
                        ANSHEAT_減点MAX値(r) = 配列(33 + (r - 1) * 4)
                    Next r

                    'ヒート情報の作成
                    ヒート情報 = New ヒート情報_C（8）

                    Dim 開始配列番号 As Integer = 34 + (CInt(ANSHEAT_減点項目数) - 1) * 4

                    '背番号と過去の減点得点
                    For i = 1 To ANSHEAT_A_ヒート毎出場選手数(1)
                        ヒート情報.背番号(i) = 配列(開始配列番号 + (i - 1) * 2)
                        ヒート情報.点数(i) = 配列(開始配列番号 + 1 + (i - 1) * 2)
                    Next i


                    開始配列番号 = 開始配列番号 + 2 + (ANSHEAT_A_ヒート毎出場選手数(1) - 1) * 2

                    '減点があった場合の過去得点  背番号、減点項目番号,減点点数
                    Dim 選手番号 As Integer = 0
                    For h = 開始配列番号 To UBound(配列) Step 3
                        If 配列（h） <> "" Then

                            '背番号から、選手番号を検索
                            For s = 1 To UBound(ヒート情報.背番号)
                                If ヒート情報.背番号(s) = 配列(h) Then
                                    選手番号 = s
                                    s = UBound(ヒート情報.背番号)
                                End If
                            Next s

                            ヒート情報.減点詳細(選手番号, 配列(h + 1)) = 配列(h + 2)  '（選手番号, 減点項目番号)= 減点点数

                        End If
                    Next h

                End If



            ElseIf ANSHEAT_採点方式 = "チェック法" Then


            ElseIf ANSHEAT_採点方式 = "順位法" Then



            End If
        End If


    End Sub

    Private Sub ANSHEAT_J(msg)
        'JSON電文受信の場合


        S_採点結果_J = New S_採点結果_J(System.IO.Directory.GetCurrentDirectory())


        '配列(0)-(4)とカンマを削除する

        Dim 配列 = msg.split(",")

        Dim 削除文字列 As String = ""
        For i = 0 To 4
            削除文字列 = 削除文字列 & 配列(i) & ","
        Next i

        msg = msg.Replace(削除文字列, "")

        S_採点結果_J = S_採点結果_J.新JSONデータセット(msg)




    End Sub

    Private Sub ANSHEAT_V2_J(msg)
        'JSON電文受信の場合


        S_採点結果_V2_J = New S_採点結果_V2_J(System.IO.Directory.GetCurrentDirectory())


        '配列(0)-(4)とカンマを削除する

        Dim 配列 = msg.split(",")

        Dim 削除文字列 As String = ""
        For i = 0 To 4
            削除文字列 = 削除文字列 & 配列(i) & ","
        Next i

        msg = msg.Replace(削除文字列, "")

        S_採点結果_V2_J = S_採点結果_V2_J.新JSONデータセット(msg)




    End Sub


    Private Sub ANSHEAT_BR2_J(msg)
        'JSON電文受信の場合


        S_採点結果_BR2_J = New S_採点結果_BR2_J(System.IO.Directory.GetCurrentDirectory())


        '配列(0)-(4)とカンマを削除する

        Dim 配列 = msg.split(",")

        Dim 削除文字列 As String = ""
        For i = 0 To 4
            削除文字列 = 削除文字列 & 配列(i) & ","
        Next i

        msg = msg.Replace(削除文字列, "")

        S_採点結果_BR2_J = JsonConvert.DeserializeObject(Of S_採点結果_BR2_J)(msg)


        'S_採点結果_BR2_J.JSONデータセット(msg)




    End Sub

End Class
