Public Class F1032_BR_PCS

    Public 点数 As Integer


    Private Sub F1032_BR_PCS_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Public Sub 初期設定(PCS設定 As S_採点結果_BR2_PCS_J, 初期点数 As Integer, 背番号 As String, 選手色 As Color)


        '背番号
        LB_背番号.Text = 背番号
        LB_背番号.BackColor = 選手色

        'PCSタイトル
        LB_PCS.Text = PCS設定.PCS略称



        Dim BTN番号 As Integer = 0

        Dim 初期点数ボタン番号 As Integer = 0

        For pt As Integer = PCS設定.PCS最大点 To 0 Step -1

            BTN番号 = BTN番号 + 1

            Dim PCS_BTN As Button = CType(Me.Controls.Find("BTN_" & BTN番号.ToString("00"), True)(0), Button)

            PCS_BTN.Text = pt
            PCS_BTN.Visible = True

            AddHandler PCS_BTN.Click, AddressOf PCS_BTN_Click   '動的にイベントを関連付ける 

            If 初期点数 = pt Then
                初期点数ボタン番号 = BTN番号
            End If

        Next pt

        For i = BTN番号 + 1 To 41
            Dim PCS_BTN As Button = CType(Me.Controls.Find("BTN_" & i.ToString("00"), True)(0), Button)

            PCS_BTN.Visible = False
        Next i


        '初期点数を選択
        Dim 初期_BTN As Button = CType(Me.Controls.Find("BTN_" & 初期点数ボタン番号.ToString("00"), True)(0), Button)

        If 初期_BTN IsNot Nothing Then
            初期_BTN.BackColor = Color.Cyan
        End If

        点数 = 初期点数

    End Sub


    Private Sub PCS_BTN_Click(ByVal sender As Object, ByVal e As EventArgs)

        カラークリア()

        CType(sender, Button).BackColor = Color.Cyan

        点数 = CInt(CType(sender, Button).Text)

        Me.Close()

    End Sub

    Private Sub カラークリア()
        '全てのボタンのカラーを基に戻す

        For BTN番号 = 1 To 41
            Dim PCS_BTN As Button = CType(Me.Controls.Find("BTN_" & BTN番号.ToString("00"), True)(0), Button)
            PCS_BTN.BackColor = SystemColors.Control

        Next BTN番号

    End Sub

End Class
