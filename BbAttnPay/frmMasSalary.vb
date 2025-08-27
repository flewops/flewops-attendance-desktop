Class frmMasSalary
    Dim TbSalary As DataTable
    Dim TbEarnDedu As DataTable
    Dim TbEarn As DataTable
    Dim TbDedu As DataTable
    Dim TbHis As DataTable
    Dim DRow As DataRow
    Dim gDataSetNavi As New DataSet
    Dim NaviRowIndex As Single
    Dim SenderObject As Object
    Dim E_Event As System.EventArgs
    Dim EmpCd, CatgCd As String
    Dim Sb, Bb, Kb As Integer
    Dim Xb, Yb, Zb As Integer
    Dim TotRate As Double
    Dim EffFrom As Date
    Dim GrsAmt, ShareAmt As Double
    Dim OthAmt As Double
    Dim EePfCeil, ErPfCeil As Double
    Dim EeEsiCeil As Double
    Dim VdaFlg As Boolean
    Dim DocNo As Integer
    Dim PreDeptCode, CurDeptCode As String
    Dim PreCatgCode, CurCatgCode As String
    Dim PreDesgName, CurDesgName As String
    Dim CompanyPf As String
    Dim IncPayMax, IncIncMax As Integer
    Dim QryFilter As String

    Private Sub frmSetupBank_Deactivate(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Deactivate
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, False, False, False, False, False, False, False)
        Mode = ""
        MDI.ToolStripLabel1.Text = ""
        MDI.ToolStripLabel3.Text = ""
        MDI.MenuStrip.Visible = True
    End Sub

    Public Sub pprNew()
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, True, True, False, False, False, False, False)
        grdSalary.RowCount = 0
    End Sub

    Public Sub pprModify()
        Call Frm_Clear(Me)
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, True, True, False, False, False, False, False)
        grdSalary.RowCount = 0
    End Sub

    Public Sub pprDelete()
        Call Frm_Clear(Me)
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, True, True, False, False, False, False, False)
        grdSalary.RowCount = 0
    End Sub

    Public Sub pprSave()
        dtpEffect.Value = dtpEffect.Value.AddDays(-(dtpEffect.Value.Day - 1))
        If Val(txtGross.Text) <= 0 Then MessageBox.Show("Should be Enter Current Salary/Rate...") : Exit Sub
        ShareAmt = 0
        For Each EdRow As DataRow In TbEarn.Rows
            If Strings.Left(EdRow("SalOth"), 1) = "S" And EdRow("ET") <> "C" Then
                ShareAmt += EdRow("EarnAmt")
            End If
        Next
        If Math.Round(Val(txtGross.Text), 0) <> Math.Round(ShareAmt, 0) Then
            MessageBox.Show("Please Check Gross amount...")
            Exit Sub
        End If

        If Mode = "ADD" Then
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
                    & Val(txtOther.Text) & ",'" & lblDesgName.Text & "','" & lblDesgName.Text & "','" _
                    & PreDeptCode & "','" & CurDeptCode & "','" & PreCatgCode & "','" & CurCatgCode & "','" _
                    & IIf(chkPF.Checked, "C", "A") & "','" & IIf(chkEsi.Checked, "Y", "N") & "')"
            LineInsertAdapeter(gsSql)
            For Each EdRow As DataRow In TbEarn.Rows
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

            For Each EdRow As DataRow In TbDedu.Rows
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
            gsSql = "update BbPAGen..PrEmpMas set nOtFact = " & Val(txtOtFact.Text) & " where cEmpCode = '" & EmpCd & "' "
            LineUpdateAdapeter(gsSql)
            If chkPF.Checked Then
                gsSql = "update BbPAGen..PrEmpMas set cPfFlag = 'C', cPfNo = '" & txtPF.Text.Trim _
                        & "', lPfDate = '" & Format(dtpPf.Value, "yyyy/MM/dd") _
                        & "', nEePfCeil = " & Val(txtEPfCeil.Text) _
                        & ", nEePfPer = " & Val(txtEPfPer.Text) _
                        & ", nErPfCeil = " & Val(txtRPfCeil.Text) _
                        & ", nErPfPer = " & Val(txtRPfPer.Text) _
                        & ", nErFpfPer = " & Val(txtRFpfPer.Text) _
                        & ", nOtFact = " & Val(txtOtFact.Text) _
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

            'UPDATE SALARY GRID
            grdSalary.CurrentRow.Cells("SlRate").Value = Val(txtGross.Text)
            For Each EdRow As DataRow In TbEarnDedu.Rows
                Sb = Int(EdRow("ClNo"))
                grdSalary.CurrentRow.Cells(Sb).Value = 0
            Next
            'EARNING UPDATE TO SALARY GRID
            For Each FillRow As DataRow In TbEarn.Rows
                For Each EdRow As DataRow In TbEarnDedu.Rows
                    If EdRow("VarCd").ToString.Trim = FillRow("EarnCode").ToString.Trim Then
                        Sb = Int(EdRow("ClNo"))
                        grdSalary.CurrentRow.Cells(Sb).Value = Val(FillRow("EarnAmt"))
                        Exit For
                    End If
                Next
            Next
            'PF ELIGIBLE
            For Each EdRow As DataRow In TbEarnDedu.Rows
                If EdRow("VarCd").ToString.Trim = "D001" Then
                    Sb = Int(EdRow("ClNo"))
                    If chkPF.Checked Then
                        grdSalary.CurrentRow.Cells(Sb).Value = Val(txtEPfPer.Text)
                    Else
                        grdSalary.CurrentRow.Cells(Sb).Value = 0
                    End If
                    Exit For
                End If
            Next
            'ESI ELIGIGLE
            For Each EdRow As DataRow In TbEarnDedu.Rows
                If EdRow("VarCd").ToString.Trim = "D003" Then
                    Sb = Int(EdRow("ClNo"))
                    If chkEsi.Checked Then
                        grdSalary.CurrentRow.Cells(Sb).Value = Val(txtEEsiPer.Text)
                    Else
                        grdSalary.CurrentRow.Cells(Sb).Value = 0
                    End If
                    Exit For
                End If
            Next
            'DEDUCTION UPDATE TO SALARY GRID
            For Each FillRow As DataRow In TbDedu.Rows
                For Each EdRow As DataRow In TbEarnDedu.Rows
                    If EdRow("VarCd").ToString.Trim = FillRow("DeduCode").ToString.Trim Then
                        Sb = Int(EdRow("ClNo"))
                        grdSalary.CurrentRow.Cells(Sb).Value = Val(FillRow("DeduAmt"))
                        Exit For
                    End If
                Next
            Next
            'INSENTIVE 
            gsSql = "delete from BbPAGen..PrInsentive where cEmpCode = '" & EmpCd & "'"
            LineDeleteAdapeter(gsSql)
            gsSql = "Insert into BbPAGen..PrInsentive(cEmpCode, nAttInsen, nOtInsen) values('" & EmpCd & "'," & Val(txtAttnInsentive.Text) & ",0)"
            LineInsertAdapeter(gsSql)
            Call MsgFlash("Record(s) Sussessfully Inserted", Me)

        ElseIf Mode = "MOD" Then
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
                    & ", cPfFlag = '" & IIf(chkPF.Checked, "C", "A") _
                    & "', cEsiFlag = '" & IIf(chkEsi.Checked, "Y", "N") _
                    & "' where cEmpCode = '" & EmpCd & "' and nIncDoc = " & DocNo
            LineUpdateAdapeter(gsSql)
            For Each EdRow As DataRow In TbEarn.Rows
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
            For Each EdRow As DataRow In TbDedu.Rows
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
            gsSql = "update BbPAGen..PrEmpMas set nOtFact = " & Val(txtOtFact.Text) & " where cEmpCode = '" & EmpCd & "' "
            LineUpdateAdapeter(gsSql)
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
            'UPDATE SALARY GRID
            grdSalary.CurrentRow.Cells("SlRate").Value = Val(txtGross.Text)
            For Each EdRow As DataRow In TbEarnDedu.Rows
                Sb = Int(EdRow("ClNo"))
                grdSalary.CurrentRow.Cells(Sb).Value = 0
            Next
            'EARNING UPDATE TO SALARY GRID
            For Each FillRow As DataRow In TbEarn.Rows
                For Each EdRow As DataRow In TbEarnDedu.Rows
                    If EdRow("VarCd").ToString.Trim = FillRow("EarnCode").ToString.Trim Then
                        Sb = Int(EdRow("ClNo"))
                        grdSalary.CurrentRow.Cells(Sb).Value = Val(FillRow("EarnAmt"))
                        Exit For
                    End If
                Next
            Next
            'PF ELIGIBLE
            For Each EdRow As DataRow In TbEarnDedu.Rows
                If EdRow("VarCd").ToString.Trim = "D001" Then
                    Sb = Int(EdRow("ClNo"))
                    If chkPF.Checked Then
                        grdSalary.CurrentRow.Cells(Sb).Value = Val(txtEPfPer.Text)
                    Else
                        grdSalary.CurrentRow.Cells(Sb).Value = 0
                    End If
                    Exit For
                End If
            Next
            'ESI ELIGIGLE
            For Each EdRow As DataRow In TbEarnDedu.Rows
                If EdRow("VarCd").ToString.Trim = "D003" Then
                    Sb = Int(EdRow("ClNo"))
                    If chkEsi.Checked Then
                        grdSalary.CurrentRow.Cells(Sb).Value = Val(txtEEsiPer.Text)
                    Else
                        grdSalary.CurrentRow.Cells(Sb).Value = 0
                    End If
                    Exit For
                End If
            Next
            'DEDUCTION UPDATE TO SALARY GRID
            For Each FillRow As DataRow In TbDedu.Rows
                For Each EdRow As DataRow In TbEarnDedu.Rows
                    If EdRow("VarCd").ToString.Trim = FillRow("DeduCode").ToString.Trim Then
                        Sb = Int(EdRow("ClNo"))
                        grdSalary.CurrentRow.Cells(Sb).Value = Val(FillRow("DeduAmt"))
                        Exit For
                    End If
                Next
            Next
            'INSENTIVE 
            gsSql = "delete from BbPAGen..PrInsentive where cEmpCode = '" & EmpCd & "'"
            LineDeleteAdapeter(gsSql)
            gsSql = "Insert into BbPAGen..PrInsentive(cEmpCode, nAttInsen, nOtInsen) values('" & EmpCd & "'," & Val(txtAttnInsentive.Text) & ",0)"
            LineInsertAdapeter(gsSql)
            Call MsgFlash("Record(s) Sussessfully Modified", Me)
        ElseIf Mode = "DEL" Then
            If MsgBox("Do you want to delete?", vbYesNo) = vbYes Then
                If MsgBox("It is not possible to retrieve the deleted data in future." & vbNewLine & "Are you sure do you want to continue?", vbYesNo) = vbYes Then
                    Call MsgFlash("Record(s) Sussessfully Deleted", Me)
                Else
                    MsgBox("Deletion Aborted ...")
                End If
            Else
                MsgBox("Deletion Aborted ...")
            End If
        End If
        Call pprReset()
    End Sub

    Public Sub pprReset()
        Call Frm_Clear(Me)
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, False, True, False, False, False, False, False)
        Me.Dock = DockStyle.Fill
        MDI.ToolStripLabel3.Text = ""
        PanelEdit.Visible = False
        PanelFilter.Visible = True
        grdSalary.ContextMenuStrip = Nothing
        TbSalary.DefaultView.RowFilter = Nothing
        txtFindBranch.Text = "ALL"
        txtFindDept.Text = "ALL"
        txtFindBranch.ReadOnly = True
        txtFindDept.ReadOnly = True
        txtIncrement.ReadOnly = True
        txtOtFact.ReadOnly = True
        lblDeptName.Text = ""
        lblDesgName.Text = ""
        lblCatgName.Text = ""
    End Sub

    Public Sub pprFind()
        Call Frm_Clear(Me)
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, False, True, False, False, False, False, False)
        grdSalary.RowCount = 0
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

    Public Sub GridStruct()
        TbEarnDedu = New DataTable
        TbEarnDedu.Columns.Add(New DataColumn("ClNo", GetType(Single)))
        TbEarnDedu.Columns.Add(New DataColumn("VarCd", GetType(String)))
        TbEarnDedu.Clear()

        'SALARY DETAILS
        TbSalary = New DataTable()
        TbSalary.Columns.Add(New DataColumn("SlEnroll", GetType(String)))
        TbSalary.Columns.Add(New DataColumn("SlEName", GetType(String)))
        TbSalary.Columns.Add(New DataColumn("SlBran", GetType(String)))
        TbSalary.Columns.Add(New DataColumn("SlDeptName", GetType(String)))
        TbSalary.Columns.Add(New DataColumn("SlCatg", GetType(String)))
        TbSalary.Columns.Add(New DataColumn("SlSalType", GetType(String)))
        TbSalary.Columns.Add(New DataColumn("SlRate", GetType(Single)))
        TbSalary.Columns.Add(New DataColumn("SlEffFrom", GetType(String)))
        TbSalary.Columns.Add(New DataColumn("SlEmpCd", GetType(String)))
        TbSalary.Columns.Add(New DataColumn("SlCatgCd", GetType(String)))
        'EARNING ROWS ATTACHED
        gsSql = "select * from BbPAGen..PrVarMas where cVarType = 'E' and cEarnType <> 'D' order by cEarnType, cVarCode "
        Dim gDataSetEarn As New DataSet
        Call DataSet_Filling(gDataSetEarn, gsSql)
        For SbCnt = 1 To gDataSetEarn.Tables(0).Rows.Count
            TbSalary.Columns.Add(New DataColumn(("Earn" & Strings.Right("0" & SbCnt, 2)), GetType(Single)))
        Next
        'DEDUCTION ROWS ATTACHED
        gsSql = "select * from BbPAGen..PrVarMas where cVarType = 'D' and cDeduType in('A', 'D') " _
        & "order by cDeduType, cVarCode "
        Dim gDataSetDedu As New DataSet
        Call DataSet_Filling(gDataSetDedu, gsSql)
        For SbCnt = 1 To gDataSetDedu.Tables(0).Rows.Count
            TbSalary.Columns.Add(New DataColumn(("Dedu" & Strings.Right("0" & SbCnt, 2)), GetType(Single)))
        Next
        grdSalary.DataSource = TbSalary
        grdSalary.Refresh()

        Call Grid_Coloum(grdSalary, True, True, 16, 16, "SlEnroll", "Enroll No.", 80, "", 1)
        Call Grid_Coloum(grdSalary, True, True, 16, 16, "SlEName", "Employee Name", 150, "", 1)
        Call Grid_Coloum(grdSalary, True, True, 16, 16, "SlBran", "Branch", 120, "", 1)
        Call Grid_Coloum(grdSalary, True, True, 16, 16, "SlDeptName", "Department", 100, "", 1)
        Call Grid_Coloum(grdSalary, True, True, 16, 16, "SlCatg", "Category", 100, "", 1)
        Call Grid_Coloum(grdSalary, True, True, 16, 16, "SlSalType", "Rate Fixed on", 80, "", 1)
        Call Grid_Coloum(grdSalary, True, True, 32, 64, "SlRate", "Rate", 80, "#.00", 1)
        Call Grid_Coloum(grdSalary, True, True, 16, 32, "SlEffFrom", "Effect From", 80, "", 1)
        Call Grid_Coloum(grdSalary, True, False, 16, 64, "SlEmpCd", "cEmpCode", 0, "", 1)
        Call Grid_Coloum(grdSalary, True, False, 16, 64, "SlCatgCd", "cCatg", 0, "", 1)
        grdSalary.Columns("SlEName").Frozen = True
        Bb = 9
        'EARNING HEAD FILLING
        If gDataSetEarn.Tables(0).Rows.Count > 0 Then
            Sb = 0
            For Each dtRow As DataRow In gDataSetEarn.Tables(0).Rows
                Bb += 1
                Sb += 1
                Call Grid_Coloum(grdSalary, True, True, 32, 64, ("Earn" & Strings.Right("0" & Sb, 2)), dtRow("cVarName"), 80, "#.00", 1)
                DRow = TbEarnDedu.NewRow
                DRow("ClNo") = Bb
                DRow("VarCd") = dtRow("cVarCode")
                TbEarnDedu.Rows.Add(DRow)
            Next
        End If
        'DEDUCTION HEAD FILLING
        If gDataSetDedu.Tables(0).Rows.Count > 0 Then
            Sb = 0
            For Each dtRow As DataRow In gDataSetDedu.Tables(0).Rows
                Bb += 1
                Sb += 1
                Call Grid_Coloum(grdSalary, True, True, 32, 64, ("Dedu" & Strings.Right("0" & Sb, 2)), dtRow("cVarName"), 80, "#.00", 1)
                DRow = TbEarnDedu.NewRow
                DRow("ClNo") = Bb
                DRow("VarCd") = dtRow("cVarCode")
                TbEarnDedu.Rows.Add(DRow)
            Next
        End If
        grdSalary.Refresh()

        'EARNING DETAILS
        TbEarn = New DataTable()
        TbEarn.Columns.Add(New DataColumn("Sno1", GetType(Single)))
        TbEarn.Columns.Add(New DataColumn("EarnHead", GetType(String)))
        TbEarn.Columns.Add(New DataColumn("EarnCode", GetType(String)))
        TbEarn.Columns.Add(New DataColumn("EarnPer", GetType(Single)))
        TbEarn.Columns.Add(New DataColumn("EarnAmt", GetType(Single)))
        TbEarn.Columns.Add(New DataColumn("EarnType", GetType(String)))
        TbEarn.Columns.Add(New DataColumn("ET", GetType(String)))
        TbEarn.Columns.Add(New DataColumn("SalOth", GetType(String)))
        grdEarn.DataSource = TbEarn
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
            DRow = TbEarn.NewRow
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
            TbEarn.Rows.Add(DRow)
        Next
        grdEarn.AutoResizeRows()
        grdEarn.Refresh()

        'DEDUCTION DETALS
        TbDedu = New DataTable()
        TbDedu.Columns.Add(New DataColumn("Sno2", GetType(Single)))
        TbDedu.Columns.Add(New DataColumn("DeduHead", GetType(String)))
        TbDedu.Columns.Add(New DataColumn("DeduCode", GetType(String)))
        TbDedu.Columns.Add(New DataColumn("DeduAmt", GetType(Single)))
        TbDedu.Columns.Add(New DataColumn("DeduType", GetType(String)))
        TbDedu.Columns.Add(New DataColumn("DT", GetType(String)))
        grdDedu.DataSource = TbDedu
        grdDedu.Refresh()

        Call Grid_Coloum(grdDedu, True, False, 16, 16, "Sno2", "Sno", 0, "", 1)
        Call Grid_Coloum(grdDedu, True, True, 16, 16, "DeduHead", "DEDUCTION HEAD", 180, "", 1)
        Call Grid_Coloum(grdDedu, True, False, 16, 16, "DeduCode", "cVarCode", 0, "", 1)
        Call Grid_Coloum(grdDedu, False, True, 16, 16, "DeduAmt", "Amount", 70, "#.00", 1)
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
            DRow = TbDedu.NewRow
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
            TbDedu.Rows.Add(DRow)
        Next

        'EMPLOYEE HISTORY 
        TbHis = New DataTable()
        TbHis.Columns.Add(New DataColumn("HDocNo", GetType(Single)))
        TbHis.Columns.Add(New DataColumn("HEffFr", GetType(String)))
        TbHis.Columns.Add(New DataColumn("HPrRate", GetType(Single)))
        TbHis.Columns.Add(New DataColumn("HIncr", GetType(Single)))
        TbHis.Columns.Add(New DataColumn("HCrRate", GetType(Single)))
        TbHis.Columns.Add(New DataColumn("HOther", GetType(Single)))
        TbHis.Columns.Add(New DataColumn("HPrDesg", GetType(String)))
        TbHis.Columns.Add(New DataColumn("HCrDesg", GetType(String)))
        TbHis.Columns.Add(New DataColumn("HPrDept", GetType(String)))
        TbHis.Columns.Add(New DataColumn("HCrDept", GetType(String)))
        TbHis.Columns.Add(New DataColumn("HPrCatg", GetType(String)))
        TbHis.Columns.Add(New DataColumn("HCrCatg", GetType(String)))
        grdHis.DataSource = TbHis
        grdHis.Refresh()

        Call Grid_Coloum(grdHis, True, True, 32, 32, "HDocNo", "Sno", 40, "", 1)
        Call Grid_Coloum(grdHis, True, True, 32, 32, "HEffFr", "Effect From", 80, "", 1)
        Call Grid_Coloum(grdHis, True, True, 32, 64, "HPrRate", "Previous Rate", 80, "#.00", 1)
        Call Grid_Coloum(grdHis, True, True, 32, 64, "HIncr", "Increment", 80, "#.00", 1)
        Call Grid_Coloum(grdHis, True, True, 32, 64, "HCrRate", "Current Rate", 80, "#.00", 1)
        Call Grid_Coloum(grdHis, True, True, 32, 64, "HOther", "Others", 60, "#.00", 1)
        Call Grid_Coloum(grdHis, True, True, 16, 16, "HPrDesg", "Previous Designation", 150, "", 1)
        Call Grid_Coloum(grdHis, True, True, 16, 16, "HCrDesg", "Current Designation", 150, "", 1)
        Call Grid_Coloum(grdHis, True, True, 16, 16, "HPrDept", "Previous Department", 150, "", 1)
        Call Grid_Coloum(grdHis, True, True, 16, 16, "HCrDept", "Current Department", 150, "", 1)
        Call Grid_Coloum(grdHis, True, True, 16, 16, "HPrCatg", "Previous Category", 150, "", 1)
        Call Grid_Coloum(grdHis, True, True, 16, 16, "HCrCatg", "Current Category", 150, "", 1)
        grdHis.Refresh()


        'BRANCH TABLE
        ContFindBran.Items.Clear()
        ContFindBran.Items.Add("ALL")
        ContFindBran.Items(0).Tag = "ALL"
        gsSql = "select * from BbPAGen..PrBranMas  order by cBranName "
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
        gsSql = "select * from BbPAGen..PrDeptMas  order by cDeptName "
        Sb = 1
        Dim gDataSetDept As New DataSet
        Call DataSet_Filling(gDataSetDept, gsSql)
        For Each dtRow As DataRow In gDataSetDept.Tables(0).Rows
            ContFindDept.Items.Add(dtRow("cDeptName"))
            ContFindDept.Items(Sb).Tag = dtRow("cDeptCode")
            Sb += 1
        Next

        
        'INSENTIVE TABLE DUMMY DATA FILL
        gsSql = "insert into BbPAGen..PrInsentive select cEmpCode, 0, 0 from BbPAGen..PrEmpMas where cEmpCode not in (select cEmpCode from BbPAGen..PrInsentive) "
        LineInsertAdapeter(gsSql)
    End Sub

    Private Sub frmSetupBank_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Me.MdiParent = MDI
        MDI.ToolStripLabel1.Text = "SALARY DETIALS"
        MDI.ToolStripLabel3.Text = ""
        MDI.MenuStrip.Visible = False
        Call Frm_Clear(Me)
        Call GridStruct()
        Call pprReset()
        Call GridFill()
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
    End Sub

    Public Sub Retrieve_Detail(ByVal CatgCatg As String)
        'tmpMode = Mode
        'Mode = ""        
    End Sub

    Private Sub GridFill()
        gsSql = "select a.cEmpCode, a.cEmpName, a.cTickNo, a.lJoinDate, a.cCatg, b.cDeptName, c.cCatgName, c.cMonDly, a.cPfFlag, " _
                & "a.bEsiElig, a.nEePfPer, a.nEeEsiPer, d.cBranName from BbPAGen..PrEmpMas a, BbPAGen..PrDeptMas b, BbPAGen..PrCategory c, BbPAGen..PrBranMas d " _
                & "where a.bWorking = 1 and b.cDeptCode = a.cDeptCode and c.cCatg = a.cCatg AND d.cBranCode = a.cBranCode order by a.cEmpName "
        Dim gDataSetDept As New DataSet
        Call DataSet_Filling(gDataSetDept, gsSql)
        For Each dtRow As DataRow In gDataSetDept.Tables(0).Rows
            DRow = TbSalary.NewRow
            DRow("SlEnroll") = Val(dtRow("cTickNo"))
            DRow("SlEName") = dtRow("cEmpName")
            DRow("SlBran") = dtRow("cBranName")
            DRow("SlDeptName") = dtRow("cDeptName")
            DRow("SlCatg") = dtRow("cCatgName")
            DRow("SlSalType") = IIf(dtRow("cMonDly") = "M", "MONTHLY", "DAILY")
            DRow("SlRate") = 0
            EffFrom = dtRow("lJoinDate")
            EffFrom = EffFrom.AddDays(-(EffFrom.Day - 1))
            DRow("SlEffFrom") = Format(EffFrom, "dd/MM/yyyy")
            DRow("SlEmpCd") = dtRow("cEmpCode")
            DRow("SlCatgCd") = dtRow("cCatg")
            For SbCnt = 10 To grdSalary.Columns.Count - 1
                DRow(SbCnt) = 0
            Next
            gsSql = "select * from BbPAGen..PrEarnDedu where cEmpCode = '" & dtRow("cEmpCode") & "' "
            TotRate = 0
            Dim gDataSetErDd As New DataSet
            Call DataSet_Filling(gDataSetErDd, gsSql)
            For Each dSRow As DataRow In gDataSetErDd.Tables(0).Rows
                For Each EdRow As DataRow In TbEarnDedu.Rows
                    If EdRow("VarCd").ToString.ToUpper.Trim = dSRow("cVarCode").ToString.ToUpper.Trim Then
                        Sb = Int(EdRow("ClNo"))
                        DRow(Sb) = dSRow("nEdAmt")
                        TotRate += dSRow("nEdAmt")
                        Exit For
                    End If
                Next
            Next

            'PF ELIGIBLE
            If dtRow("cPfFlag").ToString.Trim = "C" Then
                For Each EdRow As DataRow In TbEarnDedu.Rows
                    If EdRow("VarCd").ToString.ToUpper.Trim = "D001" Then
                        Sb = Int(EdRow("ClNo"))
                        DRow(Sb) = dtRow("nEePfPer")
                        Exit For
                    End If
                Next
            End If
            'ESI ELIGIBLE
            If dtRow("bEsiElig") Then
                For Each EdRow As DataRow In TbEarnDedu.Rows
                    If EdRow("VarCd").ToString.ToUpper.Trim = "D003" Then
                        Sb = Int(EdRow("ClNo"))
                        DRow(Sb) = dtRow("nEeEsiPer")
                        Exit For
                    End If
                Next
            End If
            DRow("SlRate") = TotRate
            TbSalary.Rows.Add(DRow)
        Next
        grdSalary.Refresh()

    End Sub

    Private Sub grdSal_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles grdSalary.CellClick
        grdSalary.ContextMenuStrip = Nothing
        If (e.ColumnIndex = 1 Or e.ColumnIndex = 2) And e.RowIndex > -1 Then
            grdSalary.ContextMenuStrip = ContEdit
        End If
    End Sub

    Private Sub CancelToolStripMenuItem_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles CancelToolStripMenuItem.Click
        PanelEdit.Visible = False
        PanelFilter.Visible = True
        grdSalary.ContextMenuStrip = Nothing
    End Sub

    Private Sub EditToolStripMenuItem_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles EditToolStripMenuItem.Click
        If grdSalary.CurrentRow.Cells("SlCatgCd").Value = "A0" Then
            MessageBox.Show("Please Change " & grdSalary.CurrentRow.Cells("SlEName").Value & "'s Pay Category at Employee Master...")
            Exit Sub
        End If
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, True, True, False, False, False, False, False)
        PanelEdit.Visible = True
        PanelFilter.Visible = False
        PanelPf.Enabled = False
        PanelEsi.Enabled = False
        grdSalary.ContextMenuStrip = Nothing
        EmpCd = grdSalary.CurrentRow.Cells("SlEmpCd").Value
        CatgCd = grdSalary.CurrentRow.Cells("SlCatgCd").Value
        txtEnroll.ReadOnly = True
        txtEnroll.Text = grdSalary.CurrentRow.Cells("SlEnroll").Value
        txtName.ReadOnly = True
        txtName.Text = grdSalary.CurrentRow.Cells("SlEName").Value
        grdSalary.Enabled = False
        SplitContainer1.SplitterDistance = 386
        SplitContainer1.Panel1MinSize = 380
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
        txtOtFact.ReadOnly = True
        dtpEsi.Value = dtpEsi.Value.AddDays(-(dtpEsi.Value.Day - 1))
        'EARNING SHARE
        gsSql = "select * from BbPAGen..PrEarnShare where cCatg = '" & CatgCd & "' "
        Dim gDataSetEarnSh As New DataSet
        Call DataSet_Filling(gDataSetEarnSh, gsSql)
        For Each dtRow As DataRow In gDataSetEarnSh.Tables(0).Rows
            For Each EdRow As DataRow In TbEarn.Rows
                If EdRow("EarnCode").ToString.Trim = dtRow("cVarCode").ToString.Trim Then
                    EdRow("EarnPer") = dtRow("nPercent")
                    Exit For
                End If
            Next
        Next
        'OTHERS
        gsSql = "select a.*, c.cDeptName, b.cCatgName, b.cMonDly, d.cBranPfNo from BbPAGen..PrEmpMas a, " _
                & "BbPAGen..PrCategory b, BbPAGen..PrDeptMas c, BbPAGen..PrBranMas d where a.cEmpCode = '" _
                & EmpCd & "' and b.cCatg = a.cCatg and c.cDeptCode = a.cDeptCode and d.cBranCode = a.cBranCode "
        Dim gDataSetFindAll As New DataSet
        Call DataSet_Filling(gDataSetFindAll, gsSql)
        For Each dtRow As DataRow In gDataSetFindAll.Tables(0).Rows
            txtComPF.Text = dtRow("cBranPfNo")
            PreDesgName = dtRow("cDesgName")
            CurDesgName = dtRow("cDesgName")
            PreDeptCode = dtRow("cDeptCode")
            lblDeptName.Text = dtRow("cDeptName")
            CurDeptCode = dtRow("cDeptCode")
            lblCatgName.Text = dtRow("cCatgName")
            lblDesgName.Text = dtRow("cDesgName")
            PreCatgCode = dtRow("cCatg")
            CurCatgCode = dtRow("cCatg")
            txtOtFact.Text = dtRow("nOtFact")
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
        gsSql = "select isnull(max(cYear+cMonth),'') from BbPayroll..PrPayHead where cEmpCode = '" & EmpCd & "' "
        Dim gDataSetEffFr As New DataSet
        Call DataSet_Filling(gDataSetEffFr, gsSql)
        If gDataSetEffFr.Tables(0).Rows.Count > 0 Then
            If gDataSetEffFr.Tables(0).Rows(0).Item(0).ToString.Trim = "" Then
                gsSql = "select isnull(lJoinDate,'') as lJoinDate  from BbPAGen..PrEmpMas where cEmpCode = '" & EmpCd & "' "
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
        gsSql = "select isnull(max(nIncDoc),0) from BbPayroll..PrPayHead where cEmpCode = '" & EmpCd & "' "
        Dim gDataSeMaxIncr As New DataSet
        Call DataSet_Filling(gDataSeMaxIncr, gsSql)
        If gDataSeMaxIncr.Tables(0).Rows.Count > 0 Then
            IncPayMax = gDataSeMaxIncr.Tables(0).Rows(0).Item(0)
        End If
        'INCREMENT TABLE MAXIMUM INCREMENT DETAILS
        gsSql = "select isnull(max(nIncDoc),0) from BbPAGen..PrIncrement where cEmpCode = '" & EmpCd & "' "
        Dim gDataSeIncrMax As New DataSet
        Call DataSet_Filling(gDataSeIncrMax, gsSql)
        If gDataSeIncrMax.Tables(0).Rows.Count > 0 Then
            IncIncMax = gDataSeIncrMax.Tables(0).Rows(0).Item(0)
        End If
        If IncIncMax > IncPayMax Then
            Mode = "MOD"
            gsSql = "select * from BbPAGen..PrIncrement where cEmpCode = '" & EmpCd & "' and nIncDoc = " & IncIncMax
            Dim gDataSePrIncr As New DataSet
            Call DataSet_Filling(gDataSePrIncr, gsSql)
            If gDataSePrIncr.Tables(0).Rows.Count > 0 Then
                txtPrevRate.Text = gDataSePrIncr.Tables(0).Rows(0).Item("nPrevRate")
                txtIncrement.Text = gDataSePrIncr.Tables(0).Rows(0).Item("nIncrement")
                txtGross.Text = gDataSePrIncr.Tables(0).Rows(0).Item("nCurrRate")
                Call ToolStripMenuItem1_Click(SenderObject, E_Event)
                'DESIGNATION
                PreDesgName = gDataSePrIncr.Tables(0).Rows(0).Item("cPrevDesgName")
                CurDesgName = gDataSePrIncr.Tables(0).Rows(0).Item("cCurrDesgName")
                'DEPARTMENT
                PreDeptCode = gDataSePrIncr.Tables(0).Rows(0).Item("cPrevDeptCode")
                CurDeptCode = gDataSePrIncr.Tables(0).Rows(0).Item("cCurrDeptCode")
                'CATEGORY
                PreCatgCode = gDataSePrIncr.Tables(0).Rows(0).Item("cPrevCatg")
                CurCatgCode = gDataSePrIncr.Tables(0).Rows(0).Item("cCurrCatg")
            End If
        Else
            Mode = "ADD"
            gsSql = "select * from BbPAGen..PrIncrement where cEmpCode = '" & EmpCd & "' and nIncDoc = " & IncIncMax
            Dim gDataSetIncDoc As New DataSet
            Call DataSet_Filling(gDataSetIncDoc, gsSql)
            If gDataSetIncDoc.Tables(0).Rows.Count > 0 Then
                txtPrevRate.Text = gDataSetIncDoc.Tables(0).Rows(0).Item("nCurrRate")
                txtIncrement.Text = 0
                txtGross.Text = Val(txtPrevRate.Text) + Val(txtIncrement.Text)
                Call ToolStripMenuItem1_Click(SenderObject, E_Event)
            End If
        End If
        gsSql = "select * from BbPAGen..PrEarnDedu where cEmpCode = '" & EmpCd & "'"
        Dim gDataSetEArnDedu As New DataSet
        Call DataSet_Filling(gDataSetEArnDedu, gsSql)
        'EARNING DETIALS
        For Each dtRow As DataRow In gDataSetEArnDedu.Tables(0).Rows
            For Each EdRow As DataRow In TbEarn.Rows
                If EdRow("EarnCode") = dtRow("cVarCode") Then
                    EdRow("EarnAmt") = dtRow("nEDAmt")
                    Exit For
                End If
            Next
        Next
        'DEDUCTION DETIALS
        For Each dtRow As DataRow In gDataSetEArnDedu.Tables(0).Rows
            For Each EdRow As DataRow In TbDedu.Rows
                If EdRow("DeduCode") = dtRow("cVarCode") Then
                    EdRow("DeduAmt") = dtRow("nEDAmt")
                    Exit For
                End If
            Next
        Next
        'EARN PER TABLE
        gsSql = "select * from BbPAGen..PrEarnPer where cEmpCode = '" & EmpCd & "'"
        Dim gDataSetEarnPer As New DataSet
        Call DataSet_Filling(gDataSetEarnPer, gsSql)
        For Each dtRow As DataRow In gDataSetEarnPer.Tables(0).Rows
            For Each EdRow As DataRow In TbEarn.Rows
                If EdRow("EarnCode") = dtRow("cVarCode") Then
                    EdRow("EarnAmt") = dtRow("nDeduPer")
                    Exit For
                End If
            Next
        Next
        'DEDUCTION PER TABLE
        gsSql = "select * from BbPAGen..PrDeduPer where cEmpCode = '" & EmpCd & "'"
        Dim gDataSetDeduPer As New DataSet
        Call DataSet_Filling(gDataSetDeduPer, gsSql)
        For Each dtRow As DataRow In gDataSetDeduPer.Tables(0).Rows
            For Each EdRow As DataRow In TbDedu.Rows
                If EdRow("DeduCode") = dtRow("cVarCode") Then
                    EdRow("DeduAmt") = dtRow("nDeduPer")
                    Exit For
                End If
            Next
        Next

        'EMPLOYEE HISTORY
        TbHis.Clear()
        grdHis.Refresh()
        gsSql = "select a.*, b.cDeptName as PrevDept, c.cDeptName as CurrDept, d.cCatgName as PrevCatg, " _
                & "e.cCatgName as CurrCatg from BbPAGen..PrIncrement a, BbPAGen..PrDeptMas b, " _
                & "BbPAGen..PrDeptMas c, BbPAGen..PrCategory d, BbPAGen..PrCategory e " _
                & "where a.cEmpCode = '" & EmpCd & "' and b.cDeptCode = a.cPrevDeptCode and " _
                & "c.cDeptCode = a.cCurrDeptCode and d.cCatg = a.cPrevCatg and  e.cCatg = a.cCurrCatg " _
                & "order by a.nIncDoc "
        Dim gDataSetHist As New DataSet
        Call DataSet_Filling(gDataSetHist, gsSql)
        For Each dtRow As DataRow In gDataSetHist.Tables(0).Rows
            DRow = TbHis.NewRow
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
            TbHis.Rows.Add(DRow)
        Next
        gsSql = "select * from BbPAGen..PrInsentive  where cEmpCode='" & EmpCd & "'"
        Dim gDsInsRet As New DataSet
        DataSet_Filling(gDsInsRet, gsSql)
        If gDsInsRet.Tables(0).Rows.Count > 0 Then
            txtAttnInsentive.Text = Format(Val(gDsInsRet.Tables(0).Rows(0).Item("nAttInsen")), "#.00")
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

    Private Sub grdEarn_CellBeginEdit(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellCancelEventArgs) Handles grdEarn.CellBeginEdit
        MDI.TsbSave.Enabled = False
    End Sub

    Private Sub grdEarn_CellEndEdit(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles grdEarn.CellEndEdit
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
        MDI.TsbSave.Enabled = True
    End Sub

    Private Sub ToolStripMenuItem1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripMenuItem1.Click
        'ShareAmt = Val(txtGross.Text) / 100
        'For Each EdRow As DataRow In TbEarn.Rows
        '    If Strings.Left(EdRow("SalOth"), 1) = "S" And EdRow("ET") <> "C" Then
        '        EdRow("EarnAmt") = EdRow("EarnPer") * ShareAmt
        '    End If
        'Next
        'grdEarn.Refresh()
    End Sub

    Private Sub txtIncrement_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtIncrement.GotFocus
        If Val(txtIncrement.Text) = 0 Then
            txtIncrement.Text = ""
        End If
        MDI.TsbSave.Enabled = False
    End Sub

    Private Sub txtIncrement_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtIncrement.KeyPress
        e.KeyChar = Numeric_Only(e.KeyChar)
    End Sub

    Private Sub txtIncrement_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtIncrement.Leave
        Call ToolStripMenuItem1_Click(SenderObject, E_Event)
    End Sub

    Private Sub txtIncrement_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtIncrement.TextChanged
        txtGross.Text = Format(Val(txtPrevRate.Text) + Val(txtIncrement.Text), "#.00")

    End Sub

    Private Sub txtAttnInsentive_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtAttnInsentive.GotFocus, txtOther.GotFocus
        MDI.TsbSave.Enabled = False
    End Sub

    Private Sub txtName_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtName.KeyDown, txtPrevRate.KeyDown, txtOther.KeyDown, txtEnroll.KeyDown, dtpEffect.KeyDown, txtIncrement.KeyDown, txtGross.KeyDown, txtAttnInsentive.KeyDown
        If e.KeyCode = Keys.Enter Then SendKeys.Send("{TAB}")
    End Sub

    Private Sub txtComPF_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtComPF.KeyDown, txtRPfPer.KeyDown, txtRPfCeil.KeyDown, txtRFpfPer.KeyDown, txtREsiPer.KeyDown, txtPF.KeyDown, txtLocation.KeyDown, txtEsi.KeyDown, txtEPfPer.KeyDown, txtEPfCeil.KeyDown, txtEEsiPer.KeyDown, dtpPf.KeyDown, dtpEsi.KeyDown
        If e.KeyCode = Keys.Enter Then SendKeys.Send("{TAB}")
    End Sub

    Private Sub PlanRow_Filter()
        Try
            QryFilter = ""
            If txtFindEmpl.Text.Trim <> "" Then
                QryFilter = "SlEName like '%" & txtFindEmpl.Text.Trim & "%'"
            End If
            'BRANCH FILTER
            If txtFindBranch.Text.Trim <> "ALL" Then
                If QryFilter.Trim = "" Then
                    QryFilter = "SlBran = '" & txtFindBranch.Text.Trim & "'"
                Else
                    QryFilter = QryFilter & " AND SlBran = '" & txtFindBranch.Text.Trim & "'"
                End If
            End If
            'DEPARTMENT FILTER
            If txtFindDept.Text.Trim <> "ALL" Then
                If QryFilter.Trim = "" Then
                    QryFilter = "SlDeptName = '" & txtFindDept.Text.Trim & "'"
                Else
                    QryFilter = QryFilter & " AND SlDeptName = '" & txtFindDept.Text.Trim & "'"
                End If
            End If
            If QryFilter.Trim = "" Then
                TbSalary.DefaultView.RowFilter = Nothing
            Else
                TbSalary.DefaultView.RowFilter = QryFilter
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub ContFindBran_ItemClicked(ByVal sender As Object, ByVal e As System.Windows.Forms.ToolStripItemClickedEventArgs) Handles ContFindBran.ItemClicked
        If PanelFilter.Visible Then
            txtFindBranch.Text = e.ClickedItem.Text.Trim
            Call PlanRow_Filter()
        End If
    End Sub

    Private Sub ContFindDept_ItemClicked(ByVal sender As Object, ByVal e As System.Windows.Forms.ToolStripItemClickedEventArgs) Handles ContFindDept.ItemClicked
        If PanelFilter.Visible Then
            txtFindDept.Text = e.ClickedItem.Text.Trim
            Call PlanRow_Filter()
        End If
    End Sub

    Private Sub txtEmpl_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtFindEmpl.TextChanged
        If PanelFilter.Visible Then
            Call PlanRow_Filter()
        End If
    End Sub

    Private Sub Catg_Change_Upd(ByVal CatgCode As String)
        For Each ChkRw As DataRow In TbEarn.Rows
            ChkRw("EarnPer") = 0
            ChkRw("EarnAmt") = 0
        Next
        gsSql = "select * from BbPAGen..PrCategory a, BbPAGen..PrEarnShare b where a.cCatg = '" & CatgCode _
                & "' AND b.cCatg = a.ccatg order by b.cVarCode "
        Dim gDsCatgUpd As New DataSet
        DataSet_Filling(gDsCatgUpd, gsSql)
        For Each DtRw As DataRow In gDsCatgUpd.Tables(0).Rows
            If DtRw("cMonDly") = "M" Then
                lblGross.Text = "MONTHLY"
            Else
                lblGross.Text = "DAILY"
            End If
            For Each ChkRw As DataRow In TbEarn.Rows
                If ChkRw("EarnCode") = DtRw("cVarCode") Then
                    ChkRw("EarnPer") = DtRw("nPercent")
                    ChkRw("EarnAmt") = 0
                    Exit For
                End If
            Next
        Next
        Call ToolStripMenuItem1_Click(SenderObject, E_Event)
    End Sub

    Private Sub txtAttnInsentive_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtAttnInsentive.KeyPress
        e.KeyChar = Numeric_Only(e.KeyChar)
    End Sub

    Private Sub txtAttnInsentive_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtAttnInsentive.LostFocus
        txtAttnInsentive.Text = Format(Val(txtAttnInsentive.Text), "#.00")
        MDI.TsbSave.Enabled = True
    End Sub

    Private Sub txtIncrement_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtIncrement.LostFocus, txtOther.LostFocus
        MDI.TsbSave.Enabled = True
    End Sub

    Private Sub ContOtFact_ItemClicked(ByVal sender As Object, ByVal e As System.Windows.Forms.ToolStripItemClickedEventArgs) Handles ContOtFact.ItemClicked
        If Mode = "ADD" Or Mode = "MOD" Then
            txtOtFact.Text = e.ClickedItem.Text.Trim
        End If
    End Sub

End Class