Public Class SendDialog


    ''' コンストラクタ
    '''  
    Private Sub SendDialog_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub


    ''' 閉じる
    '''  
    Public Sub closewindows()
        Me.Dispose()

    End Sub


    '********  Delegate メソッド **********************
    Delegate Sub DisposeMe()

    ''' 自分をDisposeにする
    '''  
    Sub DoDisposeMe()
        Me.Dispose()

    End Sub


End Class