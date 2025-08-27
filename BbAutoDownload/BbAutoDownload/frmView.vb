Public Class frmView
    Dim AxCZKEM1 As New zkemkeeper.CZKEM
    Dim gDsDeviceIp As New DataSet
    Dim ClrFlg As Boolean
    Dim EmpCd As String
    Dim DayStTime As String
    Dim RotStTime As String
    Dim CurDt As Date
    Dim DwnCnt As Integer
    Dim IpCnt As Integer
    Dim BetweenPunch As Integer
    Dim BetFrom, BetTo As Date
    Dim bConn As Boolean
    Dim cString As String
    Dim vEnrollNumber As Long
    Dim vRet As Boolean
    Dim vEMachineNumber As Integer
    Dim vTMachineNumber As Integer
    Dim vSMachineNumber As Long
    Dim vSEnrollNumber As String
    Dim vSEnrollNumber_Str As String
    Dim vVerifyMode As Long
    Dim vInOutMode As Long
    Dim vYear As Long
    Dim vMonth As Long
    Dim vDay As Long
    Dim vHour As Long
    Dim vMinute As Integer
    Dim vsec As Long
    Dim Wcode As Long
    Dim vErrorCode As Long
    Dim sLogDate As String
    Dim EDev As Boolean
    Dim vMachineNumber As String
    Dim ReadTypeInOut As String
    Dim DeviceSerialNo As Integer
    Dim Sen As System.Object
    Dim Evn As System.EventArgs
    Dim DeviceCount As Integer
    Dim notCon As String

    Private Sub frmView_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            Timer1.Enabled = False
            Call Frm_Clear(Me)
            DivCode = "01"

            'gsSql = "Data Source=PRANESH\EXP;Initial Catalog=BbAtten;Persist Security Info=True;User ID=punch;Password=punch"
            'gsSql = "Data Source=PRANESH\SQLEXPRESS;Initial Catalog=BbAtten;Persist Security Info=True;User ID=punch;Password=punch"
            'gsSql = "Data Source=SERVER\SQLEXPRESS;Initial Catalog=BbAtten;Persist Security Info=True;User ID=punch;Password=punch" 'JAYSAN
            gsSql = "Data Source=103.224.34.72;Initial Catalog=BbAtten;Persist Security Info=True;User ID=punch;Password=punch" 'JAYSAN


            gDbConnection.ConnectionString = gsSql
            gDbConnection.Open()

            gsSql = "select count(*) from PrGenInOut where lPunch > '2021/07/17' "
            Dim gDsLock As New DataSet
            DataSet_Filling(gDsLock, gsSql)
            If gDsLock.Tables(0).Rows.Count > 0 Then
                ' If Val(gDsLock.Tables(0).Rows(0).Item(0)) > 1000000000 Then
                'MessageBox.Show("Your 20 Months Trial Peried was Experied." & vbNewLine & "Please Contact B&B Software...")
                ' End
                'End If
            End If

                DeviceCount = 0
            gsSql = "select * from PrMacIpAdd order by cReadInOut, nSrno " 'nSrno, cIpNo, nMacNo, nPwd, cMake, cReadInOut
            DataSet_Filling(gDsDeviceIp, gsSql)
            If gDsDeviceIp.Tables(0).Rows.Count = 0 Then
                MessageBox.Show("First Fill IP Address...")
                Me.Close()
            End If
            DwnCnt = 0
            IpCnt = 1
            notCon = ""
            Call AttnShiftGridStucture()
            Call AttnGridFill()

            BetweenPunch = 0
            gsSql = "select nBetPunch from PrAttParam "
            Dim gDsParaChk As New DataSet
            DataSet_Filling(gDsParaChk, gsSql)
            If gDsParaChk.Tables(0).Rows.Count > 0 Then
                BetweenPunch = gDsParaChk.Tables(0).Rows(0).Item("nBetPunch")
            End If
            If BetweenPunch <= 1 Then BetweenPunch = 2
            Timer1.Enabled = True
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub CardWrite(ByVal CardNo As String, ByVal PunchTm As String)
        If CDate(PunchTm) < CDate("2019/06/25 23:59:00") Then Exit Sub
        Try
            gsSql = "insert into PrCardInOut(cCardNo, lPunchTime, nDeviceSno, cInOutFlg, cEmpCode, cRead) values('" _
                    & Trim(CardNo) & "','" & Trim(PunchTm) & "'," & DeviceSerialNo & ",'" & ReadTypeInOut & "', '', 'D')"
            LineInsertAdapeter(gsSql)
        Catch ex As Exception
            'asdf
        End Try
    End Sub


    Private Sub Essl_Connect(ByVal IpAddress As String, ByVal MachineNo As Integer, ByVal FirmVers As Integer, ByVal InOutType As String)
        Try
            If InOutType.Trim = "I" Or InOutType.Trim = "O" Then
                bConn = AxCZKEM1.Connect_Net(Trim(IpAddress), 4370) 'this coding only in Out separate devices
            Else
                bConn = False
            End If
            If bConn Then
                'MessageBox.Show("connect")
                vMachineNumber = MachineNo
                If FirmVers = 10 Then
                    Call Essl_DownLoad_10(IpAddress.Trim)
                ElseIf FirmVers = 9 Then
                    Call Essl_DownLoad_09(IpAddress.Trim)
                Else
                    Timer1.Enabled = True
                End If
            Else
                notCon = notCon & " " & IpAddress & vbNewLine
                'MessageBox.Show("not")
                AxCZKEM1.Disconnect()
                Timer1.Enabled = True
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub Essl_DownLoad_10(ByVal IpIpNo As String)
        'MessageBox.Show("001")
        AxCZKEM1.EnableDevice(vMachineNumber, False)
        If AxCZKEM1.ReadGeneralLogData(vMachineNumber) Then
            'MessageBox.Show("002")
            'MessageBox.Show("003")
            While AxCZKEM1.SSR_GetGeneralLogData(vMachineNumber, vSEnrollNumber_Str, vVerifyMode, vInOutMode, vYear, vMonth, vDay, vHour, vMinute, vsec, Wcode)
                'MessageBox.Show("004")
                sLogDate = CStr(vYear) & "/" & Format(vMonth, "0#") & "/" & Format(vDay, "0#") & " " & Format(vHour, "0#") & ":" & Format(vMinute, "0#") & ":" & Format(vsec, "0#")
                'MessageBox.Show("005")
                Call CardWrite(vSEnrollNumber_Str.Trim, sLogDate.Trim)
                'MessageBox.Show(vSEnrollNumber_Str.ToString.Trim & " ~ " & sLogDate.Trim)
                'End
            End While
            If AxCZKEM1.ClearGLog(vMachineNumber) = True Then
                AxCZKEM1.RefreshData(vMachineNumber)
            End If
        End If
        EDev = AxCZKEM1.EnableDevice(vMachineNumber, True)
        AxCZKEM1.Disconnect()
        Timer1.Enabled = True
    End Sub

    Private Sub Essl_DownLoad_09(ByVal IpIpNo As String)
        If AxCZKEM1.ReadAllGLogData(vMachineNumber) Then
            AxCZKEM1.EnableDevice(vMachineNumber, False)
            While AxCZKEM1.GetAllGLogData(vMachineNumber, vTMachineNumber, vSEnrollNumber, vSMachineNumber, vVerifyMode, vInOutMode, vYear, vMonth, vDay, vHour, vMinute)
                sLogDate = CStr(vYear) & "/" & Format(vMonth, "0#") & "/" & Format(vDay, "0#") & " " & Format(vHour, "0#") & ":" & Format(vMinute, "0#")
                Call CardWrite(vSEnrollNumber.Trim, sLogDate.Trim)
            End While
            AxCZKEM1.ClearGLog(vMachineNumber)
            AxCZKEM1.RefreshData(vMachineNumber)
            AxCZKEM1.EnableDevice(vMachineNumber, True)
            AxCZKEM1.Disconnect()
        End If
        Timer1.Enabled = True
    End Sub

    Private Sub Timer1_Tick(ByVal sender As Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        If DeviceCount < gDsDeviceIp.Tables(0).Rows.Count Then
            Timer1.Enabled = False
            DeviceSerialNo = gDsDeviceIp.Tables(0).Rows(DeviceCount).Item("nSrno")
            ReadTypeInOut = gDsDeviceIp.Tables(0).Rows(DeviceCount).Item("cReadInOut")
            Call Essl_Connect(gDsDeviceIp.Tables(0).Rows(DeviceCount).Item("cIpNo"), gDsDeviceIp.Tables(0).Rows(DeviceCount).Item("nMacNo"), gDsDeviceIp.Tables(0).Rows(DeviceCount).Item("nVersion"), gDsDeviceIp.Tables(0).Rows(DeviceCount).Item("cReadInOut"))
            DeviceCount += 1
        Else
            Timer1.Enabled = False
            Call DdDn()
            End
        End If
    End Sub

    Private Sub DdDn()
        Call NewEmployeesAdding()
        gsSql = "select a.*, b.cEmpCode as EmpCd from PrCardInOut a, BbPAGen..PrEmpMas b where ltrim(a.cEmpCode) = '' and a.cRead = 'D' and b.cCardNo = a.cCardNo "
        Dim gDsDdDn As New DataSet
        DataSet_Filling(gDsDdDn, gsSql)
        For Each DdDnRow As DataRow In gDsDdDn.Tables(0).Rows
            Call CardToGenPunch(DdDnRow("EmpCd"), DdDnRow("cCardNo"), DdDnRow("lPunchTime"), DdDnRow("cInOutFlg"), DdDnRow("nDeviceSno"))
        Next
        Call ReadPunchMove()
        Timer1.Enabled = False
        Call StgOne("ALL")
        'Call StgOne("AAACJ")
        If notCon.Trim <> "" Then
            MessageBox.Show("Please check, The following device is not connected..." & vbNewLine & notCon)
        End If
        End
    End Sub

    Private Sub CardToGenPunch(ByVal EmpCd As String, ByVal CardNo As String, ByVal PunchDateTime As Date, ByVal InOutFlag As String, ByVal DeviceSeriNo As Int16)
        Try
            gsSql = "update PrCardInOut set cEmpCode = '" & EmpCd & "', cRead = 'R' where cCardNo = '" & CardNo _
                    & "' and lPunchTime = '" & Format(PunchDateTime, "yyyy/MM/dd HH:mm:ss") & "' and cInOutFlg = '" _
                    & InOutFlag.Trim & "' "
            LineUpdateAdapeter(gsSql)
            BetFrom = PunchDateTime.AddMinutes((BetweenPunch * -1))
            BetTo = PunchDateTime.AddMinutes(BetweenPunch)
            gsSql = "select * from PrGenInOut where cEmpCode = '" & EmpCd & "' and lPunch between '" & Format(BetFrom, "yyyy/MM/dd HH:mm:ss") _
                    & "' and '" & Format(BetTo, "yyyy/MM/dd HH:mm:ss") & "' and cInOutFlg = '" & InOutFlag.Trim & "' "
            Dim gDsGenChk As New DataSet
            DataSet_Filling(gDsGenChk, gsSql)
            If gDsGenChk.Tables(0).Rows.Count = 0 Then
                gsSql = "insert into PrGenInOut(cEmpCode, lPunch, cStatus, cInOutFlg, nDeviceSno) values('" _
                        & Strings.Left(Trim(EmpCd), 5) & "','" & Format(PunchDateTime, "yyyy/MM/dd HH:mm:ss") _
                        & "','D','" & InOutFlag.Trim & "'," & DeviceSeriNo & ")"
                LineInsertAdapeter(gsSql)
            Else
                'gsSql = "insert into PrCardBakupIO(cCardNo, lPunchTime, cEmpCode, cRead, cInOutFlg, nDeviceSno) values('" _
                '        & CardNo & "','" & Format(PunchDateTime, "yyyy/MM/dd HH:mm:ss") & "','" & EmpCd & "','R','" _
                '        & InOutFlag.Trim & "'," & DeviceSeriNo & ")"
                'LineInsertAdapeter(gsSql)
            End If
        Catch ex As Exception
            'messagebox.show("afas")
        End Try
    End Sub

    Private Sub ReadPunchMove()
        ''READ PUNCH DELETE
        gsSql = "delete PrCardInOut Where cRead = 'R' "
        LineDeleteAdapeter(gsSql)
    End Sub

   Private Sub NewEmployeesAdding()
        Dim OverTimeMinimuim As String
        Dim OtElig As Boolean
        OverTimeMinimuim = 0
        OtElig = False
        gsSql = "select * from BbAtten..PrShiftMas where cShift = 'AAA'"
        Dim gDsSfMax As New DataSet
        DataSet_Filling(gDsSfMax, gsSql)
        If gDsSfMax.Tables(0).Rows.Count > 0 Then
            OtElig = gDsSfMax.Tables(0).Rows(0).Item("cOtAllowed")
            OverTimeMinimuim = gDsSfMax.Tables(0).Rows(0).Item("nOtMinimum")
        End If

        EmpCd = ""
        gsSql = "select isnull(max(cEmpCode),'') from BbPAGen..PrEmpMas "
        Dim gDsEmpMax As New DataSet
        DataSet_Filling(gDsEmpMax, gsSql)
        If gDsEmpMax.Tables(0).Rows.Count > 0 Then
            EmpCd = gDsEmpMax.Tables(0).Rows(0).Item(0).ToString.Trim
        End If

        gsSql = "select distinct cCardNo from PrCardInOut where cCardNo not in (select cCardNo from BbPAGen..PrEmpMas) "
        Dim gDsCardNo As New DataSet
        DataSet_Filling(gDsCardNo, gsSql)
        For Each NewEmpRow As DataRow In gDsCardNo.Tables(0).Rows
            EmpCd = Next_Code(EmpCd.Trim, 5)
            gsSql = "insert into  BbPAGen..PrEmpMas(cDivCode, cEmpCode, cEmpName, ccatg, cDeptCode, cfhname, cDesgName, csex, lbirthdate, " _
                    & "ljoindate, cpfflag, cPfNo, besielig, cesino, cesilocat, cbkacno, nweekoff, bdaflag, cTickNo, cFPfNo, lresigndate, " _
                    & "creason, bWorking, cPayType, cBankCode, cShiftType, cGenCode, cEGrpCode, lPfdate, lEsiDate, cPanNo, cCardNo, cMailId, " _
                    & "cBranCode, cPhone, cMobile, cBankAcNm, cCadre, cNatWrk, cWrkCnCode, cAttnFrom, nEePfPer, nErPfper, nErFpfPer, nEeEsiPer, " _
                    & "nErEsiPer, nEePfCeil, nErPfCeil, bLunchDedu, nLunchBrk, nOtMin, bOtSalCalc, cSalIssue, cWeekStart, nOtFact) values ('" _
                    & DivCode & "', '" & Trim(EmpCd) & "','" & NewEmpRow("cCArdNo") & "','A0','A0','','-','M','','" & Format(Now, "yyyy/MM/dd") _
                    & "','A','',0,'','','',1,1,'" & NewEmpRow("cCArdNo") & "','','','',1,'C','','R','AAA', '','','','','" & NewEmpRow("cCArdNo") _
                    & "','','A0','','','','W', 'B', '','R', 0, 0, 0, 0, 0, 0, 0, 0, 0, " & OverTimeMinimuim & "," & IIf(OtElig, 1, 0) & ",'M','', 12)"
            LineInsertAdapeter(gsSql)
            gsSql = "insert into BbPAGen..PrEmpPer(cEmpCode, cAdd1, cAdd2, cAdd3, cCityName, cPinCode, " _
                    & "cStateName, cQual, cBlood, nExpYear, nExpMonth, cConPerson, cPerMail, cPerMobile, " _
                    & "cComAdd1, cComAdd2, cComAdd3, cComCity, cComState, cComPin) values('" _
                    & Trim(EmpCd) & "','','','','','','','','',0,0,'','','','','','','','','') "
            LineInsertAdapeter(gsSql)
        Next
    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub

    Protected Overrides Sub Finalize()
        MyBase.Finalize()
    End Sub




End Class
