Public Class F000_選択ButtonEventArgs
    Inherits EventArgs

    Private _区分番号 As String
    Private _ラウンド番号 As String
    Private _ジャッジ記号 As String


    Public ReadOnly Property Judge_kigo As String
        Get
            Return Me._ジャッジ記号
        End Get
    End Property

    Public ReadOnly Property roudb_bango As String
        Get
            Return Me._ラウンド番号
        End Get
    End Property

    Public ReadOnly Property kubun_bango As String
        Get
            Return Me._区分番号
        End Get
    End Property

    Public Sub New(ByVal Kubun_bango As String, ByVal round_bango As String, ByVal Judge_kigo As String)
        Me._ジャッジ記号 = Judge_kigo
        Me._ラウンド番号 = round_bango
        Me._区分番号 = Kubun_bango

    End Sub


End Class
