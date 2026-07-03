Public Class F101_SendDataEventArgs
    Inherits EventArgs

    Private _区分番号 As String
    Private _ラウンド番号 As String
    Private _ジャッジ記号 As String
    Private _種目記号 As String
    Private _ヒート番号 As Integer

    Private _BM番号 As Integer
    Private _タイマーカテゴリ As String
    Private _タイマー時間 As String


    Public 背番号リスト(8) As String
    Public PCS番号リスト(8) As String
    Public 点数リスト(8) As Double

    'HELPボタン用
    Public HELP As String


    Public Sub New(ByVal 区分番号 As String, ByVal ラウンド番号 As String, ByVal ジャッジ記号 As String, ByVal 種目記号 As String, ByVal ヒート番号 As Integer)
        Me._区分番号 = 区分番号
        Me._ジャッジ記号 = ジャッジ記号
        Me._ラウンド番号 = ラウンド番号
        Me._種目記号 = 種目記号
        Me._ヒート番号 = ヒート番号


    End Sub

    Public Sub New(ByVal 区分番号 As String, ByVal ラウンド番号 As String, ByVal ジャッジ記号 As String, ByVal 種目記号 As String, ByVal ヒート番号 As Integer, BM番号 As Integer, タイマーカテゴリ As String, タイマー時間 As String)
        Me._区分番号 = 区分番号
        Me._ジャッジ記号 = ジャッジ記号
        Me._ラウンド番号 = ラウンド番号
        Me._種目記号 = 種目記号
        Me._ヒート番号 = ヒート番号

        Me._BM番号 = BM番号
        Me._タイマーカテゴリ = タイマーカテゴリ
        Me._タイマー時間 = タイマー時間

    End Sub

    Public Sub Set点数(No As Integer, 背番号 As String, PCS番号 As String, 点数 As Double)
        'No は、1から８　最大8項目

        背番号リスト(No) = 背番号
        PCS番号リスト(No) = PCS番号
        点数リスト(No) = 点数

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


    Public ReadOnly Property BM番号 As Integer
        Get
            Return Me._BM番号
        End Get
    End Property


    Public ReadOnly Property タイマーカテゴリ As String
        Get
            Return Me._タイマーカテゴリ
        End Get
    End Property

    Public ReadOnly Property タイマー時間 As String
        Get
            Return Me._タイマー時間
        End Get
    End Property

End Class
