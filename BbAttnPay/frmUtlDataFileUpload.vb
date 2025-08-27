Imports System.IO

Public Class frmUtlDataFileUpload
    Dim UserDeviceId, UserDeviceLog As String
    Dim UserLogTime As Date
    Dim BetweenPunch As Integer
    Dim BetFrom, BetTo As Date
    Dim Line As String
    Dim SplitTest As String
    Dim SpacePos, FirPs, SecPs As Integer
    Dim LogDate, LogTime As String
    Dim MonStr, DayStr, YearStr As String


    Private Sub frmUtlDataFileUpload_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Me.MdiParent = MDI
        Me.Icon = MDI.Icon
        txtPath.ReadOnly = True
        OpenFileDialog1.Filter = "Device Log Data Files(*.dat)|*.dat|All Files (*.*)|*.*"
    End Sub

    Private Sub btnSelect_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSelect.Click
        OpenFileDialog1.ShowDialog()
    End Sub

    Private Sub OpenFileDialog1_FileOk(ByVal sender As Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles OpenFileDialog1.FileOk
        txtPath.Text = OpenFileDialog1.FileName
    End Sub

    Private Sub btnUpload_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnUpload.Click
        Call FileReading()
    End Sub

    Private Sub FileReading()
        Try
            Using sr As StreamReader = New StreamReader(txtPath.Text)
                Do While Not sr.EndOfStream
                    Line = sr.ReadLine.Trim
                    Line = Strings.Replace(Line, Chr(9), "~")
                    Line = Strings.Replace(Line, ".", "/")
                    Line = Strings.Replace(Line, "-", "/")
                    UserDeviceId = Fun_GetString(Line, 1, "~").Trim
                    UserDeviceLog = Fun_GetString(Line, 2, "~")
                    SpacePos = InStr(UserDeviceLog, " ", CompareMethod.Text)
                    LogDate = Strings.Left(UserDeviceLog, SpacePos - 1)
                    LogTime = Strings.Mid(UserDeviceLog, SpacePos + 1, 10)
                    If InStr(LogDate, "/", CompareMethod.Text) <> 5 Then
                        'LogDate = strings.Mid(LogDate,"/",
                        FirPs = InStr(LogDate, "/", CompareMethod.Text)
                        MonStr = Strings.Right("0" & Strings.Left(LogDate, FirPs - 1).Trim, 2)
                        LogDate = Strings.Mid(LogDate, FirPs + 1, 10)
                        SecPs = InStr(LogDate, "/", CompareMethod.Text)
                        DayStr = Strings.Right("0" & Strings.Left(LogDate, SecPs - 1).Trim, 2)
                        YearStr = Strings.Mid(LogDate, SecPs + 1, 5).Trim
                        UserDeviceLog = YearStr & "/" & MonStr & "/" & DayStr & " " & LogTime
                    End If

                    If IsDate(UserDeviceLog) Then
                        UserLogTime = CDate(UserDeviceLog)
                        If UserLogTime > CDate("2014/04/01 00:00:00") Then
                            Call CardWrite(UserDeviceId, Format(UserLogTime, "yyyy/MM/dd HH:mm:ss"))
                        End If
                    End If
                Loop
            End Using
            MessageBox.Show("File Successfully Uploaded...")
        Catch ex As Exception
            MessageBox.Show("Check file Format... /" & ex.Message)
        End Try
    End Sub


    Private Sub CardWrite(ByVal CardNo As String, ByVal PunchTm As String)
        Try
            gsSql = "insert into BbAtten..PrCardRead(cCardNo, lPunchTime, cRead, cEmpCode) values('" & Trim(CardNo) & "','" & Trim(PunchTm) & "','D', '')"
            LineInsertAdapeter(gsSql)
        Catch ex As Exception

        End Try
    End Sub

    Private Sub btnExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub
End Class