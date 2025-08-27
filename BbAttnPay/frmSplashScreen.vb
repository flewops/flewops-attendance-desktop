Public NotInheritable Class frmSplashScreen
    Dim CntTm As Integer
    Dim ActFm As Object

    Private Sub frmSplashScreen_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Timer1.Enabled = True
    End Sub

    Private Sub Timer1_Tick(ByVal sender As Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        If CntTm Mod 5 = 0 Then
            lblMsg.ForeColor = Color.BlueViolet
        ElseIf CntTm Mod 4 = 0 Then
            lblMsg.ForeColor = Color.Green
        ElseIf CntTm Mod 3 = 0 Then
            lblMsg.ForeColor = Color.Yellow
        ElseIf CntTm Mod 2 = 0 Then
            lblMsg.ForeColor = Color.Red
        End If
        CntTm = CntTm + 1
        If CntTm >= 30 Then
            Timer1.Enabled = False
            Mode = ""
            Me.Close()
            Call ActFm.pprReset()
        End If
    End Sub

    Public Sub MsgDetail(ByVal DisplayMessage As String, ByVal ProcessingFormName As Object)
        ActFm = ProcessingFormName
        lblMsg.Text = DisplayMessage
    End Sub

End Class
