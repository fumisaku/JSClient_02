
Imports System.IO

Public Class システム設定ファイル

    Public GM_IPAddress As String
    Public GM_Port As String
    Public 端末名 As String
    Public 右赤モード As Boolean
    Public ジャッジボタン番号 As Integer

    Public テストモード As Boolean

    Const File頭文字列 = "Z_System"

    ' コンストラクタ

    Sub New()

        右赤モード = False
        テストモード = False

        FileRead()

    End Sub



    '' ********  メソッド *************
    ''


    ''' 読込み
    ''' 
    Private Sub FileRead()

        Dim filename As String
        Dim filepath As String = System.IO.Directory.GetCurrentDirectory()  '現行パス

        filename = File頭文字列 & ".csv"

        If Dir(filepath & "\" & filename).ToUpper <> filename.ToUpper Then
            'ファイルが存在しない


        Else
            'ファイルが存在した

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

                Dim i, j As Integer

                For i = 0 To 行数
                    Select Case stResult(i)
                        Case "[GM_IPAddress]"
                            For j = i + 1 To 行数
                                If Left(stResult(j), 2) <> "//" And Left(stResult(j), 1) <> "[" And stResult(j) <> "" Then
                                    Me.GM_IPAddress = stResult(j)
                                    j = 行数
                                ElseIf Left(stResult(j), 1) = "[" Then
                                    j = 行数
                                End If
                            Next j

                        Case "[GM_Port]"
                            For j = i + 1 To 行数
                                If Left(stResult(j), 2) <> "//" And Left(stResult(j), 1) <> "[" And stResult(j) <> "" Then
                                    Me.GM_Port = stResult(j)
                                    j = 行数
                                ElseIf Left(stResult(j), 1) = "[" Then
                                    j = 行数
                                End If
                            Next j

                        Case "[端末名]"
                            For j = i + 1 To 行数
                                If Left(stResult(j), 2) <> "//" And Left(stResult(j), 1) <> "[" And stResult(j) <> "" Then
                                    Me.端末名 = stResult(j)
                                    j = 行数
                                ElseIf Left(stResult(j), 1) = "[" Then
                                    j = 行数
                                End If
                            Next j
                        Case "[ジャッジボタン]"
                            For j = i + 1 To 行数
                                If Left(stResult(j), 2) <> "//" And Left(stResult(j), 1) <> "[" And stResult(j) <> "" Then
                                    Me.ジャッジボタン番号 = CInt(stResult(j)）
                                    j = 行数
                                ElseIf Left(stResult(j), 1) = "[" Then
                                    j = 行数
                                End If
                            Next j

                        Case "[右赤モード]"
                            For j = i + 1 To 行数
                                If Left(stResult(j), 2) <> "//" And Left(stResult(j), 1) <> "[" And stResult(j) <> "" Then
                                    If stResult(j) = "1" Then
                                        Me.右赤モード = True
                                    End If
                                    j = 行数
                                ElseIf Left(stResult(j), 1) = "[" Then
                                    j = 行数
                                End If
                            Next j

                        Case "[テストモード]"
                            For j = i + 1 To 行数
                                If Left(stResult(j), 2) <> "//" And Left(stResult(j), 1) <> "[" And stResult(j) <> "" Then
                                    If stResult(j) = "1" Then
                                        Me.テストモード = True
                                    End If
                                    j = 行数
                                    ElseIf Left(stResult(j), 1) = "[" Then
                                        j = 行数
                                End If
                            Next j


                    End Select


                Next i


            End Using


        End If






    End Sub

    Public Function 登録_() As Integer
        '成功した場合は、0   失敗した場合は、1以上を返す

        Dim filename As String = File頭文字列 & ".csv"
        Dim filepath As String = System.IO.Directory.GetCurrentDirectory()  '現行パス

        Dim rc As Integer = 0

        Try
            'ファイルを上書きし、Shift JISで書き込む 
            Dim sw As New System.IO.StreamWriter(filepath & "\" & filename, False, System.Text.Encoding.Default)

            'ヘッダーを書き出し
            sw.WriteLine("[Comp_Filepath]")
            sw.WriteLine("")

            sw.WriteLine("[種目名]")




            '閉じる 
            sw.Close()

        Catch ex As Exception
            rc = 1

        End Try

        Return rc

    End Function


    Public Function Updateジャッジボタン番号(番号 As Integer)
        '番号　をジャッジボタン番号に書く
        '成功した場合は、0   失敗した場合は、1以上を返す

        Dim filename As String = File頭文字列 & ".csv"
        Dim filepath As String = System.IO.Directory.GetCurrentDirectory()  '現行パス


        Dim rc As Integer = 0

        'まずファイルを読み込み

        ' 読み込んだ結果をすべて格納するための変数を宣言する
        Dim stResult() As String
        Dim 行数 As Integer = 0

        If Dir(filepath & "\" & filename).ToUpper <> filename.ToUpper Then
            'ファイルが存在しない

            MsgBox(filename & "が" & filepath & "に見つかりません")
            rc = 1
            Return rc
            Exit Function


        Else
            'ファイルが存在した

            ' StreamReader の新しいインスタンスを生成する
            Using stream As New FileStream(filepath & "\" & filename, FileMode.Open, FileAccess.Read)

                Dim cReader As New System.IO.StreamReader(stream, System.Text.Encoding.Default)


                '全行を取得し改行で区切り
                stResult = Split(cReader.ReadToEnd, vbCrLf)

                '行数を取得
                行数 = stResult.Count - 1

                ' cReader を閉じる (正しくは オブジェクトの破棄を保証する を参照)
                cReader.Close()

            End Using
        End If


        Dim 書込FLAG As Boolean = False
        Try
            'ファイルを上書きし、Shift JISで書き込む 
            Dim sw As New System.IO.StreamWriter(filepath & "\" & filename, False, System.Text.Encoding.Default)

            For i = 0 To 行数
                If stResult(i) = "[ジャッジボタン]" Then
                    sw.WriteLine(stResult(i))
                    sw.WriteLine(CStr(番号))
                    i = i + 1
                    書込FLAG = True

                ElseIf stResult(i) = "" Then

                Else
                    sw.WriteLine(stResult(i))
                End If

            Next i

            If 書込FLAG = False Then
                ' [ジャッジボタン]が存在していないときは追加する。
                sw.WriteLine("[ジャッジボタン]")
                sw.WriteLine(CStr(番号))
                書込FLAG = True
            End If

            '閉じる 
            sw.Close()

        Catch ex As Exception
            rc = 1

        End Try


        '登録が終わったら再度読み込み
        FileRead()

        Return rc




    End Function





End Class
