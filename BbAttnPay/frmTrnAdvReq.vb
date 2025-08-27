
Public Class frmTrnAdvReq
    Dim gDataSetNavi As New DataSet
    Dim NaviRowIndex As Single
    Dim EmpCd As String
    Dim FirLas As String
    Dim TmpAdv As Double
    Dim MinYear, MinMon As Integer
    Dim ObjMinDt, ObjMaxDt As Date
    Dim TbEmpl As DataTable
    Dim DRow As DataRow
    Dim Row1 As DataRow
    Dim REqNo As Single
    Dim All_Parameters As String

    Private Sub frmGrade_Deactivate(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Deactivate
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, False, False, False, False, False, False, False)
        Mode = ""
        MDI.ToolStripLabel1.Text = ""
        MDI.ToolStripLabel3.Text = ""
        MDI.MenuStrip.Visible = True
    End Sub

    Private Sub frmGrade_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.MdiParent = MDI
        MDI.MenuStrip.Visible = False
        MDI.ToolStripLabel1.Text = "ADVANCE REQUISITION"
        MDI.ToolStripLabel3.Text = ""
        Me.Dock = DockStyle.Fill
        ObjMinDt = dtpRePay.MinDate
        ObjMaxDt = dtpRePay.MaxDate
        Call GridStru()
        Call pprReset()
    End Sub

    Public Sub pprReset()
        Call Frm_Clear(Me)
        Call Mdi_ToolBar_Ctrl(True, True, True, False, False, False, True, True, True, True, True, True)
        lblMsg.ForeColor = Color.Maroon
        EmpCd = ""
        'grdEmpl.Width = Me.Width - 5
        'grdEmpl.Height = Me.Height - 75
        txtPnd.Enabled = False
        txtLast.Enabled = False
        grdEmpl.Visible = False
        CrystalReportViewer1.Visible = False
        dtpRePay.MinDate = ObjMinDt
        dtpRePay.MaxDate = ObjMaxDt
        gsSql = "select isnull(max(cYear+cMonth),'') as cYrMn from PrPayHead "
        Dim gDsPayHd As New DataSet
        DataSet_Filling(gDsPayHd, gsSql)
        If gDsPayHd.Tables(0).Rows.Count > 0 Then
            MinYear = Val(Strings.Left(gDsPayHd.Tables(0).Rows(0).Item("cYrMn").ToString.Trim, 4))
            MinMon = Val(Strings.Right(gDsPayHd.Tables(0).Rows(0).Item("cYrMn").ToString.Trim, 2))
        End If
        TbEmpl.DefaultView.RowFilter = Nothing
        gsSql = "select cyear, ndocno from BbPayroll..PrAdvReq where cyear='" & gsFinyear.Trim & "' order by cyear,ndocno "
        gDataSetNavi.Clear()
        Call DataSet_Filling(gDataSetNavi, gsSql)
        NaviRowIndex = 0
    End Sub

    Public Sub pprNew()
        Frm_Clear(Me)
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, True, True, False, False, False, False, False)
        lblMsg.ForeColor = Color.Maroon
        txtCard.Focus()
        txtLast.ReadOnly = True
        txtPnd.ReadOnly = True
        txtDept.ReadOnly = True
        txtDiff.ReadOnly = True
        txtSanction.ReadOnly = True
        txtAppAmt.ReadOnly = True
        txtSanction.Text = "NO"

        txtPur.ReadOnly = False
        txtAdv.ReadOnly = False
        txtEmi.ReadOnly = False
        txtNoOf.ReadOnly = False


        txtAppAmt.Text = 0
        TbEmpl.DefaultView.RowFilter = Nothing
        grdEmpl.Visible = True
        CrystalReportViewer1.Visible = False
        TbEmpl.Clear()
        gsSql = "select a.cEmpCode, a.cEmpName, a.cTickNo, a.cCadre, a.cDesgName, b.cDeptName, c.cCatgName, d.cBranName from BbPAGen..PrEmpMas a, " _
                & "BbPAGen..PrDeptMas b, BbPAGen..PrCategory c, BbPAGen..PrBranMas d where a.bWorking = 1 and b.cDeptCode = a.cDeptCode and " _
                & "c.cCatg = a.cCatg and d.cBranCode = a.cBranCode order by cEmpName "
        Dim gDsEmp As New DataSet
        DataSet_Filling(gDsEmp, gsSql)
        For Each DtRw As DataRow In gDsEmp.Tables(0).Rows
            Row1 = TbEmpl.NewRow()
            Row1.Item("FYear") = ""
            Row1.Item("FDocNo") = 0
            Row1.Item("FEmpCd") = DtRw("cEmpCode")
            Row1.Item("FEnrl") = DtRw("cTickNo")
            Row1.Item("FEmpName") = DtRw("cEmpName")
            Row1.Item("FDept") = DtRw("cDeptName")
            Row1.Item("FDesg") = DtRw("cDesgName")
            Row1.Item("FCatg") = DtRw("cCatgName")  '
            Row1.Item("FCadre") = IIf(DtRw("cCadre").ToString.Trim = "S", "STAFF", "WORKER")
            Row1.Item("FBrn") = DtRw("cBranName")
            TbEmpl.Rows.Add(Row1)
        Next
        grdEmpl.Columns(0).Visible = False
        grdEmpl.Columns(1).Visible = False
        grdEmpl.Refresh()
        txtEmpl.Focus()
    End Sub

    Public Sub pprModify()
        Frm_Clear(Me)
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, True, True, False, False, False, False, False)
        lblMsg.ForeColor = Color.Maroon
        txtLast.ReadOnly = True
        txtPnd.ReadOnly = True
        txtDept.ReadOnly = True
        txtDiff.ReadOnly = True
        txtSanction.ReadOnly = True
        txtAppAmt.ReadOnly = True
        TbEmpl.DefaultView.RowFilter = Nothing
        grdEmpl.Visible = True
        CrystalReportViewer1.Visible = False
        TbEmpl.Clear()
        gsSql = "select distinct x.cYear, x.nDocNo, a.cEmpCode, a.cEmpName, a.cTickNo, a.cCadre, a.cDesgName, b.cDeptName, c.cCatgName, d.cBranName " _
                & "from BbPayroll..PrAdvReq x, BbPAGen..PrEmpMas a, BbPAGen..PrDeptMas b, BbPAGen..PrCategory c, BbPAGen..PrBranMas d " _
                & "where x.cyear = '" & gsFinyear.Trim & "' and x.cApproved = 'N' and x.cEmpCode = a.cEmpCode and b.cDeptCode = a.cDeptCode and " _
                & "c.cCatg = a.cCatg and d.cBranCode = a.cBranCode order by cEmpName "
        Dim gDsEmp As New DataSet
        DataSet_Filling(gDsEmp, gsSql)
        For Each DtRw As DataRow In gDsEmp.Tables(0).Rows
            Row1 = TbEmpl.NewRow()
            Row1.Item("FYear") = DtRw("cYear")
            Row1.Item("FDocNo") = DtRw("nDocNo")
            Row1.Item("FEmpCd") = DtRw("cEmpCode")
            Row1.Item("FEnrl") = DtRw("cTickNo")
            Row1.Item("FEmpName") = DtRw("cEmpName")
            Row1.Item("FDept") = DtRw("cDeptName")
            Row1.Item("FDesg") = DtRw("cDesgName")
            Row1.Item("FCatg") = DtRw("cCatgName")  '
            Row1.Item("FCadre") = IIf(DtRw("cCadre").ToString.Trim = "S", "STAFF", "WORKER")
            Row1.Item("FBrn") = DtRw("cBranName")
            TbEmpl.Rows.Add(Row1)
        Next

        grdEmpl.Columns(0).Visible = True
        grdEmpl.Columns(1).Visible = True
        grdEmpl.Refresh()
        txtEmpl.Focus()
    End Sub

    Public Sub pprDelete()
        Frm_Clear(Me)
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, True, True, False, False, False, False, False)
        lblMsg.ForeColor = Color.Maroon
        txtDiff.ReadOnly = True
        txtSanction.ReadOnly = True
        txtDoc.ReadOnly = True
        txtDept.ReadOnly = True
        txtDesg.ReadOnly = True
        txtCard.ReadOnly = True
        txtPnd.ReadOnly = True
        txtLast.ReadOnly = True
        txtPur.ReadOnly = True
        txtAdv.ReadOnly = True
        txtEmi.ReadOnly = True
        txtNoOf.ReadOnly = True
        txtDiff.ReadOnly = True
        txtAppAmt.ReadOnly = True
        TbEmpl.DefaultView.RowFilter = Nothing
        grdEmpl.Visible = True
        CrystalReportViewer1.Visible = False
        TbEmpl.Clear()
        gsSql = "select distinct x.cYear, x.nDocNo, a.cEmpCode, a.cEmpName, a.cTickNo, a.cCadre, a.cDesgName, b.cDeptName, c.cCatgName, d.cBranName " _
                & "from BbPayroll..PrAdvReq x, BbPAGen..PrEmpMas a, BbPAGen..PrDeptMas b, BbPAGen..PrCategory c, BbPAGen..PrBranMas d " _
                & "where x.cyear = '" & gsFinyear.Trim & "' and x.cApproved = 'N' and x.cEmpCode = a.cEmpCode and b.cDeptCode = a.cDeptCode and " _
                & "c.cCatg = a.cCatg and d.cBranCode = a.cBranCode order by cEmpName "
        Dim gDsEmp As New DataSet
        DataSet_Filling(gDsEmp, gsSql)
        For Each DtRw As DataRow In gDsEmp.Tables(0).Rows
            Row1 = TbEmpl.NewRow()
            Row1.Item("FYear") = DtRw("cYear")
            Row1.Item("FDocNo") = DtRw("nDocNo")
            Row1.Item("FEmpCd") = DtRw("cEmpCode")
            Row1.Item("FEnrl") = DtRw("cTickNo")
            Row1.Item("FEmpName") = DtRw("cEmpName")
            Row1.Item("FDept") = DtRw("cDeptName")
            Row1.Item("FDesg") = DtRw("cDesgName")
            Row1.Item("FCatg") = DtRw("cCatgName")  '
            Row1.Item("FCadre") = IIf(DtRw("cCadre").ToString.Trim = "S", "STAFF", "WORKER")
            Row1.Item("FBrn") = DtRw("cBranName")
            TbEmpl.Rows.Add(Row1)
        Next
        grdEmpl.Columns(0).Visible = True
        grdEmpl.Columns(1).Visible = True
        grdEmpl.Refresh()
        txtEmpl.Focus()
    End Sub

    Public Sub pprSave()
        If Mode = "ADD" Or Mode = "MOD" Then
            If txtEmpl.Text.Trim = "" Or EmpCd.Trim = "" Then MessageBox.Show("Should be Select the Employee Name ...") : Exit Sub
            If Trim(txtPur.Text) = "" Then MessageBox.Show("Should be Enter the Purpose ...") : Exit Sub
            If Val(txtAdv.Text) = 0 Then MessageBox.Show("Should be Enter the Advance") : Exit Sub
            If Val(txtEmi.Text) = 0 Then MessageBox.Show("Should be Enter the Monlthly EMI") : Exit Sub
            If Val(txtNoOf.Text) = 0 Then MessageBox.Show("Should be Enter the No Of Installment") : Exit Sub
            If Val(txtDiff.Text) > 0 Then
                If optFir.Checked = False And optLast.Checked = False Then MessageBox.Show("Should be select Different amount Adjusted First / Last Installment") : Exit Sub
            End If
            TmpAdv = (Val(txtEmi.Text) * Val(txtNoOf.Text)) + Val(txtDiff.Text)
            If TmpAdv <> Val(txtAdv.Text) Then
                MessageBox.Show("The Advance Amout Not Equal to Recover Amount. Check It ...")
                Exit Sub
            End If
            dtpRePay.Value = CDate(Year(dtpRePay.Value) & "/" & Month(dtpRePay.Value) & "/15")
        End If
        If Mode = "ADD" Then
            txtDoc.Text = 0
            gsSql = "select isnull(max(ndocno),0) from BbPayroll..PrAdvReq where cyear='" & gsFinyear.Trim & "'"
            Dim gDsMax As New DataSet
            DataSet_Filling(gDsMax, gsSql)
            If gDsMax.Tables(0).Rows.Count > 0 Then
                txtDoc.Text = gDsMax.Tables(0).Rows(0).Item(0)
            End If
            txtDoc.Text = Val(txtDoc.Text) + 1
            REqNo = Val(txtDoc.Text)
            FirLas = ""
            If optFir.Checked = True Then
                FirLas = "F"
            ElseIf optLast.Checked = True Then
                FirLas = "L"
            End If
            gsSql = "insert into BbPayroll..PrAdvReq(cYear, nDocNo, cEmpCode, lAdvDt, cPrvThrMon, nAdvAmt, cPurpose, nPendg, nInstAmt, nTotInst, nFLInst, " _
                    & "cFLFlag, cApproved, nABISno, nAppAmt, lRePayDt) values('" & gsFinyear.Trim & "'," & Val(txtDoc.Text) & ",'" & EmpCd & "','" _
                    & Format(dtpAdv.Value, "yyyy/MM/dd") & "','" & txtLast.Text.Trim & "'," & Val(txtAdv.Text) & ",'" & txtPur.Text.Trim & "'," _
                    & Val(txtPnd.Text) & "," & Val(txtEmi.Text) & "," & Val(txtNoOf.Text) & "," & Val(txtDiff.Text) & ",'" & FirLas & "','N', 0, 0, '" _
                    & Format(dtpRePay.Value, "yyyy/MM/dd") & "')"
            LineInsertAdapeter(gsSql)
            Call pprReset()
            CrystalReportViewer1.Visible = True
            Dim CrFlName As New zAdvanceReq
            All_Parameters = "'" & gsFinyear & "'," & REqNo
            Call ReportRefresh(CrFlName, "sp_AdvReqPrn", All_Parameters, "", "", "BbPayroll", "")
            MessageBox.Show("Record Successfully Inserted ...")
        ElseIf Mode = "MOD" Then
            REqNo = Val(txtDoc.Text)
            If Val(txtDoc.Text) <= 0 Then Exit Sub
            FirLas = ""
            If optFir.Checked = True Then
                FirLas = "F"
            ElseIf optLast.Checked = True Then
                FirLas = "L"
            End If
            gsSql = "update BbPayroll..PrAdvReq set cPrvThrMon = '" & Trim(txtLast.Text) _
                    & "', cPurpose = '" & txtPur.Text.Trim & "', nPendg = " & Val(txtPnd.Text.Trim) _
                    & ", nAdvAmt = " & Val(txtAdv.Text.Trim) & ", nInstAmt = " & Val(txtEmi.Text.Trim) _
                    & ", nTotInst = " & Val(txtNoOf.Text.Trim) & ", nFlInst = " & Val(txtDiff.Text.Trim) _
                    & ", cFLFlag = '" & FirLas.Trim & "', lRePayDt = '" & Format(dtpRePay.Value, "yyyy/MM/dd") _
                    & "' where cYear = '" & gsFinyear.Trim & "' and nDocNo = " & Val(txtDoc.Text.Trim)
            LineUpdateAdapeter(gsSql)
            'Call MsgFlash("Record Successfully Updated ...", Me)
            Call pprReset()
            CrystalReportViewer1.Visible = True
            Dim CrFlName As New zAdvanceReq
            All_Parameters = "'" & gsFinyear & "'," & REqNo
            Call ReportRefresh(CrFlName, "sp_AdvReqPrn", All_Parameters, "", "", "BbPayroll", "")
            MessageBox.Show("Record Successfully Updated ...")
        ElseIf Mode = "DEL" Then
            gsSql = "delete BbPayroll..PrAdvReq where cYear = '" & gsFinyear.Trim & "' and nDocNo = " & Val(txtDoc.Text)
            LineDeleteAdapeter(gsSql)
            Call MsgFlash("Record Successfully Deleted ...", Me)
        End If
    End Sub

    Public Sub pprFind()
        Call Frm_Clear(Me)
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, False, True, False, False, False, False, False)
        txtDiff.ReadOnly = True
        txtSanction.ReadOnly = True
        txtDoc.ReadOnly = True
        txtDept.ReadOnly = True
        txtDesg.ReadOnly = True
        txtCard.ReadOnly = True
        txtPnd.ReadOnly = True
        txtLast.ReadOnly = True
        txtPur.ReadOnly = True
        txtAdv.ReadOnly = True
        txtEmi.ReadOnly = True
        txtNoOf.ReadOnly = True
        txtDiff.ReadOnly = True
        txtAppAmt.ReadOnly = True        
        TbEmpl.DefaultView.RowFilter = Nothing
        grdEmpl.Visible = True
        CrystalReportViewer1.Visible = False
        TbEmpl.Clear()
        gsSql = "select distinct x.cYear, x.nDocNo, a.cEmpCode, a.cEmpName, a.cTickNo, a.cCadre, a.cDesgName, b.cDeptName, c.cCatgName, d.cBranName " _
                & "from BbPayroll..PrAdvReq x, BbPAGen..PrEmpMas a, BbPAGen..PrDeptMas b, BbPAGen..PrCategory c, BbPAGen..PrBranMas d " _
                & "where x.cyear = '" & gsFinyear.Trim & "' and x.cEmpCode = a.cEmpCode and b.cDeptCode = a.cDeptCode and c.cCatg = a.cCatg and " _
                & "d.cBranCode = a.cBranCode order by cEmpName "
        Dim gDsEmp As New DataSet
        DataSet_Filling(gDsEmp, gsSql)
        For Each DtRw As DataRow In gDsEmp.Tables(0).Rows
            Row1 = TbEmpl.NewRow()
            Row1.Item("FYear") = DtRw("cYear")
            Row1.Item("FDocNo") = DtRw("nDocNo")
            Row1.Item("FEmpCd") = DtRw("cEmpCode")
            Row1.Item("FEnrl") = DtRw("cTickNo")
            Row1.Item("FEmpName") = DtRw("cEmpName")
            Row1.Item("FDept") = DtRw("cDeptName")
            Row1.Item("FDesg") = DtRw("cDesgName")
            Row1.Item("FCatg") = DtRw("cCatgName")  '
            Row1.Item("FCadre") = IIf(DtRw("cCadre").ToString.Trim = "S", "STAFF", "WORKER")
            Row1.Item("FBrn") = DtRw("cBranName")
            TbEmpl.Rows.Add(Row1)
        Next
        grdEmpl.Columns(0).Visible = True
        grdEmpl.Columns(1).Visible = True
        grdEmpl.Refresh()
        txtEmpl.Focus()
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
        Call Retrieve_Detail(gDataSetNavi.Tables(0).Rows(NaviRowIndex).Item("cYear"), gDataSetNavi.Tables(0).Rows(NaviRowIndex).Item("nDocNo"))
    End Sub

    Public Sub Retrieve_Detail(ByVal cAdvYr As String, ByVal nDocNo As Integer)
        tmpMode = Mode
        Mode = ""
        gsSql = "select	a.*, b.cTickNo, b.cEmpName, b.cDesgName, c.cDeptName from BbPayroll..PrAdvReq a,BbPAGen..PrEmpMas b, BbPAGen..PrDeptMas c " _
                & "where b.cEmpCode = a.cEmpCode and c.cDeptCode=b.cDeptCode and cyear = '" & cAdvYr.Trim & "' and ndocno=" & nDocNo
        Dim gDsRetv As New DataSet
        DataSet_Filling(gDsRetv, gsSql)
        For Each DtRw As DataRow In gDsRetv.Tables(0).Rows
            EmpCd = DtRw("cEmpCode")
            txtEmpl.Text = DtRw("cEmpName")
            txtDoc.Text = DtRw("nDocNo")
            txtDept.Text = DtRw("cDeptName")
            txtDesg.Text = DtRw("cDesgName")
            txtCard.Text = DtRw("cTickNo")
            dtpAdv.Value = DtRw("lAdvDt")
            txtPnd.Text = DtRw("nPendg")
            txtLast.Text = DtRw("cPrvThrMon")
            txtPur.Text = DtRw("cPurpose")
            txtAdv.Text = DtRw("nAdvAmt")
            txtEmi.Text = DtRw("nInstAmt")
            txtNoOf.Text = DtRw("nTotInst")
            txtDiff.Text = DtRw("nFLInst")
            optFir.Checked = False
            optLast.Checked = False
            If DtRw("cFLFlag") = "F" Then
                optFir.Checked = True
            ElseIf DtRw("cFLFlag") = "L" Then
                optLast.Checked = True
            End If
            If DtRw("cApproved") = "Y" Then
                txtSanction.Text = "YES"
            ElseIf DtRw("cApproved") = "C" Then
                txtSanction.Text = "CANCEL"
            Else
                txtSanction.Text = "NO"
            End If
            txtAppAmt.Text = Val(DtRw("nAppAmt"))
            ObjMinDt = DtRw("lRePayDt")
            ObjMinDt = ObjMinDt.AddDays(-180)
            ObjMaxDt = ObjMinDt.AddDays(150)
            dtpRePay.MinDate = ObjMinDt
            If ObjMaxDt < DtRw("lRePayDt") Then
                ObjMaxDt = DtRw("lRePayDt")
                ObjMaxDt = ObjMaxDt.AddDays(10)
            End If
            dtpRePay.MaxDate = ObjMaxDt
            dtpRePay.Value = DtRw("lRePayDt")
        Next
        Mode = tmpMode
        If Mode = "FIND" Then
            CrystalReportViewer1.Visible = True
            Dim CrFlName As New zAdvanceReq
            All_Parameters = "'" & gsFinyear & "'," & nDocNo
            Call ReportRefresh(CrFlName, "sp_AdvReqPrn", All_Parameters, "", "", "BbPayroll", "")
        End If
    End Sub

    Private Sub EmplFill()
        Dim mn, yr As Integer
        Dim disStr As String = ""
        mn = Val(Format(dtpAdv.Value, "MM"))
        yr = Val(Format(dtpAdv.Value, "yyyy"))
        EmpCd = grdEmpl.CurrentRow.Cells(9).Value
        txtCard.Text = grdEmpl.CurrentRow.Cells(2).Value
        txtEmpl.Text = grdEmpl.CurrentRow.Cells(3).Value
        txtDept.Text = grdEmpl.CurrentRow.Cells(5).Value
        txtDesg.Text = grdEmpl.CurrentRow.Cells(6).Value
        Call glblMonth()
        gsSql = "select isnull(sum(nAdvAmt-(nRecAmt+nPreAmt + nCanAmt)),0) as pnd from BbPayRoll..pradvmas a, BbPAGen..prempmas b where a.cAdvLoan = 'B' " _
                & "and nAdvAmt-(nRecAmt+nPreAmt + nCanAmt) > 0 and a.cempcode='" & EmpCd & "' and b.cempcode=a.cempcode "
        Dim gDsEFill As New DataSet
        DataSet_Filling(gDsEFill, gsSql)
        If gDsEFill.Tables(0).Rows.Count > 0 Then
            txtPnd.Text = Format(Math.Round(gDsEFill.Tables(0).Rows(0).Item("pnd"), 0), "#.00")
        End If
        If mn >= 4 Then
            gsSql = "select cmonth, cyear, nTotLeave from BbPayRoll..PrAttnHead where cempcode='" & EmpCd _
                    & "' and cmonth='" & glbMonth(mn - 1, 1) & "' and cyear='" & yr & "' union " _
                    & "select cmonth, cyear, nTotLeave from BbPayRoll..PrAttnHead where cempcode='" & EmpCd _
                    & "' and cmonth='" & glbMonth(mn - 2, 1) & "' and cyear='" & yr & "' union " _
                    & "select cmonth, cyear, nTotLeave from BbPayRoll..PrAttnHead where cempcode='" & EmpCd _
                    & "' and cmonth='" & glbMonth(mn - 3, 1) & "' and cyear='" & yr & "'"
        Else
            gsSql = "select cmonth, cyear, nTotLeave from BbPayRoll..PrAttnHead where cempcode='" & EmpCd _
                    & "' and cmonth='" & glbMonth(IIf(mn - 1 > 0, mn - 1, 12 + mn - 1), 1) & "' and cyear='" & IIf(mn - 1 > 0, yr, yr - 1) & "' union " _
                    & "select cmonth, cyear, nTotLeave from BbPayRoll..PrAttnHead where cempcode='" & EmpCd _
                    & "' and cmonth='" & glbMonth(IIf(mn - 2 > 0, mn - 2, 12 + mn - 2), 1) & "' and cyear='" & IIf(mn - 2 > 0, yr, yr - 1) & "' union " _
                    & "select cmonth, cyear, nTotLeave from BbPayRoll..PrAttnHead where cempcode='" & EmpCd _
                    & "' and cmonth='" & glbMonth(IIf(mn - 3 > 0, mn - 3, 12 + mn - 3), 1) & "' and cyear='" & IIf(mn - 3 > 0, yr, yr - 1) & "'"
        End If
        Dim gDs3Lv As New DataSet
        DataSet_Filling(gDs3Lv, gsSql)
        If gDs3Lv.Tables(0).Rows.Count > 0 Then
            For Each DtRw As DataRow In gDs3Lv.Tables(0).Rows
                disStr = disStr & glbMonth(DtRw("cmonth"), 2) & " - " & DtRw("nTotLeave") & ", "
            Next
        Else
            disStr = "NEWLY JOIN"
        End If
        'REPAYMENT MINIMUM DATE SET
        gsSql = "select isnull(max(cYear+cMonth),'') as cYrMn from PrPayHead where cEmpCode = '" & EmpCd & "' "
        Dim gDsMaxMon As New DataSet
        DataSet_Filling(gDsMaxMon, gsSql)
        If gDsMaxMon.Tables(0).Rows.Count > 0 Then
            If gDsMaxMon.Tables(0).Rows(0).Item("cYrMn").ToString.Trim <> "" Then
                MinYear = Val(Strings.Left(gDsMaxMon.Tables(0).Rows(0).Item("cYrMn").ToString.Trim, 4))
                MinMon = Val(Strings.Right(gDsMaxMon.Tables(0).Rows(0).Item("cYrMn").ToString.Trim, 2))
                If MinMon = 12 Then
                    MinYear = MinYear + 1
                    MinMon = 1
                Else
                    MinMon = MinMon + 1
                End If
                dtpRePay.MinDate = CDate(MinYear & "/" & MinMon & "/01")
            Else
                If MinYear = 0 Or MinMon = 0 Then
                    dtpRePay.MinDate = CDate(Year(gdProcessDate) & "/01/01")
                Else
                    dtpRePay.MinDate = CDate(MinYear & "/" & MinMon & "/01")
                End If
            End If
        Else
            If MinYear = 0 Or MinMon = 0 Then
                dtpRePay.MinDate = gdProcessDate.AddDays(-90)
            Else
                dtpRePay.MinDate = CDate(MinYear & "/" & MinMon & "/01")
            End If
        End If
        dtpRePay.MaxDate = dtpRePay.MinDate.AddDays(150)
        txtLast.Text = disStr
        txtPur.Focus()
    End Sub

    Private Sub txtCard_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtCard.KeyDown, txtPur.KeyDown, txtPnd.KeyDown, txtLast.KeyDown, txtDoc.KeyDown, txtAdv.KeyDown, txtDept.KeyDown, txtDiff.KeyDown, dtpRePay.KeyDown, txtEmpl.KeyDown, txtDesg.KeyDown
        If e.KeyCode = 13 Then SendKeys.Send("{TAB}")
    End Sub


    Private Sub txtAdv_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtAdv.KeyPress, txtPnd.KeyPress, txtDoc.KeyPress
        e.KeyChar = Numeric_Only(e.KeyChar)
    End Sub



    Private Sub txtPur_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtPur.KeyPress
        If e.KeyChar = "'" Then
            e.KeyChar = ""
        End If
    End Sub

    Private Sub txtEmi_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtEmi.KeyDown
        If e.KeyCode = Keys.F2 Then
            If Val(txtAdv.Text) > 0 And Val(txtEmi.Text) > 0 Then
                If Val(txtAdv.Text) < Val(txtEmi.Text) Then
                    txtEmi.Text = Val(txtAdv.Text)
                    txtNoOf.Text = 1
                    txtDiff.Text = 0
                ElseIf Val(txtAdv.Text) = Val(txtEmi.Text) Then
                    txtNoOf.Text = 1
                    txtDiff.Text = 0
                Else
                    txtNoOf.Text = Math.Floor((Val(txtAdv.Text) / Val(txtEmi.Text)))
                    txtDiff.Text = Format(Math.Round((Val(txtAdv.Text) - (Val(txtEmi.Text) * Val(txtNoOf.Text))), 0), "#.00")
                    'txtNoOf.Text = Val(txtNoOf.Text) + 1
                End If
                SendKeys.Send("{TAB}")
            End If
            If Val(txtDiff.Text) <= 0 Then
                optFir.Enabled = False
                optFir.Checked = False
                optLast.Enabled = False
                optLast.Checked = False

            Else
                optFir.Enabled = True
                optFir.Checked = False
                optLast.Enabled = True
                optLast.Checked = True
            End If
        ElseIf e.KeyCode = 13 Then
            SendKeys.Send("{TAB}")
        End If
    End Sub

    Private Sub txtEmi_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtEmi.KeyPress
        e.KeyChar = Numeric_Only(e.KeyChar)
    End Sub

    Private Sub txtEmi_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtEmi.Leave
        txtEmi.Text = Format(Val(txtEmi.Text), "#.00")
    End Sub

    Private Sub txtNoOf_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtNoOf.KeyDown
        If e.KeyCode = Keys.F2 Then
            If Val(txtAdv.Text) > 0 And Val(txtNoOf.Text) > 0 Then
                txtNoOf.Text = Math.Floor(Val(txtNoOf.Text))
                txtEmi.Text = Format(Math.Floor(Val(txtAdv.Text) / Val(txtNoOf.Text)), "#.00")
                txtDiff.Text = Format(Math.Round((Val(txtAdv.Text) - (Val(txtEmi.Text) * Val(txtNoOf.Text))), 0), "#.00")
                If Val(txtDiff.Text) <= 0 Then
                    optFir.Enabled = False
                    optFir.Checked = False
                    optLast.Enabled = False
                    optLast.Checked = False

                Else
                    optFir.Enabled = True
                    optFir.Checked = False
                    optLast.Enabled = True
                    optLast.Checked = True
                End If
                SendKeys.Send("{TAB}")
            End If
        ElseIf e.KeyCode = 13 Then
            SendKeys.Send("{TAB}")
        End If
    End Sub

    Private Sub txtNoOf_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtNoOf.KeyPress
        e.KeyChar = Numeric_Only(e.KeyChar)
    End Sub

    Private Sub txtNoOf_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtNoOf.Leave
        txtNoOf.Text = Val(txtNoOf.Text)
    End Sub

    Private Sub txtDiff_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtDiff.KeyPress
        e.KeyChar = ""
    End Sub

    Private Sub txtAdv_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtAdv.Leave
        txtAdv.Text = Format(Val(txtAdv.Text), "#.00")
    End Sub

    Private Sub GridStru()
        'EMPLOYEE NAME FIND
        TbEmpl = New DataTable()

        Dim FYear As DataColumn = New DataColumn("FYear")
        FYear.DataType = System.Type.GetType("System.String")
        TbEmpl.Columns.Add(FYear)

        Dim FDocNo As DataColumn = New DataColumn("FDocNo")
        FDocNo.DataType = System.Type.GetType("System.Single")
        TbEmpl.Columns.Add(FDocNo)

        Dim FEnrl As DataColumn = New DataColumn("FEnrl")
        FEnrl.DataType = System.Type.GetType("System.String")
        TbEmpl.Columns.Add(FEnrl)

        Dim FEmpName As DataColumn = New DataColumn("FEmpName")
        FEmpName.DataType = System.Type.GetType("System.String")
        TbEmpl.Columns.Add(FEmpName)

        Dim FCatg As DataColumn = New DataColumn("FCatg")
        FCatg.DataType = System.Type.GetType("System.String")
        TbEmpl.Columns.Add(FCatg)

        Dim FDept As DataColumn = New DataColumn("FDept")
        FDept.DataType = System.Type.GetType("System.String")
        TbEmpl.Columns.Add(FDept)

        Dim FDesg As DataColumn = New DataColumn("FDesg")
        FDesg.DataType = System.Type.GetType("System.String")
        TbEmpl.Columns.Add(FDesg)

        Dim FCadre As DataColumn = New DataColumn("FCadre")
        FCadre.DataType = System.Type.GetType("System.String")
        TbEmpl.Columns.Add(FCadre)

        Dim FBrn As DataColumn = New DataColumn("FBrn")
        FBrn.DataType = System.Type.GetType("System.String")
        TbEmpl.Columns.Add(FBrn)

        Dim FEmpCd As DataColumn = New DataColumn("FEmpCd")
        FEmpCd.DataType = System.Type.GetType("System.String")
        TbEmpl.Columns.Add(FEmpCd)


        grdEmpl.DataSource = TbEmpl
        grdEmpl.Refresh()

        grdEmpl.Columns(0).HeaderText = "A/c Year"
        grdEmpl.Columns(1).HeaderText = "Doc No"
        grdEmpl.Columns(2).HeaderText = "Enroll No"
        grdEmpl.Columns(3).HeaderText = "Employee Name"
        grdEmpl.Columns(4).HeaderText = "Category"
        grdEmpl.Columns(5).HeaderText = "Department"
        grdEmpl.Columns(6).HeaderText = "Designation"
        grdEmpl.Columns(7).HeaderText = "Cadre"
        grdEmpl.Columns(8).HeaderText = "Branch / Group"
        grdEmpl.Columns(9).HeaderText = "cEmpCode"

        grdEmpl.Columns(0).Width = 40
        grdEmpl.Columns(1).Width = 40
        grdEmpl.Columns(2).Width = 60
        grdEmpl.Columns(3).Width = 160
        grdEmpl.Columns(4).Width = 200
        grdEmpl.Columns(5).Width = 120
        grdEmpl.Columns(6).Width = 160
        grdEmpl.Columns(7).Width = 70
        grdEmpl.Columns(8).Width = 120
        grdEmpl.Columns(9).Width = 0

        grdEmpl.Columns(0).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleLeft
        grdEmpl.Columns(1).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleLeft
        grdEmpl.Columns(2).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleLeft
        grdEmpl.Columns(3).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleLeft
        grdEmpl.Columns(4).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleLeft
        grdEmpl.Columns(5).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleLeft
        grdEmpl.Columns(6).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleLeft
        grdEmpl.Columns(7).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleLeft
        grdEmpl.Columns(8).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleLeft


        grdEmpl.Columns(0).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
        grdEmpl.Columns(1).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
        grdEmpl.Columns(2).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
        grdEmpl.Columns(3).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
        grdEmpl.Columns(4).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
        grdEmpl.Columns(5).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
        grdEmpl.Columns(6).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
        grdEmpl.Columns(7).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
        grdEmpl.Columns(8).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft

        grdEmpl.Columns(0).ReadOnly = True
        grdEmpl.Columns(1).ReadOnly = True
        grdEmpl.Columns(2).ReadOnly = True
        grdEmpl.Columns(3).ReadOnly = True
        grdEmpl.Columns(4).ReadOnly = True
        grdEmpl.Columns(5).ReadOnly = True
        grdEmpl.Columns(6).ReadOnly = True
        grdEmpl.Columns(7).ReadOnly = True
        grdEmpl.Columns(8).ReadOnly = True
        grdEmpl.Columns(9).Visible = False

        grdEmpl.Columns(2).Frozen = True
    End Sub

    Private Sub grdEmpl_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles grdEmpl.CellDoubleClick
        If Mode = "ADD" Then
            grdEmpl.Visible = False
            Call EmplFill()
        Else
            grdEmpl.Visible = False
            Call Retrieve_Detail(grdEmpl.CurrentRow.Cells(0).Value.ToString.Trim, Val(grdEmpl.CurrentRow.Cells(1).Value))
        End If
    End Sub

    Private Sub txtEmpl_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtEmpl.TextChanged
        If Mode = "ADD" Or Mode = "MOD" Or Mode = "DEL" Or Mode = "FIND" Then
            TbEmpl.DefaultView.RowFilter = "FEmpName like '%" & txtEmpl.Text.Trim & "%'"
        End If
    End Sub

    Private Sub ReportRefresh(ByVal CrystalFileName As CrystalDecisions.CrystalReports.Engine.ReportDocument, ByVal StoredProcedureName As String, ByVal AllParameterInText As String, ByVal CompanyNameHeaderText As String, ByVal ReportHeaderText As String, ByVal DataBaseName As String, ByVal SeperatePageYesorNo As String)
        Dim CrysFileName As New CrystalDecisions.CrystalReports.Engine.ReportDocument
        CrysFileName = CrystalFileName
        ''Dim RepoConn As New SqlConnection("Data Source=" & sServerName & ";Initial Catalog=" & DataBaseName & ";Integrated Security=True")
        Dim RepoConn As New SqlConnection("Data Source=" & sServerName & ";Initial Catalog=" & DataBaseName & ";Persist Security Info=True;User ID=" & sUserId & ";Password=" & sUserPwd)
        RepoConn.Open()
        Dim RepoDataSet As New DataSet
        Dim RepoAdapter As New SqlDataAdapter(New SqlCommand((StoredProcedureName & " " & AllParameterInText), RepoConn))
        RepoAdapter.Fill(RepoDataSet, StoredProcedureName)
        CrysFileName.SetDataSource(RepoDataSet.Tables(StoredProcedureName))
        If CompanyNameHeaderText.Trim <> "" Then
            CrysFileName.SetParameterValue("@sUnit", CompanyNameHeaderText)
        End If
        If ReportHeaderText.Trim <> "" Then
            CrysFileName.SetParameterValue("@FrTo", ReportHeaderText)
        End If
        If SeperatePageYesorNo.Trim <> "" Then
            CrysFileName.SetParameterValue("@Separate", IIf(SeperatePageYesorNo.Trim = "Y", True, False))
        End If
        CrystalReportViewer1.ReportSource = CrysFileName
        RepoConn.Close()
    End Sub

    Private Sub txtEmi_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtEmi.TextChanged

    End Sub

    Private Sub txtNoOf_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtNoOf.TextChanged

    End Sub
End Class