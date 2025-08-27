Class frmTrnShiftPlanning
    Dim TbShiftPlanDetl As DataTable
    Dim TbShiftDetl As DataTable
    Dim Rws As DataRow
    Dim Row1 As DataRow
    Dim dRow As DataRow
    Dim SeekRow() As DataRow
    Dim FromMon, ToMon As Date
    Dim CurYear, CurMon As String
    Dim SfChg, RotChg, TmpSf As String
    Dim MaxSf, TmpMon As String
    Dim CpyChr, CpyName As String
    Dim Sb, Bb, Kb, MnMn, YrYr As Integer
    Dim Xb, Yb, Zb, ChgDay As Integer
    Dim ColWid, MaxCol, DiffCol As Integer
    Dim txtBox As TextBox = Nothing
    Dim TestText As String
    Dim AddItemText As String
    Dim AtSfFlg As Boolean
    Dim RtAutoDt As Date
    Dim AutoCol As Integer
    Dim AliCol, CodCol As String
    Dim AliceNameCommon As String
    Dim DeptFlg, ShiftFlg, BrnFlg As Boolean
    Dim QryFilter As String
    Dim AutoRow As Integer
    Dim EmpCd As String


    Private Sub frmSetupBank_Deactivate(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Deactivate
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, False, False, False, False, False, False, False)
        Mode = ""
        MDI.ToolStripLabel1.Text = ""
        MDI.ToolStripLabel3.Text = ""
        MDI.MenuStrip.Visible = True
        MDI.Refresh()
    End Sub


    Public Sub pprNew()
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, True, True, False, False, False, False, False)
        MDI.ToolStripLabel3.Text = "NEW"
    End Sub

    Public Sub pprModify()
        Call pprReset()
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, True, True, False, False, False, False, False)
        MDI.ToolStripLabel3.Text = "MODIFY"
        TbShiftPlanDetl.Clear()
        grdShiftPlan.Refresh()
        Panel1.Enabled = True
        cmbYear.Enabled = True
        cmbYear.Items.Clear()
        gsSql = "select distinct cRtYear, cRtMon from BbAtten..PrRotShift order by cRtYear desc, cRtMon desc "
        Dim gDataSetRotSf As New DataSet
        Call DataSet_Filling(gDataSetRotSf, gsSql)
        If gDataSetRotSf.Tables(0).Rows.Count > 0 Then
            If gDataSetRotSf.Tables(0).Rows(0).Item("cRtMon") < "12" Then
                cmbYear.Items.Add((glbMonth((Val(gDataSetRotSf.Tables(0).Rows(0).Item("cRtMon")) + 1), 2)) & " ~ " & gDataSetRotSf.Tables(0).Rows(0).Item("cRtYear"))
            Else
                cmbYear.Items.Add((glbMonth(1, 2)) & " ~ " & (Val(gDataSetRotSf.Tables(0).Rows(0).Item("cRtYear")) + 1))
            End If
            For Each dtRow As DataRow In gDataSetRotSf.Tables(0).Rows
                cmbYear.Items.Add((glbMonth(Val(dtRow("cRtMon")), 2)) & " ~ " & dtRow("cRtYear"))
            Next
        Else
            YrYr = Year(gdProcessDate)
            For SbCnt = 1 To 12
                cmbYear.Items.Add(glbMonth(SbCnt, 2) & " ~ " & YrYr)
            Next
        End If
        TbShiftPlanDetl.DefaultView.RowFilter = Nothing
        cmbYear.Focus()
    End Sub

    Public Sub pprDelete()
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, True, True, False, False, False, False, False)
        MDI.ToolStripLabel3.Text = "DELETE"
    End Sub

    Public Sub pprSave()

        If Mode = "ADD" Or Mode = "MOD" Then
            TbShiftPlanDetl.DefaultView.RowFilter = Nothing
            grdShiftPlan.Refresh()
            If cmbYear.SelectedIndex = -1 Then MsgBox("Should be Select Year & Month... ") : Exit Sub
        End If

        If Mode = "ADD" Or Mode = "MOD" Then
            If Mode = "MOD" Then
                For SbCnt = 0 To grdShiftPlan.Rows.Count - 1
                    If grdShiftPlan.Rows(SbCnt).Cells("D01").Value.ToString.Trim <> "" Then
                        gsSql = "delete BbAtten..PrRotShift where cDivCode = '" & DivCode & "' and cRtYear = '" & CurYear & "' and cRtMon = '" & CurMon _
                                & "' and cEmpCode = '" & Trim(grdShiftPlan.Rows(SbCnt).Cells("ECode").Value) & "' "
                        LineDeleteAdapeter(gsSql)
                    End If
                Next
            End If
            For Each CrRow As DataRow In TbShiftPlanDetl.Rows
                If CrRow("D01").ToString.Trim <> "" Then
                    gsSql = "insert into BbAtten..PrRotShift(cDivCode, cRtYear, cRtMon, cEmpCode, cD01, cD02, cD03, cD04, cD05, cD06, cD07, cD08, " _
                            & "cD09, cD10, cD11, cD12, cD13, cD14, cD15, cD16, cD17, cD18, cD19, cD20, cD21, cD22, cD23, cD24, cD25, cD26, cD27, " _
                            & "cD28, cD29, cD30, cD31) values('" & DivCode & "','" & CurYear & "','" & CurMon & "','" & CrRow("ECode").ToString.Trim
                    For SbCnt = 1 To 31
                        gsSql = gsSql & "','" & CrRow("C" & Strings.Right("0" & SbCnt, 2)).ToString.Trim
                    Next
                    gsSql = gsSql & "') "
                    LineInsertAdapeter(gsSql)
                End If
            Next
            If Mode = "ADD" Then
                Call MsgFlash("Record(s) Sussessfully Inserted", Me)
            Else
                Call MsgFlash("Record(s) Sussessfully Updated", Me)
            End If
        ElseIf Mode = "DEL" Then
            If MsgBox("Do you want to delete?", vbYesNo) = vbYes Then
                If MsgBox("It is not possible to retrieve the deleted data in future." & vbNewLine & "Are you sure do you want to continue?", vbYesNo) = vbYes Then
                    If Mode = "DEL" Then
                        For SbCnt = 0 To grdShiftPlan.Rows.Count - 1
                            gsSql = "delete BbAtten..PrRotShift where cDivCode = '" & DivCode & "' and cRtYear = '" _
                                    & CurYear & "' and cRtMon = '" & CurMon & "' "
                            LineDeleteAdapeter(gsSql)
                        Next
                    End If
                    Call MsgFlash("Record(s) Sussessfully Deleted", Me)
                Else
                    MsgBox("Deletion Aborted ...")
                End If
            Else
                MsgBox("Deletion Aborted ...")
            End If
        End If
    End Sub

    Public Sub pprReset()
        Call Frm_Clear(Me)
        Call Mdi_ToolBar_Ctrl(False, True, False, False, False, False, True, False, False, False, False, False)
        MDI.ToolStripLabel3.Text = ""
        TbShiftPlanDetl.Clear()
        grdShiftPlan.Refresh()
        Panel1.Enabled = False
        Panel1.Enabled = False
        grdShiftPlan.Columns("PreMonDay").HeaderText = "00"
        TbShiftPlanDetl.DefaultView.RowFilter = Nothing
        txtBranch.Text = "ALL"
        txtDept.Text = "ALL"
        txtShift.Text = "ALL"
        txtBranch.ReadOnly = True
        txtDept.ReadOnly = True
        txtShift.ReadOnly = True
        PanelWait.Visible = False
        PanelWait.BackColor = Color.RoyalBlue
        LabelWait.ForeColor = Color.White
        lblEmpName.ForeColor = Color.White
    End Sub

    Public Sub pprFind()
        'MDI.lblmode = "Search"
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, False, True, False, False, False, False, False)
        MDI.ToolStripLabel3.Text = "FIND"
    End Sub

    Public Sub pprNavi(ByVal pos As String)
        'MDI.ToolStripLabel3.Text = "NAVIGATE"
        'Select Case pos
        '    Case "FIRST"
        '        If rsnavi.RecordCount > 0 Then
        '            rsnavi.MoveFirst()
        '            Call Retrieve_Detail(rsnavi(0).Value, rsnavi(1).Value, rsnavi(2).Value)
        '        End If
        '    Case "PREVIOUS"
        '        If rsnavi.RecordCount > 0 Then
        '            rsnavi.MovePrevious()
        '            If Not rsnavi.BOF Then
        '                Call Retrieve_Detail(rsnavi(0).Value, rsnavi(1).Value, rsnavi(2).Value)
        '            Else
        '                rsnavi.MoveNext()
        '                Call Retrieve_Detail(rsnavi(0).Value, rsnavi(1).Value, rsnavi(2).Value)
        '                MsgBox("First Record Reached..", vbInformation)
        '            End If
        '        End If
        '    Case "NEXT"
        '        If rsnavi.RecordCount > 0 Then
        '            rsnavi.MoveNext()
        '            If Not rsnavi.EOF Then
        '                Call Retrieve_Detail(rsnavi(0).Value, rsnavi(1).Value, rsnavi(2).Value)
        '            Else
        '                rsnavi.MovePrevious()
        '                Call Retrieve_Detail(rsnavi(0).Value, rsnavi(1).Value, rsnavi(2).Value)
        '                MsgBox("Last Record Reached..", vbInformation)
        '            End If
        '        End If
        '    Case "LAST"
        '        If rsnavi.RecordCount > 0 Then
        '            rsnavi.MoveLast()
        '            Call Retrieve_Detail(rsnavi(0).Value, rsnavi(1).Value, rsnavi(2).Value)
        '        End If
        'End Select
    End Sub

    Public Sub GridStru()
        'SHIFT DETL
        TbShiftDetl = New DataTable("Shift")
        TbShiftDetl.Columns.Add(New DataColumn("SfCode", GetType(String)))
        TbShiftDetl.Columns.Add(New DataColumn("SfAlice", GetType(String)))

        'SHIFT PLANNING
        TbShiftPlanDetl = New DataTable("RotationShift")
        TbShiftPlanDetl.Columns.Add(New DataColumn("Enroll", GetType(String)))
        TbShiftPlanDetl.Columns.Add(New DataColumn("EName", GetType(String)))
        TbShiftPlanDetl.Columns.Add(New DataColumn("Dept", GetType(String)))
        TbShiftPlanDetl.Columns.Add(New DataColumn("PreMonDay", GetType(String)))
        For SbCnt = 1 To 31
            TbShiftPlanDetl.Columns.Add(New DataColumn(("D" & Strings.Right("0" & SbCnt, 2)), GetType(String)))
        Next
        For SbCnt = 1 To 31
            TbShiftPlanDetl.Columns.Add(New DataColumn(("C" & Strings.Right("0" & SbCnt, 2)), GetType(String)))
        Next
        TbShiftPlanDetl.Columns.Add(New DataColumn("ECode", GetType(String)))
        TbShiftPlanDetl.Columns.Add(New DataColumn("WeekOff", GetType(Single)))
        TbShiftPlanDetl.Columns.Add(New DataColumn("RealShift", GetType(String)))
        TbShiftPlanDetl.Columns.Add(New DataColumn("RealMode", GetType(String)))
        TbShiftPlanDetl.Columns.Add(New DataColumn("NoOfShift", GetType(Single)))
        TbShiftPlanDetl.Columns.Add(New DataColumn("BranName", GetType(String)))
        TbShiftPlanDetl.Columns.Add(New DataColumn("ShfName", GetType(String)))
        TbShiftPlanDetl.Columns.Add(New DataColumn("WkOffName", GetType(String)))
        TbShiftPlanDetl.Columns.Add(New DataColumn("WkOffCount", GetType(Single)))
        TbShiftPlanDetl.Columns.Add(New DataColumn("MonthDays", GetType(Single)))
        grdShiftPlan.DataSource = TbShiftPlanDetl
        grdShiftPlan.Refresh()
        Call Grid_Coloum(grdShiftPlan, True, True, 16, 16, "Enroll", "Card No.", 60, "", 0)
        Call Grid_Coloum(grdShiftPlan, True, True, 16, 16, "EName", "Employee Name", 180, "", 0)
        Call Grid_Coloum(grdShiftPlan, True, True, 16, 16, "Dept", "Dept.", 120, "", 0)
        Call Grid_Coloum(grdShiftPlan, True, True, 16, 16, "PreMonDay", "30", 0, "", 0)
        Call Grid_Coloum(grdShiftPlan, True, False, 16, 16, "ECode", "cEmpCode", 0, "", 0)
        Call Grid_Coloum(grdShiftPlan, True, False, 16, 16, "WeekOff", "nWeekOff", 0, "", 0)
        Call Grid_Coloum(grdShiftPlan, True, False, 16, 16, "RealShift", "cGenCode", 60, "", 0)
        Call Grid_Coloum(grdShiftPlan, True, False, 16, 16, "RealMode", "NEW/MOD", 60, "", 0)
        Call Grid_Coloum(grdShiftPlan, True, False, 16, 16, "NoOfShift", "ABOVE 1 SHIFT", 60, "", 0)
        Call Grid_Coloum(grdShiftPlan, True, True, 16, 16, "BranName", "Bran Name", 180, "", 0)
        Call Grid_Coloum(grdShiftPlan, True, True, 16, 16, "ShfName", "Shift Group", 180, "", 0)
        Call Grid_Coloum(grdShiftPlan, True, True, 16, 16, "WkOffName", "Week Off Name", 80, "", 0)
        Call Grid_Coloum(grdShiftPlan, True, True, 16, 16, "WkOffCount", "Week Off Days", 80, "", 0)
        Call Grid_Coloum(grdShiftPlan, True, True, 16, 16, "MonthDays", "Working Dyas", 80, "", 0)
        For SbCnt = 1 To 31
            Call Grid_Coloum(grdShiftPlan, True, True, 32, 32, ("D" & Strings.Right("0" & SbCnt, 2)), Strings.Right("0" & SbCnt, 2), 60, "", 0)
            Call Grid_Coloum(grdShiftPlan, True, False, 16, 16, ("C" & Strings.Right("0" & SbCnt, 2)), Strings.Right("0" & SbCnt, 2), 0, "", 0)
        Next
        grdShiftPlan.Columns("Dept").Frozen = True

        'BRANCH TABLE
        ContFindBran.Items.Clear()
        ContFindBran.Items.Add("ALL")
        ContFindBran.Items(0).Tag = "ALL"
        gsSql = "select * from BbPAGen..PrBranMas where cBranCode <> 'A0' order by cBranName "
        Sb = 1
        Dim gDataSetBran As New DataSet
        Call DataSet_Filling(gDataSetBran, gsSql)
        For Each dtRow As DataRow In gDataSetBran.Tables(0).Rows
            ContFindBran.Items.Add(dtRow("cBranName"))
            ContFindBran.Items(Sb).Tag = dtRow("cBranCode")
            Sb += 1
        Next

        'DEPARTMENT
        ContFindDept.Items.Clear()
        ContFindDept.Items.Add("ALL")
        ContFindDept.Items(0).Tag = "ALL"
        gsSql = "select * from BbPAGen..PrDeptMas where cDeptCode <> 'A0' order by cDeptAbbr "
        Sb = 1
        Dim gDataSetDept As New DataSet
        Call DataSet_Filling(gDataSetDept, gsSql)
        For Each dtRow As DataRow In gDataSetDept.Tables(0).Rows
            ContFindDept.Items.Add(dtRow("cDeptAbbr"))
            ContFindDept.Items(Sb).Tag = dtRow("cDeptCode")
            Sb += 1
        Next

        'SHIFT TABLE  
        TbShiftDetl.Clear()
        ContOverAllShift.Items.Clear()
        ContShift.Items.Clear()
        ContShift.Items.Add("ALL")
        ContShift.Items(0).Tag = "ALL"
        gsSql = "select * from BbAtten..PrShiftMas order by cShiftName, cAlice "
        Sb = 1

        Dim gDataSetShift As New DataSet
        Call DataSet_Filling(gDataSetShift, gsSql)
        For Each dtRow As DataRow In gDataSetShift.Tables(0).Rows
            If Strings.Right(dtRow("cShift"), 1) = "A" Then
                ContShift.Items.Add(dtRow("cAlice") & " [" & dtRow("cShiftName").ToString.Trim & "]")
                ContShift.Items(ContShift.Items.Count - 1).Tag = dtRow("cShift")
            End If
            dRow = TbShiftDetl.NewRow
            dRow("SfCode") = dtRow("cShift")
            dRow("SfAlice") = dtRow("cAlice")
            TbShiftDetl.Rows.Add(dRow)
            Sb = Sb + 1
            AddItemText = dtRow("cAlice") & "  [" & dtRow("cShiftName") & " {" & Strings.Left(dtRow("cStTime"), 5) & " To " & Strings.Left(dtRow("cEdTime"), 5) & "}]"
            ContOverAllShift.Items.Add(AddItemText)
            ContOverAllShift.Items(ContOverAllShift.Items.Count - 1).Name = dtRow("cShift").ToString.Trim
            ContOverAllShift.Items(ContOverAllShift.Items.Count - 1).ForeColor = Color.Green
        Next
        ContOverAllShift.Items.Add("ADD - WEEKLY OFF")
        ContOverAllShift.Items(ContOverAllShift.Items.Count - 1).Name = "ZZZ"
        ContOverAllShift.Items(ContOverAllShift.Items.Count - 1).ForeColor = Color.Red
        ContOverAllShift.Items.Add("REMOVE - WEEKLY OFF")
        ContOverAllShift.Items(ContOverAllShift.Items.Count - 1).Name = "ZZY"
        ContOverAllShift.Items(ContOverAllShift.Items.Count - 1).ForeColor = Color.Red


        'PARAMETER TABLE
        gsSql = "select * from BbAtten..PrAttParam where cDivCode = '" & DivCode & "' "
        Dim gDataSetParam As New DataSet
        Call DataSet_Filling(gDataSetParam, gsSql)
        If gDataSetParam.Tables(0).Rows.Count > 0 Then
            If Not IsDBNull(gDataSetParam.Tables(0).Rows(0).Item("cSfChgType")) Then
                SfChg = gDataSetParam.Tables(0).Rows(0).Item("cSfChgType")
                RotChg = gDataSetParam.Tables(0).Rows(0).Item("cSfRotType")
                ChgDay = gDataSetParam.Tables(0).Rows(0).Item("nSfWeekDay")
            End If
        End If
    End Sub

    Private Sub frmSetupBank_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Me.MdiParent = MDI
        MDI.ToolStripLabel1.Text = "SHIFT PLANNING"
        MDI.ToolStripLabel3.Text = ""
        MDI.MenuStrip.Visible = False
        Me.Dock = DockStyle.Fill
        MDI.Refresh()
        SfChg = ""
        RotChg = ""
        Call GridStru()
        Call pprReset()
    End Sub

    Private Sub cmbYear_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles cmbYear.KeyDown
        If e.KeyCode = 13 Then
            If cmbYear.SelectedIndex > -1 Then
                CurYear = Trim(Fun_GetString(cmbYear.Text, 2, " ~ "))
                TmpMon = Trim(Fun_GetString(cmbYear.Text, 1, " ~ "))
                For SbCnt = 1 To 12
                    If glbMonth(SbCnt, 2) = TmpMon Then
                        CurMon = glbMonth(SbCnt, 1)
                        Exit For
                    End If
                Next
                FromMon = CDate(CurYear & "/" & CurMon & "/01")
                ToMon = FromMon.AddMonths(1)
                ToMon = ToMon.AddDays(-1)
                If Mode = "MOD" Then
                    Call Retrieve_Detail(Trim(CurYear), Trim(CurMon))
                    Call Header_WeekDay()
                End If
            Else
                SendKeys.Send("{TAB}")
            End If
        End If
    End Sub

    Public Sub pprPlus()
        'If grdSf.Rows.Count > 0 And grdSf.Columns.Count > 5 Then
        '    If grdSf.CurrentCell.RowIndex < grdSf.Rows.Count - 1 Then
        '        grdSf.Rows.Add()
        '    Else
        '        grdSf.CurrentCell = grdSf.Rows(0).Cells(0)
        '    End If
        '    grdSf.CurrentCell = grdSf.CurrentRow.Cells(5)
        '    grdSf.Enabled = True
        'End If
    End Sub

    Public Sub pprMinus()
        'If grdSf.Rows.Count > 1 And grdSf.Columns.Count > 5 Then
        '    If grdSf.CurrentCell.RowIndex > 0 Then
        '        grdSf.Rows.Remove(grdSf.CurrentRow)
        '    Else
        '        grdSf.RowCount = grdSf.RowCount - 1
        '    End If
        '    grdSf.CurrentCell = grdSf.CurrentRow.Cells(5)
        '    grdSf.Enabled = True
        'End If
    End Sub

    Public Sub Retrieve_Detail(ByVal YrYr As String, ByVal MonMon As String)
        PanelWait.BackColor = Color.RoyalBlue
        LabelWait.ForeColor = Color.White
        lblEmpName.ForeColor = Color.White
        tmpMode = Mode
        Mode = ""
        CurYear = YrYr
        CurMon = MonMon
        cmbYear.Enabled = False
        RtAutoDt = CDate((CurYear.Trim & "/" & CurMon & "/" & "01"))
        RtAutoDt = RtAutoDt.AddDays(-1)
        grdShiftPlan.Columns("PreMonDay").Width = 30
        grdShiftPlan.Columns("PreMonDay").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        grdShiftPlan.Columns("PreMonDay").Visible = True
        grdShiftPlan.Columns("PreMonDay").ReadOnly = True
        grdShiftPlan.Columns("PreMonDay").HeaderText = RtAutoDt.Day
        RtAutoDt = RtAutoDt.AddDays(1)

        gsSql = "exec BbAtten..sp_ShiftPlan '" & YrYr & "' ,'" & MonMon & "' "
        Dim gDataSetRetv As New DataSet
        Call DataSet_Filling(gDataSetRetv, gsSql)
        For Each DtRw As DataRow In gDataSetRetv.Tables(0).Rows
            Rws = TbShiftPlanDetl.NewRow()
            Rws.Item("Enroll") = Val(DtRw("cCardNo"))
            Rws.Item("EName") = DtRw("cEmpName")
            Rws.Item("Dept") = DtRw("cDeptAbbr")
            Rws.Item("ECode") = DtRw("cEmpCode")
            Rws.Item("WeekOff") = DtRw("nWeekOff")
            Rws.Item("PreMonDay") = DtRw("cPreAlice")
            Rws.Item("D01") = DtRw("cD01")
            Rws.Item("D02") = DtRw("cD02")
            Rws.Item("D03") = DtRw("cD03")
            Rws.Item("D04") = DtRw("cD04")
            Rws.Item("D05") = DtRw("cD05")
            Rws.Item("D06") = DtRw("cD06")
            Rws.Item("D07") = DtRw("cD07")
            Rws.Item("D08") = DtRw("cD08")
            Rws.Item("D09") = DtRw("cD09")
            Rws.Item("D10") = DtRw("cD10")
            Rws.Item("D11") = DtRw("cD11")
            Rws.Item("D12") = DtRw("cD12")
            Rws.Item("D13") = DtRw("cD13")
            Rws.Item("D14") = DtRw("cD14")
            Rws.Item("D15") = DtRw("cD15")
            Rws.Item("D16") = DtRw("cD16")
            Rws.Item("D17") = DtRw("cD17")
            Rws.Item("D18") = DtRw("cD18")
            Rws.Item("D19") = DtRw("cD19")
            Rws.Item("D20") = DtRw("cD20")
            Rws.Item("D21") = DtRw("cD21")
            Rws.Item("D22") = DtRw("cD22")
            Rws.Item("D23") = DtRw("cD23")
            Rws.Item("D24") = DtRw("cD24")
            Rws.Item("D25") = DtRw("cD25")
            Rws.Item("D26") = DtRw("cD26")
            Rws.Item("D27") = DtRw("cD27")
            Rws.Item("D28") = DtRw("cD28")
            Rws.Item("D29") = DtRw("cD29")
            Rws.Item("D30") = DtRw("cD30")
            Rws.Item("D31") = DtRw("cD31")
            Rws.Item("C01") = DtRw("cC01")
            Rws.Item("C02") = DtRw("cC02")
            Rws.Item("C03") = DtRw("cC03")
            Rws.Item("C04") = DtRw("cC04")
            Rws.Item("C05") = DtRw("cC05")
            Rws.Item("C06") = DtRw("cC06")
            Rws.Item("C07") = DtRw("cC07")
            Rws.Item("C08") = DtRw("cC08")
            Rws.Item("C09") = DtRw("cC09")
            Rws.Item("C10") = DtRw("cC10")
            Rws.Item("C11") = DtRw("cC11")
            Rws.Item("C12") = DtRw("cC12")
            Rws.Item("C13") = DtRw("cC13")
            Rws.Item("C14") = DtRw("cC14")
            Rws.Item("C15") = DtRw("cC15")
            Rws.Item("C16") = DtRw("cC16")
            Rws.Item("C17") = DtRw("cC17")
            Rws.Item("C18") = DtRw("cC18")
            Rws.Item("C19") = DtRw("cC19")
            Rws.Item("C20") = DtRw("cC20")
            Rws.Item("C21") = DtRw("cC21")
            Rws.Item("C22") = DtRw("cC22")
            Rws.Item("C23") = DtRw("cC23")
            Rws.Item("C24") = DtRw("cC24")
            Rws.Item("C25") = DtRw("cC25")
            Rws.Item("C26") = DtRw("cC26")
            Rws.Item("C27") = DtRw("cC27")
            Rws.Item("C28") = DtRw("cC28")
            Rws.Item("C29") = DtRw("cC29")
            Rws.Item("C30") = DtRw("cC30")
            Rws.Item("C31") = DtRw("cC31")
            Rws.Item("RealShift") = DtRw("cGenCode")
            Rws.Item("RealMode") = DtRw("cMode")
            Rws.Item("NoOfShift") = DtRw("nNofShift")
            Rws.Item("BranName") = DtRw("cBranName")
            Rws.Item("ShfName") = DtRw("cAlice") & " [" & DtRw("cShiftName").ToString.Trim & "]"
            If DtRw("nWeekOff") <= 0 Then
                Rws.Item("WkOffName") = "Not Applicable"
            Else
                Rws.Item("WkOffName") = glbWeek(DtRw("nWeekOff"))
            End If
            Rws.Item("WkOffCount") = DtRw("nNoOfWeekOff")
            Rws.Item("MonthDays") = DtRw("nSalMonthDays")
            TbShiftPlanDetl.Rows.Add(Rws)
        Next
        Mode = tmpMode
        grdShiftPlan.Columns("Enroll").AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
        grdShiftPlan.Columns("EName").AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
        grdShiftPlan.Columns("Dept").AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
        grdShiftPlan.Columns("PreMonDay").AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
        grdShiftPlan.Columns("BranName").AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
        grdShiftPlan.Columns("ShfName").AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
        For SbCnt = 1 To 31
            grdShiftPlan.Columns("D" & Strings.Right("0" & SbCnt, 2)).AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
        Next
        For SbCnt = 0 To grdShiftPlan.Rows.Count - 1
            If grdShiftPlan.Rows(SbCnt).Cells("RealMode").Value.ToString.Trim = "N" And Val(grdShiftPlan.Rows(SbCnt).Cells("NoOfShift").Value) > 1 Then
                grdShiftPlan.Rows(SbCnt).Cells("EName").Selected = True
            End If
        Next
        If grdShiftPlan.SelectedCells(0).ColumnIndex = 1 And grdShiftPlan.SelectedCells(0).ColumnIndex = grdShiftPlan.SelectedCells(grdShiftPlan.SelectedCells.Count - 1).ColumnIndex Then
            For BbCnt = 0 To grdShiftPlan.SelectedCells.Count - 1
                Call AutoShiftFill(grdShiftPlan.SelectedCells(BbCnt).RowIndex)
            Next
        End If
        grdShiftPlan.ClearSelection()
    End Sub

    Private Sub ContextMenuStrip1_Closed(ByVal sender As Object, ByVal e As System.Windows.Forms.ToolStripDropDownClosedEventArgs) Handles ContOverAllShift.Closed
        grdShiftPlan.ContextMenuStrip = Nothing
        For SbCnt = 0 To ContOverAllShift.Items.Count - 1
            If ContOverAllShift.Items(SbCnt).Name = TestText Then
                CpyChr = Alice_Name(TestText)
                CpyName = Fun_GetString(ContOverAllShift.Items(SbCnt).Text, 1, " ~ ")
                If TestText = "ZZZ" Then
                    For BbCnt = 0 To grdShiftPlan.SelectedCells.Count - 1
                        If grdShiftPlan.SelectedCells(BbCnt).ColumnIndex > 3 And grdShiftPlan.SelectedCells(BbCnt).ColumnIndex < 35 Then
                            If grdShiftPlan.Rows(grdShiftPlan.SelectedCells(BbCnt).RowIndex).Cells("WeekOff").Value = 0 Then
                                If Strings.Right(grdShiftPlan.SelectedCells(BbCnt).Value.ToString.Trim, 3) <> "/WK" Then
                                    grdShiftPlan.SelectedCells(BbCnt).Value = grdShiftPlan.SelectedCells(BbCnt).Value & " /WK"
                                    grdShiftPlan.Rows(grdShiftPlan.SelectedCells(BbCnt).RowIndex).Cells("WkOffCount").Value = Val(grdShiftPlan.Rows(grdShiftPlan.SelectedCells(BbCnt).RowIndex).Cells("WkOffCount").Value) + 1
                                    Try
                                        FromMon = CDate(CurYear & "/" & CurMon & "/" & Strings.Right("0" & (grdShiftPlan.SelectedCells(BbCnt).ColumnIndex - 3), 2))
                                        gsSql = "Insert Into BbAtten..PrManWeekOff(cEmpCode, lWkOffDate) values('" _
                                                & grdShiftPlan.Rows(grdShiftPlan.SelectedCells(BbCnt).RowIndex).Cells("ECode").Value _
                                                & "','" & Format(FromMon, "yyyy/MM/dd") & "')"
                                        LineInsertAdapeter(gsSql)
                                    Catch ex As Exception
                                        'asdf
                                    End Try
                                End If
                            End If
                        End If
                    Next
                ElseIf TestText = "ZZY" Then
                    For BbCnt = 0 To grdShiftPlan.SelectedCells.Count - 1
                        If grdShiftPlan.SelectedCells(BbCnt).ColumnIndex > 3 And grdShiftPlan.SelectedCells(BbCnt).ColumnIndex < 35 Then
                            If grdShiftPlan.Rows(grdShiftPlan.SelectedCells(BbCnt).RowIndex).Cells("WeekOff").Value = 0 Then
                                If Strings.Right(grdShiftPlan.SelectedCells(BbCnt).Value.ToString.Trim, 3) = "/WK" Then
                                    grdShiftPlan.SelectedCells(BbCnt).Value = Strings.Left(grdShiftPlan.SelectedCells(BbCnt).Value, Strings.Len(grdShiftPlan.SelectedCells(BbCnt).Value) - 3)
                                    grdShiftPlan.Rows(grdShiftPlan.SelectedCells(BbCnt).RowIndex).Cells("WkOffCount").Value = Val(grdShiftPlan.Rows(grdShiftPlan.SelectedCells(BbCnt).RowIndex).Cells("WkOffCount").Value) - 1
                                    Try
                                        FromMon = CDate(CurYear & "/" & CurMon & "/" & Strings.Right("0" & (grdShiftPlan.SelectedCells(BbCnt).ColumnIndex - 3), 2))
                                        gsSql = "Delete from BbAtten..PrManWeekOff where cEmpCode = '" & grdShiftPlan.Rows(grdShiftPlan.SelectedCells(BbCnt).RowIndex).Cells("ECode").Value _
                                                & "' and lWkOffDate = '" & Format(FromMon, "yyyy/MM/dd") & "'"
                                        LineDeleteAdapeter(gsSql)
                                    Catch ex As Exception
                                        'asdf
                                    End Try
                                End If
                            End If
                        End If
                    Next
                Else
                    For BbCnt = 0 To grdShiftPlan.SelectedCells.Count - 1
                        If grdShiftPlan.SelectedCells(BbCnt).ColumnIndex > 3 And grdShiftPlan.SelectedCells(BbCnt).ColumnIndex < 35 Then
                            grdShiftPlan.Rows(grdShiftPlan.SelectedCells(BbCnt).RowIndex).Cells(grdShiftPlan.SelectedCells(BbCnt).ColumnIndex + 31).Value = TestText
                            If Strings.Right(grdShiftPlan.SelectedCells(BbCnt).Value.ToString.Trim, 3) = "/WK" Then
                                grdShiftPlan.SelectedCells(BbCnt).Value = CpyChr & " /WK"
                            Else
                                grdShiftPlan.SelectedCells(BbCnt).Value = CpyChr
                            End If
                            grdShiftPlan.SelectedCells(BbCnt).ToolTipText = CpyName
                        End If
                    Next
                End If
            End If
        Next
    End Sub

    Private Sub ContextMenuStrip1_ItemClicked(ByVal sender As Object, ByVal e As System.Windows.Forms.ToolStripItemClickedEventArgs) Handles ContOverAllShift.ItemClicked
        TestText = e.ClickedItem.Name
    End Sub

    Private Sub grdSf_CellEnter(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles grdShiftPlan.CellEnter
        If Mode = "ADD" Or Mode = "MOD" Then
            If grdShiftPlan.CurrentCell.ColumnIndex > 3 And grdShiftPlan.CurrentCell.ColumnIndex <= 34 Then
                grdShiftPlan.ContextMenuStrip = ContOverAllShift
            ElseIf grdShiftPlan.CurrentCell.ColumnIndex = 1 Then
                grdShiftPlan.ContextMenuStrip = ContAutoShift
            Else
                grdShiftPlan.ContextMenuStrip = Nothing
            End If
        End If
    End Sub

    Private Function Alice_Name(ByVal SfSfCode As String) As String
        SeekRow = TbShiftDetl.Select("SfCode = '" & SfSfCode & "'")
        If SeekRow.Length > 0 Then
            Alice_Name = SeekRow(0).Item("SfAlice")
        Else
            Alice_Name = "A"
        End If
    End Function

    Private Sub CancelMenu_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CancelMenu.Click
        If PanelWait.Visible Then
            MessageBox.Show("Current Process Not Completed...")
            Exit Sub
        End If
        grdShiftPlan.ContextMenuStrip = Nothing
    End Sub

    Private Sub AutoAssignShift_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AutoAssignShift.Click
        If PanelWait.Visible Then
            MessageBox.Show("Current Process Not Completed...")
            Exit Sub
        End If
        If Mode = "ADD" Or Mode = "MOD" Then
            If grdShiftPlan.SelectedCells(0).ColumnIndex = 1 And grdShiftPlan.SelectedCells(0).ColumnIndex = grdShiftPlan.SelectedCells(grdShiftPlan.SelectedCells.Count - 1).ColumnIndex Then
                For BbCnt = 0 To grdShiftPlan.SelectedCells.Count - 1
                    Call AutoShiftFill(grdShiftPlan.SelectedCells(BbCnt).RowIndex)
                Next
            End If
            grdShiftPlan.ClearSelection()
        End If
    End Sub

    Private Sub AutoShiftFill(ByVal SelRowIndex As Integer)
        If IsDBNull(grdShiftPlan.Rows(SelRowIndex).Cells("D01").Value) Then grdShiftPlan.Rows(SelRowIndex).Cells("D01").Value = ""
        If grdShiftPlan.Rows(SelRowIndex).Cells("D01").Value.ToString.Trim = "" Then
            grdShiftPlan.Rows(SelRowIndex).Cells("D01").Value = Alice_Name(grdShiftPlan.Rows(SelRowIndex).Cells("RealShift").Value.ToString.Trim)
            grdShiftPlan.Rows(SelRowIndex).Cells("C01").Value = grdShiftPlan.Rows(SelRowIndex).Cells("RealShift").Value.ToString.Trim
        End If
        AtSfFlg = True
        AutoRow = 0
        gsSql = "select * from BbAtten..PrShiftMas where left(cShift,2) = '" & Strings.Left(grdShiftPlan.Rows(SelRowIndex).Cells("RealShift").Value.ToString.Trim, 2) & "' "
        Dim gDataSetReal As New DataSet
        Call DataSet_Filling(gDataSetReal, gsSql)
        For Each AtRw As DataRow In gDataSetReal.Tables(0).Rows
            If Strings.Left(grdShiftPlan.Rows(SelRowIndex).Cells("C01").Value, 2) = Strings.Left(AtRw("cShift"), 2) Then
                If grdShiftPlan.Rows(SelRowIndex).Cells("C01").Value = AtRw("cShift") Then
                    Exit For
                End If
                AutoRow += 1
            End If
        Next
        If gDataSetReal.Tables(0).Rows.Count > 0 Then
            If SfChg <> "W" Then
                ChgDay = Val(grdShiftPlan.Rows(SelRowIndex).Cells("WeekOff").Value)
                If ChgDay < 7 Then
                    ChgDay += 1
                Else
                    ChgDay = 1
                End If
            End If
            RtAutoDt = CDate((CurYear.Trim & "/" & CurMon & "/" & "01"))
            While Month(RtAutoDt) = Val(CurMon)
                If Weekday(RtAutoDt) = ChgDay And RtAutoDt.Day > 1 Then
                    If SfChg = "F" Then
                        If AutoRow = gDataSetReal.Tables(0).Rows.Count - 1 Then
                            AutoRow = 0
                        Else
                            AutoRow += 1
                            If AutoRow > gDataSetReal.Tables(0).Rows.Count - 1 Then
                                AutoRow = 0
                            End If
                        End If
                    Else
                        If AutoRow = 0 Then
                            AutoRow = gDataSetReal.Tables(0).Rows.Count - 1
                        Else
                            AutoRow -= 1
                            If AutoRow < 0 Then
                                AutoRow = 0
                            End If
                        End If
                    End If
                End If
                AutoCol = RtAutoDt.Day
                AddItemText = gDataSetReal.Tables(0).Rows(AutoRow).Item("cAlice") & "  [" & gDataSetReal.Tables(0).Rows(AutoRow).Item("cShiftName") & " {" & Strings.Left(gDataSetReal.Tables(0).Rows(AutoRow).Item("cStTime"), 5) & " To " & Strings.Left(gDataSetReal.Tables(0).Rows(AutoRow).Item("cEdTime"), 5) & "}]"
                'Rws.Item("WkOffName") = WeekdayName(rs("nWeekOff"))
                FromMon = CDate(CurYear & "/" & CurMon & "/" & Strings.Right("0" & AutoCol, 2))
                If glbWeek(FromMon.DayOfWeek + 1) = grdShiftPlan.Rows(SelRowIndex).Cells("WkOffName").Value Then
                    grdShiftPlan.Rows(SelRowIndex).Cells("D" & Strings.Right("0" & AutoCol, 2)).Value = gDataSetReal.Tables(0).Rows(AutoRow).Item("cAlice") & " / WK"
                Else
                    grdShiftPlan.Rows(SelRowIndex).Cells("D" & Strings.Right("0" & AutoCol, 2)).Value = gDataSetReal.Tables(0).Rows(AutoRow).Item("cAlice")
                End If
                grdShiftPlan.Rows(SelRowIndex).Cells("D" & Strings.Right("0" & AutoCol, 2)).ToolTipText = AddItemText
                grdShiftPlan.Rows(SelRowIndex).Cells("C" & Strings.Right("0" & AutoCol, 2)).Value = gDataSetReal.Tables(0).Rows(AutoRow).Item("cShift")
                RtAutoDt = RtAutoDt.AddDays(1)
            End While
        End If
    End Sub

    Private Sub txtEmpl_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtEmpl.TextChanged
        If Mode = "ADD" Or Mode = "MOD" Or Mode = "DEL" Or Mode = "FIND" Then
            Call PlanRow_Filter()
        End If
    End Sub

    Private Sub PlanRow_Filter()
        Try
            QryFilter = ""
            If txtEmpl.Text.Trim <> "" Then
                QryFilter = "EName like '%" & txtEmpl.Text.Trim & "%'"
            End If
            'BRANCH FILTER
            If txtBranch.Text.Trim <> "ALL" Then
                If QryFilter.Trim = "" Then
                    QryFilter = "BranName = '" & txtBranch.Text.Trim & "'"
                Else
                    QryFilter = QryFilter & " AND BranName = '" & txtBranch.Text.Trim & "'"
                End If
            End If
            'DEPARTMENT FILTER
            If txtDept.Text.Trim <> "ALL" Then
                If QryFilter.Trim = "" Then
                    QryFilter = "Dept = '" & txtDept.Text.Trim & "'"
                Else
                    QryFilter = QryFilter & " AND Dept = '" & txtDept.Text.Trim & "'"
                End If
            End If

            'DEPARTMENT FILTER
            If txtShift.Text.Trim <> "ALL" Then
                If QryFilter.Trim = "" Then
                    QryFilter = "ShfName = '" & txtShift.Text.Trim & "'"
                Else
                    QryFilter = QryFilter & " AND ShfName = '" & txtShift.Text.Trim & "'"
                End If
            End If

            If QryFilter.Trim = "" Then
                TbShiftPlanDetl.DefaultView.RowFilter = Nothing
            Else
                TbShiftPlanDetl.DefaultView.RowFilter = QryFilter
            End If
        Catch ex As Exception

        End Try
    End Sub


    Private Sub ContBran_ItemClicked(ByVal sender As Object, ByVal e As System.Windows.Forms.ToolStripItemClickedEventArgs) Handles ContFindBran.ItemClicked
        If Mode = "ADD" Or Mode = "MOD" Then
            txtBranch.Text = e.ClickedItem.Text.Trim
            Call PlanRow_Filter()
        End If
    End Sub

    Private Sub ContDept_ItemClicked(ByVal sender As Object, ByVal e As System.Windows.Forms.ToolStripItemClickedEventArgs) Handles ContFindDept.ItemClicked
        If Mode = "ADD" Or Mode = "MOD" Then
            txtDept.Text = e.ClickedItem.Text.Trim
            Call PlanRow_Filter()
        End If
    End Sub

    Private Sub ContShift_ItemClicked(ByVal sender As Object, ByVal e As System.Windows.Forms.ToolStripItemClickedEventArgs) Handles ContShift.ItemClicked
        If Mode = "ADD" Or Mode = "MOD" Then
            txtShift.Text = e.ClickedItem.Text.Trim
            Call PlanRow_Filter()
        End If
    End Sub

    Private Sub Header_WeekDay()
        Dim HeadDt As Date
        HeadDt = FromMon
        For SbCnt = 1 To 31
            grdShiftPlan.Columns("D" & Strings.Right("0" & SbCnt, 2)).HeaderText = SbCnt & vbNewLine & Strings.Left(glbWeek(HeadDt.DayOfWeek + 1), 3)
            If HeadDt > ToMon Then
                grdShiftPlan.Columns("D" & Strings.Right("0" & SbCnt, 2)).Visible = False
            Else
                grdShiftPlan.Columns("D" & Strings.Right("0" & SbCnt, 2)).Visible = True
            End If
            HeadDt = HeadDt.AddDays(1)
        Next

    End Sub

    Private Sub RECALCLATEATTENDANCEToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RECALCLATEATTENDANCEToolStripMenuItem.Click
        If Mode = "MOD" Then
            If PanelWait.Visible = True Then
                MessageBox.Show("Current Process Not Completed...")
                Exit Sub
            End If
            PanelWait.Visible = True
            'RE CALCULATE THIS MONTH DATA
            EmpCd = grdShiftPlan.CurrentRow.Cells("ECode").Value.ToString.Trim
            lblEmpName.Text = grdShiftPlan.CurrentRow.Cells("EName").Value
            PanelWait.Visible = True
            Me.Refresh()
            Threading.Thread.Sleep(500)
            'MessageBox.Show(EmpCd)
            'MessageBox.Show(MinDt & " " & MaxDt)
            gsSql = "delete BbAtten..PrRotShift where cDivCode = '" & DivCode & "' and cRtYear = '" & CurYear & "' and cRtMon = '" & CurMon _
                    & "' and cEmpCode = '" & EmpCd & "' "
            LineDeleteAdapeter(gsSql)
            gsSql = "insert into BbAtten..PrRotShift(cDivCode, cRtYear, cRtMon, cEmpCode, cD01, cD02, cD03, cD04, cD05, cD06, cD07, cD08, " _
                            & "cD09, cD10, cD11, cD12, cD13, cD14, cD15, cD16, cD17, cD18, cD19, cD20, cD21, cD22, cD23, cD24, cD25, cD26, cD27, " _
                            & "cD28, cD29, cD30, cD31) values('" & DivCode & "','" & CurYear & "','" & CurMon & "','" & EmpCd.Trim
            For SbCnt = 1 To 31
                gsSql = gsSql & "','" & grdShiftPlan.CurrentRow.Cells("C" & Strings.Right("0" & SbCnt, 2)).Value.ToString.Trim
            Next
            gsSql = gsSql & "') "
            LineInsertAdapeter(gsSql)
            gsSql = "select  min(cInTime) as MinTime, Max(cOutTime) as MaxTime  from BbAtten..PrInOutPun where cEmpCode = '" & EmpCd _
                    & "' AND lAttDate between '" & Format(FromMon, "yyyy/MM/dd") & "' AND '" & Format(ToMon, "yyyy/MM/dd") & "'"
            Dim gDsInOutMinMax As New DataSet
            DataSet_Filling(gDsInOutMinMax, gsSql)
            If gDsInOutMinMax.Tables(0).Rows.Count > 0 Then
                If Not IsDBNull(gDsInOutMinMax.Tables(0).Rows(0).Item("MinTime")) And Not IsDBNull(gDsInOutMinMax.Tables(0).Rows(0).Item("MaxTime")) Then
                    gsSql = "Update BbAtten..PrGenPunch set cStatus = 'D' where cEmpCode = '" & EmpCd & "' AND cStatus = 'U' AND lPunch between '" _
                      & Format(gDsInOutMinMax.Tables(0).Rows(0).Item("MinTime"), "yyyy/MM/dd HH:mm:ss") & "' AND '" _
                      & Format(gDsInOutMinMax.Tables(0).Rows(0).Item("MaxTime"), "yyyy/MM/dd HH:mm:ss") & "'"
                    LineUpdateAdapeter(gsSql)
                    gsSql = "Delete from BbAtten..PrDlyAttn where cEmpCode = '" & EmpCd & "' AND lAttDate between '" & Format(FromMon, "yyyy/MM/dd") _
                            & "' AND '" & Format(ToMon, "yyyy/MM/dd") & "'"
                    LineDeleteAdapeter(gsSql)
                    gsSql = "Delete from BbAtten..PrInOutPun where cEmpCode = '" & EmpCd & "' AND lAttDate between '" & Format(FromMon, "yyyy/MM/dd") _
                            & "' AND '" & Format(ToMon, "yyyy/MM/dd") & "'"
                    LineDeleteAdapeter(gsSql)
                End If
            End If
            StgOne(EmpCd)
            'EmpSinglFill(EmpCd)
            MessageBox.Show(lblEmpName.Text & "'s Attendance - Sucessfully Updated...")
            PanelWait.Visible = False
        End If

    End Sub
End Class