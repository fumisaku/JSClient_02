Public Class ヒート情報_C

    'ANSHEAT　電文で使用する、ヒート毎の情報

    Public 背番号() As String
    Public PCS番号()　　　　　' 1, 12,  24,  1234  etc
    Public 点数()

    Public 減点詳細(,) As String

    Public Sub New(レコード数 As Integer)
        'AJS30J の場合、レコード数は最大８　（ソロはPCS数、 グループは背番号数）JS画面のイメージ

        ReDim 背番号(レコード数)
        ReDim PCS番号(レコード数)
        ReDim 点数(レコード数)

        ReDim 減点詳細(レコード数, 20)
    End Sub


End Class
