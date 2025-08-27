Public Class frmMasParam
    Dim Rft As String
    Dim InPn, OutPn As Integer
    Dim HlMn, FlMn, OpMn As Integer
    Dim TmpHr, TmpMin As Single
    Dim cString As String
    Dim vEnrollNumber As Long
    Dim vRet As Boolean
    Dim vEMachineNumber As Integer
    Dim vTMachineNumber As Integer
    Dim vSMachineNumber As Long
    Dim vSEnrollNumber As Long
    Dim vVerifyMode As Long
    Dim vInOutMode As Long
    Dim vYear As Long
    Dim vMonth As Long
    Dim vDay As Long
    Dim vHour As Long
    Dim vMinute As Integer
    Dim vErrorCode As Long
    Dim sLogDate As String
    Dim EDev As Boolean
    Dim vMachineNumber As Integer
    Dim Sb As Integer

    Public Sub pprModify()
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, True, True, False, False, False, False, False)
        MDI.ToolStripLabel3.Text = "MODIFICATION"
        grp01.Enabled = True
        grp03.Enabled = True
        Call RetData()
    End Sub

    Private Sub frmSetParam_Deactivate(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Deactivate
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, False, False, False, False, False, False, False)
        Mode = ""
        MDI.ToolStripLabel1.Text = ""
        MDI.ToolStripLabel3.Text = ""
        MDI.MenuStrip.Visible = True
    End Sub

    Private Sub frmSetParam_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Me.MdiParent = MDI
        Me.Dock = DockStyle.Fill
        MDI.ToolStripLabel1.Text = "PARAMETER"
        MDI.ToolStripLabel3.Text = ""
        MDI.MenuStrip.Visible = False
        cmbWeek.Items.Clear()
        For SbCnt = 1 To 7
            cmbWeek.Items.Add(Format(CDate("2005/05/" & SbCnt), "dddd") & " ~ " & SbCnt)
        Next

        'PRESENT
        cmbSPH.Items.Clear()
        cmbSPH.Items.Add("Present")
        cmbSPH.Items.Add("Holiday")
        cmbSPH.Items.Add("Compensate Work")
        cmbSPL.Items.Clear()
        cmbSPL.Items.Add("Present")
        cmbSPL.Items.Add("Leave")
        cmbSPL.Items.Add("Compensate Work")
        cmbSPW.Items.Clear()
        cmbSPW.Items.Add("Present")
        cmbSPW.Items.Add("Weekly Off")
        cmbSPW.Items.Add("Compensate Work")
        'LEAVE AND WEEKLY OFF
        cmbSLWA.Items.Clear()
        cmbSLWA.Items.Add("Leave")
        cmbSLWA.Items.Add("Weekly Off")
        cmbSLWP.Items.Clear()
        cmbSLWP.Items.Add("Present")
        cmbSLWP.Items.Add("Leave")
        cmbSLWP.Items.Add("Weekly Off")
        cmbSLWP.Items.Add("Compensate Work")
        'LEAVE AND HOLIDAY
        cmbSLHA.Items.Clear()
        cmbSLHA.Items.Add("Leave")
        cmbSLHA.Items.Add("Holiday")
        cmbSLHP.Items.Clear()
        cmbSLHP.Items.Add("Present")
        cmbSLHP.Items.Add("Leave")
        cmbSLHP.Items.Add("Holiday")
        cmbSLHP.Items.Add("Compensate Work")
        'WEEKLY OFF AND HOLIDAY
        cmbSHWA.Items.Clear()
        cmbSHWA.Items.Add("HoliDay")
        cmbSHWA.Items.Add("Weekly Off")
        cmbSHWP.Items.Clear()
        cmbSHWP.Items.Add("Present")
        cmbSHWP.Items.Add("Holiday")
        cmbSHWP.Items.Add("Weekly Off")
        cmbSHWP.Items.Add("Compensate Work")
        'HOLIDAY AND WEEKLY OFF AND LEAVE
        cmbSAA.Items.Clear()
        cmbSAA.Items.Add("Holiday")
        cmbSAA.Items.Add("Weekly Off")
        cmbSAA.Items.Add("Leave")
        cmbSAP.Items.Clear()
        cmbSAP.Items.Add("Present")
        cmbSAP.Items.Add("Holiday")
        cmbSAP.Items.Add("Weekly Off")
        cmbSAP.Items.Add("Leave")
        cmbSAP.Items.Add("Compensate Work")

        'ATTENDANCE POLICIES
        cmbInCons.Items.Clear()
        cmbInCons.Items.Add("Actual Punch Time")
        cmbInCons.Items.Add("Shift Start Time")
        cmbCalcSt.Items.Clear()
        cmbCalcSt.Items.Add("Actual Punch Time")
        cmbCalcSt.Items.Add("Shift Start Time")
        cmbBfStTm.Items.Clear()
        cmbBfStTm.Items.Add("YES")
        cmbBfStTm.Items.Add("NO")

        Call pprReset()
    End Sub


    Public Sub pprNew()
        Call Frm_Clear(Me)
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, True, True, False, False, False, False, False)
        MDI.ToolStripLabel3.Text = "NEW"
        grp01.Enabled = True
        grp03.Enabled = True
    End Sub

    Public Sub pprReset()
        Call Frm_Clear(Me)
        MDI.ToolStripLabel3.Text = ""
        gsSql = "select * from BbPAGen..PrParam where cDivCode ='" & DivCode & "' "
        Dim gDataSetParam As New DataSet
        Call DataSet_Filling(gDataSetParam, gsSql)
        If gDataSetParam.Tables(0).Rows.Count > 0 Then
            Call Mdi_ToolBar_Ctrl(False, True, False, False, False, False, True, False, False, False, False, False)
        Else
            Call Mdi_ToolBar_Ctrl(True, True, False, False, False, False, True, False, False, False, False, False)
        End If
        Call Frm_Clear(Me)
        Call RetData()
        grp01.Enabled = False
        grp03.Enabled = False
        Call AttnGridFill()
    End Sub

    Public Sub pprSave()
        If Val(txtMinAge.Text) < 16 Then MsgBox("Should be enter Minimum Age > 16 ...") : Exit Sub
        If Val(txtRet.Text) < Val(txtMinAge.Text) Then MsgBox("Should be enter Retied Age > Minimum Age ...") : Exit Sub
        If optJan.Checked = False And optApr.Checked = False Then MsgBox("Should be Select Bonus Calculate Period of ...") : Exit Sub
        If optR03.Checked Then
            Rft = "T"
        ElseIf optR02.Checked Then
            Rft = "F"
        Else
            Rft = "P"
        End If
        If Val(txtOutPun.Text) > 20 Then txtOutPun.Text = 20
        If optWeek.Checked = False And optOff.Checked = False Then MsgBox("Should be Select Shift Change Type ...") : Exit Sub
        If optWeek.Checked = True And cmbWeek.SelectedIndex = -1 Then MsgBox("Should be Select Week Day for Shift Change  ...") : Exit Sub
        If optFar.Checked = False And optRev.Checked = False Then MsgBox("Should be Select Shift Rotation Type ...") : Exit Sub
        'status discution
        If cmbSPH.SelectedIndex = -1 Then MsgBox("Should be Select If Employee is PRESENT on HOLIDAY Status...") : Exit Sub
        If cmbSPL.SelectedIndex = -1 Then MsgBox("Should be Select If Employee is PRESENT on LEAVE Status...") : Exit Sub
        If cmbSPW.SelectedIndex = -1 Then MsgBox("Should be Select If Employee is PRESENT on WEEKLY OFF Status...") : Exit Sub
        If cmbSLWA.SelectedIndex = -1 Then MsgBox("Should be Select If LEAVE and WEEKLY OFF on Same Day and If Emloyee is ABSENT Status...") : Exit Sub
        If cmbSLWP.SelectedIndex = -1 Then MsgBox("Should be Select If LEAVE and WEEKLY OFF on Same Day and If Emloyee is PRESENT Status...") : Exit Sub
        If cmbSLHA.SelectedIndex = -1 Then MsgBox("Should be Select If LEAVE and HOLIDAY on Same Day and If Emloyee is ABSENT Status...") : Exit Sub
        If cmbSLHP.SelectedIndex = -1 Then MsgBox("Should be Select If LEAVE and HOLIDAY on Same Day and If Emloyee is PRESENT Status...") : Exit Sub
        If cmbSHWA.SelectedIndex = -1 Then MsgBox("Should be Select If HOLIDAY and WEEKLY OFF on Same Day and If Emloyee is ABSENT Status...") : Exit Sub
        If cmbSHWP.SelectedIndex = -1 Then MsgBox("Should be Select If HOLIDAY and WEEKLY OFF on Same Day and If Emloyee is PRESENT Status...") : Exit Sub
        If cmbSAA.SelectedIndex = -1 Then MsgBox("Should be Select If HOLIDAY and WEEKLY OFF and LEAVE on Same Day and If Emloyee is ABSENT Status...") : Exit Sub
        If cmbSAP.SelectedIndex = -1 Then MsgBox("Should be Select If HOLIDAY and WEEKLY OFF and LEAVE on Same Day and If Emloyee is PRESENT Status...") : Exit Sub
        'attendance policies
        If Val(txtHalf.Text) <= 0 Then MsgBox("Should be Enter Half Day Attendance Minimum Minute...") : Exit Sub
        If Val(txtFull.Text) <= 0 Then MsgBox("Should be Enter Full Day Attendance Minimum Minute...") : Exit Sub
        If cmbInCons.SelectedIndex = -1 Then MsgBox("Should be Select Considered IN Punch as...") : Exit Sub
        If cmbCalcSt.SelectedIndex = -1 Then MsgBox("Should be Select Total Hours Calculation Should Start from...") : Exit Sub
        If cmbBfStTm.SelectedIndex = -1 Then MsgBox("Should be Select Work done before shift start time should be Considered as Over Time (OT)...") : Exit Sub
        ' ''TmpHr = Int(Val(txtOpen))
        ' ''TmpMin = Val(txtOpen) - TmpHr
        OpMn = 1
        ''''    TmpHr = Int(Val(txtInPun))
        ''''    TmpMin = Val(txtInPun) - TmpHr
        ''''    InPn = math.Round(((TmpHr * 60) + (TmpMin * 100)), 0)
        TmpHr = Int(Val(txtOutPun.Text))
        TmpMin = Val(txtOutPun.Text) - TmpHr
        OutPn = Math.Round(((TmpHr * 60) + (TmpMin * 100)), 0)
        TmpHr = Int(Val(txtHalf.Text))
        TmpMin = Val(txtHalf.Text) - TmpHr
        HlMn = Math.Round(((TmpHr * 60) + (TmpMin * 100)), 0)
        TmpHr = Int(Val(txtFull.Text))
        TmpMin = Val(txtFull.Text) - TmpHr
        FlMn = Math.Round(((TmpHr * 60) + (TmpMin * 100)), 0)

        If Mode = "ADD" Then
            gsSql = "insert into BbPAGen..PrParam (cdivcode, ccompfno, nminage, nretage, cauthname, " _
                    & "cauthdesg, nmaxleav, cdadiffvar, nOtSal, nBonCeil, " _
                    & "nBonPer, cBonStart, nLeaveSur, nEpfCeil, nEesiCeil, " _
                    & "nCpfCeil, nCfpfCeil, nCesiCeil, cRofType) values ('" _
                    & DivCode & "','" & Trim(txtComPf.Text) & "'," & Val(txtMinAge.Text) _
                    & "," & Val(txtRet.Text) & ",'" & Strings.Left(txtAuth.Text.Trim, 100) & "','" _
                    & Strings.Left(txtDesg.Text.Trim, 100) & "'," & Val(txtLevCeil.Text) _
                    & ",'" & IIf(chkDa.Checked, "E003", "") & "'," & Val(txtOt.Text) _
                    & "," & Val(txtBonCeil.Text) & "," & Val(txtBonPer.Text) _
                    & ",'" & IIf(optApr.Checked = True, "A", "J") & "'," & Val(txtSur.Text) _
                    & "," & Val(txtEpf.Text) & "," & Val(txtEEsi.Text) & "," & Val(txtCpf.Text) _
                    & ",0," & Val(txtEEsi.Text) & ",'" & Rft & "')"
            LineInsertAdapeter(gsSql)
            gsSql = "insert into BbAtten..PrAttParam(cDivCode, cSfChgType, cSfRotType, nSfWeekDay, cSPH, cSPL, cSPW, cSLWA, cSLWP, " _
                    & "cSLHA, cSLHP, cSHWA, cSHWP, cSAA, cSAP, nInAcc, nOutAcc, nBetPunch, nGraceIn, nGraceOut, nHalfMin, nFullMin, " _
                    & "cInCons, cInCalc, cBfSfSt, nOpenMin) values('" _
                    & DivCode & "','" & IIf(optWeek.Checked, "W", "O") & "','" & IIf(optFar.Checked, "F", "R") _
                    & "'," & Val(Fun_GetString(cmbWeek.Text, 2, " ~ ")) & ",'" & Strings.Left(Trim(cmbSPH.Text), 1) _
                    & "','" & Strings.Left(Trim(cmbSPL.Text), 1) & "','" & Strings.Left(Trim(cmbSPW.Text), 1) _
                    & "','" & Strings.Left(Trim(cmbSLWA.Text), 1) & "','" & Strings.Left(Trim(cmbSLWP.Text), 1) _
                    & "','" & Strings.Left(Trim(cmbSLHA.Text), 1) & "','" & Strings.Left(Trim(cmbSLHP.Text), 1) _
                    & "','" & Strings.Left(Trim(cmbSHWA.Text), 1) & "','" & Strings.Left(Trim(cmbSHWP.Text), 1) _
                    & "','" & Strings.Left(Trim(cmbSAA.Text), 1) & "','" & Strings.Left(Trim(cmbSAP.Text), 1) _
                    & "'," & Val(InPn) & "," & Val(OutPn) & "," & Val(txtBetw.Text) & "," & Val(txtLateIn.Text) & "," _
                    & Val(txtErOut.Text) & "," & Val(HlMn) & "," & Val(FlMn) & ",'" & Strings.Left(Trim(cmbInCons.Text), 1) _
                    & "','" & Strings.Left(Trim(cmbCalcSt.Text), 1) & "','" & Strings.Left(Trim(cmbBfStTm.Text), 1) _
                    & "', " & Val(OpMn) & ")"
            LineInsertAdapeter(gsSql)

            Call MsgFlash("Data Saved Successfully", Me)
        ElseIf Mode = "MOD" Then
            gsSql = "update BbPAGen..PrParam set ccompfno = '" & txtComPf.Text _
                    & "', nminage = " & Val(txtMinAge.Text) & ", nretage = " & Val(txtRet.Text) _
                    & ", cauthname = '" & Strings.Left(txtAuth.Text.Trim, 100) _
                    & "', cauthdesg = '" & Strings.Left(txtDesg.Text.Trim, 100) _
                    & "', nmaxleav = " & Val(txtLevCeil.Text) _
                    & ", cdadiffvar = '" & IIf(chkDa.Checked, "E003", "") _
                    & "', nOtSal = " & Val(txtOt.Text) & ", nBonCeil = " & Val(txtBonCeil.Text) _
                    & ", nBonPer = " & Val(txtBonPer.Text) _
                    & ", cBonStart = '" & IIf(optApr.Checked = True, "A", "J") _
                    & "', nLeaveSur = " & Val(txtSur.Text) _
                    & ", nEpfCeil = " & Val(txtEpf.Text) _
                    & ", nEesiCeil = " & Val(txtEEsi.Text) _
                    & ", nCpfCeil = " & Val(txtCpf.Text) _
                    & ", nCesiCeil = " & Val(txtEEsi.Text) _
                    & ", cRofType = '" & Rft _
                    & "' where cdivcode = '" & DivCode & "' "
            LineUpdateAdapeter(gsSql)
            gsSql = "update BbAtten..PrAttParam set cSfChgType = '" & IIf(optWeek.Checked, "W", "O") _
                    & "', cSfRotType = '" & IIf(optFar.Checked, "F", "R") _
                    & "', nSfWeekDay = " & Val(Fun_GetString(cmbWeek.Text, 2, " ~ ")) _
                    & ", cSPH = '" & Strings.Left(Trim(cmbSPH.Text), 1) & "', cSPL = '" & Strings.Left(Trim(cmbSPL.Text), 1) _
                    & "', cSPW = '" & Strings.Left(Trim(cmbSPW.Text), 1) & "', cSLWA = '" & Strings.Left(Trim(cmbSLWA.Text), 1) _
                    & "', cSLWP = '" & Strings.Left(Trim(cmbSLWP.Text), 1) & "', cSLHA = '" & Strings.Left(Trim(cmbSLHA.Text), 1) _
                    & "', cSLHP = '" & Strings.Left(Trim(cmbSLHP.Text), 1) & "', cSHWA = '" & Strings.Left(Trim(cmbSHWA.Text), 1) _
                    & "', cSHWP = '" & Strings.Left(Trim(cmbSHWP.Text), 1) & "', cSAA = '" & Strings.Left(Trim(cmbSAA.Text), 1) _
                    & "', cSAP = '" & Strings.Left(Trim(cmbSAP.Text), 1) & "', nInAcc = " & Val(InPn) _
                    & ", nOutAcc = " & Val(OutPn) & ", nBetPunch = " & Val(txtBetw.Text) _
                    & ", nGraceIn = " & Val(txtLateIn.Text) & ", nGraceOut = " & Val(txtErOut.Text) _
                    & ", nHalfMin = " & Val(HlMn) & ", nFullMin = " & Val(FlMn) _
                    & ", cInCons = '" & Strings.Left(Trim(cmbInCons.Text), 1) & "', cInCalc = '" & Strings.Left(Trim(cmbCalcSt.Text), 1) _
                    & "', cBfSfSt = '" & Strings.Left(Trim(cmbBfStTm.Text), 1) & "', nOpenMin = " & Val(OpMn) _
                    & " where cDivCode = '" & DivCode & "' "
            LineUpdateAdapeter(gsSql)
            Call MsgFlash("Data Updated Successfully", Me)
        End If
        Call pprReset()
    End Sub

    Private Sub RetData()
        gsSql = "select * from BbPAGen..PrParam where cDivCode = '" & DivCode & "' "
        Dim gDataSetPayParam As New DataSet
        Call DataSet_Filling(gDataSetPayParam, gsSql)
        If gDataSetPayParam.Tables(0).Rows.Count > 0 Then
            If Not IsDBNull(gDataSetPayParam.Tables(0).Rows(0).Item("ccompfno")) Then txtComPf.Text = gDataSetPayParam.Tables(0).Rows(0).Item("ccompfno")
            If Not IsDBNull(gDataSetPayParam.Tables(0).Rows(0).Item("nminage")) Then txtMinAge.Text = gDataSetPayParam.Tables(0).Rows(0).Item("nminage")
            If Not IsDBNull(gDataSetPayParam.Tables(0).Rows(0).Item("nretage")) Then txtRet.Text = gDataSetPayParam.Tables(0).Rows(0).Item("nretage")
            If Not IsDBNull(gDataSetPayParam.Tables(0).Rows(0).Item("nmaxleav")) Then txtLevCeil.Text = gDataSetPayParam.Tables(0).Rows(0).Item("nmaxleav")
            If Not IsDBNull(gDataSetPayParam.Tables(0).Rows(0).Item("nLeaveSur")) Then txtSur.Text = gDataSetPayParam.Tables(0).Rows(0).Item("nLeaveSur")
            If Not IsDBNull(gDataSetPayParam.Tables(0).Rows(0).Item("nOtSal")) Then txtOt.Text = gDataSetPayParam.Tables(0).Rows(0).Item("nOtSal")
            If Not IsDBNull(gDataSetPayParam.Tables(0).Rows(0).Item("nBonCeil")) Then txtBonCeil.Text = gDataSetPayParam.Tables(0).Rows(0).Item("nBonCeil")
            If Not IsDBNull(gDataSetPayParam.Tables(0).Rows(0).Item("nBonPer")) Then txtBonPer.Text = gDataSetPayParam.Tables(0).Rows(0).Item("nBonPer")
            chkDa.Checked = False
            If Not IsDBNull(gDataSetPayParam.Tables(0).Rows(0).Item("cdadiffvar")) Then
                If gDataSetPayParam.Tables(0).Rows(0).Item("cdadiffvar") = "E003" Then chkDa.Checked = True
            End If
            If Not IsDBNull(gDataSetPayParam.Tables(0).Rows(0).Item("cAuthName")) Then txtAuth.Text = gDataSetPayParam.Tables(0).Rows(0).Item("cAuthName")
            If Not IsDBNull(gDataSetPayParam.Tables(0).Rows(0).Item("cAuthDesg")) Then txtDesg.Text = gDataSetPayParam.Tables(0).Rows(0).Item("cAuthDesg").ToString.Trim
            optJan.Checked = False
            optApr.Checked = False
            If Not IsDBNull(gDataSetPayParam.Tables(0).Rows(0).Item("cBonStart")) Then
                If gDataSetPayParam.Tables(0).Rows(0).Item("cBonStart") = "J" Then
                    optJan.Checked = True
                ElseIf gDataSetPayParam.Tables(0).Rows(0).Item("cBonStart") = "A" Then
                    optApr.Checked = True
                End If
            End If
            If Not IsDBNull(gDataSetPayParam.Tables(0).Rows(0).Item("nEpfCeil")) Then txtEpf.Text = gDataSetPayParam.Tables(0).Rows(0).Item("nEpfCeil")
            If Not IsDBNull(gDataSetPayParam.Tables(0).Rows(0).Item("nEesiCeil")) Then txtEEsi.Text = gDataSetPayParam.Tables(0).Rows(0).Item("nEesiCeil")
            If Not IsDBNull(gDataSetPayParam.Tables(0).Rows(0).Item("nCpfCeil")) Then txtCpf.Text = gDataSetPayParam.Tables(0).Rows(0).Item("nCpfCeil")
            'If Not IsDBNull(gDataSetPayParam.Tables(0).Rows(0).Item("nCfpfCeil")) Then txtcFpf.Text = gDataSetPayParam.Tables(0).Rows(0).Item("nCfpfCeil")
            'If Not IsDBNull(gDataSetPayParam.Tables(0).Rows(0).Item("nCesiCeil")) Then txtCEsi.Text = gDataSetPayParam.Tables(0).Rows(0).Item("nCesiCeil")
            If Not IsDBNull(gDataSetPayParam.Tables(0).Rows(0).Item("cRofType")) Then
                If gDataSetPayParam.Tables(0).Rows(0).Item("cRofType") = "F" Then
                    optR02.Checked = True
                ElseIf gDataSetPayParam.Tables(0).Rows(0).Item("cRofType") = "T" Then
                    optR03.Checked = True
                Else
                    optR01.Checked = True
                End If
            Else
                optR01.Checked = True
            End If
        End If
        '' ATTENDANCE PARAMETER
        gsSql = "select * from BbAtten..PrAttParam where cDivCode = '" & DivCode & "' "
        Dim gDataSetAttnParam As New DataSet
        Call DataSet_Filling(gDataSetAttnParam, gsSql)
        If gDataSetAttnParam.Tables(0).Rows.Count > 0 Then
            optWeek.Checked = False
            optOff.Checked = False
            optFar.Checked = False
            optRev.Checked = False
            If gDataSetAttnParam.Tables(0).Rows(0).Item("cSfChgType") = "W" Then
                optWeek.Checked = True
            Else
                optOff.Checked = True
            End If
            If gDataSetAttnParam.Tables(0).Rows(0).Item("cSfRotType") = "F" Then
                optFar.Checked = True
            Else
                optRev.Checked = True
            End If
            If Not IsDBNull(gDataSetAttnParam.Tables(0).Rows(0).Item("nOpenMin")) Then
                TmpHr = Int(gDataSetAttnParam.Tables(0).Rows(0).Item("nOpenMin") / 60)
                TmpMin = Math.Round((gDataSetAttnParam.Tables(0).Rows(0).Item("nOpenMin") - (TmpHr * 60)) / 100, 2)
                'txtOpen.Text = Format(Math.Round(TmpHr + TmpMin, 2), "#.00")
            End If
            If Not IsDBNull(gDataSetAttnParam.Tables(0).Rows(0).Item("nOutAcc")) Then
                TmpHr = Int(gDataSetAttnParam.Tables(0).Rows(0).Item("nOutAcc") / 60)
                TmpMin = Math.Round((gDataSetAttnParam.Tables(0).Rows(0).Item("nOutAcc") - (TmpHr * 60)) / 100, 2)
                txtOutPun.Text = Format(Math.Round(TmpHr + TmpMin, 2), "#.00")
            End If
            If Not IsDBNull(gDataSetAttnParam.Tables(0).Rows(0).Item("nBetPunch")) Then txtBetw.Text = gDataSetAttnParam.Tables(0).Rows(0).Item("nBetPunch")
            If Not IsDBNull(gDataSetAttnParam.Tables(0).Rows(0).Item("nGraceIn")) Then txtLateIn.Text = gDataSetAttnParam.Tables(0).Rows(0).Item("nGraceIn")
            If Not IsDBNull(gDataSetAttnParam.Tables(0).Rows(0).Item("nGraceOut")) Then txtErOut.Text = gDataSetAttnParam.Tables(0).Rows(0).Item("nGraceOut")
            If Not IsDBNull(gDataSetAttnParam.Tables(0).Rows(0).Item("nHalfMin")) Then
                TmpHr = Int(gDataSetAttnParam.Tables(0).Rows(0).Item("nHalfMin") / 60)
                TmpMin = Math.Round((gDataSetAttnParam.Tables(0).Rows(0).Item("nHalfMin") - (TmpHr * 60)) / 100, 2)
                txtHalf.Text = Format(Math.Round(TmpHr + TmpMin, 2), "#.00")
            End If
            If Not IsDBNull(gDataSetAttnParam.Tables(0).Rows(0).Item("nFullMin")) Then
                TmpHr = Int(gDataSetAttnParam.Tables(0).Rows(0).Item("nFullMin") / 60)
                TmpMin = Math.Round((gDataSetAttnParam.Tables(0).Rows(0).Item("nFullMin") - (TmpHr * 60)) / 100, 2)
                txtFull.Text = Format(Math.Round(TmpHr + TmpMin, 2), "#.00")
            End If
            If IsDBNull(gDataSetAttnParam.Tables(0).Rows(0).Item("nSfWeekDay")) Then
                cmbWeek.SelectedIndex = -1
            Else
                Call Cbo_ItemFind(cmbWeek, 2, gDataSetAttnParam.Tables(0).Rows(0).Item("nSfWeekDay"))
            End If
            Call cbo_IF(cmbSPH, IIf(IsDBNull(gDataSetAttnParam.Tables(0).Rows(0).Item("cSPH")), "", gDataSetAttnParam.Tables(0).Rows(0).Item("cSPH")))
            Call cbo_IF(cmbSPL, IIf(IsDBNull(gDataSetAttnParam.Tables(0).Rows(0).Item("cSPL")), "", gDataSetAttnParam.Tables(0).Rows(0).Item("cSPL")))
            Call cbo_IF(cmbSPW, IIf(IsDBNull(gDataSetAttnParam.Tables(0).Rows(0).Item("cSPW")), "", gDataSetAttnParam.Tables(0).Rows(0).Item("cSPW")))
            Call cbo_IF(cmbSLWA, IIf(IsDBNull(gDataSetAttnParam.Tables(0).Rows(0).Item("cSLWA")), "", gDataSetAttnParam.Tables(0).Rows(0).Item("cSLWA")))
            Call cbo_IF(cmbSLWP, IIf(IsDBNull(gDataSetAttnParam.Tables(0).Rows(0).Item("cSLWP")), "", gDataSetAttnParam.Tables(0).Rows(0).Item("cSLWP")))
            Call cbo_IF(cmbSLHA, IIf(IsDBNull(gDataSetAttnParam.Tables(0).Rows(0).Item("cSLHA")), "", gDataSetAttnParam.Tables(0).Rows(0).Item("cSLHA")))
            Call cbo_IF(cmbSLHP, IIf(IsDBNull(gDataSetAttnParam.Tables(0).Rows(0).Item("cSLHP")), "", gDataSetAttnParam.Tables(0).Rows(0).Item("cSLHP")))
            Call cbo_IF(cmbSHWA, IIf(IsDBNull(gDataSetAttnParam.Tables(0).Rows(0).Item("cSHWA")), "", gDataSetAttnParam.Tables(0).Rows(0).Item("cSHWA")))
            Call cbo_IF(cmbSHWP, IIf(IsDBNull(gDataSetAttnParam.Tables(0).Rows(0).Item("cSHWP")), "", gDataSetAttnParam.Tables(0).Rows(0).Item("cSHWP")))
            Call cbo_IF(cmbSAA, IIf(IsDBNull(gDataSetAttnParam.Tables(0).Rows(0).Item("cSAA")), "", gDataSetAttnParam.Tables(0).Rows(0).Item("cSAA")))
            Call cbo_IF(cmbSAP, IIf(IsDBNull(gDataSetAttnParam.Tables(0).Rows(0).Item("cSAP")), "", gDataSetAttnParam.Tables(0).Rows(0).Item("cSAP")))
            Call cbo_IF(cmbInCons, IIf(IsDBNull(gDataSetAttnParam.Tables(0).Rows(0).Item("cInCons")), "", gDataSetAttnParam.Tables(0).Rows(0).Item("cInCons")))
            Call cbo_IF(cmbCalcSt, IIf(IsDBNull(gDataSetAttnParam.Tables(0).Rows(0).Item("cInCalc")), "", gDataSetAttnParam.Tables(0).Rows(0).Item("cInCalc")))
            Call cbo_IF(cmbBfStTm, IIf(IsDBNull(gDataSetAttnParam.Tables(0).Rows(0).Item("cBfSfSt")), "", gDataSetAttnParam.Tables(0).Rows(0).Item("cBfSfSt")))
        End If

    End Sub

    Private Sub cbo_IF(ByVal cmbCmb As ComboBox, ByVal FndFnd As String)
        Dim ItmFnd As Integer

        For ItmFnd = cmbCmb.Items.Count - 1 To -1 Step -1
            cmbCmb.SelectedIndex = ItmFnd
            If ItmFnd = -1 Then Exit For
            If Strings.Left(Trim(cmbCmb.Text), 1) = Trim(FndFnd) Then Exit For
        Next
    End Sub

    Private Sub txtBonCeil_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtBonCeil.KeyPress, txtBonPer.KeyPress, txtLevCeil.KeyPress, txtMinAge.KeyPress, txtOt.KeyPress, txtRet.KeyPress, txtSur.KeyPress
        e.KeyChar = Numeric_Only(e.KeyChar)
    End Sub

    Private Sub txtDesg_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtDesg.KeyDown, txtBonCeil.KeyDown, txtBonPer.KeyDown, txtComPf.KeyDown, txtAuth.KeyDown, txtLevCeil.KeyDown, txtMinAge.KeyDown, txtRet.KeyDown, txtSur.KeyDown, txtDesg.KeyDown
        If e.KeyCode = 13 Then
            SendKeys.Send("{TAB}")
        End If
    End Sub


    Private Sub txtLevCeil_Validating(ByVal sender As Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles txtLevCeil.Validating
        e.Cancel = text_numeric_valid(txtLevCeil, Mode, "", 365, "LEAVE CEILING")
    End Sub

    Private Sub txtMin_Validating(ByVal sender As Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles txtMinAge.Validating
        e.Cancel = text_numeric_valid(txtMinAge, Mode, 12, "", "Minimum Age")
    End Sub

    Private Sub txtOt_Validating(ByVal sender As Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles txtOt.Validating
        Call text_numeric_valid(txtOt, Mode, "", 300, "OT salary (Maximum Trible Wages) Factor %")
    End Sub

    Private Sub txtRet_Validating(ByVal sender As Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles txtRet.Validating
        e.Cancel = text_numeric_valid(txtRet, Mode, Val(txtMinAge.Text), "", "Retied Age")
    End Sub



    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        'gsSql = "exec ('CREATE          PROCEDURE [dbo].[sp_Mas_EmpCatg]" & Chr(13) _
        '& "				@FrCatg	varchar(50)," & Chr(13) _
        '& "				@ToCatg	varchar(50)" & Chr(13) _
        '& "as" & Chr(13) _
        '& "begin" & Chr(13) _
        '& "	select	" & Chr(13) _
        '& "		a.*, b.cCatgName, c.cDeptName, a.cDesgName, f.cShiftName" & Chr(13) _
        '& "	from" & Chr(13) _
        '& "		BbPAGen..PrEmpMas a, " & Chr(13) _
        '& "		BbPAGen..PrCategory b," & Chr(13) _
        '& "		BbPAGen..PrDeptMas c," & Chr(13) _
        '& "		PrShiftMas f" & Chr(13) _
        '& "	where " & Chr(13) _
        '& "		a.bWorking	= 1 AND" & Chr(13) _
        '& "		b.cCatg		= a.cCatg AND" & Chr(13) _
        '& "		b.cCatgName between @FrCatg AND @ToCatg  AND" & Chr(13) _
        '& "		c.cDeptCode	= a.cDeptCode AND" & Chr(13) _
        '& "		f.cShift	= a.cGenCode" & Chr(13) _
        '& "	order by " & Chr(13) _
        '& "		b.cCatgName, a.cEmpName" & Chr(13) _
        '& "end" & Chr(13) _
        '& "')"
        'gConnection.Execute(gsSql)
    End Sub

    Private Sub Label12_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Label12.Click

    End Sub

    Private Sub Label16_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Label16.Click

    End Sub

    Private Sub Label13_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Label13.Click

    End Sub
End Class