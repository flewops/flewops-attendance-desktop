Public Class frmTrnAdvPreClose
    Dim gDataSetNavi As New DataSet
    Dim NaviRowIndex As Single
    Dim EmpCd As String
    Dim FirLas As String
    Dim TmpAdv As Double
    Dim MinYear, MinMon As Integer
    Dim ObjMinDt, ObjMaxDt As Date
    Dim DeduYear, DeduMon As String
    Dim VarCode, DeduType As String
    Dim AbiSno As Integer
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
        MDI.ToolStripLabel1.Text = "ADVANCE PRE CLOSE or RECOVER THROUGH A/C"
        MDI.ToolStripLabel3.Text = ""
        Me.Dock = DockStyle.Fill
        pnlTop.Enabled = False
        gsSql = "select cVarName, cVarCode, cDeduType from BbPAGen..PrVarMas where cVarType = 'D' and cDeduType in('B','C') "
        cmbHead.Items.Clear()
        Dim gDsVar As New DataSet
        DataSet_Filling(gDsVar, gsSql)
        For Each DtRw As DataRow In gDsVar.Tables(0).Rows
            cmbHead.Items.Add(DtRw("cVarName") & " ~ " & DtRw("cVarCode") & " ~ " & DtRw("cDeduType"))
        Next
        Call GridStru()
        Call pprReset()
    End Sub

    Public Sub pprReset()
        Call Frm_Clear(Me)
        Call Mdi_ToolBar_Ctrl(True, True, True, False, False, False, True, True, True, True, True, True)
        grdEmpl.Width = Me.Width - 5
        grdEmpl.Height = Me.Height - 85
        grdEmpl.Visible = False
        pnlTop.Enabled = False
        EmpCd = ""
        gsSql = "select cDivCode, cYear, cMonth, cEmpCode, nABISno, cVarCode, cAdvLoan from BbPayroll..PrAdvRecv " _
                & "where cAdvLoan in ('G','H') order by cYear, cMonth, cEmpCode "
        gDataSetNavi.Clear()
        Call DataSet_Filling(gDataSetNavi, gsSql)
        NaviRowIndex = 0
    End Sub

    Public Sub pprNew()
        Frm_Clear(Me)
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, True, True, False, False, False, False, False)
        pnlTop.Enabled = True
        txtDept.ReadOnly = True
        txtCard.ReadOnly = True
        txtAdv.ReadOnly = True
        txtRecv.ReadOnly = True
        txtPnd.ReadOnly = True
        cmbHead.Focus()
    End Sub

    Public Sub pprModify()
        Frm_Clear(Me)
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, True, True, False, False, False, False, False)
        pnlTop.Enabled = False
        pnlTop.Enabled = True
        txtDept.ReadOnly = True
        txtCard.ReadOnly = True
        txtAdv.ReadOnly = True
        txtRecv.ReadOnly = True
        txtPnd.ReadOnly = True
        cmbHead.Focus()
    End Sub

    Public Sub pprDelete()
        Frm_Clear(Me)
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, True, True, False, False, False, False, False)
        pnlTop.Enabled = False
        pnlTop.Enabled = False
        pnlTop.Enabled = True
        txtDept.ReadOnly = True
        txtCard.ReadOnly = True
        txtAdv.ReadOnly = True
        txtRecv.ReadOnly = True
        txtPnd.ReadOnly = True
        txtClsAmt.ReadOnly = True
        txtReason.ReadOnly = True
        dtpcls.Enabled = False
        cmbHead.Focus()
    End Sub

    Public Sub pprSave()
        If Mode = "ADD" Or Mode = "MOD" Then
            If cmbHead.Text = "" Or cmbHead.SelectedIndex = -1 Then MessageBox.Show("Should be Select Deduction Head...") : Exit Sub
            'If CmbEmp.Text = "" Or CmbEmp.SelectedIndex = -1 Then MessageBox.Show("Should be Select Employee Name...") : Exit Sub
            If EmpCd.Trim = "" Or VarCode.Trim = "" Or DeduType.Trim = "" Or AbiSno = 0 Then MessageBox.Show("Should be select Deduction Head & Employee Name in Properly...") : Exit Sub
            If Val(txtClsAmt.Text) <= 0 Then MessageBox.Show("Should be Enter Pre-Close Amount...") : Exit Sub
            If txtReason.Text.Trim = "" Then MessageBox.Show("Should be Enter Pre-Close Reason...") : Exit Sub
            If Math.Round(Val(txtClsAmt.Text), 0) > Math.Round(Val(txtPnd.Text), 0) Then
                If MessageBox.Show("The Pre-Close Amount > Pending Advance Amount. Are You Accept?", "Deduction Exceed", MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.No Then
                    Exit Sub
                End If
            End If
        End If
        If Mode = "ADD" Then
            On Error GoTo InsertError
            gsSql = "insert into BbPayroll..PrAdvRecv(cDivCode, cYear, cMonth, cEmpCode, nABISno, cAdvLoan, cVarCode, nRecvAmt, cReason, " _
                    & "lDeduDate) values('" & DivCode & "','" & dtpcls.Value.Year & "','" & dtpcls.Value.Month & "','" & EmpCd & "'," _
                    & AbiSno & ",'" & IIf(DeduType = "B", "G", "H") & "','" & VarCode & "'," & Val(txtClsAmt.Text) & ",'" _
                    & txtReason.Text.Trim & "','" & Format(dtpcls.Value, "yyyy/MM/dd") & "') "
            LineInsertAdapeter(gsSql)
            Call MsgFlash("Record Successfully Inserted ...", Me)
        ElseIf Mode = "MOD" Then
            gsSql = "delete BbPayroll..PrAdvRecv where cyear = '" & DeduYear & "' and cMonth = '" & DeduMon.Trim _
                    & "' and cEmpCode = '" & EmpCd & "' and nABISno = " & AbiSno & " and cVarCode = '" & VarCode _
                    & "' and cAdvLoan = '" & IIf(DeduType = "B", "G", "H") & "' "
            LineDeleteAdapeter(gsSql)
            gsSql = "insert into BbPayroll..PrAdvRecv(cDivCode, cYear, cMonth, cEmpCode, nABISno, cAdvLoan, cVarCode, nRecvAmt, cReason, " _
                    & "lDeduDate) values('" & DivCode & "','" & dtpcls.Value.Year & "','" & dtpcls.Value.Month & "','" & EmpCd & "'," _
                    & AbiSno & ",'" & IIf(DeduType = "B", "G", "H") & "','" & VarCode & "'," & Val(txtClsAmt.Text) & ",'" _
                    & txtReason.Text.Trim & "','" & Format(dtpcls.Value, "yyyy/MM/dd") & "') "
            LineUpdateAdapeter(gsSql)
            Call MsgFlash("Record Successfully Updated ...", Me)
        ElseIf Mode = "DEL" Then
            gsSql = "delete BbPayroll..PrAdvRecv where cyear = '" & DeduYear & "' and cMonth = '" & DeduMon.Trim _
                    & "' and cEmpCode = '" & EmpCd & "' and nABISno = " & AbiSno & " and cVarCode = '" & VarCode _
                    & "' and cAdvLoan = '" & IIf(DeduType = "B", "G", "H") & "'"
            LineDeleteAdapeter(gsSql)
            Call MsgFlash("Record Successfully Deleted ...", Me)
        End If
        Exit Sub

InsertError:
        Dim ErrMsg As String
        'ErrMsg = Fun_GetString(CmbEmp.Text, 1, " ~ ") & "'s Current Month Advance Pre-Closing already Updated. You Try Modification Mode ..." & vbNewLine & vbNewLine & vbNewLine & vbNewLine
        'ErrMsg = ErrMsg & Err.Description
        MessageBox.Show(ErrMsg, "Duplicate Entry", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button2, MessageBoxOptions.DefaultDesktopOnly, False)
    End Sub

    Public Sub pprFind()
        Call Frm_Clear(Me)
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, False, True, False, False, False, False, False)
        pnlTop.Enabled = True
        txtDept.ReadOnly = True
        txtCard.ReadOnly = True
        txtAdv.ReadOnly = True
        txtRecv.ReadOnly = True
        txtPnd.ReadOnly = True
        txtClsAmt.ReadOnly = True
        txtReason.ReadOnly = True
        dtpcls.Enabled = False
        cmbHead.Focus()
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
        Call Retrieve_Detail(gDataSetNavi.Tables(0).Rows(NaviRowIndex).Item("cYear"), gDataSetNavi.Tables(0).Rows(NaviRowIndex).Item("cMonth"), gDataSetNavi.Tables(0).Rows(NaviRowIndex).Item("cEmpCode"), gDataSetNavi.Tables(0).Rows(NaviRowIndex).Item("nABISno"), gDataSetNavi.Tables(0).Rows(NaviRowIndex).Item("cVarCode"), gDataSetNavi.Tables(0).Rows(NaviRowIndex).Item("cAdvLoan"))
    End Sub

    Public Sub Retrieve_Detail(ByVal RecYear As String, ByVal RecMon As String, ByVal EmpEmp As String, ByVal AbiAbi As Integer, ByVal VarVar As String, ByVal DeduTp As String)
        'cYear, cMonth, cEmpCode, nABISno, cVarCode
        tmpMode = Mode
        Mode = ""
        gsSql = "select	a.*, b.cEmpName, b.cTickNo, c.cDeptName, d.nAdvAmt, d.nInsAmt, d.nRecAmt, d.nBalAmt from BbPayroll..PrAdvRecv a, BbPAGen..PrEmpMas b, " _
                & "BbPAGen..PrDeptMas c, BbPayroll..PrAdvMas d where a.cyear = '" & RecYear.Trim & "' and a.cMonth = '" & RecMon.Trim & "' and a.cEmpCode = '" _
                & EmpEmp & "' and a.nABISno = " & AbiAbi & " and a.cVarCode = '" & VarVar & "' and a.cAdvLoan = '" & DeduTp & "' and b.cEmpCode = a.cEmpCode and " _
                & "c.cDeptCode=b.cDeptCode and d.cEmpCode = a.cEmpCode and d.nABISno = a.nABISno and d.cAdvLoan = (case when a.cAdvLoan = 'G' then 'B' else 'C' end) and " _
                & "d.cVarCode = a.cVarCode "
        Dim gDsRetv As New DataSet
        DataSet_Filling(gDsRetv, gsSql)
        For Each DtRw As DataRow In gDsRetv.Tables(0).Rows
            EmpCd = DtRw("cempcode")
            DeduYear = RecYear.Trim
            Call Cbo_ItemFind(cmbHead, 2, DtRw("cVarCode"))
            txtEmpl.Text = DtRw("cEmpName")
            txtDept.Text = DtRw("cDeptName")
            txtCard.Text = DtRw("cTickNo")
            txtAdv.Text = Format(DtRw("nAdvAmt"), "#.00")
            If DtRw("nBalAmt") <= 0 Then
                txtPnd.Text = Format((DtRw("nAdvAmt") - DtRw("nRecAmt")), "#.00")
            Else
                txtPnd.Text = Format(DtRw("nBalAmt"), "#.00")
            End If
            txtReason.Text = IIf(IsDBNull(DtRw("cReason")), "", DtRw("cReason"))
            dtpcls.Value = IIf(IsDBNull(DtRw("lDeduDate")), CDate("1900/01/01"), DtRw("lDeduDate"))
            txtRecv.Text = Format((DtRw("nRecAmt") - DtRw("nRecvAmt")), "#.00")
            txtClsAmt.Text = DtRw("nRecvAmt")
            txtPnd.Text = Format((DtRw("nAdvAmt") - Val(txtRecv.Text)), "#.00")
        Next
        Mode = tmpMode
    End Sub


    Private Sub txtCard_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtCard.KeyDown, txtReason.KeyDown, txtPnd.KeyDown, txtAdv.KeyDown, txtDept.KeyDown, txtClsAmt.KeyDown
        If e.KeyCode = 13 Then SendKeys.Send("{TAB}")
    End Sub


    Private Sub txtAdv_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtAdv.KeyPress, txtPnd.KeyPress, txtClsAmt.KeyPress
        e.KeyChar = Numeric_Only(e.KeyChar)
    End Sub

    Private Sub txtPur_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtReason.KeyPress
        If e.KeyChar = "'" Then
            e.KeyChar = ""
        End If
    End Sub

    Private Sub txtEmi_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtRecv.KeyDown
        If e.KeyCode = 13 Then
            SendKeys.Send("{TAB}")
        End If
    End Sub

    Private Sub txtEmi_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtRecv.KeyPress
        e.KeyChar = Numeric_Only(e.KeyChar)
    End Sub

    Private Sub txtAdv_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtAdv.Leave
        txtAdv.Text = Format(Val(txtAdv.Text), "#.00")
    End Sub

    Private Sub cmbHead_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles cmbHead.KeyDown
        If e.KeyCode = 13 Then
            cmbHead.Refresh()
            If cmbHead.SelectedIndex > -1 And cmbHead.Text <> "" Then
                VarCode = Trim(Fun_GetString(cmbHead.Text, 2, " ~ "))
                DeduType = Trim(Fun_GetString(cmbHead.Text, 3, " ~ "))
                If Mode = "ADD" Then
                    If DeduType = "C" Then
                        gsSql = "select distinct x.cEmpCode, x.nBalAmt, x.nABISno, a.cEmpName, a.cTickNo, a.cCadre, '' as cYear, '' as cMonth, " _
                                & "a.cDesgName, b.cDeptName, c.cCatgName, d.cBranName from BbPayroll..PrAdvMas x, " _
                                & "BbPAGen..PrEmpMas a, BbPAGen..PrDeptMas b, BbPAGen..PrCategory c, " _
                                & "BbPAGen..PrBranMas d where x.cVarCode = '" & VarCode _
                                & "' and x.cActive = 'Y' and x.cEmpCode = a.cEmpCode and " _
                                & "b.cDeptCode = a.cDeptCode and c.cCatg = a.cCatg and " _
                                & "d.cBranCode = a.cBranCode order by cEmpName "
                    Else
                        gsSql = "select distinct x.cEmpCode, (nAdvAmt - nRecAmt) as nBalAmt, '' as cYear, '' as cMonth, " _
                                & "x.nABISno, a.cEmpName, a.cTickNo, a.cCadre,  a.cDesgName, b.cDeptName, " _
                                & "c.cCatgName, d.cBranName from BbPayroll..PrAdvMas x, " _
                                & "BbPAGen..PrEmpMas a, BbPAGen..PrDeptMas b, BbPAGen..PrCategory c, " _
                                & "BbPAGen..PrBranMas d where x.cVarCode = '" & VarCode _
                                & "' and x.nAdvAmt > x.nRecAmt and x.cActive = 'Y' and " _
                                & "x.cEmpCode = a.cEmpCode and b.cDeptCode = a.cDeptCode and " _
                                & "c.cCatg = a.cCatg and d.cBranCode = a.cBranCode order by cEmpName "
                    End If
                Else
                    gsSql = "select a.cYear, a.cMonth, a.cEmpCode, b.cEmpName, b.cTickNo, a.nRecvAmt, a.nABISno, lDeduDate, 0 as nBalAmt, " _
                                & "c.cDeptName, d.cCatgName, e.cBranName, b.cDesgName, b.cCadre from BbPayroll..PrAdvRecv a, BbPAGen..PrEmpMas b, " _
                                & "BbPAGen..PrDeptMas c, BbPAGen..PrCategory d, BbPAGen..PrBranMas e  where a.cVarCode = '" & VarCode _
                                & "' and cAdvLoan = '" & IIf(DeduType = "B", "G", "H") & "' and b.cEmpCode = a.cEmpCode and " _
                                & " c.cDeptCode = b.cDeptCode and d.cCatg = b.cCatg and e.cBranCode = b.cBranCode " _
                                & "order by b.cEmpName, a.nABISno "
                End If
                TbEmpl.DefaultView.RowFilter = Nothing
                grdEmpl.Visible = True
                TbEmpl.Clear()
                Dim gDsEmpl As New DataSet
                DataSet_Filling(gDsEmpl, gsSql)
                For Each DtRw As DataRow In gDsEmpl.Tables(0).Rows
                    Row1 = TbEmpl.NewRow()
                    Row1.Item("AbiNo") = DtRw("nABISno")
                    Row1.Item("BalAmt") = DtRw("nBalAmt")
                    Row1.Item("FEmpCd") = DtRw("cEmpCode")
                    Row1.Item("FEnrl") = DtRw("cTickNo")
                    Row1.Item("FEmpName") = DtRw("cEmpName")
                    Row1.Item("FDept") = DtRw("cDeptName")
                    Row1.Item("FDesg") = DtRw("cDesgName")
                    Row1.Item("FCatg") = DtRw("cCatgName")  '
                    Row1.Item("FCadre") = IIf(DtRw("cCadre").ToString.Trim = "S", "STAFF", "WORKER")
                    Row1.Item("FBrn") = DtRw("cBranName")
                    Row1.Item("FRevYear") = DtRw("cYear")
                    Row1.Item("FRevMon") = DtRw("cMonth")
                    TbEmpl.Rows.Add(Row1)
                Next
                grdEmpl.Columns(0).Visible = True
                grdEmpl.Columns(1).Visible = True
                grdEmpl.Refresh()
                txtEmpl.Focus()
            End If
        End If
    End Sub


    Private Sub txtEmpl_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtEmpl.TextChanged
        If Mode = "ADD" Or Mode = "MOD" Or Mode = "DEL" Or Mode = "FIND" Then
            TbEmpl.DefaultView.RowFilter = "FEmpName like '%" & txtEmpl.Text.Trim & "%'"
        End If
    End Sub

    Private Sub GridStru()
        'EMPLOYEE NAME FIND
        TbEmpl = New DataTable()

        Dim FEnrl As DataColumn = New DataColumn("FEnrl")
        FEnrl.DataType = System.Type.GetType("System.String")
        TbEmpl.Columns.Add(FEnrl)

        Dim FEmpName As DataColumn = New DataColumn("FEmpName")
        FEmpName.DataType = System.Type.GetType("System.String")
        TbEmpl.Columns.Add(FEmpName)

        Dim AbiNo As DataColumn = New DataColumn("AbiNo")
        AbiNo.DataType = System.Type.GetType("System.Single")
        TbEmpl.Columns.Add(AbiNo)

        Dim BalAmt As DataColumn = New DataColumn("BalAmt")
        BalAmt.DataType = System.Type.GetType("System.Single")
        TbEmpl.Columns.Add(BalAmt)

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

        Dim FRevYear As DataColumn = New DataColumn("FRevYear")
        FRevYear.DataType = System.Type.GetType("System.String")
        TbEmpl.Columns.Add(FRevYear)

        Dim FRevMon As DataColumn = New DataColumn("FRevMon")
        FRevMon.DataType = System.Type.GetType("System.String")
        TbEmpl.Columns.Add(FRevMon)


        grdEmpl.DataSource = TbEmpl
        grdEmpl.Refresh()

        grdEmpl.Columns(0).HeaderText = "Enroll No"
        grdEmpl.Columns(1).HeaderText = "Employee Name"
        grdEmpl.Columns(2).HeaderText = "Sno"
        grdEmpl.Columns(3).HeaderText = "Balance Amt"
        grdEmpl.Columns(4).HeaderText = "Category"
        grdEmpl.Columns(5).HeaderText = "Department"
        grdEmpl.Columns(6).HeaderText = "Designation"
        grdEmpl.Columns(7).HeaderText = "Cadre"
        grdEmpl.Columns(8).HeaderText = "Branch / Group"
        grdEmpl.Columns(9).HeaderText = "cEmpCode"

        grdEmpl.Columns(0).Width = 40
        grdEmpl.Columns(1).Width = 140
        grdEmpl.Columns(2).Width = 40
        grdEmpl.Columns(3).Width = 60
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

        grdEmpl.Columns(3).DefaultCellStyle.Format = "0.00"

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

    Private Sub grdEmpl_CellMouseDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellMouseEventArgs) Handles grdEmpl.CellMouseDoubleClick
        If Mode = "ADD" Then
            grdEmpl.Visible = False
            EmpCd = grdEmpl.CurrentRow.Cells("FEmpCd").Value
            txtEmpl.Text = grdEmpl.CurrentRow.Cells("FEmpName").Value
            AbiSno = grdEmpl.CurrentRow.Cells("AbiNo").Value
            gsSql = "select a.*, b.cTickNo, c.cDeptName from BbPayroll..PrAdvMas a, BbPAGen..PrEmpMas b, BbPAGen..PrDeptMas c where a.cEmpCode = '" _
                    & EmpCd & "' and a.nAbiSno = " & AbiSno & " and a.cVarCode = '" & VarCode & "' and b.cEmpCode = a.cEmpCode and " _
                    & "c.cDeptCode = b.cDeptCode "
            Dim gDsEmpldb As New DataSet
            DataSet_Filling(gDsEmpldb, gsSql)
            If gDsEmpldb.Tables(0).Rows.Count > 0 Then
                txtDept.Text = gDsEmpldb.Tables(0).Rows(0).Item("cDeptName").Value
                txtCard.Text = gDsEmpldb.Tables(0).Rows(0).Item("cTickNo")
                txtAdv.Text = Format(gDsEmpldb.Tables(0).Rows(0).Item("nAdvAmt"), "#.00")
                txtRecv.Text = gDsEmpldb.Tables(0).Rows(0).Item("nRecAmt")
                If gDsEmpldb.Tables(0).Rows(0).Item("nBalAmt") <= 0 Then
                    txtPnd.Text = (gDsEmpldb.Tables(0).Rows(0).Item("nAdvAmt") - gDsEmpldb.Tables(0).Rows(0).Item("nRecAmt"))
                Else
                    txtPnd.Text = gDsEmpldb.Tables(0).Rows(0).Item("nBalAmt")
                End If
            End If
            dtpcls.Value = gdProcessDate            'CDate("2011/09/21")
            txtReason.Text = ""
            txtClsAmt.ReadOnly = False
            txtReason.ReadOnly = False
            dtpcls.Enabled = True
            txtClsAmt.Focus()
        Else
            grdEmpl.Visible = False
            EmpCd = grdEmpl.CurrentRow.Cells("FEmpCd").Value.ToString.Trim
            AbiSno = Val(grdEmpl.CurrentRow.Cells("AbiNo").Value)
            DeduYear = grdEmpl.CurrentRow.Cells("FRevYear").Value.ToString.Trim
            DeduMon = grdEmpl.CurrentRow.Cells("FRevMon").Value.ToString.Trim
            Call Retrieve_Detail(Trim(DeduYear), Trim(DeduMon), Trim(EmpCd), Val(AbiSno), Trim(VarCode), Trim(IIf(DeduType = "B", "G", "H")))
            If Mode = "MOD" Then
                txtClsAmt.ReadOnly = False
                txtReason.ReadOnly = False
            End If
        End If
    End Sub

End Class