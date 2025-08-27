Public Class frmtrnAdvSanc
    Dim gDataSetNavi As New DataSet
    Dim NaviRowIndex As Single
    Dim TbEmpl As DataTable
    Dim DRow As DataRow
    Dim Row1 As DataRow
    Dim Sb, Bb, Kb As Integer
    Dim EmpCd, AdvCd, FirLas As String
    Dim TmpPayDt As Date
    Dim GrRw, GrCl As Integer
    Dim SaveFlg As Boolean
    Dim AbiNo, PreCan As Integer
    Dim oColumn As New Object
    Dim TbList As DataTable
    Dim TbPay As DataTable
    Dim savefn As Boolean
    Dim ReqAmt As Double
    Dim ReqDoc As Integer
    Dim ReqYear As String
    Dim MaxYr, MaxMn As Integer
    Dim TmpAdv As Double
    Dim MinYear, MinMon As Integer
    Dim ObjMinDt, ObjMaxDt As Date
    Dim FirLast As String
    Dim DateString As String


    Private Sub frmtrnAdvSanc_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, False, False, False, False, False, False, False)
        Mode = ""
        MDI.ToolStripLabel1.Text = ""
        MDI.ToolStripLabel3.Text = ""
        MDI.MenuStrip.Visible = True
    End Sub

    Private Sub frmtrnAdvSanc_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Me.MdiParent = MDI
        MDI.MenuStrip.Visible = False
        MDI.ToolStripLabel1.Text = "ADVANCE SANCTION"
        MDI.ToolStripLabel3.Text = ""
        Me.Dock = DockStyle.Fill
        ObjMinDt = dtpRePay.MinDate
        ObjMaxDt = dtpRePay.MaxDate
        Call GridStru()
        Call pprReset()
        gsSql = "select * from BbPAGen..PrVarMas where cVarType = 'D' and cDeduType = 'B'"
        cmbHead.Items.Clear()
        Dim gDsCmb As New DataSet
        DataSet_Filling(gDsCmb, gsSql)
        For Each DtRw As DataRow In gDsCmb.Tables(0).Rows
            cmbHead.Items.Add(DtRw("cVarName") & " ~ " & DtRw("cVarCode"))
        Next
    End Sub

   

    Private Sub GridStru()
        Dim Sno As New DataGridViewTextBoxColumn        '0
        Dim AdvHead As New DataGridViewTextBoxColumn    '1
        Dim AdvAmt As New DataGridViewTextBoxColumn     '2
        Dim AdvIssDate As New DataGridViewTextBoxColumn '3
        Dim InsAmt As New DataGridViewTextBoxColumn     '4
        Dim NoOfIns As New DataGridViewTextBoxColumn    '5
        Dim DiffAmt As New DataGridViewTextBoxColumn    '6
        Dim DiffAdj As New DataGridViewTextBoxColumn    '7
        Dim RePaySt As New DataGridViewTextBoxColumn    '8
        Dim AdvRefNo As New DataGridViewTextBoxColumn   '9
        Dim AdvRefDt As New DataGridViewTextBoxColumn   '10
        Dim BankACNo As New DataGridViewTextBoxColumn   '11
        Dim RecDues As New DataGridViewTextBoxColumn    '12
        Dim RecAmt As New DataGridViewTextBoxColumn     '13
        Dim PenDues As New DataGridViewTextBoxColumn    '14
        Dim PenAmt As New DataGridViewTextBoxColumn     '15
        Dim PreClDues As New DataGridViewTextBoxColumn  '16
        Dim PreClAmt As New DataGridViewTextBoxColumn   '17
        Dim PreClDate As New DataGridViewTextBoxColumn  '18
        Dim CancelDues As New DataGridViewTextBoxColumn '19
        Dim CancelAmt As New DataGridViewTextBoxColumn  '20
        Dim CancelDate As New DataGridViewTextBoxColumn '21
        Dim CanClRem As New DataGridViewTextBoxColumn   '22
        Dim Mode As New DataGridViewTextBoxColumn       '23
        Dim VarCode As New DataGridViewTextBoxColumn    '24
        Dim ABISno As New DataGridViewTextBoxColumn     '25
        Dim PayDt As New DataGridViewTextBoxColumn      '26
        Dim RePayDt As New DataGridViewTextBoxColumn    '27
        Dim RefDate As New DataGridViewTextBoxColumn    '28
        Dim PreDate As New DataGridViewTextBoxColumn    '29
        Dim CanDate As New DataGridViewTextBoxColumn    '30
        Dim Active As New DataGridViewTextBoxColumn     '31


        grdDedu.Columns.Add(Sno)
        grdDedu.Columns.Add(AdvHead)
        grdDedu.Columns.Add(AdvAmt)
        grdDedu.Columns.Add(AdvIssDate)
        grdDedu.Columns.Add(InsAmt)
        grdDedu.Columns.Add(NoOfIns)
        grdDedu.Columns.Add(DiffAmt)
        grdDedu.Columns.Add(DiffAdj)
        grdDedu.Columns.Add(RePaySt)
        grdDedu.Columns.Add(AdvRefNo)
        grdDedu.Columns.Add(AdvRefDt)
        grdDedu.Columns.Add(BankACNo)
        grdDedu.Columns.Add(RecDues)
        grdDedu.Columns.Add(RecAmt)
        grdDedu.Columns.Add(PenDues)
        grdDedu.Columns.Add(PenAmt)
        grdDedu.Columns.Add(PreClDues)
        grdDedu.Columns.Add(PreClAmt)
        grdDedu.Columns.Add(PreClDate)
        grdDedu.Columns.Add(CancelDues)
        grdDedu.Columns.Add(CancelAmt)
        grdDedu.Columns.Add(CancelDate)
        grdDedu.Columns.Add(CanClRem)
        grdDedu.Columns.Add(Mode)
        grdDedu.Columns.Add(VarCode)
        grdDedu.Columns.Add(ABISno)
        grdDedu.Columns.Add(PayDt)
        grdDedu.Columns.Add(RePayDt)
        grdDedu.Columns.Add(RefDate)
        grdDedu.Columns.Add(PreDate)
        grdDedu.Columns.Add(CanDate)
        grdDedu.Columns.Add(Active)


        grdDedu.Columns(0).HeaderText = "Sno"
        grdDedu.Columns(1).HeaderText = "Advance Head"
        grdDedu.Columns(2).HeaderText = "Advance Amt"
        grdDedu.Columns(3).HeaderText = "Adv. Issued"
        grdDedu.Columns(4).HeaderText = "Inst. Amount"
        grdDedu.Columns(5).HeaderText = "No Of Inst."
        grdDedu.Columns(6).HeaderText = "Diff. Amt"
        grdDedu.Columns(7).HeaderText = "Diff. to be Adjusted"
        grdDedu.Columns(8).HeaderText = "Repay Start Date"
        grdDedu.Columns(9).HeaderText = "Advance Ref. No"
        grdDedu.Columns(10).HeaderText = "Advance Ref. Date"
        grdDedu.Columns(11).HeaderText = "Bank/Insu A/C No"
        grdDedu.Columns(12).HeaderText = "Recovered Dues"
        grdDedu.Columns(13).HeaderText = "Recovered Due Amt"
        grdDedu.Columns(14).HeaderText = "Pending Dues"
        grdDedu.Columns(15).HeaderText = "Pending Amt"
        grdDedu.Columns(16).HeaderText = "Preclosing Dues"
        grdDedu.Columns(17).HeaderText = "Preclosing Amt"
        grdDedu.Columns(18).HeaderText = "Preclosing Date"
        grdDedu.Columns(19).HeaderText = "Cancel Dues"
        grdDedu.Columns(20).HeaderText = "Cancel Amt"
        grdDedu.Columns(21).HeaderText = "Cancel Date"
        grdDedu.Columns(22).HeaderText = "Cancel/Closing Remark"
        grdDedu.Columns(31).HeaderText = "Active"



        grdDedu.Columns(0).Width = 40
        grdDedu.Columns(1).Width = 120
        grdDedu.Columns(2).Width = 80
        grdDedu.Columns(3).Width = 80
        grdDedu.Columns(4).Width = 80
        grdDedu.Columns(5).Width = 80
        grdDedu.Columns(6).Width = 80
        grdDedu.Columns(7).Width = 80
        grdDedu.Columns(8).Width = 90
        grdDedu.Columns(9).Width = 80
        grdDedu.Columns(10).Width = 100
        grdDedu.Columns(11).Width = 90
        grdDedu.Columns(12).Width = 80
        grdDedu.Columns(13).Width = 90
        grdDedu.Columns(14).Width = 80
        grdDedu.Columns(15).Width = 90
        grdDedu.Columns(16).Width = 80
        grdDedu.Columns(17).Width = 80
        grdDedu.Columns(18).Width = 100
        grdDedu.Columns(19).Width = 80
        grdDedu.Columns(20).Width = 80
        grdDedu.Columns(21).Width = 100
        grdDedu.Columns(22).Width = 80
        grdDedu.Columns(23).Width = 0
        grdDedu.Columns(24).Width = 0
        grdDedu.Columns(25).Width = 0
        grdDedu.Columns(26).Width = 0
        grdDedu.Columns(27).Width = 0
        grdDedu.Columns(28).Width = 0
        grdDedu.Columns(29).Width = 0
        grdDedu.Columns(30).Width = 0
        grdDedu.Columns(31).Width = 110

        grdDedu.Columns(23).Visible = False
        grdDedu.Columns(24).Visible = False
        grdDedu.Columns(25).Visible = False
        grdDedu.Columns(26).Visible = False
        grdDedu.Columns(27).Visible = False
        grdDedu.Columns(28).Visible = False
        grdDedu.Columns(29).Visible = False
        grdDedu.Columns(30).Visible = False

        For BbCnt = 0 To grdDedu.Columns.Count - 1
            grdDedu.Columns(BbCnt).ReadOnly = True
        Next

        grdDedu.Refresh()

        TbList = New DataTable("Deductions")
        TbPay = New DataTable("Payment")

        Dim varname As DataColumn = New DataColumn("varname")
        varname.DataType = System.Type.GetType("System.String")
        TbList.Columns.Add(varname)

        Dim varicode As DataColumn = New DataColumn("varicode")
        varicode.DataType = System.Type.GetType("System.String")
        TbList.Columns.Add(varicode)



        TbList.Clear()
        gsSql = "select * from BbPAGen..PrVarMas where cVarType = 'D' and cDeduType = 'B' order by cVarName "
        Dim gDsList As New DataSet
        DataSet_Filling(gDsList, gsSql)
        For Each DtRw As DataRow In gDsList.Tables(0).Rows
            Row1 = TbList.NewRow()
            Row1.Item("varname") = DtRw("cVarName")
            Row1.Item("varicode") = DtRw("cVarCode")
            TbList.Rows.Add(Row1)

        Next

        Dim colhead As DataColumn = New DataColumn("colhead")
        colhead.DataType = System.Type.GetType("System.String")
        TbPay.Columns.Add(colhead)

        Row1 = TbPay.NewRow()
        Row1("colhead") = "FIRST"
        TbPay.Rows.Add(Row1)

        Row1 = TbPay.NewRow()
        Row1("colhead") = "LAST"
        TbPay.Rows.Add(Row1)
        'grdList.Refresh()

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

    Public Sub pprReset()
        Call Frm_Clear(Me)
        Call Mdi_ToolBar_Ctrl(True, True, True, False, False, False, True, True, True, True, True, True)
        grdEmpl.Visible = False
        txtDept.ReadOnly = True
        txtReg.ReadOnly = True
        lblMsg.Visible = False
        grdEmpl.Width = Me.Width - 5
        grdEmpl.Height = Me.Height - 30
        dtpRePay.MinDate = CDate("1990/01/01")
        dtpRePay.MaxDate = CDate(Year(Now) + 2 & "/12/31")
        dtpRePay.MinDate = ObjMinDt
        dtpRePay.MaxDate = ObjMaxDt
        EmpCd = ""
        TmpPayDt = gdProcessDate
        savefn = False
        grdDedu.Rows.Clear()
        gsSql = "select isnull(max(cYear+cMonth),'') as cYrMn from PrPayHead "
        Dim gDsPayHd As New DataSet
        DataSet_Filling(gDsPayHd, gsSql)
        If gDsPayHd.Tables(0).Rows.Count > 0 Then
            MinYear = Val(Strings.Left(gDsPayHd.Tables(0).Rows(0).Item("cYrMn").ToString.Trim, 4))
            MinMon = Val(Strings.Right(gDsPayHd.Tables(0).Rows(0).Item("cYrMn").ToString.Trim, 2))
        End If
        gsSql = "select distinct cEmpCode from  BbPayroll..PrAdvMas where cAdvLoan = 'B' order by cEmpCode "
        gDataSetNavi.Clear()
        Call DataSet_Filling(gDataSetNavi, gsSql)
        NaviRowIndex = 0
    End Sub


    Public Sub pprNew()
        Call Frm_Clear(Me)
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, True, True, False, False, False, False, False)
        txtDept.ReadOnly = True
        txtReg.ReadOnly = True
        txtDiff.ReadOnly = True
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
        Call pprReset()
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, True, True, False, False, False, False, False)
        txtDept.ReadOnly = True
        txtReg.ReadOnly = True
        txtDiff.ReadOnly = True
        TbEmpl.DefaultView.RowFilter = Nothing
        grdEmpl.Visible = True
        TbEmpl.Clear()
        gsSql = "select distinct a.cEmpCode, a.cEmpName, a.cTickNo, a.cCadre, a.cDesgName, b.cDeptName, c.cCatgName, d.cBranName from BbPayroll..PrAdvMas x, " _
                & "BbPAGen..PrEmpMas a, BbPAGen..PrDeptMas b, BbPAGen..PrCategory c, BbPAGen..PrBranMas d where x.cActive = 'Y' and x.nRecAmt = 0 and  " _
                & "x.cEmpCode = a.cEmpCode and b.cDeptCode = a.cDeptCode and c.cCatg = a.cCatg and d.cBranCode = a.cBranCode order by cEmpName "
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

    Public Sub pprDelete()
        Call pprReset()
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, True, True, False, False, False, False, False)
        txtDept.ReadOnly = True
        txtReg.ReadOnly = True
        txtDiff.ReadOnly = True
        TbEmpl.DefaultView.RowFilter = Nothing
        grdEmpl.Visible = True
        TbEmpl.Clear()
        gsSql = "select distinct a.cEmpCode, a.cEmpName, a.cTickNo, a.cCadre, a.cDesgName, b.cDeptName, c.cCatgName, d.cBranName from BbPayroll..PrAdvMas x, " _
                & "BbPAGen..PrEmpMas a, BbPAGen..PrDeptMas b, BbPAGen..PrCategory c, BbPAGen..PrBranMas d where x.cActive = 'Y' and x.nRecAmt = 0 and  " _
                & "x.cEmpCode = a.cEmpCode and b.cDeptCode = a.cDeptCode and c.cCatg = a.cCatg and d.cBranCode = a.cBranCode order by cEmpName "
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

    Public Sub pprFind()
        Call pprReset()
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, False, True, False, False, False, False, False)
        txtDept.ReadOnly = True
        txtReg.ReadOnly = True
        txtDiff.ReadOnly = True
        TbEmpl.DefaultView.RowFilter = Nothing
        grdEmpl.Visible = True
        TbEmpl.Clear()
        gsSql = "select distinct a.cEmpCode, a.cEmpName, a.cTickNo, a.cCadre, a.cDesgName, b.cDeptName, c.cCatgName, d.cBranName from BbPayroll..PrAdvMas x, " _
                & "BbPAGen..PrEmpMas a, BbPAGen..PrDeptMas b, BbPAGen..PrCategory c, BbPAGen..PrBranMas d where x.cEmpCode = a.cEmpCode and " _
                & "b.cDeptCode = a.cDeptCode and c.cCatg = a.cCatg and d.cBranCode = a.cBranCode order by cEmpName "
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


    Private Sub New_Fill(ByVal AdvDocYear As String, ByVal AdvDocNo As Integer)
        gsSql = "select a.*, b.cTickNo, c.cDeptName from BbPayroll..PrAdvReq a, BbPAGen..PrEmpMas b, BbPAGen..PrDeptMas c where a.cYear = '" & AdvDocYear _
                & "' and a.nDocNo = " & AdvDocNo & " and b.cEmpCode = a.cEmpCode and c.cDeptCode = b.cDeptCode "
        Dim gDsNewFl As New DataSet
        DataSet_Filling(gDsNewFl, gsSql)
        For Each DtRw As DataRow In gDsNewFl.Tables(0).Rows
            EmpCd = DtRw("cEmpCode")
            ReqDoc = DtRw("nDocNo")
            ReqYear = DtRw("cYear")
            txtDept.Text = DtRw("cDeptName")
            txtReg.Text = DtRw("cTickNo")
            txtAdvAmt.Text = DtRw("nAdvAmt")
            ReqAmt = DtRw("nAdvAmt")
            lblApply.Text = "Req. Amt:" & Format(DtRw("nAdvAmt"), "#.00")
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
            Try
                dtpRePay.Value = DtRw("lRePayDt")
            Catch ex As Exception

            End Try
        Next
    End Sub

    Private Sub Retrieve_Detail(ByVal EmpEmp As String)
        tmpMode = Mode
        Mode = ""
        Dim StrartFlg As Boolean
        StrartFlg = True
        grdDedu.Rows.Clear()
        gsSql = "select distinct a.*, b.cTickNo, b.cEmpName, c.cDeptName, d.cVarName from  BbPayroll..PrAdvMas a,BbPAGen..PrEmpMas b, BbPAGen..PrDeptMas c, " _
                & "BbPAGen..PrVarMas d where a.cDivCode='" & DivCode & "' and a.cAdvLoan = 'B' and a.cEmpCode='" & EmpEmp & "' and b.cEmpCode = a.cEmpCode and " _
                & "c.cDeptCode = b.cDeptCode and d.cVarCode = a.cVarCode "
        Dim gDsRetv As New DataSet
        DataSet_Filling(gDsRetv, gsSql)
        For Each DtRw As DataRow In gDsRetv.Tables(0).Rows
            If StrartFlg Then
                EmpCd = DtRw("cEmpCode")
                txtEmpl.Text = DtRw("cEmpName")
                txtDept.Text = DtRw("cDeptName")
                txtReg.Text = DtRw("cTickNo")
                Call Cbo_ItemFind(cmbHead, 2, DtRw("cVarCode"))
                If tmpMode = "NAVI" Then
                    AbiNo = DtRw("nABISno")
                End If
                StrartFlg = False
            End If
            grdDedu.Rows.Add()
            grdDedu.Rows(grdDedu.Rows.Count - 1).Cells(0).Value = grdDedu.Rows.Count
            grdDedu.Rows(grdDedu.Rows.Count - 1).Cells(1).Value = DtRw("cVarName")
            grdDedu.Rows(grdDedu.Rows.Count - 1).Cells(2).Value = DtRw("nAdvAmt")
            grdDedu.Rows(grdDedu.Rows.Count - 1).Cells(3).Value = Format(DtRw("lPayDt"), "dd/MM/yyyy")
            grdDedu.Rows(grdDedu.Rows.Count - 1).Cells(4).Value = DtRw("nInsAmt")
            grdDedu.Rows(grdDedu.Rows.Count - 1).Cells(5).Value = DtRw("nTotInst")
            grdDedu.Rows(grdDedu.Rows.Count - 1).Cells(6).Value = DtRw("nFlInst")
            grdDedu.Rows(grdDedu.Rows.Count - 1).Cells(7).Value = ""
            If DtRw("cFlFlag") = "F" Then
                grdDedu.Rows(grdDedu.Rows.Count - 1).Cells(7).Value = "FIRST"
            ElseIf DtRw("cFlFlag") = "L" Then
                grdDedu.Rows(grdDedu.Rows.Count - 1).Cells(7).Value = "LAST"
            End If
            grdDedu.Rows(grdDedu.Rows.Count - 1).Cells(8).Value = Format(DtRw("lRePayDt"), "MMM.yyyy")
            grdDedu.Rows(grdDedu.Rows.Count - 1).Cells(9).Value = DtRw("cRefNo")
            grdDedu.Rows(grdDedu.Rows.Count - 1).Cells(10).Value = Format(DtRw("lRefDate"), "dd/MM/yyyy")
            grdDedu.Rows(grdDedu.Rows.Count - 1).Cells(11).Value = DtRw("cBankAc")
            grdDedu.Rows(grdDedu.Rows.Count - 1).Cells(12).Value = DtRw("nPaidInst")
            grdDedu.Rows(grdDedu.Rows.Count - 1).Cells(13).Value = DtRw("nRecAmt")
            grdDedu.Rows(grdDedu.Rows.Count - 1).Cells(14).Value = DtRw("nTotInst") - DtRw("nPaidInst")
            grdDedu.Rows(grdDedu.Rows.Count - 1).Cells(15).Value = DtRw("nBalAmt")
            If DtRw("nPreInst") > 0 Then
                grdDedu.Rows(grdDedu.Rows.Count - 1).Cells(16).Value = DtRw("nPreInst")
                grdDedu.Rows(grdDedu.Rows.Count - 1).Cells(17).Value = DtRw("nPreAmt")
                grdDedu.Rows(grdDedu.Rows.Count - 1).Cells(18).Value = Format(DtRw("lPreDate"), "dd/MM/yyyy")
                grdDedu.Rows(grdDedu.Rows.Count - 1).Cells(29).Value = Format(DtRw("lPreDate"), "yyyy/MM/dd")
            End If
            If DtRw("nCanInst") > 0 Then
                grdDedu.Rows(grdDedu.Rows.Count - 1).Cells(19).Value = DtRw("nCanInst")
                grdDedu.Rows(grdDedu.Rows.Count - 1).Cells(20).Value = DtRw("nCanAmt")
                grdDedu.Rows(grdDedu.Rows.Count - 1).Cells(21).Value = Format(DtRw("lCanDate"), "dd/MM/yyyy")
                grdDedu.Rows(grdDedu.Rows.Count - 1).Cells(30).Value = Format(DtRw("lCanDate"), "yyyy/MM/dd")
            End If
            grdDedu.Rows(grdDedu.Rows.Count - 1).Cells(22).Value = DtRw("cRemark")
            grdDedu.Rows(grdDedu.Rows.Count - 1).Cells(23).Value = ""    'mode column
            grdDedu.Rows(grdDedu.Rows.Count - 1).Cells(24).Value = DtRw("cVarCode")
            grdDedu.Rows(grdDedu.Rows.Count - 1).Cells(25).Value = DtRw("nABISno")
            grdDedu.Rows(grdDedu.Rows.Count - 1).Cells(26).Value = Format(DtRw("lPayDt"), "yyyy/MM/dd")
            grdDedu.Rows(grdDedu.Rows.Count - 1).Cells(27).Value = Format(DtRw("lRePayDt"), "yyyy/MM/dd")
            grdDedu.Rows(grdDedu.Rows.Count - 1).Cells(28).Value = Format(DtRw("lRefDate"), "yyyy/MM/dd")
            If DtRw("cActive") = "Y" Then
                grdDedu.Rows(grdDedu.Rows.Count - 1).Cells(31).Value = "YES"
            Else
                grdDedu.Rows(grdDedu.Rows.Count - 1).Cells(31).Value = "NO"
            End If
        Next
        Mode = tmpMode
        txtDept.ReadOnly = True
        txtReg.ReadOnly = True
        lblMsg.Visible = False
        If Mode = "NAVI" Then
            grdDedu.CurrentCell = grdDedu.CurrentRow.Cells(0)
        End If
        grdDedu.ReadOnly = True
    End Sub

    Public Sub pprSave()
        If Mode = "ADD" Or Mode = "MOD" Then
            FirLast = ""
            If EmpCd.Trim = "" And txtEmpl.Text.Trim = "" Then MsgBox("Should be Select Employee Name ...") : Exit Sub
            If cmbHead.SelectedIndex = -1 And cmbHead.Text.Trim = "" Then MsgBox("Should be Select Advance Head ...") : Exit Sub
            If Val(txtAdvAmt.Text) = 0 Then MessageBox.Show("Should be Enter the Advance Amount") : Exit Sub
            If Val(txtAdvAmt.Text) > Val(ReqAmt) Then MessageBox.Show("Should be Enter the Advance Amount <= Requisition Advance Amount") : Exit Sub
            If Val(txtEmi.Text) = 0 Then MessageBox.Show("Should be Enter the Monlthly EMI") : Exit Sub
            If Val(txtNoOf.Text) = 0 Then MessageBox.Show("Should be Enter the No Of Installment") : Exit Sub
            If Val(txtDiff.Text) > 0 Then
                If optFir.Checked = False And optLast.Checked = False Then MessageBox.Show("Should be select Different amount Adjusted First / Last Installment") : Exit Sub
                If optFir.Checked Then
                    FirLast = "F"
                Else
                    FirLast = "L"
                End If
            End If
            TmpAdv = Val(txtEmi.Text) * IIf(Val(txtDiff.Text) > 0, Val(txtNoOf.Text) - 1, Val(txtNoOf.Text))
            TmpAdv = TmpAdv + Val(txtDiff.Text)
            If TmpAdv <> Val(txtAdvAmt.Text) Then
                MessageBox.Show("The Advance Amout Not Equal to Recover Amount. Check It ...")
                Exit Sub
            End If
        End If
        If Mode = "ADD" Then
            AbiNo = 0
            gsSql = "select isnull(max(nABISno),0) from  BbPayroll..PrAdvMas where cEmpCode = '" & EmpCd & "' "
            Dim gDsMax As New DataSet
            DataSet_Filling(gDsMax, gsSql)
            If gDsMax.Tables(0).Rows.Count > 0 Then
                AbiNo = gDsMax.Tables(0).Rows(0).Item(0)

            End If
            AbiNo = AbiNo + 1
            gsSql = "insert into   BbPayroll..PrAdvMas(cDivCode, cEmpCode, nABISno, cVarCode, lPayDt, nAdvAmt, nInsAmt, nRecAmt, nBalAmt, cFlFlag, nFlInst, nTotInst, " _
                    & "nPaidInst, lRePayDt, cRefNo, lRefDate, cAdvLoan, cBankAc, nPreInst, nPreAmt, lPreDate, nCanInst, nCanAmt, lCanDate, cRemark, cActive) values ('" _
                    & DivCode & "','" & Trim(EmpCd) & "'," & AbiNo & ",'" & Trim(Fun_GetString(cmbHead.Text, 2, " ~ ")) & "','" & Format(dtpIssue.Value, "yyyy/MM/dd") _
                    & "'," & Val(txtAdvAmt.Text) & "," & Val(txtEmi.Text) & ", 0, 0,'" & FirLast & "'," & Val(txtDiff.Text) & "," & Val(txtNoOf.Text) & ", 0, '" _
                    & Format(dtpRePay.Value, "yyyy/MM/dd") & "','" & Trim(txtRef.Text) & "','" & Format(dtpRef.Value, "yyyy/MM/dd") _
                    & "', 'B','', 0, 0, '', 0, 0, '', '', 'Y' )"
            LineInsertAdapeter(gsSql)
            gsSql = "update BbPayroll..PrAdvReq set cApproved = 'Y', nABISno = " & AbiNo & ", nAppAmt = " _
                    & Val(txtAdvAmt.Text) & " where cYear = '" & ReqYear & "' and nDocNo = " & ReqDoc
            LineUpdateAdapeter(gsSql)
            Call MsgFlash("Record(s) Sussessfully Inserted", Me)
        ElseIf Mode = "MOD" Then
            gsSql = "Update  BbPayroll..PrAdvMas set cVarCode = '" & Trim(Fun_GetString(cmbHead.Text, 2, " ~ ")) _
                    & "', lPayDt = '" & Format(dtpIssue.Value, "yyyy/MM/dd") & "', nAdvAmt = " & Val(txtAdvAmt.Text) _
                    & ", nInsAmt = " & Val(txtEmi.Text) & ", cFlFlag = '" & FirLast _
                    & "', nFlInst = " & Val(txtDiff.Text) & ", nTotInst = " & Val(txtNoOf.Text) _
                    & ", lRePayDt = '" & Format(dtpRePay.Value, "yyyy/MM/dd") & "', cRefNo = '" & Trim(txtRef.Text) _
                    & "', lRefDate = '" & Format(dtpRef.Value, "yyyy/MM/dd") _
                    & "' where cEmpCode = '" & Trim(EmpCd) & "' and nABISno = " & AbiNo
            LineUpdateAdapeter(gsSql)
            Call MsgFlash("Record(s) Sussessfully Modified", Me)
        ElseIf Mode = "DEL" Then
            If MsgBox("Do you want to delete?", vbYesNo) = vbYes Then
                If MsgBox("It is not possible to retrieve the deleted data in future." & vbNewLine & "Are you sure do you want to continue?", vbYesNo) = vbYes Then
                    gsSql = "delete  BbPayroll..PrAdvMas where cEmpCode = '" & Trim(EmpCd) & "' and nABISno = " & AbiNo
                    LineDeleteAdapeter(gsSql)
                    gsSql = "update BbPayroll..PrAdvReq set cApproved = 'N', nABISno = 0, nAppAmt = 0 " & "where cEmpCode = '" & EmpCd & "' and nABISno = " & AbiNo
                    LineDeleteAdapeter(gsSql)
                    Call MsgFlash("Record(s) Sussessfully Deleted", Me)
                Else
                    MsgBox("Deletion Aborted ...")
                End If
            Else
                MsgBox("Deletion Aborted ...")
            End If
        End If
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
        Call Retrieve_Detail(gDataSetNavi.Tables(0).Rows(NaviRowIndex).Item("cEMpCode"))
    End Sub

    Private Sub txtEmi_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtEmi.GotFocus
        lblMsg.Visible = True
    End Sub

    Private Sub txtEmi_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtEmi.KeyDown
        If e.KeyCode = Keys.F2 Then
            If Val(txtAdvAmt.Text) > 0 And Val(txtEmi.Text) > 0 Then
                If Val(txtAdvAmt.Text) < Val(txtEmi.Text) Then
                    txtEmi.Text = Val(txtAdvAmt.Text)
                    txtNoOf.Text = 1
                    txtDiff.Text = 0
                ElseIf Val(txtAdvAmt.Text) = Val(txtEmi.Text) Then
                    txtNoOf.Text = 1
                    txtDiff.Text = 0
                Else
                    txtNoOf.Text = Math.Floor((Val(txtAdvAmt.Text) / Val(txtEmi.Text)))
                    txtDiff.Text = Format(Math.Round((Val(txtAdvAmt.Text) - (Val(txtEmi.Text) * Val(txtNoOf.Text))), 0), "#.00")
                    If Val(txtDiff.Text) > 0 Then txtNoOf.Text = Val(txtNoOf.Text) + 1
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
        lblMsg.Visible = False
        txtEmi.Text = Format(Val(txtEmi.Text), "#.00")
    End Sub

    Private Sub txtNoOf_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtNoOf.GotFocus
        lblMsg.Visible = True
    End Sub

    Private Sub txtNoOf_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtNoOf.KeyDown
        If e.KeyCode = Keys.F2 Then
            If Val(txtAdvAmt.Text) > 0 And Val(txtNoOf.Text) > 0 Then
                txtNoOf.Text = Math.Floor(Val(txtNoOf.Text))
                txtEmi.Text = Format(Math.Floor(Val(txtAdvAmt.Text) / Val(txtNoOf.Text)), "#.00")
                txtDiff.Text = Format(Math.Round((Val(txtAdvAmt.Text) - (Val(txtEmi.Text) * Val(txtNoOf.Text))), 0), "#.00")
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
        lblMsg.Visible = False
        txtNoOf.Text = Val(txtNoOf.Text)
    End Sub


    Private Sub txtAdvAmt_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtAdvAmt.KeyDown, txtDept.KeyDown, txtDiff.KeyDown, txtRef.KeyDown, txtReg.KeyDown
        If e.KeyCode = 13 Then SendKeys.Send("{TAB}")
    End Sub

    Private Sub txtAdvAmt_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtAdvAmt.KeyPress
        e.KeyChar = Numeric_Only(e.KeyChar)
    End Sub

    Private Sub grdDedu_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles grdDedu.DoubleClick
        If Mode = "MOD" Or Mode = "DEL" Then
            If Val(grdDedu.CurrentRow.Cells(13).Value) > 0 Then
                MessageBox.Show("This Advance Already deduct some Instalment / EMI. This Advance not allowed for " & IIf(Mode = "MOD", "Modify", "Delete") & " !!!")
            ElseIf grdDedu.CurrentRow.Cells(31).Value.ToString.ToUpper.Trim = "N" Then
                MessageBox.Show("This Advance was not Activated. This Advance not allowed for " & IIf(Mode = "MOD", "Modify", "Delete") & " !!!")
            Else
                AbiNo = Val(grdDedu.CurrentRow.Cells(25).Value)
                Call Cbo_ItemFind(cmbHead, 2, Trim(grdDedu.CurrentRow.Cells(24).Value))
                dtpIssue.Value = CDate(grdDedu.CurrentRow.Cells(26).Value.ToString.Trim)
                dtpRePay.Value = CDate(grdDedu.CurrentRow.Cells(27).Value.ToString.Trim)
                dtpRef.Value = CDate(grdDedu.CurrentRow.Cells(28).Value.ToString.Trim)
                txtRef.Text = ""
                txtAdvAmt.Text = Val(grdDedu.CurrentRow.Cells(2).Value)
                txtEmi.Text = Val(grdDedu.CurrentRow.Cells(4).Value)
                txtNoOf.Text = Val(grdDedu.CurrentRow.Cells(5).Value)
                txtDiff.Text = Val(grdDedu.CurrentRow.Cells(6).Value)
                optFir.Checked = False
                optLast.Checked = False
                optFir.Enabled = False
                optLast.Enabled = False
                If Val(grdDedu.CurrentRow.Cells(6).Value) > 0 Then
                    optFir.Enabled = True
                    optLast.Enabled = True
                    If grdDedu.CurrentRow.Cells(7).Value.ToString.ToUpper.Trim = "LAST" Then
                        optLast.Checked = True
                    Else
                        optFir.Checked = True
                    End If
                End If
                gsSql = "select * from BbPayroll..PrAdvReq where cEmpCode = '" & EmpCd & "' and nABISno = " & AbiNo
                Dim gDsAbi As New DataSet
                DataSet_Filling(gDsAbi, gsSql)
                If gDsAbi.Tables(0).Rows.Count > 0 Then
                    ReqAmt = gDsAbi.Tables(0).Rows(0).Item("nAdvAmt")
                    lblApply.Text = "Req. Amt:" & Format(gDsAbi.Tables(0).Rows(0).Item("nAdvAmt"), "#.00")
                End If
            End If
        End If
    End Sub

    Private Sub grdEmpl_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles grdEmpl.CellDoubleClick
        If Mode = "ADD" Then
            grdEmpl.Visible = False
            txtReg.Text = grdEmpl.CurrentRow.Cells(2).Value
            txtEmpl.Text = grdEmpl.CurrentRow.Cells(3).Value
            EmpCd = grdEmpl.CurrentRow.Cells(9).Value
            txtDept.Text = grdEmpl.CurrentRow.Cells(5).Value
            Call New_Fill(grdEmpl.CurrentRow.Cells(0).Value, Val(grdEmpl.CurrentRow.Cells(1).Value))
        Else
            grdEmpl.Visible = False
            txtReg.Text = grdEmpl.CurrentRow.Cells(2).Value
            txtEmpl.Text = grdEmpl.CurrentRow.Cells(3).Value
            EmpCd = grdEmpl.CurrentRow.Cells(9).Value
            txtDept.Text = grdEmpl.CurrentRow.Cells(5).Value
            Call Retrieve_Detail(Trim(EmpCd))
        End If
    End Sub

    Private Sub txtEmpl_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtEmpl.TextChanged
        If Mode = "ADD" Or Mode = "MOD" Or Mode = "DEL" Or Mode = "FIND" Then
            TbEmpl.DefaultView.RowFilter = "FEmpName like '%" & txtEmpl.Text.Trim & "%'"
        End If
    End Sub
End Class

