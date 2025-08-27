Class frmTrnPayCalcMon
    Dim SenderObject As Object
    Dim E_Event As System.EventArgs
    Dim TbSalaryDetl As DataTable
    Dim TbEarnDedu As DataTable
    Dim TbEmplDetl As DataTable
    Dim TbYearMonDetl As DataTable
    Dim DRow As DataRow
    Dim Row1 As DataRow
    Dim VRow As DataRow
    Dim EnDuRow As DataRow
    Dim SeekRow() As DataRow
    Dim Sb, Bb, Kb As Integer
    Dim Xb, Yb, Zb As Integer
    Dim GrRw, GrCl As Integer
    Dim TotRate As Double
    Dim HeaderToolTip As String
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
        txtEmpName.Text = ""
        txtBranch.Text = "ALL"
        txtDept.Text = "ALL"
        txtCatg.Text = "ALL"
        txtBranch.ReadOnly = True
        txtDept.ReadOnly = True
        txtCatg.ReadOnly = True
        lblEmpName.Visible = False
        txtEmpName.Visible = False
        txtBranch.Visible = False
        txtDept.Visible = False
        txtCatg.Visible = False
        lblBran.Visible = False
        lblDept.Visible = False
        lblCatg.Visible = False
        MDI.ToolStripLabel3.Text = "NEW"
        TbEmplDetl.DefaultView.RowFilter = Nothing
        TbSalaryDetl.DefaultView.RowFilter = Nothing
        PanelEmployee.Visible = False
        grdMonthYear.Visible = True
        TbYearMonDetl.Clear()
        gsSql = "select distinct a.cyear, a.cmonth, UPPER(DATENAME(m,('2010/'+ a.cmonth+'/01'))) as cMonthName from  BbPayroll..PrAttnHead a " _
                & "Inner Join BbPAGen..PrEmpMas b On b.cEmpCode = a.cEmpCode AND b.ccatg <> 'A0' Inner Join BbPAGen..PrEarnDedu c On " _
                & "c.cEmpCode = a.cEmpCode where a.cPayGen = 'N' order by a.cyear desc, a.cmonth desc "
        Dim gDsYear As New DataSet
        DataSet_Filling(gDsYear, gsSql)
        For Each DtRw As DataRow In gDsYear.Tables(0).Rows
            DRow = TbYearMonDetl.NewRow
            DRow("YmYear") = DtRw("cyear")
            DRow("YmMonth") = DtRw("cMonthName")
            DRow("YmMonNo") = DtRw("cmonth")
            TbYearMonDetl.Rows.Add(DRow)
        Next
        txtYear.ReadOnly = False
        txtMonth.ReadOnly = False
        txtYear.Focus()
    End Sub

    Public Sub pprModify()
        Call Frm_Clear(Me)
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, False, True, False, False, False, False, False)
        txtEmpName.Text = ""
        txtBranch.Text = "ALL"
        txtDept.Text = "ALL"
        txtCatg.Text = "ALL"
        txtBranch.ReadOnly = True
        txtDept.ReadOnly = True
        txtCatg.ReadOnly = True
        lblEmpName.Visible = False
        txtEmpName.Visible = False
        txtBranch.Visible = False
        txtDept.Visible = False
        txtCatg.Visible = False
        lblBran.Visible = False
        lblDept.Visible = False
        lblCatg.Visible = False
        MDI.ToolStripLabel3.Text = "MODIFICATION"
        TbEmplDetl.DefaultView.RowFilter = Nothing
        TbSalaryDetl.DefaultView.RowFilter = Nothing
        PanelEmployee.Visible = False
        grdMonthYear.Visible = True
        TbYearMonDetl.Clear()
        gsSql = "select distinct cyear, cmonth, UPPER(DATENAME(m,('2010/'+ cmonth+'/01'))) as cMonthName from  BbPayroll..PrPayHead " _
                & "order by cyear desc, cmonth desc"
        Dim gDsYear As New DataSet
        DataSet_Filling(gDsYear, gsSql)
        For Each DtRw As DataRow In gDsYear.Tables(0).Rows
            DRow = TbYearMonDetl.NewRow
            DRow("YmYear") = DtRw("cyear")
            DRow("YmMonth") = DtRw("cMonthName")
            DRow("YmMonNo") = DtRw("cmonth")
            TbYearMonDetl.Rows.Add(DRow)
        Next
        txtYear.ReadOnly = False
        txtMonth.ReadOnly = False
        txtYear.Focus()
    End Sub

    Public Sub pprDelete()
        Call Frm_Clear(Me)
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, False, True, False, False, False, False, False)
        txtEmpName.Text = ""
        txtBranch.Text = "ALL"
        txtDept.Text = "ALL"
        txtCatg.Text = "ALL"
        txtBranch.ReadOnly = True
        txtDept.ReadOnly = True
        txtCatg.ReadOnly = True
        lblEmpName.Visible = False
        txtEmpName.Visible = False
        txtBranch.Visible = False
        txtDept.Visible = False
        txtCatg.Visible = False
        lblBran.Visible = False
        lblDept.Visible = False
        lblCatg.Visible = False
        MDI.ToolStripLabel3.Text = "DELETION"
        TbEmplDetl.DefaultView.RowFilter = Nothing
        TbSalaryDetl.DefaultView.RowFilter = Nothing
        PanelEmployee.Visible = False
        grdMonthYear.Visible = True
        TbYearMonDetl.Clear()
        gsSql = "select distinct cyear, cmonth, UPPER(DATENAME(m,('2010/'+ cmonth+'/01'))) as cMonthName from  BbPayroll..PrPayHead " _
                & "order by cyear desc, cmonth desc"
        Dim gDsYear As New DataSet
        DataSet_Filling(gDsYear, gsSql)
        For Each DtRw As DataRow In gDsYear.Tables(0).Rows
            DRow = TbYearMonDetl.NewRow
            DRow("YmYear") = DtRw("cyear")
            DRow("YmMonth") = DtRw("cMonthName")
            DRow("YmMonNo") = DtRw("cmonth")
            TbYearMonDetl.Rows.Add(DRow)
        Next
        txtYear.ReadOnly = False
        txtMonth.ReadOnly = False
        txtYear.Focus()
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
            gsSql = "insert into PrPayHead(cDivCode, cYear, cMonth, cEmpCode, nLeaveSal, nSalCal, nPfCalc, nEsiCalc, nGrsPay, nTotDedu, " _
                    & "nRof, nNetPay, nSurLeave, nOtBase, nOtSal, nIncDoc, nInsDay, nInsPer, nInsEarn, nOtherPay, nOverRof, nOverSal) values('" & DivCode & "','" _
                    & Trim(CurYear) & "','" & Trim(CurMon) & "','" & DRow("SlEmpCd") & "',0," & Val(DRow("SlSalDay")) & "," _
                    & Val(DRow("SlPfDay")) & "," & Val(DRow("SlEsiDay")) & "," & Val(DRow("GrossAmt")) & "," & Val(DRow("DeduAmt")) & "," _
                    & Val(DRow("RoundOff")) & "," & Val(DRow("NetAmt")) & ",0," & Val(DRow("SlPerDayWg")) & "," & Val(DRow("SlOtEarn")) _
                    & "," & DRow("IncrementDoc") & "," & DRow("SlInsenDay") & "," & DRow("SlInsenPer") & "," & DRow("SlInsenEarn") & ", 0, 0, 0) "
            LineInsertAdapeter(gsSql)
            gsSql = "update PrAttnHead set cPayGen = 'Y' where cDivCode = '" & DivCode & "' and cYear = '" & Trim(CurYear) & "' and cMonth = '" _
                    & Trim(CurMon) & "' and cEmpCode = '" & DRow("SlEmpCd") & "' "
            LineUpdateAdapeter(gsSql)
            gsSql = "update BbAtten..PrDlyAttn set cMonPay = 'Y' where cEmpCode = '" & DRow("SlEmpCd") & "' and year(lAttDAte) = " & CurYear _
                    & " AND month(lAttDAte) = " & CurMon & " AND cMonPay = '' AND cWeekPay = '' AND cFortPay = ''"
            LineUpdateAdapeter(gsSql)
            gsSql = "update BbAtten..PrLeavTrnLn set bTake = 1 where year(lLeavDate) = " & CurYear & " and month(lLeavDate) = " & Val(CurMon) _
                    & " and cEmpCode = '" & DRow("SlEmpCd") & "' "
            LineUpdateAdapeter(gsSql)
            EarnSno = 0
            DeduSno = 0
            For Each EnDuRow As DataRow In TbEarnDedu.Rows
                VarBase = EnDuRow("SalTabCol1")
                VarCalc = EnDuRow("SalTabCol2")
                If Strings.Left(EnDuRow("VarCd"), 1) = "E" Then
                    EarnSno += 1
                    gsSql = "insert into PrPayEarn(cDivCode, cYear, cMonth, cEmpCode, nSno, cEarnCode, nEarnBase, nEarnPer, nEarnAmt) values('" _
                            & DivCode & "','" & Trim(CurYear) & "','" & Trim(CurMon) & "','" & DRow("SlEmpCd") & "'," & EarnSno & ",'" _
                            & EnDuRow("VarCd") & "'," & DRow(VarBase) & ", 0, " & DRow(VarCalc) & ")"
                    LineInsertAdapeter(gsSql)
                Else
                    DeduSno += 1
                    gsSql = "insert into PrPayDedu(cDivCode, cYear, cMonth, cEmpCode, nSno, cDeduCode, nDeduBase, nDeduPer, nDeduAmt, nEmprPer, " _
                            & "nEmprAmt, nFpfPer, nFpfAmt, nEmprBase) values('" & DivCode & "','" & Trim(CurYear) & "','" & Trim(CurMon) & "','" _
                            & DRow("SlEmpCd") & "'," & DeduSno & ",'" & EnDuRow("VarCd") & "',"
                    If EnDuRow("VarCd") = "D001" And DRow(VarCalc) > 0 Then
                        'EMPLOYEE BASE
                        If DRow("SlEePfCeil") > 0 Then
                            If DRow("SlEePfCeil") < DRow(VarBase) Then
                                gsSql = gsSql & DRow("SlEePfCeil")
                            Else
                                gsSql = gsSql & DRow(VarBase)
                            End If
                        Else
                            gsSql = gsSql & DRow(VarBase)
                        End If
                        gsSql = gsSql & "," & DRow("SlEePfPer") & "," & DRow(VarCalc) & "," & DRow("SlErFpfPer") & "," & DRow("SlErPfAmt") & "," _
                                & DRow("SlErFpfPer") & "," & DRow("SlErFpfAmt") & ","
                        'EMPLOYER BASE
                        If DRow("SlErPfCeil") > 0 Then
                            If DRow("SlErPfCeil") < DRow(VarBase) Then
                                gsSql = gsSql & DRow("SlErPfCeil") & ")"
                            Else
                                gsSql = gsSql & DRow(VarBase) & ")"
                            End If
                        Else
                            gsSql = gsSql & DRow(VarBase) & ")"
                        End If
                    ElseIf EnDuRow("VarCd") = "D003" And DRow(VarCalc) > 0 Then
                        gsSql = gsSql & DRow(VarBase) & "," & DRow("SlEeEsiPer") & "," & DRow(VarCalc) & "," & DRow("SlErEsiPer") _
                                & "," & DRow("SlErEsiAmt") & ", 0, 0, 0)"
                    ElseIf EnDuRow("VarCd") = "D004" And DRow(VarCalc) > 0 Then
                        'HAND LOAN ADJUST
                        Hand_Loan_Insert(DRow("SlEmpCd"), DRow(VarCalc))
                        gsSql = gsSql & DRow(VarBase) & ",0," & DRow(VarCalc) & ", 0, 0, 0, 0, 0)"
                    Else
                        gsSql = gsSql & DRow(VarBase) & ",0," & DRow(VarCalc) & ", 0, 0, 0, 0, 0)"
                    End If
                    LineInsertAdapeter(gsSql)
                    If EnDuRow("VarType") = "DB" Or EnDuRow("VarType") = "DC" Then
                        If Val(DRow(VarCalc)) > 0 Then
                            Call Advance_Recv(DRow("SlEmpCd"), EnDuRow("VarCd"), DRow(VarCalc), DRow(VarBase))
                        End If
                    End If
                End If
            Next
        Next
        Me.Cursor = System.Windows.Forms.Cursors.Arrow
    End Sub

    Private Sub Delete_PayData()
        Me.Cursor = System.Windows.Forms.Cursors.WaitCursor
        For Each DRow As DataRow In TbSalaryDetl.Rows
            'Advance Revice
            gsSql = "select * from BbPayroll..PrAdvRecv where cYear = '" & Trim(CurYear) & "' and cMonth = '" & Trim(CurMon) _
                    & "' and cEmpCode = '" & DRow("SlEmpCd") & "' "
            Dim gDsDele As New DataSet
            DataSet_Filling(gDsDele, gsSql)
            For Each DelRow As DataRow In gDsDele.Tables(0).Rows
                gsSql = "Delete from BbPayroll..PrAdvRecv where cYear = '" & DelRow("cYear").Value & "' and cMonth = '" & DelRow("cMonth").Value _
                        & "' and cEmpCode = '" & DelRow("cEmpCode").Value & "' and nABISno = " & DelRow("nABISno").Value & " and cAdvLoan = '" _
                        & DelRow("cAdvLoan").Value & "' and cVarCode = '" & DelRow("cVarCode").Value & "' "
                LineDeleteAdapeter(gsSql)
            Next
            'HAND LOAN DELETE
            Hand_Loan_Delete(DRow("SlEmpCd"))
            'PrPayDedu
            gsSql = "Delete from PrPayDedu where cYear = '" & Trim(CurYear) & "' and cMonth = '" & Trim(CurMon) & "' and cEmpCode = '" & DRow("SlEmpCd") & "' "
            LineDeleteAdapeter(gsSql)
            'PrPayEarn
            gsSql = "Delete from PrPayEarn where cYear = '" & Trim(CurYear) & "' and cMonth = '" & Trim(CurMon) & "' and cEmpCode = '" & DRow("SlEmpCd") & "' "
            LineDeleteAdapeter(gsSql)
            'PrAttnHead
            gsSql = "update PrAttnHead set cPayGen = 'N' where cDivCode = '" & DivCode & "' and cYear = '" & Trim(CurYear) & "' and cMonth = '" & Trim(CurMon) _
                    & "' and cEmpCode = '" & DRow("SlEmpCd") & "' "
            LineUpdateAdapeter(gsSql)
            gsSql = "update BbAtten..PrDlyAttn set cMonPay = '' where cEmpCode = '" & DRow("SlEmpCd") & "' and year(lAttDAte) = " & CurYear _
                    & " AND month(lAttDAte) = " & CurMon & " AND cMonPay = 'Y' "
            LineUpdateAdapeter(gsSql)

            'PrLeavTrnLn
            gsSql = "update BbAtten..PrLeavTrnLn set bTake = 0 where year(lLeavDate) = " & CurYear & " and month(lLeavDate) = " & Val(CurMon) _
                    & " and cEmpCode = '" & DRow("SlEmpCd") & "' "
            LineUpdateAdapeter(gsSql)
            'PrPayHead
            gsSql = "Delete from PrPayHead where cYear = '" & Trim(CurYear) & "' and cMonth = '" & Trim(CurMon) & "' and cEmpCode = '" & DRow("SlEmpCd") & "' "
            LineDeleteAdapeter(gsSql)
        Next
        Me.Cursor = System.Windows.Forms.Cursors.Arrow
    End Sub

    Private Sub Hand_Loan_Insert(ByVal EmpHandLn As String, ByVal HandAdjAmt As Single)
        Dim PosAdjHl As Single
        Dim HandQuery As String
        PosAdjHl = HandAdjAmt
        HandQuery = "select *,(nIssAmt - nRecvAmt) as nPendHand from PrAdvHandIss where cEmpCode = '" & EmpHandLn & "' and (nIssAmt - nRecvAmt) > 0 order by lIssDate "
        Dim gDsHandAdj As New DataSet
        DataSet_Filling(gDsHandAdj, HandQuery)
        For Each HlRw As DataRow In gDsHandAdj.Tables(0).Rows
            If PosAdjHl > 0 Then
                If HlRw("nPendHand") >= PosAdjHl Then
                    HandQuery = "Update PrAdvHandIss set nRecvAmt = nRecvAmt + " & PosAdjHl & " where cEmpCode = '" & EmpHandLn _
                            & "' AND lIssDate = '" & Format(HlRw("lIssDate"), "yyyy/MM/dd") & "' "
                    LineUpdateAdapeter(HandQuery)
                    PosAdjHl = 0
                Else
                    HandQuery = "Update PrAdvHandIss set nRecvAmt = nRecvAmt + " & HlRw("nPendHand") & " where cEmpCode = '" & EmpHandLn _
                            & "' AND lIssDate = '" & Format(HlRw("lIssDate"), "yyyy/MM/dd") & "' "
                    LineUpdateAdapeter(HandQuery)
                    PosAdjHl -= HlRw("nPendHand")
                End If
            End If
        Next
    End Sub

    Private Sub Hand_Loan_Delete(ByVal EmpHandLn As String)
        Dim PosAdjHl As Single
        Dim HandQuery As String
        HandQuery = "select nDeduAmt from PrPayDedu where cYear = '" & Trim(CurYear) & "' and cMonth = '" & Trim(CurMon) & "' and cEmpCode = '" _
                    & DRow("SlEmpCd") & "' AND cDeduCode = 'D004' "
        Dim gDsDeduMain As New DataSet
        DataSet_Filling(gDsDeduMain, HandQuery)
        If gDsDeduMain.Tables(0).Rows.Count > 0 Then
            PosAdjHl = gDsDeduMain.Tables(0).Rows(0).Item("nDeduAmt")
        End If

        If PosAdjHl > 0 Then
            HandQuery = "select * from PrAdvHandIss where cEmpCode = '" & EmpHandLn & "' and nRecvAmt > 0 order by lIssDate desc "
            Dim gDsHandAdj As New DataSet
            DataSet_Filling(gDsHandAdj, HandQuery)
            For Each HlRw As DataRow In gDsHandAdj.Tables(0).Rows
                If PosAdjHl > 0 Then
                    If HlRw("nRecvAmt") >= PosAdjHl Then
                        HandQuery = "Update PrAdvHandIss set nRecvAmt = nRecvAmt - " & PosAdjHl & " where cEmpCode = '" & EmpHandLn _
                                & "' AND lIssDate = '" & Format(HlRw("lIssDate"), "yyyy/MM/dd") & "' "
                        LineUpdateAdapeter(HandQuery)
                        PosAdjHl = 0
                    Else
                        HandQuery = "Update PrAdvHandIss set nRecvAmt = nRecvAmt - " & HlRw("nRecvAmt") & " where cEmpCode = '" & EmpHandLn _
                                & "' AND lIssDate = '" & Format(HlRw("lIssDate"), "yyyy/MM/dd") & "' "
                        LineUpdateAdapeter(HandQuery)
                        PosAdjHl -= HlRw("nRecvAmt")
                    End If
                End If
            Next
        End If

    End Sub

    Public Sub pprReset()
        Call Frm_Clear(Me)
        Call Mdi_ToolBar_Ctrl(True, True, True, False, False, False, True, False, False, False, False, False)
        MDI.ToolStripLabel3.Text = ""
        PanelEmployee.Visible = False
        grdMonthYear.Top = 32
        grdMonthYear.Left = 43
        grdMonthYear.Height = Me.Height - 38
        grdMonthYear.Width = 300
        grdMonthYear.Visible = False
        TbEmplDetl.Clear()
        grdEmployee.Refresh()
        TbSalaryDetl.Clear()
        grdSalary.Refresh()
        grdSalary.ContextMenuStrip = Nothing
        TbEmplDetl.DefaultView.RowFilter = Nothing
        TbSalaryDetl.DefaultView.RowFilter = Nothing
        TbYearMonDetl.DefaultView.RowFilter = Nothing
        txtBranch.Text = "ALL"
        txtDept.Text = "ALL"
        txtCatg.Text = "ALL"
        txtBranch.ReadOnly = True
        txtDept.ReadOnly = True
        txtCatg.ReadOnly = True
        lblEmpName.Visible = False
        txtEmpName.Visible = False
        txtBranch.Visible = False
        txtDept.Visible = False
        txtCatg.Visible = False
        lblBran.Visible = False
        lblDept.Visible = False
        lblCatg.Visible = False
        Me.Cursor = System.Windows.Forms.Cursors.Arrow
    End Sub

    Public Sub pprFind()
        Call Frm_Clear(Me)
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, False, True, False, False, False, False, False)
        txtBranch.Text = "ALL"
        txtDept.Text = "ALL"
        txtCatg.Text = "ALL"
        txtBranch.ReadOnly = True
        txtDept.ReadOnly = True
        txtCatg.ReadOnly = True
        lblEmpName.Visible = False
        txtEmpName.Visible = False
        txtBranch.Visible = False
        txtDept.Visible = False
        txtCatg.Visible = False
        lblBran.Visible = False
        lblDept.Visible = False
        lblCatg.Visible = False
        txtEmpName.Text = ""
        MDI.ToolStripLabel3.Text = "FIND"
        TbEmplDetl.DefaultView.RowFilter = Nothing
        TbSalaryDetl.DefaultView.RowFilter = Nothing
        PanelEmployee.Visible = False
        grdMonthYear.Visible = True
        TbYearMonDetl.Clear()
        gsSql = "select distinct cyear, cmonth, UPPER(DATENAME(m,('2010/'+ cmonth+'/01'))) as cMonthName from  BbPayroll..PrPayHead " _
                & "order by cyear desc, cmonth desc"
        Dim gDsYear As New DataSet
        DataSet_Filling(gDsYear, gsSql)
        For Each DtRw As DataRow In gDsYear.Tables(0).Rows
            DRow = TbYearMonDetl.NewRow
            DRow("YmYear") = DtRw("cyear")
            DRow("YmMonth") = DtRw("cMonthName")
            DRow("YmMonNo") = DtRw("cmonth")
            TbYearMonDetl.Rows.Add(DRow)
        Next
        txtYear.ReadOnly = False
        txtMonth.ReadOnly = False
        txtYear.Focus()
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
        Call Grid_Coloum(grdEmployee, True, True, 16, 16, "FSalCalc", "Salary (Rate) Fix", 120, "", 1)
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
        TbSalaryDetl.Columns.Add(New DataColumn("SlSalType", GetType(String)))
        TbSalaryDetl.Columns.Add(New DataColumn("SlEePfCeil", GetType(Single)))
        TbSalaryDetl.Columns.Add(New DataColumn("SlEePfPer", GetType(Single)))
        TbSalaryDetl.Columns.Add(New DataColumn("SlErPfCeil", GetType(Single)))
        TbSalaryDetl.Columns.Add(New DataColumn("SlErPfPer", GetType(Single)))
        TbSalaryDetl.Columns.Add(New DataColumn("SlErFpfPer", GetType(Single)))
        TbSalaryDetl.Columns.Add(New DataColumn("SlEeEsiPer", GetType(Single)))
        TbSalaryDetl.Columns.Add(New DataColumn("SlErEsiPer", GetType(Single)))
        TbSalaryDetl.Columns.Add(New DataColumn("TotWork", GetType(Single)))
        TbSalaryDetl.Columns.Add(New DataColumn("SlSalDay", GetType(Single)))
        TbSalaryDetl.Columns.Add(New DataColumn("SlPfDay", GetType(Single)))
        TbSalaryDetl.Columns.Add(New DataColumn("SlEsiDay", GetType(Single)))
        TbSalaryDetl.Columns.Add(New DataColumn("SlPerDayWg", GetType(Single)))
        TbSalaryDetl.Columns.Add(New DataColumn("SlErPfAmt", GetType(Single)))
        TbSalaryDetl.Columns.Add(New DataColumn("SlErFpfAmt", GetType(Single)))
        TbSalaryDetl.Columns.Add(New DataColumn("SlErEsiAmt", GetType(Single)))
        TbSalaryDetl.Columns.Add(New DataColumn("SlInsenDay", GetType(Single)))
        TbSalaryDetl.Columns.Add(New DataColumn("SlInsenPer", GetType(Single)))
        TbSalaryDetl.Columns.Add(New DataColumn("SlInsenEarn", GetType(Single)))
        'EARNING COLUMN ADDING
        For SbCnt = 1 To 20
            TbSalaryDetl.Columns.Add(New DataColumn(("ErBase" & Strings.Right("0" & SbCnt, 2)), GetType(Single)))
            TbSalaryDetl.Columns.Add(New DataColumn(("Earn" & Strings.Right("0" & SbCnt, 2)), GetType(Single)))
        Next
        'DEDUCTION COLUMN ADDING
        For SbCnt = 1 To 20
            TbSalaryDetl.Columns.Add(New DataColumn(("DeCalc" & Strings.Right("0" & SbCnt, 2)), GetType(Single)))
            TbSalaryDetl.Columns.Add(New DataColumn(("Dedu" & Strings.Right("0" & SbCnt, 2)), GetType(Single)))
        Next
        'END CALCULATION
        TbSalaryDetl.Columns.Add(New DataColumn("SlOtDay", GetType(Single)))
        TbSalaryDetl.Columns.Add(New DataColumn("SlOtEarn", GetType(Single)))
        TbSalaryDetl.Columns.Add(New DataColumn("GrossAmt", GetType(Single)))
        TbSalaryDetl.Columns.Add(New DataColumn("DeduAmt", GetType(Single)))
        TbSalaryDetl.Columns.Add(New DataColumn("RoundOff", GetType(Single)))
        TbSalaryDetl.Columns.Add(New DataColumn("NetAmt", GetType(Single)))
        TbSalaryDetl.Columns.Add(New DataColumn("IncrementDoc", GetType(Single)))
        grdSalary.DataSource = TbSalaryDetl
        grdSalary.Refresh()

        Call Grid_Coloum(grdSalary, True, False, 32, 16, "SlEmpCd", "", 0, "", 1)
        Call Grid_Coloum(grdSalary, True, False, 32, 16, "SlCatgCd", "", 0, "", 1)
        Call Grid_Coloum(grdSalary, True, True, 32, 64, "SlEnroll", "Enroll No", 60, "", 1)
        Call Grid_Coloum(grdSalary, True, True, 32, 16, "SlEmpName", "Employee Name", 160, "", 1)
        Call Grid_Coloum(grdSalary, True, True, 32, 16, "SlBranName", "Branch", 80, "", 1)
        Call Grid_Coloum(grdSalary, True, True, 32, 16, "SlDeptName", "Department", 80, "", 1)
        Call Grid_Coloum(grdSalary, True, True, 32, 16, "SlCatgName", "Category", 100, "", 1)
        Call Grid_Coloum(grdSalary, True, True, 32, 32, "SlSalType", "Rate Fixed", 60, "", 1)
        Call Grid_Coloum(grdSalary, True, False, 32, 16, "SlEePfCeil", "", 0, "", 1)
        Call Grid_Coloum(grdSalary, True, False, 32, 16, "SlEePfPer", "", 0, "", 1)
        Call Grid_Coloum(grdSalary, True, False, 32, 16, "SlErPfCeil", "", 0, "", 1)
        Call Grid_Coloum(grdSalary, True, False, 32, 16, "SlErPfPer", "", 0, "", 1)
        Call Grid_Coloum(grdSalary, True, False, 32, 16, "SlErFpfPer", "", 0, "", 1)
        Call Grid_Coloum(grdSalary, True, False, 32, 16, "SlEeEsiPer", "", 0, "", 1)
        Call Grid_Coloum(grdSalary, True, False, 32, 16, "SlErEsiPer", "", 0, "", 1)
        Call Grid_Coloum(grdSalary, True, True, 32, 64, "TotWork", "Monthly Working Days", 50, "#0.00", 1)
        Call Grid_Coloum(grdSalary, True, True, 32, 64, "SlSalDay", "Sal Calc Days", 50, "#0.00", 1)
        Call Grid_Coloum(grdSalary, True, True, 32, 64, "SlPfDay", "PF Calc Days", 50, "#0.00", 1)
        Call Grid_Coloum(grdSalary, True, True, 32, 64, "SlEsiDay", "Esi Calc Days", 50, "#0.00", 1)
        Call Grid_Coloum(grdSalary, True, True, 32, 64, "SlPerDayWg", "Per Day Salary", 60, "#0.00", 1)
        Call Grid_Coloum(grdSalary, True, False, 32, 64, "SlErPfAmt", "", 0, "", 1)
        Call Grid_Coloum(grdSalary, True, False, 32, 64, "SlErFpfAmt", "", 0, "", 1)
        Call Grid_Coloum(grdSalary, True, False, 32, 64, "SlErEsiAmt", "", 0, "", 1)
        Call Grid_Coloum(grdSalary, True, True, 32, 64, "SlOtDay", "O.T. Days", 50, "#0.00", 1)
        Call Grid_Coloum(grdSalary, True, True, 32, 64, "SlOtEarn", "O.T. Earn", 70, "#0.00", 1)
        Call Grid_Coloum(grdSalary, True, True, 32, 64, "SlInsenDay", "Attn. Insentive Days", 70, "#0.00", 1)
        Call Grid_Coloum(grdSalary, True, True, 32, 64, "SlInsenPer", "Attn. Insentive Per Day", 70, "#0.00", 1)
        Call Grid_Coloum(grdSalary, True, True, 32, 64, "SlInsenEarn", "Attn. Insentive Earn", 70, "#0.00", 1)
        Call Grid_Coloum(grdSalary, True, True, 32, 64, "GrossAmt", "Gross Salary", 80, "#0.00", 1)
        Call Grid_Coloum(grdSalary, True, True, 32, 64, "DeduAmt", "Deduction", 80, "#0.00", 1)
        Call Grid_Coloum(grdSalary, True, True, 32, 64, "RoundOff", "Round Off", 50, "#0.00", 1)
        Call Grid_Coloum(grdSalary, True, True, 32, 64, "NetAmt", "Net Salary", 80, "#0.00", 1)
        Call Grid_Coloum(grdSalary, True, False, 32, 64, "IncrementDoc", "", 0, "", 1)
        For SbCnt = 1 To 20
            Call Grid_Coloum(grdSalary, True, False, 32, 64, ("ErBase" & Strings.Right("0" & SbCnt, 2)), "", 0, "#0.00", 1)
            Call Grid_Coloum(grdSalary, True, False, 32, 64, ("Earn" & Strings.Right("0" & SbCnt, 2)), "", 0, "#0.00", 1)
            Call Grid_Coloum(grdSalary, True, False, 32, 64, ("DeCalc" & Strings.Right("0" & SbCnt, 2)), "", 0, "#0.00", 1)
            Call Grid_Coloum(grdSalary, True, False, 32, 64, ("Dedu" & Strings.Right("0" & SbCnt, 2)), "", 0, "#0.00", 1)
        Next

        'EARNING COLUMN ADDING
        gsSql = "select * from BbPAGen..PrVarMas a where a.cVarType = 'E' and a.cEarnType <> 'D' and a.cVarCode in " _
                & "(select distinct cVarCode from BbPAGen..PrEarnDedu) union select * from BbPAGen..PrVarMas a " _
                & "where a.cVarType = 'E' and a.cEarnType IN ('B', 'D') order by cEarnType, cVarCode "
        Dim gDataSetEarn As New DataSet
        Call DataSet_Filling(gDataSetEarn, gsSql)
        EarnColMax = gDataSetEarn.Tables(0).Rows.Count
        For Each DtRw As DataRow In gDataSetEarn.Tables(0).Rows
            Call Grid_Coloum(grdSalary, True, True, 32, 64, ("ErBase" & Strings.Right(DtRw("cVarCode"), 2)), (DtRw("cVarName") & Chr(13) & " Rate"), 70, "#0.00", 1)
            grdSalary.Columns("ErBase" & Strings.Right(DtRw("cVarCode"), 2)).HeaderCell.Tag = DtRw("cVarType") & DtRw("cEarnType")
            Call Grid_Coloum(grdSalary, (IIf(DtRw("cEarnType") = "D", False, True)), True, 32, 64, ("Earn" & Strings.Right(DtRw("cVarCode"), 2)), (DtRw("cVarName") & Chr(13) & " Earn"), 70, "#0.00", 1)
            grdSalary.Columns("Earn" & Strings.Right(DtRw("cVarCode"), 2)).HeaderCell.Tag = DtRw("cVarCode")
            DRow = TbEarnDedu.NewRow
            DRow("ClNo") = Strings.Right(DtRw("cVarCode"), 2)
            DRow("VarCd") = DtRw("cVarCode")
            DRow("VarType") = DtRw("cVarType") & DtRw("cEarnType")
            DRow("SalTabCol1") = "ErBase" & Strings.Right(DtRw("cVarCode"), 2)
            DRow("SalTabCol2") = "Earn" & Strings.Right(DtRw("cVarCode"), 2)
            DRow("PfFlag") = DtRw("bPfElig")
            DRow("EsiFlag") = DtRw("bEsiElig")
            DRow("OtFlag") = DtRw("bOtCalc")
            TbEarnDedu.Rows.Add(DRow)
        Next

        'DEDUCTION COLUMN ADDING
        gsSql = "select * from BbPAGen..PrVarMas where cVarType = 'D' order by cDeduType, cVarCode "
        Dim gDataSetDedu As New DataSet
        Call DataSet_Filling(gDataSetDedu, gsSql)
        DeduColMax = gDataSetDedu.Tables(0).Rows.Count
        For Each DtRw As DataRow In gDataSetDedu.Tables(0).Rows
            Call Grid_Coloum(grdSalary, True, True, 32, 64, ("DeCalc" & Strings.Right(DtRw("cVarCode"), 2)), (DtRw("cVarName") & Chr(13) & " Base"), 70, "#0.00", 1)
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

        'SHIFT TABLE    
        ContCatg.Items.Clear()
        ContCatg.Items.Add("ALL")
        ContCatg.Items(0).Tag = "ALL"
        gsSql = "select * from BbPAGen..PrCategory where cCatg <> 'A0' order by cCatgName "
        Sb = 1
        Dim gDsShift As New DataSet
        DataSet_Filling(gDsShift, gsSql)
        For Each DtRw As DataRow In gDsShift.Tables(0).Rows
            ContCatg.Items.Add(DtRw("cCatgName"))
            ContCatg.Items(Sb).Tag = DtRw("cCatg")
            Sb += 1
        Next

        '   YEAR AND MONTH TABLE
        TbYearMonDetl = New DataTable
        TbYearMonDetl.Columns.Add(New DataColumn("YmYear", GetType(String)))
        TbYearMonDetl.Columns.Add(New DataColumn("YmMonth", GetType(String)))
        TbYearMonDetl.Columns.Add(New DataColumn("YmMonNo", GetType(String)))
        grdMonthYear.DataSource = TbYearMonDetl
        grdMonthYear.Refresh()
        Call Grid_Coloum(grdMonthYear, True, True, 32, 32, "YmYear", "YEAR", 80, "", 1)
        Call Grid_Coloum(grdMonthYear, True, True, 32, 16, "YmMonth", "MONTH", 200, "", 1)
        Call Grid_Coloum(grdMonthYear, True, False, 32, 64, "YmMonNo", "MON NO", 0, "", 1)
        grdMonthYear.Refresh()

    End Sub

    Private Sub frmTrnPayCalc_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Me.MdiParent = MDI
        Me.Dock = DockStyle.Fill
        MDI.MenuStrip.Visible = False
        MDI.ToolStripLabel1.Text = "PAY CALCULATION - MONTHLY"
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

    Private Sub grdSal_CellEndEdit(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles grdSalary.CellEndEdit
        If Mode = "ADD" Or Mode = "MOD" Then
            If IsDBNull(grdSalary.CurrentCell.Value) Then grdSalary.CurrentCell.Value = 0
            grdSalary.CurrentRow.Cells("GrossAmt").Value = 0
            grdSalary.CurrentRow.Cells("DeduAmt").Value = 0
            grdSalary.CurrentRow.Cells("NetAmt").Value = 0
            grdSalary.CurrentRow.Cells("RoundOff").Value = 0
            For SbCnt = 1 To 20
                grdSalary.CurrentRow.Cells("GrossAmt").Value += grdSalary.CurrentRow.Cells("Earn" & Strings.Right("0" & SbCnt, 2)).Value
                grdSalary.CurrentRow.Cells("DeduAmt").Value += grdSalary.CurrentRow.Cells("Dedu" & Strings.Right("0" & SbCnt, 2)).Value
            Next
            grdSalary.CurrentRow.Cells("GrossAmt").Value += (grdSalary.CurrentRow.Cells("SlOtEarn").Value + grdSalary.CurrentRow.Cells("SlInsenEarn").Value) 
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

    'Private Sub ViewFilter()
    '    FltText = ""
    '    For Sb = 1 To grdSal.Columns.Count - 1
    '        HeaderToolTip = grdSal.Columns(Sb).HeaderCell.ToolTipText.Trim
    '        If HeaderToolTip = "! NONE !" Then HeaderToolTip = ""
    '        If HeaderToolTip <> "" Then
    '            If Sb = 1 Then
    '                If FltText = "" Then
    '                    FltText = "Enroll Like '%" & HeaderToolTip & "%'"
    '                Else
    '                    FltText = FltText & " and Enroll Like '%" & HeaderToolTip & "%'"
    '                End If
    '            ElseIf Sb = 2 Then
    '                If FltText = "" Then
    '                    FltText = "EName Like '%" & HeaderToolTip & "%'"
    '                Else
    '                    FltText = FltText & " and EName Like '%" & HeaderToolTip & "%'"
    '                End If
    '            ElseIf Sb = 3 Then
    '                If FltText = "" Then
    '                    FltText = "Dept in (" & HeaderToolTip & ")"
    '                Else
    '                    FltText = FltText & " and Dept in (" & HeaderToolTip & ")"
    '                End If
    '            ElseIf Sb = 4 Then
    '                If FltText = "" Then
    '                    FltText = "CatgName in (" & HeaderToolTip & ")"
    '                Else
    '                    FltText = FltText & " and CatgName in (" & HeaderToolTip & ")"
    '                End If
    '            End If
    '        End If
    '    Next
    '    If FltText.Trim = "" Then
    '        FltText = "EmpCd <> ''"
    '    End If
    '    TbSalaryDetl.DefaultView.RowFilter = FltText
    'End Sub

    Private Sub grdMonthYear_CellMouseDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellMouseEventArgs) Handles grdMonthYear.CellMouseDoubleClick
        If Mode = "ADD" Or Mode = "MOD" Or Mode = "DEL" Or Mode = "FIND" Then
            If grdMonthYear.CurrentCell.RowIndex <= -1 Then Exit Sub
            grdMonthYear.Visible = False
            txtYear.ReadOnly = True
            txtMonth.ReadOnly = True
            txtYear.Text = grdMonthYear.CurrentRow.Cells("YmYear").Value
            txtMonth.Text = grdMonthYear.CurrentRow.Cells("YmMonth").Value
            CurMon = grdMonthYear.CurrentRow.Cells("YmMonNo").Value
            CurYear = txtYear.Text.Trim
            YrMonName = txtMonth.Text.Trim
            Call EmpFill()
        End If
    End Sub

    Private Sub EmpFill()
        Me.Cursor = System.Windows.Forms.Cursors.WaitCursor
        MinDt = CDate(CurYear & "/" & CurMon & "/01")
        MaxDt = MinDt.AddMonths(1)
        MaxDt = MaxDt.AddDays(-1)
        TbEmplDetl.Clear()
        If Mode = "ADD" Then
            gsSql = "exec BbAtten..sp_Pay_New '" & Format(MinDt, "yyyy/MM/dd") & "', '" & Format(MaxDt, "yyyy/MM/dd") & "'"
        ElseIf Mode = "MOD" Or Mode = "DEL" Or Mode = "FIND" Then
            gsSql = "exec BbAtten..sp_Pay_Mod '" & Format(MinDt, "yyyy/MM/dd") & "', '" & Format(MaxDt, "yyyy/MM/dd") & "'"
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
                Row1.Item("FIncDoc") = DtRw("nIncDoc")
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
        txtCatg.Visible = True
        lblBran.Visible = True
        lblDept.Visible = True
        lblCatg.Visible = True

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
                txtCatg.Visible = False
                lblBran.Visible = False
                lblDept.Visible = False
                lblCatg.Visible = False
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
        gsSql = "exec BbPayroll..sp_Pay_Calc_Mon_New '" & CurYear & "','" & CurMon & "'"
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
            DRow("SlSalType") = IIf(DtRw("cMonDly") = "M", "MONTH", "DAILY")
            DRow("SlEePfCeil") = DtRw("nEePfCeil")
            DRow("SlEePfPer") = DtRw("nEePfPer")
            DRow("SlErPfCeil") = DtRw("nErPfCeil")
            DRow("SlErPfPer") = DtRw("nErPfPer")
            DRow("SlErFpfPer") = DtRw("nErFpfPer")
            DRow("SlEeEsiPer") = DtRw("nEeEsiPer")
            DRow("SlErEsiPer") = DtRw("nErEsiPer")
            DRow("TotWork") = DtRw("nTotWork")
            DRow("SlSalDay") = DtRw("nSalDay")
            DRow("SlPfDay") = DtRw("nPFDay")
            DRow("SlEsiDay") = DtRw("nEsiDay")
            DRow("SlPerDayWg") = DtRw("nPerDaySal")
            DRow("SlErPfAmt") = DtRw("nErPfRate")
            DRow("SlErFpfAmt") = DtRw("nErFpfRate")
            DRow("SlErEsiAmt") = DtRw("nErEsiRate")
            DRow("GrossAmt") = DtRw("nGross")
            DRow("DeduAmt") = DtRw("nDeduct")
            DRow("RoundOff") = DtRw("nRof")
            DRow("NetAmt") = DtRw("nNet")
            DRow("IncrementDoc") = DtRw("nIncrDoc")
            DRow("SlOtDay") = DtRw("nOtDay")
            DRow("SlOtEarn") = DtRw("nOtEarn")
            DRow("SlInsenDay") = DtRw("nInsDay")
            DRow("SlInsenPer") = DtRw("nAttInsenPer")
            DRow("SlInsenEarn") = DtRw("nAttInsenEarn")
            'EARNING BASE
            DRow("ErBase01") = DtRw("nErnBase01")
            DRow("ErBase02") = DtRw("nErnBase02")
            DRow("ErBase03") = DtRw("nErnBase03")
            DRow("ErBase04") = DtRw("nErnBase04")
            DRow("ErBase05") = DtRw("nErnBase05")
            DRow("ErBase06") = DtRw("nErnBase06")
            DRow("ErBase07") = DtRw("nErnBase07")
            DRow("ErBase08") = DtRw("nErnBase08")
            DRow("ErBase09") = DtRw("nErnBase09")
            DRow("ErBase10") = DtRw("nErnBase10")
            DRow("ErBase11") = DtRw("nErnBase11")
            DRow("ErBase12") = DtRw("nErnBase12")
            DRow("ErBase13") = DtRw("nErnBase13")
            DRow("ErBase14") = DtRw("nErnBase14")
            DRow("ErBase15") = DtRw("nErnBase15")
            DRow("ErBase16") = DtRw("nErnBase16")
            DRow("ErBase17") = DtRw("nErnBase17")
            DRow("ErBase18") = DtRw("nErnBase18")
            DRow("ErBase19") = DtRw("nErnBase19")
            DRow("ErBase20") = DtRw("nErnBase20")
            'EARNING Rate
            DRow("Earn01") = DtRw("nErnRate01")
            DRow("Earn02") = DtRw("nErnRate02")
            DRow("Earn03") = DtRw("nErnRate03")
            DRow("Earn04") = DtRw("nErnRate04")
            DRow("Earn05") = DtRw("nErnRate05")
            DRow("Earn06") = DtRw("nErnRate06")
            DRow("Earn07") = DtRw("nErnRate07")
            DRow("Earn08") = DtRw("nErnRate08")
            DRow("Earn09") = DtRw("nErnRate09")
            DRow("Earn10") = DtRw("nErnRate10")
            DRow("Earn11") = DtRw("nErnRate11")
            DRow("Earn12") = DtRw("nErnRate12")
            DRow("Earn13") = DtRw("nErnRate13")
            DRow("Earn14") = DtRw("nErnRate14")
            DRow("Earn15") = DtRw("nErnRate15")
            DRow("Earn16") = DtRw("nErnRate16")
            DRow("Earn17") = DtRw("nErnRate17")
            DRow("Earn18") = DtRw("nErnRate18")
            DRow("Earn19") = DtRw("nErnRate19")
            DRow("Earn20") = DtRw("nErnRate20")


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
        '                Row1.Item("SlPfDay") = Rs("nPfDay").Value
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
        Me.Cursor = System.Windows.Forms.Cursors.Arrow
        grdSalary.Columns("SlEmpName").Frozen = True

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
        gsSql = "exec BbPayroll..sp_Pay_Calc_Mon_Mod '" & CurYear & "','" & CurMon & "'"
        Dim gDsSalNew As New DataSet
        DataSet_Filling(gDsSalNew, gsSql)
        For Each DtRw As DataRow In gDsSalNew.Tables(0).Rows
            DRow = TbSalaryDetl.NewRow()
            DRow("SlEmpCd") = DtRw("cEmpCode")
            DRow("SlCatgCd") = DtRw("cCatg")
            DRow("SlEnroll") = DtRw("cTickNo")
            DRow("SlEmpName") = DtRw("cEmpName")
            DRow("SlBranName") = DtRw("cBranName")
            DRow("SlDeptName") = DtRw("cDeptName")
            DRow("SlCatgName") = DtRw("cCatgName")
            DRow("SlSalType") = IIf(DtRw("cMonDly") = "M", "MONTH", "DAILY")
            DRow("SlEePfCeil") = DtRw("nEePfCeil")
            DRow("SlEePfPer") = DtRw("nEePfPer")
            DRow("SlErPfCeil") = DtRw("nErPfCeil")
            DRow("SlErPfPer") = DtRw("nErPfPer")
            DRow("SlErFpfPer") = DtRw("nErFpfPer")
            DRow("SlEeEsiPer") = DtRw("nEeEsiPer")
            DRow("SlErEsiPer") = DtRw("nErEsiPer")
            DRow("TotWork") = DtRw("nTotWork")
            DRow("SlSalDay") = DtRw("nSalDay")
            DRow("SlPfDay") = DtRw("nPFDay")
            DRow("SlEsiDay") = DtRw("nEsiDay")
            DRow("SlPerDayWg") = DtRw("nPerDaySal")
            DRow("SlErPfAmt") = DtRw("nErPfRate")
            DRow("SlErFpfAmt") = DtRw("nErFpfRate")
            DRow("SlErEsiAmt") = DtRw("nErEsiRate")
            DRow("GrossAmt") = DtRw("nGross")
            DRow("DeduAmt") = DtRw("nDeduct")
            DRow("RoundOff") = DtRw("nRof")
            DRow("NetAmt") = DtRw("nNet")
            DRow("IncrementDoc") = DtRw("nIncrDoc")
            DRow("SlOtDay") = DtRw("nOtDay")
            DRow("SlOtEarn") = DtRw("nOtEarn")
            DRow("SlInsenDay") = DtRw("nInsDay")
            DRow("SlInsenPer") = DtRw("nAttInsenPer")
            DRow("SlInsenEarn") = DtRw("nAttInsenEarn")
            'EARNING BASE
            DRow("ErBase01") = DtRw("nErnBase01")
            DRow("ErBase02") = DtRw("nErnBase02")
            DRow("ErBase03") = DtRw("nErnBase03")
            DRow("ErBase04") = DtRw("nErnBase04")
            DRow("ErBase05") = DtRw("nErnBase05")
            DRow("ErBase06") = DtRw("nErnBase06")
            DRow("ErBase07") = DtRw("nErnBase07")
            DRow("ErBase08") = DtRw("nErnBase08")
            DRow("ErBase09") = DtRw("nErnBase09")
            DRow("ErBase10") = DtRw("nErnBase10")
            DRow("ErBase11") = DtRw("nErnBase11")
            DRow("ErBase12") = DtRw("nErnBase12")
            DRow("ErBase13") = DtRw("nErnBase13")
            DRow("ErBase14") = DtRw("nErnBase14")
            DRow("ErBase15") = DtRw("nErnBase15")
            DRow("ErBase16") = DtRw("nErnBase16")
            DRow("ErBase17") = DtRw("nErnBase17")
            DRow("ErBase18") = DtRw("nErnBase18")
            DRow("ErBase19") = DtRw("nErnBase19")
            DRow("ErBase20") = DtRw("nErnBase20")
            'EARNING Rate
            DRow("Earn01") = DtRw("nErnRate01")
            DRow("Earn02") = DtRw("nErnRate02")
            DRow("Earn03") = DtRw("nErnRate03")
            DRow("Earn04") = DtRw("nErnRate04")
            DRow("Earn05") = DtRw("nErnRate05")
            DRow("Earn06") = DtRw("nErnRate06")
            DRow("Earn07") = DtRw("nErnRate07")
            DRow("Earn08") = DtRw("nErnRate08")
            DRow("Earn09") = DtRw("nErnRate09")
            DRow("Earn10") = DtRw("nErnRate10")
            DRow("Earn11") = DtRw("nErnRate11")
            DRow("Earn12") = DtRw("nErnRate12")
            DRow("Earn13") = DtRw("nErnRate13")
            DRow("Earn14") = DtRw("nErnRate14")
            DRow("Earn15") = DtRw("nErnRate15")
            DRow("Earn16") = DtRw("nErnRate16")
            DRow("Earn17") = DtRw("nErnRate17")
            DRow("Earn18") = DtRw("nErnRate18")
            DRow("Earn19") = DtRw("nErnRate19")
            DRow("Earn20") = DtRw("nErnRate20")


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
            Else
                TbSalaryDetl.DefaultView.RowFilter = "SlEmpName like '%" & txtEmpName.Text.Trim & "%'"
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

            'DEPARTMENT FILTER
            If txtCatg.Text.Trim <> "ALL" Then
                If QryFilter.Trim = "" Then
                    QryFilter = "FCatg = '" & txtCatg.Text.Trim & "'"
                Else
                    QryFilter = QryFilter & " AND FCatg = '" & txtCatg.Text.Trim & "'"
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
        If Mode = "ADD" Or Mode = "MOD" Or Mode = "DEL" Then
            txtBranch.Text = e.ClickedItem.Text.Trim
            Call PlanRow_Filter()
        End If
    End Sub

    Private Sub ContDept_ItemClicked(ByVal sender As Object, ByVal e As System.Windows.Forms.ToolStripItemClickedEventArgs) Handles ContDept.ItemClicked
        If Mode = "ADD" Or Mode = "MOD" Or Mode = "DEL" Then
            txtDept.Text = e.ClickedItem.Text.Trim
            Call PlanRow_Filter()
        End If
    End Sub

    Private Sub ContShift_ItemClicked(ByVal sender As Object, ByVal e As System.Windows.Forms.ToolStripItemClickedEventArgs) Handles ContCatg.ItemClicked
        If Mode = "ADD" Or Mode = "MOD" Or Mode = "DEL" Then
            txtCatg.Text = e.ClickedItem.Text.Trim
            Call PlanRow_Filter()
        End If
    End Sub

    Private Sub txtYear_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtYear.TextChanged, txtMonth.TextChanged
        If grdMonthYear.Visible Then
            If Mode = "ADD" Or Mode = "MOD" Or Mode = "DEL" Then
                If txtMonth.Text.Trim = "" And txtYear.Text.Trim = "" Then
                    TbYearMonDetl.DefaultView.RowFilter = Nothing
                ElseIf txtMonth.Text.Trim = "" And txtYear.Text.Trim <> "" Then
                    TbYearMonDetl.DefaultView.RowFilter = "YmYear like '%" & txtYear.Text & "%' "
                ElseIf txtMonth.Text.Trim <> "" And txtYear.Text.Trim = "" Then
                    TbYearMonDetl.DefaultView.RowFilter = "YmMonth like '%" & txtMonth.Text & "%' "
                Else
                    TbYearMonDetl.DefaultView.RowFilter = "YmYear like '%" & txtYear.Text & "%' AND YmMonth like '%" & txtMonth.Text & "%' "
                End If
            End If
        End If
    End Sub

End Class
