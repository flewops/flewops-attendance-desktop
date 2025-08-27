
Public Class frmTrnAdvHandLoan
    Dim gDataSetNavi As New DataSet
    Dim NaviRowIndex As Single
    Dim EmpCd As String
    Dim FirLas As String
    Dim TmpAdv As Double
    Dim MinYear, MinMon As Integer
    Dim TbEmplDetl As DataTable
    Dim TbIssuedDetl As DataTable
    Dim DRow As DataRow
    Dim Row1 As DataRow
    Dim REqNo As Single
    Dim All_Parameters As String
    Dim PendAmt As Double
    Dim SP_Name, Sub_Sp_Name As String
    Dim Sub_All_Parameters As String
    Dim FrTo As String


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
        MDI.ToolStripLabel1.Text = "SALARY ADVANCE ISSUED"
        MDI.ToolStripLabel3.Text = ""
        Me.Dock = DockStyle.Fill
        Call GridStru()
        Call pprReset()
    End Sub

    Public Sub pprReset()
        Call Frm_Clear(Me)
        Call Mdi_ToolBar_Ctrl(True, True, True, False, False, False, True, True, True, True, True, True)
        MDI.ToolStripLabel3.Text = ""
        txtAdvNo.ReadOnly = True
        dtpIssued.Enabled = True
        TbIssuedDetl.Clear()
        EmpCd = ""
        PendAmt = 0
        txtPendingAmt.Enabled = False
        grdEmpl.Visible = False
        gsSql = "select isnull(max(cYear+cMonth),'') as cYrMn from PrPayHead "
        Dim gDsPayHd As New DataSet
        DataSet_Filling(gDsPayHd, gsSql)
        If gDsPayHd.Tables(0).Rows.Count > 0 Then
            MinYear = Val(Strings.Left(gDsPayHd.Tables(0).Rows(0).Item(0).ToString.Trim, 4))
            MinMon = Val(Strings.Right(gDsPayHd.Tables(0).Rows(0).Item(0).ToString.Trim, 2))
        End If
        TbEmplDetl.DefaultView.RowFilter = Nothing
        gsSql = "select cEmpCode from BbPayroll..PrAdvHandIss order by cEmpCode "
        gDataSetNavi.Clear()
        Call DataSet_Filling(gDataSetNavi, gsSql)
        NaviRowIndex = 0
        PanelCristal.Visible = False
    End Sub

    Public Sub pprNew()
        Frm_Clear(Me)
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, True, True, False, False, False, False, False)
        MDI.ToolStripLabel3.Text = "NEW"
        TbIssuedDetl.Clear()
        txtCard.Focus()
        txtPendingAmt.ReadOnly = True
        txtAdvNo.ReadOnly = True
        txtDept.ReadOnly = True
        txtPurpose.ReadOnly = False
        txtHandLoan.ReadOnly = False
        dtpIssued.Enabled = True
        TbEmplDetl.DefaultView.RowFilter = Nothing
        grdEmpl.Visible = True
        TbEmplDetl.Clear()
        gsSql = "select a.cEmpCode, a.cEmpName, a.cTickNo, a.cCadre, a.cDesgName, b.cDeptName, c.cCatgName, d.cBranName from BbPAGen..PrEmpMas a, " _
                & "BbPAGen..PrDeptMas b, BbPAGen..PrCategory c, BbPAGen..PrBranMas d where a.bWorking = 1 and b.cDeptCode = a.cDeptCode and " _
                & "c.cCatg = a.cCatg and d.cBranCode = a.cBranCode order by cEmpName "
        Dim gDsEmp As New DataSet
        DataSet_Filling(gDsEmp, gsSql)
        For Each DtRw As DataRow In gDsEmp.Tables(0).Rows
            Row1 = TbEmplDetl.NewRow()
            Row1.Item("FEmpCd") = DtRw("cEmpCode")
            Row1.Item("FEnrl") = DtRw("cTickNo")
            Row1.Item("FEmpName") = DtRw("cEmpName")
            Row1.Item("FDept") = DtRw("cDeptName")
            Row1.Item("FDesg") = DtRw("cDesgName")
            Row1.Item("FCatg") = DtRw("cCatgName")  '
            Row1.Item("FCadre") = IIf(DtRw("cCadre").ToString.Trim = "S", "STAFF", "WORKER")
            Row1.Item("FBrn") = DtRw("cBranName")
            TbEmplDetl.Rows.Add(Row1)
        Next
        grdEmpl.Refresh()
        txtEmpl.Focus()
    End Sub

    Public Sub pprModify()
        Frm_Clear(Me)
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, False, True, False, False, False, False, False)
        MDI.ToolStripLabel3.Text = "MODIFY"
        dtpIssued.Enabled = False
        TbIssuedDetl.Clear()
        txtDept.ReadOnly = True
        txtDesg.ReadOnly = True
        txtCard.ReadOnly = True
        txtPendingAmt.ReadOnly = True
        txtAdvNo.ReadOnly = True
        txtPurpose.ReadOnly = True
        txtHandLoan.ReadOnly = True
        TbEmplDetl.DefaultView.RowFilter = Nothing
        grdEmpl.Visible = True
        TbEmplDetl.Clear()
        gsSql = "select a.cEmpCode, a.cEmpName, a.cTickNo, a.cCadre, a.cDesgName, b.cDeptName, c.cCatgName, d.cBranName " _
                & "from BbPAGen..PrEmpMas a, BbPAGen..PrDeptMas b, BbPAGen..PrCategory c, BbPAGen..PrBranMas d " _
                & "where a.cEmpCode in (select distinct cEmpCode from BbPayroll..PrAdvHandIss) and b.cDeptCode = a.cDeptCode and c.cCatg = a.cCatg and " _
                & "d.cBranCode = a.cBranCode order by cEmpName "
        Dim gDsEmp As New DataSet
        DataSet_Filling(gDsEmp, gsSql)
        For Each DtRw As DataRow In gDsEmp.Tables(0).Rows
            Row1 = TbEmplDetl.NewRow()
            Row1.Item("FEmpCd") = DtRw("cEmpCode")
            Row1.Item("FEnrl") = DtRw("cTickNo")
            Row1.Item("FEmpName") = DtRw("cEmpName")
            Row1.Item("FDept") = DtRw("cDeptName")
            Row1.Item("FDesg") = DtRw("cDesgName")
            Row1.Item("FCatg") = DtRw("cCatgName")  '
            Row1.Item("FCadre") = IIf(DtRw("cCadre").ToString.Trim = "S", "STAFF", "WORKER")
            Row1.Item("FBrn") = DtRw("cBranName")
            TbEmplDetl.Rows.Add(Row1)
        Next
        grdEmpl.Refresh()
        txtEmpl.Focus()
    End Sub

    Public Sub pprDelete()
        Frm_Clear(Me)
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, False, True, False, False, False, False, False)
        MDI.ToolStripLabel3.Text = "DELETE"
        dtpIssued.Enabled = False
        TbIssuedDetl.Clear()
        txtDept.ReadOnly = True
        txtDesg.ReadOnly = True
        txtCard.ReadOnly = True
        txtPendingAmt.ReadOnly = True
        txtAdvNo.ReadOnly = True
        txtPurpose.ReadOnly = True
        txtHandLoan.ReadOnly = True
        TbEmplDetl.DefaultView.RowFilter = Nothing
        grdEmpl.Visible = True
        TbEmplDetl.Clear()
        gsSql = "select a.cEmpCode, a.cEmpName, a.cTickNo, a.cCadre, a.cDesgName, b.cDeptName, c.cCatgName, d.cBranName " _
                & "from BbPAGen..PrEmpMas a, BbPAGen..PrDeptMas b, BbPAGen..PrCategory c, BbPAGen..PrBranMas d " _
                & "where a.cEmpCode in (select distinct cEmpCode from BbPayroll..PrAdvHandIss) and b.cDeptCode = a.cDeptCode and c.cCatg = a.cCatg and " _
                & "d.cBranCode = a.cBranCode order by cEmpName "
        Dim gDsEmp As New DataSet
        DataSet_Filling(gDsEmp, gsSql)
        For Each DtRw As DataRow In gDsEmp.Tables(0).Rows
            Row1 = TbEmplDetl.NewRow()
            Row1.Item("FEmpCd") = DtRw("cEmpCode")
            Row1.Item("FEnrl") = DtRw("cTickNo")
            Row1.Item("FEmpName") = DtRw("cEmpName")
            Row1.Item("FDept") = DtRw("cDeptName")
            Row1.Item("FDesg") = DtRw("cDesgName")
            Row1.Item("FCatg") = DtRw("cCatgName")  '
            Row1.Item("FCadre") = IIf(DtRw("cCadre").ToString.Trim = "S", "STAFF", "WORKER")
            Row1.Item("FBrn") = DtRw("cBranName")
            TbEmplDetl.Rows.Add(Row1)
        Next
        grdEmpl.Refresh()
        txtEmpl.Focus()
    End Sub

    Public Sub pprSave()
        If Mode = "ADD" Or Mode = "MOD" Then
            If txtEmpl.Text.Trim = "" Or EmpCd.Trim = "" Then MessageBox.Show("Should be Select the Employee Name ...") : Exit Sub
            'If Trim(txtPurpose.Text) = "" Then MessageBox.Show("Should be Enter the Purpose ...") : Exit Sub
            If Val(txtHandLoan.Text) = 0 Then MessageBox.Show("Should be Enter the Advance") : Exit Sub
        End If
        If Mode = "ADD" Then
            txtAdvNo.Text = 0
            gsSql = "select ISNULL(MAX(nAdvNo),0) from PrAdvHandIss where cAdvYear = '" & gsFinyear & "'"
            Dim gDsAdvMax As New DataSet
            DataSet_Filling(gDsAdvMax, gsSql)
            If gDsAdvMax.Tables(0).Rows.Count > 0 Then
                txtAdvNo.Text = gDsAdvMax.Tables(0).Rows(0).Item(0)
            End If
            txtAdvNo.Text = Val(txtAdvNo.Text) + 1

            gsSql = "select * from BbPayroll..PrAdvHandIss where cEmpCode = '" & EmpCd.Trim & "' AND lIssDate = '" _
                    & Format(dtpIssued.Value, "yyyy/MM/dd") & "'"
            Dim gDsMax As New DataSet
            DataSet_Filling(gDsMax, gsSql)
            If gDsMax.Tables(0).Rows.Count > 0 Then
                MessageBox.Show("Invalid Date. This Date Hand Loan Already Entered...")
                Exit Sub
            End If
            gsSql = "insert into BbPayroll..PrAdvHandIss(cEmpCode, cVarCode, lIssDate, nIssAmt, nRecvAmt, cPurpose, cAdvYear, nAdvNo) values('" _
                    & EmpCd & "', 'D004','" & Format(dtpIssued.Value, "yyyy/MM/dd") & "'," & Val(txtHandLoan.Text) & ", 0, '" & txtPurpose.Text.Trim _
                    & "','" & gsFinyear & "'," & Val(txtAdvNo.Text) & ")"
            LineInsertAdapeter(gsSql)
            'Call MsgFlash("Record Successfully Inserted ...", Me)
            MDI.TsbSave.Enabled = False
            PanelCristal.Visible = True
            Me.Refresh()
            FrTo = ""
            All_Parameters = "'" & gsFinyear & "'," & Val(txtAdvNo.Text)
            Dim CrFlName As New zPay_AdvHand_Voucher
            SP_Name = "sp_Adv_Hand_Voucher"
            Call ReportRefresh(CrFlName, SP_Name, All_Parameters, "", FrTo, "BbPayroll", "")

        ElseIf Mode = "MOD" Then
            If MDI.TsbSave.Enabled = False Then
                MessageBox.Show("Should be Select Hand Load Details...")
                Exit Sub
            End If
            gsSql = "Update BbPayroll..PrAdvHandIss set  nIssAmt = " & Val(txtHandLoan.Text) _
                    & ", cPurpose = '" & txtPurpose.Text.Trim & "' where cEmpCode = '" & EmpCd _
                    & "' AND cVarCode = 'D004' AND lIssDate = '" & Format(dtpIssued.Value, "yyyy/MM/dd") & "'"
            LineUpdateAdapeter(gsSql)
            'Call MsgFlash("Record Successfully Updated ...", Me)
            MDI.TsbSave.Enabled = False
            PanelCristal.Visible = True
            Me.Refresh()
            FrTo = ""
            All_Parameters = "'" & gsFinyear & "'," & Val(txtAdvNo.Text)
            Dim CrFlName As New zPay_AdvHand_Voucher
            SP_Name = "sp_Adv_Hand_Voucher"
            Call ReportRefresh(CrFlName, SP_Name, All_Parameters, "", FrTo, "BbPayroll", "")

        ElseIf Mode = "DEL" Then
            If MDI.TsbSave.Enabled = False Then
                MessageBox.Show("Should be Select Hand Load Details...")
                Exit Sub
            End If
            gsSql = "delete from BbPayroll..PrAdvHandIss where cEmpCode = '" & EmpCd _
                    & "' AND cVarCode = 'D004' AND lIssDate = '" & Format(dtpIssued.Value, "yyyy/MM/dd") & "'"
            LineDeleteAdapeter(gsSql)
            Call MsgFlash("Record Successfully Deleted ...", Me)
        End If
    End Sub

    Public Sub pprFind()
        Call Frm_Clear(Me)
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, False, True, False, False, False, False, False)
        MDI.ToolStripLabel3.Text = "FIND"
        dtpIssued.Enabled = False
        TbIssuedDetl.Clear()
        txtDept.ReadOnly = True
        txtDesg.ReadOnly = True
        txtCard.ReadOnly = True
        txtPendingAmt.ReadOnly = True
        txtPurpose.ReadOnly = True
        txtHandLoan.ReadOnly = True
        TbEmplDetl.DefaultView.RowFilter = Nothing
        grdEmpl.Visible = True
        TbEmplDetl.Clear()
        gsSql = "select a.cEmpCode, a.cEmpName, a.cTickNo, a.cCadre, a.cDesgName, b.cDeptName, c.cCatgName, d.cBranName " _
                & "from BbPAGen..PrEmpMas a, BbPAGen..PrDeptMas b, BbPAGen..PrCategory c, BbPAGen..PrBranMas d " _
                & "where a.cEmpCode in (select distinct cEmpCode from BbPayroll..PrAdvHandIss) and b.cDeptCode = a.cDeptCode and c.cCatg = a.cCatg and " _
                & "d.cBranCode = a.cBranCode order by cEmpName "
        Dim gDsEmp As New DataSet
        DataSet_Filling(gDsEmp, gsSql)
        For Each DtRw As DataRow In gDsEmp.Tables(0).Rows
            Row1 = TbEmplDetl.NewRow()
            Row1.Item("FEmpCd") = DtRw("cEmpCode")
            Row1.Item("FEnrl") = DtRw("cTickNo")
            Row1.Item("FEmpName") = DtRw("cEmpName")
            Row1.Item("FDept") = DtRw("cDeptName")
            Row1.Item("FDesg") = DtRw("cDesgName")
            Row1.Item("FCatg") = DtRw("cCatgName")  '
            Row1.Item("FCadre") = IIf(DtRw("cCadre").ToString.Trim = "S", "STAFF", "WORKER")
            Row1.Item("FBrn") = DtRw("cBranName")
            TbEmplDetl.Rows.Add(Row1)
        Next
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
        Call Retrieve_Detail(gDataSetNavi.Tables(0).Rows(NaviRowIndex).Item("cEmpCode"))
    End Sub

    Public Sub Retrieve_Detail(ByVal EmpEmp As String)
        tmpMode = Mode
        Mode = ""
        gsSql = "select a.cEmpCode, a.cEmpName, a.cTickNo, a.cCadre, a.cDesgName, b.cDeptName, c.cCatgName, d.cBranName " _
        & "from BbPAGen..PrEmpMas a, BbPAGen..PrDeptMas b, BbPAGen..PrCategory c, BbPAGen..PrBranMas d " _
        & "where a.cEmpCode = '" & EmpEmp & "' and b.cDeptCode = a.cDeptCode and c.cCatg = a.cCatg and " _
        & "d.cBranCode = a.cBranCode order by cEmpName "
        Dim gDsRtv As New DataSet
        DataSet_Filling(gDsRtv, gsSql)
        For Each DtRw As DataRow In gDsRtv.Tables(0).Rows
            EmpCd = DtRw("cEmpCode")
            txtCard.Text = DtRw("cTickNo")
            txtEmpl.Text = DtRw("cEmpName")
            txtDept.Text = DtRw("cDeptName")
            txtDesg.Text = DtRw("cDesgName")
        Next

        TbIssuedDetl.Clear()
        PendAmt = 0
        gsSql = "select * from PrAdvHandIss where cEmpCode = '" & EmpEmp.Trim & "' order by lIssDate desc"
        Dim gDsLine As New DataSet
        DataSet_Filling(gDsLine, gsSql)
        For Each DtRw As DataRow In gDsLine.Tables(0).Rows
            Row1 = TbIssuedDetl.NewRow()
            Row1("IsDate") = Format(DtRw("lIssDate"), "yyyy/MM/dd")
            Row1("IsIssAmt") = DtRw("nIssAmt")
            Row1("IsRecvAmt") = DtRw("nRecvAmt")
            Row1("IsPendAmt") = (DtRw("nIssAmt") - DtRw("nRecvAmt"))
            PendAmt += (DtRw("nIssAmt") - DtRw("nRecvAmt"))
            Row1("IsPurp") = DtRw("cPurpose")
            Row1("IsNo") = DtRw("nAdvNo")
            TbIssuedDetl.Rows.Add(Row1)
        Next
        txtPendingAmt.Text = Format(PendAmt, "#0.00")
        Mode = tmpMode
    End Sub

    Private Sub EmplFill()
        EmpCd = grdEmpl.CurrentRow.Cells("FEmpCd").Value
        txtCard.Text = grdEmpl.CurrentRow.Cells("FEnrl").Value
        txtEmpl.Text = grdEmpl.CurrentRow.Cells("FEmpName").Value
        txtDept.Text = grdEmpl.CurrentRow.Cells("FDept").Value
        txtDesg.Text = grdEmpl.CurrentRow.Cells("FDesg").Value
        txtPurpose.Focus()
        TbIssuedDetl.Clear()
        PendAmt = 0
        gsSql = "select * from PrAdvHandIss where cEmpCode = '" & EmpCd.Trim & "' order by lIssDate desc"
        Dim gDsIss As New DataSet
        DataSet_Filling(gDsIss, gsSql)
        For Each DtRw As DataRow In gDsIss.Tables(0).Rows
            Row1 = TbIssuedDetl.NewRow()
            Row1("IsDate") = Format(DtRw("lIssDate"), "yyyy/MM/dd")
            Row1("IsIssAmt") = DtRw("nIssAmt")
            Row1("IsRecvAmt") = DtRw("nRecvAmt")
            Row1("IsPendAmt") = (DtRw("nIssAmt") - DtRw("nRecvAmt"))
            PendAmt += (DtRw("nIssAmt") - DtRw("nRecvAmt"))
            Row1("IsPurp") = DtRw("cPurpose")
            TbIssuedDetl.Rows.Add(Row1)
        Next
        txtPendingAmt.Text = Format(PendAmt, "#0.00")
    End Sub

    Private Sub txtCard_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtCard.KeyDown, txtPurpose.KeyDown, txtPendingAmt.KeyDown, txtHandLoan.KeyDown, txtDept.KeyDown, txtDesg.KeyDown, txtAdvNo.KeyDown
        If e.KeyCode = 13 Then SendKeys.Send("{TAB}")
    End Sub


    Private Sub txtAdv_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtHandLoan.KeyPress, txtPendingAmt.KeyPress
        e.KeyChar = Numeric_Only(e.KeyChar)
    End Sub

    Private Sub txtPur_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtPurpose.KeyPress
        If e.KeyChar = "'" Then
            e.KeyChar = ""
        End If
    End Sub

    Private Sub txtAdv_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtHandLoan.Leave
        txtHandLoan.Text = Format(Val(txtHandLoan.Text), "#.00")
    End Sub

    Private Sub GridStru()
        'EMPLOYEE NAME FIND
        TbEmplDetl = New DataTable()
        TbEmplDetl.Columns.Add(New DataColumn("FEnrl", GetType(Single)))
        TbEmplDetl.Columns.Add(New DataColumn("FEmpName", GetType(String)))
        TbEmplDetl.Columns.Add(New DataColumn("FCatg", GetType(String)))
        TbEmplDetl.Columns.Add(New DataColumn("FDept", GetType(String)))
        TbEmplDetl.Columns.Add(New DataColumn("FDesg", GetType(String)))
        TbEmplDetl.Columns.Add(New DataColumn("FCadre", GetType(String)))
        TbEmplDetl.Columns.Add(New DataColumn("FBrn", GetType(String)))
        TbEmplDetl.Columns.Add(New DataColumn("FEmpCd", GetType(String)))
        grdEmpl.DataSource = TbEmplDetl
        grdEmpl.Refresh()

        Call Grid_Coloum(grdEmpl, True, True, 32, 64, "FEnrl", "Enroll No", 60, "", 1)
        Call Grid_Coloum(grdEmpl, True, True, 16, 16, "FEmpName", "Employee Name", 150, "", 1)
        Call Grid_Coloum(grdEmpl, True, True, 16, 16, "FCatg", "Category", 150, "", 1)
        Call Grid_Coloum(grdEmpl, True, True, 16, 16, "FDept", "Department", 120, "", 1)
        Call Grid_Coloum(grdEmpl, True, True, 16, 16, "FDesg", "Designation", 100, "", 1)
        Call Grid_Coloum(grdEmpl, True, True, 16, 16, "FCadre", "Cadre", 70, "", 1)
        Call Grid_Coloum(grdEmpl, True, True, 16, 16, "FBrn", "Branch", 120, "", 1)
        Call Grid_Coloum(grdEmpl, True, False, 16, 16, "FEmpCd", "cEmpCode", 0, "", 1)
        grdEmpl.Columns("FEmpName").Frozen = True

        'HAND LOAN ISSUED DATES
        TbIssuedDetl = New DataTable()
        TbIssuedDetl.Columns.Add(New DataColumn("IsNo", GetType(Single)))
        TbIssuedDetl.Columns.Add(New DataColumn("IsDate", GetType(String)))
        TbIssuedDetl.Columns.Add(New DataColumn("IsIssAmt", GetType(Single)))
        TbIssuedDetl.Columns.Add(New DataColumn("IsRecvAmt", GetType(Single)))
        TbIssuedDetl.Columns.Add(New DataColumn("IsPendAmt", GetType(Single)))
        TbIssuedDetl.Columns.Add(New DataColumn("IsPurp", GetType(String)))
        grdIssued.DataSource = TbIssuedDetl
        grdIssued.Refresh()

        Call Grid_Coloum(grdIssued, True, True, 32, 32, "IsNo", "Voucher No.", 50, "", 1)
        Call Grid_Coloum(grdIssued, True, True, 32, 32, "IsDate", "Issued Date", 90, "", 1)
        Call Grid_Coloum(grdIssued, True, True, 32, 64, "IsIssAmt", "Hand Loan Amount", 70, "#.00", 1)
        Call Grid_Coloum(grdIssued, True, True, 32, 64, "IsRecvAmt", "Received Amount", 70, "#.00", 1)
        Call Grid_Coloum(grdIssued, True, True, 32, 64, "IsPendAmt", "Pending Amount", 70, "#.00", 1)
        Call Grid_Coloum(grdIssued, True, True, 16, 16, "IsPurp", "Purpose", 150, "", 1)

        PanelCristal.Top = 20
        PanelCristal.Left = 20
        PanelCristal.Width = Me.Width - 40
        PanelCristal.Height = Me.Height - 40
    End Sub

    Private Sub grdEmpl_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles grdEmpl.CellDoubleClick
        If Mode = "ADD" Then
            grdEmpl.Visible = False
            Call EmplFill()
        Else
            grdEmpl.Visible = False
            Call Retrieve_Detail(grdEmpl.CurrentRow.Cells("FEmpCd").Value.ToString.Trim)
        End If
    End Sub

    Private Sub txtEmpl_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtEmpl.KeyDown
        If e.KeyCode = Keys.Down Then
            If grdEmpl.Visible Then
                grdEmpl.Focus()
            End If
        ElseIf e.KeyCode = Keys.Enter Then
            SendKeys.Send("{TAB}")
        End If
    End Sub

    Private Sub txtEmpl_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtEmpl.TextChanged
        If Mode = "ADD" Or Mode = "MOD" Or Mode = "DEL" Or Mode = "FIND" Then
            TbEmplDetl.DefaultView.RowFilter = "FEmpName like '%" & txtEmpl.Text.Trim & "%'"
        End If
    End Sub

    Private Sub grdEmpl_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles grdEmpl.KeyDown
        If e.KeyCode = Keys.Enter Then
            If Mode = "ADD" Then
                grdEmpl.Visible = False
                Call EmplFill()
            Else
                grdEmpl.Visible = False
                Call Retrieve_Detail(grdEmpl.CurrentRow.Cells("FEmpCd").Value.ToString.Trim)
            End If
            e.SuppressKeyPress = False
        End If
    End Sub

    Private Sub grdIssued_CellMouseDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellMouseEventArgs) Handles grdIssued.CellMouseDoubleClick
        If Mode = "MOD" Or Mode = "DEL" Then
            If grdIssued.CurrentRow.Cells("IsRecvAmt").Value = 0 Then
                dtpIssued.Value = grdIssued.CurrentRow.Cells("IsDate").Value
                dtpIssued.Enabled = False
                txtPurpose.Text = grdIssued.CurrentRow.Cells("IsPurp").Value
                txtHandLoan.Text = grdIssued.CurrentRow.Cells("IsIssAmt").Value
                txtAdvNo.Text = grdIssued.CurrentRow.Cells("IsNo").Value
                MDI.TsbSave.Enabled = True
                If Mode = "MOD" Then
                    txtHandLoan.ReadOnly = False
                    txtPurpose.ReadOnly = False
                End If
            Else
                MessageBox.Show("Deletion / Modification Not Allowed...")
            End If

        ElseIf Mode = "FIND" Then
            dtpIssued.Value = grdIssued.CurrentRow.Cells("IsDate").Value
            dtpIssued.Enabled = False
            txtPurpose.Text = grdIssued.CurrentRow.Cells("IsPurp").Value
            txtHandLoan.Text = grdIssued.CurrentRow.Cells("IsIssAmt").Value
        End If
    End Sub

    Private Sub grdIssued_ColumnDividerDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewColumnDividerDoubleClickEventArgs) Handles grdIssued.ColumnDividerDoubleClick

    End Sub

    Private Sub grdIssued_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles grdIssued.KeyDown
        If e.KeyCode = Keys.Enter Then
            If Mode = "MOD" Or Mode = "DEL" Then
                If grdIssued.CurrentRow.Cells("IsRecvAmt").Value = 0 Then
                    dtpIssued.Value = grdIssued.CurrentRow.Cells("IsDate").Value
                    dtpIssued.Enabled = False
                    txtPurpose.Text = grdIssued.CurrentRow.Cells("IsPurp").Value
                    txtHandLoan.Text = grdIssued.CurrentRow.Cells("IsIssAmt").Value
                    MDI.TsbSave.Enabled = True
                    If Mode = "MOD" Then
                        txtHandLoan.ReadOnly = False
                        txtPurpose.ReadOnly = False
                    End If
                Else
                    MessageBox.Show("Deletion / Modification Not Allowed...")
                End If

            ElseIf Mode = "FIND" Then
                dtpIssued.Value = grdIssued.CurrentRow.Cells("IsDate").Value
                dtpIssued.Enabled = False
                txtPurpose.Text = grdIssued.CurrentRow.Cells("IsPurp").Value
                txtHandLoan.Text = grdIssued.CurrentRow.Cells("IsIssAmt").Value
            End If
            e.SuppressKeyPress = False
        End If
    End Sub

    Private Sub ReportRefresh(ByVal CrystalFileName As CrystalDecisions.CrystalReports.Engine.ReportDocument, ByVal StoredProcedureName As String, ByVal AllParameterInText As String, ByVal CompanyNameHeaderText As String, ByVal ReportHeaderText As String, ByVal DataBaseName As String, ByVal SeperatePageYesorNo As String)
        Dim CrysFileName As New CrystalDecisions.CrystalReports.Engine.ReportDocument
        CrysFileName = CrystalFileName
        'CrysFileName.PrintOptions.PrinterName = PrinterName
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
        CrView.ReportSource = CrysFileName
        RepoConn.Close()
    End Sub
End Class