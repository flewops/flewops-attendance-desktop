Class frmTrnPayCalcFortnight
    Dim TbSalaryDetl As DataTable
    Dim TbEarnDedu As DataTable
    Dim TbEmplDetl As DataTable
    Dim TbMonthDetl As DataTable
    Dim TbFortDaysDetl As DataTable
    Dim DRow As DataRow
    Dim Row1 As DataRow
    Dim VRow As DataRow
    Dim EnDuRow As DataRow
    Dim SeekRow() As DataRow
    Dim Sb As Integer
    Dim TotRate As Double
    Dim FltText, FindText As String
    Dim EffFrom As Date
    Dim VdaFlg As Boolean
    Dim MinRow, MaxRow As Integer
    Dim CurYear As String
    Dim YrMonName As String
    Dim CurMon As String
    Dim MinDt As Date
    Dim MaxDt As Date
    Dim EarnColMax, DeduColMax As Integer
    Dim EmplPfCeil As Double
    Dim EmplEsiCeil As Double
    Dim OtPerDay As Single
    Dim RouType As String
    Dim EarnSno, DeduSno As Integer
    Dim VarBase, VarCalc As String
    Dim BegDt As Date
    Dim AdvFrLs As Double
    Dim AdvPost As Double
    Dim BalPost As Double
    Dim LoopCnt As Integer
    Dim ShiftTotalMin As Double
    Dim QryFilter As String
    Dim FortGroup As String
    Dim FrotFrom, FrotTo As Date


    Private Sub frmTrnPayCalc_Deactivate(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Deactivate
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, False, False, False, False, False, False, False)
        Mode = ""
        MDI.ToolStripLabel1.Text = ""
        MDI.ToolStripLabel3.Text = ""
        MDI.MenuStrip.Visible = True
    End Sub

    Public Sub pprNew()
        Call Frm_Clear(Me)
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, False, True, False, False, False, False, False)
        MDI.ToolStripLabel3.Text = "NEW"
        txtEmpName.Text = ""
        txtBranch.Text = "ALL"
        txtDept.Text = "ALL"
        txtBranch.ReadOnly = True
        txtDept.ReadOnly = True
        lblEmpName.Visible = False
        txtEmpName.Visible = False
        txtBranch.Visible = False
        txtDept.Visible = False
        lblBran.Visible = False
        lblDept.Visible = False
        grdFortDays.Visible = False
        FortGroup = ""
        TbEmplDetl.DefaultView.RowFilter = Nothing
        TbSalaryDetl.DefaultView.RowFilter = Nothing
        TbMonthDetl.DefaultView.RowFilter = Nothing
        TbFortDaysDetl.DefaultView.RowFilter = Nothing
        txtFortDays.ReadOnly = True
        PanelEmployee.Visible = False
        Dim gDsNew As New DataSet
        DataSet_Filling(gDsNew, "exec BbPayroll..Sp_Fortnight_Mon_New")
        TbMonthDetl.Clear()
        For Each DtRw As DataRow In gDsNew.Tables(0).Rows
            Row1 = TbMonthDetl.NewRow()
            Row1("MonNm") = MonthName(DtRw("nMon"), True).ToUpper.Trim
            Row1("MonYear") = DtRw("nYear")
            Row1("MonInt") = DtRw("nMon")
            TbMonthDetl.Rows.Add(Row1)
        Next
        grdMonthYear.Refresh()
        grdMonthYear.Visible = True
        txtMonthName.ReadOnly = False
        txtMonthName.Focus()
    End Sub

    Public Sub pprModify()
        Call Frm_Clear(Me)
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, False, True, False, False, False, False, False)
        MDI.ToolStripLabel3.Text = "MODIFICATION"
        txtEmpName.Text = ""
        txtBranch.Text = "ALL"
        txtDept.Text = "ALL"
        txtBranch.ReadOnly = True
        txtDept.ReadOnly = True
        lblEmpName.Visible = False
        txtEmpName.Visible = False
        txtBranch.Visible = False
        txtDept.Visible = False
        lblBran.Visible = False
        lblDept.Visible = False
        grdFortDays.Visible = False
        FortGroup = ""
        TbEmplDetl.DefaultView.RowFilter = Nothing
        TbSalaryDetl.DefaultView.RowFilter = Nothing
        TbMonthDetl.DefaultView.RowFilter = Nothing
        TbFortDaysDetl.DefaultView.RowFilter = Nothing
        txtFortDays.ReadOnly = True
        PanelEmployee.Visible = False
        Dim gDsNew As New DataSet
        DataSet_Filling(gDsNew, "exec BbPayroll..Sp_Fortnight_Mon_Mod")
        TbMonthDetl.Clear()
        For Each DtRw As DataRow In gDsNew.Tables(0).Rows
            Row1 = TbMonthDetl.NewRow()
            Row1("MonNm") = MonthName(DtRw("nMon"), True).ToUpper.Trim
            Row1("MonYear") = DtRw("nYear")
            Row1("MonInt") = DtRw("nMon")
            TbMonthDetl.Rows.Add(Row1)
        Next
        grdMonthYear.Refresh()
        grdMonthYear.Visible = True
        txtMonthName.ReadOnly = False
        txtMonthName.Focus()
    End Sub

    Public Sub pprDelete()
        Call Frm_Clear(Me)
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, False, True, False, False, False, False, False)
        MDI.ToolStripLabel3.Text = "DELETION"
        txtEmpName.Text = ""
        txtBranch.Text = "ALL"
        txtDept.Text = "ALL"
        txtBranch.ReadOnly = True
        txtDept.ReadOnly = True
        lblEmpName.Visible = False
        txtEmpName.Visible = False
        txtBranch.Visible = False
        txtDept.Visible = False
        lblBran.Visible = False
        lblDept.Visible = False
        grdFortDays.Visible = False
        FortGroup = ""
        TbEmplDetl.DefaultView.RowFilter = Nothing
        TbSalaryDetl.DefaultView.RowFilter = Nothing
        TbMonthDetl.DefaultView.RowFilter = Nothing
        TbFortDaysDetl.DefaultView.RowFilter = Nothing
        txtFortDays.ReadOnly = True
        PanelEmployee.Visible = False
        Dim gDsNew As New DataSet
        DataSet_Filling(gDsNew, "exec BbPayroll..Sp_Fortnight_Mon_Mod")
        TbMonthDetl.Clear()
        For Each DtRw As DataRow In gDsNew.Tables(0).Rows
            Row1 = TbMonthDetl.NewRow()
            Row1("MonNm") = MonthName(DtRw("nMon"), True).ToUpper.Trim
            Row1("MonYear") = DtRw("nYear")
            Row1("MonInt") = DtRw("nMon")
            TbMonthDetl.Rows.Add(Row1)
        Next
        grdMonthYear.Refresh()
        grdMonthYear.Visible = True
        txtMonthName.ReadOnly = False
        txtMonthName.Focus()
    End Sub

    Public Sub pprSave()
        txtEmpName.Text = ""
        If PanelEmployee.Visible Then MessageBox.Show("Should be Select Employees...") : Exit Sub
        If Mode = "ADD" Or Mode = "MOD" Then
            Me.Cursor = System.Windows.Forms.Cursors.WaitCursor
            For Each DRow As DataRow In TbSalaryDetl.Rows
                If Val(DRow("NetAmt")) < 0 Then
                    MessageBox.Show(DRow("SlEmpName") & "'s Net pay is Negative... Check It...")
                    Exit Sub
                End If
            Next
            Me.Cursor = System.Windows.Forms.Cursors.Arrow
        End If

        If Mode = "ADD" Then
            Call Insert_PayData()
            Call MsgFlash("Record(s) Sussessfully Inserted", Me)
        ElseIf Mode = "MOD" Then
            Call Delete_PayData()
            Call Insert_PayData()
            Call MsgFlash("Record(s) Sussessfully Modified", Me)
        ElseIf Mode = "DEL" Then
            If MsgBox("Do you want to delete?", vbYesNo) = vbYes Then
                If MsgBox("It is not possible to retrieve the deleted data in future." & vbNewLine & "Are you sure do you want to continue?", vbYesNo) = vbYes Then
                    Call Delete_PayData()
                    Call MsgFlash("Record(s) Sussessfully Deleted", Me)
                Else
                    MsgBox("Deletion Aborted ...")
                End If
            Else
                MsgBox("Deletion Aborted ...")
            End If
        End If
    End Sub

    Private Sub Insert_PayData()
        Me.Cursor = System.Windows.Forms.Cursors.WaitCursor
        For Each DRow As DataRow In TbSalaryDetl.Rows
            gsSql = "insert into PrPayFtHead(cEmpCode, cFtGroup, lFtStart, lFtEnd, nSalCal, nSalHour, nPerDaySal, nGrsPay, nTotDedu, " _
                    & "nRof, nNetPay, nOtHour, nOtEarn, nAttInsenPer, nAttInsenEarn, nFoodAlw) values('" & DRow("SlEmpCd") & "','" _
                    & FortGroup.Trim & "','" & Format(FrotFrom, "yyyy/MM/dd") & "','" & Format(FrotTo, "yyyy/MM/dd") & "'," _
                    & Val(DRow("SlSalDay")) & "," & Val(DRow("SlSalHour")) & "," & Val(DRow("SlPerDayWg")) & "," & Val(DRow("GrossAmt")) & "," _
                    & Val(DRow("DeduAmt")) & "," & Val(DRow("RoundOff")) & "," & Val(DRow("NetAmt")) & "," & Val(DRow("SlOtHour")) & "," _
                    & Val(DRow("SlOtEarn")) & "," & Val(DRow("SlInsenPer")) & "," & Val(DRow("SlInsenEarn")) & "," & DRow("SlFoodAlw") & ") "
            LineInsertAdapeter(gsSql)
            gsSql = "update BbAtten..PrDlyAttn set cFortPay = 'Y' where cEmpCode = '" & DRow("SlEmpCd") & "' and lAttDAte between '" _
                    & Format(FrotFrom, "yyyy/MM/dd") & "' AND '" & Format(FrotTo, "yyyy/MM/dd") & "' AND cMonPay = '' AND cWeekPay = '' AND cFortPay = ''"
            LineUpdateAdapeter(gsSql)

            EarnSno = 0
            DeduSno = 0
            For Each EnDuRow As DataRow In TbEarnDedu.Rows
                VarBase = EnDuRow("SalTabCol1")
                VarCalc = EnDuRow("SalTabCol2")
                If Strings.Left(EnDuRow("VarCd"), 1) = "D" Then
                    DeduSno += 1
                    gsSql = "insert into PrPayFtDedu(cEmpCode, cFtGroup, lFtStart, lFtEnd, nSno, cDeduCode, nDeduBase, nDeduPer, nDeduAmt) values('" _
                            & DRow("SlEmpCd") & "','" & FortGroup.Trim & "','" & Format(FrotFrom, "yyyy/MM/dd") & "','" & Format(FrotTo, "yyyy/MM/dd") _
                            & "'," & DeduSno & ",'" & EnDuRow("VarCd") & "'," & DRow(VarBase) & ",0," & DRow(VarCalc) & ")"
                    LineInsertAdapeter(gsSql)

                    'If EnDuRow("VarType") = "DB" Or EnDuRow("VarType") = "DC" Then
                    '    If Val(DRow(VarCalc)) > 0 Then
                    '        Call Advance_Recv(DRow("SlEmpCd"), EnDuRow("VarCd"), DRow(VarCalc), DRow(VarBase))
                    '    End If
                    'End If
                End If
            Next
        Next
        Me.Cursor = System.Windows.Forms.Cursors.Arrow
    End Sub

    Private Sub Delete_PayData()
        Me.Cursor = System.Windows.Forms.Cursors.WaitCursor
        For Each DRow As DataRow In TbSalaryDetl.Rows
            'PrPayFtDedu
            gsSql = "Delete from PrPayFtDedu where lFtStart = '" & Format(FrotFrom, "yyyy/MM/dd") & "' and lFtEnd = '" & Format(FrotTo, "yyyy/MM/dd") _
                    & "' and cEmpCode = '" & DRow("SlEmpCd") & "' "
            LineDeleteAdapeter(gsSql)
            'PrPayFtHead
            gsSql = "Delete from PrPayFtHead where lFtStart = '" & Format(FrotFrom, "yyyy/MM/dd") & "' and lFtEnd = '" & Format(FrotTo, "yyyy/MM/dd") _
                    & "' and cEmpCode = '" & DRow("SlEmpCd") & "' "
            LineDeleteAdapeter(gsSql)
            gsSql = "update BbAtten..PrDlyAttn set cFortPay = '' where cEmpCode = '" & DRow("SlEmpCd") & "' and lAttDAte between '" _
                    & Format(FrotFrom, "yyyy/MM/dd") & "' AND '" & Format(FrotTo, "yyyy/MM/dd") & "' "
            LineUpdateAdapeter(gsSql)
        Next
        Me.Cursor = System.Windows.Forms.Cursors.Arrow
    End Sub


    Public Sub pprReset()
        Call Frm_Clear(Me)
        Call Mdi_ToolBar_Ctrl(True, True, True, False, False, False, True, False, False, False, False, False)
        MDI.ToolStripLabel3.Text = ""
        PanelEmployee.Visible = False
        TbEmplDetl.Clear()
        grdEmployee.Refresh()
        TbSalaryDetl.Clear()
        grdSalary.Refresh()
        grdSalary.ContextMenuStrip = Nothing
        TbEmplDetl.DefaultView.RowFilter = Nothing
        TbSalaryDetl.DefaultView.RowFilter = Nothing
        TbMonthDetl.DefaultView.RowFilter = Nothing
        TbFortDaysDetl.DefaultView.RowFilter = Nothing
        txtBranch.Text = "ALL"
        txtDept.Text = "ALL"
        txtBranch.ReadOnly = True
        txtDept.ReadOnly = True
        lblEmpName.Visible = False
        txtEmpName.Visible = False
        txtBranch.Visible = False
        txtDept.Visible = False
        lblBran.Visible = False
        lblDept.Visible = False
        grdFortDays.Visible = False
        grdMonthYear.Visible = False
        Me.Cursor = System.Windows.Forms.Cursors.Arrow
        FortGroup = ""
    End Sub

    Public Sub pprFind()
        Call Frm_Clear(Me)
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, False, True, False, False, False, False, False)
        MDI.ToolStripLabel3.Text = "FIND"
        txtEmpName.Text = ""
        txtBranch.Text = "ALL"
        txtDept.Text = "ALL"
        txtBranch.ReadOnly = True
        txtDept.ReadOnly = True
        lblEmpName.Visible = False
        txtEmpName.Visible = False
        txtBranch.Visible = False
        txtDept.Visible = False
        lblBran.Visible = False
        lblDept.Visible = False
        grdFortDays.Visible = False
        FortGroup = ""
        TbEmplDetl.DefaultView.RowFilter = Nothing
        TbSalaryDetl.DefaultView.RowFilter = Nothing
        TbMonthDetl.DefaultView.RowFilter = Nothing
        TbFortDaysDetl.DefaultView.RowFilter = Nothing
        txtFortDays.ReadOnly = True
        PanelEmployee.Visible = False
        Dim gDsNew As New DataSet
        DataSet_Filling(gDsNew, "exec BbPayroll..Sp_Fortnight_Mon_Mod")
        TbMonthDetl.Clear()
        For Each DtRw As DataRow In gDsNew.Tables(0).Rows
            Row1 = TbMonthDetl.NewRow()
            Row1("MonNm") = MonthName(DtRw("nMon"), True).ToUpper.Trim
            Row1("MonYear") = DtRw("nYear")
            Row1("MonInt") = DtRw("nMon")
            TbMonthDetl.Rows.Add(Row1)
        Next
        grdMonthYear.Refresh()
        grdMonthYear.Visible = True
        txtMonthName.ReadOnly = False
        txtMonthName.Focus()
    End Sub

    Public Sub pprNavi(ByVal pos As String)
        'Select Case pos
        '    Case "FIRST"
        '        If rsNavi.RecordCount > 0 Then
        '            rsNavi.MoveFirst()
        '            Call Retrieve_Detail()
        '        End If
        '    Case "PREVIOUS"
        '        If rsNavi.RecordCount > 0 Then
        '            rsNavi.MovePrevious()
        '            If Not rsNavi.BOF Then
        '                Call Retrieve_Detail()
        '            Else
        '                rsNavi.MoveNext()
        '                Call Retrieve_Detail()
        '                MsgBox("First Record Reached..", vbInformation)
        '            End If
        '        End If
        '    Case "NEXT"
        '        If rsNavi.RecordCount > 0 Then
        '            rsNavi.MoveNext()
        '            If Not rsNavi.EOF Then
        '                Call Retrieve_Detail()
        '            Else
        '                rsNavi.MovePrevious()
        '                Call Retrieve_Detail()
        '                MsgBox("Last Record Reached..", vbInformation)
        '            End If
        '        End If
        '    Case "LAST"
        '        If rsNavi.RecordCount > 0 Then
        '            rsNavi.MoveLast()
        '            Call Retrieve_Detail()
        '        End If
        'End Select
    End Sub

    Public Sub GridStruct()
        'FORTNIGHT GROUP
        TbMonthDetl = New DataTable("MonthDetl")
        TbMonthDetl.Columns.Add(New DataColumn("MonNm", GetType(String)))
        TbMonthDetl.Columns.Add(New DataColumn("MonYear", GetType(String)))
        TbMonthDetl.Columns.Add(New DataColumn("MonInt", GetType(String)))
        grdMonthYear.DataSource = TbMonthDetl
        grdMonthYear.Refresh()
        Call Grid_Coloum(grdMonthYear, True, True, 16, 16, "MonNm", "Month", 60, "", 1)
        Call Grid_Coloum(grdMonthYear, True, True, 16, 16, "MonYear", "Year", 60, "", 1)
        Call Grid_Coloum(grdMonthYear, True, False, 16, 16, "MonInt", "Group Code", 0, "", 1)
        grdMonthYear.Refresh()

        'FORTNIGHT GROUP
        TbFortDaysDetl = New DataTable("WeekDay")
        TbFortDaysDetl.Columns.Add(New DataColumn("FortDetl", GetType(String)))
        TbFortDaysDetl.Columns.Add(New DataColumn("FrotFrom", GetType(String)))
        TbFortDaysDetl.Columns.Add(New DataColumn("FrotTo", GetType(String)))
        grdFortDays.DataSource = TbFortDaysDetl
        grdFortDays.Refresh()
        Call Grid_Coloum(grdFortDays, True, True, 16, 16, "FortDetl", "FORTNIGHT (From - To)", 200, "", 1)
        Call Grid_Coloum(grdFortDays, True, False, 16, 16, "FrotFrom", "From", 0, "", 1)
        Call Grid_Coloum(grdFortDays, True, False, 16, 16, "FrotTo", "To", 0, "", 1)
        grdFortDays.Refresh()


        TbEarnDedu = New DataTable("EarnDeduTemp")
        TbEarnDedu.Columns.Add(New DataColumn("ClNo", GetType(Single)))
        TbEarnDedu.Columns.Add(New DataColumn("VarCd", GetType(String)))
        TbEarnDedu.Columns.Add(New DataColumn("SalTabCol1", GetType(String)))
        TbEarnDedu.Columns.Add(New DataColumn("SalTabCol2", GetType(String)))
        TbEarnDedu.Columns.Add(New DataColumn("VarType", GetType(String)))
        TbEarnDedu.Columns.Add(New DataColumn("PfFlag", GetType(Boolean)))
        TbEarnDedu.Columns.Add(New DataColumn("EsiFlag", GetType(Boolean)))
        TbEarnDedu.Columns.Add(New DataColumn("OtFlag", GetType(Boolean)))
        TbEarnDedu.Clear()

        'EMPLOYEE NAME FIND
        TbEmplDetl = New DataTable()
        TbEmplDetl.Columns.Add(New DataColumn("FSel", GetType(Boolean)))
        TbEmplDetl.Columns.Add(New DataColumn("FEnrl", GetType(Single)))
        TbEmplDetl.Columns.Add(New DataColumn("FEmpName", GetType(String)))
        TbEmplDetl.Columns.Add(New DataColumn("FBrn", GetType(String)))
        TbEmplDetl.Columns.Add(New DataColumn("FCatg", GetType(String)))
        TbEmplDetl.Columns.Add(New DataColumn("FDept", GetType(String)))
        TbEmplDetl.Columns.Add(New DataColumn("FDesg", GetType(String)))
        TbEmplDetl.Columns.Add(New DataColumn("FCadre", GetType(String)))
        TbEmplDetl.Columns.Add(New DataColumn("FWork", GetType(String)))
        TbEmplDetl.Columns.Add(New DataColumn("FEmpCd", GetType(String)))
        TbEmplDetl.Columns.Add(New DataColumn("FWkOff", GetType(String)))
        TbEmplDetl.Columns.Add(New DataColumn("FIncDoc", GetType(String)))
        TbEmplDetl.Columns.Add(New DataColumn("FAttFrom", GetType(String)))
        TbEmplDetl.Columns.Add(New DataColumn("FSalCalc", GetType(String)))
        grdEmployee.DataSource = TbEmplDetl
        grdEmployee.Refresh()

        Call Grid_Coloum(grdEmployee, False, True, 16, 16, "FSel", "Select", 50, "", 1)
        Call Grid_Coloum(grdEmployee, True, True, 16, 16, "FCatg", "Category", 200, "", 1)
        Call Grid_Coloum(grdEmployee, True, True, 16, 16, "FEnrl", "Enroll No", 60, "", 1)
        Call Grid_Coloum(grdEmployee, True, True, 16, 16, "FEmpName", "Employee Name", 160, "", 1)
        Call Grid_Coloum(grdEmployee, True, True, 16, 16, "FDept", "Department", 120, "", 1)
        Call Grid_Coloum(grdEmployee, True, True, 16, 16, "FDesg", "Designation", 120, "", 1)
        Call Grid_Coloum(grdEmployee, True, True, 16, 16, "FCadre", "Cadre", 70, "", 1)
        Call Grid_Coloum(grdEmployee, True, True, 16, 16, "FWork", "Working Status", 60, "", 1)
        Call Grid_Coloum(grdEmployee, True, True, 16, 16, "FBrn", "Branch", 120, "", 1)
        Call Grid_Coloum(grdEmployee, True, False, 16, 16, "FEmpCd", "cEmpCode", 0, "", 1)
        Call Grid_Coloum(grdEmployee, True, False, 16, 16, "FWkOff", "", 0, "", 1)
        Call Grid_Coloum(grdEmployee, True, False, 16, 16, "FIncDoc", "", 0, "", 1)
        Call Grid_Coloum(grdEmployee, True, True, 16, 16, "FAttFrom", "Attendance From", 120, "", 1)
        Call Grid_Coloum(grdEmployee, True, True, 16, 16, "FSalCalc", "Salary Calc Type", 120, "", 1)
        grdEmployee.Columns("FEmpName").Frozen = True

        'SALARY TABLE
        TbSalaryDetl = New DataTable()
        TbSalaryDetl.Columns.Add(New DataColumn("SlEmpCd", GetType(String)))
        TbSalaryDetl.Columns.Add(New DataColumn("SlCatgCd", GetType(String)))
        TbSalaryDetl.Columns.Add(New DataColumn("SlEnroll", GetType(Single)))
        TbSalaryDetl.Columns.Add(New DataColumn("SlEmpName", GetType(String)))
        TbSalaryDetl.Columns.Add(New DataColumn("SlBranName", GetType(String)))
        TbSalaryDetl.Columns.Add(New DataColumn("SlDeptName", GetType(String)))
        TbSalaryDetl.Columns.Add(New DataColumn("SlCatgName", GetType(String)))
        TbSalaryDetl.Columns.Add(New DataColumn("SlSalDay", GetType(Single)))
        TbSalaryDetl.Columns.Add(New DataColumn("SlSalHour", GetType(Single)))
        TbSalaryDetl.Columns.Add(New DataColumn("SlPerDayWg", GetType(Single)))
        TbSalaryDetl.Columns.Add(New DataColumn("ErBase01", GetType(Single)))
        TbSalaryDetl.Columns.Add(New DataColumn("Earn01", GetType(Single)))
        TbSalaryDetl.Columns.Add(New DataColumn("SlOtHour", GetType(Single)))
        TbSalaryDetl.Columns.Add(New DataColumn("SlOtEarn", GetType(Single)))
        TbSalaryDetl.Columns.Add(New DataColumn("SlInsenPer", GetType(Single)))
        TbSalaryDetl.Columns.Add(New DataColumn("SlInsenEarn", GetType(Single)))
        TbSalaryDetl.Columns.Add(New DataColumn("SlFoodAlw", GetType(Single)))
        'DEDUCTION COLUMN ADDING
        For SbCnt = 1 To 20
            TbSalaryDetl.Columns.Add(New DataColumn(("DeCalc" & Strings.Right("0" & SbCnt, 2)), GetType(Single)))
            TbSalaryDetl.Columns.Add(New DataColumn(("Dedu" & Strings.Right("0" & SbCnt, 2)), GetType(Single)))
        Next
        'END CALCULATION
        TbSalaryDetl.Columns.Add(New DataColumn("GrossAmt", GetType(Single)))
        TbSalaryDetl.Columns.Add(New DataColumn("DeduAmt", GetType(Single)))
        TbSalaryDetl.Columns.Add(New DataColumn("RoundOff", GetType(Single)))
        TbSalaryDetl.Columns.Add(New DataColumn("NetAmt", GetType(Single)))
        grdSalary.DataSource = TbSalaryDetl
        grdSalary.Refresh()

        Call Grid_Coloum(grdSalary, True, False, 32, 16, "SlEmpCd", "", 0, "", 1)
        Call Grid_Coloum(grdSalary, True, False, 32, 16, "SlCatgCd", "", 0, "", 1)
        Call Grid_Coloum(grdSalary, True, True, 32, 64, "SlEnroll", "Enroll No", 60, "", 1)
        Call Grid_Coloum(grdSalary, True, True, 32, 16, "SlEmpName", "Employee Name", 160, "", 1)
        Call Grid_Coloum(grdSalary, True, True, 32, 16, "SlBranName", "Branch", 80, "", 1)
        Call Grid_Coloum(grdSalary, True, True, 32, 16, "SlDeptName", "Department", 80, "", 1)
        Call Grid_Coloum(grdSalary, True, True, 32, 16, "SlCatgName", "Category", 100, "", 1)
        Call Grid_Coloum(grdSalary, True, True, 32, 64, "SlSalDay", "Salary Days", 50, "#0.00", 1)
        Call Grid_Coloum(grdSalary, True, True, 32, 64, "SlSalHour", "Salary Hours", 50, "#0.00", 1)
        Call Grid_Coloum(grdSalary, True, True, 32, 64, "SlPerDayWg", "Per Day Salary", 60, "#0.00", 1)
        Call Grid_Coloum(grdSalary, True, True, 32, 64, "SlOtHour", "O.T. Hours", 50, "#0.00", 1)
        Call Grid_Coloum(grdSalary, True, True, 32, 64, "SlOtEarn", "O.T. Earn", 70, "#0.00", 1)
        Call Grid_Coloum(grdSalary, True, True, 32, 64, "SlInsenPer", "Attn. Insentive Per Day", 70, "#0.00", 1)
        Call Grid_Coloum(grdSalary, False, True, 32, 64, "SlInsenEarn", "Attn. Insentive Earn", 70, "#0.00", 1)
        Call Grid_Coloum(grdSalary, False, True, 32, 64, "SlFoodAlw", "Food Allowance", 70, "#0.00", 1)
        Call Grid_Coloum(grdSalary, True, True, 32, 64, "GrossAmt", "Gross Salary", 80, "#0.00", 1)
        Call Grid_Coloum(grdSalary, True, True, 32, 64, "DeduAmt", "Deduction", 80, "#0.00", 1)
        Call Grid_Coloum(grdSalary, True, True, 32, 64, "RoundOff", "Round Off", 50, "#0.00", 1)
        Call Grid_Coloum(grdSalary, True, True, 32, 64, "NetAmt", "Net Salary", 80, "#0.00", 1)
        Call Grid_Coloum(grdSalary, True, False, 32, 64, "ErBase01", "", 0, "#0.00", 1)
        Call Grid_Coloum(grdSalary, True, False, 32, 64, "Earn01", "", 0, "#0.00", 1)
        For SbCnt = 1 To 20
            Call Grid_Coloum(grdSalary, True, False, 32, 64, ("DeCalc" & Strings.Right("0" & SbCnt, 2)), "", 0, "#0.00", 1)
            Call Grid_Coloum(grdSalary, True, False, 32, 64, ("Dedu" & Strings.Right("0" & SbCnt, 2)), "", 0, "#0.00", 1)
        Next

        'DEDUCTION COLUMN ADDING
        gsSql = "select * from BbPAGen..PrVarMas where cVarType = 'D' and cVarCode > 'D003' order by cDeduType, cVarCode "
        Dim gDataSetDedu As New DataSet
        Call DataSet_Filling(gDataSetDedu, gsSql)
        DeduColMax = gDataSetDedu.Tables(0).Rows.Count
        For Each DtRw As DataRow In gDataSetDedu.Tables(0).Rows
            Call Grid_Coloum(grdSalary, True, False, 32, 64, ("DeCalc" & Strings.Right(DtRw("cVarCode"), 2)), (DtRw("cVarName") & Chr(13) & " Base"), 70, "#0.00", 1)
            grdSalary.Columns("DeCalc" & Strings.Right(DtRw("cVarCode"), 2)).HeaderCell.Tag = DtRw("cVarType") & DtRw("cEarnType")
            Call Grid_Coloum(grdSalary, (IIf(DtRw("cDeduType") <> "A", False, True)), True, 32, 64, ("Dedu" & Strings.Right(DtRw("cVarCode"), 2)), (DtRw("cVarName") & Chr(13) & " Deduct"), 70, "#0.00", 1)
            grdSalary.Columns("Dedu" & Strings.Right(DtRw("cVarCode"), 2)).HeaderCell.Tag = DtRw("cVarCode")
            DRow = TbEarnDedu.NewRow
            DRow("ClNo") = Strings.Right(DtRw("cVarCode"), 2)
            DRow("VarCd") = DtRw("cVarCode")
            DRow("VarType") = DtRw("cVarType") & DtRw("cDeduType")
            DRow("SalTabCol1") = "DeCalc" & Strings.Right(DtRw("cVarCode"), 2)
            DRow("SalTabCol2") = "Dedu" & Strings.Right(DtRw("cVarCode"), 2)
            DRow("PfFlag") = False
            DRow("EsiFlag") = False
            DRow("OtFlag") = False
            TbEarnDedu.Rows.Add(DRow)
        Next
        grdSalary.Refresh()



        'BRANCH TABLE
        ContBran.Items.Clear()
        ContBran.Items.Add("ALL")
        ContBran.Items(0).Tag = "ALL"
        gsSql = "select * from BbPAGen..PrBranMas where cBranCode <> 'A0' order by cBranName "
        Sb = 1
        Dim gDsBran As New DataSet
        DataSet_Filling(gDsBran, gsSql)
        For Each DtRw As DataRow In gDsBran.Tables(0).Rows
            ContBran.Items.Add(DtRw("cBranName"))
            ContBran.Items(Sb).Tag = DtRw("cBranCode")
            Sb += 1
        Next

        'DEPARTMENT
        ContDept.Items.Clear()
        ContDept.Items.Add("ALL")
        ContDept.Items(0).Tag = "ALL"
        gsSql = "select * from BbPAGen..PrDeptMas where cDeptCode <> 'A0' order by cDeptName "
        Sb = 1
        Dim gDsDept As New DataSet
        DataSet_Filling(gDsDept, gsSql)
        For Each DtRw As DataRow In gDsDept.Tables(0).Rows
            ContDept.Items.Add(DtRw("cDeptName"))
            ContDept.Items(Sb).Tag = DtRw("cDeptCode")
            Sb += 1
        Next

    End Sub

    Private Sub frmTrnPayCalc_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Me.MdiParent = MDI
        Me.Dock = DockStyle.Fill
        MDI.MenuStrip.Visible = False
        MDI.ToolStripLabel1.Text = "PAY CALCULATION - FORTNIGHT (15 DAYS)"
        MDI.ToolStripLabel3.Text = ""
        Call GridStruct()
        Call pprReset()

        gsSql = "select * from BbPAGen..PrParam "
        Dim gDsPara As New DataSet
        DataSet_Filling(gDsPara, gsSql)
        If gDsPara.Tables(0).Rows.Count > 0 Then
            If gDsPara.Tables(0).Rows(0).Item("cDaDiffVar") = "E003" Then
                VdaFlg = True
            Else
                VdaFlg = False
            End If
            RouType = gDsPara.Tables(0).Rows(0).Item("cRofType")
        End If
    End Sub

   

    Private Sub EmpFill()
        txtFortDays.ReadOnly = False
        Me.Cursor = System.Windows.Forms.Cursors.WaitCursor

        TbEmplDetl.Clear()
        If Mode = "ADD" Then
            gsSql = "exec BbPayroll..Sp_Fortnight_Emp_New '" & Format(FrotFrom, "yyyy/MM/dd") & "', '" & Format(FrotTo, "yyyy/MM/dd") & "'"
        ElseIf Mode = "MOD" Or Mode = "DEL" Or Mode = "FIND" Then
            gsSql = "exec BbPayroll..Sp_Fortnight_Emp_Mod '" & Format(FrotFrom, "yyyy/MM/dd") & "', '" & Format(FrotTo, "yyyy/MM/dd") & "'"
        Else
            Exit Sub
        End If
        Dim gDsNewMod As New DataSet
        DataSet_Filling(gDsNewMod, gsSql)
        If gDsNewMod.Tables(0).Rows.Count > 0 Then
            PanelEmployee.Visible = True
            For Each DtRw As DataRow In gDsNewMod.Tables(0).Rows
                Row1 = TbEmplDetl.NewRow()
                Row1.Item("FSel") = False
                Row1.Item("FEmpCd") = DtRw("cEmpCode")
                Row1.Item("FEnrl") = Val(DtRw("cTickNo"))
                Row1.Item("FEmpName") = DtRw("cEmpName")
                Row1.Item("FDept") = DtRw("cDeptName")
                Row1.Item("FDesg") = DtRw("cDesgName")
                Row1.Item("FCatg") = DtRw("cCatgName")  '
                Row1.Item("FCadre") = IIf(DtRw("cCadre").ToString.Trim = "S", "STAFF", "WORKER")
                Row1.Item("FWork") = IIf(DtRw("bWorking") = True, "YES", "NO")
                Row1.Item("FBrn") = DtRw("cBranName")
                Row1.Item("FWkOff") = DtRw("nWeekOff")
                'Row1.Item("FIncDoc") = DtRw("nIncDoc")
                If DtRw("cAttnFrom") = "F" Then
                    Row1.Item("FAttFrom") = "REGULAR"
                ElseIf DtRw("cAttnFrom") = "H" Then
                    Row1.Item("FAttFrom") = "HOUR"
                Else
                    Row1.Item("FAttFrom") = "MANUAL"
                End If
                If DtRw("cMonDly").ToString.Trim = "M" Then
                    Row1.Item("FSalCalc") = "MONTHLY"
                Else
                    If DtRw("cAttnFrom") <> "H" Then
                        Row1.Item("FSalCalc") = "DAILY"
                    Else
                        Row1.Item("FSalCalc") = "HOUR"
                    End If
                End If
                TbEmplDetl.Rows.Add(Row1)
            Next
        Else
            MessageBox.Show("Record Not Found...", "Pay Calculate", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Call pprReset()
        End If
        lblEmpName.Visible = True
        txtEmpName.Visible = True
        txtBranch.Visible = True
        txtDept.Visible = True
        lblBran.Visible = True
        lblDept.Visible = True

        Me.Cursor = System.Windows.Forms.Cursors.Arrow
    End Sub

    Public Sub New()

        ' This call is required by the Windows Form Designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.

    End Sub

    Private Sub SalaryToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SalaryToolStripMenuItem.Click

        Dim TestFlg As Boolean
        If Mode = "ADD" Or Mode = "MOD" Or Mode = "DEL" Or Mode = "FIND" Then
            TbEmplDetl.GetChanges()
            grdEmployee.Refresh()
            TestFlg = False
            For Each drow As DataRow In TbEmplDetl.Rows
                If drow("FSel") Then
                    TestFlg = True
                    Exit For
                End If
            Next

            If TestFlg Then
                lblEmpName.Visible = False
                txtEmpName.Visible = False
                txtBranch.Visible = False
                txtDept.Visible = False
                lblBran.Visible = False
                lblDept.Visible = False
                MDI.TsbSave.Enabled = False
                PanelEmployee.Visible = False
                txtEmpName.Text = ""
                If Mode = "ADD" Then
                    Call NewMode_Fill()
                Else
                    Call Retrieve_Detail()
                End If
                MDI.TsbSave.Enabled = True
            Else
                MessageBox.Show("Should be Select Minimum One Employee...")
            End If
        End If
    End Sub

    Private Sub SelectToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SelectToolStripMenuItem.Click
        If Mode = "ADD" Or Mode = "MOD" Or Mode = "DEL" Or Mode = "FIND" Then
            If grdEmployee.SelectedCells(0).RowIndex < grdEmployee.SelectedCells(grdEmployee.SelectedCells.Count - 1).RowIndex Then
                MinRow = grdEmployee.SelectedCells(0).RowIndex
                MaxRow = grdEmployee.SelectedCells(grdEmployee.SelectedCells.Count - 1).RowIndex
            Else
                MaxRow = grdEmployee.SelectedCells(0).RowIndex
                MinRow = grdEmployee.SelectedCells(grdEmployee.SelectedCells.Count - 1).RowIndex
            End If
            For SbCnt = MinRow To MaxRow
                grdEmployee.Rows(SbCnt).Cells("FSel").Value = True
                grdEmployee.Rows(SbCnt).Selected = False
            Next
            grdEmployee.Rows(MinRow).Cells("FEnrl").Selected = True
            grdEmployee.Refresh()
            grdEmployee.Focus()
        End If
    End Sub



    Private Sub DeselectToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DeselectToolStripMenuItem.Click
        If Mode = "ADD" Or Mode = "MOD" Or Mode = "DEL" Or Mode = "FIND" Then
            If grdEmployee.SelectedCells(0).RowIndex < grdEmployee.SelectedCells(grdEmployee.SelectedCells.Count - 1).RowIndex Then
                MinRow = grdEmployee.SelectedCells(0).RowIndex
                MaxRow = grdEmployee.SelectedCells(grdEmployee.SelectedCells.Count - 1).RowIndex
            Else
                MaxRow = grdEmployee.SelectedCells(0).RowIndex
                MinRow = grdEmployee.SelectedCells(grdEmployee.SelectedCells.Count - 1).RowIndex
            End If
            For SbCnt = MinRow To MaxRow
                grdEmployee.Rows(SbCnt).Cells("FSel").Value = False
                grdEmployee.Rows(SbCnt).Selected = False
            Next
            grdEmployee.Rows(MinRow).Cells("FEnrl").Selected = True
            grdEmployee.Refresh()
            grdEmployee.Focus()
        End If
    End Sub

    Private Sub Advance_Recv(ByVal EmpCdCd As String, ByVal VarCdCd As String, ByVal RecAmtAmt As Double, ByVal ActulAmt As Double)
        '    AdvFrLs = 0
        '    AdvPost = 0
        '    BalPost = 0
        '    LoopCnt = 0
        '    BegDt = CDate(Trim(CurYear) & "/" & Trim(CurMon) & "/28")
        '    gsSql = "select * from PrAdvMas where cEmpCode = '" & EmpCdCd & "' and cActive = 'Y' and cVarCode = '" & VarCdCd _
        '            & "' and lRePayDt <= '" & Format(BegDt, "yyyy/MM/dd") & "' "
        '    If Rs2.State = 1 Then Rs2.Close()
        '    Rs2.Open(gsSql, gConnection, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockReadOnly)
        '    If Rs2.RecordCount = 1 Then
        '        gsSql = "insert into PrAdvRecv(cDivCode, cYear, cMonth, cEmpCode, nABISno, cAdvLoan, " _
        '                & "cVarCode, nRecvAmt) values('" & DivCode & "','" & Trim(CurYear) & "','" _
        '                & Trim(CurMon) & "','" & Trim(EmpCdCd) & "'," & Val(Rs2("nABISno").Value) _
        '                & ",'" & Trim(Rs2("cAdvLoan").Value) & "','" & Trim(VarCdCd) _
        '                & "'," & RecAmtAmt & ")"
        '        gConnection.Execute(gsSql)
        '    ElseIf Rs2.RecordCount > 1 Then
        '        'THE ADVANCE RECOVER AMOUNT AND ACTUAL ADVANCE EMI IS EQUAL
        '        If ActulAmt = RecAmtAmt Then
        '            Rs2.MoveFirst()
        '            While Not Rs2.EOF
        '                AdvFrLs = 0
        '                'ADVANCE FIRST INTALMENT
        '                If Rs2("cAdvLoan").Value = "B" Then
        '                    If Rs2("cFlFlag").Value = "F" And Rs2("nPaidInst").Value = 0 Then
        '                        AdvFrLs = Val(Rs2("nFlInst").Value)
        '                    Else
        '                        If Rs2("nInsAmt").Value <= (Rs2("nAdvAmt").Value - (Rs2("nRecAmt").Value + Rs2("nPreAmt").Value + Rs2("nPreAmt").Value)) Then
        '                            AdvFrLs = Rs2("nInsAmt").Value
        '                        Else
        '                            AdvFrLs = (Rs2("nAdvAmt").Value - (Rs2("nRecAmt").Value + Rs2("nPreAmt").Value + Rs2("nPreAmt").Value))
        '                        End If
        '                    End If
        '                Else
        '                    AdvFrLs = Rs2("nInsAmt").Value
        '                End If
        '                gsSql = "insert into PrAdvRecv(cDivCode, cYear, cMonth, cEmpCode, nABISno, cAdvLoan, " _
        '                        & "cVarCode, nRecvAmt) values('" & DivCode & "','" & Trim(CurYear) & "','" _
        '                        & Trim(CurMon) & "','" & Trim(EmpCdCd) & "'," & Val(Rs2("nABISno").Value) _
        '                        & ",'" & Trim(Rs2("cAdvLoan").Value) & "','" & Trim(VarCdCd) _
        '                        & "'," & Val(AdvFrLs) & ")"
        '                gConnection.Execute(gsSql)
        '                Rs2.MoveNext()
        '            End While
        '            'ADVANCE RECOVER AMOUNT LESS THAN ACTUAL ADVANCE EMI
        '        ElseIf RecAmtAmt < ActulAmt Then
        '            AdvPost = RecAmtAmt
        '            Rs2.MoveFirst()
        '            While Not Rs2.EOF And AdvPost > 0
        '                AdvFrLs = 0
        '                'ADVANCE FIRST INTALMENT
        '                If Rs2("cAdvLoan").Value = "B" Then
        '                    If Rs2("cFlFlag").Value = "F" And Rs2("nPaidInst").Value = 0 Then
        '                        AdvFrLs = Val(Rs2("nFlInst").Value)
        '                    Else
        '                        If Rs2("nInsAmt").Value <= (Rs2("nAdvAmt").Value - (Rs2("nRecAmt").Value + Rs2("nPreAmt").Value + Rs2("nPreAmt").Value)) Then
        '                            AdvFrLs = Rs2("nInsAmt").Value
        '                        Else
        '                            AdvFrLs = (Rs2("nAdvAmt").Value - (Rs2("nRecAmt").Value + Rs2("nPreAmt").Value + Rs2("nPreAmt").Value))
        '                        End If
        '                    End If
        '                Else
        '                    AdvFrLs = Val(Rs2("nInsAmt").Value)
        '                End If
        '                If AdvFrLs > AdvPost Then AdvFrLs = AdvPost
        '                gsSql = "insert into PrAdvRecv(cDivCode, cYear, cMonth, cEmpCode, nABISno, cAdvLoan, " _
        '                        & "cVarCode, nRecvAmt) values('" & DivCode & "','" & Trim(CurYear) & "','" _
        '                        & Trim(CurMon) & "','" & Trim(EmpCdCd) & "'," & Val(Rs2("nABISno").Value) _
        '                        & ",'" & Trim(Rs2("cAdvLoan").Value) & "','" & Trim(VarCdCd) _
        '                        & "'," & AdvFrLs & ")"
        '                gConnection.Execute(gsSql)
        '                AdvPost = AdvPost - AdvFrLs
        '                Rs2.MoveNext()
        '            End While
        '            'ADVANCE RECOVER AMOUNT GRATER THAN ACTUAL ADVANCE EMI
        '        Else
        '            BalPost = RecAmtAmt - ActulAmt
        '            AdvPost = BalPost
        '            LoopCnt = 1
        '            Rs2.MoveFirst()
        '            While Not Rs2.EOF
        '                AdvFrLs = 0
        '                'ADVANCE FIRST INTALMENT
        '                If Rs2("cAdvLoan").Value = "B" Then
        '                    If Rs2("cFlFlag").Value = "F" And Rs2("nPaidInst").Value = 0 Then
        '                    Else
        '                        If Rs2("nInsAmt").Value <= (Rs2("nAdvAmt").Value - (Rs2("nRecAmt").Value + Rs2("nPreAmt").Value + Rs2("nPreAmt").Value)) Then
        '                            AdvFrLs = Rs2("nInsAmt").Value
        '                        Else
        '                            AdvFrLs = (Rs2("nAdvAmt").Value - (Rs2("nRecAmt").Value + Rs2("nPreAmt").Value + Rs2("nPreAmt").Value))
        '                        End If
        '                    End If
        '                Else
        '                    AdvFrLs = Val(Rs2("nInsAmt").Value)
        '                End If
        '                If AdvPost > 0 Then
        '                    If LoopCnt = Rs2.RecordCount Then
        '                        BalPost = AdvPost
        '                    Else
        '                        BalPost = Rs2("nAdvAmt").Value - (Rs2("nRecAmt").Value + Rs2("nPreAmt").Value + Rs2("nCanAmt").Value + Val(AdvFrLs))
        '                        If AdvPost < BalPost Then
        '                            BalPost = AdvPost
        '                            AdvPost = 0
        '                        Else
        '                            AdvPost = AdvPost - BalPost
        '                        End If
        '                    End If
        '                Else
        '                    BalPost = 0
        '                End If
        '                gsSql = "insert into PrAdvRecv(cDivCode, cYear, cMonth, cEmpCode, nABISno, cAdvLoan, " _
        '                        & "cVarCode, nRecvAmt) values('" & DivCode & "','" & Trim(CurYear) & "','" _
        '                        & Trim(CurMon) & "','" & Trim(EmpCdCd) & "'," & Val(Rs2("nABISno").Value) _
        '                        & ",'" & Trim(Rs2("cAdvLoan").Value) & "','" & Trim(VarCdCd) _
        '                        & "'," & Val(AdvFrLs) + Val(BalPost) & ")"
        '                gConnection.Execute(gsSql)
        '                LoopCnt = LoopCnt + 1
        '                Rs2.MoveNext()
        '            End While
        '        End If
        '    End If
    End Sub

    Private Sub NewMode_Fill()
        PanelEmployee.Visible = False
        Me.Cursor = System.Windows.Forms.Cursors.WaitCursor
        Me.Refresh()
        gsSql = "Delete from BbAtten..PrRepoEmp"
        LineDeleteAdapeter(gsSql)
        For Each SdRow As DataRow In TbEmplDetl.Rows
            If SdRow("FSel") Then
                gsSql = "insert into BbAtten..PrRepoEmp(cEmpCode) values('" & SdRow("FEmpCd") & "')"
                LineInsertAdapeter(gsSql)
            End If
        Next
        gsSql = "exec BbPayroll..sp_Pay_Calc_Fort_New '" & Format(FrotFrom, "yyyy/MM/dd") & "', '" & Format(FrotTo, "yyyy/MM/dd") & "'"
        Dim gDsSalNew As New DataSet
        DataSet_Filling(gDsSalNew, gsSql)
        For Each DtRw As DataRow In gDsSalNew.Tables(0).Rows
            DRow = TbSalaryDetl.NewRow()
            DRow("SlEmpCd") = DtRw("cEmpCode")
            DRow("SlCatgCd") = DtRw("cCatg")
            DRow("SlEnroll") = Val(DtRw("cTickNo"))
            DRow("SlEmpName") = DtRw("cEmpName")
            DRow("SlBranName") = DtRw("cBranName")
            DRow("SlDeptName") = DtRw("cDeptName")
            DRow("SlCatgName") = DtRw("cCatgName")
            DRow("SlSalDay") = DtRw("nSalDay")
            DRow("SlSalHour") = DtRw("nSalHour")
            DRow("SlPerDayWg") = DtRw("nPerDaySal")
            DRow("SlOtHour") = DtRw("nOtHour")
            DRow("SlOtEarn") = DtRw("nOtHour") * (DtRw("nPerDaySal") / 8.0)
            DRow("SlInsenPer") = DtRw("nAttInsenPer")
            DRow("SlInsenEarn") = DtRw("nAttInsenEarn")
            DRow("GrossAmt") = DtRw("nGross")
            DRow("DeduAmt") = DtRw("nDeduct")
            DRow("RoundOff") = DtRw("nRof")
            DRow("NetAmt") = DtRw("nNet")
            DRow("ErBase01") = DtRw("nErnBase01")
            DRow("Earn01") = DtRw("nErnRate01")
            DRow("SlFoodAlw") = 0

            'DEDUCTION BASE
            DRow("DeCalc01") = DtRw("nDedBase01")
            DRow("DeCalc02") = DtRw("nDedBase02")
            DRow("DeCalc03") = DtRw("nDedBase03")
            DRow("DeCalc04") = DtRw("nDedBase04")
            DRow("DeCalc05") = DtRw("nDedBase05")
            DRow("DeCalc06") = DtRw("nDedBase06")
            DRow("DeCalc07") = DtRw("nDedBase07")
            DRow("DeCalc08") = DtRw("nDedBase08")
            DRow("DeCalc09") = DtRw("nDedBase09")
            DRow("DeCalc10") = DtRw("nDedBase10")
            DRow("DeCalc11") = DtRw("nDedBase11")
            DRow("DeCalc12") = DtRw("nDedBase12")
            DRow("DeCalc13") = DtRw("nDedBase13")
            DRow("DeCalc14") = DtRw("nDedBase14")
            DRow("DeCalc15") = DtRw("nDedBase15")
            DRow("DeCalc16") = DtRw("nDedBase16")
            DRow("DeCalc17") = DtRw("nDedBase17")
            DRow("DeCalc18") = DtRw("nDedBase18")
            DRow("DeCalc19") = DtRw("nDedBase19")
            DRow("DeCalc20") = DtRw("nDedBase20")
            'DECUCTION RATE
            DRow("Dedu01") = DtRw("nDedRate01")
            DRow("Dedu02") = DtRw("nDedRate02")
            DRow("Dedu03") = DtRw("nDedRate03")
            DRow("Dedu04") = DtRw("nDedRate04")
            DRow("Dedu05") = DtRw("nDedRate05")
            DRow("Dedu06") = DtRw("nDedRate06")
            DRow("Dedu07") = DtRw("nDedRate07")
            DRow("Dedu08") = DtRw("nDedRate08")
            DRow("Dedu09") = DtRw("nDedRate09")
            DRow("Dedu10") = DtRw("nDedRate10")
            DRow("Dedu11") = DtRw("nDedRate11")
            DRow("Dedu12") = DtRw("nDedRate12")
            DRow("Dedu13") = DtRw("nDedRate13")
            DRow("Dedu14") = DtRw("nDedRate14")
            DRow("Dedu15") = DtRw("nDedRate15")
            DRow("Dedu16") = DtRw("nDedRate16")
            DRow("Dedu17") = DtRw("nDedRate17")
            DRow("Dedu18") = DtRw("nDedRate18")
            DRow("Dedu19") = DtRw("nDedRate19")
            DRow("Dedu20") = DtRw("nDedRate20")
            TbSalaryDetl.Rows.Add(DRow)
        Next
        Me.Cursor = System.Windows.Forms.Cursors.Arrow
        'For Each DRow In TbEmplDetl.Rows
        '    EmplPfCeil = 0
        '    EmplEsiCeil = 0
        '    OtPerDay = 0
        '    If DRow("FSel") = True Then
        '        gsSql = "select a.cCatg, a.cTickNo, a.cEmpName, b.cDeptAbbr, c.cCatgName, a.cPfFlag, a.bEsiElig, " _
        '                & "c.cMonDly, a.nEePfCeil, a.nEePfPer, a.nErPfCeil, a.nErPfPer, " _
        '                & "a.nErFpfPer, a.nEeEsiPer, a.nErEsiPer, d.*, e.ndurTime, e.nMBrkTime from BbPAGen..PrEmpMas a, " _
        '                & "BbPAGen..PrDeptMas b, BbPAGen..PrCategory c, BbPayRoll..PrAttnHead d, BbAtten..PrShiftMas e " _
        '                & "where a.cEmpCode = '" & DRow("FEmpCd") & "' and b.cDeptCode = a.cDeptCode and " _
        '                & "c.cCatg = a.cCatg and d.cEmpCode = a.cEmpCode and d.cYear = '" _
        '                & CurYear & "' and cMonth = '" & CurMon & "' and e.cShift = a.cGenCode "
        '        If Rs.State = 1 Then Rs.Close()
        '        Rs.Open(gsSql, gConnection, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockReadOnly)
        '        If Rs.RecordCount > 0 Then
        '            Rs.MoveFirst()
        '            While Not Rs.EOF
        '                Row1 = TbSalaryDetl.NewRow()
        '                Row1.Item("SlEmpCd") = DRow("FEmpCd")
        '                Row1.Item("IncrementDoc") = DRow("FIncDoc")
        '                Row1.Item("SlCatgCd") = Rs("cCatg").Value
        '                Row1.Item("SlEnroll") = Rs("cTickNo").Value
        '                Row1.Item("SlEmpName") = Rs("cEmpName").Value
        '                Row1.Item("SlDeptName") = Rs("cDeptAbbr").Value
        '                Row1.Item("SlCatgName") = Rs("cCatgName").Value
        '                If Rs("cMonDly").Value.ToString.Trim = "M" Then
        '                    Row1.Item("SlSalType") = "Monthly"
        '                Else
        '                    Row1.Item("SlSalType") = "Daily"
        '                    'If Rs("cAttnFrom").Value <> "H" Then
        '                    '    Row1.Item("SlSalType") = "Daily"
        '                    'Else
        '                    '    Row1.Item("SlSalType") = "Hour"
        '                    'End If
        '                End If
        '                Row1.Item("SlEePfCeil") = Rs("nEePfCeil").Value
        '                Row1.Item("SlEePfPer") = Rs("nEePfPer").Value
        '                Row1.Item("SlErPfCeil") = Rs("nErPfCeil").Value
        '                Row1.Item("SlErPfPer") = Rs("nErPfPer").Value
        '                Row1.Item("SlErFpfPer") = Rs("nErFpfPer").Value
        '                Row1.Item("SlEeEsiPer") = Rs("nEeEsiPer").Value
        '                Row1.Item("SlErEsiPer") = Rs("nErEsiPer").Value
        '                Row1.Item("TotWork") = Rs("nTotWork").Value
        '                Row1.Item("SlSalDay") = Rs("nSalDay").Value  '
        '                Row1.Item("SlSalHour") = Rs("nPfDay").Value
        '                Row1.Item("SlEsiDay") = Rs("nEsiDay").Value
        '                Row1.Item("SlOtDay") = Rs("nOtDay").Value
        '                Row1.Item("SlPerDayWg") = 0
        '                Row1.Item("SlOtEarn") = 0
        '                Row1.Item("SlErPfAmt") = 0
        '                Row1.Item("SlErFpfAmt") = 0
        '                Row1.Item("SlErEsiAmt") = 0
        '                Row1.Item("GrossAmt") = 0
        '                Row1.Item("DeduAmt") = 0
        '                Row1.Item("RoundOff") = 0
        '                Row1.Item("NetAmt") = 0
        '                ShiftTotalMin = (Rs("ndurTime").Value - Rs("nMBrkTime").Value) / 60
        '                For Sb = 1 To EarnColMax
        '                    Row1.Item(("ErBase" & Strings.Right("0" & Sb, 2))) = 0
        '                    Row1.Item(("Earn" & Strings.Right("0" & Sb, 2))) = 0
        '                Next
        '                For Sb = 1 To DeduColMax
        '                    Row1.Item(("DeCalc" & Strings.Right("0" & Sb, 2))) = 0
        '                    Row1.Item(("Dedu" & Strings.Right("0" & Sb, 2))) = 0
        '                Next
        '                'EARN DEDU MAST
        '                gsSql = "select * from BbPAGen..PrEarnDedu where cEmpCode = '" & DRow("FEmpCd") & "' "
        '                If Rs1.State = 1 Then Rs1.Close()
        '                Rs1.Open(gsSql, gConnection, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockReadOnly)
        '                If Rs1.RecordCount > 0 Then
        '                    Rs1.MoveFirst()
        '                    While Not Rs1.EOF
        '                        For Each VRow In TbEarnDedu.Rows
        '                            If Rs1("cVarCode").Value.ToString.Trim = VRow("VarCd") Then
        '                                If Rs("cMonDly").Value.ToString.Trim = "M" Then
        '                                    Row1.Item(VRow("SalTabCol1")) = Rs1("nEDAmt").Value
        '                                Else
        '                                    If VRow("VarType") = "EA" Then
        '                                        Row1.Item(VRow("SalTabCol1")) = Rs1("nEDAmt").Value * Rs("nTotWork").Value
        '                                        'If Rs("cAttnFrom").Value <> "H" Then
        '                                        '    Row1.Item(VRow("SalTabCol1")) = Rs1("nEDAmt").Value * Rs("nTotWork").Value
        '                                        'Else
        '                                        '    Row1.Item(VRow("SalTabCol1")) = 0   'HOUR BASIC SALARY PEOPLE NOT CALCULATE BASE AMOUNT
        '                                        'End If

        '                                    Else
        '                                        Row1.Item(VRow("SalTabCol1")) = Rs1("nEDAmt").Value
        '                                    End If
        '                                End If
        '                                If VRow("VarType") = "EA" Then
        '                                    Row1.Item(VRow("SalTabCol2")) = (Row1.Item(VRow("SalTabCol1")) / Rs("nTotWork").Value) * Rs("nSalDay").Value
        '                                    'If Rs("cAttnFrom").Value <> "H" Then
        '                                    '    Row1.Item(VRow("SalTabCol2")) = (Row1.Item(VRow("SalTabCol1")) / Rs("nTotWork").Value) * Rs("nSalDay").Value
        '                                    'Else
        '                                    '    Row1.Item(VRow("SalTabCol2")) = (Rs1("nEDAmt").Value / 8) * Rs("nSalDay").Value 'HOUR BASIC SALARY 
        '                                    'End If

        '                                ElseIf VRow("VarType") = "EB" Then
        '                                    Row1.Item(VRow("SalTabCol2")) = Rs1("nEDAmt").Value
        '                                ElseIf VRow("VarType") = "ED" Then
        '                                    Row1.Item(VRow("SalTabCol2")) = Rs1("nEDAmt").Value
        '                                End If
        '                                If VRow("PfFlag") = True Then
        '                                    If Rs("cAttnFrom").Value <> "H" Then
        '                                        EmplPfCeil += (Row1.Item(VRow("SalTabCol1")) / Rs("nTotWork").Value) * Rs("nPfDay").Value
        '                                    Else
        '                                        EmplPfCeil += (Row1.Item(VRow("SalTabCol1")) / Rs("nTotWork").Value) * Rs("nSalDay").Value 'HOUR BASIC PF 
        '                                    End If
        '                                End If
        '                                If VRow("EsiFlag") = True Then
        '                                    If Rs("cAttnFrom").Value <> "H" Then
        '                                        EmplEsiCeil += (Row1.Item(VRow("SalTabCol1")) / Rs("nTotWork").Value) * Rs("nEsiDay").Value
        '                                    Else
        '                                        EmplEsiCeil += (Row1.Item(VRow("SalTabCol1")) / Rs("nTotWork").Value) * Rs("nEsiDay").Value   'HOUR BASIC ESI - no changer for regular and hours
        '                                    End If
        '                                End If
        '                                If VRow("OtFlag") = True Then
        '                                    OtPerDay += Rs1("nEDAmt").Value
        '                                End If
        '                                Exit For
        '                            End If
        '                        Next
        '                        Rs1.MoveNext()
        '                    End While
        '                End If
        '                'OT PER DAY
        '                If Rs("cMonDly").Value.ToString.Trim = "M" Then
        '                    OtPerDay = OtPerDay / Rs("nTotWork").Value
        '                End If
        '                Row1.Item("SlPerDayWg") = OtPerDay
        '                Row1.Item("SlOtEarn") = Row1.Item("SlOtDay") * (OtPerDay / 8)   ' ShiftTotalMin)
        '                'PF CEILING
        '                If Rs("cPfFlag").Value.ToString.Trim = "C" Then
        '                    For Each VRow In TbEarnDedu.Rows
        '                        If VRow("VarCd") = "D001" Then
        '                            Row1.Item(VRow("SalTabCol1")) = EmplPfCeil
        '                            'employee
        '                            If Rs("nEePfCeil").Value > 0 Then
        '                                If Rs("nEePfCeil").Value < EmplPfCeil Then
        '                                    Row1.Item(VRow("SalTabCol2")) = Math.Ceiling((Rs("nEePfCeil").Value * Rs("nEePfPer").Value) / 100)
        '                                Else
        '                                    Row1.Item(VRow("SalTabCol2")) = Math.Ceiling((EmplPfCeil * Rs("nEePfPer").Value) / 100)
        '                                End If
        '                            Else
        '                                Row1.Item(VRow("SalTabCol2")) = Math.Ceiling((EmplPfCeil * Rs("nEePfPer").Value) / 100)
        '                            End If
        '                            'employer
        '                            If Rs("nErPfCeil").Value > 0 Then
        '                                If Rs("nErPfCeil").Value < EmplPfCeil Then
        '                                    Row1.Item("SlErPfAmt") = Math.Round((Rs("nErPfCeil").Value * Rs("nErPfPer").Value) / 100, 0)
        '                                    Row1.Item("SlErFpfAmt") = Math.Round((Rs("nErPfCeil").Value * Rs("nErFpfPer").Value) / 100, 0)
        '                                Else
        '                                    Row1.Item("SlErPfAmt") = Math.Round((EmplPfCeil * Rs("nErPfPer").Value) / 100, 0)
        '                                    Row1.Item("SlErFpfAmt") = Math.Round((EmplPfCeil * Rs("nErFpfPer").Value) / 100, 0)
        '                                End If
        '                            Else
        '                                Row1.Item("SlErPfAmt") = Math.Round((EmplPfCeil * Rs("nErPfPer").Value) / 100, 0)
        '                                Row1.Item("SlErFpfAmt") = Math.Round((EmplPfCeil * Rs("nErFpfPer").Value) / 100, 0)
        '                            End If
        '                            Exit For
        '                        End If
        '                    Next
        '                End If
        '                'ESI CEILING
        '                If Rs("bEsiElig").Value = True Then
        '                    For Each VRow In TbEarnDedu.Rows
        '                        If VRow("VarCd") = "D003" Then
        '                            Row1.Item(VRow("SalTabCol1")) = EmplEsiCeil
        '                            Row1.Item(VRow("SalTabCol2")) = Math.Round((EmplEsiCeil * Rs("nEeEsiPer").Value) / 100, 0)
        '                            Row1.Item("SlErEsiAmt") = Math.Round((EmplEsiCeil * Rs("nErEsiPer").Value) / 100, 0)
        '                            Exit For
        '                        End If
        '                    Next
        '                End If
        '                For Each VRow In TbEarnDedu.Rows
        '                    If VRow("VarCd") = "D004" Then
        '                        Row1.Item(VRow("SalTabCol1")) = Rs("nBrkHr").Value * (OtPerDay / 8) 'ShiftTotalMin)
        '                        Row1.Item(VRow("SalTabCol2")) = Rs("nBrkHr").Value * (OtPerDay / 8) 'ShiftTotalMin)
        '                        Exit For
        '                    End If
        '                Next
        '                'ADVANCE AND BANK LOAN DETAILS
        '                gsSql = "select * from BbPayroll..PrAdvMas where cEmpCode = '" & DRow("FEmpCd") _
        '                        & "' and cAdvLoan = 'B' and cActive = 'Y' and (nRecAmt + nPreAmt + nCanAmt) < nAdvAmt " _
        '                        & " and lRePayDt <= '" & Format(MaxDt, "yyyy/MM/dd") & "' "
        '                gsSql = gsSql & "select * from BbPayroll..PrAdvMas where cEmpCode = '" & DRow("FEmpCd") _
        '                        & "' and cAdvLoan = 'C' and cActive = 'Y' and (nPaidInst + nPreInst + nCanInst) < nTotInst " _
        '                        & " and lRePayDt <= '" & Format(MaxDt, "yyyy/MM/dd") & "' "
        '                If Rs1.State = 1 Then Rs1.Close()
        '                Rs1.Open(gsSql, gConnection, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockReadOnly)
        '                If Rs1.RecordCount > 0 Then
        '                    Rs1.MoveFirst()
        '                    While Not Rs1.EOF
        '                        For Each VRow In TbEarnDedu.Rows
        '                            If Rs1("cVarCode").Value.ToString.Trim = VRow("VarCd") Then
        '                                If Rs1("cAdvLoan").Value = "B" Then
        '                                    If Rs1("cFlFlag").Value = "F" And Rs1("nPaidInst").Value = 0 Then
        '                                        Row1.Item(VRow("SalTabCol1")) += Rs1("nFlInst").Value
        '                                    Else
        '                                        If Rs1("nInsAmt").Value <= (Rs1("nAdvAmt").Value - (Rs1("nRecAmt").Value + Rs1("nPreAmt").Value + Rs1("nPreAmt").Value)) Then
        '                                            Row1.Item(VRow("SalTabCol1")) += Val(Rs1("nInsAmt").Value)
        '                                        Else
        '                                            Row1.Item(VRow("SalTabCol1")) += Val((Rs1("nAdvAmt").Value - (Rs1("nRecAmt").Value + Rs1("nPreAmt").Value + Rs1("nPreAmt").Value)))
        '                                        End If
        '                                    End If
        '                                Else
        '                                    Row1.Item(VRow("SalTabCol1")) += Val(Rs1("nInsAmt").Value)
        '                                End If
        '                                Row1.Item(VRow("SalTabCol2")) = Row1.Item(VRow("SalTabCol1"))
        '                                Exit For
        '                            End If
        '                        Next
        '                        Rs1.MoveNext()
        '                    End While
        '                End If
        '                For Each VRow In TbEarnDedu.Rows
        '                    If Strings.Left(VRow("VarCd"), 1) = "E" Then
        '                        Row1.Item("GrossAmt") += Row1.Item(VRow("SalTabCol2"))
        '                    Else
        '                        Row1.Item("DeduAmt") += Row1.Item(VRow("SalTabCol2"))
        '                    End If
        '                Next
        '                Row1.Item("GrossAmt") += Row1.Item("SlOtEarn")
        '                Row1.Item("RoundOff") = 0
        '                Row1.Item("NetAmt") = Math.Round(Row1.Item("GrossAmt") - Row1.Item("DeduAmt"), 0)
        '                If RouType = "T" Then
        '                    Row1.Item("NetAmt") = Math.Round(Row1.Item("NetAmt") / 10, 0)
        '                    Row1.Item("NetAmt") = Row1.Item("NetAmt") * 10
        '                ElseIf RouType = "F" Then
        '                    Row1.Item("NetAmt") = Math.Floor(Row1.Item("NetAmt") / 10)
        '                    Row1.Item("NetAmt") = Row1.Item("NetAmt") * 10
        '                    Row1.Item("RoundOff") = (Row1.Item("GrossAmt") - Row1.Item("DeduAmt")) - Row1.Item("NetAmt")
        '                    If Row1.Item("RoundOff") >= 2.5 And Row1.Item("RoundOff") < 7.5 Then
        '                        Row1.Item("NetAmt") = Row1.Item("NetAmt") + 5
        '                    ElseIf Row1.Item("RoundOff") >= 7.5 Then
        '                        Row1.Item("NetAmt") = Row1.Item("NetAmt") + 10
        '                    End If
        '                End If
        '                Row1.Item("RoundOff") = Row1.Item("NetAmt") - (Row1.Item("GrossAmt") - Row1.Item("DeduAmt"))

        '                TbSalaryDetl.Rows.Add(Row1)
        '                Rs.MoveNext()
        '            End While
        '        End If
        '    End If
        'Next
        'Me.Cursor = System.Windows.Forms.Cursors.Arrow
    End Sub

    Public Sub Retrieve_Detail()
        PanelEmployee.Visible = False
        Me.Cursor = System.Windows.Forms.Cursors.WaitCursor
        Me.Refresh()
        gsSql = "Delete from BbAtten..PrRepoEmp"
        LineDeleteAdapeter(gsSql)
        For Each SdRow As DataRow In TbEmplDetl.Rows
            If SdRow("FSel") Then
                gsSql = "insert into BbAtten..PrRepoEmp(cEmpCode) values('" & SdRow("FEmpCd") & "')"
                LineInsertAdapeter(gsSql)
            End If
        Next
        gsSql = "exec BbPayroll..sp_Pay_Calc_Fort_Mod '" & FortGroup & "','" & Format(FrotFrom, "yyyy/MM/dd") & "', '" & Format(FrotTo, "yyyy/MM/dd") & "'"
        Dim gDsSalNew As New DataSet
        DataSet_Filling(gDsSalNew, gsSql)
        For Each DtRw As DataRow In gDsSalNew.Tables(0).Rows
            DRow = TbSalaryDetl.NewRow()
            DRow("SlEmpCd") = DtRw("cEmpCode")
            DRow("SlCatgCd") = DtRw("cCatg")
            DRow("SlEnroll") = Val(DtRw("cTickNo"))
            DRow("SlEmpName") = DtRw("cEmpName")
            DRow("SlBranName") = DtRw("cBranName")
            DRow("SlDeptName") = DtRw("cDeptName")
            DRow("SlCatgName") = DtRw("cCatgName")
            DRow("SlSalDay") = DtRw("nSalDay")
            DRow("SlSalHour") = DtRw("nSalHour")
            DRow("SlPerDayWg") = DtRw("nPerDaySal")
            DRow("SlOtHour") = DtRw("nOtHour")
            DRow("SlOtEarn") = DtRw("nOtHour") * (DtRw("nPerDaySal") / 8.0)
            DRow("SlInsenPer") = DtRw("nAttInsenPer")
            DRow("SlInsenEarn") = DtRw("nAttInsenEarn")
            DRow("GrossAmt") = DtRw("nGross")
            DRow("DeduAmt") = DtRw("nDeduct")
            DRow("RoundOff") = DtRw("nRof")
            DRow("NetAmt") = DtRw("nNet")
            DRow("ErBase01") = DtRw("nErnBase01")
            DRow("Earn01") = DtRw("nErnRate01")
            DRow("SlFoodAlw") = DtRw("nFoodAlw")

            'DEDUCTION BASE
            DRow("DeCalc01") = DtRw("nDedBase01")
            DRow("DeCalc02") = DtRw("nDedBase02")
            DRow("DeCalc03") = DtRw("nDedBase03")
            DRow("DeCalc04") = DtRw("nDedBase04")
            DRow("DeCalc05") = DtRw("nDedBase05")
            DRow("DeCalc06") = DtRw("nDedBase06")
            DRow("DeCalc07") = DtRw("nDedBase07")
            DRow("DeCalc08") = DtRw("nDedBase08")
            DRow("DeCalc09") = DtRw("nDedBase09")
            DRow("DeCalc10") = DtRw("nDedBase10")
            DRow("DeCalc11") = DtRw("nDedBase11")
            DRow("DeCalc12") = DtRw("nDedBase12")
            DRow("DeCalc13") = DtRw("nDedBase13")
            DRow("DeCalc14") = DtRw("nDedBase14")
            DRow("DeCalc15") = DtRw("nDedBase15")
            DRow("DeCalc16") = DtRw("nDedBase16")
            DRow("DeCalc17") = DtRw("nDedBase17")
            DRow("DeCalc18") = DtRw("nDedBase18")
            DRow("DeCalc19") = DtRw("nDedBase19")
            DRow("DeCalc20") = DtRw("nDedBase20")
            'DECUCTION RATE
            DRow("Dedu01") = DtRw("nDedRate01")
            DRow("Dedu02") = DtRw("nDedRate02")
            DRow("Dedu03") = DtRw("nDedRate03")
            DRow("Dedu04") = DtRw("nDedRate04")
            DRow("Dedu05") = DtRw("nDedRate05")
            DRow("Dedu06") = DtRw("nDedRate06")
            DRow("Dedu07") = DtRw("nDedRate07")
            DRow("Dedu08") = DtRw("nDedRate08")
            DRow("Dedu09") = DtRw("nDedRate09")
            DRow("Dedu10") = DtRw("nDedRate10")
            DRow("Dedu11") = DtRw("nDedRate11")
            DRow("Dedu12") = DtRw("nDedRate12")
            DRow("Dedu13") = DtRw("nDedRate13")
            DRow("Dedu14") = DtRw("nDedRate14")
            DRow("Dedu15") = DtRw("nDedRate15")
            DRow("Dedu16") = DtRw("nDedRate16")
            DRow("Dedu17") = DtRw("nDedRate17")
            DRow("Dedu18") = DtRw("nDedRate18")
            DRow("Dedu19") = DtRw("nDedRate19")
            DRow("Dedu20") = DtRw("nDedRate20")
            TbSalaryDetl.Rows.Add(DRow)
        Next
        Me.Cursor = System.Windows.Forms.Cursors.Arrow
        grdSalary.Columns("SlEmpName").Frozen = True
    End Sub

    Private Sub txtEmpl_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtEmpName.TextChanged
        If Mode = "ADD" Or Mode = "MOD" Or Mode = "DEL" Or Mode = "FIND" Then
            If PanelEmployee.Visible = True Then
                Call PlanRow_Filter()
                'TbEmplDetl.DefaultView.RowFilter = "SlEmpName like '%" & txtEmpl.Text.Trim & "%'"
            Else
                'TbSalaryDetl.DefaultView.RowFilter = "SlEmpName like '%" & txtEmpName.Text.Trim & "%'"
            End If

        End If
    End Sub

    Private Sub PlanRow_Filter()
        Try
            QryFilter = ""
            If txtEmpName.Text.Trim <> "" Then
                QryFilter = "FEmpName like '%" & txtEmpName.Text.Trim & "%'"
            End If
            'BRANCH FILTER
            If txtBranch.Text.Trim <> "ALL" Then
                If QryFilter.Trim = "" Then
                    QryFilter = "FBrn = '" & txtBranch.Text.Trim & "'"
                Else
                    QryFilter = QryFilter & " AND FBrn = '" & txtBranch.Text.Trim & "'"
                End If
            End If
            'DEPARTMENT FILTER
            If txtDept.Text.Trim <> "ALL" Then
                If QryFilter.Trim = "" Then
                    QryFilter = "FDept = '" & txtDept.Text.Trim & "'"
                Else
                    QryFilter = QryFilter & " AND FDept = '" & txtDept.Text.Trim & "'"
                End If
            End If

            If QryFilter.Trim = "" Then
                TbEmplDetl.DefaultView.RowFilter = Nothing
            Else
                TbEmplDetl.DefaultView.RowFilter = QryFilter
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub ContBran_ItemClicked(ByVal sender As Object, ByVal e As System.Windows.Forms.ToolStripItemClickedEventArgs) Handles ContBran.ItemClicked
        If Mode = "ADD" Or Mode = "MOD" Then
            txtBranch.Text = e.ClickedItem.Text.Trim
            Call PlanRow_Filter()
        End If
    End Sub

    Private Sub ContDept_ItemClicked(ByVal sender As Object, ByVal e As System.Windows.Forms.ToolStripItemClickedEventArgs) Handles ContDept.ItemClicked
        If Mode = "ADD" Or Mode = "MOD" Then
            txtDept.Text = e.ClickedItem.Text.Trim
            Call PlanRow_Filter()
        End If
    End Sub

    Private Sub txtWeekGroup_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtMonthName.GotFocus
        If Mode <> "" Then
            If txtMonthName.Text.Trim = "" Then
                grdMonthYear.Visible = True
                txtMonthName.ReadOnly = False
            End If
        End If
    End Sub

    Private Sub txtWeekGroup_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtMonthName.KeyDown
        If e.KeyCode = Keys.Down Then
            grdMonthYear.Focus()
        End If
    End Sub

    Private Sub txtWeekGroup_MouseDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles txtMonthName.MouseDoubleClick
        If Mode <> "" Then
            If grdSalary.RowCount = 0 Then
                grdMonthYear.Visible = True
                txtMonthName.ReadOnly = False
            End If
        End If
    End Sub

    Private Sub txtWeekGroup_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtMonthName.TextChanged
        Try
            If Mode <> "" And grdMonthYear.Visible Then
                TbMonthDetl.DefaultView.RowFilter = "MonNm like '%" & txtMonthName.Text.Trim & "%'"
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub grdWkGroup_CellMouseDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellMouseEventArgs) Handles grdMonthYear.CellMouseDoubleClick
        If grdMonthYear.CurrentRow.Index = -1 Then Exit Sub
        If Mode = "ADD" Then
            FrotDay_New_Fill()
        Else
            FrotDay_Mod_Fill()
        End If
    End Sub

    Private Sub FrotDay_New_Fill()
        TbFortDaysDetl.Clear()
        grdMonthYear.Visible = False
        CurYear = grdMonthYear.CurrentRow.Cells("MonYear").Value
        CurMon = Strings.Right("0" & grdMonthYear.CurrentRow.Cells("MonInt").Value.ToString.Trim, 2)
        MinDt = CDate(CurYear & "/" & CurMon & "/01")
        MaxDt = MinDt.AddMonths(1)
        MaxDt = MaxDt.AddDays(-1)
        txtMonthName.Text = grdMonthYear.CurrentRow.Cells("MonNm").Value & "     " & grdMonthYear.CurrentRow.Cells("MonYear").Value
        txtMonthName.ReadOnly = True
        Row1 = TbFortDaysDetl.NewRow()
        Row1("FortDetl") = "First Half - 1 to 15"
        Row1("FrotFrom") = CurYear & "/" & CurMon & "/01"
        Row1("FrotTo") = CurYear & "/" & CurMon & "/15"
        TbFortDaysDetl.Rows.Add(Row1)
        Row1 = TbFortDaysDetl.NewRow()
        Row1("FortDetl") = "Second Half - 16 to " & MaxDt.Day
        Row1("FrotFrom") = CurYear & "/" & CurMon & "/16"
        Row1("FrotTo") = CurYear & "/" & CurMon & "/" & MaxDt.Day
        TbFortDaysDetl.Rows.Add(Row1)
        txtFortDays.Focus()
    End Sub

    Private Sub FrotDay_Mod_Fill()
        TbFortDaysDetl.Clear()
        grdMonthYear.Visible = False
        CurYear = grdMonthYear.CurrentRow.Cells("MonYear").Value
        CurMon = Strings.Right("0" & grdMonthYear.CurrentRow.Cells("MonInt").Value.ToString.Trim, 2)
        MinDt = CDate(CurYear & "/" & CurMon & "/01")
        MaxDt = MinDt.AddMonths(1)
        MaxDt = MaxDt.AddDays(-1)
        txtMonthName.Text = grdMonthYear.CurrentRow.Cells("MonNm").Value & "     " & grdMonthYear.CurrentRow.Cells("MonYear").Value
        txtMonthName.ReadOnly = True
        gsSql = "select distinct cFtGroup from PrPayFtHead where YEAR(lFtStart) = " & CurYear & " AND MONTH(lFtStart) = " & CurMon & " order by cFtGroup "
        Dim gDsFtBrk As New DataSet
        DataSet_Filling(gDsFtBrk, gsSql)
        For Each ChkRw As DataRow In gDsFtBrk.Tables(0).Rows
            If ChkRw("cFtGroup").ToString.Trim = "1" Then
                Row1 = TbFortDaysDetl.NewRow()
                Row1("FortDetl") = "First Half - 1 to 15"
                Row1("FrotFrom") = CurYear & "/" & CurMon & "/01"
                Row1("FrotTo") = CurYear & "/" & CurMon & "/15"
                TbFortDaysDetl.Rows.Add(Row1)
            Else
                Row1 = TbFortDaysDetl.NewRow()
                Row1("FortDetl") = "Second Half - 16 to " & MaxDt.Day
                Row1("FrotFrom") = CurYear & "/" & CurMon & "/16"
                Row1("FrotTo") = CurYear & "/" & CurMon & "/" & MaxDt.Day
                TbFortDaysDetl.Rows.Add(Row1)
            End If
        Next
        txtFortDays.Focus()
    End Sub

    Private Sub txtWeekDay_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtFortDays.GotFocus
        If Mode <> "" Then
            If txtFortDays.Text.Trim = "" Then
                grdFortDays.Visible = True
                txtFortDays.ReadOnly = False
            End If
        End If
    End Sub

    Private Sub txtWeekDay_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtFortDays.KeyDown
        If e.KeyCode = Keys.Down Then
            grdFortDays.Focus()
        End If
    End Sub

    Private Sub txtWeekDay_MouseDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles txtFortDays.MouseDoubleClick
        If Mode <> "" Then
            If grdSalary.RowCount = 0 Then
                grdFortDays.Visible = True
                txtFortDays.ReadOnly = False
            End If
        End If
    End Sub

    Private Sub txtWeekDay_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtFortDays.TextChanged
        Try
            If Mode <> "" And grdFortDays.Visible Then
                TbFortDaysDetl.DefaultView.RowFilter = "FortDetl like '%" & txtFortDays.Text.Trim & "%'"
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub grdWkGroup_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles grdMonthYear.KeyDown
        If e.KeyCode = Keys.Enter Then
            If Mode = "ADD" Then
                If grdMonthYear.CurrentRow.Index = -1 Then Exit Sub
                FrotDay_New_Fill()
            End If
        End If
    End Sub

    Private Sub grdWkDays_CellMouseDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellMouseEventArgs) Handles grdFortDays.CellMouseDoubleClick
        If grdFortDays.CurrentRow.Index = -1 Then Exit Sub
        grdFortDays.Visible = False
        FrotFrom = grdFortDays.CurrentRow.Cells("FrotFrom").Value
        FrotTo = grdFortDays.CurrentRow.Cells("FrotTo").Value
        txtFortDays.Text = grdFortDays.CurrentRow.Cells("FortDetl").Value
        FortGroup = ""
        If Strings.Right(grdFortDays.CurrentRow.Cells("FortDetl").Value.ToString.Trim, 2) = "15" Then
            FortGroup = "1"
        Else
            FortGroup = "2"
        End If
        txtFortDays.ReadOnly = True
        If Mode <> "" Then
            Call EmpFill()
        End If
    End Sub

    Private Sub grdWkDays_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles grdFortDays.KeyDown
        If e.KeyCode = Keys.Enter Then
            If Mode = "ADD" Then
                If grdFortDays.CurrentRow.Index = -1 Then Exit Sub
                grdFortDays.Visible = False
                FrotFrom = grdFortDays.CurrentRow.Cells("FrotFrom").Value
                FrotTo = grdFortDays.CurrentRow.Cells("FrotTo").Value
                txtFortDays.Text = grdFortDays.CurrentRow.Cells("FortDetl").Value
                FortGroup = ""
                If Strings.Right(grdFortDays.CurrentRow.Cells("FortDetl").Value.ToString.Trim, 2) = "15" Then
                    FortGroup = "1"
                Else
                    FortGroup = "2"
                End If
                txtFortDays.ReadOnly = True
                Call EmpFill()
            End If
        End If
    End Sub

    Private Sub grdSalary_CellBeginEdit(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellCancelEventArgs) Handles grdSalary.CellBeginEdit
        If Mode = "ADD" Or Mode = "MOD" Then
            MDI.TsbSave.Enabled = False
        End If
    End Sub

    Private Sub grdSal_CellEndEdit(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles grdSalary.CellEndEdit
        If Mode = "ADD" Or Mode = "MOD" Then
            If IsDBNull(grdSalary.CurrentCell.Value) Then grdSalary.CurrentCell.Value = 0
            If grdSalary.Columns(grdSalary.CurrentCell.ColumnIndex).Name = "SlOtHour" Or grdSalary.Columns(grdSalary.CurrentCell.ColumnIndex).Name = "SlFoodAlw" Or grdSalary.Columns(grdSalary.CurrentCell.ColumnIndex).Name = "SlInsenEarn" Then
                grdSalary.CurrentRow.Cells("SlOtEarn").Value = Val(grdSalary.CurrentRow.Cells("SlOtHour").Value) * (Val(grdSalary.CurrentRow.Cells("SlPerDayWg").Value) / 8)
                grdSalary.CurrentRow.Cells("GrossAmt").Value = Val(grdSalary.CurrentRow.Cells("ErBase01").Value) + Val(grdSalary.CurrentRow.Cells("SlOtEarn").Value) + Val(grdSalary.CurrentRow.Cells("SlInsenEarn").Value) + Val(grdSalary.CurrentRow.Cells("SlFoodAlw").Value)
            End If
            'grdSalary.CurrentRow.Cells("GrossAmt").Value = 0 ""
            grdSalary.CurrentRow.Cells("DeduAmt").Value = 0
            grdSalary.CurrentRow.Cells("NetAmt").Value = 0
            grdSalary.CurrentRow.Cells("RoundOff").Value = 0
            'grdSalary.CurrentRow.Cells("GrossAmt").Value += grdSalary.CurrentRow.Cells("Earn" & Strings.Right("0" & SbCnt, 2)).Value
            For SbCnt = 1 To 20
                grdSalary.CurrentRow.Cells("DeduAmt").Value += grdSalary.CurrentRow.Cells("Dedu" & Strings.Right("0" & SbCnt, 2)).Value
            Next
            'grdSalary.CurrentRow.Cells("GrossAmt").Value += grdSalary.CurrentRow.Cells("SlOtEarn").Value
            grdSalary.CurrentRow.Cells("NetAmt").Value = Math.Round(grdSalary.CurrentRow.Cells("GrossAmt").Value - grdSalary.CurrentRow.Cells("DeduAmt").Value, 0)
            If RouType = "T" Then
                grdSalary.CurrentRow.Cells("NetAmt").Value = Math.Round(grdSalary.CurrentRow.Cells("NetAmt").Value / 10, 0)
                grdSalary.CurrentRow.Cells("NetAmt").Value = grdSalary.CurrentRow.Cells("NetAmt").Value * 10
            ElseIf RouType = "F" Then
                grdSalary.CurrentRow.Cells("NetAmt").Value = Math.Floor(grdSalary.CurrentRow.Cells("NetAmt").Value / 10)
                grdSalary.CurrentRow.Cells("NetAmt").Value = grdSalary.CurrentRow.Cells("NetAmt").Value * 10
                grdSalary.CurrentRow.Cells("RoundOff").Value = (grdSalary.CurrentRow.Cells("GrossAmt").Value - grdSalary.CurrentRow.Cells("DeduAmt").Value) - grdSalary.CurrentRow.Cells("NetAmt").Value
                If grdSalary.CurrentRow.Cells("RoundOff").Value >= 2.5 And grdSalary.CurrentRow.Cells("RoundOff").Value < 7.5 Then
                    grdSalary.CurrentRow.Cells("NetAmt").Value = grdSalary.CurrentRow.Cells("NetAmt").Value + 5
                ElseIf grdSalary.CurrentRow.Cells("RoundOff").Value >= 7.5 Then
                    grdSalary.CurrentRow.Cells("NetAmt").Value = grdSalary.CurrentRow.Cells("NetAmt").Value + 10
                End If
            End If
            grdSalary.CurrentRow.Cells("RoundOff").Value = grdSalary.CurrentRow.Cells("NetAmt").Value - (grdSalary.CurrentRow.Cells("GrossAmt").Value - grdSalary.CurrentRow.Cells("DeduAmt").Value)
        End If

    End Sub

    Private Sub grdSalary_CellLeave(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles grdSalary.CellLeave
        If Mode = "ADD" Or Mode = "MOD" Then
            MDI.TsbSave.Enabled = True
        End If
    End Sub
End Class
