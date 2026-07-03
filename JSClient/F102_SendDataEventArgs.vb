
Public Class F102_SendDataEventArgs
    Inherits EventArgs

    Private _区分番号 As String
    Private _ラウンド番号 As String
    Private _ジャッジ記号 As String
    Private _種目記号 As String
    Private _ヒート番号 As Integer

    Public 出場選手数 As Integer
    Public 減点項目数 As Integer


    'タイマー用
    Public タイマカテゴリ As String
    Public カウントダウン時間 As String


    '減点確認中メッセージ 
    Public 減点確認中 As String   'START or END

    'HELP
    Public HELP As String  'START or END

    Public 背番号リスト(8) As String

    Public 減点点数リスト(8, 10) As Double  '選手数 x 減点項目数


    Public SENDボタン_FLAG As Boolean  'SENDボタンが押された時だけTrue


    Public Sub New(ByVal 区分番号 As String, ByVal ラウンド番号 As String, ByVal ジャッジ記号 As String, ByVal 種目記号 As String, ByVal ヒート番号 As Integer)
        Me._区分番号 = 区分番号
        Me._ジャッジ記号 = ジャッジ記号
        Me._ラウンド番号 = ラウンド番号
        Me._種目記号 = 種目記号
        Me._ヒート番号 = ヒート番号


    End Sub


    Public ReadOnly Property 区分番号 As String
        Get
            Return Me._区分番号
        End Get
    End Property

    Public ReadOnly Property ジャッジ記号 As String
            Get
                Return Me._ジャッジ記号
            End Get
        End Property

        Public ReadOnly Property ラウンド番号 As String
            Get
                Return Me._ラウンド番号
            End Get
        End Property

        Public ReadOnly Property 種目記号 As String
            Get
                Return Me._種目記号
            End Get
        End Property

        Public ReadOnly Property ヒート番号 As Integer
            Get
                Return Me._ヒート番号
            End Get
        End Property



    End Class
