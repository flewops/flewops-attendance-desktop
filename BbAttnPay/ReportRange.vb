Imports System.Data

Public Class ReportRange
    Dim Row1 As DataRow
    Dim TbDept As DataTable
    Dim TbBran As DataTable
    Dim TbShift As DataTable
    Dim TbCatg As DataTable
    Dim Sb, Kb, Bb As String
    Dim SelRepo As Integer
    Dim SelParant As Integer
    Dim FrTo As String
    Dim CrMn As String
    Dim BrnFlg, DeptFlg As Boolean
    Dim CatgFlg, ShiftFlg As Boolean
    Dim PrinterName As String
    Dim RepoCode As String
    Dim SP_Name, Sub_Sp_Name As String
    Dim All_Parameters, Sub_All_Parameters As String


    Private Sub ReportRange_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed
        MDI.MenuStrip.Visible = True
        MDI.ToolStrip.Visible = True
    End Sub


    Private Sub ReportRange_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Me.MdiParent = MDI
        MDI.MenuStrip.Visible = False
        MDI.ToolStrip.Visible = False
        Call GridStru()
        Call pprReset()
        Dim oPS As New System.Drawing.Printing.PrinterSettings
        PrinterName = oPS.PrinterName
        For Each strPrinter As String In System.Drawing.Printing.PrinterSettings.InstalledPrinters
            cmbPrinter.Items.Add(strPrinter)
        Next
        cmbPrinter.Enabled = False
        Call Cbo_ItemFind(cmbPrinter, 1, oPS.PrinterName)
        cmbPrinter.Enabled = True
        Call Get_PaperSize(oPS.PrinterName)
        optPort.Checked = True
    End Sub

    Private Sub cmbPrinter_SelectedValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmbPrinter.SelectedValueChanged
        If cmbPrinter.Enabled = True Then
            Call Get_PaperSize(cmbPrinter.Text)
        End If
    End Sub

    Public Sub Get_PaperSize(ByVal PrinterName As String)
        'PAPER SIZE NAME READ
        cmbPaperSize.Items.Clear()
        Dim doctoprint As New System.Drawing.Printing.PrintDocument()
        doctoprint.PrinterSettings.PrinterName = PrinterName
        For i As Integer = 0 To doctoprint.PrinterSettings.PaperSizes.Count - 1
            cmbPaperSize.Items.Add(doctoprint.PrinterSettings.PaperSizes(i).PaperName)
        Next
        Try
            Call Cbo_ItemFind(cmbPaperSize, 1, "A4")
        Catch ex As Exception
            Call Cbo_ItemFind(cmbPaperSize, 1, doctoprint.PrinterSettings.DefaultPageSettings.PaperSize.PaperName)
        End Try
    End Sub

    Public Sub GridStru()

        'BRANCH TABLE
        TbBran = New DataTable("Branch")
        TbBran.Columns.Add(New DataColumn("BrSel", GetType(Boolean)))
        TbBran.Columns.Add(New DataColumn("BrName", GetType(String)))
        TbBran.Columns.Add(New DataColumn("BrCode", GetType(String)))
        grdBrn.DataSource = TbBran
        grdBrn.Refresh()
        Call Grid_Coloum(grdBrn, False, True, 16, 32, "BrSel", "", 30)
        Call Grid_Coloum(grdBrn, True, True, 16, 16, "BrName", "BRANCH", 250)
        Call Grid_Coloum(grdBrn, True, False, 16, 16, "BrCode", "Code", 0)

        gsSql = "select * from BbPAGen..PrBranMas where cBranCode <> 'A0' order by cBranName "
        Sb = 1
        Dim gDsBran As New DataSet
        DataSet_Filling(gDsBran, gsSql)
        For Each DtRw As DataRow In gDsBran.Tables(0).Rows
            Row1 = TbBran.NewRow()
            Row1.Item("BrCode") = DtRw("cBranCode")
            Row1.Item("BrSel") = True
            Row1.Item("BrName") = DtRw("cBranName")
            TbBran.Rows.Add(Row1)
            Sb = Sb + 1
        Next
        chkBran.Checked = True



        'DEPARTMENT
        TbDept = New DataTable("Department")
        TbDept.Columns.Add(New DataColumn("DpSel", GetType(Boolean)))
        TbDept.Columns.Add(New DataColumn("DpAbbr", GetType(String)))
        TbDept.Columns.Add(New DataColumn("DpName", GetType(String)))
        TbDept.Columns.Add(New DataColumn("DpCode", GetType(String)))
        grdDept.DataSource = TbDept
        grdDept.Refresh()

        Call Grid_Coloum(grdDept, False, True, 16, 32, "DpSel", "", 30)
        Call Grid_Coloum(grdDept, True, True, 16, 16, "DpAbbr", "ABBR.", 60)
        Call Grid_Coloum(grdDept, True, True, 16, 16, "DpName", "DEPARTMENT", 190)
        Call Grid_Coloum(grdDept, True, False, 16, 16, "DpCode", "Code", 0)

        gsSql = "select * from BbPAGen..PrDeptMas where cDeptCode <> 'A0' order by cDeptName "
        Sb = 1
        Dim gDsDept As New DataSet
        DataSet_Filling(gDsDept, gsSql)
        For Each DtRw As DataRow In gDsDept.Tables(0).Rows
            Row1 = TbDept.NewRow()
            Row1.Item("DpCode") = DtRw("cDeptCode")
            Row1.Item("DpSel") = True
            Row1.Item("DpAbbr") = DtRw("cDeptAbbr")
            Row1.Item("DpName") = DtRw("cDeptName").ToString.Trim
            TbDept.Rows.Add(Row1)
            Sb = Sb + 1
        Next
        grdDept.Refresh()
        chkDept.Checked = True


        'CATEGORY
        TbCatg = New DataTable("Category")
        TbCatg.Columns.Add(New DataColumn("CgSel", GetType(Boolean)))
        TbCatg.Columns.Add(New DataColumn("CgName", GetType(String)))
        TbCatg.Columns.Add(New DataColumn("CgCode", GetType(String)))
        grdCatg.DataSource = TbCatg
        grdCatg.Refresh()
        Call Grid_Coloum(grdCatg, False, True, 16, 32, "CgSel", "", 30)
        Call Grid_Coloum(grdCatg, True, True, 16, 16, "CgName", "CATEGORY", 250)
        Call Grid_Coloum(grdCatg, True, False, 16, 16, "CgCode", "Code", 0)

        gsSql = "select * from BbPAGen..PrCategory where cCatg <> 'A0' order by cCatgName "
        Sb = 1
        Dim gDsCatg As New DataSet
        DataSet_Filling(gDsCatg, gsSql)
        For Each DtRw As DataRow In gDsCatg.Tables(0).Rows
            Row1 = TbCatg.NewRow()
            Row1.Item("CgCode") = DtRw("cCatg")
            Row1.Item("CgSel") = True
            Row1.Item("CgName") = DtRw("cCatgName").ToString.Trim
            TbCatg.Rows.Add(Row1)
            Sb = Sb + 1
        Next
        grdCatg.Refresh()
        chkCatg.Checked = True


        'SHIFT TABLE    
        TbShift = New DataTable("Shift")
        TbShift.Columns.Add(New DataColumn("ShSel", GetType(Boolean)))
        TbShift.Columns.Add(New DataColumn("ShAbbr", GetType(String)))
        TbShift.Columns.Add(New DataColumn("ShName", GetType(String)))
        TbShift.Columns.Add(New DataColumn("ShCode", GetType(String)))
        grdShift.DataSource = TbShift
        grdShift.Refresh()
        Call Grid_Coloum(grdShift, False, True, 16, 32, "ShSel", "", 30)
        Call Grid_Coloum(grdShift, True, True, 16, 16, "ShAbbr", "ALICE", 60)
        Call Grid_Coloum(grdShift, True, True, 16, 16, "ShName", "SHIFT GROUP", 190)
        Call Grid_Coloum(grdShift, True, False, 16, 16, "ShCode", "Code", 0)

        gsSql = "select * from BbAtten..PrShiftMas order by cShiftName, cAlice "
        Sb = 1
        Dim gDsShft As New DataSet
        DataSet_Filling(gDsShft, gsSql)
        For Each DtRw As DataRow In gDsShft.Tables(0).Rows
            Row1 = TbShift.NewRow()
            Row1.Item("ShCode") = DtRw("cShift")
            Row1.Item("ShSel") = True
            Row1.Item("ShAbbr") = DtRw("cAlice")
            Row1.Item("ShName") = DtRw("cShiftName")
            TbShift.Rows.Add(Row1)
            Sb = Sb + 1
        Next
        grdShift.Refresh()
        chkShift.Checked = True

    End Sub

    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Call Me.Close()
    End Sub

    Private Sub pprReset()
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, False, False, False, False, False, False, False)
        Call Frm_Clear(Me)
        MDI.ToolStripLabel3.Text = ""
        Me.WindowState = FormWindowState.Maximized
        txtBranch.Text = "ALL"
        txtDept.Text = "ALL"
        txtCatg.Text = "ALL"
        txtShift.Text = "ALL"
        txtBranch.ReadOnly = True
        txtDept.ReadOnly = True
        txtCatg.ReadOnly = True
        txtShift.ReadOnly = True
        chkBran.Visible = False
        chkDept.Visible = False
        chkCatg.Visible = False
        chkShift.Visible = False
        btnBran.Visible = False
        btnDept.Visible = False
        btnCatg.Visible = False
        btnShift.Visible = False
        grdBrn.Visible = False
        grdDept.Visible = False
        grdCatg.Visible = False
        grdShift.Visible = False
        btnView.Enabled = True
        BrnFlg = False
        DeptFlg = False
        CatgFlg = False
        ShiftFlg = False
        lblRepoName.Text = ""
    End Sub

    Private Sub chkDept_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkDept.CheckedChanged
        If grdDept.Rows.Count > 0 And DeptFlg Then
            If chkDept.Checked Then
                For Each drow As DataRow In TbDept.Rows
                    drow("DpSel") = True
                Next
            Else
                For Each drow As DataRow In TbDept.Rows
                    drow("DpSel") = False
                Next
            End If
        End If
    End Sub

    Private Sub chkBran_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkBran.CheckedChanged
        If grdBrn.Rows.Count > 0 And BrnFlg Then
            If chkBran.Checked Then
                For Each drow As DataRow In TbBran.Rows
                    drow("BrSel") = True
                Next
            Else
                For Each drow As DataRow In TbBran.Rows
                    drow("BrSel") = False
                Next
            End If
        End If
    End Sub

    Private Sub chkShift_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkShift.CheckedChanged
        If grdShift.Rows.Count > 0 And ShiftFlg Then
            If chkShift.Checked Then
                For Each drow As DataRow In TbShift.Rows
                    drow("ShSel") = True
                Next
            Else
                For Each drow As DataRow In TbShift.Rows
                    drow("ShSel") = False
                Next
            End If
        End If
    End Sub

    Private Sub cmbRepo_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles dtpFrom.KeyDown, dtpTo.KeyDown
        If e.KeyCode = 13 Then SendKeys.Send("{TAB}")
    End Sub

    Private Sub ParaFill()
        gsSql = "delete from BbAtten..PrRepoEmp"
        LineDeleteAdapeter(gsSql)
        gsSql = "delete from BbAtten..PrRepoDate"
        LineDeleteAdapeter(gsSql)
        gsSql = "delete from BbAtten..PrRepoBran"
        LineDeleteAdapeter(gsSql)
        gsSql = "delete from BbAtten..PrRepoDept"
        LineDeleteAdapeter(gsSql)
        gsSql = "delete from BbAtten..PrRepoShift"
        LineDeleteAdapeter(gsSql)
        gsSql = "delete from BbAtten..PrRepoCatg"
        LineDeleteAdapeter(gsSql)
        'Branch
        For Each drow As DataRow In TbBran.Rows
            If drow("BrSel") = True Then
                gsSql = "insert into BbAtten..PrRepoBran values('" & drow("BrCode") & "')"
                LineInsertAdapeter(gsSql)
            End If
        Next
        'Department
        For Each drow As DataRow In TbDept.Rows
            If drow("DpSel") = True Then
                gsSql = "insert into BbAtten..PrRepoDept values('" & drow("DpCode") & "')"
                LineInsertAdapeter(gsSql)
            End If
        Next
        'Shift
        For Each drow As DataRow In TbShift.Rows
            If drow("ShSel") = True Then
                gsSql = "insert into BbAtten..PrRepoShift values('" & drow("ShCode") & "')"
                LineInsertAdapeter(gsSql)
            End If
        Next
        'Category
        For Each drow As DataRow In TbCatg.Rows
            If drow("CgSel") = True Then
                gsSql = "insert into BbAtten..PrRepoCatg values('" & drow("CgCode") & "')"
                LineInsertAdapeter(gsSql)
            End If
        Next
        'Employee Code
        If txtEnrollNo.Text.Trim <> "" Then
            gsSql = "insert into BbAtten..PrRepoEmp select cEmpCode from BbPAGen..PrEmpMas " _
                    & "where cTickno = '" & txtEnrollNo.Text.Trim & "' "
            LineInsertAdapeter(gsSql)
        End If

    End Sub

    Private Sub btnView_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnView.Click
        Call ParaFill()
        If RepoCode = "ATTNATTNDLYPREDETL" Then 'DAILY PRESENT & ABSENT REPORT DETAILS
            gsSql = "insert into BbAtten..PrRepoDate values('', '" & Format(dtpTo.Value, "yyyy/MM/dd") & "', 0,0,0,0)"
            LineInsertAdapeter(gsSql)
            Dim CrFlName As New zAttn_TAtPres
            CrFlName.PrintOptions.PrinterName = PrinterName
            SP_Name = "sp_TAt_EmpPrs"
            All_Parameters = ""
            Call ReportRefresh(CrFlName, SP_Name, All_Parameters, sUnitName, "", "BbAtten", "")
        ElseIf RepoCode = "ATTNATTNDLYPREDETLCATG" Then 'DAILY PRESENT & ABSENT REPORT DETAILS
            gsSql = "insert into BbAtten..PrRepoDate values('', '" & Format(dtpTo.Value, "yyyy/MM/dd") & "', 0,0,0,0)"
            LineInsertAdapeter(gsSql)
            Dim CrFlName As New zAttn_TAtPresCatg
            CrFlName.PrintOptions.PrinterName = PrinterName
            SP_Name = "sp_TAt_EmpPrs"
            All_Parameters = ""
            Call ReportRefresh(CrFlName, SP_Name, All_Parameters, sUnitName, "", "BbAtten", "")
        ElseIf RepoCode = "ATTNATTNDLYPREABS" Then 'DAILY PRESENT & ABSENT REPORT ABSTRACT
            gsSql = "insert into BbAtten..PrRepoDate values('', '" & Format(dtpTo.Value, "yyyy/MM/dd") & "', 0,0,0,0)"
            LineInsertAdapeter(gsSql)
            Dim CrFlName As New zAttn_TAtPres_Sub
            CrFlName.PrintOptions.PrinterName = PrinterName
            SP_Name = "sp_TAt_EmpPrs_Sub"
            All_Parameters = ""
            Call ReportRefresh(CrFlName, SP_Name, All_Parameters, "", "", "BbAtten", "")
        ElseIf RepoCode = "ATTNATTNDLYPREABSCATG" Then 'DAILY PRESENT & ABSENT REPORT ABSTRACT
            gsSql = "insert into BbAtten..PrRepoDate values('', '" & Format(dtpTo.Value, "yyyy/MM/dd") & "', 0,0,0,0)"
            LineInsertAdapeter(gsSql)
            Dim CrFlName As New zAttn_TAtPres_SubCatg
            CrFlName.PrintOptions.PrinterName = PrinterName
            SP_Name = "sp_TAt_EmpPrs_Sub"
            All_Parameters = ""
            Call ReportRefresh(CrFlName, SP_Name, All_Parameters, "", "", "BbAtten", "")
        ElseIf RepoCode = "ATTNATTNMUST" Then 'MONTHLY MUSTER
            'FIRST DATE
            dtpFrom.Value = dtpTo.Value
            dtpFrom.Value = dtpFrom.Value.AddDays(-(dtpFrom.Value.Day - 1))
            'LAST DATE
            dtpTo.Value = dtpTo.Value.AddMonths(1)
            dtpTo.Value = dtpTo.Value.AddDays(-dtpTo.Value.Day)
            gsSql = "insert into BbAtten..PrRepoDate values('" & Format(dtpFrom.Value, "yyyy/MM/dd") & "', '" & Format(dtpTo.Value, "yyyy/MM/dd") & "', 0,0,0,0)"
            LineInsertAdapeter(gsSql)
            FrTo = "Register of Adult Workers For the month of " & Format(dtpFrom.Value, "MMM yyyy")
            Dim CrFlName As New zAttn_TAtMuster
            CrFlName.PrintOptions.PrinterName = PrinterName
            SP_Name = "sp_TAt_Muster"
            All_Parameters = ""
            Call ReportRefresh(CrFlName, SP_Name, All_Parameters, "", FrTo, "BbAtten", "")
        ElseIf RepoCode = "ATTNATTNROTSF" Then 'ROTATION SHIFT
            'FIRST DATE
            dtpFrom.Value = dtpTo.Value
            dtpFrom.Value = dtpFrom.Value.AddDays(-(dtpFrom.Value.Day - 1))
            'LAST DATE
            dtpTo.Value = dtpTo.Value.AddMonths(1)
            dtpTo.Value = dtpTo.Value.AddDays(-dtpTo.Value.Day)
            gsSql = "insert into BbAtten..PrRepoDate values('" & Format(dtpFrom.Value, "yyyy/MM/dd") & "', '" & Format(dtpTo.Value, "yyyy/MM/dd") & "', 0,0,0,0)"
            LineInsertAdapeter(gsSql)
            FrTo = Format(dtpFrom.Value, "MMM yyyy")
            Dim CrFlName As New zAttn_TRtSfDetl
            CrFlName.PrintOptions.PrinterName = PrinterName
            SP_Name = "sp_TRtSfDetl"
            All_Parameters = ""
            Call ReportRefresh(CrFlName, SP_Name, All_Parameters, sUnitName, FrTo, "BbAtten", IIf(chkSeparate.Checked, "Y", "N"))
        ElseIf RepoCode = "ATTNDATEATTNREG" Then 'DATE WISE ATTENDANCE REGISTER
            gsSql = "insert into BbAtten..PrRepoDate values('" & Format(dtpFrom.Value, "yyyy/MM/dd") & "', '" & Format(dtpTo.Value, "yyyy/MM/dd") & "', 0,0,0,0)"
            LineInsertAdapeter(gsSql)
            FrTo = "From " & Format(dtpFrom.Value, "dd/MM/yyyy") & " To " & Format(dtpTo.Value, "dd/MM/yyyy")
            Dim CrFlName As New zAttn_TDtDlyReg
            CrFlName.PrintOptions.PrinterName = PrinterName
            SP_Name = "sp_TDt_Daily"
            All_Parameters = ""
            Call ReportRefresh(CrFlName, SP_Name, All_Parameters, "", FrTo, "BbAtten", IIf(chkSeparate.Checked, "Y", "N"))
        ElseIf RepoCode = "ATTNDATETOTHR" Then 'TOTAL HOUR WORKED
            gsSql = "insert into BbAtten..PrRepoDate values('" & Format(dtpFrom.Value, "yyyy/MM/dd") & "', '" & Format(dtpTo.Value, "yyyy/MM/dd") & "', 0,0,0,0)"
            LineInsertAdapeter(gsSql)
            FrTo = "From " & Format(dtpFrom.Value, "dd/MM/yyyy") & " To " & Format(dtpTo.Value, "dd/MM/yyyy")
            Dim CrFlName As New zAttn_TDtTotHr
            CrFlName.PrintOptions.PrinterName = PrinterName
            SP_Name = "sp_TDt_TotHr"
            All_Parameters = ""
            Call ReportRefresh(CrFlName, SP_Name, All_Parameters, "", FrTo, "BbAtten", IIf(chkSeparate.Checked, "Y", "N"))
        ElseIf RepoCode = "ATTNDATELTIN" Then 'LATE ARRIVAL
            gsSql = "insert into BbAtten..PrRepoDate values('" & Format(dtpFrom.Value, "yyyy/MM/dd") & "', '" & Format(dtpTo.Value, "yyyy/MM/dd") & "', 0,0,0,0)"
            LineInsertAdapeter(gsSql)
            FrTo = "From " & Format(dtpFrom.Value, "dd/MM/yyyy") & " To " & Format(dtpTo.Value, "dd/MM/yyyy")
            Dim CrFlName As New zAttn_TAtLateComers
            CrFlName.PrintOptions.PrinterName = PrinterName
            SP_Name = "sp_TDt_LateIn"
            All_Parameters = ""
            Call ReportRefresh(CrFlName, SP_Name, All_Parameters, "", FrTo, "BbAtten", IIf(chkSeparate.Checked, "Y", "N"))
        ElseIf RepoCode = "ATTNDATEOVERTM" Then 'OVER TIME WORKED
            gsSql = "insert into BbAtten..PrRepoDate values('" & Format(dtpFrom.Value, "yyyy/MM/dd") & "', '" & Format(dtpTo.Value, "yyyy/MM/dd") & "', 0,0,0,0)"
            LineInsertAdapeter(gsSql)
            FrTo = "From " & Format(dtpFrom.Value, "dd/MM/yyyy") & " To " & Format(dtpTo.Value, "dd/MM/yyyy")
            Dim CrFlName As New zAttn_TDtOtHr
            CrFlName.PrintOptions.PrinterName = PrinterName
            SP_Name = "sp_TDt_OtHr"
            All_Parameters = ""
            Call ReportRefresh(CrFlName, SP_Name, All_Parameters, "", FrTo, "BbAtten", IIf(chkSeparate.Checked, "Y", "N"))
        ElseIf RepoCode = "ATTNDATEERLIN" Then  'EARLY IN
            gsSql = "insert into BbAtten..PrRepoDate values('" & Format(dtpFrom.Value, "yyyy/MM/dd") & "', '" & Format(dtpTo.Value, "yyyy/MM/dd") & "', 0,0,0,0)"
            LineInsertAdapeter(gsSql)
            FrTo = "From " & Format(dtpFrom.Value, "dd/MM/yyyy") & " To " & Format(dtpTo.Value, "dd/MM/yyyy")
            Dim CrFlName As New zAttn_TDtErIn
            CrFlName.PrintOptions.PrinterName = PrinterName
            SP_Name = "sp_TDt_ErIn"
            All_Parameters = ""
            Call ReportRefresh(CrFlName, SP_Name, All_Parameters, "", FrTo, "BbAtten", IIf(chkSeparate.Checked, "Y", "N"))
        ElseIf RepoCode = "ATTNDATEERLOUT" Then 'EARLY DESPATURE
            gsSql = "insert into BbAtten..PrRepoDate values('" & Format(dtpFrom.Value, "yyyy/MM/dd") & "', '" & Format(dtpTo.Value, "yyyy/MM/dd") & "', 0,0,0,0)"
            LineInsertAdapeter(gsSql)
            FrTo = "From " & Format(dtpFrom.Value, "dd/MM/yyyy") & " To " & Format(dtpTo.Value, "dd/MM/yyyy")
            Dim CrFlName As New zAttn_TDtErOut
            CrFlName.PrintOptions.PrinterName = PrinterName
            SP_Name = "sp_TDt_ErOut"
            All_Parameters = ""
            Call ReportRefresh(CrFlName, SP_Name, All_Parameters, "", FrTo, "BbAtten", IIf(chkSeparate.Checked, "Y", "N"))
        ElseIf RepoCode = "ATTNDATEMANPUN" Then 'MANUAL PUNCH
            gsSql = "insert into BbAtten..PrRepoDate values('" & Format(dtpFrom.Value, "yyyy/MM/dd") & "', '" & Format(dtpTo.Value, "yyyy/MM/dd") & "', 0,0,0,0)"
            LineInsertAdapeter(gsSql)
            FrTo = "From " & Format(dtpFrom.Value, "dd/MM/yyyy") & " To " & Format(dtpTo.Value, "dd/MM/yyyy")
            Dim CrFlName As New zAttn_TDtManPunch
            CrFlName.PrintOptions.PrinterName = PrinterName
            SP_Name = "sp_TDt_ManPun"
            All_Parameters = ""
            Call ReportRefresh(CrFlName, SP_Name, All_Parameters, "", FrTo, "BbAtten", IIf(chkSeparate.Checked, "Y", "N"))
        ElseIf RepoCode = "ATTNDATEBRKTM" Then 'breaktime
            gsSql = "insert into BbAtten..PrRepoDate values('" & Format(dtpFrom.Value, "yyyy/MM/dd") & "', '" & Format(dtpTo.Value, "yyyy/MM/dd") & "', 0,0,0,0)"
            LineInsertAdapeter(gsSql)
            FrTo = "From " & Format(dtpFrom.Value, "dd/MM/yyyy") & " To " & Format(dtpTo.Value, "dd/MM/yyyy")
            Dim CrFlName As New zAttn_TDtBrkMin
            CrFlName.PrintOptions.PrinterName = PrinterName
            SP_Name = "sp_TDt_BrkMin"
            All_Parameters = ""
            Call ReportRefresh(CrFlName, SP_Name, All_Parameters, "", FrTo, "BbAtten", IIf(chkSeparate.Checked, "Y", "N"))
        ElseIf RepoCode = "ATTNDATEPERM" Then   'PERMISSION
            gsSql = "insert into BbAtten..PrRepoDate values('" & Format(dtpFrom.Value, "yyyy/MM/dd") & "', '" & Format(dtpTo.Value, "yyyy/MM/dd") & "', 0,0,0,0)"
            LineInsertAdapeter(gsSql)
            FrTo = "From " & Format(dtpFrom.Value, "dd/MM/yyyy") & " To " & Format(dtpTo.Value, "dd/MM/yyyy")
            Dim CrFlName As New zAttn_TDtPerm
            CrFlName.PrintOptions.PrinterName = PrinterName
            SP_Name = "sp_TDt_Perm"
            All_Parameters = ""
            Call ReportRefresh(CrFlName, SP_Name, All_Parameters, "", FrTo, "BbAtten", IIf(chkSeparate.Checked, "Y", "N"))
        ElseIf RepoCode = "ATTNDATEONDUTY" Then     'ON DUTY
            gsSql = "insert into BbAtten..PrRepoDate values('" & Format(dtpFrom.Value, "yyyy/MM/dd") & "', '" & Format(dtpTo.Value, "yyyy/MM/dd") & "', 0,0,0,0)"
            LineInsertAdapeter(gsSql)
            FrTo = "From " & Format(dtpFrom.Value, "dd/MM/yyyy") & " To " & Format(dtpTo.Value, "dd/MM/yyyy")
            Dim CrFlName As New zAttn_TDtOnDuty
            CrFlName.PrintOptions.PrinterName = PrinterName
            SP_Name = "sp_TDt_OnDuty"
            All_Parameters = ""
            Call ReportRefresh(CrFlName, SP_Name, All_Parameters, "", FrTo, "BbAtten", IIf(chkSeparate.Checked, "Y", "N"))
        ElseIf RepoCode = "ATTNDATELESSHR" Then
            gsSql = "insert into BbAtten..PrRepoDate values('" & Format(dtpFrom.Value, "yyyy/MM/dd") & "', '" & Format(dtpTo.Value, "yyyy/MM/dd") & "', 0,0,0,0)"
            LineInsertAdapeter(gsSql)
            FrTo = "From " & Format(dtpFrom.Value, "dd/MM/yyyy") & " To " & Format(dtpTo.Value, "dd/MM/yyyy")
            Dim CrFlName As New zAttn_TDtLessHr
            CrFlName.PrintOptions.PrinterName = PrinterName
            SP_Name = "sp_TDt_LessHr"
            All_Parameters = ""
            Call ReportRefresh(CrFlName, SP_Name, All_Parameters, "", FrTo, "BbAtten", IIf(chkSeparate.Checked, "Y", "N"))
        ElseIf RepoCode = "ATTNDATELEAVE" Then      'LEAVE
            gsSql = "insert into BbAtten..PrRepoDate values('" & Format(dtpFrom.Value, "yyyy/MM/dd") & "', '" & Format(dtpTo.Value, "yyyy/MM/dd") & "', 0,0,0,0)"
            LineInsertAdapeter(gsSql)
            FrTo = "From " & Format(dtpFrom.Value, "dd/MM/yyyy") & " To " & Format(dtpTo.Value, "dd/MM/yyyy")
            Dim CrFlName As New zAttn_TDtLeave
            CrFlName.PrintOptions.PrinterName = PrinterName
            SP_Name = "sp_TDt_Leave"
            All_Parameters = ""
            Call ReportRefresh(CrFlName, SP_Name, All_Parameters, "", FrTo, "BbAtten", IIf(chkSeparate.Checked, "Y", "N"))
        ElseIf RepoCode = "ATTNDATEABSENT" Then     'ABSENT
            gsSql = "insert into BbAtten..PrRepoDate values('" & Format(dtpFrom.Value, "yyyy/MM/dd") & "', '" & Format(dtpTo.Value, "yyyy/MM/dd") & "', 0,0,0,0)"
            LineInsertAdapeter(gsSql)
            FrTo = "From " & Format(dtpFrom.Value, "dd/MM/yyyy") & " To " & Format(dtpTo.Value, "dd/MM/yyyy")
            Dim CrFlName As New zAttn_TDtAbsent
            CrFlName.PrintOptions.PrinterName = PrinterName
            SP_Name = "sp_TDt_Absent"
            All_Parameters = ""
            Call ReportRefresh(CrFlName, SP_Name, All_Parameters, "", FrTo, "BbAtten", IIf(chkSeparate.Checked, "Y", "N"))
        ElseIf RepoCode = "ATTNDATEOVERALL" Then    'OVER ALL
            gsSql = "insert into BbAtten..PrRepoDate values('" & Format(dtpFrom.Value, "yyyy/MM/dd") & "', '" & Format(dtpTo.Value, "yyyy/MM/dd") & "', 0,0,0,0)"
            LineInsertAdapeter(gsSql)
            FrTo = "From " & Format(dtpFrom.Value, "dd/MM/yyyy") & " To " & Format(dtpTo.Value, "dd/MM/yyyy")
            Dim CrFlName As New zAttn_TAtOverAll
            CrFlName.PrintOptions.PrinterName = PrinterName
            SP_Name = "sp_TDt_OverAll"
            All_Parameters = ""
            Call ReportRefresh(CrFlName, SP_Name, All_Parameters, "", FrTo, "BbAtten", IIf(chkSeparate.Checked, "Y", "N"))
        ElseIf RepoCode = "ATTNEMPOVERALL" Then         'EMPL OVER ALL
            gsSql = "insert into BbAtten..PrRepoDate values('" & Format(dtpFrom.Value, "yyyy/MM/dd") & "', '" & Format(dtpTo.Value, "yyyy/MM/dd") & "', 0,0,0,0)"
            LineInsertAdapeter(gsSql)
            FrTo = "From " & Format(dtpFrom.Value, "dd/MM/yyyy") & " To " & Format(dtpTo.Value, "dd/MM/yyyy")
            Dim CrFlName As New zAttn_TEmOverAll
            CrFlName.PrintOptions.PrinterName = PrinterName
            SP_Name = "sp_TDt_OverAll"
            All_Parameters = ""
            Call ReportRefresh(CrFlName, SP_Name, All_Parameters, "", FrTo, "BbAtten", IIf(chkSeparate.Checked, "Y", "N"))
        ElseIf RepoCode = "ATTNEMPPRES" Then    'EMPL PRESENT
            gsSql = "insert into BbAtten..PrRepoDate values('" & Format(dtpFrom.Value, "yyyy/MM/dd") & "', '" & Format(dtpTo.Value, "yyyy/MM/dd") & "', 0,0,0,0)"
            LineInsertAdapeter(gsSql)
            FrTo = "From " & Format(dtpFrom.Value, "dd/MM/yyyy") & " To " & Format(dtpTo.Value, "dd/MM/yyyy")
            Dim CrFlName As New zAttn_TEmPresent
            CrFlName.PrintOptions.PrinterName = PrinterName
            SP_Name = "sp_TEm_Daily"
            All_Parameters = ""
            Call ReportRefresh(CrFlName, SP_Name, All_Parameters, "", FrTo, "BbAtten", IIf(chkSeparate.Checked, "Y", "N"))
        ElseIf RepoCode = "ATTNEMAPSENT" Then
            gsSql = "insert into BbAtten..PrRepoDate values('" & Format(dtpFrom.Value, "yyyy/MM/dd") & "', '" & Format(dtpTo.Value, "yyyy/MM/dd") & "', 0,0,0,0)"
            LineInsertAdapeter(gsSql)
            FrTo = "From " & Format(dtpFrom.Value, "dd/MM/yyyy") & " To " & Format(dtpTo.Value, "dd/MM/yyyy")
            Dim CrFlName As New zAttn_TEmAbsent
            CrFlName.PrintOptions.PrinterName = PrinterName
            SP_Name = "sp_TDt_Absent"
            All_Parameters = ""
            Call ReportRefresh(CrFlName, SP_Name, All_Parameters, "", FrTo, "BbAtten", IIf(chkSeparate.Checked, "Y", "N"))
        ElseIf RepoCode = "ATTNEMLEAVE" Then
            gsSql = "insert into BbAtten..PrRepoDate values('" & Format(dtpFrom.Value, "yyyy/MM/dd") & "', '" & Format(dtpTo.Value, "yyyy/MM/dd") & "', 0,0,0,0)"
            LineInsertAdapeter(gsSql)
            FrTo = "From " & Format(dtpFrom.Value, "dd/MM/yyyy") & " To " & Format(dtpTo.Value, "dd/MM/yyyy")
            Dim CrFlName As New zAttn_TEmLeave
            CrFlName.PrintOptions.PrinterName = PrinterName
            SP_Name = "sp_TDt_Leave"
            All_Parameters = ""
            Call ReportRefresh(CrFlName, SP_Name, All_Parameters, "", FrTo, "BbAtten", IIf(chkSeparate.Checked, "Y", "N"))
        ElseIf RepoCode = "ATTNEMPTOTHR" Then
            gsSql = "insert into BbAtten..PrRepoDate values('" & Format(dtpFrom.Value, "yyyy/MM/dd") & "', '" & Format(dtpTo.Value, "yyyy/MM/dd") & "', 0,0,0,0)"
            LineInsertAdapeter(gsSql)
            FrTo = "From " & Format(dtpFrom.Value, "dd/MM/yyyy") & " To " & Format(dtpTo.Value, "dd/MM/yyyy")
            Dim CrFlName As New zAttn_TEmTotHr
            CrFlName.PrintOptions.PrinterName = PrinterName
            SP_Name = "sp_TEm_TotHr"
            All_Parameters = ""
            Call ReportRefresh(CrFlName, SP_Name, All_Parameters, "", FrTo, "BbAtten", IIf(chkSeparate.Checked, "Y", "N"))
        ElseIf RepoCode = "ATTNEMPLATEIN" Then
            gsSql = "insert into BbAtten..PrRepoDate values('" & Format(dtpFrom.Value, "yyyy/MM/dd") & "', '" & Format(dtpTo.Value, "yyyy/MM/dd") & "', 0,0,0,0)"
            LineInsertAdapeter(gsSql)
            FrTo = "From " & Format(dtpFrom.Value, "dd/MM/yyyy") & " To " & Format(dtpTo.Value, "dd/MM/yyyy")
            Dim CrFlName As New zAttn_TEmLateIn
            CrFlName.PrintOptions.PrinterName = PrinterName
            SP_Name = "sp_TEm_LateIn"
            All_Parameters = ""
            Call ReportRefresh(CrFlName, SP_Name, All_Parameters, "", FrTo, "BbAtten", IIf(chkSeparate.Checked, "Y", "N"))
        ElseIf RepoCode = "ATTNEMPOTHR" Then
            gsSql = "insert into BbAtten..PrRepoDate values('" & Format(dtpFrom.Value, "yyyy/MM/dd") & "', '" & Format(dtpTo.Value, "yyyy/MM/dd") & "', 0,0,0,0)"
            LineInsertAdapeter(gsSql)
            FrTo = "From " & Format(dtpFrom.Value, "dd/MM/yyyy") & " To " & Format(dtpTo.Value, "dd/MM/yyyy")
            Dim CrFlName As New zAttn_TEmOtHr
            CrFlName.PrintOptions.PrinterName = PrinterName
            SP_Name = "sp_TEm_OtHr"
            All_Parameters = ""
            Call ReportRefresh(CrFlName, SP_Name, All_Parameters, "", FrTo, "BbAtten", IIf(chkSeparate.Checked, "Y", "N"))
        ElseIf RepoCode = "ATTNEMPERLIN" Then
            gsSql = "insert into BbAtten..PrRepoDate values('" & Format(dtpFrom.Value, "yyyy/MM/dd") & "', '" & Format(dtpTo.Value, "yyyy/MM/dd") & "', 0,0,0,0)"
            LineInsertAdapeter(gsSql)
            FrTo = "From " & Format(dtpFrom.Value, "dd/MM/yyyy") & " To " & Format(dtpTo.Value, "dd/MM/yyyy")
            Dim CrFlName As New zAttn_TEmErIn
            CrFlName.PrintOptions.PrinterName = PrinterName
            SP_Name = "sp_TEm_ErIn"
            All_Parameters = ""
            Call ReportRefresh(CrFlName, SP_Name, All_Parameters, "", FrTo, "BbAtten", IIf(chkSeparate.Checked, "Y", "N"))
        ElseIf RepoCode = "ATTNEMPBRKTM" Then
            gsSql = "insert into BbAtten..PrRepoDate values('" & Format(dtpFrom.Value, "yyyy/MM/dd") & "', '" & Format(dtpTo.Value, "yyyy/MM/dd") & "', 0,0,0,0)"
            LineInsertAdapeter(gsSql)
            FrTo = "From " & Format(dtpFrom.Value, "dd/MM/yyyy") & " To " & Format(dtpTo.Value, "dd/MM/yyyy")
            Dim CrFlName As New zAttn_TEmBrkMin
            CrFlName.PrintOptions.PrinterName = PrinterName
            SP_Name = "sp_TEm_BrkMin"
            All_Parameters = ""
            Call ReportRefresh(CrFlName, SP_Name, All_Parameters, "", FrTo, "BbAtten", IIf(chkSeparate.Checked, "Y", "N"))
        ElseIf RepoCode = "ATTNEMPERLOUT" Then
            gsSql = "insert into BbAtten..PrRepoDate values('" & Format(dtpFrom.Value, "yyyy/MM/dd") & "', '" & Format(dtpTo.Value, "yyyy/MM/dd") & "', 0,0,0,0)"
            LineInsertAdapeter(gsSql)
            FrTo = "From " & Format(dtpFrom.Value, "dd/MM/yyyy") & " To " & Format(dtpTo.Value, "dd/MM/yyyy")
            Dim CrFlName As New zAttn_TEmErOut
            CrFlName.PrintOptions.PrinterName = PrinterName
            SP_Name = "sp_TEm_ErOut"
            All_Parameters = ""
            Call ReportRefresh(CrFlName, SP_Name, All_Parameters, "", FrTo, "BbAtten", IIf(chkSeparate.Checked, "Y", "N"))
        ElseIf RepoCode = "ATTNEMPMANPUN" Then
            gsSql = "insert into BbAtten..PrRepoDate values('" & Format(dtpFrom.Value, "yyyy/MM/dd") & "', '" & Format(dtpTo.Value, "yyyy/MM/dd") & "', 0,0,0,0)"
            LineInsertAdapeter(gsSql)
            FrTo = "From " & Format(dtpFrom.Value, "dd/MM/yyyy") & " To " & Format(dtpTo.Value, "dd/MM/yyyy")
            Dim CrFlName As New zAttn_TEmManPunch
            CrFlName.PrintOptions.PrinterName = PrinterName
            SP_Name = "sp_TDt_ManPun"
            All_Parameters = ""
            Call ReportRefresh(CrFlName, SP_Name, All_Parameters, "", FrTo, "BbAtten", IIf(chkSeparate.Checked, "Y", "N"))
        ElseIf RepoCode = "ATTNEMPPERM" Then
            gsSql = "insert into BbAtten..PrRepoDate values('" & Format(dtpFrom.Value, "yyyy/MM/dd") & "', '" & Format(dtpTo.Value, "yyyy/MM/dd") & "', 0,0,0,0)"
            LineInsertAdapeter(gsSql)
            FrTo = "From " & Format(dtpFrom.Value, "dd/MM/yyyy") & " To " & Format(dtpTo.Value, "dd/MM/yyyy")
            Dim CrFlName As New zAttn_TEmPerm
            CrFlName.PrintOptions.PrinterName = PrinterName
            SP_Name = "sp_TDt_Perm"
            All_Parameters = ""
            Call ReportRefresh(CrFlName, SP_Name, All_Parameters, "", FrTo, "BbAtten", IIf(chkSeparate.Checked, "Y", "N"))
        ElseIf RepoCode = "ATTNEMPONDUTY" Then
            gsSql = "insert into BbAtten..PrRepoDate values('" & Format(dtpFrom.Value, "yyyy/MM/dd") & "', '" & Format(dtpTo.Value, "yyyy/MM/dd") & "', 0,0,0,0)"
            LineInsertAdapeter(gsSql)
            FrTo = "From " & Format(dtpFrom.Value, "dd/MM/yyyy") & " To " & Format(dtpTo.Value, "dd/MM/yyyy")
            Dim CrFlName As New zAttn_TEmOnDuty
            CrFlName.PrintOptions.PrinterName = PrinterName
            SP_Name = "sp_TDt_OnDuty"
            All_Parameters = ""
            Call ReportRefresh(CrFlName, SP_Name, All_Parameters, "", FrTo, "BbAtten", IIf(chkSeparate.Checked, "Y", "N"))
        ElseIf RepoCode = "ATTNEMPLESSHR" Then
            gsSql = "insert into BbAtten..PrRepoDate values('" & Format(dtpFrom.Value, "yyyy/MM/dd") & "', '" & Format(dtpTo.Value, "yyyy/MM/dd") & "', 0,0,0,0)"
            LineInsertAdapeter(gsSql)
            FrTo = "From " & Format(dtpFrom.Value, "dd/MM/yyyy") & " To " & Format(dtpTo.Value, "dd/MM/yyyy")
            Dim CrFlName As New zAttn_TEmLesHr
            CrFlName.PrintOptions.PrinterName = PrinterName
            SP_Name = "sp_TEm_LessHr"
            All_Parameters = ""
            Call ReportRefresh(CrFlName, SP_Name, All_Parameters, "", FrTo, "BbAtten", IIf(chkSeparate.Checked, "Y", "N"))
        ElseIf RepoCode = "PAYSALCATGREGSIGN" Then
            gsSql = "insert into BbAtten..PrRepoDate values('', '', " & dtpTo.Value.Year & "," & dtpTo.Value.Month & ",0,0)"
            LineInsertAdapeter(gsSql)
            FrTo = "REGISTER OF SALARIES & WAGES FOR THE MONTH OF " & Format(dtpTo.Value, "MMM yyyy")
            Dim CrFlName As New zPay_PayStat_Reg
            CrFlName.PrintOptions.PrinterName = PrinterName
            SP_Name = "sp_PayStat"
            All_Parameters = ""
            Call ReportRefresh(CrFlName, SP_Name, All_Parameters, "", FrTo, "BbPayroll", IIf(chkSeparate.Checked, "Y", "N"))
        ElseIf RepoCode = "PAYSALCATGFINSAL" Then
            gsSql = "insert into BbAtten..PrRepoDate values('', '', " & dtpTo.Value.Year & "," & dtpTo.Value.Month & ",0,0)"
            LineInsertAdapeter(gsSql)
            FrTo = "FINAL SALARIES FOR THE MONTH OF " & Format(dtpTo.Value, "MMM yyyy")
            Dim CrFlName As New zPay_PayStat_FinalSalary
            CrFlName.PrintOptions.PrinterName = PrinterName
            SP_Name = "sp_PayStat"
            All_Parameters = ""
            Call ReportRefresh(CrFlName, SP_Name, All_Parameters, "", FrTo, "BbPayroll", IIf(chkSeparate.Checked, "Y", "N"))
        ElseIf RepoCode = "PAYSALOTPAY" Then
            gsSql = "insert into BbAtten..PrRepoDate values('', '', " & dtpTo.Value.Year & "," & dtpTo.Value.Month & ",0,0)"
            LineInsertAdapeter(gsSql)
            FrTo = "FOR THE MONTH OF " & Format(dtpTo.Value, "MMM yyyy")
            Dim CrFlName As New zPay_PayStatOT
            CrFlName.PrintOptions.PrinterName = PrinterName
            SP_Name = "sp_PayStatOt"
            All_Parameters = ""
            Call ReportRefresh(CrFlName, SP_Name, All_Parameters, "", FrTo, "BbPayroll", IIf(chkSeparate.Checked, "Y", "N"))
        ElseIf RepoCode = "PAYSALCATGLED" Then
            gsSql = "insert into BbAtten..PrRepoDate values('', '', " & dtpTo.Value.Year & "," & dtpTo.Value.Month & ",0,0)"
            LineInsertAdapeter(gsSql)
            FrTo = "FOR THE MONTH OF " & Format(dtpTo.Value, "MMM yyyy")
            Dim CrFlName As New zPay_PayStat
            CrFlName.PrintOptions.PrinterName = PrinterName
            SP_Name = "sp_PayStat"
            All_Parameters = ""
            Call ReportRefresh(CrFlName, SP_Name, All_Parameters, "", FrTo, "BbPayroll", IIf(chkSeparate.Checked, "Y", "N"))
        ElseIf RepoCode = "PAYSALDEPTLED" Then
            gsSql = "insert into BbAtten..PrRepoDate values('', '', " & dtpTo.Value.Year & "," & dtpTo.Value.Month & ",0,0)"
            LineInsertAdapeter(gsSql)
            FrTo = "FOR THE MONTH OF " & Format(dtpTo.Value, "MMM yyyy")
            Dim CrFlName As New zPay_PayStatDept
            CrFlName.PrintOptions.PrinterName = PrinterName
            SP_Name = "sp_PayStat"
            All_Parameters = ""
            Call ReportRefresh(CrFlName, SP_Name, All_Parameters, "", FrTo, "BbPayroll", IIf(chkSeparate.Checked, "Y", "N"))
        ElseIf RepoCode = "PAYSALLABEL" Then
            gsSql = "insert into BbAtten..PrRepoDate values('', '', " & dtpTo.Value.Year & "," & dtpTo.Value.Month & ",0,0)"
            LineInsertAdapeter(gsSql)
            FrTo = "FOR THE MONTH OF " & Format(dtpTo.Value, "MMM yyyy")
            Dim CrFlName As New zPay_PayStatLabel
            CrFlName.PrintOptions.PrinterName = PrinterName
            SP_Name = "sp_PayStat_Lable"
            All_Parameters = ""
            Call ReportRefresh(CrFlName, SP_Name, All_Parameters, "", FrTo, "BbPayroll", "Y")
        ElseIf RepoCode = "PAYSALPAySLIP" Then
            gsSql = "insert into BbAtten..PrRepoDate values('', '', " & dtpTo.Value.Year & "," & dtpTo.Value.Month & ",0,0)"
            LineInsertAdapeter(gsSql)
            FrTo = Format(dtpTo.Value, "MMM yyyy")
            Dim CrFlName As New zPay_PaySlip
            CrFlName.PrintOptions.PrinterName = PrinterName
            SP_Name = "sp_PaySlip"
            All_Parameters = ""
            Call ReportRefresh(CrFlName, SP_Name, All_Parameters, "", FrTo, "BbPayroll", "Y")
        ElseIf RepoCode = "PFMONTHLY" Then
            gsSql = "insert into BbAtten..PrRepoDate values('', '', " & dtpTo.Value.Year & "," & dtpTo.Value.Month & ",0,0)"
            LineInsertAdapeter(gsSql)
            FrTo = Format(dtpTo.Value, "MMM yyyy")
            Dim CrFlName As New zPay_PerPf
            CrFlName.PrintOptions.PrinterName = PrinterName
            SP_Name = "sp_PF"
            All_Parameters = ""
            Call ReportRefresh(CrFlName, SP_Name, All_Parameters, "", FrTo, "BbPayroll", "Y")
        ElseIf RepoCode = "ESIMONTHLY" Then
            gsSql = "insert into BbAtten..PrRepoDate values('', '', " & dtpTo.Value.Year & "," & dtpTo.Value.Month & ",0,0)"
            LineInsertAdapeter(gsSql)
            FrTo = Format(dtpTo.Value, "MMM yyyy")
            Dim CrFlName As New zPay_PerEsi
            CrFlName.PrintOptions.PrinterName = PrinterName
            SP_Name = "sp_ESI"
            All_Parameters = ""
            Call ReportRefresh(CrFlName, SP_Name, All_Parameters, "", FrTo, "BbPayroll", "Y")
        ElseIf RepoCode = "MONHOURTOTHR" Then
            'FIRST DATE
            dtpFrom.Value = dtpTo.Value
            dtpFrom.Value = dtpFrom.Value.AddDays(-(dtpFrom.Value.Day - 1))
            'LAST DATE
            dtpTo.Value = dtpTo.Value.AddMonths(1)
            dtpTo.Value = dtpTo.Value.AddDays(-dtpTo.Value.Day)
            gsSql = "insert into BbAtten..PrRepoDate values('" & Format(dtpFrom.Value, "yyyy/MM/dd") & "', '" & Format(dtpTo.Value, "yyyy/MM/dd") & "', 0,0,0,0)"
            LineInsertAdapeter(gsSql)
            FrTo = "For the month of " & Format(dtpFrom.Value, "MMM yyyy")
            Dim CrFlName As New zAttn_TMnTotHr
            CrFlName.PrintOptions.PrinterName = PrinterName
            SP_Name = "sp_TMn_TotHr"
            All_Parameters = ""
            Call ReportRefresh(CrFlName, SP_Name, All_Parameters, "", FrTo, "BbAtten", "")
        ElseIf RepoCode = "MONHOURERLIN" Then
            'FIRST DATE
            dtpFrom.Value = dtpTo.Value
            dtpFrom.Value = dtpFrom.Value.AddDays(-(dtpFrom.Value.Day - 1))
            'LAST DATE
            dtpTo.Value = dtpTo.Value.AddMonths(1)
            dtpTo.Value = dtpTo.Value.AddDays(-dtpTo.Value.Day)
            gsSql = "insert into BbAtten..PrRepoDate values('" & Format(dtpFrom.Value, "yyyy/MM/dd") & "', '" & Format(dtpTo.Value, "yyyy/MM/dd") & "', 0,0,0,0)"
            LineInsertAdapeter(gsSql)
            FrTo = "For the month of " & Format(dtpFrom.Value, "MMM yyyy")
            Dim CrFlName As New zAttn_TMnErIn
            CrFlName.PrintOptions.PrinterName = PrinterName
            SP_Name = "sp_TMn_ErIn"
            All_Parameters = ""
            Call ReportRefresh(CrFlName, SP_Name, All_Parameters, "", FrTo, "BbAtten", "")
        ElseIf RepoCode = "MONHOURBRKHR" Then
            'FIRST DATE
            dtpFrom.Value = dtpTo.Value
            dtpFrom.Value = dtpFrom.Value.AddDays(-(dtpFrom.Value.Day - 1))
            'LAST DATE
            dtpTo.Value = dtpTo.Value.AddMonths(1)
            dtpTo.Value = dtpTo.Value.AddDays(-dtpTo.Value.Day)
            gsSql = "insert into BbAtten..PrRepoDate values('" & Format(dtpFrom.Value, "yyyy/MM/dd") & "', '" & Format(dtpTo.Value, "yyyy/MM/dd") & "', 0,0,0,0)"
            LineInsertAdapeter(gsSql)
            FrTo = "For the month of " & Format(dtpFrom.Value, "MMM yyyy")
            Dim CrFlName As New zAttn_TMnBrkMin
            CrFlName.PrintOptions.PrinterName = PrinterName
            SP_Name = "sp_TMn_BrkMin"
            All_Parameters = ""
            Call ReportRefresh(CrFlName, SP_Name, All_Parameters, "", FrTo, "BbAtten", "")
        ElseIf RepoCode = "MONHOURERLOUT" Then
            'FIRST DATE
            dtpFrom.Value = dtpTo.Value
            dtpFrom.Value = dtpFrom.Value.AddDays(-(dtpFrom.Value.Day - 1))
            'LAST DATE
            dtpTo.Value = dtpTo.Value.AddMonths(1)
            dtpTo.Value = dtpTo.Value.AddDays(-dtpTo.Value.Day)
            gsSql = "insert into BbAtten..PrRepoDate values('" & Format(dtpFrom.Value, "yyyy/MM/dd") & "', '" & Format(dtpTo.Value, "yyyy/MM/dd") & "', 0,0,0,0)"
            LineInsertAdapeter(gsSql)
            FrTo = "For the month of " & Format(dtpFrom.Value, "MMM yyyy")
            Dim CrFlName As New zAttn_TMnErOut
            CrFlName.PrintOptions.PrinterName = PrinterName
            SP_Name = "sp_TMn_ErOut"
            All_Parameters = ""
            Call ReportRefresh(CrFlName, SP_Name, All_Parameters, "", FrTo, "BbAtten", "")
        ElseIf RepoCode = "MONHOURLATEIN" Then
            'FIRST DATE
            dtpFrom.Value = dtpTo.Value
            dtpFrom.Value = dtpFrom.Value.AddDays(-(dtpFrom.Value.Day - 1))
            'LAST DATE
            dtpTo.Value = dtpTo.Value.AddMonths(1)
            dtpTo.Value = dtpTo.Value.AddDays(-dtpTo.Value.Day)
            gsSql = "insert into BbAtten..PrRepoDate values('" & Format(dtpFrom.Value, "yyyy/MM/dd") & "', '" & Format(dtpTo.Value, "yyyy/MM/dd") & "', 0,0,0,0)"
            LineInsertAdapeter(gsSql)
            FrTo = "For the month of " & Format(dtpFrom.Value, "MMM yyyy")
            Dim CrFlName As New zAttn_TMnLateIn
            CrFlName.PrintOptions.PrinterName = PrinterName
            SP_Name = "sp_TMn_LateIn"
            All_Parameters = ""
            Call ReportRefresh(CrFlName, SP_Name, All_Parameters, "", FrTo, "BbAtten", "")
        ElseIf RepoCode = "MONHOURLESSHR" Then
            'FIRST DATE
            dtpFrom.Value = dtpTo.Value
            dtpFrom.Value = dtpFrom.Value.AddDays(-(dtpFrom.Value.Day - 1))
            'LAST DATE
            dtpTo.Value = dtpTo.Value.AddMonths(1)
            dtpTo.Value = dtpTo.Value.AddDays(-dtpTo.Value.Day)
            gsSql = "insert into BbAtten..PrRepoDate values('" & Format(dtpFrom.Value, "yyyy/MM/dd") & "', '" & Format(dtpTo.Value, "yyyy/MM/dd") & "', 0,0,0,0)"
            LineInsertAdapeter(gsSql)
            FrTo = "For the month of " & Format(dtpFrom.Value, "MMM yyyy")
            Dim CrFlName As New zAttn_TMnLessHr
            CrFlName.PrintOptions.PrinterName = PrinterName
            SP_Name = "sp_TMn_LessHr"
            All_Parameters = ""
            Call ReportRefresh(CrFlName, SP_Name, All_Parameters, "", FrTo, "BbAtten", "")
        ElseIf RepoCode = "MONHOUROTHR" Then
            'FIRST DATE
            dtpFrom.Value = dtpTo.Value
            dtpFrom.Value = dtpFrom.Value.AddDays(-(dtpFrom.Value.Day - 1))
            'LAST DATE
            dtpTo.Value = dtpTo.Value.AddMonths(1)
            dtpTo.Value = dtpTo.Value.AddDays(-dtpTo.Value.Day)
            gsSql = "insert into BbAtten..PrRepoDate values('" & Format(dtpFrom.Value, "yyyy/MM/dd") & "', '" & Format(dtpTo.Value, "yyyy/MM/dd") & "', 0,0,0,0)"
            LineInsertAdapeter(gsSql)
            FrTo = "For the month of " & Format(dtpFrom.Value, "MMM yyyy")
            Dim CrFlName As New zAttn_TMnOtHr
            CrFlName.PrintOptions.PrinterName = PrinterName
            SP_Name = "sp_TMn_OtHrs"
            All_Parameters = ""
            Call ReportRefresh(CrFlName, SP_Name, All_Parameters, "", FrTo, "BbAtten", "")
        ElseIf RepoCode = "MONHOURPERM" Then
            'FIRST DATE
            dtpFrom.Value = dtpTo.Value
            dtpFrom.Value = dtpFrom.Value.AddDays(-(dtpFrom.Value.Day - 1))
            'LAST DATE
            dtpTo.Value = dtpTo.Value.AddMonths(1)
            dtpTo.Value = dtpTo.Value.AddDays(-dtpTo.Value.Day)
            gsSql = "insert into BbAtten..PrRepoDate values('" & Format(dtpFrom.Value, "yyyy/MM/dd") & "', '" & Format(dtpTo.Value, "yyyy/MM/dd") & "', 0,0,0,0)"
            LineInsertAdapeter(gsSql)
            FrTo = "For the month of " & Format(dtpFrom.Value, "MMM yyyy")
            Dim CrFlName As New zAttn_TMnPerm
            CrFlName.PrintOptions.PrinterName = PrinterName
            SP_Name = "sp_TMn_Perm"
            All_Parameters = ""
            Call ReportRefresh(CrFlName, SP_Name, All_Parameters, "", FrTo, "BbAtten", "")
        ElseIf RepoCode = "MONHOUROVERALL" Then
            'FIRST DATE
            dtpFrom.Value = dtpTo.Value
            dtpFrom.Value = dtpFrom.Value.AddDays(-(dtpFrom.Value.Day - 1))
            'LAST DATE
            dtpTo.Value = dtpTo.Value.AddMonths(1)
            dtpTo.Value = dtpTo.Value.AddDays(-dtpTo.Value.Day)
            gsSql = "insert into BbAtten..PrRepoDate values('" & Format(dtpFrom.Value, "yyyy/MM/dd") & "', '" & Format(dtpTo.Value, "yyyy/MM/dd") & "', 0,0,0,0)"
            LineInsertAdapeter(gsSql)
            FrTo = "For the month of " & Format(dtpFrom.Value, "MMM yyyy")
            Dim CrFlName As New zAttn_TMnOverAll
            CrFlName.PrintOptions.PrinterName = PrinterName
            SP_Name = "sp_TMn_OverAll"
            All_Parameters = ""
            Call ReportRefresh(CrFlName, SP_Name, All_Parameters, "", FrTo, "BbAtten", "")
        ElseIf RepoCode = "ATTNDATEMISPUN" Then 'IN OUT MISSED PUNCH
            gsSql = "insert into BbAtten..PrRepoDate values('" & Format(dtpFrom.Value, "yyyy/MM/dd") & "', '" & Format(dtpTo.Value, "yyyy/MM/dd") & "', 0,0,0,0)"
            LineInsertAdapeter(gsSql)
            FrTo = "From " & Format(dtpFrom.Value, "dd/MM/yyyy") & " To " & Format(dtpTo.Value, "dd/MM/yyyy")
            Dim CrFlName As New zAttn_TTmOutMis
            CrFlName.PrintOptions.PrinterName = PrinterName
            SP_Name = "sp_TTm_OutMis"
            All_Parameters = ""
            Call ReportRefresh(CrFlName, SP_Name, All_Parameters, "", FrTo, "BbAtten", IIf(chkSeparate.Checked, "Y", "N"))
        ElseIf RepoCode = "PFFORM10" Then
            gsSql = "insert into BbAtten..PrRepoDate values('', '', " & dtpTo.Value.Year & "," & dtpTo.Value.Month & ",0,0)"
            LineInsertAdapeter(gsSql)
            FrTo = Format(dtpTo.Value, "MMM yyyy")
            Dim CrFlName As New zPay_PerPf_Form10
            CrFlName.PrintOptions.PrinterName = PrinterName
            SP_Name = "sp_PF_Form10"
            All_Parameters = ""
            Call ReportRefresh(CrFlName, SP_Name, All_Parameters, "", FrTo, "BbPayroll", IIf(chkSeparate.Checked, "Y", "N"))
        ElseIf RepoCode = "PFFORM3A" Then
            gsSql = "insert into BbAtten..PrRepoDate values('', '', " & dtpTo.Value.Year & "," & dtpTo.Value.Month & ",0,0)"
            LineInsertAdapeter(gsSql)
            FrTo = Format(dtpTo.Value, "MMM yyyy")
            Dim CrFlName As New zPay_PerPf_Form3A
            CrFlName.PrintOptions.PrinterName = PrinterName
            SP_Name = "sp_PF_Form3A"
            All_Parameters = ""
            Call ReportRefresh(CrFlName, SP_Name, All_Parameters, "", FrTo, "BbPayroll", IIf(chkSeparate.Checked, "Y", "N"))
        ElseIf RepoCode = "PFFORM5" Then
            gsSql = "insert into BbAtten..PrRepoDate values('', '', " & dtpTo.Value.Year & "," & dtpTo.Value.Month & ",0,0)"
            LineInsertAdapeter(gsSql)
            FrTo = Format(dtpTo.Value, "MMM yyyy")
            Dim CrFlName As New zPay_PerPf_Form5
            CrFlName.PrintOptions.PrinterName = PrinterName
            SP_Name = "sp_PF_Form5"
            All_Parameters = ""
            Call ReportRefresh(CrFlName, SP_Name, All_Parameters, "", FrTo, "BbPayroll", IIf(chkSeparate.Checked, "Y", "N"))
        ElseIf RepoCode = "PFFORM6A" Then
            gsSql = "insert into BbAtten..PrRepoDate values('', '', " & dtpTo.Value.Year & "," & dtpTo.Value.Month & ",0,0)"
            LineInsertAdapeter(gsSql)
            ' + cstr({?@AcYear},0,"") + + cstr({?@AcYear}+1,0,"")
            FrTo = "1st April " & dtpTo.Value.Year & " To 31st March " & dtpTo.Value.AddYears(1).Year
            Dim CrFlName As New zPay_PerPf_Form6A
            CrFlName.PrintOptions.PrinterName = PrinterName
            SP_Name = "sp_PF_Form6A"
            All_Parameters = ""
            Call ReportRefresh(CrFlName, SP_Name, All_Parameters, "", FrTo, "BbPayroll", IIf(chkSeparate.Checked, "Y", "N"))
        ElseIf RepoCode = "PAYEARNHEAD" Then
            gsSql = "insert into BbAtten..PrRepoDate values('', '', " & dtpTo.Value.Year & "," & dtpTo.Value.Month & ",0,0)"
            LineInsertAdapeter(gsSql)
            FrTo = Format(dtpTo.Value, "MMM yyyy")
            Dim CrFlName As New zPay_PerEarn
            CrFlName.PrintOptions.PrinterName = PrinterName
            SP_Name = "sp_Earn"
            All_Parameters = ""
            Call ReportRefresh(CrFlName, SP_Name, All_Parameters, "", FrTo, "BbPayroll", IIf(chkSeparate.Checked, "Y", "N"))
        ElseIf RepoCode = "PAYDEDUHEAD" Then
            gsSql = "insert into BbAtten..PrRepoDate values('', '', " & dtpTo.Value.Year & "," & dtpTo.Value.Month & ",0,0)"
            LineInsertAdapeter(gsSql)
            FrTo = Format(dtpTo.Value, "MMM yyyy")
            Dim CrFlName As New zPay_PerDedu
            CrFlName.PrintOptions.PrinterName = PrinterName
            SP_Name = "sp_Dedu"
            All_Parameters = ""
            Call ReportRefresh(CrFlName, SP_Name, All_Parameters, "", FrTo, "BbPayroll", IIf(chkSeparate.Checked, "Y", "N"))
        ElseIf RepoCode = "PAYBANKSAL" Then
            gsSql = "insert into BbAtten..PrRepoDate values('', '', " & dtpTo.Value.Year & "," & dtpTo.Value.Month & ",0,0)"
            LineInsertAdapeter(gsSql)
            FrTo = Format(dtpTo.Value, "MMM yyyy")
            Dim CrFlName As New zPay_PerBankSalAcNo
            CrFlName.PrintOptions.PrinterName = PrinterName
            SP_Name = "sp_BankSal"
            All_Parameters = ""
            Call ReportRefresh(CrFlName, SP_Name, All_Parameters, "", FrTo, "BbPayroll", "")
        ElseIf RepoCode = "PAYCASHSAL" Then
            gsSql = "insert into BbAtten..PrRepoDate values('', '', " & dtpTo.Value.Year & "," & dtpTo.Value.Month & ",0,0)"
            LineInsertAdapeter(gsSql)
            FrTo = Format(dtpTo.Value, "MMM yyyy")
            Dim CrFlName As New zPay_PerCashSal
            CrFlName.PrintOptions.PrinterName = PrinterName
            SP_Name = "sp_CashSal"
            All_Parameters = ""
            Call ReportRefresh(CrFlName, SP_Name, All_Parameters, "", FrTo, "BbPayroll", "")
        ElseIf RepoCode = "MASBRANDETL" Then
            Dim CrFlName As New zMas_Branch
            SP_Name = "sp_Mas_Branch"
            All_Parameters = ""
            Call ReportRefresh(CrFlName, SP_Name, All_Parameters, "", "", "BbAtten", "")
        ElseIf RepoCode = "MASDEPTDETL" Then
            Dim CrFlName As New zMas_Dept
            SP_Name = "sp_Mas_Dept"
            All_Parameters = ""
            Call ReportRefresh(CrFlName, SP_Name, All_Parameters, "", "", "BbAtten", "")
        ElseIf RepoCode = "MASCATGDETL" Then
            Dim CrFlName As New zMas_Catg
            SP_Name = "sp_Mas_Catg"
            All_Parameters = ""
            Call ReportRefresh(CrFlName, SP_Name, All_Parameters, "", "", "BbAtten", "")
        ElseIf RepoCode = "MASBANKDETL" Then
            Dim CrFlName As New zMas_Bank
            SP_Name = "sp_Mas_Bank"
            All_Parameters = ""
            Call ReportRefresh(CrFlName, SP_Name, All_Parameters, "", "", "BbAtten", "")
        ElseIf RepoCode = "MASSHIFTDETL" Then
            Dim CrFlName As New zMas_Shift
            SP_Name = "sp_Mas_Shift"
            All_Parameters = ""
            Call ReportRefresh(CrFlName, SP_Name, All_Parameters, "", "", "BbAtten", "")
        ElseIf RepoCode = "MASHOLYDETL" Then
            gsSql = "insert into BbAtten..PrRepoDate values('', '', " & dtpTo.Value.Year & "," & dtpTo.Value.Month & ",0,0)"
            LineInsertAdapeter(gsSql)
            Dim CrFlName As New zMas_Holy
            SP_Name = "sp_Mas_Holy"
            All_Parameters = ""
            Call ReportRefresh(CrFlName, SP_Name, All_Parameters, "", Format(dtpTo.Value, "yyyy"), "BbAtten", "")
        ElseIf RepoCode = "EMPMASBIRTH" Then
            gsSql = "insert into BbAtten..PrRepoDate values('', '', " & dtpFrom.Value.Year & "," & dtpFrom.Value.Month & "," & dtpTo.Value.Year & "," & dtpTo.Value.Month & ")"
            LineInsertAdapeter(gsSql)
            Dim CrFlName As New zMas_EmpBirth
            SP_Name = "sp_Mas_EmpBirth"
            All_Parameters = ""
            Call ReportRefresh(CrFlName, SP_Name, All_Parameters, "", "", "BbAtten", IIf(chkSeparate.Checked, "Y", "N"))
        ElseIf RepoCode = "EMPMASDEPT" Then
            Dim CrFlName As New zMas_EmpDept
            SP_Name = "sp_Mas_EmpDept"
            All_Parameters = ""
            Call ReportRefresh(CrFlName, SP_Name, All_Parameters, "", "", "BbAtten", "")
        ElseIf RepoCode = "EMPMASCATG" Then
            Dim CrFlName As New zMas_EmpCatg
            SP_Name = "sp_Mas_EmpCatg"
            All_Parameters = ""
            Call ReportRefresh(CrFlName, SP_Name, All_Parameters, "", "", "BbAtten", "")
        ElseIf RepoCode = "EMPMASNAME" Then
            Dim CrFlName As New zMas_EmpName
            SP_Name = "sp_Mas_EmpName"
            All_Parameters = ""
            Call ReportRefresh(CrFlName, SP_Name, All_Parameters, "", "", "BbAtten", "")
        ElseIf RepoCode = "EMPMASCARD" Then
            Dim CrFlName As New zMas_EmpCard
            SP_Name = "sp_Mas_EmpCard"
            All_Parameters = ""
            Call ReportRefresh(CrFlName, SP_Name, All_Parameters, "", "", "BbAtten", "")
        ElseIf RepoCode = "EMPMASENROLL" Then
            Dim CrFlName As New zMas_EmpRoll
            SP_Name = "sp_Mas_EmpRoll"
            All_Parameters = ""
            Call ReportRefresh(CrFlName, SP_Name, All_Parameters, "", "", "BbAtten", "")
        ElseIf RepoCode = "EMPMASRESIGN" Then
            gsSql = "insert into BbAtten..PrRepoDate values('" & Format(dtpFrom.Value, "yyyy/MM/dd") & "', '" & Format(dtpTo.Value, "yyyy/MM/dd") & "', 0,0,0,0)"
            LineInsertAdapeter(gsSql)
            FrTo = "From " & Format(dtpFrom.Value, "dd/MM/yyyy") & " To " & Format(dtpTo.Value, "dd/MM/yyyy")
            Dim CrFlName As New zMas_EmpRele
            SP_Name = "sp_Mas_EmpRele"
            All_Parameters = ""
            Call ReportRefresh(CrFlName, SP_Name, All_Parameters, "", FrTo, "BbAtten", "")
        ElseIf RepoCode = "EMPMASPHOTO" Then
            Dim CrFlName As New zMas_EmpPhoto
            SP_Name = "sp_Mas_EmpPhoto"
            All_Parameters = ""
            Call ReportRefresh(CrFlName, SP_Name, All_Parameters, "", "", "BbAtten", "")
        ElseIf RepoCode = "EMPMASCURSAL" Then
            Dim CrFlName As New zPay_CurrentSalaryList
            SP_Name = "sp_Current_Salary"
            All_Parameters = ""
            Call ReportRefresh(CrFlName, SP_Name, All_Parameters, "", "", "BbPayroll", "")
        ElseIf RepoCode = "HANDLOANDATE" Then
            gsSql = "insert into BbAtten..PrRepoDate values('" & Format(dtpFrom.Value, "yyyy/MM/dd") & "', '" & Format(dtpTo.Value, "yyyy/MM/dd") & "', 0,0,0,0)"
            LineInsertAdapeter(gsSql)
            FrTo = "From " & Format(dtpFrom.Value, "dd/MM/yyyy") & " To " & Format(dtpTo.Value, "dd/MM/yyyy")
            Dim CrFlName As New zPay_HandIssDate
            CrFlName.PrintOptions.PrinterName = PrinterName
            SP_Name = "sp_Adv_Hand_Iss_Date"
            All_Parameters = ""
            Call ReportRefresh(CrFlName, SP_Name, All_Parameters, "", FrTo, "BbPayroll", IIf(chkSeparate.Checked, "Y", "N"))
        ElseIf RepoCode = "HANDLOANDATEABS" Then
            gsSql = "insert into BbAtten..PrRepoDate values('" & Format(dtpFrom.Value, "yyyy/MM/dd") & "', '" & Format(dtpTo.Value, "yyyy/MM/dd") & "', 0,0,0,0)"
            LineInsertAdapeter(gsSql)
            FrTo = "From " & Format(dtpFrom.Value, "dd/MM/yyyy") & " To " & Format(dtpTo.Value, "dd/MM/yyyy")
            Dim CrFlName As New zPay_HandIssDateAbs
            CrFlName.PrintOptions.PrinterName = PrinterName
            SP_Name = "sp_Adv_Hand_Iss_Date_Abs"
            All_Parameters = ""
            Call ReportRefresh(CrFlName, SP_Name, All_Parameters, "", FrTo, "BbPayroll", IIf(chkSeparate.Checked, "Y", "N"))
        ElseIf RepoCode = "HANDLOANEMPL" Then
            gsSql = "insert into BbAtten..PrRepoDate values('" & Format(dtpFrom.Value, "yyyy/MM/dd") & "', '" & Format(dtpTo.Value, "yyyy/MM/dd") & "', 0,0,0,0)"
            LineInsertAdapeter(gsSql)
            FrTo = "From " & Format(dtpFrom.Value, "dd/MM/yyyy") & " To " & Format(dtpTo.Value, "dd/MM/yyyy")
            Dim CrFlName As New zPay_HandIssEmp
            CrFlName.PrintOptions.PrinterName = PrinterName
            SP_Name = "sp_Adv_Hand_Iss_Emp"
            All_Parameters = ""
            Call ReportRefresh(CrFlName, SP_Name, All_Parameters, "", FrTo, "BbPayroll", IIf(chkSeparate.Checked, "Y", "N"))
        ElseIf RepoCode = "HANDLOANEMPLABS" Then
            gsSql = "insert into BbAtten..PrRepoDate values('" & Format(dtpFrom.Value, "yyyy/MM/dd") & "', '" & Format(dtpTo.Value, "yyyy/MM/dd") & "', 0,0,0,0)"
            LineInsertAdapeter(gsSql)
            FrTo = "From " & Format(dtpFrom.Value, "dd/MM/yyyy") & " To " & Format(dtpTo.Value, "dd/MM/yyyy")
            Dim CrFlName As New zPay_HandIssEmpAbs
            CrFlName.PrintOptions.PrinterName = PrinterName
            SP_Name = "sp_Adv_Hand_Iss_Emp_Abs"
            All_Parameters = ""
            Call ReportRefresh(CrFlName, SP_Name, All_Parameters, "", FrTo, "BbPayroll", IIf(chkSeparate.Checked, "Y", "N"))
        ElseIf RepoCode = "HANDLOANPEND" Then
            FrTo = Format(Now, "dd/MM/yyyy")
            Dim CrFlName As New zPay_HandIssPend
            CrFlName.PrintOptions.PrinterName = PrinterName
            SP_Name = "sp_Adv_Hand_Iss_Pend"
            All_Parameters = ""
            Call ReportRefresh(CrFlName, SP_Name, All_Parameters, "", FrTo, "BbPayroll", IIf(chkSeparate.Checked, "Y", "N"))
        ElseIf RepoCode = "HANDLOANPENDABS" Then
            FrTo = Format(Now, "dd/MM/yyyy")
            Dim CrFlName As New zPay_HandIssPendAbs
            CrFlName.PrintOptions.PrinterName = PrinterName
            SP_Name = "sp_Adv_Hand_Iss_Pend_Abs"
            All_Parameters = ""
            Call ReportRefresh(CrFlName, SP_Name, All_Parameters, "", FrTo, "BbPayroll", IIf(chkSeparate.Checked, "Y", "N"))
        End If

    End Sub

    Private Sub chkCatg_CheckStateChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkCatg.CheckStateChanged
        If grdCatg.Rows.Count > 0 And CatgFlg Then
            If chkCatg.Checked Then
                For Each drow As DataRow In TbCatg.Rows
                    drow("CgSel") = True
                Next
            Else
                For Each drow As DataRow In TbCatg.Rows
                    drow("CgSel") = False
                Next
            End If
        End If
    End Sub

    Private Sub btnExport_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        'Dim DummyDate As Date
        'Dim sb As Integer
        'Try
        '    If SelRepo = 10 Then
        '        Dim sSampleFolder As String
        '        Dim oExcel As Object
        '        Dim oBook As Object
        '        Dim oSheet As Object
        '        Dim RowNo As Integer
        '        Dim ColChr, EmpCd As String
        '        sSampleFolder = "D:\DailyAttendance\"
        '        'Start a new workbook in Excel.
        '        oExcel = CreateObject("Excel.Application")
        '        oBook = oExcel.Workbooks.Add

        '        'Add data to cells of the first worksheet in the new workbook.
        '        oSheet = oBook.Worksheets(1)
        '        oSheet.Range("A1").Value = "Enroll No"
        '        oSheet.Range("B1").Value = "Employee Name"
        '        oSheet.Range("C1").Value = "Department"
        '        oSheet.Range("D1").Value = "In Time"
        '        oSheet.Range("E1").Value = "Out Time"
        '        oSheet.Range("F1").Value = "Date"
        '        oSheet.Range("G1").Value = "Punch 01"
        '        oSheet.Range("H1").Value = "Punch 02"
        '        oSheet.Range("I1").Value = "Punch 03"
        '        oSheet.Range("J1").Value = "Punch 04"
        '        oSheet.Range("K1").Value = "Punch 05"
        '        oSheet.Range("L1").Value = "Punch 06"
        '        oSheet.Range("M1").Value = "Punch 07"
        '        oSheet.Range("N1").Value = "Punch 08"
        '        oSheet.Range("O1").Value = "Punch 09"
        '        oSheet.Range("P1").Value = "Punch 10"
        '        oSheet.Range("A1:P1").Font.Bold = True
        '        EmpCd = ""
        '        RowNo = 1
        '        ColChr = ""
        '        DummyDate = CDate("2014/04/01")
        '        For Sb = 1 To 30
        '            gsSql = "select a.*, b.cEmpName, b.cCardNo, c.cDeptName, d.cStTime, d.cEdTime from BbAtten..PrGenPunch a, BbPAGen..PrEmpMas b, " _
        '                    & "BbPAGen..PrDeptMas c, BbAtten..PrShiftMas d where a.lPunch between '" & Format(DummyDate, "yyyy/MM/dd") _
        '                    & " 05:00:00' and '" & Format(DummyDate.AddDays(1), "yyyy/MM/dd") & " 04:59:59' and b.cEmpCode = a.cEmpCode and b.cDeptCode = 'AE' and " _
        '                    & "c.cDeptCode = b.cDeptCode and d.cShift = b.cGenCode order by b.cCardNo, a.lPunch "
        '            If Rs2.State = 1 Then Rs2.Close()
        '            Rs2.Open(gsSql, gConnection, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
        '            If Rs2.RecordCount > 0 Then
        '                Rs2.MoveFirst()
        '                While Not Rs2.EOF
        '                    If EmpCd.Trim <> Rs2("cEmpCode").Value.ToString.Trim Then
        '                        EmpCd = Rs2("cEmpCode").Value.ToString.Trim
        '                        RowNo += 1
        '                        ColChr = "G"
        '                        oSheet.Range("A" & RowNo).Value = Rs2("cCardNo").Value.ToString.Trim
        '                        oSheet.Range("B" & RowNo).Value = Rs2("cEmpName").Value.ToString.Trim
        '                        oSheet.Range("C" & RowNo).Value = Rs2("cDeptName").Value.ToString.Trim
        '                        oSheet.Range("D" & RowNo).Value = Rs2("cStTime").Value.ToString.Trim
        '                        oSheet.Range("E" & RowNo).Value = Rs2("cEdTime").Value.ToString.Trim
        '                        oSheet.Range("F" & RowNo).Value = Format(DummyDate, "dd/MM/yyyy")
        '                        oSheet.Range("G" & RowNo).Value = Format(Rs2("lPunch").Value, "HH:mm:ss:")
        '                    Else
        '                        ColChr = Strings.Chr(Strings.Asc(ColChr) + 1)
        '                        oSheet.Range(ColChr & RowNo).Value = Format(Rs2("lPunch").Value, "HH:mm:ss:")
        '                    End If
        '                    Rs2.MoveNext()
        '                End While
        '            End If
        '            DummyDate = DummyDate.AddDays(1)
        '        Next

        '        'PASSWORD SET IN EXCEL WORK SHEET
        '        'Try
        '        '    oSheet.Protect(Password:="hello")

        '        'Catch ex As Exception

        '        'End Try

        '        'Save the Workbook and quit Excel.
        '        oBook.SaveAs(sSampleFolder & "Punch" & Format(dtpTo.Value, "yyyyMMdd") & ".xls")
        '        oSheet = Nothing
        '        oBook = Nothing
        '        oExcel.Quit()
        '        oExcel = Nothing
        '        GC.Collect()
        '        MessageBox.Show("Export Completed...")
        '    End If
        'Catch ex As Exception


        'End Try
    End Sub

    Private Sub txtBranch_MouseDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles txtBranch.MouseDoubleClick
        btnView.Enabled = False
        chkBran.Visible = True
        grdBrn.Visible = True
        btnBran.Visible = True
        If txtBranch.Text.Trim = "ALL" Then
            chkBran.Checked = True
        End If
    End Sub


    Private Sub chkBran_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkBran.GotFocus
        BrnFlg = True
    End Sub

    Private Sub chkBran_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkBran.Leave
        BrnFlg = False
    End Sub

    Private Sub grdBrn_CurrentCellDirtyStateChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles grdBrn.CurrentCellDirtyStateChanged
        If grdBrn.CurrentCell.Value = False Then
            chkBran.Checked = False
        End If
    End Sub

    Private Sub grdCatg_CurrentCellDirtyStateChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles grdCatg.CurrentCellDirtyStateChanged
        If grdCatg.CurrentCell.Value = False Then
            chkCatg.Checked = False
        End If
    End Sub

    Private Sub chkCatg_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkCatg.GotFocus
        CatgFlg = True
    End Sub

    Private Sub chkCatg_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkCatg.Leave
        CatgFlg = False
    End Sub

    Private Sub chkDept_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkDept.GotFocus
        DeptFlg = True
    End Sub

    Private Sub chkDept_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkDept.Leave
        DeptFlg = False
    End Sub

    Private Sub chkShift_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkShift.GotFocus
        ShiftFlg = True
    End Sub

    Private Sub chkShift_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkShift.Leave
        ShiftFlg = False
    End Sub

    Private Sub grdDept_CurrentCellDirtyStateChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles grdDept.CurrentCellDirtyStateChanged
        If grdDept.CurrentCell.Value = False Then
            chkDept.Checked = False
        End If
    End Sub

    Private Sub grdShift_CurrentCellDirtyStateChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles grdShift.CurrentCellDirtyStateChanged
        If grdShift.CurrentCell.Value = False Then
            chkShift.Checked = False
        End If
    End Sub

    Private Sub btnBran_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnBran.Click
        'Branch
        If chkBran.Checked Then
            txtBranch.Text = "ALL"
        Else
            txtBranch.Text = ""
            For Each drow As DataRow In TbBran.Rows
                If drow("BrSel") = True Then
                    If txtBranch.Text.Trim = "" Then
                        txtBranch.Text = drow("BrName")
                    Else
                        txtBranch.Text = txtBranch.Text.Trim & "; " & drow("BrName")
                    End If
                End If
            Next
        End If
        chkBran.Visible = False
        grdBrn.Visible = False
        btnBran.Visible = False
        btnView.Enabled = True
    End Sub

    Private Sub txtCatg_MouseDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles txtCatg.MouseDoubleClick
        btnView.Enabled = False
        chkCatg.Visible = True
        grdCatg.Visible = True
        btnCatg.Visible = True
        If txtCatg.Text.Trim = "ALL" Then
            chkCatg.Checked = True
        End If
    End Sub

    Private Sub btnCatg_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCatg.Click
        'CATEGORY
        If chkCatg.Checked Then
            txtCatg.Text = "ALL"
        Else
            txtCatg.Text = ""
            For Each drow As DataRow In TbCatg.Rows
                If drow("CgSel") = True Then
                    If txtCatg.Text.Trim = "" Then
                        txtCatg.Text = drow("CgName")
                    Else
                        txtCatg.Text = txtCatg.Text.Trim & "; " & drow("CgName")
                    End If
                End If
            Next
        End If
        chkCatg.Visible = False
        grdCatg.Visible = False
        btnCatg.Visible = False
        btnView.Enabled = True

    End Sub

    Private Sub txtDept_MouseDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles txtDept.MouseDoubleClick
        btnView.Enabled = False
        chkDept.Visible = True
        grdDept.Visible = True
        btnDept.Visible = True
        If txtDept.Text.Trim = "ALL" Then
            chkDept.Checked = True
        End If
    End Sub

    Private Sub btnDept_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnDept.Click
        'DEPARTMENT
        If chkDept.Checked Then
            txtDept.Text = "ALL"
        Else
            txtDept.Text = ""
            For Each drow As DataRow In TbDept.Rows
                If drow("DpSel") = True Then
                    If txtDept.Text.Trim = "" Then
                        txtDept.Text = drow("DpAbbr")
                    Else
                        txtDept.Text = txtDept.Text.Trim & "; " & drow("DpAbbr")
                    End If
                End If
            Next
        End If
        chkDept.Visible = False
        grdDept.Visible = False
        btnDept.Visible = False
        btnView.Enabled = True

    End Sub

    Private Sub txtShift_MouseDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles txtShift.MouseDoubleClick
        btnView.Enabled = False
        chkShift.Visible = True
        grdShift.Visible = True
        btnShift.Visible = True
        If txtShift.Text.Trim = "ALL" Then
            chkShift.Checked = True
        End If
    End Sub

    Private Sub btnShift_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnShift.Click
        'SHIFT
        If chkShift.Checked Then
            txtShift.Text = "ALL"
        Else
            txtShift.Text = ""
            For Each drow As DataRow In TbShift.Rows
                If drow("ShSel") = True Then
                    If txtShift.Text.Trim = "" Then
                        txtShift.Text = drow("ShAbbr")
                    Else
                        txtShift.Text = txtShift.Text.Trim & "; " & drow("ShAbbr")
                    End If
                End If
            Next
        End If
        chkShift.Visible = False
        grdShift.Visible = False
        btnShift.Visible = False
        btnView.Enabled = True
    End Sub

    Private Sub ReportRefresh(ByVal CrystalFileName As CrystalDecisions.CrystalReports.Engine.ReportDocument, ByVal StoredProcedureName As String, ByVal AllParameterInText As String, ByVal CompanyNameHeaderText As String, ByVal ReportHeaderText As String, ByVal DataBaseName As String, ByVal SeperatePageYesorNo As String)
        Dim CrysFileName As New CrystalDecisions.CrystalReports.Engine.ReportDocument
        CrysFileName = CrystalFileName
        CrysFileName.PrintOptions.PrinterName = PrinterName
        CrysFileName.PrintOptions.DissociatePageSizeAndPrinterPaperSize = False
        CrysFileName.PrintOptions.PrinterName = cmbPrinter.Text
        Try
            Dim doctoprint As New System.Drawing.Printing.PrintDocument()
            doctoprint.PrinterSettings.PrinterName = cmbPrinter.Text
            For Each pSize In doctoprint.PrinterSettings.PaperSizes
                If pSize.papername = cmbPaperSize.Text Then
                    CrysFileName.PrintOptions.PaperSize = CType(pSize.rawKind, CrystalDecisions.Shared.PaperSize)
                    If optPort.Checked Then
                        CrystalFileName.PrintOptions.PaperOrientation = CrystalDecisions.Shared.PaperOrientation.Portrait
                    Else
                        CrystalFileName.PrintOptions.PaperOrientation = CrystalDecisions.Shared.PaperOrientation.Landscape
                    End If

                    Exit For
                End If
            Next
        Catch ex As Exception
            'vn
        End Try
        CrysFileName.Refresh()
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

    Public Sub Object_Controls(ByVal RepoRepo As String)
        RepoCode = RepoRepo.Trim
        dtpFrom.Format = DateTimePickerFormat.Short
        dtpTo.Format = DateTimePickerFormat.Short
        dtpFrom.Value = gdProcessDate.AddDays(-(gdProcessDate.Day - 1))
        dtpTo.Value = gdProcessDate
        lblRepoName.ForeColor = Color.Magenta
        If RepoCode = "ATTNATTNDLYPREDETL" Or RepoCode = "ATTNATTNDLYPREABS" Or RepoCode = "ATTNATTNDLYPREDETLCATG" Or RepoCode = "ATTNATTNDLYPREABSCATG" Then
            'optLand.Checked = True
            chkSeparate.Visible = False
            lblEnroll.Visible = False
            txtEnrollNo.Visible = False
            dtpFrom.Visible = False
            lblFrom.Visible = False
            lblTo.Text = "ON"
            dtpTo.Format = DateTimePickerFormat.Short
            dtpTo.Value = Now
            dtpTo.Focus()
        ElseIf RepoCode = "ATTNATTNROTSF" Then
            optLand.Checked = True
            chkSeparate.Visible = True
            lblEnroll.Visible = False
            txtEnrollNo.Visible = False
            dtpFrom.Visible = False
            lblFrom.Visible = False
            lblTo.Text = "ON"
            lblShift.Visible = False
            txtShift.Visible = False
            dtpFrom.Format = DateTimePickerFormat.Short
            dtpTo.Format = DateTimePickerFormat.Custom
            dtpTo.CustomFormat = "MMM yyyy"
            dtpFrom.Enabled = False
            dtpFrom.Value = CDate(Year(Now) & "/" & Month(Now) & "/01")
            dtpTo.Value = Now
            dtpTo.Focus()
        ElseIf RepoCode = "ATTNATTNMUST" Then
            optLand.Checked = True
            chkSeparate.Visible = False
            lblEnroll.Visible = False
            txtEnrollNo.Visible = False
            dtpFrom.Visible = False
            lblFrom.Visible = False
            lblTo.Text = "ON"
            lblShift.Visible = False
            txtShift.Visible = False
            dtpFrom.Format = DateTimePickerFormat.Short
            dtpTo.Format = DateTimePickerFormat.Custom
            dtpTo.CustomFormat = "MMM yyyy"
            dtpFrom.Enabled = False
            dtpFrom.Value = CDate(Year(Now) & "/" & Month(Now) & "/01")
            dtpTo.Value = Now
            dtpTo.Focus()
        ElseIf RepoCode = "ATTNDATEATTNREG" Or RepoCode = "ATTNDATETOTHR" Or RepoCode = "ATTNDATELTIN" Or RepoCode = "ATTNDATEOVERTM" Or RepoCode = "ATTNDATEERLIN" Or RepoCode = "ATTNDATEERLOUT" Or RepoCode = "ATTNDATEMANPUN" Or RepoCode = "ATTNDATEPERM" Or RepoCode = "ATTNDATEONDUTY" Or RepoCode = "ATTNDATELEAVE" Or RepoCode = "ATTNDATEABSENT" Or RepoCode = "ATTNDATEOVERALL" Or RepoCode = "ATTNDATELESSHR" Or RepoCode = "ATTNDATEMISPUN" Or RepoCode = "ATTNDATEBRKTM" Then
            'date wise
            If RepoCode = "ATTNDATEATTNREG" Then optLand.Checked = True
            lblEnroll.Visible = False
            txtEnrollNo.Visible = False
            dtpFrom.Format = DateTimePickerFormat.Short
            dtpTo.Format = DateTimePickerFormat.Short
            dtpFrom.Format = DateTimePickerFormat.Short
            dtpTo.Format = DateTimePickerFormat.Short
            dtpFrom.Value = CDate(Year(Now) & "/" & Month(Now) & "/01")
            dtpTo.Value = Now
            dtpFrom.Focus()
        ElseIf RepoCode = "ATTNEMPOVERALL" Or RepoCode = "ATTNEMPPRES" Or RepoCode = "ATTNEMAPSENT" Or RepoCode = "ATTNEMLEAVE" Or RepoCode = "ATTNEMPTOTHR" Or RepoCode = "ATTNEMPLATEIN" Or RepoCode = "ATTNEMPOTHR" Or RepoCode = "ATTNEMPERLIN" Or RepoCode = "ATTNEMPMANPUN" Or RepoCode = "ATTNEMPPERM" Or RepoCode = "ATTNEMPONDUTY" Or RepoCode = "ATTNEMPLESSHR" Or RepoCode = "ATTNEMPBRKTM" Then
            'employee wise
            If RepoCode = "ATTNEMPOVERALL" Then optLand.Checked = True
            dtpFrom.Format = DateTimePickerFormat.Short
            dtpTo.Format = DateTimePickerFormat.Short
            dtpFrom.Format = DateTimePickerFormat.Short
            dtpTo.Format = DateTimePickerFormat.Short
            dtpFrom.Value = CDate(Year(Now) & "/" & Month(Now) & "/01")
            dtpTo.Value = Now
            dtpFrom.Focus()
        ElseIf RepoCode = "PAYSALCATGLED" Or RepoCode = "PAYSALCATGFINSAL" Then
            optLand.Checked = True
            chkSeparate.Visible = False
            lblEnroll.Visible = False
            txtEnrollNo.Visible = False
            dtpFrom.Visible = False
            lblFrom.Visible = False
            lblTo.Text = "ON"
            lblShift.Visible = False
            txtShift.Visible = False
            dtpFrom.Format = DateTimePickerFormat.Short
            dtpTo.Format = DateTimePickerFormat.Custom
            dtpTo.CustomFormat = "MMM yyyy"
            dtpFrom.Enabled = False
            dtpFrom.Value = CDate(Year(Now) & "/" & Month(Now) & "/01")
            dtpTo.Value = Now
            dtpTo.Focus()
        ElseIf RepoCode = "PAYSALPAySLIP" Or RepoCode = "PAYSALOTPAY" Or RepoCode = "PAYSALDEPTLED" Or RepoCode = "PAYSALLABEL" Or RepoCode = "PAYSALCATGREGSIGN" Or RepoCode = "PAYEARNHEAD" Or RepoCode = "PAYDEDUHEAD" Then
            chkSeparate.Visible = False
            lblEnroll.Visible = False
            txtEnrollNo.Visible = False
            dtpFrom.Visible = False
            lblFrom.Visible = False
            lblTo.Text = "ON"
            lblShift.Visible = False
            txtShift.Visible = False
            dtpFrom.Format = DateTimePickerFormat.Short
            dtpTo.Format = DateTimePickerFormat.Custom
            dtpTo.CustomFormat = "MMM yyyy"
            dtpFrom.Enabled = False
            dtpFrom.Value = CDate(Year(Now) & "/" & Month(Now) & "/01")
            dtpTo.Value = Now
            dtpTo.Focus()
        ElseIf RepoCode = "PAYBANKSAL" Or RepoCode = "PAYCASHSAL" Then
            chkSeparate.Visible = False
            lblEnroll.Visible = False
            txtEnrollNo.Visible = False
            dtpFrom.Visible = False
            lblFrom.Visible = False
            lblTo.Text = "ON"
            lblShift.Visible = False
            txtShift.Visible = False
            lblDept.Visible = False
            txtDept.Visible = False
            dtpFrom.Format = DateTimePickerFormat.Short
            dtpTo.Format = DateTimePickerFormat.Custom
            dtpTo.CustomFormat = "MMM yyyy"
            dtpFrom.Enabled = False
            dtpFrom.Value = CDate(Year(Now) & "/" & Month(Now) & "/01")
            dtpTo.Value = Now
            dtpTo.Focus()
        ElseIf RepoCode = "MONHOURTOTHR" Or RepoCode = "MONHOURERLIN" Or RepoCode = "MONHOURBRKHR" Or RepoCode = "MONHOURERLOUT" Or RepoCode = "MONHOURLATEIN" Or RepoCode = "MONHOURLESSHR" Or RepoCode = "MONHOUROTHR" Or RepoCode = "MONHOURPERM" Or RepoCode = "MONHOUROVERALL" Then
            optLand.Checked = True
            chkSeparate.Visible = False
            lblEnroll.Visible = False
            txtEnrollNo.Visible = False
            dtpFrom.Visible = False
            lblFrom.Visible = False
            lblTo.Text = "ON"
            lblShift.Visible = False
            txtShift.Visible = False
            dtpFrom.Format = DateTimePickerFormat.Short
            dtpTo.Format = DateTimePickerFormat.Custom
            dtpTo.CustomFormat = "MMM yyyy"
            dtpFrom.Enabled = False
            dtpFrom.Value = CDate(Year(Now) & "/" & Month(Now) & "/01")
            dtpTo.Value = Now
            dtpTo.Focus()
        ElseIf RepoCode = "PFMONTHLY" Or RepoCode = "ESIMONTHLY" Or RepoCode = "PFFORM10" Or RepoCode = "PFFORM5" Then
            chkSeparate.Visible = False
            lblEnroll.Visible = False
            txtEnrollNo.Visible = False
            dtpFrom.Visible = False
            lblFrom.Visible = False
            lblTo.Text = "ON"
            lblShift.Visible = False
            txtShift.Visible = False
            lblCatg.Visible = False
            txtCatg.Visible = False
            lblDept.Visible = False
            txtDept.Visible = False
            dtpTo.Format = DateTimePickerFormat.Custom
            dtpTo.CustomFormat = "MMM yyyy"
            dtpFrom.Enabled = False
            dtpFrom.Value = CDate(Year(Now) & "/" & Month(Now) & "/01")
            dtpTo.Value = Now
            dtpTo.Focus()

        ElseIf RepoCode = "PFFORM3A" Or RepoCode = "PFFORM6A" Then
            chkSeparate.Visible = False
            dtpFrom.Visible = False
            lblFrom.Visible = False
            lblTo.Text = "YEAR"
            lblShift.Visible = False
            txtShift.Visible = False
            lblCatg.Visible = False
            txtCatg.Visible = False
            lblDept.Visible = False
            txtDept.Visible = False
            dtpFrom.Format = DateTimePickerFormat.Short
            dtpTo.Format = DateTimePickerFormat.Custom
            dtpTo.CustomFormat = "yyyy"
            dtpFrom.Enabled = False
            dtpFrom.Value = CDate(Year(Now) & "/" & Month(Now) & "/01")
            dtpTo.Value = Now
            dtpTo.Focus()
        ElseIf RepoCode = "MASBRANDETL" Or RepoCode = "MASDEPTDETL" Or RepoCode = "MASCATGDETL" Or RepoCode = "MASBANKDETL" Or RepoCode = "MASSHIFTDETL" Or RepoCode = "MASHOLYDETL" Or RepoCode = "EMPMASCURSAL" Then
            chkSeparate.Visible = False
            lblEnroll.Visible = False
            txtEnrollNo.Visible = False
            dtpFrom.Visible = False
            lblFrom.Visible = False
            If RepoCode = "MASHOLYDETL" Then
                lblTo.Text = "YEAR"
                dtpTo.Format = DateTimePickerFormat.Custom
                dtpTo.CustomFormat = "yyyy"
            Else
                lblTo.Visible = False
                dtpTo.Visible = False
            End If
            lblBran.Visible = False
            txtBranch.Visible = False
            lblCatg.Visible = False
            txtCatg.Visible = False
            lblShift.Visible = False
            txtShift.Visible = False
            lblDept.Visible = False
            txtDept.Visible = False
            dtpFrom.Enabled = False
            dtpFrom.Value = CDate(Year(Now) & "/" & Month(Now) & "/01")
            dtpTo.Value = Now
            dtpTo.Focus()
        ElseIf RepoCode = "EMPMASBIRTH" Then
            lblEnroll.Visible = False
            txtEnrollNo.Visible = False
            dtpFrom.Format = DateTimePickerFormat.Custom
            dtpTo.Format = DateTimePickerFormat.Custom
            dtpFrom.CustomFormat = "MMM"
            dtpTo.CustomFormat = "MMM"
            lblCatg.Visible = False
            txtCatg.Visible = False
            lblShift.Visible = False
            txtShift.Visible = False
            dtpFrom.Value = CDate(Year(Now) & "/" & Month(Now) & "/01")
            dtpTo.Value = Now
            dtpFrom.Focus()
        ElseIf RepoCode = "EMPMASDEPT" Then
            chkSeparate.Visible = False
            lblEnroll.Visible = False
            txtEnrollNo.Visible = False
            dtpFrom.Visible = False
            lblFrom.Visible = False
            lblTo.Visible = False
            dtpTo.Visible = False
            lblCatg.Visible = False
            txtCatg.Visible = False
            lblShift.Visible = False
            txtShift.Visible = False
            btnView.Focus()
        ElseIf RepoCode = "EMPMASCATG" Then
            chkSeparate.Visible = False
            lblEnroll.Visible = False
            txtEnrollNo.Visible = False
            dtpFrom.Visible = False
            lblFrom.Visible = False
            lblTo.Visible = False
            dtpTo.Visible = False
            lblDept.Visible = False
            txtDept.Visible = False
            lblShift.Visible = False
            txtShift.Visible = False
            btnView.Focus()
        ElseIf RepoCode = "EMPMASNAME" Or RepoCode = "EMPMASENROLL" Then
            chkSeparate.Visible = False
            lblEnroll.Visible = False
            txtEnrollNo.Visible = False
            dtpFrom.Visible = False
            lblFrom.Visible = False
            lblTo.Visible = False
            dtpTo.Visible = False
            lblShift.Visible = False
            txtShift.Visible = False
            btnView.Focus()
        ElseIf RepoCode = "EMPMASRESIGN" Then
            chkSeparate.Visible = False
            lblEnroll.Visible = False
            txtEnrollNo.Visible = False
            lblShift.Visible = False
            txtShift.Visible = False
            dtpFrom.Value = CDate(Year(Now) & "/" & Month(Now) & "/01")
            dtpTo.Value = Now
            dtpTo.Focus()
        ElseIf RepoCode = "EMPMASPHOTO" Then
            chkSeparate.Visible = False
            dtpFrom.Visible = False
            lblFrom.Visible = False
            lblTo.Visible = False
            dtpTo.Visible = False
            lblShift.Visible = False
            txtShift.Visible = False
            btnView.Focus()
        ElseIf RepoCode = "HANDLOANDATE" Or RepoCode = "HANDLOANDATEABS" Or RepoCode = "HANDLOANEMPL" Or RepoCode = "HANDLOANEMPLABS" Then
            If RepoCode = "HANDLOANDATE" Or RepoCode = "HANDLOANDATEABS" Then
                lblEnroll.Visible = False
                txtEnrollNo.Visible = False
            End If
            dtpFrom.Format = DateTimePickerFormat.Short
            dtpTo.Format = DateTimePickerFormat.Short
            dtpFrom.Format = DateTimePickerFormat.Short
            dtpTo.Format = DateTimePickerFormat.Short
            dtpFrom.Value = CDate(Year(Now) & "/" & Month(Now) & "/01")
            dtpTo.Value = Now
            dtpFrom.Focus()
        ElseIf RepoCode = "HANDLOANPEND" Or RepoCode = "HANDLOANPENDABS" Then
            dtpFrom.Visible = False
            lblFrom.Visible = False
            lblTo.Visible = False
            dtpTo.Visible = False
            lblEnroll.Visible = False
            txtEnrollNo.Visible = False
            chkSeparate.Visible = False
            btnView.Focus()
        End If
    End Sub
End Class