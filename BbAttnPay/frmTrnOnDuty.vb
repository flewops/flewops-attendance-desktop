Public Class frmTrnOnDuty
    Dim gDataSetNavi As New DataSet
    Dim NaviRowIndex As Single
    Dim TbFind As DataTable
    Dim TbOnDuty As DataTable
    Dim SbCnt, BbCnt, KbCnt As Integer
    Dim Row1 As DataRow
    Dim EmpCd As String
    Dim WeekOff As Integer
    Dim SvDate As Date
    Dim OdYr As String
    Dim OdTimeStart, OdTimeEnd As String
    Dim OdDateFrom, OdDateTo As Date
    Dim OdMinute, LunchBreak As Integer

    
    Public Sub pprReset()
        Call Mdi_ToolBar_Ctrl(True, True, True, False, False, False, True, True, True, True, True, True)
        Call Frm_Clear(Me)
        TbOnDuty.Clear()
        grdOd.Refresh()
        grdFind.Visible = False
        grdFind.Width = Me.Width - 10
        grdFind.Height = Me.Height - 56
        LunchBreak = 0
        gsSql = "select distinct cEmpCode from BbAtten..PrOdHead where cOdyear = '" & gdProcessDate.Year & "' "
        gDataSetNavi.Clear()
        Call DataSet_Filling(gDataSetNavi, gsSql)
        NaviRowIndex = 0
    End Sub

    Public Sub pprNew()
        Call Mdi_ToolBar_Ctrl(False, False, False, True, True, True, True, False, False, False, False, False)
        Call Frm_Clear(Me)
        grdFind.Visible = True
        txtDoc.ReadOnly = True
        txtEmp.ReadOnly = False
        txtEnroll.ReadOnly = True
        txtCard.ReadOnly = True
        txtDept.ReadOnly = True
        txtDesg.ReadOnly = True
        dtpTo.Enabled = False
        EmpCd = ""
        TbFind.Clear()
        grdOd.Refresh()
        gsSql = "select a.cEmpName, a.cEmpCode, a.cDesgName, a.cTickNo, a.cCadre, a.bWorking, b.cDeptName, c.cBranName from BbPAGen..PrEmpMas a, " _
                & "BbPAGen..PrDeptMas b, BbPaGen..PrBranMas c where a.cDivCode = '" & DivCode & "' and b.cDeptCode = a.cDeptCode and " _
                & "c.cBranCode = a.cBranCode order by a.cEmpName "
        Dim gDsNew As New DataSet
        DataSet_Filling(gDsNew, gsSql)
        For Each DtRw As DataRow In gDsNew.Tables(0).Rows
            Row1 = TbFind.NewRow()
            Row1.Item("FEmpCd") = DtRw("cEmpCode")
            Row1.Item("FEnrl") = DtRw("cTickNo")
            Row1.Item("FEmpName") = DtRw("cEmpName")
            Row1.Item("FBranName") = DtRw("cBranName")
            Row1.Item("FDept") = DtRw("cDeptName")
            Row1.Item("FCadre") = IIf(DtRw("cCadre").ToString.Trim = "S", "STAFF", "WORKER")
            Row1.Item("FWork") = IIf(DtRw("bWorking") = True, "YES", "NO")
            TbFind.Rows.Add(Row1)
        Next
        TbFind.DefaultView.RowFilter = Nothing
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
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, True, True, False, False, False, False, False)
        Call Frm_Clear(Me)
        grdFind.Visible = True
        txtDoc.ReadOnly = True
        txtEmp.ReadOnly = False
        txtEnroll.ReadOnly = True
        txtCard.ReadOnly = True
        txtDept.ReadOnly = True
        txtDesg.ReadOnly = True
        dtpTo.Enabled = False
        EmpCd = ""
        TbFind.Clear()
        grdOd.Refresh()
        gsSql = "select distinct a.cEmpName, a.cEmpCode, a.cDesgName, a.cTickNo, a.cCadre, a.bWorking, " _
                & "b.cDeptName, cBranName from BbAtten..PrOdHead x, BbPAGen..PrEmpMas a, BbPAGen..PrDeptMas b, BbPAGen..PrBranMas c " _
                & "where x.cDivCode = '" & DivCode & "' and cOdYear = '" & Year(gdProcessDate) _
                & "' and a.cEmpCode = x.cEmpCode and b.cDeptCode = a.cDeptCode and c.cBranCode = a.cBranCode order by a.cEmpName "
        Dim gDsNew As New DataSet
        DataSet_Filling(gDsNew, gsSql)
        For Each DtRw As DataRow In gDsNew.Tables(0).Rows
            Row1 = TbFind.NewRow()
            Row1.Item("FEmpCd") = DtRw("cEmpCode")
            Row1.Item("FEnrl") = DtRw("cTickNo")
            Row1.Item("FEmpName") = DtRw("cEmpName")
            Row1.Item("FBranName") = DtRw("cBranName")
            Row1.Item("FDept") = DtRw("cDeptName")
            Row1.Item("FCadre") = IIf(DtRw("cCadre").ToString.Trim = "S", "STAFF", "WORKER")
            Row1.Item("FWork") = IIf(DtRw("bWorking") = True, "YES", "NO")
            TbFind.Rows.Add(Row1)
        Next
        TbFind.DefaultView.RowFilter = Nothing
        txtEmp.Focus()
    End Sub

    Public Sub pprSave()
        If Mode = "ADD" Or Mode = "MOD" Then
            If EmpCd.Trim = "" Then MessageBox.Show("Should be Select Employee Name...") : Exit Sub
            If Val(txtDays.Text) = 0 Then MessageBox.Show("Should be Enter On Duty Days...") : Exit Sub
        End If
        If Mode = "ADD" Then
            txtDoc.Text = 0
            gsSql = "select isnull(max(nOdNo),0) from BbAtten..PrOdHead where cOdYear = '" & gdProcessDate.Year & "' "
            Dim gDsMax As New DataSet
            DataSet_Filling(gDsMax, gsSql)
            If gDsMax.Tables(0).Rows.Count > 0 Then
                txtDoc.Text = gDsMax.Tables(0).Rows(0).Item(0)
            End If
            txtDoc.Text = Val(txtDoc.Text) + 1
            gsSql = "insert into BbAtten..PrOdHead(cDivCode, cOdYear, nOdNo, cEmpCode, lAplyDate, lFrDate, " _
                    & "lToDate, cReason, cRemark, nOdDays) values('" & DivCode & "','" & Year(gdProcessDate) _
                    & "'," & Val(txtDoc.Text) & ",'" & EmpCd & "','" & Format(dtpDoc.Value, "yyyy/MM/dd") _
                    & "','" & Format(dtpFrom.Value, "yyyy/MM/dd") & "','" & Format(dtpTo.Value, "yyyy/MM/dd") _
                    & "','" & Trim(txtDetl.Text) & "','" & Trim(txtRemark.Text) & "'," & Val(txtDays.Text) & ")"
            LineInsertAdapeter(gsSql)
            Call InsertLine()
            Call MsgFlash("Record Successfully Inserted...", Me)
        ElseIf Mode = "MOD" Then
            gsSql = "Update BbAtten..PrOdHead set lAplyDate = '" & Format(dtpDoc.Value, "yyyy/MM/dd") _
                    & "', lFrDate = '" & Format(dtpFrom.Value, "yyyy/MM/dd") _
                    & "', lToDate = '" & Format(dtpTo.Value, "yyyy/MM/dd") _
                    & "', cReason = '" & Trim(txtDetl.Text) _
                    & "', cRemark = '" & Trim(txtRemark.Text) _
                    & "', nOdDays = " & Val(txtDays.Text) _
                    & " where cDivCode = '" & DivCode & "' and cOdYear = '" & OdYr _
                    & "' and nOdNo = " & Val(txtDoc.Text) & " and cEmpCode = '" & EmpCd & "'"
            LineUpdateAdapeter(gsSql)
            Call DeleteLine()
            Call InsertLine()
            Call MsgFlash("Record Successfully Modified...", Me)
        ElseIf Mode = "DEL" Then
            If MessageBox.Show("Are You Delete the DATA ?", "BBHRMS", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.Yes Then
                Call DeleteLine()
                gsSql = "delete from BbAtten..PrOdHead where cDivCode = '" & DivCode _
                        & "' and cOdYear = '" & OdYr & "' and nOdNo = " & Val(txtDoc.Text) _
                        & " and cEmpCode = '" & EmpCd & "'"
                LineDeleteAdapeter(gsSql)
                Call MsgFlash("Record Successfully Deleted...", Me)
            End If
        End If
    End Sub

    Private Sub DeleteLine()
        gsSql = "select * from BbAtten..PrOdLine where cDivCode = '" & DivCode & "' and cOdYear = '" & OdYr _
                & "' and nOdNo = " & Val(txtDoc.Text) & " and cEmpCode = '" & EmpCd & "'"
        Dim gDsDele As New DataSet
        DataSet_Filling(gDsDele, gsSql)
        For Each DelRow As DataRow In gDsDele.Tables(0).Rows
            gsSql = "delete from BbAtten..PrOdLine where cDivCode = '" & DivCode _
                                   & "' and cOdYear = '" & OdYr & "' and nOdNo = " & Val(txtDoc.Text) _
                                   & " and cEmpCode = '" & EmpCd & "' and nOdSno = " & DelRow("nOdSno")
            LineDeleteAdapeter(gsSql)
            gsSql = "delete BbAtten..PrPermOdDetl where cEmpCode = '" & EmpCd & "' and cPermOdFlg = 'O' and lAttDAte = '" _
                    & Format(DelRow("lOdDate"), "yyyy/MM/dd") & "'"
            LineDeleteAdapeter(gsSql)
            Call DailyAtt(EmpCd.Trim, DelRow("lOdDate"))
        Next
        
    End Sub

    Private Sub InsertLine()
        SvDate = dtpFrom.Value
        OdTimeStart = "08:30:00"
        OdTimeEnd = "18:30:00"
        gsSql = "select a.* from BbAtten..PrShiftMas a, BbPAGen..PrEmpMas b where b.cEmpCode = '" & EmpCd & "' and a.cShift = b.cGenCode "
        Dim gDsInst As New DataSet
        DataSet_Filling(gDsInst, gsSql)
        If gDsInst.Tables(0).Rows.Count > 0 Then
            OdTimeStart = gDsInst.Tables(0).Rows(0).Item("cStTime")
            OdTimeEnd = gDsInst.Tables(0).Rows(0).Item("cEdTime")
        End If
        For Sb = 1 To Val(txtDays.Text)
            gsSql = "insert into BbAtten..PrODLine(cDivCode, cOdYear, nOdNo, nOdSno, cEmpCode,lOdDate, bOdTake) values('" & DivCode & "','" _
                    & Year(gdProcessDate) & "'," & Val(txtDoc.Text) & "," & Sb & ",'" & EmpCd & "','" & Format(SvDate, "yyyy/MM/dd") & "', 0)"
            LineInsertAdapeter(gsSql)
            OdDateFrom = CDate(Format(SvDate, "yyyy/MM/dd ") & OdTimeStart)
            OdDateTo = OdDateFrom.AddHours(10)
            gsSql = "delete BbAtten..PrPermOdDetl where cEmpCode = '" & EmpCd & "' and cPermOdFlg = 'O' and lAttDAte = '" & Format(SvDate, "yyyy/MM/dd") & "'"
            LineDeleteAdapeter(gsSql)
            gsSql = "Insert into BbAtten..PrPermOdDetl(cEmpCode, lAttDAte, cPermOdFlg, lFromTime, lToTime, cCalcPlace, nPermOdMin) values('" & EmpCd _
                    & "','" & Format(SvDate, "yyyy/MM/dd") & "','O','" & Format(OdDateFrom, "yyyy/MM/dd HH:mm:ss") & "','" _
                    & Format(OdDateTo, "yyyy/MM/dd HH:mm:ss") & "','S'," & (OdMinute + LunchBreak) & ")"
            LineInsertAdapeter(gsSql)
            Call DailyAtt(EmpCd.Trim, SvDate)
            SvDate = SvDate.AddDays(1)
        Next
    End Sub

    Public Sub pprDelete()
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, True, True, False, False, False, False, False)
        Call Frm_Clear(Me)
        grdFind.Visible = True
        txtDoc.ReadOnly = True
        txtEmp.ReadOnly = False
        txtEnroll.ReadOnly = True
        txtCard.ReadOnly = True
        txtDept.ReadOnly = True
        txtDesg.ReadOnly = True
        dtpTo.Enabled = False
        EmpCd = ""
        TbFind.Clear()
        grdOd.Refresh()
        gsSql = "select distinct a.cEmpName, a.cEmpCode, a.cDesgName, a.cTickNo, a.cCadre, a.bWorking, " _
                & "b.cDeptName, cBranName from BbAtten..PrOdHead x, BbPAGen..PrEmpMas a, BbPAGen..PrDeptMas b, BbPAGen..PrBranMas c " _
                & "where x.cDivCode = '" & DivCode & "' and cOdYear = '" & Year(gdProcessDate) _
                & "' and a.cEmpCode = x.cEmpCode and b.cDeptCode = a.cDeptCode and c.cBranCode = a.cBranCode order by a.cEmpName "
        Dim gDsNew As New DataSet
        DataSet_Filling(gDsNew, gsSql)
        For Each DtRw As DataRow In gDsNew.Tables(0).Rows
            Row1 = TbFind.NewRow()
            Row1.Item("FEmpCd") = DtRw("cEmpCode")
            Row1.Item("FEnrl") = DtRw("cTickNo")
            Row1.Item("FEmpName") = DtRw("cEmpName")
            Row1.Item("FBranName") = DtRw("cBranName")
            Row1.Item("FDept") = DtRw("cDeptName")
            Row1.Item("FCadre") = IIf(DtRw("cCadre").ToString.Trim = "S", "STAFF", "WORKER")
            Row1.Item("FWork") = IIf(DtRw("bWorking") = True, "YES", "NO")
            TbFind.Rows.Add(Row1)
        Next
        TbFind.DefaultView.RowFilter = Nothing
        txtEmp.Focus()
    End Sub

    Public Sub pprFind()
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, True, True, False, False, False, False, False)
        Call Frm_Clear(Me)
        grdFind.Visible = True
        txtDoc.ReadOnly = True
        txtEmp.ReadOnly = False
        txtEnroll.ReadOnly = True
        txtCard.ReadOnly = True
        txtDept.ReadOnly = True
        txtDesg.ReadOnly = True
        dtpTo.Enabled = False
        EmpCd = ""
        TbFind.Clear()
        grdOd.Refresh()
        gsSql = "select distinct a.cEmpName, a.cEmpCode, a.cDesgName, a.cTickNo, a.cCadre, a.bWorking, " _
                & "b.cDeptName, c.cBranName from BbAtten..PrOdHead x, BbPAGen..PrEmpMas a, BbPAGen..PrDeptMas b, BbPAGen..PrBranMas c " _
                & "where x.cDivCode = '" & DivCode & "' and cOdYear = '" & Year(gdProcessDate) _
                & "' and a.cEmpCode = x.cEmpCode and b.cDeptCode = a.cDeptCode and c.cBranCode = a.cBranCode order by a.cEmpName "
        Dim gDsNew As New DataSet
        DataSet_Filling(gDsNew, gsSql)
        For Each DtRw As DataRow In gDsNew.Tables(0).Rows
            Row1 = TbFind.NewRow()
            Row1.Item("FEmpCd") = DtRw("cEmpCode")
            Row1.Item("FEnrl") = DtRw("cTickNo")
            Row1.Item("FEmpName") = DtRw("cEmpName")
            Row1.Item("FBranName") = DtRw("cBranName")
            Row1.Item("FDept") = DtRw("cDeptName")
            Row1.Item("FCadre") = IIf(DtRw("cCadre").ToString.Trim = "S", "STAFF", "WORKER")
            Row1.Item("FWork") = IIf(DtRw("bWorking") = True, "YES", "NO")
            TbFind.Rows.Add(Row1)
        Next
        TbFind.DefaultView.RowFilter = Nothing
        txtEmp.Focus()
    End Sub

    Private Sub frmSetBrn_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.MdiParent = MDI
        MDI.ToolStripLabel1.Text = "ON DUTY"
        MDI.ToolStripLabel3.Text = ""
        MDI.MenuStrip.Visible = False
        Me.Dock = DockStyle.Fill
        MDI.Refresh()
        Call GridStru()
        Call pprReset()
        'ARUNREGA DEFAULT
        OdMinute = 600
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
        TbFind = New DataTable()
        TbFind.Columns.Add(New DataColumn("FEmpCd", GetType(String)))
        TbFind.Columns.Add(New DataColumn("FEnrl", GetType(String)))
        TbFind.Columns.Add(New DataColumn("FEmpName", GetType(String)))
        TbFind.Columns.Add(New DataColumn("FBranName", GetType(String)))
        TbFind.Columns.Add(New DataColumn("FDept", GetType(String)))
        TbFind.Columns.Add(New DataColumn("FDesg", GetType(String)))
        TbFind.Columns.Add(New DataColumn("FCadre", GetType(String)))
        TbFind.Columns.Add(New DataColumn("FWork", GetType(String)))
        grdFind.DataSource = TbFind
        grdFind.Refresh()
        Call Grid_Coloum(grdFind, True, False, 16, 16, "FEmpCd", "cEmpCode", 0, "", 0)
        Call Grid_Coloum(grdFind, True, True, 16, 16, "FEnrl", "Enroll No", 60, "", 0)
        Call Grid_Coloum(grdFind, True, True, 16, 16, "FEmpName", "Employee Name", 250, "", 0)
        Call Grid_Coloum(grdFind, True, True, 16, 16, "FBranName", "Branch", 250, "", 0)
        Call Grid_Coloum(grdFind, True, True, 16, 16, "FDept", "Department", 200, "", 0)
        Call Grid_Coloum(grdFind, True, True, 16, 16, "FDesg", "Designation", 150, "", 0)
        Call Grid_Coloum(grdFind, True, True, 16, 16, "FCadre", "Cadre", 100, "", 0)
        Call Grid_Coloum(grdFind, True, True, 16, 16, "FWork", "Working Status", 60, "", 0)


        'ON DUTY DETIALS
        TbOnDuty = New DataTable()
        TbOnDuty.Columns.Add(New DataColumn("OdYear", GetType(String)))
        TbOnDuty.Columns.Add(New DataColumn("OdNo", GetType(Single)))
        TbOnDuty.Columns.Add(New DataColumn("OdApDt", GetType(String)))
        TbOnDuty.Columns.Add(New DataColumn("OdDays", GetType(Single)))
        TbOnDuty.Columns.Add(New DataColumn("OdFrDt", GetType(String)))
        TbOnDuty.Columns.Add(New DataColumn("OdToDt", GetType(String)))
        TbOnDuty.Columns.Add(New DataColumn("OdDetl", GetType(String)))
        TbOnDuty.Columns.Add(New DataColumn("OdRem", GetType(String)))
        grdOd.DataSource = TbOnDuty
        grdOd.Refresh()
        Call Grid_Coloum(grdOd, True, True, 16, 16, "OdYear", "Doc Year", 100, "", 0)
        Call Grid_Coloum(grdOd, True, True, 16, 16, "OdNo", "Doc No", 100, "", 0)
        Call Grid_Coloum(grdOd, True, True, 16, 16, "OdApDt", "Doc Date", 100, "", 0)
        Call Grid_Coloum(grdOd, True, True, 16, 16, "OdDays", "Days", 100, "", 0)
        Call Grid_Coloum(grdOd, True, True, 16, 16, "OdFrDt", "From", 100, "", 0)
        Call Grid_Coloum(grdOd, True, True, 16, 16, "OdToDt", "To", 100, "", 0)
        Call Grid_Coloum(grdOd, True, True, 16, 16, "OdDetl", "Details", 250, "", 0)
        Call Grid_Coloum(grdOd, True, True, 16, 16, "OdRem", "Remark", 250, "", 0)
    End Sub

    Private Sub txtEmp_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtEmp.TextChanged, txtDesg.TextChanged, txtDept.TextChanged
        If Mode = "ADD" Or Mode = "MOD" Or Mode = "DEL" Or Mode = "FIND" Then
            TbFind.DefaultView.RowFilter = "FEmpName like '%" & txtEmp.Text.Trim & "%'"
        End If
    End Sub

    Private Sub grdFind_CellMouseDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellMouseEventArgs) Handles grdFind.CellMouseDoubleClick
        If Mode = "ADD" Or Mode = "MOD" Or Mode = "DEL" Or Mode = "FIND" Then
            grdFind.Visible = False
            gsSql = "select a.*, b.cDeptName from BbPAGen..PrEmpMas a, BbPAGen..PrDeptMas b where a.cEmpCode = '" _
                    & grdFind.CurrentRow.Cells("FEmpCd").Value.ToString.Trim & "' and b.cDeptCode = a.cDeptCode "
            Dim gDsFind As New DataSet
            DataSet_Filling(gDsFind, gsSql)
            For Each DtRw As DataRow In gDsFind.Tables(0).Rows
                EmpCd = DtRw("cEmpCode")
                txtEmp.Text = DtRw("cEmpName")
                txtEnroll.Text = DtRw("cTickNo")
                txtCard.Text = DtRw("cCardNo")
                txtDept.Text = DtRw("cDeptName")
                txtDesg.Text = DtRw("cDesgName")
                WeekOff = DtRw("nWeekOff")
                LunchBreak = DtRw("nLunchBrk")
                Call Retrieve_Detail(DtRw("cEmpCode"), gdProcessDate.Year)
            Next
            txtEmp.ReadOnly = True
            txtDays.Focus()
        End If
    End Sub

    Private Sub txtDays_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtDays.KeyPress
        If Not (e.KeyChar > "/" And e.KeyChar < ":" Or e.KeyChar = Chr(8) Or e.KeyChar = Chr(13)) Then
            e.KeyChar = ""
        Else
            ' Numeric_Only = e.KeyChar
        End If
    End Sub

    Private Sub txtDetl_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtDetl.KeyPress, txtRemark.KeyPress
        If e.KeyChar = "'" Then e.KeyChar = ""
    End Sub

    Private Sub txtDoc_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtDoc.KeyDown, dtpDoc.KeyDown, txtEmp.KeyDown, txtEnroll.KeyDown, txtCard.KeyDown, txtDays.KeyDown, txtDept.KeyDown, txtDesg.KeyDown, txtDetl.KeyDown, txtRemark.KeyDown, dtpFrom.KeyDown, dtpTo.KeyDown
        If e.KeyCode = 13 Then SendKeys.Send("{TAB}")
    End Sub

    Private Sub dtpFrom_Validating(ByVal sender As Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles dtpFrom.Validating
        dtpTo.Value = dtpFrom.Value.AddDays(Val(txtDays.Text) - 1)
    End Sub

    Private Sub txtDays_Validating(ByVal sender As Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles txtDays.Validating
        dtpTo.Value = dtpFrom.Value.AddDays(Val(txtDays.Text) - 1)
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
        Call Retrieve_Detail(gDataSetNavi.Tables(0).Rows(NaviRowIndex).Item("cEmpCode"), gdProcessDate.Year)
    End Sub

    Private Sub Retrieve_Detail(ByVal EmpEmp As String, ByVal YearYear As Integer)
        If Mode = "FIRST" Or Mode = "PREVIOUS" Or Mode = "NEXT" Or Mode = "LAST" Then
            gsSql = "select a.*, b.cDeptName from BbPAGen..PrEmpMas a, BbPAGen..PrDeptMas b where a.cEmpCode = '" & EmpEmp & "' and b.cDeptCode = a.cDeptCode "
            Dim gDsRetHd As New DataSet
            DataSet_Filling(gDsRetHd, gsSql)
            For Each DtRw As DataRow In gDsRetHd.Tables(0).Rows
                EmpCd = DtRw("cEmpCode")
                txtEmp.Text = DtRw("cEmpName")
                txtEnroll.Text = DtRw("cTickNo")
                txtCard.Text = DtRw("cCardNo")
                txtDept.Text = DtRw("cDeptName")
                txtDesg.Text = DtRw("cDesgName")
                WeekOff = DtRw("nWeekOff")
            Next
        End If
        TbOnDuty.Clear()
        grdOd.Refresh()
        gsSql = "select * from BbAtten..PrOdHead where cOdYear = '" & YearYear & "' and cEmpCode = '" & EmpEmp & "' order by nOdNo desc "
        Dim gDsRetLn As New DataSet
        DataSet_Filling(gDsRetLn, gsSql)
        For Each DtRw As DataRow In gDsRetLn.Tables(0).Rows
            Row1 = TbOnDuty.NewRow()
            Row1.Item("OdYear") = DtRw("cOdYear")
            Row1.Item("OdNo") = DtRw("nOdNo")
            Row1.Item("OdApDt") = Format(DtRw("lAplyDate"), "dd/MM/yyyy")
            Row1.Item("OdDays") = DtRw("nOdDays")
            Row1.Item("OdFrDt") = Format(DtRw("lFrDate"), "dd/MM/yyyy")
            Row1.Item("OdToDt") = Format(DtRw("lToDate"), "dd/MM/yyyy")
            Row1.Item("OdDetl") = DtRw("cReason")
            Row1.Item("OdRem") = DtRw("cRemark")
            TbOnDuty.Rows.Add(Row1)
        Next
    End Sub

    Private Sub grdOd_CellMouseDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellMouseEventArgs) Handles grdOd.CellMouseDoubleClick
        If Mode = "MOD" Or Mode = "DEL" Then
            gsSql = "select * from BbAtten..PrOdHead where cOdYear = '" & grdOd.CurrentRow.Cells(0).Value _
                    & "' and nOdNo = " & Val(grdOd.CurrentRow.Cells(1).Value) & " and cEmpCode = '" & EmpCd & "' "
            Dim gDsOdf As New DataSet
            DataSet_Filling(gDsOdf, gsSql)
            If gDsOdf.Tables(0).Rows.Count > 0 Then
                OdYr = gDsOdf.Tables(0).Rows(0).Item("cOdYear").Value
                txtDoc.Text = gDsOdf.Tables(0).Rows(0).Item("nOdNo").Value
                txtDays.Text = gDsOdf.Tables(0).Rows(0).Item("nOdDays").Value
                dtpDoc.Value = gDsOdf.Tables(0).Rows(0).Item("lAplyDate").Value
                dtpFrom.Value = gDsOdf.Tables(0).Rows(0).Item("lFrDate").Value
                dtpTo.Value = gDsOdf.Tables(0).Rows(0).Item("lToDate").Value
                txtDetl.Text = gDsOdf.Tables(0).Rows(0).Item("cReason").Value
                txtRemark.Text = gDsOdf.Tables(0).Rows(0).Item("cRemark").Value
            End If
        End If
    End Sub

    Protected Overrides Sub Finalize()
        MyBase.Finalize()
    End Sub
End Class