Public Class F102BM_ブックマーク確認

    Private 曲長さ As TimeSpan
    Private BM数 As Integer

    Private 開始時刻 As DateTime
    Private 終了時刻 As DateTime


    Private ジャッジ記号(20) As String

    Private BMカウント As Integer = 0



    Private Sub F102BM_ブックマーク確認_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        BMカウント = 0
    End Sub

    Sub New()

        ' この呼び出しはデザイナーで必要です。
        InitializeComponent()

        ' InitializeComponent() 呼び出しの後で初期化を追加します。

    End Sub

    Sub 設定(str As String)

        '電文の解析
        Dim ANSBMLIST As ANSBMLIST
        ANSBMLIST = New ANSBMLIST(str)

        Me.LB_START.Text = "0:00"
        Me.LB_END.Text = ANSBMLIST.曲長さ.Minutes & ":" & ANSBMLIST.曲長さ.Seconds.ToString("00")

        ReDim ジャッジ記号(20)
        Dim ジャッジ数 As Integer = 0

        'BMしたジャッジリストの作成
        For b = 1 To ANSBMLIST.BM数

            Dim FIND_FLAG As Integer = 0
            For j = 1 To ジャッジ数
                If ジャッジ記号(j) = ANSBMLIST.ジャッジ記号(b) Then
                    FIND_FLAG = j
                    j = ジャッジ数
                End If
            Next j

            If FIND_FLAG = 0 Then
                If ANSBMLIST.ジャッジ記号(b) <> "START" And ANSBMLIST.ジャッジ記号(b) <> "END" Then
                    ジャッジ数 = ジャッジ数 + 1
                    ジャッジ記号(ジャッジ数) = ANSBMLIST.ジャッジ記号(b)
                    '初めてのBM

                    Me.Controls.Add(LB_ジャッジ名追加(ジャッジ数, ANSBMLIST.ジャッジ記号(b) & " " & ANSBMLIST.ジャッジ名(b)))

                    Me.Controls.Add(PB_BM追加(ジャッジ数 - 1, ANSBMLIST.Get_横位置(b)))
                    Me.Controls.Add(LB_時刻追加(ジャッジ数 - 1, ANSBMLIST.Get_横位置(b), ANSBMLIST.経過時間(b).ToString("mm\:ss")))

                End If

            Else
                '既にジャッジが居た場合（そのジャッジの2回目以降のBM)

                Me.Controls.Add(PB_BM追加(FIND_FLAG - 1, ANSBMLIST.Get_横位置(b)))
                Me.Controls.Add(LB_時刻追加(FIND_FLAG - 1, ANSBMLIST.Get_横位置(b), ANSBMLIST.経過時間(b).ToString("mm\:ss")))

            End If



        Next b



    End Sub

    Private Function LB_ジャッジ名追加(No As Integer, str As String) As System.Windows.Forms.Label

        'Buttonクラスのインスタンスを作成する
        Dim LABEL As System.Windows.Forms.Label

        LABEL = New System.Windows.Forms.Label

        'Buttonコントロールのプロパティを設定する
        LABEL.Name = "LB_ジャッジ名_" & No
        LABEL.Text = str
        'サイズと位置を設定する
        LABEL.Location = New Point(10, 70 + (No - 1) * 40)
        LABEL.Size = New System.Drawing.Size(100, 23)

        '
        LABEL.BorderStyle = BorderStyle.Fixed3D
        LABEL.Font = New Font("MS UI Gothic", 12, FontStyle.Bold)
        LABEL.BackColor = Color.White


        'フォームに追加する
        'Me.Controls.Add(LABEL)

        Return LABEL

    End Function


    Private Function PB_BM追加(ジャッジNO As Integer, 横位置 As Integer) As System.Windows.Forms.Button

        BMカウント = BMカウント + 1

        'BM 赤ボタンのインスタンスを作成する
        'Buttonクラスのインスタンスを作成する
        Dim CTL As System.Windows.Forms.Button

        CTL = New System.Windows.Forms.Button

        'Buttonコントロールのプロパティを設定する
        CTL.Text = ""
        CTL.Name = "BM_" & BMカウント

        'サイズと位置を設定する
        CTL.Location = New Point(横位置, 70 + ジャッジNO * 40)
        CTL.Size = New System.Drawing.Size(28, 20)

        '
        'CTL.Font = New Font("MS UI Gothic", 12, FontStyle.Bold)
        CTL.BackColor = Color.Red


        'フォームに追加する
        'Me.Controls.Add(LABEL)

        Return CTL

    End Function

    Private Function LB_時刻追加(ジャッジNO As Integer, 横位置 As Integer, str As String) As System.Windows.Forms.Label


        'BM 赤ボタンのインスタンスを作成する
        'Buttonクラスのインスタンスを作成する
        Dim CTL As System.Windows.Forms.Label

        CTL = New System.Windows.Forms.Label

        'Buttonコントロールのプロパティを設定する
        CTL.Text = str
        CTL.Name = "LB_" & BMカウント

        'サイズと位置を設定する
        CTL.Location = New Point(横位置, 90 + ジャッジNO * 40)
        'CTL.Size = New System.Drawing.Size(28, 20)

        '
        CTL.Font = New Font("MS UI Gothic", 12, FontStyle.Bold)
        'CTL.BackColor = Color.Red


        'フォームに追加する
        'Me.Controls.Add(LABEL)

        Return CTL

    End Function


    '********  Delegate メソッド **********************
    Delegate Sub DisposeMe()

    ''' 自分をDisposeにする
    '''  
    Sub DoDisposeMe()
        Me.Dispose()
    End Sub

    '****** イベントの定義
    Public Event PushCloseButton(ByVal sender As Object, ByVal e As EventArgs)


    '****閉じるボタンが押された時の制御
    '<SecurityPermission(SecurityAction.Demand,   Flags:=SecurityPermissionFlag.UnmanagedCode)>
    Protected Overrides Sub WndProc(ByRef m As System.Windows.Forms.Message)
        Const WM_SYSCOMMAND As Integer = &H112
        Const SC_CLOSE As Long = &HF060L

        If m.Msg = WM_SYSCOMMAND AndAlso
            (m.WParam.ToInt64() And &HFFF0L) = SC_CLOSE Then

            'Dim result As DialogResult = MessageBox.Show("Are you sure?", "Close", MessageBoxButtons.YesNo)
            'If result = DialogResult.No Then
            'Return
            'Else
            RaiseEvent PushCloseButton(Me, New EventArgs)
            'End If

        End If

        MyBase.WndProc(m)
    End Sub

    Private Sub PB_戻る_Click(sender As Object, e As EventArgs) Handles PB_戻る.Click
        RaiseEvent PushCloseButton(Me, New EventArgs)
    End Sub
End Class

Public Class ANSBMLIST


    Public 開始時刻 As DateTime
    Public 終了時刻 As DateTime
    Public 曲長さ As TimeSpan


    Public 区分番号 As String
    Public ラウンド番号 As String
    Public 種目記号 As String
    Public ヒート番号 As Integer
    Public BM数 As Integer

    Public ジャッジ記号() As String
    Public ジャッジ名() As String
    Public BM番号() As Integer
    Public 時刻() As String
    Public 経過時間() As TimeSpan
    Public タイマーカテゴリ() As String
    Public タイマー時間() As String


    Public Sub New(str)

        区分番号 = str.Split(",")(5)
        ラウンド番号 = str.Split(",")(6)
        種目記号 = str.Split(",")(7)
        ヒート番号 = str.Split(",")(8)
        BM数 = str.Split(",")(9)

        ReDim ジャッジ記号(BM数)
        ReDim ジャッジ名(BM数)
        ReDim BM番号(BM数)
        ReDim 時刻(BM数)
        ReDim タイマーカテゴリ(BM数)
        ReDim タイマー時間(BM数)
        ReDim 経過時間(BM数)

        Dim h As Integer = 9

        For b = 1 To BM数
            h = h + 1 : ジャッジ記号(b) = str.Split(",")(h)
            h = h + 1 : ジャッジ名(b) = str.Split(",")(h)
            h = h + 1 : BM番号(b) = str.Split(",")(h)
            h = h + 1 : 時刻(b) = str.Split(",")(h)
            h = h + 1 : タイマーカテゴリ(b) = str.Split(",")(h)
            h = h + 1 : タイマー時間(b) = str.Split(",")(h)

            If ジャッジ記号(b) = "START" Then
                開始時刻 = 時刻(b)
            End If
            If ジャッジ記号(b) = "END" Then
                終了時刻 = 時刻(b)
            End If
        Next b

        '長さの確認
        曲長さ = New TimeSpan(終了時刻.Subtract(開始時刻).Ticks)

    End Sub

    Public Function Get_横位置(BM番号) As Integer

        Dim rc As Integer

        Dim 横サイズ As Integer = 1000
        Dim 開始位置 As Integer = 150

        '開始時間から何秒経っているか

        Dim 開始時刻日付 As String = 開始時刻.ToShortDateString

        Dim format As String = "yyyy/MM/dd HH:mm:ss"
        Dim BM時刻 As DateTime = DateTime.ParseExact(開始時刻日付 & " " & 時刻(BM番号), format, Nothing)

        経過時間(BM番号) = New TimeSpan(BM時刻.Subtract(開始時刻).Ticks)

        rc = (経過時間(BM番号).TotalSeconds / 曲長さ.TotalSeconds) * 横サイズ + 開始位置

        If rc < 150 Then
            rc = 150
        ElseIf rc > 1150 Then
            rc = 1150
        End If

        Return rc

    End Function





End Class