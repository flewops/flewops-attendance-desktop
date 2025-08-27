Imports System.io

Public Class frmMasEmp
    Dim TmoObj As Object
    Dim TmpE As System.EventArgs
    Dim con As New OleDb.OleDbConnection("Provider=SQLOLEDB;User id=" & sUserId & ";database=BbPAGen;password=" & sUserPwd & ";data source=" & sServerName)
    Dim TbEarnDetl As DataTable
    Dim TbDeduDetl As DataTable
    Dim TbHistDetl As DataTable
    Dim TbLeavDetl As DataTable
    Dim gDataSetNavi As New DataSet
    Dim NaviRowIndex As Single
    Dim TbFindDetl As DataTable
    Dim TbUpdateDetl As DataTable
    Dim SeekRow() As DataRow
    Dim DRow As DataRow
    Dim Row1 As DataRow
    Dim EmpCd, PayTp As String
    Dim MinAge, MaxAge As Integer
    Dim PayIn As Integer
    Dim tmpSex As String
    Dim tmpCadre, tmpNatWrk As String
    Dim DivVal As Double
    Dim Sb, Bb, Kb, Jb As Integer
    Dim AttnFrom As String
    Dim ExitData As String
    Dim DesgCd As String
    Dim DeptCd As String
    Dim BranCd As String
    Dim CatgCd As String
    Dim BankCd As String
    Dim ShiftCd As String
    Dim WeekOffNo As Integer
    Dim EmplPf, EmprPf, EmprFpf As Single
    Dim EmplEsi, EmprEsi As Single
    Dim MinRow, MaxRow As Integer
    Dim ModFlag, ModCode As String
    Dim SelFlag As Boolean
    Dim QryFilter As String
    Dim AttCaclType As String
    Dim SalaryIssued, WeekDayStart As String
    Dim VdaFlg As Boolean
    Dim EePfCeil, ErPfCeil As Double
    Dim EeEsiCeil As Double
    Dim CompanyPf As String
    Dim IncPayMax, IncIncMax As Integer
    Dim GrsAmt, ShareAmt As Double
    Dim OthAmt As Double
    Dim SalMode As String
    Dim AltPreRate, AltIncr, AltCurIncr As Double
    Dim DocNo As Single




    Public Sub pprNew()
        Frm_Clear(Me)
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, True, True, False, False, False, False, False)
        MDI.ToolStripLabel3.Text = "NEW"
        If ExitData = "Y" Then
            chkExit.Checked = True
        Else
            chkExit.Checked = False
        End If
        PanelFind.Visible = False
        txtEmployee.ReadOnly = False
        TbFindDetl.Clear()
        grdFind.Refresh()
        txtEmployee.Focus()
        'COMBO BOX CONTROLS
        txtDept.ReadOnly = True
        txtBran.ReadOnly = True
        txtShift.ReadOnly = True
        txtWeekOff.ReadOnly = True
        txtSalaryIssued.ReadOnly = True
        txtWeekSalaryCalc.ReadOnly = True
        chkField.Checked = False
        grdFind.ContextMenuStrip = Nothing
        MDI.ToolStrip.Items(7).Enabled = True
        txtEmployee.ReadOnly = False
        txtAttnCalc.ReadOnly = True
        txtBankAcNo.ReadOnly = True
        txtBankAcName.ReadOnly = True
        txtIncrement.ReadOnly = False
        txtOtFact.ReadOnly = True
        txtOtFact.Text = 12
        grdEarn.Columns("EarnAmt").ReadOnly = False
        grdDedu.Columns("DeduAmt").ReadOnly = False
        chkEsi.Enabled = True
        chkPF.Enabled = True
        txtEmployee.Focus()
    End Sub

    Public Sub pprModify()
        Frm_Clear(Me)
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, True, True, False, False, False, False, False)
        MDI.ToolStripLabel3.Text = "MODIFY"
        'COMBO BOX CONTROLS
        If ExitData = "Y" Then
            chkExit.Checked = True
        Else
            chkExit.Checked = False
        End If
        PanelFind.Visible = True
        txtDept.ReadOnly = True
        txtBran.ReadOnly = True
        txtShift.ReadOnly = True
        txtWeekOff.ReadOnly = True
        txtSalaryIssued.ReadOnly = True
        txtWeekSalaryCalc.ReadOnly = True
        chkExit.Enabled = False
        grdFind.ContextMenuStrip = Nothing
        TbFindDetl.Clear()
        gsSql = "select a.cEmpName, a.cEmpCode, a.cDesgName, a.cCardNo, a.cTickNo, a.cCadre, a.bWorking, a.cAttnFrom, b.cDeptName, " _
                & "isnull((select max(cShiftName) from BbAtten..PrShiftMas where cShift = a.cGenCode),'NONE') as cShiftName, " _
                & "c.cBranName, a.nLunchBrk, a.nOtMin, a.bOtSalCalc, a.bLunchDedu, isnull((select max(cCatgName) " _
                & "from BbPAGen..PrCategory where cCatg = a.cCatg),'NONE') as cCatgName from BbPAGen..PrEmpMas a, BbPAGen..PrDeptMas b, " _
                & "BbPAGen..PrBranMas c  where a.cDivCode = '" & DivCode & "' and b.cDeptCode = a.cDeptCode and c.cBranCode = a.cBranCode "
        If chkExit.Checked = False Then
            gsSql = gsSql & " and a.bWorking = 1  "
        End If
        gsSql = gsSql & "order by a.cEmpName "
        Dim gDataSetFind As New DataSet
        Call DataSet_Filling(gDataSetFind, gsSql)
        For Each dtRow As DataRow In gDataSetFind.Tables(0).Rows
            Row1 = TbFindDetl.NewRow()
            Row1.Item("FSel") = False
            Row1.Item("FEmpCd") = dtRow("cEmpCode")
            Row1.Item("FEnrl") = dtRow("cTickNo")
            Row1.Item("FUserId") = Val(dtRow("cCardNo"))
            Row1.Item("FEmpName") = dtRow("cEmpName")
            Row1.Item("FDept") = dtRow("cDeptName")
            Row1.Item("FDesg") = dtRow("cDesgName")
            Row1.Item("FShift") = dtRow("cShiftName")
            Row1.Item("FCatgName") = dtRow("cCatgName")
            Row1.Item("FCadre") = IIf(dtRow("cCadre").ToString.Trim = "S", "STAFF", "WORKER")
            Row1.Item("FWork") = IIf(dtRow("bWorking") = True, "YES", "NO")
            Row1.Item("FBrn") = dtRow("cBranName")
            Row1.Item("FOtElig") = IIf(dtRow("bOtSalCalc") = True, "YES", "NO")
            Row1.Item("FOtMin") = dtRow("nOtMin")
            Row1.Item("FBrkTm") = dtRow("nLunchBrk")
            Row1.Item("FBrkDedu") = IIf(dtRow("bLunchDedu") = True, "YES", "NO")
            If dtRow("cAttnFrom") = "R" Then
                Row1.Item("FAttCalc") = "FINGER REGULAR"
            ElseIf dtRow("cAttnFrom") = "H" Then
                Row1.Item("FAttCalc") = "FINGER HOUR MONTHLY"
            ElseIf dtRow("cAttnFrom") = "W" Then
                Row1.Item("FAttCalc") = "FINGER HOUR WEEKLY"
            Else
                Row1.Item("FAttCalc") = "MANUAL"
            End If
            TbFindDetl.Rows.Add(Row1)
        Next
        TbFindDetl.DefaultView.RowFilter = Nothing
        txtEmployee.ReadOnly = False
        txtFindBranch.Text = "ALL"
        txtFindDept.Text = "ALL"
        txtFindCatg.Text = "ALL"
        txtFindBranch.ReadOnly = True
        txtFindDept.ReadOnly = True
        txtFindCatg.ReadOnly = True
        txtOtFact.ReadOnly = True
        txtEmployee.Focus()
    End Sub

    Public Sub pprDelete()
        Frm_Clear(Me)
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, True, True, False, False, False, False, False)
        MDI.ToolStripLabel3.Text = "DELETE"
        'COMBO BOX CONTROLS
        If ExitData = "Y" Then
            chkExit.Checked = True
        Else
            chkExit.Checked = False
        End If
        PanelFind.Visible = True
        txtDept.ReadOnly = True
        txtBran.ReadOnly = True
        txtShift.ReadOnly = True
        txtWeekOff.ReadOnly = True
        txtSalaryIssued.ReadOnly = True
        txtWeekSalaryCalc.ReadOnly = True
        chkExit.Enabled = False
        grdFind.ContextMenuStrip = Nothing
        TbFindDetl.Clear()
        gsSql = "select a.cEmpName, a.cEmpCode, a.cDesgName, a.cCardNo, a.cTickNo, a.cCadre, a.bWorking, a.cAttnFrom, b.cDeptName, " _
                & "isnull((select max(cShiftName) from BbAtten..PrShiftMas where cShift = a.cGenCode),'NONE') as cShiftName, " _
                & "c.cBranName, a.nLunchBrk, a.nOtMin, a.bOtSalCalc, a.bLunchDedu, isnull((select max(cCatgName) from BbPAGen..PrCategory " _
                & "where cCatg = a.cCatg),'NONE') as cCatgName from BbPAGen..PrEmpMas a, BbPAGen..PrDeptMas b, BbPAGen..PrBranMas c " _
                & "where a.cDivCode = '" & DivCode & "' and cEmpCode not in (select cEmpCode from BbAtten..PrGenPunch " _
                & "group by cEmpCode having count(*) > 4) and b.cDeptCode = a.cDeptCode and c.cBranCode = a.cBranCode "
        If chkExit.Checked = False Then
            gsSql = gsSql & " and a.bWorking = 1  "
        End If
        gsSql = gsSql & "order by a.cEmpName "
        Dim gDataSetFind As New DataSet
        Call DataSet_Filling(gDataSetFind, gsSql)
        For Each dtRow As DataRow In gDataSetFind.Tables(0).Rows
            Row1 = TbFindDetl.NewRow()
            Row1.Item("FSel") = False
            Row1.Item("FEmpCd") = dtRow("cEmpCode")
            Row1.Item("FEnrl") = dtRow("cTickNo")
            Row1.Item("FUserId") = Val(dtRow("cCardNo"))
            Row1.Item("FEmpName") = dtRow("cEmpName")
            Row1.Item("FDept") = dtRow("cDeptName")
            Row1.Item("FDesg") = dtRow("cDesgName")
            Row1.Item("FShift") = dtRow("cShiftName")
            Row1.Item("FCatgName") = dtRow("cCatgName")
            Row1.Item("FCadre") = IIf(dtRow("cCadre").ToString.Trim = "S", "STAFF", "WORKER")
            Row1.Item("FWork") = IIf(dtRow("bWorking") = True, "YES", "NO")
            Row1.Item("FBrn") = dtRow("cBranName")
            Row1.Item("FOtElig") = IIf(dtRow("bOtSalCalc") = True, "YES", "NO")
            Row1.Item("FOtMin") = dtRow("nOtMin")
            Row1.Item("FBrkTm") = dtRow("nLunchBrk")
            Row1.Item("FBrkDedu") = IIf(dtRow("bLunchDedu") = True, "YES", "NO")
            If dtRow("cAttnFrom") = "R" Then
                Row1.Item("FAttCalc") = "FINGER REGULAR"
            ElseIf dtRow("cAttnFrom") = "H" Then
                Row1.Item("FAttCalc") = "FINGER HOUR MONTHLY"
            ElseIf dtRow("cAttnFrom") = "W" Then
                Row1.Item("FAttCalc") = "FINGER HOUR WEEKLY"
            Else
                Row1.Item("FAttCalc") = "MANUAL"
            End If
            TbFindDetl.Rows.Add(Row1)
        Next
        TbFindDetl.DefaultView.RowFilter = Nothing
        txtFindBranch.Text = "ALL"
        txtFindDept.Text = "ALL"
        txtFindCatg.Text = "ALL"
        txtFindBranch.ReadOnly = True
        txtFindDept.ReadOnly = True
        txtFindCatg.ReadOnly = True
        txtOtFact.ReadOnly = True
        txtEmployee.Focus()
    End Sub

    Public Sub pprReset()
        Frm_Clear(Me)
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, False, True, True, True, True, True, True)
        MDI.ToolStripLabel3.Text = ""
        PanelFind.Dock = DockStyle.Fill
        If sUserId = "admin" Or sUserId = "paygen" Then
            PanelSalary.Visible = True
        Else
            PanelSalary.Visible = False
        End If
        If ExitData = "Y" Then
            chkExit.Checked = True
        Else
            chkExit.Checked = False
        End If
        PanelFind.Visible = False
        numYear.Value = 0
        numMonth.Value = 0
        EmplPf = 0
        EmprPf = 0
        EmprFpf = 0
        EmplEsi = 0
        EmprEsi = 0
        TbFindDetl.Clear()
        grdFind.Refresh()
        'Filling Party Type Combobox
        gsSql = "select * from BbPAGen..PrParam where cDivCode = '" & DivCode & "'"
        Dim gDataSetFind As New DataSet
        Call DataSet_Filling(gDataSetFind, gsSql)
        For Each dtRow As DataRow In gDataSetFind.Tables(0).Rows
            If IsDBNull(dtRow("nMinAge")) Then
                MessageBox.Show("First Enter Parameter Values ...")
                Call Mdi_ToolBar_Ctrl(False, False, False, False, False, False, True, True, True, True, True, True)
                Exit Sub
            End If
            MinAge = dtRow("nminage")
            MaxAge = dtRow("nretage")
            PayIn = 0
            If Not IsDBNull(dtRow("bPayIns")) Then
                If dtRow("bPayIns") Then
                    PayIn = 1
                End If
            End If
            EmplPf = 12
            EmprPf = 3.67
            EmprFpf = 8.33
            EmplEsi = 0.75
            EmprEsi = 3.25
            Exit For
        Next
        txtEmployee.MaxLength = 30
        txtFather.MaxLength = 30
        txtTicket.MaxLength = 20
        txtReason.MaxLength = 30

        'txtfpfno.MaxLength = 20
        txtPan.MaxLength = 20
        dtpLeave.Value = "1910/01/01"
        PictureBox1.Image = PictureBox1.InitialImage
        PictureBox2.Image = Nothing
        OpenFileDialog1.FileName = ""
        'Panel1.Visible = False
        TbFindDetl.DefaultView.RowFilter = Nothing
        'COMBO BOX CONTROLS
        txtDept.ReadOnly = True
        txtBran.ReadOnly = True
        txtShift.ReadOnly = True
        txtWeekOff.ReadOnly = True
        txtBlood.ReadOnly = True
        chkExit.Enabled = True
        PanelUpdate.Visible = False
        txtBank.ReadOnly = True
        txtCatg.ReadOnly = True
        txtOtFact.ReadOnly = True
        txtSalaryIssued.ReadOnly = True
        txtWeekSalaryCalc.ReadOnly = True
        grdFind.ContextMenuStrip = Nothing
        txtEmployee.ReadOnly = True
        TbUpdateDetl.Clear()
        PanelUpdate.Height = PanelFind.Height - 120
        DesgCd = ""
        DeptCd = ""
        BranCd = ""
        CatgCd = ""
        BankCd = ""
        ShiftCd = ""
        ModCode = ""
        SalMode = ""
        Sb = 0
        txtFindBranch.Text = "ALL"
        txtFindDept.Text = "ALL"
        txtFindCatg.Text = "ALL"
        lblGross.Text = ""
        txtFindBranch.ReadOnly = True
        txtFindDept.ReadOnly = True
        txtFindCatg.ReadOnly = True
        Call Mdi_ToolBar_Ctrl(True, True, True, False, False, False, True, True, True, True, True, True)
        gsSql = "select cEmpCode, cEmpName from  BbPAGen..PrEmpMas where cDivCode = '" & DivCode & "' "
        If chkExit.Checked = False Then
            gsSql = gsSql & " and bWorking = 1 "
        End If
        gsSql = gsSql & " order by cEmpName "
        gDataSetNavi.Clear()
        Call DataSet_Filling(gDataSetNavi, gsSql)
        NaviRowIndex = 0
        grdEarn.Columns("EarnAmt").ReadOnly = True
        grdDedu.Columns("DeduAmt").ReadOnly = True
        txtIncrement.ReadOnly = True
        chkEsi.Enabled = False
        chkPF.Enabled = False
        PanelEsi.Enabled = False
        PanelPf.Enabled = False
    End Sub



    Public Sub pprFind()
        Call pprReset()
        Frm_Clear(Me)
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, False, True, True, True, True, True, True)
        MDI.ToolStripLabel3.Text = "FIND"
        'COMBO BOX CONTROLS
        If ExitData = "Y" Then
            chkExit.Checked = True
        Else
            chkExit.Checked = False
        End If
        PanelFind.Visible = True
        txtDept.ReadOnly = True
        txtBran.ReadOnly = True
        txtShift.ReadOnly = True
        txtWeekOff.ReadOnly = True
        txtSalaryIssued.ReadOnly = True
        txtWeekSalaryCalc.ReadOnly = True
        chkExit.Enabled = False
        grdFind.ContextMenuStrip = Nothing
        TbFindDetl.Clear()
        gsSql = "select a.cEmpName, a.cEmpCode, a.cDesgName, a.cCardNo, a.cTickNo, a.cCadre, a.bWorking, a.cAttnFrom, b.cDeptName, " _
                & "isnull((select max(cShiftName) from BbAtten..PrShiftMas where cShift = a.cGenCode),'NONE') as cShiftName, " _
                & "c.cBranName, a.nLunchBrk, a.nOtMin, a.bOtSalCalc, a.bLunchDedu, isnull((select max(cCatgName) from BbPAGen..PrCategory " _
                & "where cCatg = a.cCatg),'NONE') as cCatgName from BbPAGen..PrEmpMas a, BbPAGen..PrDeptMas b, BbPAGen..PrBranMas c " _
                & "where a.cDivCode = '" & DivCode & "' and b.cDeptCode = a.cDeptCode and c.cBranCode = a.cBranCode "
        If chkExit.Checked = False Then
            gsSql = gsSql & " and a.bWorking = 1  "
        End If
        gsSql = gsSql & "order by a.cEmpName "
        Dim gDataSetFind As New DataSet
        Call DataSet_Filling(gDataSetFind, gsSql)
        For Each dtRow As DataRow In gDataSetFind.Tables(0).Rows
            Row1 = TbFindDetl.NewRow()
            Row1.Item("FSel") = False
            Row1.Item("FEmpCd") = dtRow("cEmpCode")
            Row1.Item("FEnrl") = dtRow("cTickNo")
            Row1.Item("FUserId") = Val(dtRow("cCardNo"))
            Row1.Item("FEmpName") = dtRow("cEmpName")
            Row1.Item("FDept") = dtRow("cDeptName")
            Row1.Item("FDesg") = dtRow("cDesgName")
            Row1.Item("FShift") = dtRow("cShiftName")
            Row1.Item("FCatgName") = dtRow("cCatgName")
            Row1.Item("FCadre") = IIf(dtRow("cCadre").ToString.Trim = "S", "STAFF", "WORKER")
            Row1.Item("FWork") = IIf(dtRow("bWorking") = True, "YES", "NO")
            Row1.Item("FBrn") = dtRow("cBranName")
            Row1.Item("FOtElig") = IIf(dtRow("bOtSalCalc") = True, "YES", "NO")
            Row1.Item("FOtMin") = dtRow("nOtMin")
            Row1.Item("FBrkTm") = dtRow("nLunchBrk")
            Row1.Item("FBrkDedu") = IIf(dtRow("bLunchDedu") = True, "YES", "NO")
            If dtRow("cAttnFrom") = "R" Then
                Row1.Item("FAttCalc") = "FINGER REGULAR"
            ElseIf dtRow("cAttnFrom") = "H" Then
                Row1.Item("FAttCalc") = "FINGER HOUR MONTHLY"
            ElseIf dtRow("cAttnFrom") = "W" Then
                Row1.Item("FAttCalc") = "FINGER HOUR WEEKLY"
            Else
                Row1.Item("FAttCalc") = "MANUAL"
            End If
            TbFindDetl.Rows.Add(Row1)
        Next
        TbFindDetl.DefaultView.RowFilter = Nothing
        txtFindBranch.Text = "ALL"
        txtFindDept.Text = "ALL"
        txtFindCatg.Text = "ALL"
        txtFindBranch.ReadOnly = True
        txtFindDept.ReadOnly = True
        txtFindCatg.ReadOnly = True
        txtOtFact.ReadOnly = True
        txtEmployee.Focus()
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

    Public Sub pprSave()
        If Mode = "ADD" Or Mode = "MOD" Then
            If chkLiv.Checked = False Then
                If Len(txtEmployee.Text.Trim) < 3 Then MessageBox.Show("Should be Enter Employee Name...") : Exit Sub
                If txtAttnCalc.Text.Trim = "" Or AttCaclType.Trim = "" Then MessageBox.Show("Should be Select Attendance Calculate Type...") : Exit Sub
                If txtDesg.Text.Trim = "" Then MessageBox.Show("Should be Enter Designation ...") : Exit Sub
                If txtDept.Text.Trim = "" Or DeptCd.Trim = "" Then MessageBox.Show("Should be Select Department ...") : Exit Sub
                If txtBran.Text.Trim = "" Or BranCd.Trim = "" Then MessageBox.Show("Should be Select Employee Working Branch ...") : Exit Sub
                If txtCatg.Text.Trim = "" Or CatgCd.Trim = "" Then MessageBox.Show("Should be Select Pay Category ...") : Exit Sub
                If txtShift.Text.Trim = "" Or ShiftCd.Trim = "" Then MessageBox.Show("Should be Select Shift Group ...") : Exit Sub
                If txtWeekOff.Text.Trim = "" Then MessageBox.Show("Should be Select Weekly Off ...") : Exit Sub
                If txtSalaryIssued.Text = "" Then MessageBox.Show("Should be Select Salary Calc. Type ...") : Exit Sub
                If txtSalaryIssued.Text = "WEEKLY" And txtWeekSalaryCalc.Text = "" Then MessageBox.Show("Should be Select Weekly Start ...") : Exit Sub
                If txtFather.Text.Trim = "" Then
                    If MessageBox.Show("Father Name is empty. Are You Save The Data ?", "BB Payroll", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.No Then Exit Sub
                End If
                If DateDiff(DateInterval.Year, DtpBirth.Value, gdProcessDate) < 15 Then
                    If MessageBox.Show("The Employee is Child Labour. You have Responsible." & Chr(13) & " Are You Save The Data ?", "BB Payroll", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.No Then Exit Sub
                End If
                If txtQual.Text.Trim = "" Then
                    If MessageBox.Show("Qualification is empty. Are You Save The Data ?", "BB Payroll", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.No Then Exit Sub
                End If
                If OptMale.Checked = False And OptFemale.Checked = False Then MessageBox.Show("Should be Enter Select Gender(Male/Female)...") : Exit Sub
                If optStaff.Checked = False And optWork.Checked = False Then MessageBox.Show("Should be Enter Select Cadre(Staff/Worker)...") : Exit Sub

                If txtBlood.Text.Trim = "" Then MessageBox.Show("Should be Select Blood Group ...") : Exit Sub
                If txtPerMobile.Text.Trim = "" Then
                    If MessageBox.Show("Personal Mobile Number is empty. Are You Save The Data ?", "BB Payroll", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.No Then Exit Sub
                End If
                If txtAdd1.Text.Trim = "" Then
                    If MessageBox.Show("Permanent Address is empty. Are You Save The Data ?", "BB Payroll", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.No Then Exit Sub
                End If
                If txtCity.Text.Trim = "" Then
                    If MessageBox.Show("Permanent City Name is empty. Are You Save The Data ?", "BB Payroll", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.No Then Exit Sub
                End If
                If txtState.Text.Trim = "" Then
                    If MessageBox.Show("Permanent State Name is empty. Are You Save The Data ?", "BB Payroll", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.No Then Exit Sub
                End If
                If txtConPer.Text.Trim = "" Then
                    If MessageBox.Show("If Emegency Contact Person & mobile is empty. Are You Save The Data ?", "BB Payroll", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.No Then Exit Sub
                End If
                If Val(txtCard.Text) <= 0 Then
                    txtCard.Text = ""
                Else
                    txtCard.Text = Val(txtCard.Text)          'Right("00000" & Val(txtCard.Text), 6)
                End If
                If txtBank.Text = "" Or BankCd.Trim = "" Then
                    PayTp = "C"
                    BankCd = ""
                Else
                    PayTp = "B"
                End If
            Else
                If Format(dtpLeave.Value, "yyyy/MM/dd") <= Format(DtpJoin.Value, "yyyy/MM/dd") Then
                    MessageBox.Show("Should be enter Releived Date > Join Date ...") : Exit Sub
                End If
            End If
            If chkOtAllowed.Checked = False Then txtOTMin.Text = 0
            'If txtLeaYr.Text) = "" Then MessageBox.Show("Should be Enter Leave Details ...") : Exit Sub
            tmpSex = IIf(OptMale.Checked, "M", "F")
            tmpCadre = IIf(optWork.Checked, "W", "S")
            tmpNatWrk = "B"

            'SALARY CHECKING
            ShareAmt = 0
            For Each EdRow As DataRow In TbEarnDetl.Rows
                If Strings.Left(EdRow("SalOth"), 1) = "S" And EdRow("ET") <> "C" Then
                    ShareAmt += EdRow("EarnAmt")
                End If
            Next
            If Math.Round(Val(txtGross.Text), 0) <> Math.Round(ShareAmt, 0) Then
                MessageBox.Show("Please Check Gross amount...")
                Exit Sub
            End If
        End If

        If Mode = "ADD" Then
            EmpCd = Strings.Left(txtEmployee.Text.ToUpper.Trim, 1)
            gsSql = "SELECT isnull(max(cEmpCode),'') FROM BbPAGen..PrEmpMas "
            Dim gDataSetMax As New DataSet
            Call DataSet_Filling(gDataSetMax, gsSql)
            If gDataSetMax.Tables(0).Rows.Count > 0 Then
                EmpCd = gDataSetMax.Tables(0).Rows(0).Item(0).ToString.Trim
            End If
            EmpCd = Next_Code(EmpCd, 5)

            '   INSERTION
            gsSql = "insert into  BbPAGen..PrEmpMas(cDivCode, cEmpCode, cEmpName, ccatg, cDeptCode, cfhname, cDesgName, csex, lbirthdate, " _
                    & "ljoindate, cpfflag, cPfNo, besielig, cesino, cesilocat, cbkacno, nweekoff, bdaflag, cTickNo, cFPfNo, lresigndate, " _
                    & "creason, bWorking, cPayType, cBankCode, cShiftType, cGenCode, cEGrpCode, lPfdate, lEsiDate, cPanNo, cCardNo, cMailId, " _
                    & "cBranCode, cPhone, cMobile, cBankAcNm, cCadre, cNatWrk, cWrkCnCode, cAttnFrom, nEePfPer, nErPfper, nErFpfPer, nEeEsiPer, " _
                    & "nErEsiPer, nEePfCeil, nErPfCeil, nLunchBrk, nOtMin, bOtSalCalc, bLunchDedu, cSalIssue, cWeekStart, nOtFact) values ('" _
                    & DivCode & "', '" & EmpCd.Trim & "','" & txtEmployee.Text.ToUpper.Trim & "','" & CatgCd.Trim & "','" & DeptCd & "','" _
                    & txtFather.Text.ToUpper.Trim & "','" & txtDesg.Text.ToUpper.Trim & "','" & tmpSex.Trim & "','" & Format(DtpBirth.Value, "yyyy/MM/dd") & "','" _
                    & Format(DtpJoin.Value, "yyyy/MM/dd") & "','A','',0,'','','" & txtBankAcNo.Text.Trim & "'," & WeekOffNo & ",1,'" _
                    & txtTicket.Text.ToUpper.Trim & "','','','',1,'" & PayTp & "','','R','" & ShiftCd & "','','','','" & txtPan.Text.ToUpper.Trim _
                    & "','" & txtCard.Text.Trim & "','" & txtMail.Text.Trim & "','" & BranCd & "','','" & txtMobile.Text.Trim & "','" _
                    & txtBankAcName.Text.Trim & "','" & tmpCadre.Trim & "', '" & tmpNatWrk.Trim & "', '','" & AttCaclType & "', 0, 0, 0, 0, 0, 0, 0," _
                    & Val(txtLunchMin.Text) & "," & Val(txtOTMin.Text) & "," & IIf(chkOtAllowed.Checked, 1, 0) & "," _
                    & IIf(chkBreakTime.Checked, 1, 0) & ",'" & SalaryIssued & "','" & WeekDayStart & "') "
            LineDeleteAdapeter(gsSql)
            gsSql = "insert into BbPAGen..PrEmpPer(cEmpCode, cAdd1, cAdd2, cAdd3, cCityName, cPinCode, cStateName, cQual, cBlood, nExpYear, " _
                    & "nExpMonth, cConPerson, cPerMail, cPerMobile, cComAdd1, cComAdd2, cComAdd3, cComCity, cComState, cComPin) values('" _
                    & EmpCd.Trim & "','" & txtAdd1.Text.ToUpper.Trim & "','" & txtAdd2.Text.ToUpper.ToUpper & "','" & txtAdd3.Text.ToUpper.Trim _
                    & "','" & txtCity.Text.ToUpper.Trim & "','" & txtPin.Text.Trim & "','" & txtState.Text.ToUpper.Trim & "','" _
                    & txtQual.Text.ToUpper.Trim & "','" & txtBlood.Text.Trim & "'," & numYear.Value & "," & numMonth.Value & ",'" _
                    & txtConPer.Text.ToUpper.Trim & "','" & txtPerMail.Text.Trim & "','" & txtPerMobile.Text.Trim & "','" & txtComAdd1.Text.ToUpper.Trim _
                    & "','" & txtComAdd2.Text.ToUpper.Trim & "','" & txtComAdd3.Text.ToUpper.Trim & "','" & txtComCity.Text.ToUpper.Trim _
                    & "','" & txtComState.Text.ToUpper.Trim & "','" & txtComPin.Text.Trim & "'" & Val(txtOtFact.Text) & ") "
            LineDeleteAdapeter(gsSql)
            Call SavePicture()
            Call LeaveInsert()
            Call Salary_Posting()
            Call MsgFlash("Record(s) Sussessfully Inserted", Me)
        ElseIf Mode = "MOD" Then    '   MODIFICATION

            If chkLiv.Checked = False Then
                gsSql = "update BbPAGen..PrEmpMas set cEmpName='" & txtEmployee.Text.Trim _
                        & "',ccatg = '" & CatgCd.Trim _
                        & "', cDeptCode = '" & DeptCd _
                        & "', cfhname = '" & txtFather.Text.ToUpper.Trim _
                        & "',cDesgName ='" & txtDesg.Text.ToUpper.Trim _
                        & "', csex = '" & tmpSex & "',lbirthdate='" & Format(DtpBirth.Value, "yyyy/MM/dd") _
                        & "', ljoindate = '" & Format(DtpJoin.Value, "yyyy/MM/dd") _
                        & "', nweekoff = " & WeekOffNo _
                        & ", cTickNo = '" & txtTicket.Text.ToUpper.Trim _
                        & "', cPayType = '" & PayTp & "', cBankCode = '" & BankCd _
                        & "', cGenCode = '" & ShiftCd _
                        & "', cBranCode = '" & BranCd _
                        & "', cPanNo = '" & txtPan.Text.Trim _
                        & "', cCardNo = '" & txtCard.Text.Trim & "', cMailId = '" & txtMail.Text.Trim _
                        & "', cMobile = '" & txtMobile.Text.Trim _
                        & "', cbkacno = '" & txtBankAcNo.Text.Trim _
                        & "', cBankAcNm = '" & txtBankAcName.Text.Trim _
                        & "',  cCadre = '" & tmpCadre.Trim _
                        & "', cNatWrk = '" & tmpNatWrk.Trim _
                        & "', cAttnFrom = '" & AttCaclType _
                        & "', cSalIssue = '" & SalaryIssued _
                        & "', cWeekStart = '" & WeekDayStart _
                        & "', nLunchBrk = " & Val(txtLunchMin.Text) _
                        & ",  nOtMin = " & Val(txtOTMin.Text) _
                        & ", nOtFact = " & Val(txtOtFact.Text) _
                        & ", bOtSalCalc = " & IIf(chkOtAllowed.Checked, 1, 0) _
                        & ", bLunchDedu = " & IIf(chkBreakTime.Checked, 1, 0) _
                        & ", lresigndate = '', cReason = '', bWorking = 1 where cEmpCode='" & EmpCd.Trim & "'"
                LineUpdateAdapeter(gsSql)
                gsSql = "delete from  BbPAGen..PrEmpPer  where cEmpCode = '" & EmpCd.Trim & "'"
                LineDeleteAdapeter(gsSql)
                gsSql = "insert into BbPAGen..PrEmpPer(cEmpCode, cAdd1, cAdd2, cAdd3, cCityName, cPinCode, " _
                        & "cStateName, cQual, cBlood, nExpYear, nExpMonth, cConPerson, cPerMail, cPerMobile, " _
                        & "cComAdd1, cComAdd2, cComAdd3, cComCity, cComState, cComPin) values('" & EmpCd.Trim & "','" _
                        & txtAdd1.Text.ToUpper.Trim & "','" & txtAdd2.Text.ToUpper.ToUpper & "','" _
                        & txtAdd3.Text.ToUpper.Trim & "','" & txtCity.Text.ToUpper.Trim _
                        & "','" & txtPin.Text.Trim & "','" & txtState.Text.ToUpper.Trim _
                        & "','" & txtQual.Text.ToUpper.Trim & "','" & txtBlood.Text.Trim & "'," _
                        & numYear.Value & "," & numMonth.Value & ",'" & txtConPer.Text.ToUpper.Trim _
                        & "','" & txtPerMail.Text.Trim & "','" & txtPerMobile.Text.Trim _
                        & "','" & txtComAdd1.Text.ToUpper.Trim & "','" & txtComAdd2.Text.ToUpper.Trim _
                        & "','" & txtComAdd3.Text.ToUpper.Trim & "','" & txtComCity.Text.ToUpper.Trim _
                        & "','" & txtComState.Text.ToUpper.Trim & "','" & txtComPin.Text.Trim & "') "
                LineInsertAdapeter(gsSql)
                Call SavePicture()
                Call LeaveInsert()
            Else
                gsSql = "update BbPAGen..PrEmpMas set lresigndate = '" _
                        & Format(dtpLeave.Value, "yyyy/MM/dd") _
                        & "', cReason = '" & txtReason.Text.Trim _
                        & "', bWorking = 0 where cEmpCode='" & EmpCd.Trim & "'"
                LineUpdateAdapeter(gsSql)
            End If
            Call Salary_Posting()
            Call MsgFlash("Record(s) Sussessfully Updated", Me)
        ElseIf Mode = "DEL" Then
            If MessageBox.Show("Do you want to delete?", "BB Payroll", MessageBoxButtons.YesNo, MessageBoxIcon.Information) = vbYes Then
                If MessageBox.Show("It is not possible to retrieve the deleted data in future." & vbNewLine & "Are you sure do you want to continue?", "BB Payroll", MessageBoxButtons.YesNo, MessageBoxIcon.Information) = vbYes Then
                    gsSql = "delete from  BbPAGen..PrEmpPhoto  where cEmpCode = '" & EmpCd & "'"
                    LineDeleteAdapeter(gsSql)
                    gsSql = "delete from  BbPAGen..PrEmpPer  where cEmpCode = '" & EmpCd & "'"
                    LineDeleteAdapeter(gsSql)
                    gsSql = "delete from  BbPAGen..PrEmpMas  where cEmpCode = '" & EmpCd & "'"
                    LineDeleteAdapeter(gsSql)
                    Call MsgFlash("Record(s) Sussessfully Deleted", Me)
                Else
                    MessageBox.Show("Deletion Aborted...")
                End If
            Else
                MessageBox.Show("Deletion Aborted...")
            End If
        End If
    End Sub

    Private Sub Salary_Posting()
        If Val(txtIncrement.Text) = 0 And Val(txtGross.Text) = 0 Then Exit Sub
        If SalMode = "ADD" Then
            DocNo = 0
            gsSql = "select isnull(max(nIncDoc),0) from BbPAGen..PrIncrement where cEmpCode = '" & EmpCd & "'"
            Dim gDataSetMax As New DataSet
            Call DataSet_Filling(gDataSetMax, gsSql)
            If gDataSetMax.Tables(0).Rows.Count > 0 Then
                DocNo = gDataSetMax.Tables(0).Rows(0).Item(0)
            End If
            DocNo += 1
            'DELETE OLD DATAS
            gsSql = "delete from BbPAGen..PrEarnDedu where cEmpCode = '" & EmpCd & "'"
            LineDeleteAdapeter(gsSql)
            gsSql = "delete from BbPAGen..PrEarnPer where cEmpCode = '" & EmpCd & "'"
            LineDeleteAdapeter(gsSql)
            gsSql = "delete from BbPAGen..PrDeduPer where cEmpCode = '" & EmpCd & "'"
            LineDeleteAdapeter(gsSql)
            gsSql = "insert into BbPAGen..PrIncrement(cEmpCode, nIncDoc, lEffFrom, " _
                    & "nPrevRate, nIncrement, nCurrRate, nOthers, cPrevDesgName, " _
                    & "cCurrDesgName, cPrevDeptCode, cCurrDeptCode, cPrevCatg, cCurrCatg, " _
                    & "cPfFlag, cEsiFlag) values('" & EmpCd & "'," & DocNo & ",'" _
                    & Format(dtpEffect.Value, "yyyy/MM/dd") & "'," & Val(txtPrevRate.Text) & "," _
                    & Val(txtIncrement.Text) & "," & Val(txtGross.Text) & "," _
                    & Val(txtOther.Text) & ",'" & txtDesg.Text & "','" & txtDesg.Text & "','" _
                    & DeptCd & "','" & DeptCd & "','" & CatgCd & "','" & CatgCd & "','" _
                    & IIf(chkPF.Checked, "C", "A") & "','" & IIf(chkEsi.Checked, "Y", "N") & "')"
            LineInsertAdapeter(gsSql)
            For Each EdRow As DataRow In TbEarnDetl.Rows
                If EdRow("EarnAmt") > 0 Then
                    If EdRow("ET") <> "C" Then
                        gsSql = "insert into BbPAGen..PrEarnDedu(cEmpCode, cVarCode, nEDAmt) values('" _
                                & EmpCd & "','" & EdRow("EarnCode") & "'," & EdRow("EarnAmt") & " )"
                        LineInsertAdapeter(gsSql)
                    Else
                        gsSql = "insert into BbPAGen..PrEarnPer(cEmpCode, cVarCode, nDeduPer) values('" _
                                & EmpCd & "','" & EdRow("EarnCode") & "'," & EdRow("EarnAmt") & " )"
                        LineInsertAdapeter(gsSql)
                    End If
                End If
            Next

            For Each EdRow As DataRow In TbDeduDetl.Rows
                If EdRow("DeduAmt") > 0 Then
                    If EdRow("DT") = "D" Then
                        gsSql = "insert into BbPAGen..PrEarnDedu(cEmpCode, cVarCode, nEDAmt) values('" _
                                & EmpCd & "','" & EdRow("DeduCode") & "'," & EdRow("DeduAmt") & " )"
                        LineDeleteAdapeter(gsSql)
                    Else
                        gsSql = "insert into BbPAGen..PrDeduPer(cEmpCode, cVarCode, nDeduPer) values('" _
                                & EmpCd & "','" & EdRow("DeduCode") & "'," & EdRow("DeduAmt") & " )"
                        LineInsertAdapeter(gsSql)
                    End If
                End If
            Next
            If chkPF.Checked Then
                gsSql = "update BbPAGen..PrEmpMas set cPfFlag = 'C', cPfNo = '" & txtPF.Text.Trim _
                        & "', lPfDate = '" & Format(dtpPf.Value, "yyyy/MM/dd") _
                        & "', nEePfCeil = " & Val(txtEPfCeil.Text) _
                        & ", nEePfPer = " & Val(txtEPfPer.Text) _
                        & ", nErPfCeil = " & Val(txtRPfCeil.Text) _
                        & ", nErPfPer = " & Val(txtRPfPer.Text) _
                        & ", nErFpfPer = " & Val(txtRFpfPer.Text) _
                        & " where cEmpCode = '" & EmpCd & "' "
                LineUpdateAdapeter(gsSql)
            End If
            If chkEsi.Checked Then
                gsSql = "update BbPAGen..PrEmpMas set bEsiElig = 1, cEsiNo = '" & txtEsi.Text.Trim _
                        & "', cEsiLocat = '" & txtLocation.Text.Trim _
                        & "', lEsiDate = '" & Format(dtpEsi.Value, "yyyy/MM/dd") _
                        & "', nEeEsiPer = " & Val(txtEEsiPer.Text) _
                        & ", nErEsiPer = " & Val(txtREsiPer.Text) _
                        & " where cEmpCode = '" & EmpCd & "' "
                LineUpdateAdapeter(gsSql)
            End If

        ElseIf SalMode = "MOD" Then
            DocNo = IncIncMax
            'DELETE OLD DATAS
            gsSql = "delete from BbPAGen..PrEarnDedu where cEmpCode = '" & EmpCd & "'"
            LineDeleteAdapeter(gsSql)
            gsSql = "delete from BbPAGen..PrEarnPer where cEmpCode = '" & EmpCd & "'"
            LineDeleteAdapeter(gsSql)
            gsSql = "delete from BbPAGen..PrDeduPer where cEmpCode = '" & EmpCd & "'"
            LineDeleteAdapeter(gsSql)
            gsSql = "update BbPAGen..PrIncrement set lEffFrom = '" & Format(dtpEffect.Value, "yyyy/MM/dd") _
                    & "', nPrevRate = " & Val(txtPrevRate.Text) _
                    & ", nIncrement = " & Val(txtIncrement.Text) _
                    & ", nCurrRate = " & Val(txtGross.Text) _
                    & ", nOthers = " & Val(txtOther.Text) _
                    & ", cPrevDesgName = '" & txtDesg.Text _
                    & "', cCurrDesgName = '" & txtDesg.Text _
                    & "', cPrevDeptCode = '" & DeptCd & "', cCurrDeptCode = '" & DeptCd _
                    & "', cPrevCatg = '" & CatgCd & "', cCurrCatg = '" & CatgCd _
                    & "', cPfFlag = '" & IIf(chkPF.Checked, "C", "A") _
                    & "', cEsiFlag = '" & IIf(chkEsi.Checked, "Y", "N") _
                    & "' where cEmpCode = '" & EmpCd & "' and nIncDoc = " & DocNo
            LineUpdateAdapeter(gsSql)
            For Each EdRow As DataRow In TbEarnDetl.Rows
                If EdRow("EarnAmt") > 0 Then
                    If EdRow("ET") <> "C" Then
                        gsSql = "insert into BbPAGen..PrEarnDedu(cEmpCode, cVarCode, nEDAmt) values('" _
                                & EmpCd & "','" & EdRow("EarnCode") & "'," & EdRow("EarnAmt") & " )"
                        LineInsertAdapeter(gsSql)
                    Else
                        gsSql = "insert into BbPAGen..PrEarnPer(cEmpCode, cVarCode, nDeduPer) values('" _
                                & EmpCd & "','" & EdRow("EarnCode") & "'," & EdRow("EarnAmt") & " )"
                        LineInsertAdapeter(gsSql)
                    End If
                End If
            Next

            For Each EdRow As DataRow In TbDeduDetl.Rows
                If EdRow("DeduAmt") > 0 Then
                    If EdRow("DT") = "D" Then
                        gsSql = "insert into BbPAGen..PrEarnDedu(cEmpCode, cVarCode, nEDAmt) values('" _
                                & EmpCd & "','" & EdRow("DeduCode") & "'," & EdRow("DeduAmt") & " )"
                        LineInsertAdapeter(gsSql)
                    Else
                        gsSql = "insert into BbPAGen..PrDeduPer(cEmpCode, cVarCode, nDeduPer) values('" _
                                & EmpCd & "','" & EdRow("DeduCode") & "'," & EdRow("DeduAmt") & " )"
                        LineInsertAdapeter(gsSql)
                    End If
                End If
            Next
            If chkPF.Checked Then
                gsSql = "update BbPAGen..PrEmpMas set cPfFlag = 'C', cPfNo = '" & txtPF.Text.Trim _
                        & "', lPfDate = '" & Format(dtpPf.Value, "yyyy/MM/dd") _
                        & "', nEePfCeil = " & Val(txtEPfCeil.Text) _
                        & ", nEePfPer = " & Val(txtEPfPer.Text) _
                        & ", nErPfCeil = " & Val(txtRPfCeil.Text) _
                        & ", nErPfPer = " & Val(txtRPfPer.Text) _
                        & ", nErFpfPer = " & Val(txtRFpfPer.Text) _
                        & " where cEmpCode = '" & EmpCd & "' "
                LineUpdateAdapeter(gsSql)
            Else
                gsSql = "update BbPAGen..PrEmpMas set cPfFlag = 'A' where cEmpCode = '" & EmpCd & "' "
                LineUpdateAdapeter(gsSql)
            End If
            If chkEsi.Checked Then
                gsSql = "update BbPAGen..PrEmpMas set bEsiElig = 1, cEsiNo = '" & txtEsi.Text.Trim _
                        & "', cEsiLocat = '" & txtLocation.Text.Trim _
                        & "', lEsiDate = '" & Format(dtpEsi.Value, "yyyy/MM/dd") _
                        & "', nEeEsiPer = " & Val(txtEEsiPer.Text) _
                        & ", nErEsiPer = " & Val(txtREsiPer.Text) _
                        & " where cEmpCode = '" & EmpCd & "' "
                LineUpdateAdapeter(gsSql)
            Else
                gsSql = "update BbPAGen..PrEmpMas set bEsiElig = 0 where cEmpCode = '" & EmpCd & "' "
                LineUpdateAdapeter(gsSql)
            End If
        End If
    End Sub

    Public Sub LeaveInsert()
        'If cmbLeaYr.SelectedIndex > -1 Then
        '    gsSql = "delete BbPAGen..PrLeavAlw where cEmpCode = '" & EmpCd.Trim & "' and cPrYear = '" _
        '            & cmbLeaYr.Text.Trim) & "'"
        '    gConnection.Execute(gsSql)
        '    For Each drow As DataRow In TbLeave.Rows
        '        If drow("LeaveDays") > 0 Then
        '            gsSql = "insert into BbPAGen..PrLeavAlw(cDivCode, cPrYear, cEmpCode, cLeaveNo, nAlwDay,nTakeDay) " _
        '                    & "values('" & DivCode) & "','" & cmbLeaYr.Text.Trim) & "','" & EmpCd.Trim & "','" _
        '                    & drow("LeaveNo").ToString.Trim & "'," & Val(drow("LeaveDays").ToString) _
        '                    & "," & Val(drow("TakeDays").ToString) & ")"
        '            gConnection.Execute(gsSql)
        '        End If
        '    Next
        'End If
    End Sub



    Public Sub pprCancel()
        Call pprReset()
    End Sub


    Private Sub GrdLeaveFill(ByVal LYr As String)
        '    If LYr) <> "" Then
        '        grdLeave.Enabled = False
        '        For Kb = 0 To grdLeave.Rows.Count - 1
        '            If grdLeave.Rows.Count = 0 Then Exit For
        '            grdLeave.Rows(Kb).Cells(4).Value = 0
        '            grdLeave.Rows(Kb).Cells(5).Value = 0
        '        Next
        '        grdLeave.Enabled = True
        '        gsSql = "select * from BbPAGen..PrLeavAlw where cEmpCode = '" & EmpCd & "' and cPryear = '" _
        '                & LYr & "' order by cLeaveNo desc "
        '        gConnection.Execute(gsSql)
        '        If rs1.State = 1 Then rs1.Close()
        '        rs1.Open(gsSql, gConnection, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockReadOnly)
        '        If rs1.RecordCount > 0 Then
        '            rs1.MoveFirst()
        '            txtTLeaDays.Text = 0
        '            While Not rs1.EOF
        '                For Each dr As DataRow In TbLeave.Rows
        '                    If dr("LeaveNo") = rs1("cLeaveNo") Then
        '                        dr("LeaveDays") = rs1("nAlwDay")
        '                        dr("TakeDays") = rs1("nTakeDay")
        '                        If dr("LeaveNo").ToString <> "A0" Then
        '                            If dr("LeaveDays") > 0 Then
        '                                txtTLeaDays.Text = Val(txtTLeaDays.Text) + Val(dr("LeaveDays").ToString)
        '                            End If
        '                        End If
        '                        Exit For
        '                    End If
        '                Next
        '                rs1.MoveNext()
        '            End While
        '        End If
        '        grdLeave.Refresh()
        '    End If
    End Sub




    Private Sub chkLiv_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkLiv.CheckedChanged
        If Mode = "MOD" Then
            If chkLiv.Checked Then
                If Year(dtpLeave.Value) = 1900 Then
                    dtpLeave.Value = Format(Now, "yyyy/MM/dd")
                End If
                dtpLeave.Enabled = True
                txtReason.Enabled = True
            Else
                dtpLeave.Value = CDate("1900/01/01")
                dtpLeave.Enabled = False
                txtReason.Enabled = False
            End If
        End If
    End Sub


    Private Sub DtpBirth_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles DtpBirth.KeyDown, DtpJoin.KeyDown, txtPan.KeyDown, txtQual.KeyDown, txtTicket.KeyDown, txtCard.KeyDown, numYear.KeyDown, numMonth.KeyDown, OptMale.KeyDown, OptFemale.KeyDown, txtBlood.KeyDown
        If e.KeyCode = 13 Then SendKeys.Send("{TAB}")
    End Sub

    Private Sub dtpLeave_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles dtpLeave.ValueChanged
        If Mode = "MOD" Then
            If dtpLeave.Text = "" Then
                txtReason.Enabled = False
            Else
                txtReason.Enabled = True
            End If
        End If
    End Sub

    Private Sub frmMasEmp_Deactivate(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Deactivate
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, False, False, False, False, False, False, False)
        Mode = ""
        MDI.ToolStripLabel1.Text = ""
        MDI.ToolStripLabel3.Text = ""
        MDI.MenuStrip.Visible = True
    End Sub

    Private Sub frmMasEmp_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Me.MdiParent = MDI
        Me.Dock = DockStyle.Fill
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, False, False, False, False, False, False, True)
        MDI.ToolStripLabel1.Text = "EMPLOYEE MAST"
        MDI.ToolStripLabel3.Text = ""
        MDI.MenuStrip.Visible = False
        ConBlood.Items.Clear()
        ConBlood.Items.Add("!NONE!")
        ConBlood.Items.Add("A +ve")
        ConBlood.Items.Add("A -ve")
        ConBlood.Items.Add("A1 +ve")
        ConBlood.Items.Add("A1 -ve")
        ConBlood.Items.Add("B +ve")
        ConBlood.Items.Add("B -ve")
        ConBlood.Items.Add("O +ve")
        ConBlood.Items.Add("O -ve")
        ConBlood.Items.Add("AB +ve")
        ConBlood.Items.Add("AB -ve")
        ConBlood.Items.Add("A1B +ve")
        ConBlood.Items.Add("A1B -ve")

        ConWeekOff.Items.Clear()
        ConWeekOff.Items.Add("Weekly Off is Random")
        ConWeekOff.Items(0).Tag = 0
        ConWeekOff.Items(0).ForeColor = Color.Red
        ConWeekOff.Items.Add("SUNDAY")
        ConWeekOff.Items(1).Tag = 1
        ConWeekOff.Items.Add("MONDAY")
        ConWeekOff.Items(2).Tag = 2
        ConWeekOff.Items.Add("TUESDAY")
        ConWeekOff.Items(3).Tag = 3
        ConWeekOff.Items.Add("WEDNESDAY")
        ConWeekOff.Items(4).Tag = 4
        ConWeekOff.Items.Add("THURSDAY")
        ConWeekOff.Items(5).Tag = 5
        ConWeekOff.Items.Add("FRIDAY")
        ConWeekOff.Items(6).Tag = 6
        ConWeekOff.Items.Add("SATURDAY")
        ConWeekOff.Items(7).Tag = 7
        For KbCnt = 1 To 7
            ConWeekOff.Items(KbCnt).ForeColor = Color.RoyalBlue
        Next
        Call GridStru()
        Call pprReset()
        Call ContextMenuFilling()
        chkExit.Checked = False

        'only month salary allowed
        WEEKLYToolStripMenuItem.Visible = False
        FORTNIGHTToolStripMenuItem.Visible = False
    End Sub

    Public Sub Retrieve_Detail(ByVal ElCode As String)
        'If Mode = "FIND" Then rsnavi.Find("cEmpCode = '" & ElCode & "'", 0, ADODB.SearchDirectionEnum.adSearchForward)
        tmpMode = Mode
        Mode = "MOD"
        'COMBO BOX CONTROLS
        txtDept.ReadOnly = True
        txtBran.ReadOnly = True
        txtShift.ReadOnly = True
        txtWeekOff.ReadOnly = True
        txtAttnCalc.ReadOnly = True
        txtSalaryIssued.ReadOnly = True
        txtWeekSalaryCalc.ReadOnly = True
        gsSql = "select a.*, b.cDeptName, c.cBranName, d.cCatgName, e.cShiftName from  BbPAGen..PrEmpMas a Inner Join BbPAGen..PrDeptMas b On " _
                & "b.cDeptCode = a.cDeptCode Inner Join BbPAGen..PrBranMas c On c.cBranCode = a.cBranCode Inner Join BbPAGen..PrCategory d On " _
                & "d.cCatg = a.cCatg Left Outer Join BbAtten..PrShiftMas e On e.cShift = a.cGenCode where a.cEmpCode='" & ElCode & "'"
        Dim gDataSetRet As New DataSet
        Call DataSet_Filling(gDataSetRet, gsSql)
        For Each dtRow As DataRow In gDataSetRet.Tables(0).Rows
            EmpCd = dtRow("cEmpCode")
            txtEmployee.Text = dtRow("cEmpName").ToString.Trim
            txtFather.Text = dtRow("cfhname").ToString.Trim
            txtTicket.Text = dtRow("cTickNo").ToString.Trim
            txtMail.Text = IIf(IsDBNull(dtRow("cMailId")), "", dtRow("cMailId").ToString.Trim)
            CatgCd = dtRow("ccatg").ToString.Trim
            DeptCd = dtRow("cDeptCode").ToString.Trim
            txtDept.Text = dtRow("cDeptName").ToString.Trim
            CatgCd = dtRow("cCatg").ToString.Trim
            txtCatg.Text = dtRow("cCatgName").ToString.Trim
            BankCd = dtRow("cBankCode").ToString.Trim
            If BankCd.Trim <> "" Then
                For SbCnt = 0 To ConBank.Items.Count - 1
                    If ConBank.Items(SbCnt).Tag.ToString.Trim = BankCd.Trim Then
                        txtBank.Text = ConBank.Items(SbCnt).Text
                    End If
                Next
            End If
            WeekOffNo = dtRow("nweekoff")
            txtWeekOff.Text = ConWeekOff.Items(WeekOffNo).Text
            txtDesg.Text = dtRow("cDesgName").ToString.Trim
            BranCd = dtRow("cBranCode").ToString.Trim
            txtBran.Text = dtRow("cBranName").ToString.Trim
            ShiftCd = dtRow("cGenCode").ToString.Trim
            txtShift.Text = dtRow("cShiftName").ToString.Trim
            If dtRow("csex").ToString.Trim = "M" Then
                OptMale.Checked = True
            Else
                OptFemale.Checked = True
            End If
            txtLunchMin.Text = 0
            txtOTMin.Text = 0
            If Not IsDBNull(dtRow("nLunchBrk")) Then
                txtLunchMin.Text = dtRow("nLunchBrk")
            End If
            If Not IsDBNull(dtRow("nOtMin")) Then
                txtOTMin.Text = dtRow("nOtMin")
            End If

            'BankCd = ""
            txtCard.Text = ""
            If Not IsDBNull(dtRow("cCardNo")) Then
                txtCard.Text = Val(dtRow("cCardNo"))
            End If
            DtpBirth.Value = IIf(Not IsDBNull(dtRow("lbirthdate")), dtRow("lbirthdate"), DtpBirth.MinDate)
            DtpJoin.Value = IIf(Not IsDBNull(dtRow("ljoindate")), dtRow("ljoindate"), DtpJoin.MinDate)
            dtpLeave.Value = CDate("1900/01/01")
            chkLiv.Checked = 0
            If dtRow("bWorking") = False Then
                chkLiv.Checked = 1
                If Year(dtRow("lresigndate")) > 2007 Then dtpLeave.Value = dtRow("lresigndate")
            End If
            txtReason.Text = dtRow("creason").ToString.Trim
            txtPan.Text = IIf(IsDBNull(dtRow("cPanNo")), "", dtRow("cPanNo").ToString.Trim)
            txtMobile.Text = IIf(IsDBNull(dtRow("cMobile")), "", dtRow("cMobile").ToString.Trim)
            If Not IsDBNull(dtRow("cCadre")) Then
                If dtRow("cCadre") = "S" Then
                    optStaff.Checked = True
                Else
                    optWork.Checked = True
                End If
            End If
            chkField.Checked = False
            If Not IsDBNull(dtRow("cNatWrk")) Then
                If dtRow("cNatWrk") = "F" Then
                    chkField.Checked = True
                End If
            End If
            AttCaclType = dtRow("cAttnFrom")
            If dtRow("cAttnFrom") = "M" Then
                txtAttnCalc.Text = ContAttnCalc.Items(1).Text
            ElseIf dtRow("cAttnFrom") = "H" Then
                txtAttnCalc.Text = ContAttnCalc.Items(2).Text
            ElseIf dtRow("cAttnFrom") = "W" Then
                txtAttnCalc.Text = ContAttnCalc.Items(3).Text
            Else
                txtAttnCalc.Text = ContAttnCalc.Items(0).Text
            End If
            chkOtAllowed.Checked = False
            If dtRow("bOtSalCalc") = True Then
                chkOtAllowed.Checked = True
            End If
            chkBreakTime.Checked = False
            If dtRow("bLunchDedu") = True Then
                chkBreakTime.Checked = True
            End If
            txtBankAcNo.Text = dtRow("cbkacno")
            txtBankAcName.Text = dtRow("cBankAcNm")
            If txtBank.Text.Trim <> "" Then
                txtBankAcNo.ReadOnly = False
                txtBankAcName.ReadOnly = False
            Else
                txtBankAcNo.ReadOnly = True
                txtBankAcName.ReadOnly = True
            End If
            SalaryIssued = dtRow("cSalIssue")
            If dtRow("cSalIssue") = "F" Then
                txtSalaryIssued.Text = "FORTNIGHT"
            ElseIf dtRow("cSalIssue") = "W" Then
                txtSalaryIssued.Text = "WEEKLY"
            Else
                txtSalaryIssued.Text = "MONTHLY"
                SalaryIssued = "M"
            End If
            WeekDayStart = dtRow("cWeekStart")
            txtWeekSalaryCalc.Text = ""
            If WeekDayStart <> "" Then
                For CntSB = 0 To ContSalWeek.Items.Count - 1
                    If ContSalWeek.Items(CntSB).Tag = WeekDayStart Then
                        txtWeekSalaryCalc.Text = ContSalWeek.Items(CntSB).Text
                    End If
                Next
            End If
            txtOtFact.Text = dtRow("nOtFact")
            Exit For
        Next

        txtAdd1.Text = ""
        txtAdd2.Text = ""
        txtAdd3.Text = ""
        txtCity.Text = ""
        txtPin.Text = ""
        txtState.Text = ""
        txtQual.Text = ""
        numYear.Value = 0
        numMonth.Value = 0
        gsSql = "select * from  BbPAGen..PrEmpPer where cEmpCode='" & ElCode & "'"
        Dim gDataSetLineRt As New DataSet
        Call DataSet_Filling(gDataSetLineRt, gsSql)
        For Each dtRow As DataRow In gDataSetLineRt.Tables(0).Rows
            txtAdd1.Text = dtRow("cAdd1").ToString.Trim
            txtAdd2.Text = dtRow("cAdd2").ToString.Trim
            txtAdd3.Text = dtRow("cAdd3").ToString.Trim
            txtCity.Text = dtRow("cCityName").ToString.Trim
            txtPin.Text = dtRow("cPinCode").ToString.Trim
            txtState.Text = dtRow("cStateName").ToString.Trim
            txtQual.Text = dtRow("cQual").ToString.Trim
            numYear.Text = dtRow("nExpYear").ToString.Trim
            numMonth.Text = dtRow("nExpMonth").ToString.Trim
            txtConPer.Text = IIf(IsDBNull(dtRow("cConPerson")), "", dtRow("cConPerson").ToString.Trim)
            txtPerMail.Text = IIf(IsDBNull(dtRow("cPerMail")), "", dtRow("cPerMail").ToString.Trim)
            txtPerMobile.Text = IIf(IsDBNull(dtRow("cPerMobile")), "", dtRow("cPerMobile").ToString.Trim)
            txtComAdd1.Text = IIf(IsDBNull(dtRow("cComAdd1")), "", dtRow("cComAdd1").ToString.Trim)
            txtComAdd2.Text = IIf(IsDBNull(dtRow("cComAdd2")), "", dtRow("cComAdd2").ToString.Trim)
            txtComAdd3.Text = IIf(IsDBNull(dtRow("cComAdd3")), "", dtRow("cComAdd3").ToString.Trim)
            txtComCity.Text = IIf(IsDBNull(dtRow("cComCity")), "", dtRow("cComCity").ToString.Trim)
            txtComState.Text = IIf(IsDBNull(dtRow("cComState")), "", dtRow("cComState").ToString.Trim)
            txtComPin.Text = IIf(IsDBNull(dtRow("cComPin")), "", dtRow("cComPin").ToString.Trim)
            txtBlood.Text = dtRow("cBlood").ToString.Trim
            If txtBlood.Text.Trim = "" Then txtBlood.Text = "!NONE!"
        Next
        PictureBox1.Image = Nothing
        PictureBox2.Image = Nothing
        Call LoadPhoto(ElCode)

        PictureBox1.BackgroundImageLayout = ImageLayout.Zoom
        PictureBox1.Image = PictureBox2.Image
        DivVal = 1
        PictureBox1.Refresh()
        Mode = tmpMode
        SalaryDetl(ElCode)
        If Mode = "ADD" Or Mode = "MOD" Then
            grdEarn.Columns("EarnAmt").ReadOnly = False
            grdDedu.Columns("DeduAmt").ReadOnly = False
            txtIncrement.ReadOnly = False
            chkEsi.Enabled = True
            chkPF.Enabled = True
        Else
            grdEarn.Columns("EarnAmt").ReadOnly = True
            grdDedu.Columns("DeduAmt").ReadOnly = True
            txtIncrement.ReadOnly = True
            chkEsi.Enabled = False
            chkPF.Enabled = False
        End If
        Exit Sub
ErrFailed:
        MessageBox.Show("Error " & Err.Description)
    End Sub

    Private Sub txtAcNm_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtEmployee.KeyDown, txtFather.KeyDown, txtDesg.KeyDown, txtDept.KeyDown, txtBran.KeyDown, txtBank.KeyDown, txtCatg.KeyDown
        If e.KeyCode = 13 Then SendKeys.Send("{TAB}")
    End Sub

    Private Sub txtAdd1_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtAdd1.KeyPress
        e.KeyChar = FirstCaps(e.KeyChar, sender)
    End Sub


    Private Sub txtCard_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtCard.KeyPress, txtLunchMin.KeyPress, txtOTMin.KeyPress, txtPin.KeyPress, txtComPin.KeyPress
        e.KeyChar = Numeric_Only(e.KeyChar)
    End Sub

    Private Sub txtEmp_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtEmployee.KeyPress
        e.KeyChar = UC_Valid(e.KeyChar)
    End Sub


    Private Sub txtMail_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtMail.GotFocus, txtSalaryIssued.GotFocus, txtAttnCalc.GotFocus
        If Mode = "ADD" Or Mode = "MOD" Then
            sender.readonly = False
        Else
            sender.readonly = True
        End If
    End Sub

    Private Sub txtMail_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtMail.KeyPress, txtSalaryIssued.KeyPress, txtAttnCalc.KeyPress
        If e.KeyChar = Chr(39) Then e.KeyChar = ""
    End Sub

    Private Sub txtMobile_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtMobile.KeyDown
        If e.KeyCode = Keys.Enter Then SendKeys.Send("{TAB}")
    End Sub

    Private Sub txtMobile_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtMobile.KeyPress
        If Not (e.KeyChar > Chr(47) And e.KeyChar < Chr(58)) Then
            If Not (e.KeyChar = Chr(8) Or e.KeyChar = Chr(44) Or e.KeyChar = Chr(45) Or e.KeyChar = Chr(32)) Then
                e.KeyChar = ""
            End If
        End If
    End Sub


    Private Sub txtPan_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtPan.KeyPress
        e.KeyChar = UC_Valid(e.KeyChar)
    End Sub

    Private Sub txtReason_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtReason.KeyPress
        e.KeyChar = FirstCaps(e.KeyChar, txtReason)
    End Sub

    Private Sub SavePicture()
        If OpenFileDialog1.FileName = "" Then Exit Sub
        gsSql = "Delete BbPAGen..PrEmpPhoto where cEmpCode = '" & EmpCd & "' "
        LineDeleteAdapeter(gsSql)
        Insert_Image(EmpCd)
    End Sub

    Private Sub PictureBox1_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles PictureBox1.DoubleClick
        Try
            If Mode = "ADD" Or Mode = "MOD" Then
                PictureBox1.BackgroundImageLayout = ImageLayout.Zoom
                OpenFileDialog1.Filter = "Jpg Files(*.jpg)|*.jpg|Bmp Files(*.bmp)|*.bmp|Gif Files(*.gif)|*.gif"
                OpenFileDialog1.ShowDialog()
                If OpenFileDialog1.FileName = "" Then Exit Sub
                PictureBox1.SizeMode = PictureBoxSizeMode.Zoom
                PictureBox1.Image = Image.FromFile(OpenFileDialog1.FileName)
                DivVal = 1
                PictureBox1.BackgroundImageLayout = ImageLayout.Zoom
                PictureBox1.Refresh()
            End If
        Catch ex As Exception
            OpenFileDialog1.FileName = ""
            MessageBox.Show("The File does not matched...")
        End Try
    End Sub




    Public Sub New()

        ' This call is required by the Windows Form Designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.

    End Sub


    Public Sub Insert_Image(ByVal EmpEmp As String)
        Try
            Dim st As New FileStream(OpenFileDialog1.FileName, FileMode.Open, FileAccess.Read)
            Dim mbr As BinaryReader = New BinaryReader(st)
            Dim buffer(st.Length) As Byte
            mbr.Read(buffer, 0, CInt(st.Length))
            st.Close()
            con.Open()
            Dim Str As String = "insert into BbPAGen..PrEmpPhoto(cDivCode,cEmpCode,cPhoto)  values(?,?,?)"
            Dim Cmd As New System.Data.OleDb.OleDbCommand(Str, con)
            Cmd.Parameters.Add("@cDivCode", OleDb.OleDbType.Char, 5).Value = DivCode
            Cmd.Parameters.Add("@cEmpCode", OleDb.OleDbType.Char, 5).Value = EmpEmp
            Cmd.Parameters.Add("@cPhoto", System.Data.OleDb.OleDbType.Binary, buffer.Length).Value = buffer
            Cmd.ExecuteNonQuery()
            con.Close()
            'sgBox("Image Saved Successfully")
        Catch ex As Exception
            con.Close()
            MessageBox.Show("Error In Insertphoto", "BB Payroll", MessageBoxButtons.OK, MessageBoxIcon.Error)
            MessageBox.Show(ex.ToString)
        End Try
    End Sub

    Public Sub LoadPhoto(ByVal EmpEmp As String)
        ' display image from the database
        Try
            Dim str As String = "SELECT cPhoto FROM BbPAGen..PrEmpPhoto WHERE cEmpCode = '" & EmpEmp & "' "
            con.Open()
            Dim cmd As New OleDb.OleDbCommand(str, con)
            Dim b() As Byte
            b = cmd.ExecuteScalar()
            con.Close()
            If (b.Length > 0) Then
                Dim stream As New MemoryStream(b, True)
                stream.Write(b, 0, b.Length)
                DrawToScale(New Bitmap(stream))
                stream.Close()
            Else
                PictureBox2.Image = PictureBox1.InitialImage
            End If
        Catch ex As Exception
            PictureBox2.Image = PictureBox1.InitialImage
        End Try
    End Sub

    'Function to Create Instance For the Image From the Buffer
    Private Sub DrawToScale(ByVal bmp As Image)
        PictureBox2.Image = New Bitmap(bmp)
    End Sub

    Private Sub GridStru()
        TbFindDetl = New DataTable("EmployeeMas")
        TbFindDetl.Columns.Add(New DataColumn("FSel", GetType(Boolean)))
        TbFindDetl.Columns.Add(New DataColumn("FUserId", GetType(Single)))
        TbFindDetl.Columns.Add(New DataColumn("FEnrl", GetType(String)))
        TbFindDetl.Columns.Add(New DataColumn("FEmpName", GetType(String)))
        TbFindDetl.Columns.Add(New DataColumn("FBrn", GetType(String)))
        TbFindDetl.Columns.Add(New DataColumn("FDept", GetType(String)))
        TbFindDetl.Columns.Add(New DataColumn("FDesg", GetType(String)))
        TbFindDetl.Columns.Add(New DataColumn("FCadre", GetType(String)))
        TbFindDetl.Columns.Add(New DataColumn("FShift", GetType(String)))
        TbFindDetl.Columns.Add(New DataColumn("FCatgName", GetType(String)))
        TbFindDetl.Columns.Add(New DataColumn("FAttCalc", GetType(String)))
        TbFindDetl.Columns.Add(New DataColumn("FOtElig", GetType(String)))
        TbFindDetl.Columns.Add(New DataColumn("FOtMin", GetType(String)))
        TbFindDetl.Columns.Add(New DataColumn("FBrkTm", GetType(String)))
        TbFindDetl.Columns.Add(New DataColumn("FBrkDedu", GetType(String)))
        TbFindDetl.Columns.Add(New DataColumn("FWork", GetType(String)))
        TbFindDetl.Columns.Add(New DataColumn("FEmpCd", GetType(String)))

        grdFind.DataSource = TbFindDetl
        grdFind.Refresh()

        Call Grid_Coloum(grdFind, False, True, 16, 16, "FSel", "Select", 40)
        Call Grid_Coloum(grdFind, True, True, 16, 16, "FUserId", "Device User Id", 60)
        Call Grid_Coloum(grdFind, True, True, 16, 16, "FEnrl", "Enroll No", 60)
        Call Grid_Coloum(grdFind, True, True, 16, 16, "FEmpName", "Employee Name", 180)
        Call Grid_Coloum(grdFind, True, True, 16, 16, "FBrn", "Branch / Group", 100)
        Call Grid_Coloum(grdFind, True, True, 16, 16, "FDept", "Department", 120)
        Call Grid_Coloum(grdFind, True, True, 16, 16, "FDesg", "Designation", 100)
        Call Grid_Coloum(grdFind, True, True, 16, 16, "FCadre", "Cadre", 70)
        Call Grid_Coloum(grdFind, True, True, 16, 16, "FCatgName", "Category", 150)
        Call Grid_Coloum(grdFind, True, True, 16, 16, "FAttCalc", "Att. Cal. Type", 150)
        Call Grid_Coloum(grdFind, True, True, 16, 16, "FOtElig", "O.T. Eligible", 80)
        Call Grid_Coloum(grdFind, True, True, 16, 16, "FOtMin", "Minmum O.T.", 80)
        Call Grid_Coloum(grdFind, True, True, 16, 16, "FBrkTm", "Lunch Break", 80)
        Call Grid_Coloum(grdFind, True, True, 16, 16, "FBrkDedu", "Break Deduct", 80)
        Call Grid_Coloum(grdFind, True, True, 16, 16, "FShift", "Shift Group", 150)
        Call Grid_Coloum(grdFind, True, True, 16, 16, "FWork", "Working Status", 60)
        Call Grid_Coloum(grdFind, True, False, 16, 16, "FEmpCd", "cEmpCode", 0)
        grdFind.Columns(1).Frozen = True

        TbUpdateDetl = New DataTable("Update")
        TbUpdateDetl.Columns.Add(New DataColumn("UpdName", GetType(String)))
        TbUpdateDetl.Columns.Add(New DataColumn("UpdCode", GetType(String)))
        grdUpdate.DataSource = TbUpdateDetl
        grdUpdate.Refresh()
        Call Grid_Coloum(grdUpdate, False, True, 16, 16, "UpdName", "", 290)
        Call Grid_Coloum(grdUpdate, True, False, 16, 16, "UpdCode", "Code", 0)
        grdUpdate.Refresh()


        'EARNING DETAILS
        TbEarnDetl = New DataTable()
        TbEarnDetl.Columns.Add(New DataColumn("Sno1", GetType(Single)))
        TbEarnDetl.Columns.Add(New DataColumn("EarnHead", GetType(String)))
        TbEarnDetl.Columns.Add(New DataColumn("EarnCode", GetType(String)))
        TbEarnDetl.Columns.Add(New DataColumn("EarnPer", GetType(Single)))
        TbEarnDetl.Columns.Add(New DataColumn("EarnAmt", GetType(Single)))
        TbEarnDetl.Columns.Add(New DataColumn("EarnType", GetType(String)))
        TbEarnDetl.Columns.Add(New DataColumn("ET", GetType(String)))
        TbEarnDetl.Columns.Add(New DataColumn("SalOth", GetType(String)))
        grdEarn.DataSource = TbEarnDetl
        grdEarn.Refresh()

        Call Grid_Coloum(grdEarn, True, False, 16, 16, "Sno1", "Sno", 0, "", 1)
        Call Grid_Coloum(grdEarn, True, True, 16, 16, "EarnHead", "EARNINGS HEAD", 120, "", 1)
        Call Grid_Coloum(grdEarn, True, False, 16, 16, "EarnCode", "CvARcODE", 0, "", 1)
        Call Grid_Coloum(grdEarn, True, True, 32, 64, "EarnPer", "Share %", 50, "#.00", 1)
        Call Grid_Coloum(grdEarn, False, True, 32, 64, "EarnAmt", "Amount", 70, "#.00", 1)
        Call Grid_Coloum(grdEarn, True, True, 16, 16, "EarnType", "Earn-Type", 70, "", 1)
        Call Grid_Coloum(grdEarn, True, False, 16, 16, "ET", "", 0, "", 1)
        Call Grid_Coloum(grdEarn, True, False, 16, 16, "SalOth", "", 0, "", 1)
        grdEarn.Columns("EarnHead").DefaultCellStyle.WrapMode = DataGridViewTriState.True

        grdEarn.Refresh()
        gsSql = "select cVarCode, cVarName, nSeqNo, cEarnType, cSalOther from BbPAGen..PrVarMas where cVarType = 'E' and cEarnType <> 'D' "
        If Not VdaFlg Then
            gsSql = gsSql & " and cVarCode <> 'E003' "
        End If
        gsSql = gsSql & "order by nSeqNo "
        Dim gDataSetVarEarn As New DataSet
        Call DataSet_Filling(gDataSetVarEarn, gsSql)
        For Each dtRow As DataRow In gDataSetVarEarn.Tables(0).Rows
            DRow = TbEarnDetl.NewRow
            DRow("Sno1") = dtRow("nSeqNo")
            DRow("EarnHead") = dtRow("cVarName").ToString.Trim
            DRow("EarnCode") = dtRow("cVarCode")
            If dtRow("cEarnType") = "A" Then
                DRow("EarnType") = dtRow("cSalOther") & "-" & "Atten"
            ElseIf dtRow("cEarnType") = "B" Then
                DRow("EarnType") = dtRow("cSalOther") & "-" & "Fix"
            ElseIf dtRow("cEarnType") = "C" Then
                DRow("EarnType") = dtRow("cSalOther") & "-" & "Boost"
            ElseIf dtRow("cEarnType") = "D" Then
                DRow("EarnType") = dtRow("cSalOther") & "-" & "Chg"
            Else
                DRow("EarnType") = dtRow("cSalOther") & "-" & "Perf"
            End If
            DRow("ET") = dtRow("cEarnType")
            DRow("SalOth") = dtRow("cSalOther")
            DRow("EarnPer") = 0
            DRow("EarnAmt") = 0
            TbEarnDetl.Rows.Add(DRow)
        Next
        grdEarn.AutoResizeRows()
        grdEarn.Refresh()

        'DEDUCTION DETALS
        TbDeduDetl = New DataTable()
        TbDeduDetl.Columns.Add(New DataColumn("Sno2", GetType(Single)))
        TbDeduDetl.Columns.Add(New DataColumn("DeduHead", GetType(String)))
        TbDeduDetl.Columns.Add(New DataColumn("DeduCode", GetType(String)))
        TbDeduDetl.Columns.Add(New DataColumn("DeduAmt", GetType(Single)))
        TbDeduDetl.Columns.Add(New DataColumn("DeduType", GetType(String)))
        TbDeduDetl.Columns.Add(New DataColumn("DT", GetType(String)))
        grdDedu.DataSource = TbDeduDetl
        grdDedu.Refresh()

        Call Grid_Coloum(grdDedu, True, False, 16, 16, "Sno2", "Sno", 0, "", 1)
        Call Grid_Coloum(grdDedu, True, True, 16, 16, "DeduHead", "DEDUCTION HEAD", 180, "", 1)
        Call Grid_Coloum(grdDedu, True, False, 16, 16, "DeduCode", "cVarCode", 0, "", 1)
        Call Grid_Coloum(grdDedu, False, True, 16, 64, "DeduAmt", "Amount", 70, "#.00", 1)
        Call Grid_Coloum(grdDedu, True, True, 16, 16, "DeduType", "Dedu-Type", 70, "", 1)
        Call Grid_Coloum(grdDedu, True, False, 16, 16, "DT", "", 0, "", 1)
        grdDedu.Columns("DeduHead").DefaultCellStyle.WrapMode = DataGridViewTriState.True
        grdDedu.AutoResizeRows()
        grdDedu.Refresh()

        gsSql = "select cVarCode, cVarName, nSeqNo, cDeduType from BbPAGen..PrVarMas where cVarType = 'D' and cDeduType in ('A','D') and " _
                & "cVarCode not in ('D001','D003') order by nSeqNo "
        Dim gDataSetVarNm As New DataSet
        Call DataSet_Filling(gDataSetVarNm, gsSql)
        For Each dtRow As DataRow In gDataSetVarNm.Tables(0).Rows
            DRow = TbDeduDetl.NewRow
            DRow("Sno2") = dtRow("nSeqNo")
            DRow("DeduHead") = dtRow("cVarName").ToString.Trim
            DRow("DeduCode") = dtRow("cVarCode")
            If dtRow("cDeduType") = "A" Then
                DRow("DeduType") = "%"
            ElseIf dtRow("cDeduType") = "B" Then
                DRow("DeduType") = "Adv"
            ElseIf dtRow("cDeduType") = "C" Then
                DRow("DeduType") = "Bank"
            ElseIf dtRow("cDeduType") = "D" Then
                DRow("DeduType") = "Fix"
            Else
                DRow("DeduType") = "Chg"
            End If
            DRow("DT") = dtRow("cDeduType")
            DRow("DeduAmt") = 0
            TbDeduDetl.Rows.Add(DRow)
        Next

        'EMPLOYEE HISTORY 
        TbHistDetl = New DataTable()
        TbHistDetl.Columns.Add(New DataColumn("HDocNo", GetType(Single)))
        TbHistDetl.Columns.Add(New DataColumn("HEffFr", GetType(String)))
        TbHistDetl.Columns.Add(New DataColumn("HPrRate", GetType(Single)))
        TbHistDetl.Columns.Add(New DataColumn("HIncr", GetType(Single)))
        TbHistDetl.Columns.Add(New DataColumn("HCrRate", GetType(Single)))
        TbHistDetl.Columns.Add(New DataColumn("HOther", GetType(Single)))
        TbHistDetl.Columns.Add(New DataColumn("HPrDesg", GetType(String)))
        TbHistDetl.Columns.Add(New DataColumn("HCrDesg", GetType(String)))
        TbHistDetl.Columns.Add(New DataColumn("HPrDept", GetType(String)))
        TbHistDetl.Columns.Add(New DataColumn("HCrDept", GetType(String)))
        TbHistDetl.Columns.Add(New DataColumn("HPrCatg", GetType(String)))
        TbHistDetl.Columns.Add(New DataColumn("HCrCatg", GetType(String)))
        grdHis.DataSource = TbHistDetl
        grdHis.Refresh()

        Call Grid_Coloum(grdHis, True, True, 32, 32, "HDocNo", "Sno", 40, "", 1)
        Call Grid_Coloum(grdHis, True, True, 32, 32, "HEffFr", "Effect From", 90, "", 1)
        Call Grid_Coloum(grdHis, True, True, 32, 64, "HPrRate", "Previous Rate", 90, "#.00", 1)
        Call Grid_Coloum(grdHis, True, True, 32, 64, "HIncr", "Increment", 80, "#.00", 1)
        Call Grid_Coloum(grdHis, True, True, 32, 64, "HCrRate", "Arrival Rate", 90, "#.00", 1)
        Call Grid_Coloum(grdHis, True, True, 32, 64, "HOther", "Others", 60, "#.00", 1)
        Call Grid_Coloum(grdHis, True, False, 16, 16, "HPrDesg", "Previous Designation", 150, "", 1)
        Call Grid_Coloum(grdHis, True, False, 16, 16, "HCrDesg", "Current Designation", 150, "", 1)
        Call Grid_Coloum(grdHis, True, False, 16, 16, "HPrDept", "Previous Department", 150, "", 1)
        Call Grid_Coloum(grdHis, True, False, 16, 16, "HCrDept", "Current Department", 150, "", 1)
        Call Grid_Coloum(grdHis, True, False, 16, 16, "HPrCatg", "Previous Category", 150, "", 1)
        Call Grid_Coloum(grdHis, True, False, 16, 16, "HCrCatg", "Current Category", 150, "", 1)
        grdHis.Refresh()

        'LEAVE DETALS
        TbLeavDetl = New DataTable
    End Sub

    Private Sub txtPerMail_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtPerMail.GotFocus
        If Mode = "ADD" Or Mode = "MOD" Then
            sender.readonly = False
        Else
            sender.readonly = True
        End If
    End Sub

    Private Sub txtPerMail_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtPerMail.KeyDown, txtPerMobile.KeyDown, txtComState.KeyDown, txtComPin.KeyDown, txtComCity.KeyDown, txtComAdd3.KeyDown, txtComAdd2.KeyDown, txtComAdd1.KeyDown
        If e.KeyCode = Keys.Enter Then SendKeys.Send("{TAB}")
    End Sub

    Private Sub txtMail_KeyDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtMail.KeyDown, txtState.KeyDown, txtPin.KeyDown, txtConPer.KeyDown, txtCity.KeyDown, txtAdd3.KeyDown, txtAdd2.KeyDown, txtAdd1.KeyDown, txtSalaryIssued.KeyDown, txtAttnCalc.KeyDown
        If e.KeyCode = Keys.Enter Then SendKeys.Send("{TAB}")
    End Sub


    Private Sub CmbGen_KeyDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtWeekOff.KeyDown, txtShift.KeyDown
        If e.KeyCode = Keys.Enter Then SendKeys.Send("{TAB}")
    End Sub

    Private Sub txtDesg_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtDesg.KeyPress
        e.KeyChar = UC_Valid(e.KeyChar)
    End Sub


    Private Sub txtFindName_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtFindName.TextChanged
        If Mode = "MOD" Or Mode = "DEL" Or Mode = "FIND" Then
            Call PlanRow_Filter()
        End If
    End Sub

    Private Sub txtFindCode_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtFindCode.TextChanged
        If Mode = "MOD" Or Mode = "DEL" Or Mode = "FIND" Then
            Call PlanRow_Filter()
        End If
    End Sub

    Private Sub grdFind_CellMouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellMouseEventArgs) Handles grdFind.CellMouseClick
        If e.Button = Windows.Forms.MouseButtons.Left Then
            If Mode = "MOD" Then
                If grdFind.SelectedCells(0).RowIndex <> grdFind.SelectedCells(grdFind.SelectedCells.Count - 1).RowIndex Then
                    EditToolStripMenuItem.Enabled = False
                    grdFind.ContextMenuStrip = ConFindModifyDelete
                    EmpCd = ""
                Else
                    EmpCd = grdFind.CurrentRow.Cells("FEmpCd").Value.ToString.Trim
                    EditToolStripMenuItem.Enabled = True
                    grdFind.ContextMenuStrip = ConFindModifyDelete
                End If
                SelectToolStripMenuItem.Enabled = True
                DeselectToolStripMenuItem.Enabled = True
                DepartmentChangedToolStripMenuItem.Enabled = True
                DesignationChangedToolStripMenuItem.Enabled = True
                BranchChangedToolStripMenuItem.Enabled = True
                ShiftGroupChangedToolStripMenuItem.Enabled = True
                ResiToolStripMenuItem.Enabled = True
                AttendanceCalculateTypeToolStripMenuItem.Enabled = True
            ElseIf Mode = "DEL" Or Mode = "FIND" Then
                EditToolStripMenuItem.Enabled = True
                SelectToolStripMenuItem.Enabled = False
                DeselectToolStripMenuItem.Enabled = False
                DepartmentChangedToolStripMenuItem.Enabled = False
                DesignationChangedToolStripMenuItem.Enabled = False
                BranchChangedToolStripMenuItem.Enabled = False
                ShiftGroupChangedToolStripMenuItem.Enabled = False
                ResiToolStripMenuItem.Enabled = False
                AttendanceCalculateTypeToolStripMenuItem.Enabled = False
                EmpCd = grdFind.CurrentRow.Cells("FEmpCd").Value.ToString.Trim
                grdFind.ContextMenuStrip = ConFindModifyDelete
            End If
        End If
    End Sub

    Private Sub chkExit_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkExit.Click
        If chkExit.Checked Then
            ExitData = "Y"
        Else
            ExitData = "N"
        End If
    End Sub

    Private Sub ContextMenuStrip2_Closed(ByVal sender As Object, ByVal e As System.Windows.Forms.ToolStripDropDownClosedEventArgs) Handles ConFindModifyDelete.Closed
        grdFind.ContextMenuStrip = Nothing
    End Sub

    Private Sub EditToolStripMenuItem_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles EditToolStripMenuItem.Click
        If Mode = "MOD" Or Mode = "DEL" Or Mode = "FIND" Then
            PanelFind.Visible = False
            Call Retrieve_Detail(EmpCd.Trim)
            chkExit.Enabled = True
            txtFather.Focus()
        End If
    End Sub

    Private Sub SelectToolStripMenuItem_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles SelectToolStripMenuItem.Click
        If Mode = "MOD" Then
            If grdFind.SelectedCells(0).RowIndex < grdFind.SelectedCells(grdFind.SelectedCells.Count - 1).RowIndex Then
                MinRow = grdFind.SelectedCells(0).RowIndex
                MaxRow = grdFind.SelectedCells(grdFind.SelectedCells.Count - 1).RowIndex
            Else
                MaxRow = grdFind.SelectedCells(0).RowIndex
                MinRow = grdFind.SelectedCells(grdFind.SelectedCells.Count - 1).RowIndex
            End If
            For SbCnt = MinRow To MaxRow
                grdFind.Rows(SbCnt).Cells(0).Value = True
            Next
        End If
    End Sub

    Private Sub DeselectToolStripMenuItem_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles DeselectToolStripMenuItem.Click
        If Mode = "MOD" Then
            If grdFind.SelectedCells(0).RowIndex < grdFind.SelectedCells(grdFind.SelectedCells.Count - 1).RowIndex Then
                MinRow = grdFind.SelectedCells(0).RowIndex
                MaxRow = grdFind.SelectedCells(grdFind.SelectedCells.Count - 1).RowIndex
            Else
                MaxRow = grdFind.SelectedCells(0).RowIndex
                MinRow = grdFind.SelectedCells(grdFind.SelectedCells.Count - 1).RowIndex
            End If
            For SbCnt = MinRow To MaxRow
                grdFind.Rows(SbCnt).Cells(0).Value = False
            Next
        End If
    End Sub

    Private Sub DepartmentChangedToolStripMenuItem_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles DepartmentChangedToolStripMenuItem.Click
        ModFlag = "DEPT"
        ModCode = ""
        txtUpdate.Text = ""
        grdUpdate.Visible = False
        PanelUpdate.Visible = True
        lblMod.Text = "Department"
        grdUpdate.Columns("UpdName").HeaderText = "Department"
        TbUpdateDetl.Clear()
        gsSql = "Select * from BbPAGen..PrDeptMas order by cDeptName "
        Dim gDataSetDept As New DataSet
        Call DataSet_Filling(gDataSetDept, gsSql)
        For Each dtRow As DataRow In gDataSetDept.Tables(0).Rows
            Row1 = TbUpdateDetl.NewRow()
            Row1.Item("UpdName") = dtRow("cDeptName")
            Row1.Item("UpdCode") = dtRow("cDeptCode")
            TbUpdateDetl.Rows.Add(Row1)
        Next
    End Sub

    Private Sub Update_Emp(ByVal QryQry As String)
        SeekRow = TbFindDetl.Select("FSel")
        If SeekRow.Length > 0 Then
            For SchCnt = 0 To SeekRow.Length - 1
                'gsSql = "update BbPAGen..PrEmpMas set cDeptCode = '" & ModCode & "' where cEmpCode = '"
                LineUpdateAdapeter(QryQry & SeekRow(SchCnt).Item("FEmpCd") & "' ")
            Next
            MessageBox.Show("Successfull Updated...")
            PanelUpdate.Visible = False
            Call pprReset()
        Else
            MessageBox.Show("Should be select Mimimum One Employee...")
            PanelUpdate.Visible = False
        End If
    End Sub

    Private Sub BtnUpd_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles BtnUpd.Click
        If ModFlag = "DEPT" Then
            If ModCode.Trim <> "" Then
                Call Update_Emp("update BbPAGen..PrEmpMas set cDeptCode = '" & ModCode & "' where cEmpCode = '")
            Else
                MessageBox.Show("Should be Select Department...")
            End If
        ElseIf ModFlag = "BRAN" Then
            If ModCode.Trim <> "" Then
                Call Update_Emp("update BbPAGen..PrEmpMas set cBranCode = '" & ModCode & "' where cEmpCode = '")
            Else
                MessageBox.Show("Should be Select Branch...")
            End If
        ElseIf ModFlag = "SHIFT" Then
            If ModCode.Trim <> "" Then
                Call Update_Emp("update BbPAGen..PrEmpMas set cGenCode = '" & ModCode & "' where cEmpCode = '")
            Else
                MessageBox.Show("Should be Select Shift Group...")
            End If
        ElseIf ModFlag = "DESG" Then
            If txtUpdate.Text.Trim <> "" Then
                Call Update_Emp("update BbPAGen..PrEmpMas set cDesgName = '" & txtUpdate.Text & "' where cEmpCode = '")
            Else
                MessageBox.Show("Should be Enter Designation...")
            End If
        ElseIf ModFlag = "REGN" Then
            If txtUpdate.Text <> "" Then
                If MessageBox.Show("Think Twise, Do You Update the Bulk Posting for Resignation...", "BBHRMS", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) = Windows.Forms.DialogResult.Yes Then
                    Call Update_Emp("update BbPAGen..PrEmpMas set bWorking = 0, cReason = '" & txtUpdate.Text & "' where cEmpCode = '")
                End If
            Else
                MessageBox.Show("Should be Enter Resignation Reason...")
            End If
        ElseIf ModFlag = "CALC" Then
            'ModCode = ""
            'If grdUpdate.Text = "FINGER REGULAR" Then
            '    ModCode = "R"
            'ElseIf grdUpdate.Text = "FINGER HOUR MONTHLY" Then
            '    ModCode = "H"
            'ElseIf grdUpdate.Text = "FINGER HOUR WEEKLY" Then
            '    ModCode = "W"
            'Else
            '    ModCode = "M"
            'End If
            If ModCode.Trim <> "" Then
                SelFlag = False
                Call Update_Emp("update BbPAGen..PrEmpMas set cAttnFrom = '" & ModCode & "' where cEmpCode = '")
            Else
                MessageBox.Show("Should be Select Attendance Calculate Type...")
            End If
        End If
    End Sub

    Private Sub BtnCancel_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles BtnCancel.Click
        PanelUpdate.Visible = False
    End Sub

    Private Sub BranchChangedToolStripMenuItem_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles BranchChangedToolStripMenuItem.Click
        ModFlag = "BRAN"
        ModCode = ""
        txtUpdate.Text = ""
        grdUpdate.Visible = False
        PanelUpdate.Visible = True
        lblMod.Text = "Branch"
        grdUpdate.Columns("UpdName").HeaderText = "Branch"
        TbUpdateDetl.Clear()
        gsSql = "Select * from BbPAGen..PrBranMas order by cBranName "
        Dim gDataSetDept As New DataSet
        Call DataSet_Filling(gDataSetDept, gsSql)
        For Each dtRow As DataRow In gDataSetDept.Tables(0).Rows
            Row1 = TbUpdateDetl.NewRow()
            Row1.Item("UpdName") = dtRow("cBranName")
            Row1.Item("UpdCode") = dtRow("cBranCode")
            TbUpdateDetl.Rows.Add(Row1)
        Next
    End Sub

    Private Sub ShiftGroupChangedToolStripMenuItem_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles ShiftGroupChangedToolStripMenuItem.Click
        ModFlag = "SHIFT"
        ModCode = ""
        txtUpdate.Text = ""
        grdUpdate.Visible = False
        PanelUpdate.Visible = True
        lblMod.Text = "Shift Group"
        grdUpdate.Columns("UpdName").HeaderText = "Shift Group"
        TbUpdateDetl.Clear()
        gsSql = "Select cShift, cShiftName from BbAtten..PrShiftMas where right(cShift,1) = 'A' order by cShiftName "
        Dim gDataSetDept As New DataSet
        Call DataSet_Filling(gDataSetDept, gsSql)
        For Each dtRow As DataRow In gDataSetDept.Tables(0).Rows
            Row1 = TbUpdateDetl.NewRow()
            Row1.Item("UpdName") = dtRow("cShiftName")
            Row1.Item("UpdCode") = dtRow("cShift")
            TbUpdateDetl.Rows.Add(Row1)
        Next
    End Sub

    Private Sub DesignationChangedToolStripMenuItem_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles DesignationChangedToolStripMenuItem.Click
        ModFlag = "DESG"
        ModCode = ""
        txtUpdate.Text = ""
        grdUpdate.Visible = False
        PanelUpdate.Visible = True
        lblMod.Text = "Designation"
        'grdUpdate.Columns("UpdName").HeaderText = "Designation"
        TbUpdateDetl.Clear()
        txtUpdate.Text = ""
    End Sub

    Private Sub ResiToolStripMenuItem_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles ResiToolStripMenuItem.Click
        ModFlag = "REGN"
        ModCode = ""
        txtUpdate.Text = ""
        grdUpdate.Visible = False
        PanelUpdate.Visible = True
        lblMod.Text = "Designation"
        'grdUpdate.Columns("UpdName").HeaderText = "Designation"
        TbUpdateDetl.Clear()
        txtUpdate.Text = ""
    End Sub

    Private Sub ConDepartment_ItemClicked(ByVal sender As Object, ByVal e As System.Windows.Forms.ToolStripItemClickedEventArgs) Handles ConDepartment.ItemClicked
        If Mode = "ADD" Or Mode = "MOD" Then
            txtDept.Text = e.ClickedItem.Text.Trim
            DeptCd = e.ClickedItem.Tag.ToString.Trim
        End If
    End Sub

    Private Sub ContextMenuFilling()

        EePfCeil = 0
        ErPfCeil = 0
        EeEsiCeil = 0
        gsSql = "select * from BbPAGen..PrParam "
        Dim gDataSetParam As New DataSet
        Call DataSet_Filling(gDataSetParam, gsSql)
        For Each dtRow As DataRow In gDataSetParam.Tables(0).Rows
            EePfCeil = dtRow("nEPfCeil")
            ErPfCeil = dtRow("nCPfCeil")
            EeEsiCeil = dtRow("nEEsiCeil")
            If dtRow("cDaDiffVar") = "E003" Then
                VdaFlg = True
            Else
                VdaFlg = False
            End If
            CompanyPf = dtRow("cComPFNo") & "/"
        Next

        'DEPARTMENT.
        Sb = 0
        ContFindDept.Items.Clear()
        ContFindDept.Items.Add("ALL")
        ContFindDept.Items(0).Tag = "ALL"
        ContFindDept.Items(0).ForeColor = Color.RoyalBlue
        ConDepartment.Items.Clear()
        gsSql = "select *  from BbPAGen..PrDeptMas order by cDeptName "
        Dim gDataSetDept As New DataSet
        Call DataSet_Filling(gDataSetDept, gsSql)
        For Each dtRow As DataRow In gDataSetDept.Tables(0).Rows
            ConDepartment.Items.Add(dtRow("cDeptName"))
            ConDepartment.Items(Sb).Tag = dtRow("cDeptCode")
            ConDepartment.Items(Sb).ForeColor = Color.RoyalBlue
            ContFindDept.Items.Add(dtRow("cDeptName"))
            ContFindDept.Items(Sb + 1).Tag = dtRow("cDeptCode")
            ContFindDept.Items(Sb + 1).ForeColor = Color.RoyalBlue
            Sb += 1
        Next

        'BRANCH
        Sb = 0
        ContFindBran.Items.Clear()
        ContFindBran.Items.Add("ALL")
        ContFindBran.Items(0).Tag = "ALL"
        ContFindBran.Items(0).ForeColor = Color.RoyalBlue
        ConBranch.Items.Clear()
        gsSql = "select * from BbPAGen..PrBranMas order by cBranName "
        Dim gDataSetBran As New DataSet
        Call DataSet_Filling(gDataSetBran, gsSql)
        For Each dtRow As DataRow In gDataSetBran.Tables(0).Rows
            ConBranch.Items.Add(dtRow("cBranName"))
            ConBranch.Items(Sb).Tag = dtRow("cBranCode")
            ConBranch.Items(Sb).ForeColor = Color.RoyalBlue
            ContFindBran.Items.Add(dtRow("cBranName"))
            ContFindBran.Items(Sb + 1).Tag = dtRow("cBranCode")
            ContFindBran.Items(Sb + 1).ForeColor = Color.RoyalBlue
            Sb += 1
        Next

        'BANK
        ConBank.Items.Clear()
        ConBank.Items.Add("CASH")
        ConBank.Items(0).Tag = "CASH"
        Sb = 1
        gsSql = "select * from BbPAGen..PrBankMas order by cBankName "
        Dim gDataSetBank As New DataSet
        Call DataSet_Filling(gDataSetBank, gsSql)
        For Each dtRow As DataRow In gDataSetBank.Tables(0).Rows
            ConBank.Items.Add(dtRow("cBankName"))
            ConBank.Items(Sb).Tag = dtRow("cBankCode")
            ConBank.Items(Sb).ForeColor = Color.RoyalBlue
            Sb += 1
        Next

        'CATEGORY
        Sb = 0
        ContFindCatg.Items.Clear()
        ContFindCatg.Items.Add("ALL")
        ContFindCatg.Items(0).Tag = "ALL"
        ConCategory.Items.Clear()
        gsSql = "select * from BbPAGen..PrCategory order by cCatgName "
        Dim gDataSetCatg As New DataSet
        Call DataSet_Filling(gDataSetCatg, gsSql)
        For Each dtRow As DataRow In gDataSetCatg.Tables(0).Rows
            ConCategory.Items.Add(dtRow("cCatgName"))
            ConCategory.Items(Sb).Tag = dtRow("cCatg")
            ConCategory.Items(Sb).ForeColor = Color.RoyalBlue
            ContFindCatg.Items.Add(dtRow("cCatgName"))
            ContFindCatg.Items(Sb).Tag = dtRow("cCatg")
            Sb += 1
        Next

        'SHIFT
        Sb = 0
        ConShift.Items.Clear()
        gsSql = "select * from BbAtten..PrShiftMas where RIGHT(cShift,1)='A' order by cShiftName "
        Dim gDataSetShift As New DataSet
        Call DataSet_Filling(gDataSetShift, gsSql)
        For Each dtRow As DataRow In gDataSetShift.Tables(0).Rows
            ConShift.Items.Add(dtRow("cShiftName"))
            ConShift.Items(Sb).Tag = dtRow("cShift")
            ConShift.Items(Sb).ForeColor = Color.RoyalBlue
            Sb += 1
        Next
    End Sub


    Private Sub ConBranch_ItemClicked(ByVal sender As Object, ByVal e As System.Windows.Forms.ToolStripItemClickedEventArgs) Handles ConBranch.ItemClicked
        If Mode = "ADD" Or Mode = "MOD" Then
            txtBran.Text = e.ClickedItem.Text.Trim
            BranCd = e.ClickedItem.Tag.ToString.Trim
        End If
    End Sub

    Private Sub ConCategory_ItemClicked(ByVal sender As Object, ByVal e As System.Windows.Forms.ToolStripItemClickedEventArgs) Handles ConCategory.ItemClicked
        If Mode = "ADD" Or Mode = "MOD" Then
            txtCatg.Text = e.ClickedItem.Text.Trim
            CatgCd = e.ClickedItem.Tag.ToString.Trim
        End If
    End Sub

    Private Sub ConBank_ItemClicked(ByVal sender As Object, ByVal e As System.Windows.Forms.ToolStripItemClickedEventArgs) Handles ConBank.ItemClicked
        If Mode = "ADD" Or Mode = "MOD" Then
            If e.ClickedItem.Text.Trim = "CASH" Then
                txtBank.Text = ""
                txtBankAcName.Text = ""
                txtBankAcNo.Text = ""
                BankCd = ""
                txtBankAcNo.ReadOnly = True
                txtBankAcName.ReadOnly = True
            Else
                txtBank.Text = e.ClickedItem.Text.Trim
                BankCd = e.ClickedItem.Tag.ToString.Trim
                txtBankAcNo.ReadOnly = False
                txtBankAcName.ReadOnly = False
                If txtBankAcName.Text = "" Then
                    txtBankAcName.Text = txtEmployee.Text.ToUpper.Trim
                End If
            End If
        End If
    End Sub


    Private Sub ConBlood_ItemClicked(ByVal sender As Object, ByVal e As System.Windows.Forms.ToolStripItemClickedEventArgs) Handles ConBlood.ItemClicked
        If Mode = "ADD" Or Mode = "MOD" Then
            txtBlood.Text = e.ClickedItem.Text.Trim
        End If
    End Sub

    Private Sub ConShift_ItemClicked(ByVal sender As Object, ByVal e As System.Windows.Forms.ToolStripItemClickedEventArgs) Handles ConShift.ItemClicked
        If Mode = "ADD" Or Mode = "MOD" Then
            txtShift.Text = e.ClickedItem.Text.Trim
            If ShiftCd.Trim <> e.ClickedItem.Tag.ToString.Trim Then
                ShiftCd = e.ClickedItem.Tag.ToString.Trim
                gsSql = "select a.*from BbAtten..PrShiftMas a where a.cShift = '" & ShiftCd & "' "
                Dim gDataSetSf As New DataSet
                Call DataSet_Filling(gDataSetSf, gsSql)
                For Each dtRow As DataRow In gDataSetSf.Tables(0).Rows
                    txtLunchMin.Text = dtRow("nMBrkTime")
                    txtOTMin.Text = dtRow("nOtMinimum")
                Next
            End If
        End If
    End Sub

    Private Sub ConWeekOff_ItemClicked(ByVal sender As Object, ByVal e As System.Windows.Forms.ToolStripItemClickedEventArgs) Handles ConWeekOff.ItemClicked
        If Mode = "ADD" Or Mode = "MOD" Then
            txtWeekOff.Text = e.ClickedItem.Text.Trim
            WeekOffNo = e.ClickedItem.Tag
        End If
    End Sub

    Private Sub AttendanceCalculateTypeToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AttendanceCalculateTypeToolStripMenuItem.Click
        ModFlag = "CALC"
        ModCode = ""
        txtUpdate.Text = ""
        grdUpdate.Visible = False
        PanelUpdate.Visible = True
        lblMod.Text = "Attn. Calc."
        grdUpdate.Columns("UpdName").HeaderText = "Attn. Calc."
        TbUpdateDetl.Clear()
        Row1 = TbUpdateDetl.NewRow()
        Row1.Item("UpdName") = "FINGER REGULAR"
        Row1.Item("UpdCode") = "R"
        TbUpdateDetl.Rows.Add(Row1)
        Row1 = TbUpdateDetl.NewRow()
        Row1.Item("UpdName") = "FINGER HOUR MONTHLY"
        Row1.Item("UpdCode") = "H"
        TbUpdateDetl.Rows.Add(Row1)
        Row1 = TbUpdateDetl.NewRow()
        Row1.Item("UpdName") = "FINGER HOUR WEEKLY"
        Row1.Item("UpdCode") = "W"
        TbUpdateDetl.Rows.Add(Row1)
        Row1 = TbUpdateDetl.NewRow()
        Row1.Item("UpdName") = "MANUAL"
        Row1.Item("UpdCode") = "M"
        TbUpdateDetl.Rows.Add(Row1)
    End Sub

    Private Sub txtBankAcNo_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtBankAcNo.KeyPress
        If e.KeyChar = "'" Or e.KeyChar = "`" Then
            e.KeyChar = ""
        Else
            If BankCd.Trim = "" Then
                e.KeyChar = ""
            Else
                e.KeyChar = Numeric_Only(e.KeyChar)
            End If
        End If
    End Sub

    Private Sub txtUpdate_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtUpdate.DoubleClick
        If Mode <> "" Then
            If ModFlag = "DESG" Or ModFlag = "REGN" Then Exit Sub
            If PanelFind.Visible Then
                PanelUpdate.Height = PanelFind.Height - 100
                grdUpdate.Height = PanelUpdate.Height - 70
                grdUpdate.Visible = True
                txtUpdate.ReadOnly = False
            End If
        End If
    End Sub

    Private Sub txtUpdate_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtUpdate.GotFocus
        If Mode <> "" Then
            If ModFlag = "DESG" Or ModFlag = "REGN" Then Exit Sub
            If PanelFind.Visible Then
                If txtUpdate.Text.Trim = "" Or ModCode.Trim = "" Then
                    PanelUpdate.Height = PanelFind.Height - 100
                    grdUpdate.Height = PanelUpdate.Height - 70
                    grdUpdate.Visible = True
                    txtUpdate.ReadOnly = False
                End If
            End If
        End If
    End Sub

    Private Sub txtUpdate_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtUpdate.KeyDown
        If PanelUpdate.Visible Then
            If e.KeyCode = Keys.Down Then
                grdUpdate.Focus()
            End If
        End If
    End Sub

    Private Sub txtUpdate_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtUpdate.TextChanged
        Try
            TbUpdateDetl.DefaultView.RowFilter = "UpdName like '%" & txtUpdate.Text.Trim & "%'"
        Catch ex As Exception

        End Try
    End Sub

    Private Sub grdUpdate_CellMouseDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellMouseEventArgs) Handles grdUpdate.CellMouseDoubleClick
        If Mode <> "" Then
            If grdUpdate.Visible Then
                If grdUpdate.CurrentCell.RowIndex = -1 Then Exit Sub
                grdUpdate.Visible = False
                ModCode = grdUpdate.CurrentRow.Cells("UpdCode").Value
                txtUpdate.Text = grdUpdate.CurrentRow.Cells("UpdName").Value
                txtUpdate.ReadOnly = True
            End If
        End If
    End Sub

    Private Sub grdUpdate_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles grdUpdate.KeyDown
        If Mode <> "" Then
            If e.KeyCode = Keys.Enter Then
                If grdUpdate.Visible Then
                    If grdUpdate.CurrentCell.RowIndex = -1 Then Exit Sub
                    grdUpdate.Visible = False
                    ModCode = grdUpdate.CurrentRow.Cells("UpdCode").Value
                    txtUpdate.Text = grdUpdate.CurrentRow.Cells("UpdName").Value
                    txtUpdate.ReadOnly = True
                End If
            End If
        End If
    End Sub


    Private Sub ContFindBran_ItemClicked(ByVal sender As Object, ByVal e As System.Windows.Forms.ToolStripItemClickedEventArgs) Handles ContFindBran.ItemClicked
        If Panel5.Visible Then
            txtFindBranch.Text = e.ClickedItem.Text.Trim
            Call PlanRow_Filter()
        End If
    End Sub

    Private Sub ContFindDept_ItemClicked(ByVal sender As Object, ByVal e As System.Windows.Forms.ToolStripItemClickedEventArgs) Handles ContFindDept.ItemClicked
        If Panel5.Visible Then
            txtFindDept.Text = e.ClickedItem.Text.Trim
            Call PlanRow_Filter()
        End If
    End Sub

    Private Sub PlanRow_Filter()
        Try
            QryFilter = ""
            If txtFindName.Text.Trim <> "" Then
                QryFilter = "FEmpName like '%" & txtFindName.Text.Trim & "%'"
            End If
            'ENROLL NUMBER 
            If txtFindCode.Text.Trim <> "" Then
                If QryFilter.Trim = "" Then
                    QryFilter = "FEnrl like '%" & txtFindCode.Text.Trim & "%'"
                Else
                    QryFilter = QryFilter & " AND FEnrl like '%" & txtFindCode.Text.Trim & "%'"
                End If
            End If

            'BRANCH FILTER
            If txtFindBranch.Text.Trim <> "ALL" Then
                If QryFilter.Trim = "" Then
                    QryFilter = "FBrn = '" & txtFindBranch.Text.Trim & "'"
                Else
                    QryFilter = QryFilter & " AND FBrn = '" & txtFindBranch.Text.Trim & "'"
                End If
            End If
            'DEPARTMENT FILTER
            If txtFindDept.Text.Trim <> "ALL" Then
                If QryFilter.Trim = "" Then
                    QryFilter = "FDept = '" & txtFindDept.Text.Trim & "'"
                Else
                    QryFilter = QryFilter & " AND FDept = '" & txtFindDept.Text.Trim & "'"
                End If
            End If
            'CATEGORY FILTER
            If txtFindCatg.Text.Trim <> "ALL" Then
                If QryFilter.Trim = "" Then
                    QryFilter = "FCatgName = '" & txtFindCatg.Text.Trim & "'"
                Else
                    QryFilter = QryFilter & " AND FCatgName = '" & txtFindCatg.Text.Trim & "'"
                End If
            End If

            If QryFilter.Trim = "" Then
                TbFindDetl.DefaultView.RowFilter = Nothing
            Else
                TbFindDetl.DefaultView.RowFilter = QryFilter
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub ContAttnCalc_ItemClicked(ByVal sender As Object, ByVal e As System.Windows.Forms.ToolStripItemClickedEventArgs) Handles ContAttnCalc.ItemClicked
        If Mode = "ADD" Or Mode = "MOD" Then
            txtAttnCalc.Text = e.ClickedItem.Text.Trim
            AttCaclType = e.ClickedItem.Tag
        End If
    End Sub

    Private Sub ContFindCatg_ItemClicked(ByVal sender As Object, ByVal e As System.Windows.Forms.ToolStripItemClickedEventArgs) Handles ContFindCatg.ItemClicked
        If Mode = "ADD" Or Mode = "MOD" Then
            txtFindCatg.Text = e.ClickedItem.Text.Trim
            Call PlanRow_Filter()
        End If
    End Sub

    Private Sub ContSalaryIssued_ItemClicked(ByVal sender As Object, ByVal e As System.Windows.Forms.ToolStripItemClickedEventArgs) Handles ContSalaryIssued.ItemClicked
        If Mode = "ADD" Or Mode = "MOD" Then
            txtSalaryIssued.Text = e.ClickedItem.Text.Trim
            SalaryIssued = e.ClickedItem.Tag
            If txtSalaryIssued.Text.ToUpper.Trim <> "WEEKLY" Then
                txtWeekSalaryCalc.Text = ""
                WeekDayStart = ""
            End If
        End If
    End Sub

    Private Sub ContSalWeek_ItemClicked(ByVal sender As Object, ByVal e As System.Windows.Forms.ToolStripItemClickedEventArgs) Handles ContSalWeek.ItemClicked
        If Mode = "ADD" Or Mode = "MOD" Then
            If txtSalaryIssued.Text.ToUpper.Trim = "WEEKLY" Then
                txtWeekSalaryCalc.Text = e.ClickedItem.Text.Trim
                WeekDayStart = e.ClickedItem.Tag
            Else
                txtWeekSalaryCalc.Text = ""
                WeekDayStart = ""
            End If
        End If
    End Sub

    Private Sub SalaryDetl(ByVal EmpEmpCd As String)
        PanelPf.Enabled = False
        PanelEsi.Enabled = False
        txtEPfPer.ReadOnly = True
        txtRPfPer.ReadOnly = True
        txtRFpfPer.ReadOnly = True
        txtComPF.ReadOnly = True
        txtPrevRate.ReadOnly = True
        txtOther.ReadOnly = True
        txtGross.ReadOnly = True
        dtpPf.Value = dtpPf.Value.AddDays(-(dtpPf.Value.Day - 1))
        txtEEsiPer.ReadOnly = True
        txtREsiPer.ReadOnly = True
        dtpEsi.Value = dtpEsi.Value.AddDays(-(dtpEsi.Value.Day - 1))
        'EARNING SHARE
        For Each EdRow As DataRow In TbEarnDetl.Rows
            EdRow("EarnPer") = 0
        Next
        grdEarn.Refresh()
        gsSql = "select * from BbPAGen..PrEarnShare where cCatg = '" & CatgCd & "' "
        Dim gDataSetEarnSh As New DataSet
        Call DataSet_Filling(gDataSetEarnSh, gsSql)
        For Each dtRow As DataRow In gDataSetEarnSh.Tables(0).Rows
            For Each EdRow As DataRow In TbEarnDetl.Rows
                If EdRow("EarnCode").ToString.Trim = dtRow("cVarCode").ToString.Trim Then
                    EdRow("EarnPer") = dtRow("nPercent")
                    Exit For
                End If
            Next
        Next
        'OTHERS
        gsSql = "select a.*, c.cDeptName, b.cCatgName, b.cMonDly, d.cBranPfNo from BbPAGen..PrEmpMas a, " _
                & "BbPAGen..PrCategory b, BbPAGen..PrDeptMas c, BbPAGen..PrBranMas d where a.cEmpCode = '" _
                & EmpEmpCd & "' and b.cCatg = a.cCatg and c.cDeptCode = a.cDeptCode and d.cBranCode = a.cBranCode "
        Dim gDataSetFindAll As New DataSet
        Call DataSet_Filling(gDataSetFindAll, gsSql)
        For Each dtRow As DataRow In gDataSetFindAll.Tables(0).Rows
            txtComPF.Text = IIf(IsDBNull(dtRow("cBranPfNo")), "", dtRow("cBranPfNo"))
            txtDesg.Text = dtRow("cDesgName")
            If dtRow("cMonDly") = "M" Then
                lblGross.Text = "MONTHLY"
            Else
                lblGross.Text = "DAY"
            End If
            lblGross.ForeColor = Color.Magenta
            If dtRow("cPFFlag") = "C" Then
                chkPF.Checked = True
                'chkPF.Enabled = False
                txtPF.Text = dtRow("cPfNo")
                dtpPf.Value = dtRow("lPfDate")
                txtEPfCeil.Text = dtRow("nEePfCeil")
                txtRPfCeil.Text = dtRow("nErPfCeil")
                txtEPfPer.Text = dtRow("nEePfPer")
                txtRPfPer.Text = dtRow("nErPfPer")
                txtRFpfPer.Text = dtRow("nErFpfPer")
            Else
                chkPF.Checked = False
                chkPF.Enabled = True
                txtPF.Text = ""
                dtpPf.Value = Now
                txtEPfCeil.Text = EePfCeil
                txtRPfCeil.Text = ErPfCeil
                txtEPfPer.Text = "12.00"
                txtRPfPer.Text = "3.67"
                txtRFpfPer.Text = "8.33"
            End If
            If dtRow("bEsiElig") Then
                chkEsi.Checked = True
                txtEEsiPer.Text = dtRow("nEeEsiPer")
                txtREsiPer.Text = dtRow("nErEsiPer")
                txtEsi.Text = dtRow("cEsiNo")
                dtpEsi.Value = dtRow("lEsiDate")
                txtLocation.Text = dtRow("cEsiLocat")
            Else
                chkEsi.Checked = False
                txtEEsiPer.Text = "0.75"
                txtREsiPer.Text = "3.25"
                txtEsi.Text = ""
                dtpEsi.Value = Now
                txtLocation.Text = ""
            End If
            Exit For
        Next
        txtPrevRate.Text = 0
        txtIncrement.Text = 0
        txtGross.Text = 0
        For SbCnt = 0 To grdEarn.Rows.Count - 1
            grdEarn.Rows(SbCnt).Cells("EarnAmt").Value = 0
        Next
        For SbCnt = 0 To grdDedu.Rows.Count - 1
            grdDedu.Rows(SbCnt).Cells("DeduAmt").Value = 0
        Next
        IncPayMax = 0
        IncIncMax = 0
        'EFFECT FROM
        gsSql = "select isnull(max(cYear+cMonth),'') from BbPayroll..PrPayHead where cEmpCode = '" & EmpEmpCd & "' "
        Dim gDataSetEffFr As New DataSet
        Call DataSet_Filling(gDataSetEffFr, gsSql)
        If gDataSetEffFr.Tables(0).Rows.Count > 0 Then
            If gDataSetEffFr.Tables(0).Rows(0).Item(0).ToString.Trim = "" Then
                gsSql = "select isnull(lJoinDate,'') as lJoinDate  from BbPAGen..PrEmpMas where cEmpCode = '" & EmpEmpCd & "' "
                Dim gDataSetEmpDetl As New DataSet
                Call DataSet_Filling(gDataSetEmpDetl, gsSql)
                If gDataSetEmpDetl.Tables(0).Rows.Count > 0 Then
                    dtpEffect.MinDate = CDate("1900/01/01")
                    dtpEffect.Value = gDataSetEmpDetl.Tables(0).Rows(0).Item("lJoinDate")
                    If dtpEffect.Value.Year < 1950 Then
                        dtpEffect.Value = Now
                        dtpEffect.MinDate = dtpEffect.Value.AddYears(-1)
                    Else
                        dtpEffect.MinDate = dtpEffect.Value.AddDays(-(dtpEffect.Value.Day - 1))
                    End If
                End If
            Else
                dtpEffect.MinDate = CDate("1900/01/01")
                dtpEffect.Value = CDate(Strings.Left(gDataSetEffFr.Tables(0).Rows(0).Item(0).ToString.Trim, 4) & "/" & Strings.Right(gDataSetEffFr.Tables(0).Rows(0).Item(0).ToString.Trim, 2) & "/01")
                dtpEffect.Value = dtpEffect.Value.AddMonths(1)
                dtpEffect.MinDate = dtpEffect.Value
            End If
        End If

        'PAY HEAD MAXIMUM INCREMENT DETAILS
        gsSql = "select isnull(max(nIncDoc),0) from BbPayroll..PrPayHead where cEmpCode = '" & EmpEmpCd & "' "
        Dim gDataSeMaxIncr As New DataSet
        Call DataSet_Filling(gDataSeMaxIncr, gsSql)
        If gDataSeMaxIncr.Tables(0).Rows.Count > 0 Then
            IncPayMax = gDataSeMaxIncr.Tables(0).Rows(0).Item(0)
        End If
        'INCREMENT TABLE MAXIMUM INCREMENT DETAILS
        gsSql = "select isnull(max(nIncDoc),0) from BbPAGen..PrIncrement where cEmpCode = '" & EmpEmpCd & "' "
        Dim gDataSeIncrMax As New DataSet
        Call DataSet_Filling(gDataSeIncrMax, gsSql)
        If gDataSeIncrMax.Tables(0).Rows.Count > 0 Then
            IncIncMax = gDataSeIncrMax.Tables(0).Rows(0).Item(0)
        End If
        If IncIncMax > IncPayMax Then
            SalMode = "MOD"
            gsSql = "select * from BbPAGen..PrIncrement where cEmpCode = '" & EmpEmpCd & "' and nIncDoc = " & IncIncMax
            Dim gDataSePrIncr As New DataSet
            Call DataSet_Filling(gDataSePrIncr, gsSql)
            If gDataSePrIncr.Tables(0).Rows.Count > 0 Then
                txtPrevRate.Text = Format(gDataSePrIncr.Tables(0).Rows(0).Item("nPrevRate"), "#0.00")
                AltPreRate = gDataSePrIncr.Tables(0).Rows(0).Item("nPrevRate")
                txtIncrement.Text = Format(gDataSePrIncr.Tables(0).Rows(0).Item("nIncrement"), "#0.00")
                AltIncr = gDataSePrIncr.Tables(0).Rows(0).Item("nIncrement")
                txtGross.Text = Format(gDataSePrIncr.Tables(0).Rows(0).Item("nCurrRate"), "#0.00")
                AltCurIncr = gDataSePrIncr.Tables(0).Rows(0).Item("nCurrRate")
                Call Earn_Adjust()
            End If
        Else
            SalMode = "ADD"
            gsSql = "select * from BbPAGen..PrIncrement where cEmpCode = '" & EmpEmpCd & "' and nIncDoc = " & IncIncMax
            Dim gDataSetIncDoc As New DataSet
            Call DataSet_Filling(gDataSetIncDoc, gsSql)
            If gDataSetIncDoc.Tables(0).Rows.Count > 0 Then
                txtPrevRate.Text = Format(gDataSetIncDoc.Tables(0).Rows(0).Item("nCurrRate"), "#0.00")
                AltPreRate = gDataSetIncDoc.Tables(0).Rows(0).Item("nCurrRate")
                txtIncrement.Text = 0
                AltIncr = 0
                txtGross.Text = Format(Val(txtPrevRate.Text) + Val(txtIncrement.Text), "#0.00")
                AltCurIncr = Val(txtPrevRate.Text) + Val(txtIncrement.Text)
                Call Earn_Adjust()
            End If
        End If
        gsSql = "select * from BbPAGen..PrEarnDedu where cEmpCode = '" & EmpEmpCd & "'"
        Dim gDataSetEArnDedu As New DataSet
        Call DataSet_Filling(gDataSetEArnDedu, gsSql)
        'EARNING DETIALS
        For Each dtRow As DataRow In gDataSetEArnDedu.Tables(0).Rows
            For Each EdRow As DataRow In TbEarnDetl.Rows
                If EdRow("EarnCode") = dtRow("cVarCode") Then
                    EdRow("EarnAmt") = dtRow("nEDAmt")
                    Exit For
                End If
            Next
        Next
        'DEDUCTION DETIALS
        For Each dtRow As DataRow In gDataSetEArnDedu.Tables(0).Rows
            For Each EdRow As DataRow In TbDeduDetl.Rows
                If EdRow("DeduCode") = dtRow("cVarCode") Then
                    EdRow("DeduAmt") = dtRow("nEDAmt")
                    Exit For
                End If
            Next
        Next
        'EARN PER TABLE
        gsSql = "select * from BbPAGen..PrEarnPer where cEmpCode = '" & EmpEmpCd & "'"
        Dim gDataSetEarnPer As New DataSet
        Call DataSet_Filling(gDataSetEarnPer, gsSql)
        For Each dtRow As DataRow In gDataSetEarnPer.Tables(0).Rows
            For Each EdRow As DataRow In TbEarnDetl.Rows
                If EdRow("EarnCode") = dtRow("cVarCode") Then
                    EdRow("EarnAmt") = dtRow("nDeduPer")
                    Exit For
                End If
            Next
        Next
        'DEDUCTION PER TABLE
        gsSql = "select * from BbPAGen..PrDeduPer where cEmpCode = '" & EmpEmpCd & "'"
        Dim gDataSetDeduPer As New DataSet
        Call DataSet_Filling(gDataSetDeduPer, gsSql)
        For Each dtRow As DataRow In gDataSetDeduPer.Tables(0).Rows
            For Each EdRow As DataRow In TbDeduDetl.Rows
                If EdRow("DeduCode") = dtRow("cVarCode") Then
                    EdRow("DeduAmt") = dtRow("nDeduPer")
                    Exit For
                End If
            Next
        Next

        'EMPLOYEE HISTORY
        TbHistDetl.Clear()
        grdHis.Refresh()
        gsSql = "select a.*, b.cDeptName as PrevDept, c.cDeptName as CurrDept, d.cCatgName as PrevCatg, " _
                & "e.cCatgName as CurrCatg from BbPAGen..PrIncrement a, BbPAGen..PrDeptMas b, " _
                & "BbPAGen..PrDeptMas c, BbPAGen..PrCategory d, BbPAGen..PrCategory e " _
                & "where a.cEmpCode = '" & EmpEmpCd & "' and b.cDeptCode = a.cPrevDeptCode and " _
                & "c.cDeptCode = a.cCurrDeptCode and d.cCatg = a.cPrevCatg and  e.cCatg = a.cCurrCatg " _
                & "order by a.nIncDoc "
        Dim gDataSetHist As New DataSet
        Call DataSet_Filling(gDataSetHist, gsSql)
        For Each dtRow As DataRow In gDataSetHist.Tables(0).Rows
            DRow = TbHistDetl.NewRow
            DRow("HDocNo") = dtRow("nIncDoc")
            DRow("HEffFr") = Format(dtRow("lEffFrom"), "dd/MM/yyyy")
            DRow("HPrRate") = dtRow("nPrevRate")
            DRow("HIncr") = dtRow("nIncrement")
            DRow("HCrRate") = dtRow("nCurrRate")
            DRow("HOther") = dtRow("nOthers")
            DRow("HPrDesg") = dtRow("cPrevDesgName")
            DRow("HCrDesg") = dtRow("cCurrDesgName")
            DRow("HPrDept") = dtRow("PrevDept")
            DRow("HCrDept") = dtRow("CurrDept")
            DRow("HPrCatg") = dtRow("PrevCatg")
            DRow("HCrCatg") = dtRow("CurrCatg")
            TbHistDetl.Rows.Add(DRow)
        Next
    End Sub

    Private Sub Earn_Adjust()
        ShareAmt = Val(txtGross.Text) / 100
        For Each EdRow As DataRow In TbEarnDetl.Rows
            If Strings.Left(EdRow("SalOth"), 1) = "S" And EdRow("ET") <> "C" Then
                EdRow("EarnAmt") = EdRow("EarnPer") * ShareAmt
            End If
        Next
        grdEarn.Refresh()
    End Sub

    Private Sub txtIncrement_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtIncrement.GotFocus
        If Mode = "ADD" Or Mode = "MOD" Then
            If Val(txtIncrement.Text) = 0 Then
                txtIncrement.Text = ""
            End If
            MDI.TsbSave.Enabled = False
        End If
    End Sub

    Private Sub txtIncrement_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtIncrement.KeyPress
        e.KeyChar = Numeric_Only(e.KeyChar)
    End Sub

    Private Sub txtIncrement_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtIncrement.Leave
        If Mode = "ADD" Or Mode = "MOD" Then
            MDI.TsbSave.Enabled = True
            txtIncrement.Text = Format(Val(txtIncrement.Text), "#0.00")
        End If
    End Sub

    Private Sub txtIncrement_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtIncrement.TextChanged
        If Mode = "ADD" Or Mode = "MOD" Then
            txtGross.Text = Format(Val(txtPrevRate.Text) + Val(txtIncrement.Text), "#.00")
            Call Earn_Adjust()
        End If
    End Sub

    Private Sub grdEarn_CellEndEdit(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles grdEarn.CellEndEdit
        If Mode = "ADD" Or Mode = "MOD" Then
            GrsAmt = 0
            OthAmt = 0
            For SbCnt = 0 To grdEarn.Rows.Count - 1
                If Not IsDBNull(grdEarn.Rows(SbCnt).Cells("EarnAmt").Value) Then
                    If grdEarn.Rows(SbCnt).Cells("SalOth").Value = "S" Then
                        If grdEarn.Rows(SbCnt).Cells("ET").Value <> "C" Then
                            GrsAmt += Val(grdEarn.Rows(SbCnt).Cells("EarnAmt").Value)
                        End If
                    Else
                        If grdEarn.Rows(SbCnt).Cells("ET").Value <> "C" Then
                            OthAmt += Val(grdEarn.Rows(SbCnt).Cells("EarnAmt").Value)
                        End If
                    End If
                End If
            Next
            txtGross.Text = Format(GrsAmt, "#.00")
            txtOther.Text = Format(OthAmt, "#.00")
            txtIncrement.Text = Format(Val(txtGross.Text) - Val(txtPrevRate.Text), "#.00")
        End If
    End Sub


    Private Sub chkEsi_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkEsi.CheckedChanged
        If chkEsi.Checked Then
            PanelEsi.Enabled = True
        Else
            PanelEsi.Enabled = False
        End If
    End Sub

    Private Sub chkPF_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkPF.CheckedChanged
        If chkPF.Checked Then
            PanelPf.Enabled = True
        Else
            PanelPf.Enabled = False
        End If
    End Sub

    Private Sub ContOtFact_ItemClicked(ByVal sender As Object, ByVal e As System.Windows.Forms.ToolStripItemClickedEventArgs) Handles ContOtFact.ItemClicked
        If Mode = "ADD" Or Mode = "MOD" Then
            txtOtFact.Text = e.ClickedItem.Text.Trim
        End If
    End Sub

    Private Sub chkOtAllowed_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkOtAllowed.CheckedChanged
        If Mode = "ADD" Or Mode = "MOD" Then
            If chkOtAllowed.Checked = True Then
                If Val(txtOTMin.Text) <= 0 Then
                    txtOTMin.Text = "60"
                End If
            Else
                txtOTMin.Text = ""
            End If
        End If
    End Sub


End Class
