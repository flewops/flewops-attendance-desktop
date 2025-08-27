Public Class frmTrnAdvReqCancel
    Dim gDataSetNavi As New DataSet
    Dim NaviRowIndex As Single
    Dim EmpCd As String
    Dim FirLas As String
    Dim TmpAdv As Double
    Dim MinYear, MinMon As Integer
    Dim ObjMinDt, ObjMaxDt As Date
    Dim ReqYear As String
    Dim TbEmpl As DataTable
    Dim DRow As DataRow
    Dim Row1 As DataRow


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
        MDI.ToolStripLabel1.Text = "ADVANCE CANCEL / REJECTION"
        MDI.ToolStripLabel3.Text = ""
        Me.Dock = DockStyle.Fill
        pnlTop.Enabled = False
        ObjMinDt = dtpRePay.MinDate
        ObjMaxDt = dtpRePay.MaxDate
        Call GridStru()
        Call pprReset()
    End Sub

    Public Sub pprReset()
        Call Frm_Clear(Me)
        Call Mdi_ToolBar_Ctrl(True, True, True, False, False, False, True, True, True, True, True, True)
        grdEmpl.Visible = False
        grdEmpl.Width = Me.Width - 5
        grdEmpl.Height = Me.Height - 85
        EmpCd = ""
        txtPnd.Enabled = False
        txtLast.Enabled = False
        dtpRePay.MinDate = ObjMinDt
        dtpRePay.MaxDate = ObjMaxDt
        gsSql = "select isnull(max(cYear+cMonth),'') as cYrMn from PrPayHead "
        Dim gDsPayHd As New DataSet
        DataSet_Filling(gDsPayHd, gsSql)
        If gDsPayHd.Tables(0).Rows.Count > 0 Then
            MinYear = Val(Strings.Left(gDsPayHd.Tables(0).Rows(0).Item("cYrMn").ToString.Trim, 4))
            MinMon = Val(Strings.Right(gDsPayHd.Tables(0).Rows(0).Item("cYrMn").ToString.Trim, 2))
        End If
        gsSql = "select cyear, ndocno from BbPayroll..PrAdvCan where cyear='" & gsFinyear.Trim & "' order by cyear,ndocno "
        gDataSetNavi.Clear()
        Call DataSet_Filling(gDataSetNavi, gsSql)
        NaviRowIndex = 0
    End Sub


    Public Sub pprNew()
        Frm_Clear(Me)
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, True, True, False, False, False, False, False)
        txtLast.ReadOnly = True
        txtPnd.ReadOnly = True
        txtDept.ReadOnly = True
        txtDiff.ReadOnly = True
        txtAppAmt.ReadOnly = True
        TbEmpl.DefaultView.RowFilter = Nothing
        grdEmpl.Visible = True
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

    Public Sub pprModify()
        Frm_Clear(Me)
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, True, True, False, False, False, False, False)
        txtLast.ReadOnly = True
        txtPnd.ReadOnly = True
        txtDept.ReadOnly = True
        txtDiff.ReadOnly = True
        txtAppAmt.ReadOnly = True
        TbEmpl.DefaultView.RowFilter = Nothing
        grdEmpl.Visible = True
        TbEmpl.Clear()
        gsSql = "select distinct y.cYear, y.nDocNo, a.cEmpCode, a.cEmpName, a.cTickNo, a.cCadre, a.cDesgName, b.cDeptName, c.cCatgName, d.cBranName " _
                & "from BbPayroll..PrAdvCan x, BbPayroll..PrAdvReq y, BbPAGen..PrEmpMas a, BbPAGen..PrDeptMas b, BbPAGen..PrCategory c, BbPAGen..PrBranMas d " _
                & "where x.cyear = '" & gsFinyear.Trim & "' and y.cYear = x.cYear and y.nDocNo = x.nDocNo and y.cEmpCode = a.cEmpCode and " _
                & "b.cDeptCode = a.cDeptCode and c.cCatg = a.cCatg and d.cBranCode = a.cBranCode order by cEmpName "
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
        TbEmpl.DefaultView.RowFilter = Nothing
        grdEmpl.Visible = True
        TbEmpl.Clear()
        gsSql = "select distinct y.cYear, y.nDocNo, a.cEmpCode, a.cEmpName, a.cTickNo, a.cCadre, a.cDesgName, b.cDeptName, c.cCatgName, d.cBranName " _
                & "from BbPayroll..PrAdvCan x, BbPayroll..PrAdvReq y, BbPAGen..PrEmpMas a, BbPAGen..PrDeptMas b, BbPAGen..PrCategory c, BbPAGen..PrBranMas d " _
                & "where x.cyear = '" & gsFinyear.Trim & "' and y.cYear = x.cYear and y.nDocNo = x.nDocNo and y.cEmpCode = a.cEmpCode and " _
                & "b.cDeptCode = a.cDeptCode and c.cCatg = a.cCatg and d.cBranCode = a.cBranCode order by cEmpName "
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
            If optCan.Checked = False And optRej.Checked = False Then MessageBox.Show("Should be Select Cancel Type...") : Exit Sub
            If txtReas.Text.Trim = "" Then MessageBox.Show("Should be Enter Reason...") : Exit Sub
        End If

        If Mode = "ADD" Then
            If Val(txtDoc.Text) <= 0 Then Exit Sub
            gsSql = "insert into BbPayroll..PrAdvCan(cYear, nDocNo, lCanDate, cCanType, cCanReason) values('" _
                    & ReqYear.Trim & "'," & Val(txtDoc.Text) & ",'" & Format(dtpCan.Value, "yyyy/MM/dd") _
                    & "','" & IIf(optRej.Checked, "R", "C") & "','" & txtReas.Text.Trim & "')"
            LineInsertAdapeter(gsSql)
            gsSql = "update BbPayroll..PrAdvReq set cApproved = '" & IIf(optRej.Checked, "R", "C") _
                    & "' where cYear = '" & ReqYear.Trim & "' and nDocNo = " & Val(txtDoc.Text.Trim)
            LineUpdateAdapeter(gsSql)
            Call MsgFlash("Record Successfully Inserted ...", Me)
        ElseIf Mode = "MOD" Then
            If Val(txtDoc.Text) <= 0 Then Exit Sub
            gsSql = "update BbPayroll..PrAdvCan set cCanType = '" & IIf(optRej.Checked, "R", "C") & "', cCanReason = '" & txtReas.Text.Trim _
                    & "' where cYear = '" & ReqYear.Trim & "' and nDocNo = " & Val(txtDoc.Text.Trim)
            LineUpdateAdapeter(gsSql)
            Call MsgFlash("Record Successfully Updated ...", Me)
        ElseIf Mode = "DEL" Then
            gsSql = "delete BbPayroll..PrAdvCan where cYear = '" & ReqYear.Trim & "' and nDocNo = " & Val(txtDoc.Text)
            LineDeleteAdapeter(gsSql)
            gsSql = "update BbPayroll..PrAdvReq set cApproved = 'N' where cYear = '" & ReqYear.Trim & "' and nDocNo = " & Val(txtDoc.Text.Trim)
            LineUpdateAdapeter(gsSql)
            Call MsgFlash("Record Successfully Deleted ...", Me)
        End If
    End Sub

    Public Sub pprFind()
        Call Frm_Clear(Me)
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, False, True, False, False, False, False, False)
        TbEmpl.DefaultView.RowFilter = Nothing
        grdEmpl.Visible = True
        TbEmpl.Clear()
        gsSql = "select distinct y.cYear, y.nDocNo, a.cEmpCode, a.cEmpName, a.cTickNo, a.cCadre, a.cDesgName, b.cDeptName, c.cCatgName, d.cBranName " _
                & "from BbPayroll..PrAdvCan x, BbPayroll..PrAdvReq y, BbPAGen..PrEmpMas a, BbPAGen..PrDeptMas b, BbPAGen..PrCategory c, BbPAGen..PrBranMas d " _
                & "where x.cyear = '" & gsFinyear.Trim & "' and y.cYear = x.cYear and y.nDocNo = x.nDocNo and y.cEmpCode = a.cEmpCode and " _
                & "b.cDeptCode = a.cDeptCode and c.cCatg = a.cCatg and d.cBranCode = a.cBranCode order by cEmpName "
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
        gsSql = "select	a.*, b.cEmpName, b.cTickNo, c.cDeptName from BbPayroll..PrAdvReq a,BbPAGen..PrEmpMas b, BbPAGen..PrDeptMas c where a.cyear = '" & cAdvYr.Trim _
                & "' and a.ndocno=" & Val(nDocNo) & " and b.cEmpCode = a.cEmpCode and c.cDeptCode=b.cDeptCode "
        Dim gDsRetv As New DataSet
        DataSet_Filling(gDsRetv, gsSql)
        For Each DtRw As DataRow In gDsRetv.Tables(0).Rows
            EmpCd = DtRw("cempcode")
            txtEmpl.Text = DtRw("cEmpName")
            ReqYear = cAdvYr.Trim
            txtDoc.Text = DtRw("nDocNo")
            txtDept.Text = DtRw("cDeptName")
            txtCard.Text = DtRw("cTickNo")
            dtpAdv.Value = DtRw("lAdvDt")
            txtPnd.Text = DtRw("nPendg")
            txtLast.Text = DtRw("cPrvThrMon")
            txtPur.Text = DtRw("cPurpose")
            txtAdv.Text = DtRw("nAdvAmt")
            txtEmi.Text = DtRw("nInstAmt")
            txtNoOf.Text = DtRw("nTotInst")
            txtDiff.Text = DtRw("nFLInst")
            txtAdjType.Text = ""
            If DtRw("cFLFlag") = "F" Then
                txtAdjType.Text = "FIRST"
            ElseIf DtRw("cFLFlag") = "L" Then
                txtAdjType.Text = "LAST"
            End If
            txtAppAmt.Text = Val(DtRw("nAppAmt"))
            dtpRePay.MinDate = ObjMinDt
            dtpRePay.MaxDate = ObjMaxDt
            dtpRePay.Value = DtRw("lRePayDt")
            dtpRePay.MinDate = dtpRePay.Value.AddDays(-14)
            dtpRePay.MaxDate = dtpRePay.MinDate.AddDays(150)
            optCan.Checked = False
            optRej.Checked = False
            txtReas.Text = ""
        Next
        If tmpMode <> "ADD" Then
            gsSql = "select	a.* from BbPayroll..PrAdvCan a where a.cyear = '" & cAdvYr.Trim & "' and a.ndocno=" & nDocNo
            Dim gDsAdvCan As New DataSet
            DataSet_Filling(gDsAdvCan, gsSql)
            If gDsAdvCan.Tables(0).Rows.Count > 0 Then
                If gDsAdvCan.Tables(0).Rows(0).Item("cCanType") = "C" Then
                    optCan.Checked = True
                Else
                    optRej.Checked = True
                End If
                txtReas.Text = gDsAdvCan.Tables(0).Rows(0).Item("cCanReason")
                dtpCan.Value = gDsAdvCan.Tables(0).Rows(0).Item("lCanDate")
            End If
        End If
        Mode = tmpMode
    End Sub


    Private Sub txtCard_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtCard.KeyDown, txtPur.KeyDown, txtPnd.KeyDown, txtLast.KeyDown, txtDoc.KeyDown, txtAdv.KeyDown, txtDept.KeyDown, txtDiff.KeyDown, dtpRePay.KeyDown, txtEmpl.KeyDown
        If e.KeyCode = 13 Then SendKeys.Send("{TAB}")
    End Sub


    Private Sub txtAdv_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtAdv.KeyPress, txtPnd.KeyPress, txtDoc.KeyPress
        e.KeyChar = Numeric_Only(e.KeyChar)
    End Sub

    Private Sub cmbFind_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs)
        
    End Sub

    Private Sub txtPur_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtPur.KeyPress
        If e.KeyChar = "'" Then
            e.KeyChar = ""
        End If
    End Sub

    Private Sub txtEmi_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtEmi.KeyDown
        If e.KeyCode = 13 Then
            SendKeys.Send("{TAB}")
        End If
    End Sub

    Private Sub txtEmi_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtEmi.KeyPress
        e.KeyChar = Numeric_Only(e.KeyChar)
    End Sub


    Private Sub txtNoOf_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtNoOf.KeyDown
        If e.KeyCode = 13 Then
            SendKeys.Send("{TAB}")
        End If
    End Sub

    Private Sub txtNoOf_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtNoOf.KeyPress
        e.KeyChar = Numeric_Only(e.KeyChar)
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

        grdEmpl.Columns(0).HeaderText = "Enroll No"
        grdEmpl.Columns(1).HeaderText = "Enroll No"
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
        grdEmpl.Visible = False
        Call Retrieve_Detail(grdEmpl.CurrentRow.Cells(0).Value.ToString.Trim, Val(grdEmpl.CurrentRow.Cells(1).Value))
        If Mode = "ADD" Or Mode = "MOD" Then
            txtDoc.ReadOnly = True
            dtpAdv.Enabled = False
            txtEmpl.ReadOnly = True
            txtDept.ReadOnly = True
            txtCard.ReadOnly = True
            txtLast.ReadOnly = True
            txtPnd.ReadOnly = True
            txtPur.ReadOnly = True
            txtAdv.ReadOnly = True
            txtEmi.ReadOnly = True
            txtNoOf.ReadOnly = True
            txtDiff.ReadOnly = True
            txtAdjType.ReadOnly = True
            txtAppAmt.ReadOnly = True
            dtpRePay.Enabled = False
            dtpCan.Enabled = False
            dtpCan.Value = gdProcessDate
            GroupBox1.Enabled = True
            optCan.Checked = True
            optCan.Focus()
        Else
            GroupBox1.Enabled = False
        End If
    End Sub

    Private Sub txtEmpl_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtEmpl.TextChanged
        If Mode = "ADD" Or Mode = "MOD" Or Mode = "DEL" Or Mode = "FIND" Then
            TbEmpl.DefaultView.RowFilter = "FEmpName like '%" & txtEmpl.Text.Trim & "%'"
        End If
    End Sub
End Class