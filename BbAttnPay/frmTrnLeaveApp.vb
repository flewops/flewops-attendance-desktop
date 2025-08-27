Public Class frmTrnLeaveApp
    Dim gDataSetNavi As New DataSet
    Dim NaviRowIndex As Single
    Dim TbEmpl As DataTable
    Dim TbLeave As DataTable
    Dim TbStat As DataTable
    Dim TbAdj As DataTable
    Dim TbAll As DataTable
    Dim DRow As DataRow
    'Dim Sb, Bb, Kb As Integer
    Dim SbCnt, KbCnt As Integer
    Dim Row1 As DataRow
    Dim EmpCd, SancCd As String
    Dim SelectFrom As String
    Dim WeekOff As Integer
    Dim SvDate As Date
    Dim LvYr As String
    Dim LvDayAlw As Double
    Dim LvAdj As Double
    Dim LvBal As Double
    Dim CeilLvDays As Int16
    Dim IncrDate As Date
    Dim MaxPri As Integer
    Dim TotLeveAdj As Single
    Dim BrnCd As String
    Dim ChkFlg As Boolean
    Dim AccYear As Integer
    Dim CompWork, CompTake As Double
    Dim DummyDate As Date

    Public Sub pprReset()
        Call Mdi_ToolBar_Ctrl(True, True, True, False, False, False, True, True, False, False, False, False)
        MDI.ToolStripLabel3.Text = ""
        Call Frm_Clear(Me)
        grdEmp.Visible = False
        grdEmp.Width = Me.Width - 10
        grdEmp.Height = Me.Height - 55
        grdLeave.Height = Me.Height - 326
        grdAll.Height = Me.Height - 2
        TbLeave.Clear()
        TbAdj.Clear()
        TbAll.Clear()
        grdLeave.Refresh()
        SelectFrom = ""
        EmpCd = ""
        SancCd = ""
        gsSql = "select distinct cEmpCode from BbAtten..PrLeavTrnHd where cLvYear = '" & AccYear & "' "
        gDataSetNavi.Clear()
        Call DataSet_Filling(gDataSetNavi, gsSql)
        NaviRowIndex = 0
    End Sub

    Public Sub pprNew()
        Call Mdi_ToolBar_Ctrl(False, False, False, True, True, True, True, False, False, False, False, False)
        MDI.ToolStripLabel3.Text = "NEW"
        Call Frm_Clear(Me)
        grdEmp.Visible = True
        txtDoc.ReadOnly = True
        txtEmp.ReadOnly = False
        txtEnroll.ReadOnly = True
        txtCard.ReadOnly = True
        txtDept.ReadOnly = True
        txtDesg.ReadOnly = True
        dtpTo.Enabled = False
        EmpCd = ""
        LvYr = AccYear
        TbEmpl.DefaultView.RowFilter = Nothing
        SelectFrom = "E"
        txtEmp.Focus()
    End Sub

    Public Sub pprPlus()
        'If Mode = "ADD" Then
        '    dRow = Tbbrn.NewRow
        '    dRow("SNo") = Tbbrn.Rows.Count + 1
        '    dRow("DesgNam") = ""
        '    dRow("mode") = "ADD"
        '    dRow("Code") = ""
        '    Tbbrn.Rows.Add(dRow)
        'End If
    End Sub


    Public Sub pprMinus()
        'For Each dRow As DataRow In Tbbrn.Select
        '    If dRow("SNo") = grdBrn.Rows.Count And dRow("mode") = "ADD" Then
        '        dRow.Delete()
        '    End If
        '    Tbbrn.AcceptChanges()
        '    grdBrn.Refresh()
        'Next
    End Sub

    Public Sub pprModify()
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, False, True, False, False, False, False, False)
        MDI.ToolStripLabel3.Text = "MODIFY"
        Call Frm_Clear(Me)
        grdEmp.Visible = True
        txtDoc.ReadOnly = True
        txtEmp.ReadOnly = False
        txtEnroll.ReadOnly = True
        txtCard.ReadOnly = True
        txtDept.ReadOnly = True
        txtDesg.ReadOnly = True
        dtpTo.Enabled = False
        EmpCd = ""
        SancCd = ""
        LvYr = AccYear
        SelectFrom = "E"
        TbEmpl.DefaultView.RowFilter = "FMod = 'Y'"
        txtEmp.Focus()
    End Sub

    Public Sub pprSave()
        If Mode = "ADD" Or Mode = "MOD" Then
            If EmpCd.Trim = "" Or txtEmp.Text.Trim = "" Then MessageBox.Show("Should be Select Employee Name...") : Exit Sub
            If SancCd.Trim = "" Or txtSanc.Text.Trim = "" Then MessageBox.Show("Should be Select Sanction Authority Name...") : Exit Sub
            If Val(txtDays.Text) = 0 Then MessageBox.Show("Should be Enter On Duty Days...") : Exit Sub
            If txtPurpose.Text.Trim = "" Then
                If MessageBox.Show("Purpose Is Empty. Are You Save The Data ?", "PURPOSE", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.No Then
                    Exit Sub
                End If
            End If
            LeaveDateAdjust()
            LvDayAlw = Val(txtDays.Text)
            LvAdj = 0
            For Each DdRr In TbAdj.Rows
                LvAdj += Val(DdRr("AdjDays"))
            Next
            LvBal = LvDayAlw - LvAdj
            If LvBal <> 0 Then MessageBox.Show("The Total Leave Days <> sum of Individual Leave days. Check It...") : Exit Sub
        End If
        If Mode = "ADD" Then
            txtDoc.Text = 0
            gsSql = "select isnull(max(nLvNo),0) from BbAtten..PrLeavTrnHd where cLvYear = '" _
                    & AccYear & "' "
            Dim gDataSetMax As New DataSet
            Call DataSet_Filling(gDataSetMax, gsSql)
            If gDataSetMax.Tables(0).Rows.Count > 0 Then
                txtDoc.Text = gDataSetMax.Tables(0).Rows(0).Item(0)
            End If
            txtDoc.Text = Val(txtDoc.Text) + 1
            gsSql = "insert into BbAtten..PrLeavTrnHd(cDivCode, cLvYear, nLvNo, cEmpCode, lAplyDate, lFrDate, " _
                    & "lToDate, cReason, cSancCode, nLvDays) values('" & DivCode & "','" & AccYear _
                    & "'," & Val(txtDoc.Text) & ",'" & EmpCd & "','" & Format(dtpDoc.Value, "yyyy/MM/dd") _
                    & "','" & Format(dtpFrom.Value, "yyyy/MM/dd") & "','" & Format(dtpTo.Value, "yyyy/MM/dd") _
                    & "','" & Trim(txtPurpose.Text) & "','" & SancCd.Trim & "'," & Val(txtDays.Text) & ")"
            LineInsertAdapeter(gsSql)
            Call LineInsert()
            For Each DdRr In TbEmpl.Rows
                If DdRr("FEmpCd") = EmpCd.Trim Then
                    DdRr("FMod") = "Y"
                    Exit For
                End If
            Next
            Call MsgFlash("Record Successfully Inserted...", Me)
        ElseIf Mode = "MOD" Then
            gsSql = "Update BbAtten..PrLeavTrnHd set lAplyDate = '" & Format(dtpDoc.Value, "yyyy/MM/dd") _
                    & "', lFrDate = '" & Format(dtpFrom.Value, "yyyy/MM/dd") _
                    & "', lToDate = '" & Format(dtpTo.Value, "yyyy/MM/dd") _
                    & "', cReason = '" & Trim(txtPurpose.Text) _
                    & "', cSancCode = '" & SancCd.Trim & "', nLvDays = " & Val(txtDays.Text) _
                    & " where cDivCode = '" & DivCode & "' and cLvYear = '" & LvYr _
                    & "' and nLvNo = " & Val(txtDoc.Text) & " and cEmpCode = '" & EmpCd & "'"
            LineUpdateAdapeter(gsSql)
            Call LineDelete()
            Call LineInsert()
            Call MsgFlash("Record Successfully Modified...", Me)
        ElseIf Mode = "DEL" Then
            If MessageBox.Show("Are You Delete the DATA ?", "BBHRMS", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.Yes Then
                Call LineDelete()
                gsSql = "delete from BbAtten..PrLeavTrnHd where cDivCode = '" & DivCode & "' and cLvYear = '" & LvYr _
                        & "' and nLvNo = " & Val(txtDoc.Text) & " and cEmpCode = '" & EmpCd & "'"
                LineDeleteAdapeter(gsSql)
                Call MsgFlash("Record Successfully Deleted...", Me)
            End If
        End If
    End Sub


    Private Sub LineInsert()
        SbCnt = 1
        For Each DdRr In TbAll.Rows
            gsSql = "insert into BbAtten..PrLeavTrnLn(cDivCode, cLvYear, nLvNo, nLvSno, cEmpCode,cLeaveNo, lLeavDate, cLeavDay, bTake) values('" _
                    & DivCode & "','" & AccYear & "'," & Val(txtDoc.Text) & "," & SbCnt & ",'" & EmpCd & "','" & DdRr("AlLvCd") & "','" _
                    & DdRr("AlDateYMD") & "','" & DdRr("AlLvFlg") & "', 0)"
            LineInsertAdapeter(gsSql)
            If DdRr("AlLvCd") <> "A1" Then
                gsSql = "update BbPAGen..PrLeavAlw set nTakeDay = nTakeDay + " & DdRr("AlDay") & " where cEmpCode = '" & EmpCd & "' and cPrYear = '" & AccYear _
                        & "' and cLeaveNo = '" & DdRr("AlLvCd") & "'"
                LineUpdateAdapeter(gsSql)
            Else
                CompTake = DdRr("AlDay")
                gsSql = "select * from BbAtten..PrCompWork where cEmpCode = '" & EmpCd & "' and lLeaveDate < '2005/01/01' "
                Dim gDataSetComp As New DataSet
                Call DataSet_Filling(gDataSetComp, gsSql)
                If gDataSetComp.Tables(0).Rows.Count > 0 Then
                    'EQUEAL POSTING
                    For Each dtRow As DataRow In gDataSetComp.Tables(0).Rows
                        If CompTake > 0 Then
                            If CompTake = 1 Then
                                If dtRow("cWork") = "X" Then
                                    gsSql = "update BbAtten..PrCompWork set lLeaveDate = '" & DdRr("AlDateYMD") & "' where cEmpCode = '" & EmpCd _
                                            & "' and lCompDate = '" & Format(dtRow("lCompDate"), "yyyy/MM/dd") & "' AND cWork = '" & dtRow("cWork") & "' "
                                    LineUpdateAdapeter(gsSql)
                                    CompTake = 0
                                End If
                            Else
                                If dtRow("cWork") <> "X" Then
                                    gsSql = "update BbAtten..PrCompWork set lLeaveDate = '" & DdRr("AlDateYMD") & "' where cEmpCode = '" & EmpCd _
                                            & "' and lCompDate = '" & Format(dtRow("lCompDate"), "yyyy/MM/dd") & "' AND cWork = '" & dtRow("cWork") & "' "
                                    LineUpdateAdapeter(gsSql)
                                    CompTake = 0
                                End If
                            End If
                        End If
                    Next

                    'FULL DAY ADJUST IN TOW HALF DAY
                    If CompTake = 1 Then
                        For Each dtRow As DataRow In gDataSetComp.Tables(0).Rows
                            If CompTake > 0 Then
                                If CompTake = 1 Then
                                    If dtRow("cWork") <> "X" Then
                                        gsSql = "update BbAtten..PrCompWork set lLeaveDate = '" & DdRr("AlDateYMD") & "' where cEmpCode = '" & EmpCd _
                                                & "' and lCompDate = '" & Format(dtRow("lCompDate"), "yyyy/MM/dd") & "' AND cWork = '" & dtRow("cWork") & "' "
                                        LineUpdateAdapeter(gsSql)
                                        CompTake -= 0.5
                                    End If
                                Else
                                    If dtRow("cWork") <> "X" Then
                                        gsSql = "update BbAtten..PrCompWork set lLeaveDate = '" & DdRr("AlDateYMD") & "' where cEmpCode = '" & EmpCd _
                                                & "' and lCompDate = '" & Format(dtRow("lCompDate"), "yyyy/MM/dd") & "' AND cWork = '" & dtRow("cWork") & "' "
                                        LineUpdateAdapeter(gsSql)
                                        CompTake = 0
                                    End If
                                End If
                            End If
                        Next
                    ElseIf CompTake > 0 Then    'FULL ATTENDANCE SPLIT TWO HALF DAY
                        For Each dtRow As DataRow In gDataSetComp.Tables(0).Rows
                            If CompTake > 0 Then

                                If dtRow("cWork") = "X" Then
                                    'DELETE FULL DAY ENTRY
                                    gsSql = "delete BbAtten..PrCompWork where cEmpCode = '" & EmpCd _
                                            & "' and lCompDate = '" & Format(dtRow("lCompDate"), "yyyy/MM/dd") & "' "
                                    LineDeleteAdapeter(gsSql)
                                    'morning
                                    gsSql = "Insert into BbAtten..PrCompWork(cEmpCode, lCompDate, cWork, lLeaveDate) values('" _
                                            & EmpCd & "','" & Format(dtRow("lCompDate"), "yyyy/MM/dd") & "','M', '' )"
                                    LineInsertAdapeter(gsSql)
                                    'Evening
                                    gsSql = "Insert into BbAtten..PrCompWork(cEmpCode, lCompDate, cWork, lLeaveDate) values('" _
                                            & EmpCd & "','" & Format(dtRow("lCompDate"), "yyyy/MM/dd") & "','E', '' )"
                                    LineInsertAdapeter(gsSql)
                                    'UPDATE
                                    gsSql = "update BbAtten..PrCompWork set lLeaveDate = '" & DdRr("AlDateYMD") _
                                            & "' where cEmpCode = '" & EmpCd & "' and lCompDate = '" _
                                            & Format(dtRow("lCompDate"), "yyyy/MM/dd") & "' AND cWork = 'M' "
                                    LineUpdateAdapeter(gsSql)
                                    CompTake = 0
                                End If
                            End If
                        Next
                    End If
                End If
            End If
            SbCnt += 1
        Next
        gsSql = "select max(lAttDate) from BbAtten..PrInOutPun "
        Dim gDataSetMaxDt As New DataSet
        Call DataSet_Filling(gDataSetMaxDt, gsSql)
        For Each DdRr In TbAll.Rows
            If CDate(DdRr("AlDateYMD")) <= gDataSetMaxDt.Tables(0).Rows(0).Item(0) Then
                Call DailyAtt(EmpCd.Trim, CDate(DdRr("AlDateYMD")))
            End If
        Next
        DummyDate = dtpFrom.Value
        For Bb = 1 To Val(txtDays.Text)
            Call DailyAtt(EmpCd.Trim, DummyDate)
            DummyDate = DummyDate.AddDays(1)
        Next
    End Sub

    Private Sub LineDelete()
        gsSql = "select * from BbAtten..PrLeavTrnLn where cDivCode = '" & DivCode & "' and cLvYear = '" & LvYr & "' and nLvNo = " _
                & Val(txtDoc.Text) & " and cEmpCode = '" & EmpCd & "'"
        Dim gDataSetDelLn As New DataSet
        Call DataSet_Filling(gDataSetDelLn, gsSql)
        For Each DlDlRow As DataRow In gDataSetDelLn.Tables(0).Rows
            If DlDlRow("cLeaveNo").ToString.Trim <> "A1" Then
                gsSql = "update BbPAGen..PrLeavAlw set nTakeDay = nTakeDay - " & IIf(DlDlRow("cLeavDay").ToString.Trim = "T", 1, 0.5) _
                        & " where cEmpCode = '" & EmpCd & "' and cPrYear = '" & AccYear & "' and cLeaveNo = '" & DlDlRow("cLeaveNo") & "'"
                LineUpdateAdapeter(gsSql)
            Else
                gsSql = "update BbAtten..PrCompWork set lLeaveDate = '' where cEmpCode = '" & EmpCd & "' and lLeaveDate = '" _
                        & Format(DlDlRow("lLeavDate"), "yyyy/MM/dd") & "'"
                LineUpdateAdapeter(gsSql)
            End If
            gsSql = "Delete from BbAtten..PrLeavTrnLn where cDivCode = '" & DivCode _
                    & "' and cLvYear = '" & LvYr & "' and nLvNo = " & Val(txtDoc.Text) _
                    & " and nLvSno = " & DlDlRow("nLvSno") & " and cEmpCode = '" & EmpCd & "'"
            LineDeleteAdapeter(gsSql)
            Call DailyAtt(EmpCd.Trim, DlDlRow("lLeavDate"))
        Next
        gsSql = "select max(lAttDate) from BbAtten..PrInOutPun "
        Dim gDataSetDelUp As New DataSet
        Call DataSet_Filling(gDataSetDelUp, gsSql)
        For Each DlDlRow As DataRow In gDataSetDelLn.Tables(0).Rows
            If DlDlRow("lLeavDate") <= gDataSetDelUp.Tables(0).Rows(0).Item(0) Then
                Call DailyAtt(EmpCd.Trim, DlDlRow("lLeavDate"))
            End If
        Next
    End Sub

    Public Sub pprDelete()
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, False, True, False, False, False, False, False)
        MDI.ToolStripLabel3.Text = "DELETE"
        Call Frm_Clear(Me)
        grdEmp.Visible = True
        txtDoc.ReadOnly = True
        txtEmp.ReadOnly = False
        txtEnroll.ReadOnly = True
        txtCard.ReadOnly = True
        txtDept.ReadOnly = True
        txtDesg.ReadOnly = True
        dtpTo.Enabled = False
        EmpCd = ""
        SancCd = ""
        SelectFrom = "E"
        TbEmpl.DefaultView.RowFilter = "FMod = 'Y'"
        LvYr = AccYear
        txtEmp.Focus()
    End Sub

    Public Sub pprFind()
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, True, True, False, False, False, False, False)
        MDI.ToolStripLabel3.Text = "FIND"
        Call Frm_Clear(Me)
        grdEmp.Visible = True
        txtDoc.ReadOnly = True
        txtEmp.ReadOnly = False
        txtEnroll.ReadOnly = True
        txtCard.ReadOnly = True
        txtDept.ReadOnly = True
        txtDesg.ReadOnly = True
        dtpTo.Enabled = False
        EmpCd = ""
        SancCd = ""
        LvYr = AccYear
        SelectFrom = "E"
        TbEmpl.DefaultView.RowFilter = "FMod = 'Y'"
        txtEmp.Focus()
    End Sub

    Private Sub frmSetBrn_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.MdiParent = MDI
        MDI.ToolStripLabel1.Text = "LEAVE APPLY"
        MDI.ToolStripLabel3.Text = ""
        MDI.MenuStrip.Visible = False
        Me.Dock = DockStyle.Fill
        MDI.Refresh()
        dtpFrom.MinDate = CDate(gdProcessDate.Year & "/01/01")
        dtpFrom.MaxDate = CDate((gdProcessDate.Year + 1) & "/01/01")
        dtpFrom.MaxDate = dtpFrom.MaxDate.AddDays(-1)
        AccYear = Year(gdProcessDate)
        Call GridStru()
        Call EmployeeFill()
        Call pprReset()
    End Sub

    Private Sub frmSetupBank_Deactivate(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Deactivate
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, False, False, False, False, False, False, False)
        Mode = ""
        MDI.ToolStripLabel1.Text = ""
        MDI.ToolStripLabel3.Text = ""
        MDI.MenuStrip.Visible = True
        MDI.Refresh()
    End Sub

    Private Sub GridStru()
        'EMPLOYEE NAME FIND
        TbEmpl = New DataTable()
        TbEmpl.Columns.Add(New DataColumn("FEnrl", GetType(String)))
        TbEmpl.Columns.Add(New DataColumn("FEmpName", GetType(String)))
        TbEmpl.Columns.Add(New DataColumn("FBranName", GetType(String)))
        TbEmpl.Columns.Add(New DataColumn("FDept", GetType(String)))
        TbEmpl.Columns.Add(New DataColumn("FDesg", GetType(String)))
        TbEmpl.Columns.Add(New DataColumn("FCadre", GetType(String)))
        TbEmpl.Columns.Add(New DataColumn("FWork", GetType(String)))
        TbEmpl.Columns.Add(New DataColumn("FEmpCd", GetType(String)))
        TbEmpl.Columns.Add(New DataColumn("FMod", GetType(String)))
        grdEmp.DataSource = TbEmpl
        grdEmp.Refresh()
        Call Grid_Coloum(grdEmp, True, True, 16, 16, "FEnrl", "Enroll No", 60, "", 0)
        Call Grid_Coloum(grdEmp, True, True, 16, 16, "FEmpName", "Employee Name", 250, "", 0)
        Call Grid_Coloum(grdEmp, True, True, 16, 16, "FBranName", "Branch", 250, "", 0)
        Call Grid_Coloum(grdEmp, True, True, 16, 16, "FDept", "Department", 150, "", 0)
        Call Grid_Coloum(grdEmp, True, True, 16, 16, "FDesg", "Designation", 150, "", 0)
        Call Grid_Coloum(grdEmp, True, True, 16, 16, "FCadre", "Cadre", 100, "", 0)
        Call Grid_Coloum(grdEmp, True, True, 16, 16, "FWork", "Working Status", 100, "", 0)
        Call Grid_Coloum(grdEmp, True, False, 16, 16, "FEmpCd", "cEmpCode", 0, "", 0)
        Call Grid_Coloum(grdEmp, True, False, 16, 16, "FMod", "mode", 0, "", 0)

       
        'LEAVE DETIALS
        TbLeave = New DataTable()
        TbLeave.Columns.Add(New DataColumn("LvYear", GetType(String)))
        TbLeave.Columns.Add(New DataColumn("LvNo", GetType(String)))
        TbLeave.Columns.Add(New DataColumn("LvApDt", GetType(String)))
        TbLeave.Columns.Add(New DataColumn("LvDays", GetType(Single)))
        TbLeave.Columns.Add(New DataColumn("LvFrDt", GetType(String)))
        TbLeave.Columns.Add(New DataColumn("LvToDt", GetType(String)))
        TbLeave.Columns.Add(New DataColumn("LvDetl", GetType(String)))
        TbLeave.Columns.Add(New DataColumn("LvSanc", GetType(String)))
        grdLeave.DataSource = TbLeave
        grdLeave.Refresh()

        Call Grid_Coloum(grdLeave, True, True, 16, 16, "LvYear", "Leave Year", 50, "", 0)
        Call Grid_Coloum(grdLeave, True, True, 16, 16, "LvNo", "Doc No", 50, "", 0)
        Call Grid_Coloum(grdLeave, True, True, 16, 16, "LvApDt", "Doc Date", 80, "", 0)
        Call Grid_Coloum(grdLeave, True, True, 32, 64, "LvDays", "Days", 40, "", 0)
        Call Grid_Coloum(grdLeave, True, True, 16, 16, "LvFrDt", "From", 80, "", 0)
        Call Grid_Coloum(grdLeave, True, True, 16, 16, "LvToDt", "To", 80, "", 0)
        Call Grid_Coloum(grdLeave, True, True, 16, 16, "LvDetl", "Details", 120, "", 0)
        Call Grid_Coloum(grdLeave, True, True, 16, 16, "LvSanc", "Sanctioned", 120, "", 0)

        'Leave Adjustment
        TbAdj = New DataTable()
        TbAdj.Columns.Add(New DataColumn("AdjSno", GetType(Single)))
        TbAdj.Columns.Add(New DataColumn("AdjName", GetType(String)))
        TbAdj.Columns.Add(New DataColumn("AdjElig", GetType(Single)))
        TbAdj.Columns.Add(New DataColumn("AdjUsed", GetType(Single)))
        TbAdj.Columns.Add(New DataColumn("AdjBal", GetType(Single)))
        TbAdj.Columns.Add(New DataColumn("AdjDays", GetType(Single)))
        TbAdj.Columns.Add(New DataColumn("AdjFrom", GetType(String)))
        TbAdj.Columns.Add(New DataColumn("AdjTo", GetType(String)))
        TbAdj.Columns.Add(New DataColumn("AdjCode", GetType(String)))
        TbAdj.Columns.Add(New DataColumn("AdjFrDt", GetType(String)))
        TbAdj.Columns.Add(New DataColumn("AdjToDt", GetType(String)))
        TbAdj.Columns.Add(New DataColumn("AdjPri", GetType(Single)))
        TbAdj.Columns.Add(New DataColumn("AdjAbbr", GetType(String)))
        grdAdj.DataSource = TbAdj
        grdAdj.Refresh()

        Call Grid_Coloum(grdAdj, True, True, 32, 32, "AdjSno", "Sno", 40, "", 0)
        Call Grid_Coloum(grdAdj, True, True, 16, 16, "AdjName", "Leave Name", 140, "", 0)
        Call Grid_Coloum(grdAdj, True, True, 16, 64, "AdjElig", "Eligible", 60, "#0.00", 0)
        Call Grid_Coloum(grdAdj, True, True, 16, 64, "AdjUsed", "Used", 60, "#0.00", 0)
        Call Grid_Coloum(grdAdj, True, True, 16, 64, "AdjBal", "Balance", 60, "#0.00", 0)
        Call Grid_Coloum(grdAdj, False, True, 16, 64, "AdjDays", "Day", 50, "#0.00", 0)
        Call Grid_Coloum(grdAdj, True, True, 16, 16, "AdjFrom", "From " & Chr(13) & "Date", 80, "", 0)
        Call Grid_Coloum(grdAdj, True, True, 16, 16, "AdjTo", "To " & Chr(13) & "Date", 80, "", 0)
        Call Grid_Coloum(grdAdj, True, False, 16, 16, "AdjCode", "", 0, "", 0)
        Call Grid_Coloum(grdAdj, True, False, 16, 16, "AdjFrDt", "", 0, "", 0)
        Call Grid_Coloum(grdAdj, True, False, 16, 16, "AdjToDt", "", 0, "", 0)
        Call Grid_Coloum(grdAdj, True, True, 32, 32, "AdjPri", "Order", 50, "", 0)
        Call Grid_Coloum(grdAdj, True, False, 16, 16, "AdjAbbr", "", 0, "", 0)


        'ALL LEAVES
        TbAll = New DataTable()
        TbAll.Columns.Add(New DataColumn("AlYear", GetType(Single)))
        TbAll.Columns.Add(New DataColumn("AlDoc", GetType(Single)))
        TbAll.Columns.Add(New DataColumn("AlAbbr", GetType(String)))
        TbAll.Columns.Add(New DataColumn("AlDate", GetType(String)))
        TbAll.Columns.Add(New DataColumn("AlDay", GetType(Single)))
        TbAll.Columns.Add(New DataColumn("AlDateYMD", GetType(String)))
        TbAll.Columns.Add(New DataColumn("AlLvCd", GetType(String)))
        TbAll.Columns.Add(New DataColumn("AlLvFlg", GetType(String)))
        grdAll.DataSource = TbAll
        grdAll.Refresh()

        Call Grid_Coloum(grdAll, True, True, 32, 32, "AlYear", "Year", 50, "", 0)
        Call Grid_Coloum(grdAll, True, True, 16, 16, "AlDoc", "Doc.", 50, "", 0)
        Call Grid_Coloum(grdAll, True, True, 16, 16, "AlAbbr", "Head", 50, "", 0)
        Call Grid_Coloum(grdAll, True, True, 16, 16, "AlDate", "Date", 80, "", 0)
        Call Grid_Coloum(grdAll, True, True, 16, 64, "AlDay", "Day", 40, "#0.00", 0)
        Call Grid_Coloum(grdAll, True, False, 16, 16, "AlDateYMD", "", 0, "", 0)
        Call Grid_Coloum(grdAll, True, False, 16, 16, "AlLvCd", "", 0, "", 0)
        Call Grid_Coloum(grdAll, True, False, 16, 16, "AlLvFlg", "", 0, "", 0)

    End Sub

    Private Sub txtEmp_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtEmp.GotFocus
        SelectFrom = "E"
        If Mode = "ADD" Or Mode = "MOD" Then
            grdEmp.Height = Me.Height - 55
            grdEmp.Top = 52

            If txtEmp.Text.Trim = "" Then
                txtEmp.ReadOnly = False
                If Mode = "ADD" Then
                    TbEmpl.DefaultView.RowFilter = "FEmpName like '%" & txtEmp.Text.Trim & "%'"
                Else
                    TbEmpl.DefaultView.RowFilter = "FEmpName like '%" & txtEmp.Text.Trim & "%' and FMod = 'Y' "
                End If
                grdEmp.Visible = True
            End If
        End If
    End Sub

    Private Sub txtEmp_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtEmp.TextChanged, txtDesg.TextChanged, txtDept.TextChanged
        If Mode = "ADD" Or Mode = "MOD" Or Mode = "DEL" Or Mode = "FIND" Then
            TbEmpl.DefaultView.RowFilter = "FEmpName like '%" & txtEmp.Text.Trim & "%'"
        End If
    End Sub

    Private Sub grdEmp_CellMouseDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellMouseEventArgs) Handles grdEmp.CellMouseDoubleClick
        If SelectFrom.Trim = "E" Then
            If Mode = "ADD" Or Mode = "MOD" Or Mode = "DEL" Or Mode = "FIND" Then
                grdEmp.Visible = False
                gsSql = "select a.*, b.cDeptName from BbPAGen..PrEmpMas a, BbPAGen..PrDeptMas b " & "where a.cEmpCode = '" _
                        & grdEmp.CurrentRow.Cells("FEmpCd").Value.ToString.Trim & "' and b.cDeptCode = a.cDeptCode "
                Dim gDataSetEmp As New DataSet
                Call DataSet_Filling(gDataSetEmp, gsSql)
                If gDataSetEmp.Tables(0).Rows.Count > 0 Then
                    EmpCd = gDataSetEmp.Tables(0).Rows(0).Item("cEmpCode")
                    txtEmp.Text = gDataSetEmp.Tables(0).Rows(0).Item("cEmpName")
                    txtEnroll.Text = gDataSetEmp.Tables(0).Rows(0).Item("cTickNo")
                    txtCard.Text = gDataSetEmp.Tables(0).Rows(0).Item("cCardNo")
                    txtDept.Text = gDataSetEmp.Tables(0).Rows(0).Item("cDeptName")
                    txtDesg.Text = gDataSetEmp.Tables(0).Rows(0).Item("cDesgName")
                    WeekOff = gDataSetEmp.Tables(0).Rows(0).Item("nWeekOff") - 1
                    BrnCd = gDataSetEmp.Tables(0).Rows(0).Item("cBranCode")
                    txtDays.Text = ""
                    chkSec.Checked = False
                    Call Retrieve_Detail(gDataSetEmp.Tables(0).Rows(0).Item("cEmpCode"), AccYear)
                End If
                TbAdj.Clear()
                gsSql = "select a.*, b.cLeavDesc, b.cLeavAbbr from BbPAGen..PrLeavAlw a, BbPAGen..PrLeavMas b where a.cEmpCode = '" & EmpCd _
                        & "' and a.cPrYear = '" & AccYear & "' and b.cLeaveNo = a.cLeaveNo order by cLeaveNo desc "
                Dim gDsAdj As New DataSet
                Call DataSet_Filling(gDsAdj, gsSql)
                For Each DtRw As DataRow In gDsAdj.Tables(0).Rows
                    DRow = TbAdj.NewRow
                    DRow("AdjSno") = TbAdj.Rows.Count + 1
                    DRow("AdjName") = DtRw("cLeavDesc")
                    DRow("AdjElig") = Val(DtRw("nAlwDay"))
                    DRow("AdjUsed") = Val(DtRw("nTakeDay"))
                    DRow("AdjBal") = Val(DtRw("nAlwDay")) - Val(DtRw("nTakeDay"))
                    DRow("AdjDays") = 0
                    DRow("AdjFrom") = ""
                    DRow("AdjTo") = ""
                    DRow("AdjCode") = DtRw("cLeaveNo")
                    DRow("AdjFrDt") = ""
                    DRow("AdjToDt") = ""
                    DRow("AdjPri") = 0
                    DRow("AdjAbbr") = DtRw("cLeavAbbr")
                    TbAdj.Rows.Add(DRow)
                Next
                'compansate leave add
                CompWork = 0
                CompTake = 0
                gsSql = "select isnull(sum(case when cWork = 'X' then 1 else 0.5 end),0) as nAlwDay, isnull(sum(case when year(lLeaveDate) > 2005 then " _
                        & "(case when cWork = 'X' then 1 else 0.5 end) else 0 end),0) as nTakeDay from BbAtten..PrCompWork where cEmpCode = '" & EmpCd & "'"
                Dim gDsAlw As New DataSet
                DataSet_Filling(gDsAlw, gsSql)
                If gDsAlw.Tables(0).Rows.Count > 0 Then
                    CompWork = Val(gDsAlw.Tables(0).Rows(0).Item("nAlwDay"))
                    CompTake = Val(gDsAlw.Tables(0).Rows(0).Item("nTakeDay"))
                End If
                gsSql = "select b.cLeaveNo, b.cLeavDesc, b.cLeavAbbr from BbPAGen..PrLeavMas b where b.cLeaveNo = 'A1' "
                Dim gDsLosOf As New DataSet
                DataSet_Filling(gDsLosOf, gsSql)
                For Each DtRw As DataRow In gDsLosOf.Tables(0).Rows
                    DRow = TbAdj.NewRow
                    DRow("AdjSno") = TbAdj.Rows.Count + 1
                    DRow("AdjName") = DtRw("cLeavDesc")
                    DRow("AdjElig") = CompWork
                    DRow("AdjUsed") = CompTake
                    DRow("AdjBal") = CompWork - CompTake
                    DRow("AdjDays") = 0
                    DRow("AdjFrom") = ""
                    DRow("AdjTo") = ""
                    DRow("AdjCode") = DtRw("cLeaveNo")
                    DRow("AdjFrDt") = ""
                    DRow("AdjToDt") = ""
                    DRow("AdjPri") = 0
                    DRow("AdjAbbr") = DtRw("cLeavAbbr")
                    TbAdj.Rows.Add(DRow)
                Next
                txtEmp.ReadOnly = True
                txtDays.Focus()
            End If
        ElseIf SelectFrom.Trim = "S" Then
            SancCd = grdEmp.CurrentRow.Cells("FEmpCd").Value.ToString.Trim
            txtSanc.Text = grdEmp.CurrentRow.Cells("FEmpName").Value.ToString.Trim
            grdEmp.Visible = False
            txtSanc.ReadOnly = True
        End If
    End Sub

    Private Sub txtDays_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtDays.KeyPress
        If Not (e.KeyChar > "/" And e.KeyChar < ":" Or e.KeyChar = Chr(8) Or e.KeyChar = Chr(13)) Then
            If Not e.KeyChar = "." Then
                e.KeyChar = ""
            ElseIf e.KeyChar = "." Then
                If InStr(txtDays.Text, ".", CompareMethod.Text) > 0 Then
                    e.KeyChar = ""
                End If
            End If
        Else
            ' Numeric_Only = e.KeyChar
        End If
    End Sub

    Private Sub txtSanc_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSanc.GotFocus
        SelectFrom = "S"
        If Mode = "ADD" Or Mode = "MOD" Then
            grdEmp.Height = Me.Height - 130
            grdEmp.Top = 127
            If txtSanc.Text.Trim = "" Then
                txtSanc.ReadOnly = False
                TbEmpl.DefaultView.RowFilter = "FEmpName like '%" & txtSanc.Text.Trim & "%'"
                grdEmp.Visible = True
            End If
        End If
    End Sub

    Private Sub txtDetl_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtPurpose.KeyPress, txtSanc.KeyPress
        If e.KeyChar = "'" Then e.KeyChar = ""
    End Sub

    Private Sub txtDoc_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtDoc.KeyDown, dtpDoc.KeyDown, txtEmp.KeyDown, txtEnroll.KeyDown, txtCard.KeyDown, txtDays.KeyDown, txtDept.KeyDown, txtDesg.KeyDown, txtPurpose.KeyDown, dtpFrom.KeyDown, dtpTo.KeyDown, txtSanc.KeyDown
        If e.KeyCode = 13 Then SendKeys.Send("{TAB}")
    End Sub

    Private Sub dtpFrom_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles dtpFrom.Leave
        CeilLvDays = Math.Ceiling(Val(txtDays.Text))
        IncrDate = dtpFrom.Value
        If IncrDate.DayOfWeek = WeekOff Then
            IncrDate = IncrDate.AddDays(1)
        End If
        For Kb = 1 To CeilLvDays - 1
            IncrDate = IncrDate.AddDays(1)
            If IncrDate.DayOfWeek = WeekOff Then
                IncrDate = IncrDate.AddDays(1)
            End If
        Next
        dtpTo.Value = IncrDate
        Call LeaveDateAdjust()
    End Sub


    Public Sub pprNavi(ByVal pos As String)
        If gDataSetNavi.Tables(0).Rows.Count = 0 Then Exit Sub
        Select Case pos
            Case "FIRST"
                NaviRowIndex = 0
            Case "PREVIOUS"
                If NaviRowIndex <= 0 Then
                    MsgBox("First Record Reached..", vbInformation)
                    NaviRowIndex = 0
                Else
                    NaviRowIndex -= 1
                End If
            Case "NEXT"
                If NaviRowIndex >= gDataSetNavi.Tables(0).Rows.Count - 1 Then
                    MsgBox("Last Record Reached..", vbInformation)
                    NaviRowIndex = gDataSetNavi.Tables(0).Rows.Count - 1
                Else
                    NaviRowIndex += 1
                End If
            Case "LAST"
                NaviRowIndex = gDataSetNavi.Tables(0).Rows.Count - 1
        End Select
        Call Retrieve_Detail(gDataSetNavi.Tables(0).Rows(NaviRowIndex).Item("cEmpCode"), AccYear)
    End Sub

    Private Sub Retrieve_Detail(ByVal EmpEmp As String, ByVal YearYear As Integer)
        If Mode = "FIRST" Or Mode = "PREVIOUS" Or Mode = "NEXT" Or Mode = "LAST" Then
            gsSql = "select a.*, b.cDeptName from BbPAGen..PrEmpMas a, BbPAGen..PrDeptMas b " _
                    & "where a.cEmpCode = '" & EmpEmp & "' and b.cDeptCode = a.cDeptCode "
            Dim gDsRetHd As New DataSet
            DataSet_Filling(gDsRetHd, gsSql)
            If gDsRetHd.Tables(0).Rows.Count > 0 Then
                EmpCd = gDsRetHd.Tables(0).Rows(0).Item("cEmpCode")
                txtEmp.Text = gDsRetHd.Tables(0).Rows(0).Item("cEmpName")
                txtEnroll.Text = gDsRetHd.Tables(0).Rows(0).Item("cTickNo")
                txtCard.Text = gDsRetHd.Tables(0).Rows(0).Item("cCardNo")
                txtDept.Text = gDsRetHd.Tables(0).Rows(0).Item("cDeptName")
                txtDesg.Text = gDsRetHd.Tables(0).Rows(0).Item("cDesgName")
                WeekOff = gDsRetHd.Tables(0).Rows(0).Item("nWeekOff") - 1
            End If
        End If
        TbLeave.Clear()
        grdLeave.Refresh()
        gsSql = "select a.*, b.cEmpName from BbAtten..PrLeavTrnHd a, BbPAGen..PrEmpMas b where cLvYear = '" & YearYear _
                & "' and a.cEmpCode = '" & EmpEmp & "' and  b.cEmpCode = a.cSancCode "
        Dim gDsRetLn As New DataSet
        DataSet_Filling(gDsRetLn, gsSql)

        For Each DtRw As DataRow In gDsRetLn.Tables(0).Rows
            Row1 = TbLeave.NewRow()
            Row1.Item("LvYear") = DtRw("cLvYear")
            Row1.Item("LvNo") = DtRw("nLvNo")
            Row1.Item("LvApDt") = Format(DtRw("lAplyDate"), "dd/MM/yyyy")
            Row1.Item("LvDays") = DtRw("nLvDays")
            Row1.Item("LvFrDt") = Format(DtRw("lFrDate"), "dd/MM/yyyy")
            Row1.Item("LvToDt") = Format(DtRw("lToDate"), "dd/MM/yyyy")
            Row1.Item("LvDetl") = DtRw("cReason")
            Row1.Item("LvSanc") = DtRw("cEmpName")
            TbLeave.Rows.Add(Row1)
        Next

    End Sub

    Private Sub grdOd_CellMouseDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellMouseEventArgs) Handles grdLeave.CellMouseDoubleClick
        If Mode = "MOD" Or Mode = "DEL" Or Mode = "FIND" Then
            tmpMode = Mode
            Mode = ""
            gsSql = "select a.*, b.cEmpName from BbAtten..PrLeavTrnHd a, BbPAGen..PrEmpMas b where a.cLvYear = '" & grdLeave.CurrentRow.Cells("LvYear").Value _
                    & "' and a.nLvNo = " & Val(grdLeave.CurrentRow.Cells("LvNo").Value) & " and a.cEmpCode = '" & EmpCd & "' and b.cEmpCode = a.cSancCode "
            Dim gDsOd As New DataSet
            DataSet_Filling(gDsOd, gsSql)
            If gDsOd.Tables(0).Rows.Count > 0 Then
                LvYr = gDsOd.Tables(0).Rows(0).Item("cLvYear")
                txtDoc.Text = gDsOd.Tables(0).Rows(0).Item("nLvNo")
                txtDays.Text = gDsOd.Tables(0).Rows(0).Item("nLvDays")
                dtpDoc.Value = gDsOd.Tables(0).Rows(0).Item("lAplyDate")
                dtpFrom.Value = gDsOd.Tables(0).Rows(0).Item("lFrDate")
                dtpTo.Value = gDsOd.Tables(0).Rows(0).Item("lToDate")
                txtPurpose.Text = gDsOd.Tables(0).Rows(0).Item("cReason")
                txtSanc.Text = gDsOd.Tables(0).Rows(0).Item("cEmpName")
                SancCd = gDsOd.Tables(0).Rows(0).Item("cSancCode")
            End If
            For Each DdRr In TbAdj.Rows
                DdRr("AdjDays") = 0
                DdRr("AdjFrom") = ""
                DdRr("AdjTo") = ""
                DdRr("AdjFrDt") = ""
                DdRr("AdjToDt") = ""
                DdRr("AdjPri") = 0
            Next
            KbCnt = 0
            ChkFlg = True
            TbAll.Clear()
            gsSql = "select a.*, b.cLeavAbbr from BbAtten..PrLeavTrnLn a, BbPAGen..PrLeavMas b where a.cLvYear = '" & grdLeave.CurrentRow.Cells("LvYear").Value _
                    & "' and a.nLvNo = " & Val(grdLeave.CurrentRow.Cells("LvNo").Value) & " and a.cEmpCode = '" & EmpCd & "' and b.cLeaveNo = a.cLeaveNo " _
                    & "order by a.lLeavDate, cLeavDay "
            Dim gDsTrn As New DataSet
            DataSet_Filling(gDsTrn, gsSql)
            For Each DtRw As DataRow In gDsTrn.Tables(0).Rows
                Row1 = TbAll.NewRow()
                Row1.Item("AlYear") = DtRw("cLvYear")
                Row1.Item("AlDoc") = DtRw("nLvNo")
                Row1.Item("AlAbbr") = DtRw("cLeavAbbr")
                Row1.Item("AlDate") = Format(DtRw("lLeavDate"), "dd/MM/yyyy")
                Row1.Item("AlDay") = IIf(DtRw("cLeavDay").ToString.Trim = "T", 1, 0.5)
                Row1.Item("AlDateYMD") = Format(DtRw("lLeavDate"), "yyyy/MM/dd")
                Row1.Item("AlLvCd") = DtRw("cLeaveNo")
                Row1.Item("AlLvFlg") = DtRw("cLeavDay")
                TbAll.Rows.Add(Row1)
                If ChkFlg Then
                    If DtRw("cLeavDay").ToString.Trim = "S" Then
                        chkSec.Checked = True
                    Else
                        chkSec.Checked = False
                    End If
                    ChkFlg = False
                End If
                For Each DdRr In TbAdj.Rows
                    If DdRr("AdjCode") = DtRw("cLeaveNo") Then
                        DdRr("AdjDays") += IIf(DtRw("cLeavDay").ToString.Trim = "T", 1, 0.5)
                        If DdRr("AdjFrom").ToString.Trim = "" Then
                            DdRr("AdjFrom") = Format(DtRw("lLeavDate"), "dd/MM/yyyy")
                            DdRr("AdjFrDt") = Format(DtRw("lLeavDate"), "yyyy/MM/dd")
                            KbCnt += 1
                            DdRr("AdjPri") = KbCnt
                        End If
                        DdRr("AdjTo") = Format(DtRw("lLeavDate"), "dd/MM/yyyy")
                        DdRr("AdjToDt") = Format(DtRw("lLeavDate"), "yyyy/MM/dd")
                        Exit For
                    End If
                Next
            Next
            grdAdj.Refresh()
            grdAll.Refresh()
            grdLeave.Refresh()
            Mode = tmpMode
            If Mode = "MOD" Or Mode = "DEL" Then
                Call Mdi_ToolBar_Ctrl(False, False, False, False, False, True, True, False, False, False, False, False)
            End If
        End If
    End Sub

    Private Sub txtDays_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtDays.Leave
        If Mode = "ADD" Or Mode = "MOD" Then
            If Val(txtDays.Text) > 60 Then
                MessageBox.Show("Maximum Leave Allowed <= 60 days ...")
                txtDays.Text = 60
            End If
            If Val(txtDays.Text) <> Int(Val(txtDays.Text)) Then
                If Val(txtDays.Text) - Int(Val(txtDays.Text)) < 0.5 Then
                    txtDays.Text = Int(Val(txtDays.Text))
                Else
                    txtDays.Text = Int(Val(txtDays.Text)) + 0.5
                End If
            End If
            CeilLvDays = Math.Ceiling(Val(txtDays.Text))
            IncrDate = dtpFrom.Value
            If IncrDate.DayOfWeek = WeekOff Then
                IncrDate = IncrDate.AddDays(1)
            End If
            For Kb = 1 To CeilLvDays - 1
                IncrDate = IncrDate.AddDays(1)
                If IncrDate.DayOfWeek = WeekOff Then
                    IncrDate = IncrDate.AddDays(1)
                End If
            Next
            dtpTo.Value = IncrDate
            Call LeaveDateAdjust()
            'dtpFrom.Focus()
        End If
    End Sub


    Private Sub txtSanc_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSanc.TextChanged
        If Mode = "ADD" Or Mode = "MOD" Then
            TbEmpl.DefaultView.RowFilter = "FEmpName like '%" & txtSanc.Text.Trim & "%'"
        End If
    End Sub

    Private Sub grdAdj_CellEndEdit(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles grdAdj.CellEndEdit
        If Mode = "ADD" Or Mode = "MOD" Then
            If IsDBNull(grdAdj.CurrentCell.Value) Then grdAdj.CurrentCell.Value = 0
            If Val(grdAdj.CurrentCell.Value) <> Int(Val(grdAdj.CurrentCell.Value)) Then
                If Val(grdAdj.CurrentCell.Value) - Int(Val(grdAdj.CurrentCell.Value)) < 0.5 Then
                    grdAdj.CurrentCell.Value = Int(Val(grdAdj.CurrentCell.Value))
                Else
                    grdAdj.CurrentCell.Value = Int(Val(grdAdj.CurrentCell.Value)) + 0.5
                End If
            End If
            LvDayAlw = Val(txtDays.Text)
            If LvDayAlw = 0 Then
                grdAdj.CurrentRow.Cells("AdjDays").Value = 0
            Else
                LvAdj = 0
                For Sb = 0 To grdAdj.Rows.Count - 1
                    If Sb <> grdAdj.CurrentCell.RowIndex Then
                        LvAdj += Val(grdAdj.Rows(Sb).Cells("AdjDays").Value)
                    End If
                Next
                LvBal = LvDayAlw - LvAdj
                If LvBal > Val(grdAdj.CurrentRow.Cells("AdjBal").Value) Then
                    LvBal = Val(grdAdj.CurrentRow.Cells("AdjBal").Value)
                End If
                If LvBal < 0 Then LvBal = 0
                If Val(grdAdj.CurrentCell.Value) > LvBal Then
                    grdAdj.CurrentCell.Value = LvBal
                End If
                If Val(grdAdj.CurrentCell.Value) = 0 Then
                    grdAdj.CurrentRow.Cells("AdjPri").Value = 0
                ElseIf grdAdj.CurrentRow.Cells("AdjPri").Value = 0 Then
                    MaxPri = 0
                    For Sb = 0 To grdAdj.Rows.Count - 1
                        If Val(grdAdj.Rows(Sb).Cells("AdjPri").Value) > MaxPri Then
                            MaxPri = Val(grdAdj.Rows(Sb).Cells("AdjPri").Value)
                        End If
                    Next
                    MaxPri += 1
                    grdAdj.CurrentRow.Cells("AdjPri").Value = MaxPri
                End If
                Call LeaveDateAdjust()
            End If
        End If
    End Sub

    Private Sub grdAdj_CellEnter(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles grdAdj.CellEnter
        If grdAdj.CurrentCell.ColumnIndex = 5 Then
            If Mode = "ADD" Or Mode = "MOD" Then
                If Val(grdAdj.CurrentRow.Cells("AdjBal").Value) > 0 Then
                    grdAdj.CurrentCell.ReadOnly = False
                Else
                    grdAdj.CurrentCell.ReadOnly = True
                End If
            Else
                grdAdj.CurrentCell.ReadOnly = True
            End If
        End If
    End Sub

    Private Sub LeaveDateAdjust()
        Dim NoofDays, LastHalfDay As Single
        For Sb = 0 To grdAdj.Rows.Count - 1
            grdAdj.Rows(Sb).Cells("AdjFrom").Value = " "
            grdAdj.Rows(Sb).Cells("AdjTo").Value = " "
            grdAdj.Rows(Sb).Cells("AdjFrDt").Value = " "
            grdAdj.Rows(Sb).Cells("AdjToDt").Value = " "
            If Val(grdAdj.Rows(Sb).Cells("AdjPri").Value) > MaxPri Then
                MaxPri = Val(grdAdj.Rows(Sb).Cells("AdjPri").Value)
            End If
        Next
        CeilLvDays = Math.Ceiling(Val(txtDays.Text))
        IncrDate = CDate(dtpFrom.Value.Year & "/" & dtpFrom.Value.Month & "/" & dtpFrom.Value.Day & " 08:00:00")
        If IncrDate.DayOfWeek = WeekOff Then
            IncrDate = IncrDate.AddDays(1)
        End If
        gsSql = "select * from BbPAGen..PrHolyMas where cBranCode = '" & BrnCd & "' and lHolyDate between '" & Format(dtpFrom.Value, "yyyy/MM/dd") _
                   & "' and '" & Format(dtpTo.Value, "yyyy/MM/dd") & "' "
        Dim gDsHoli As New DataSet
        DataSet_Filling(gDsHoli, gsSql)
        For Each DtRw As DataRow In gDsHoli.Tables(0).Rows
            If Format(DtRw("lHolyDate"), "yyyy/MM/dd") = Format(IncrDate, "yyyy/MM/dd") Then
                IncrDate = IncrDate.AddDays(1)
            End If
        Next


        TbAll.Clear()
        LastHalfDay = 0
        TotLeveAdj = 0
        For Kb = 1 To MaxPri
            For Sb = 0 To grdAdj.Rows.Count - 1
                If Val(grdAdj.Rows(Sb).Cells("AdjPri").Value) = Kb Then
                    grdAdj.Rows(Sb).Cells("AdjFrom").Value = Format(IncrDate, "dd/MM/yyyy")
                    grdAdj.Rows(Sb).Cells("AdjFrDt").Value = Format(IncrDate, "yyyy/MM/dd")
                    NoofDays = 0
                    While NoofDays < Val(grdAdj.Rows(Sb).Cells("AdjDays").Value)
                        If chkSec.Checked And TotLeveAdj = 0 Then
                            IncrDate = IncrDate.AddDays(0.5)
                            TotLeveAdj = 0.5
                        End If
                        If TotLeveAdj <> Int(TotLeveAdj) Then
                            LastHalfDay = 0.5
                        Else
                            If Val(grdAdj.Rows(Sb).Cells("AdjDays").Value) - NoofDays > 0.5 Then
                                LastHalfDay = 1
                            Else
                                LastHalfDay = 0.5
                            End If
                        End If
                        TotLeveAdj += LastHalfDay
                        NoofDays += LastHalfDay
                        Row1 = TbAll.NewRow()
                        Row1.Item("AlYear") = LvYr
                        Row1.Item("AlDoc") = Val(txtDoc.Text)
                        Row1.Item("AlAbbr") = grdAdj.Rows(Sb).Cells("AdjAbbr").Value
                        Row1.Item("AlDate") = Format(IncrDate, "dd/MM/yyyy")
                        Row1.Item("AlDay") = LastHalfDay
                        Row1.Item("AlDateYMD") = Format(IncrDate, "yyyy/MM/dd")
                        Row1.Item("AlLvCd") = grdAdj.Rows(Sb).Cells("AdjCode").Value
                        If LastHalfDay = 1 Then
                            Row1.Item("AlLvFlg") = "T"
                        Else
                            Row1.Item("AlLvFlg") = IIf(IncrDate.Hour < 9, "F", "S")
                        End If
                        TbAll.Rows.Add(Row1)
                        grdAdj.Rows(Sb).Cells("AdjTo").Value = Format(IncrDate, "dd/MM/yyyy")
                        grdAdj.Rows(Sb).Cells("AdjToDt").Value = Format(IncrDate, "yyyy/MM/dd")
                        IncrDate = IncrDate.AddDays(LastHalfDay)
                        If IncrDate.DayOfWeek = WeekOff Then
                            IncrDate = IncrDate.AddDays(1)
                        End If
                        For Each DtRw As DataRow In gDsHoli.Tables(0).Rows
                            If Format(DtRw("lHolyDate"), "yyyy/MM/dd") = Format(IncrDate, "yyyy/MM/dd") Then
                                IncrDate = IncrDate.AddDays(1)
                            End If
                        Next
                    End While
                    Exit For
                End If
            Next
        Next
    End Sub


    Private Sub txtSanc_MouseDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles txtSanc.MouseDoubleClick
        If Mode = "ADD" Or Mode = "MOD" Then
            txtSanc.ReadOnly = False
            TbEmpl.DefaultView.RowFilter = "FEmpName like '%" & txtSanc.Text.Trim & "%'"
            grdEmp.Visible = True
        End If
    End Sub

    Private Sub txtEmp_MouseDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles txtEmp.MouseDoubleClick
        If Mode = "ADD" Or Mode = "MOD" Then
            TbEmpl.DefaultView.RowFilter = "FEmpName like '%" & txtEmp.Text.Trim & "%'"
            grdEmp.Visible = True
            txtEmp.ReadOnly = False
        End If
    End Sub

    Private Sub chkSec_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkSec.CheckedChanged
        If Mode = "ADD" Or Mode = "MOD" Then
            Call LeaveDateAdjust()
        End If
    End Sub

    Private Sub EmployeeFill()
        TbEmpl.Clear()
        grdLeave.Refresh()
        gsSql = "select a.cEmpName, a.cEmpCode, a.cDesgName, a.cTickNo, a.cCadre, a.bWorking, b.cDeptName, (select isnull(max(nLvNo),0) " _
                & "from BbAtten..PrLeavTrnHd where cEmpCode = a.cEmpCode and cLvYear = '" & AccYear & "') as nLvNo, c.cBranName " _
                & "from BbPAGen..PrEmpMas a, BbPAGen..PrDeptMas b, BbPAGen..PrBranMas c where a.cDivCode = '" & DivCode _
                & "' and a.bWorking = 1 and b.cDeptCode = a.cDeptCode and c.cBranCode = a.cBranCode order by a.cEmpName "
        Dim gDsEmps As New DataSet
        DataSet_Filling(gDsEmps, gsSql)
        For Each DtRw As DataRow In gDsEmps.Tables(0).Rows
            Row1 = TbEmpl.NewRow()
            Row1.Item("FEmpCd") = DtRw("cEmpCode")
            Row1.Item("FEnrl") = DtRw("cTickNo")
            Row1.Item("FEmpName") = DtRw("cEmpName")
            Row1.Item("FBranName") = DtRw("cBranName")
            Row1.Item("FDept") = DtRw("cDeptName")
            Row1.Item("FDesg") = DtRw("cDesgName")
            Row1.Item("FCadre") = IIf(DtRw("cCadre").ToString.Trim = "S", "STAFF", "WORKER")
            Row1.Item("FWork") = IIf(DtRw("bWorking") = True, "YES", "NO")
            Row1.Item("FMod") = IIf(DtRw("nLvNo") > 0, "Y", "N")
            TbEmpl.Rows.Add(Row1)
        Next

    End Sub

End Class