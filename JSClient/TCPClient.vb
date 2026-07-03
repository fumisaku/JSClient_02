Imports System
Imports System.Net
Imports System.Net.Sockets

Public Delegate Sub ReceivedDataEventHandler(ByVal sender As Object, ByVal e As ReceivedDataEventArgs)



Public Class TCPClient

    '******** パラメータ **********************************::
    ''' 
    Private _socket As Socket
    Private _maxReceiveLength As Integer
    Private _encording As System.Text.Encoding

    Private Parm As Parm_C


    ''' 受信したデータ    ''' 
    Protected receivedBytes As System.IO.MemoryStream

    ''' ローカルエンド
    Private _localEndPoint As IPEndPoint

    ''' リモートエンド
    Private _remoteEndPoint As IPEndPoint


    '******　メソッド　************************
    ''' コンストラクタ
    '''
    Public Sub New(Parm_ As Parm_C)

        Parm = Parm_

        Parm.LOG.LogAdd("Start Connect to Server", Parm.LOG.DEBUG)
        Me.Initialize()

        _socket = New Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp)

        _maxReceiveLength = 102400   '2022/02/18 V1.01.12 で変更 10240 -> 102400 
        _encording = System.Text.Encoding.UTF8

    End Sub

    ''' 初期化
    '''
    Private Sub Initialize()

    End Sub


    ''' サーバーに接続する
    ''' 
    Public Sub Connect(ByVal host As String, ByVal port As Integer)
        If Me.IsClosed Then
            Parm.LOG.LogAdd("Connect失敗。閉じています。", Parm.LOG.ERR)
            Exit Sub
        End If

        If Me._socket.Connected Then
            Parm.LOG.LogAdd("Connect失敗。すでに接続されています。", Parm.LOG.WARNING)
        End If

        '接続する
        Dim ipEnd As IPEndPoint
        'hostの内容がIPアドレスかホスト名かを判断
        If System.Net.IPAddress.TryParse(host, Nothing) Then
            Dim ipAdrs As IPAddress = IPAddress.Parse(host)
            ipEnd = New IPEndPoint(ipAdrs, port)

        Else
            ipEnd = New IPEndPoint(Dns.GetHostEntry(host).AddressList(0), port)
        End If

        'Dim ipEnd As New IPEndPoint(Dns.GetHostEntry(host).AddressList(0), port)

        Me._socket.Connect(ipEnd)

        Me._localEndPoint = CType(Me._socket.LocalEndPoint, IPEndPoint)
        Me._remoteEndPoint = CType(Me._socket.RemoteEndPoint, IPEndPoint)

        'イベントを発生
        'Me.OnConnected(New EventArgs)

        'LOGに書き出す
        Parm.LOG.LogAdd("Connect 成功。サーバ：" & ipEnd.ToString, Parm.LOG.INFO)

        '非同期データ受信を開始する
        Me.StartReceive()
    End Sub


    ''' 非同期データ受信を開始する>
    ''' 
    Public Sub StartReceive()
        If Me.IsClosed Then
            Parm.LOG.LogAdd("StartReceive失敗。閉じています。", Parm.LOG.ERR)
            Exit Sub
        End If
        If Not (Me.receivedBytes Is Nothing) Then
            Parm.LOG.LogAdd("StartReceive失敗。既に呼び出されています。", Parm.LOG.ERR)
        End If

        '初期化
        Dim receiveBuffer(1023) As Byte
        Me.receivedBytes = New System.IO.MemoryStream

        '非同期受信を開始
        Me._socket.BeginReceive(receiveBuffer, 0, receiveBuffer.Length,
            SocketFlags.None,
            New AsyncCallback(AddressOf ReceiveDataCallback), receiveBuffer)

        Parm.LOG.LogAdd("StartReceive開始", Parm.LOG.INFO)

    End Sub


    ''' 非同期データ受信のコールバック
    ''' 
    Private Sub ReceiveDataCallback(ByVal ar As IAsyncResult)
        '読み込んだ長さを取得
        Dim len As Integer = -1
        Try
            SyncLock Me
                len = Me._socket.EndReceive(ar)
            End SyncLock
        Catch
            'Socketを閉じた時
        End Try

        '切断されたか調べる
        If len <= 0 Then
            Me.Close()
            Return
        End If

        '受信したデータを取得する
        Dim receiveBuffer As Byte() = CType(ar.AsyncState, Byte())

        '受信したデータを蓄積する
        Me.receivedBytes.Write(receiveBuffer, 0, len)
        '最大値を超えた時は、接続を閉じる
        If Me.receivedBytes.Length > _maxReceiveLength Then
            Me.Close()
            Return
        End If
        '最後まで受信したか調べる
        If Me.receivedBytes.Length >= 2 Then
            Me.receivedBytes.Seek(-2, System.IO.SeekOrigin.End)
            If Me.receivedBytes.ReadByte() = 13 AndAlso
                Me.receivedBytes.ReadByte() = 10 Then
                '最後まで受信した時
                '受信したデータを文字列に変換
                Dim str As String = _encording.GetString(Me.receivedBytes.ToArray())
                Me.receivedBytes.Close()
                '一行ずつに分解する
                Dim startPos As Integer = 0
                Dim endPos As Integer
                While (True)
                    endPos = str.IndexOf(vbCrLf, startPos)
                    If endPos < 0 Then Exit While
                    Dim line As String = str.Substring(startPos, endPos - startPos)
                    startPos = endPos + 2


                    'イベントを発生
                    Me.OnReceivedData(New ReceivedDataEventArgs(Me, line))

                    'LOGに書き出し
                    Parm.LOG.LogAdd("受信データ:" & line, Parm.LOG.DEB_Detail)

                End While
                Me.receivedBytes = New System.IO.MemoryStream
            Else
                Me.receivedBytes.Seek(0, System.IO.SeekOrigin.End)
            End If
        End If

        '再び受信開始
        SyncLock Me
            Me._socket.BeginReceive(receiveBuffer, 0, receiveBuffer.Length,
                SocketFlags.None,
                New AsyncCallback(AddressOf ReceiveDataCallback), receiveBuffer)
        End SyncLock



    End Sub

    ''' サーバーにデータを送信する
    '''  
    Public Sub Send(ByVal str As String)
        If Me.IsClosed Then
            Parm.LOG.LogAdd("Send失敗。閉じています。", Parm.LOG.ERR)
            MsgBox("送信失敗")
            Exit Sub
        End If

        '文字列をByte型配列に変換
        Dim sendBytes As Byte() = _encording.GetBytes((str + vbCrLf))

        SyncLock Me
            'データを送信する
            Me._socket.Send(sendBytes)
        End SyncLock

        Parm.LOG.LogAdd("データ送信:" & str, Parm.LOG.DEB_Detail)

    End Sub


    ''' 切断する
    '''  
    Public Sub Close()
        SyncLock Me
            If (Me.IsClosed) Then
                Return
            End If

            '閉じる
            Me._socket.Shutdown(SocketShutdown.Both)
            Me._socket.Close()
            Me._socket = Nothing
            If Not (Me.receivedBytes Is Nothing) Then
                Me.receivedBytes.Close()
                Me.receivedBytes = Nothing
            End If
        End SyncLock
        'イベントを発生
        Me.OnDisconnected(New EventArgs)

        Parm.LOG.LogAdd("サーバーとの接続を切断しました。", Parm.LOG.INFO)

    End Sub

    ''' 閉じているか？
    ''' 
    Public ReadOnly Property IsClosed() As Boolean
        Get
            Return Me._socket Is Nothing
        End Get
    End Property

    '********** イベント *************************************

    '''  データを受信した。 
    ''' 
    Public Event ReceivedData As ReceivedDataEventHandler
    Protected Overridable Sub OnReceivedData(ByVal e As ReceivedDataEventArgs)
        RaiseEvent ReceivedData(Me, e)
    End Sub


    ''' サーバーに接続した
    ''' 
    Public Event Connected As EventHandler
    Protected Overridable Sub OnConnected(ByVal e As EventArgs)
        RaiseEvent Connected(Me, e)
    End Sub


    ''' サーバーから切断された、あるいは切断した
    ''' 
    Public Event Disconnected As EventHandler
    Protected Overridable Sub OnDisconnected(ByVal e As EventArgs)
        RaiseEvent Disconnected(Me, e)
    End Sub

End Class
