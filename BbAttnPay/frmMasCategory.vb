Public Class frmMasCategory
    Dim flg As Boolean
    Dim GrRw, GrCl As Integer
    Dim Bb, Kb As Integer
    Dim tmpCd As String
    Dim CurCell As DataGridViewCell
    Dim Row1 As DataRow
    Dim DRow As DataRow
    Dim TbCatgDetl As DataTable
    Dim TbEarnDedu As DataTable
    Dim SaveFn As Boolean
    Dim DaVar As String

    Private Sub frmSetCategory_Deactivate(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Deactivate
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, False, False, False, False, False, False, False)
        Mode = ""
        MDI.ToolStripLabel1.Text = ""
        MDI.ToolStripLabel3.Text = ""
        MDI.MenuStrip.Visible = True
    End Sub

    Private Sub frmSetCategory_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Me.MdiParent = MDI
        Me.Dock = DockStyle.Fill
        MDI.ToolStripLabel1.Text = "CATEGORY"
        MDI.ToolStripLabel3.Text = ""
        MDI.MenuStrip.Visible = False
        Call Frm_Clear(Me)
        Call GridStruc()
        Call pprReset()
    End Sub

    Public Sub pprModify()
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, True, True, False, False, False, False, False)
        MDI.ToolStripLabel3.Text = "MODIFICATION"
        grdCatg.Columns("Mode").Visible = True
        For KbCnt = 9 To grdCatg.Columns.Count - 1
            grdCatg.Columns(KbCnt).ReadOnly = False
        Next
    End Sub

    Public Sub pprDelete()
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, True, True, False, False, False, False, False)
        MDI.ToolStripLabel3.Text = "DELETE"
        grdCatg.Columns("Mode").Visible = True
    End Sub

    Public Sub pprPlus()
        If Mode = "ADD" Then
            'Mode = "ADD"
            'Call Mdi_ToolBar_Ctrl(False, False, False, True, True, True, True, False, False, False, False, False)
            For Each Rw As DataRow In TbCatgDetl.Rows
                If IsDBNull(Rw("CatgName")) Then Rw("CatgName") = ""
                If Rw("CatgName") = "" Then MessageBox.Show("Enter the Category Name...") : Exit Sub
                If IsDBNull(Rw("SalType")) Then Rw("SalType") = ""
                If Rw("SalType") = "" Then MessageBox.Show("Enter the Salary Type...") : Exit Sub
                'If IsDBNull(Rw("OTHrs")) Then Rw("OTHrs") < 0
                'If Rw("OTHrs") = "" Then MessageBox.Show("Enter the OT Hours Per Day...") : Exit Sub
                If IsDBNull(Rw("WeekOffSal")) Then Rw("WeekOffSal") = ""
                If Rw("WeekOffSal") = "" Then MessageBox.Show("Enter the Weekly Off...") : Exit Sub
                If IsDBNull(Rw("NatHolySal")) Then Rw("NatHolySal") = ""
                If Rw("NatHolySal") = "" Then MessageBox.Show("Enter the National Holydays Off...") : Exit Sub
            Next
            Row1 = TbCatgDetl.NewRow()
            Row1.Item("Sno") = TbCatgDetl.Rows.Count() + 1
            Row1.Item("Code") = ""
            Row1.Item("CatgName") = ""
            Row1.Item("Mode") = "ADD"
            Row1.Item("SalType") = ""
            Row1.Item("OTHrs") = 0
            Row1.Item("WeekOffSal") = ""
            Row1.Item("NatHolySal") = ""
            TbCatgDetl.Rows.Add(Row1)
            Me.grdCatg.CurrentCell = Me.grdCatg.Rows(grdCatg.Rows.Count - 1).Cells("CatgName")
            Mode = "ADD"
        End If
        'grdSet_DoubleClick(sender As Object, e As System.EventArgs)
    End Sub

    Public Sub pprMinus()
        For Each Rw As DataRow In TbCatgDetl.Select
            If Rw("Sno") = grdCatg.Rows.Count And Rw("Mode") = "ADD" Then
                Rw.Delete()
            End If
        Next
        'TbWork.AcceptChanges()
        grdCatg.Refresh()
    End Sub

    Public Sub pprSave()
        'GRID VALIDATION
        SaveFn = True
        Me.grdCatg.CurrentCell = Me.grdCatg.Rows(grdCatg.Rows.Count - 1).Cells("Sno")
        For Each Rw As DataRow In TbCatgDetl.Rows
            If Rw("Mode") = "ADD" Or Rw("Mode") = "MOD" Then
                If IsDBNull(Rw("CatgName")) Then Rw("CatgName") = ""
                If Rw("CatgName") = "" Then MessageBox.Show("Enter the Category Name...") : Exit Sub
                If IsDBNull(Rw("SalType")) Then Rw("SalType") = ""
                If Rw("SalType") = "" Then MessageBox.Show("Enter the Salary Type...") : Exit Sub
                If IsDBNull(Rw("WeekOffSal")) Then Rw("WeekOffSal") = ""
                If Rw("WeekOffSal") = "" Then MessageBox.Show("Enter the Weekly Off...") : Exit Sub
                If IsDBNull(Rw("NatHolySal")) Then Rw("NatHolySal") = ""
                If Rw("NatHolySal") = "" Then MessageBox.Show("Enter the National Holydays Off...") : Exit Sub

                If IsDBNull(Rw("TotPer")) Then Rw("TotPer") = 0
                If Rw("TotPer") = 0 Or Rw("TotPer") = 100 Then
                    'av
                Else
                    MessageBox.Show("Total Share value is Allow only zero/100...")
                    Exit Sub
                End If
            End If
        Next
        If Mode = "ADD" Then
            tmpCd = ""
            gsSql = "select isnull(Max(cCatg),'') from BbPAGen..PrCategory "
            Dim gDataSetMax As New DataSet
            Call DataSet_Filling(gDataSetMax, gsSql)
            If gDataSetMax.Tables(0).Rows.Count > 0 Then
                tmpCd = gDataSetMax.Tables(0).Rows(0).Item(0).ToString.Trim
            End If
            'CODE GENERATE
            For Each Rw As DataRow In TbCatgDetl.Rows
                If Rw("Mode") = "ADD" Then
                    tmpCd = Next_Code(tmpCd.Trim, 2)
                    Rw("Code") = tmpCd.Trim
                End If
            Next
            'INSERT THE TABLE
            For Each Rw As DataRow In TbCatgDetl.Rows
                If Rw("Mode") = "ADD" Then
                    Rw("Mode") = ""
                    gsSql = "insert into BbPAGen..PrCategory(cCatg, cCatgName, cMonDly, nOtHrs, cweek, cNhf) values ('" _
                            & Rw("Code").ToString.Trim & "','" & Strings.Left(Rw("CatgName").ToString.ToUpper.Trim, 40) _
                            & "','" & Strings.Left(Rw("SalType").ToString.Trim, 1) & "'," & Rw("OTHrs").ToString.Trim _
                            & ",'" & IIf(Rw("WeekOffSal").ToString.Trim = "Applicable", "Y", "N") _
                            & "','" & IIf(Rw("NatHolySal").ToString.Trim = "Applicable", "Y", "N") & "')"
                    LineInsertAdapeter(gsSql)
                    GrRw = Rw("Sno") - 1
                    If Rw("TotPer") = 100 Then
                        For Each ErRw As DataRow In TbEarnDedu.Rows
                            GrCl = ErRw("ClNo")
                            gsSql = "insert into BbPAGen..PrEarnShare(cDivCode, cCatg, cVarCode, nPercent) " _
                                    & "values('" & DivCode & "','" & Rw("Code").ToString.Trim & "','" _
                                    & ErRw("VarCd") & "'," & Val(grdCatg.Rows(GrRw).Cells(GrCl).Value) & ") "
                            LineInsertAdapeter(gsSql)
                        Next
                    End If
                End If
            Next
            Call MsgFlash("Record(s) Sussessfully Inserted", Me)

        ElseIf Mode = "MOD" Then
            'GRID VALIDATION
            For Each Rw As DataRow In TbCatgDetl.Rows
                If Rw("Mode") = "MOD" Then
                    Rw("Mode") = ""
                    gsSql = "update BbPAGen..PrCategory set cCatgName = '" & Strings.Left(Trim(Rw("CatgName").ToString.ToUpper), 40) _
                            & "', cMonDly = '" & Strings.Left(Rw("SalType").ToString.Trim, 1) & "', " _
                            & " nOtHrs = " & Rw("OTHrs").ToString.Trim _
                            & ", cweek = '" & IIf(Rw("WeekOffSal").ToString.Trim = "Applicable", "Y", "N") _
                            & "',cNhf = '" & IIf(Rw("NatHolySal").ToString.Trim = "Applicable", "Y", "N") _
                            & "' where cCatg = '" & Rw("Code").ToString.Trim & "'"
                    LineUpdateAdapeter(gsSql)
                    gsSql = "delete from BbPAGen..PrEarnShare where cCatg = '" & Rw("Code").ToString.Trim & "'"
                    LineDeleteAdapeter(gsSql)
                    GrRw = Rw("Sno") - 1
                    If Rw("TotPer") = 100 Then
                        For Each ErRw As DataRow In TbEarnDedu.Rows
                            GrCl = ErRw("ClNo")
                            gsSql = "insert into BbPAGen..PrEarnShare(cDivCode, cCatg, cVarCode, nPercent) " _
                                    & "values('" & DivCode & "','" & Rw("Code").ToString.Trim & "','" _
                                    & ErRw("VarCd") & "'," & Val(grdCatg.Rows(GrRw).Cells(GrCl).Value) & ") "
                            LineInsertAdapeter(gsSql)
                        Next
                    End If
                End If
            Next
            Call MsgFlash("Record(s) Sussessfully Updated", Me)
        ElseIf Mode = "DEL" Then
            If MessageBox.Show("Are you delete the selected Categories ? ", "BBHRCM", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.Yes Then
                For Each Rw As DataRow In TbCatgDetl.Rows
                    If Rw("Mode") = "DEL" Then
                        gsSql = "delete from BbPAGen..PrCategory where cCatg = '" & Rw("Code").ToString.Trim & "'"
                        LineDeleteAdapeter(gsSql)
                        gsSql = "delete from BbPAGen..PrEarnShare where cCatg = '" & Rw("Code").ToString.Trim & "'"
                        LineDeleteAdapeter(gsSql)
                    End If
                Next
                Call MsgFlash("Record(s) Sussessfully Deleted", Me)
            End If
        End If
    End Sub

    Public Sub pprReset()
        Call Mdi_ToolBar_Ctrl(True, True, True, False, False, False, True, False, False, False, False, False)
        TbCatgDetl.Clear()
        MDI.ToolStripLabel3.Text = ""
        gsSql = "select * from BbPAGen..PrCategory where cCatg <> 'A0' order by cCatgName "
        Dim gDataSetCatg As New DataSet
        Call DataSet_Filling(gDataSetCatg, gsSql)
        For Each dtRow As DataRow In gDataSetCatg.Tables(0).Rows
            Row1 = TbCatgDetl.NewRow()
            Row1.Item("Sno") = TbCatgDetl.Rows.Count + 1
            Row1.Item("Code") = dtRow("cCatg")
            Row1.Item("CatgName") = dtRow("cCatgName")
            Row1.Item("Mode") = ""
            Row1.Item("SalType") = IIf(dtRow("cMonDly") = "M", "Monthly Rate Fix", "Daily Rate Fix")
            Row1.Item("OTHrs") = dtRow("nOtHrs")
            If dtRow("cWeek") = "Y" Then
                Row1.Item("WeekOffSal") = "Applicable"
            Else
                Row1.Item("WeekOffSal") = "Not Applicable"
            End If
            If dtRow("cNhf") = "Y" Then
                Row1.Item("NatHolySal") = "Applicable"
            Else
                Row1.Item("NatHolySal") = "Not Applicable"
            End If
            TbCatgDetl.Rows.Add(Row1)
        Next
        For KbCnt = 0 To grdCatg.Rows.Count - 1
            For BbCnt = 8 To grdCatg.Columns.Count - 1
                If IsDBNull(grdCatg.Rows(KbCnt).Cells(BbCnt).Value) Then grdCatg.Rows(KbCnt).Cells(BbCnt).Value = 0
            Next
        Next
        For KbCnt = 0 To grdCatg.Rows.Count - 1
            gsSql = "select * from BbPAGen..PrEarnShare where cCatg = '" & grdCatg.Rows(KbCnt).Cells("Code").Value & "'"
            Dim gDataSetShare As New DataSet
            Call DataSet_Filling(gDataSetShare, gsSql)
            For Each StRow As DataRow In gDataSetShare.Tables(0).Rows
                For Each Rw As DataRow In TbEarnDedu.Rows
                    If Rw("VarCd").ToString.Trim = StRow("cVarCode").ToString.Trim Then
                        GrRw = Rw("ClNo")
                        grdCatg.Rows(KbCnt).Cells(GrRw).Value = StRow("nPercent")
                        grdCatg.Rows(KbCnt).Cells("TotPer").Value = Val(grdCatg.Rows(KbCnt).Cells("TotPer").Value) + StRow("nPercent")
                        Exit For
                    End If
                Next
            Next
        Next
        SaveFn = False
        If grdCatg.ColumnCount > 3 Then grdCatg.Columns("Mode").Visible = False
        Me.WindowState = FormWindowState.Maximized
        For KbCnt = 9 To grdCatg.Columns.Count - 1
            grdCatg.Columns(KbCnt).ReadOnly = True
        Next
    End Sub

    Public Sub pprFind()
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, False, True, True, False, False, False, False)
        MDI.ToolStripLabel3.Text = "FIND"
    End Sub

    Public Sub pprFindResult()
        'txtSet.Visible = False
        'cmbGrid.Visible = False
        'cmbWeek.Visible = False
    End Sub

    Public Sub GridStruc()
        'CODE STORE TABLE
        TbEarnDedu = New DataTable("EarnDedu")
        TbEarnDedu.Columns.Add(New DataColumn("ClNo", GetType(Single)))
        TbEarnDedu.Columns.Add(New DataColumn("VarCd", GetType(String)))
        TbEarnDedu.Clear()

        'MAIN TABLE
        TbCatgDetl = New DataTable("Catagory")
        TbCatgDetl.Columns.Add(New DataColumn("Sno", GetType(Single)))
        TbCatgDetl.Columns.Add(New DataColumn("Code", GetType(String)))
        TbCatgDetl.Columns.Add(New DataColumn("CatgName", GetType(String)))
        TbCatgDetl.Columns.Add(New DataColumn("Mode", GetType(String)))
        TbCatgDetl.Columns.Add(New DataColumn("SalType", GetType(String)))
        TbCatgDetl.Columns.Add(New DataColumn("OTHrs", GetType(Single)))
        TbCatgDetl.Columns.Add(New DataColumn("WeekOffSal", GetType(String)))
        TbCatgDetl.Columns.Add(New DataColumn("NatHolySal", GetType(String)))
        TbCatgDetl.Columns.Add(New DataColumn("TotPer", GetType(Single)))

        grdCatg.DataSource = TbCatgDetl
        grdCatg.Refresh()

        Call Grid_Coloum(grdCatg, True, True, 32, 32, "SNo", "SNo", 60)
        Call Grid_Coloum(grdCatg, True, False, 16, 16, "Code", "Code", 0)
        Call Grid_Coloum(grdCatg, True, True, 16, 16, "CatgName", "Category Name", 200)
        Call Grid_Coloum(grdCatg, True, False, 16, 16, "Mode", "Mode", 50)
        Call Grid_Coloum(grdCatg, True, True, 32, 16, "SalType", "Salary Fix", 110)
        Call Grid_Coloum(grdCatg, True, True, 32, 64, "OTHrs", "OT Hrs (PerDay)", 70)
        Call Grid_Coloum(grdCatg, True, True, 32, 16, "WeekOffSal", "Week Off Salary", 100)
        Call Grid_Coloum(grdCatg, True, True, 32, 16, "NatHolySal", "Nat. Holy. Salary", 100)
        Call Grid_Coloum(grdCatg, True, True, 32, 64, "TotPer", "Total Share", 50)
        grdCatg.Columns("TotPer").DefaultCellStyle.Format = "#.00"

        'EARNING COLUMN ADDING
        DaVar = ""
        gsSql = "select cDaDiffVar from BbPAGen..PrParam"
        Dim gDataSetParam As New DataSet
        Call DataSet_Filling(gDataSetParam, gsSql)
        If gDataSetParam.Tables(0).Rows.Count > 0 Then
            DaVar = gDataSetParam.Tables(0).Rows(0).Item("cDaDiffVar").ToString.Trim
        End If
        gsSql = "select * from BbPAGen..PrVarMas where cVarType = 'E' and cEarnType not in ('C', 'D') " _
                & "and cSalOther = 'S' "
        If DaVar = "" Then
            gsSql = gsSql & " and cVarCode <> 'E003' "
        End If
        gsSql = gsSql & " order by cEarnType, cVarCode "
        Dim gDataSetEarn As New DataSet
        Call DataSet_Filling(gDataSetEarn, gsSql)
        For SbCnt = 1 To gDataSetEarn.Tables(0).Rows.Count
            TbCatgDetl.Columns.Add(New DataColumn(("Earn" & Strings.Right("0" & SbCnt, 2)), GetType(Single)))
        Next

        'If Rs.RecordCount >= 1 Then TbCatgDetl.Columns.Add(New DataColumn("Earn01", GetType(Single)))
        'If Rs.RecordCount >= 2 Then TbCatgDetl.Columns.Add(New DataColumn("Earn02", GetType(Single)))
        'If Rs.RecordCount >= 3 Then TbCatgDetl.Columns.Add(New DataColumn("Earn03", GetType(Single)))
        'If Rs.RecordCount >= 4 Then TbCatgDetl.Columns.Add(New DataColumn("Earn04", GetType(Single)))
        'If Rs.RecordCount >= 5 Then TbCatgDetl.Columns.Add(New DataColumn("Earn05", GetType(Single)))
        'If Rs.RecordCount >= 6 Then TbCatgDetl.Columns.Add(New DataColumn("Earn06", GetType(Single)))
        'If Rs.RecordCount >= 7 Then TbCatgDetl.Columns.Add(New DataColumn("Earn07", GetType(Single)))
        'If Rs.RecordCount >= 8 Then TbCatgDetl.Columns.Add(New DataColumn("Earn08", GetType(Single)))
        'If Rs.RecordCount >= 9 Then TbCatgDetl.Columns.Add(New DataColumn("Earn09", GetType(Single)))
        'If Rs.RecordCount >= 10 Then TbCatgDetl.Columns.Add(New DataColumn("Earn10", GetType(Single)))
        'If Rs.RecordCount >= 11 Then TbCatgDetl.Columns.Add(New DataColumn("Earn11", GetType(Single)))
        'If Rs.RecordCount >= 12 Then TbCatgDetl.Columns.Add(New DataColumn("Earn12", GetType(Single)))
        'If Rs.RecordCount >= 13 Then TbCatgDetl.Columns.Add(New DataColumn("Earn13", GetType(Single)))
        'If Rs.RecordCount >= 14 Then TbCatgDetl.Columns.Add(New DataColumn("Earn14", GetType(Single)))
        'If Rs.RecordCount >= 15 Then TbCatgDetl.Columns.Add(New DataColumn("Earn15", GetType(Single)))
        'If Rs.RecordCount >= 16 Then TbCatgDetl.Columns.Add(New DataColumn("Earn16", GetType(Single)))
        'If Rs.RecordCount >= 17 Then TbCatgDetl.Columns.Add(New DataColumn("Earn17", GetType(Single)))
        'If Rs.RecordCount >= 18 Then TbCatgDetl.Columns.Add(New DataColumn("Earn18", GetType(Single)))
        'If Rs.RecordCount >= 19 Then TbCatgDetl.Columns.Add(New DataColumn("Earn19", GetType(Single)))
        'If Rs.RecordCount >= 20 Then TbCatgDetl.Columns.Add(New DataColumn("Earn20", GetType(Single)))
        'If Rs.RecordCount >= 21 Then TbCatgDetl.Columns.Add(New DataColumn("Earn21", GetType(Single)))
        'If Rs.RecordCount >= 22 Then TbCatgDetl.Columns.Add(New DataColumn("Earn22", GetType(Single)))
        'If Rs.RecordCount >= 23 Then TbCatgDetl.Columns.Add(New DataColumn("Earn23", GetType(Single)))
        'If Rs.RecordCount >= 24 Then TbCatgDetl.Columns.Add(New DataColumn("Earn24", GetType(Single)))
        'If Rs.RecordCount >= 25 Then TbCatgDetl.Columns.Add(New DataColumn("Earn25", GetType(Single)))

        'EARNING HEAD FILLING
        Bb = 8
        If gDataSetEarn.Tables(0).Rows.Count > 0 Then
            Kb = 0
            For Each dtRow As DataRow In gDataSetEarn.Tables(0).Rows
                Bb += 1
                Kb += 1
                Call Grid_Coloum(grdCatg, True, True, 32, 64, ("Earn" & Strings.Right("0" & Kb, 2)), dtRow("cVarName"), 80, "#.00", 1)
                DRow = TbEarnDedu.NewRow
                DRow("ClNo") = Bb
                DRow("VarCd") = dtRow("cVarCode")
                TbEarnDedu.Rows.Add(DRow)
            Next
        End If

        'If Rs.RecordCount > 0 Then
        '    Rs.MoveFirst()
        '    While Not Rs.EOF
        '        Bb += 1
        '        grdCatg.Columns(Bb).HeaderText = Rs("cVarName").ToString.Trim & " %"
        '        grdCatg.Columns(Bb).Width = 60
        '        grdCatg.Columns(Bb).DefaultCellStyle.Format = "#.00"
        '        grdCatg.Columns(Bb).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
        '        grdCatg.Columns(Bb).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        '        grdCatg.Columns(Bb).ReadOnly = False
        '        DRow = TbEarnDedu.NewRow
        '        DRow("ClNo") = Bb
        '        DRow("VarCd") = Rs("cVarCode")
        '        TbEarnDedu.Rows.Add(DRow)
        '        Rs.MoveNext()
        '    End While
        'End If

    End Sub

    Public Sub pprNew()
        Call Frm_Clear(Me)
        Call Mdi_ToolBar_Ctrl(False, False, False, True, True, True, True, False, False, False, False, False)
        MDI.ToolStripLabel3.Text = "NEW"
        Call pprPlus()
        For KbCnt = 9 To grdCatg.Columns.Count - 1
            grdCatg.Columns(KbCnt).ReadOnly = False
        Next
    End Sub

    Private Sub grdSet_CellEndEdit(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles grdCatg.CellEndEdit
        If Mode = "ADD" Or Mode = "MOD" Then
            If grdCatg.CurrentCell.ColumnIndex = 5 Then
                If Len(grdCatg.CurrentCell.Value.ToString.Trim) > 3 Then
                    grdCatg.CurrentCell.Value = 0
                End If
                If grdCatg.CurrentCell.Value.ToString.Trim > 25 Then
                    grdCatg.CurrentCell.Value = 24
                End If
            End If
            If grdCatg.CurrentCell.ColumnIndex = 2 Then
                If grd_Data_Duplication(grdCatg, grdCatg.CurrentCell.ColumnIndex, grdCatg.CurrentRow.Index, False) = True Then
                    MessageBox.Show("The Description Already Enter ...")
                    grdCatg.CurrentCell.Value = ""
                End If
            End If
            If e.ColumnIndex > 8 Then
                grdCatg.CurrentRow.Cells("TotPer").Value = 0
                For KbCnt = 9 To grdCatg.Columns.Count - 1
                    If IsDBNull(grdCatg.CurrentRow.Cells(KbCnt).Value) Then grdCatg.CurrentRow.Cells(KbCnt).Value = 0
                    grdCatg.CurrentRow.Cells("TotPer").Value = Val(grdCatg.CurrentRow.Cells("TotPer").Value) + Val(grdCatg.CurrentRow.Cells(KbCnt).Value)
                Next
            End If
        End If
    End Sub

    Private Sub grdSet_CellEnter(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles grdCatg.CellEnter
        If SaveFn = True Then Exit Sub
        grdCatg.ContextMenuStrip = Nothing
        If Mode = "ADD" Or Mode = "MOD" Then
            If grdCatg.CurrentCell.ColumnIndex = 4 Then
                grdCatg.ContextMenuStrip = ContextMenuStrip2
            End If

            If grdCatg.CurrentCell.ColumnIndex = 6 Or grdCatg.CurrentCell.ColumnIndex = 7 Then
                grdCatg.ContextMenuStrip = ContextMenuStrip1
            End If
        End If

        If Mode = "ADD" Then
            If grdCatg.CurrentRow.Cells("Mode").Value = "ADD" Then
                If grdCatg.CurrentCell.ColumnIndex = 2 Or grdCatg.CurrentCell.ColumnIndex = 5 Then
                    grdCatg.CurrentCell.ReadOnly = False
                End If
            End If
        ElseIf Mode = "MOD" Then
            If grdCatg.CurrentCell.ColumnIndex = 2 Or grdCatg.CurrentCell.ColumnIndex = 5 Then
                grdCatg.CurrentCell.ReadOnly = False
            End If
            grdCatg.CurrentRow.Cells("Mode").Value = "MOD"
        ElseIf Mode = "DEL" Then
            If CatgCode_Valid(grdCatg.CurrentRow.Cells("Code").Value) = False Then
                grdCatg.CurrentRow.Cells("Mode").Value = "DEL"
            Else
                MsgBox("Category in Use. Deletion not Possible")
                Exit Sub
            End If
        End If
    End Sub

    Private Function CatgCode_Valid(ByVal CatCatCd As String) As Boolean
        gsSql = "select distinct cCatg from BbPAGen..PrEmpMas where cCatg = '" & CatCatCd & "'"
        Dim gDataSetVarCd As New DataSet
        Call DataSet_Filling(gDataSetVarCd, gsSql)
        If gDataSetVarCd.Tables(0).Rows.Count > 0 Then
            CatgCode_Valid = True
        Else
            CatgCode_Valid = False
        End If
    End Function

    Private Sub grdSet_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles grdCatg.KeyDown
        If e.KeyCode = 13 Then
            SendKeys.Send("{RIGHT}")
        End If
    End Sub

    Private Sub APPLICABLEToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles APPLICABLEToolStripMenuItem.Click
        grdCatg.CurrentCell.Value = sender.text
        grdCatg.CurrentRow.Cells("Mode").Value = Mode
    End Sub

    Private Sub NOTAPPLICABLEToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles NOTAPPLICABLEToolStripMenuItem.Click
        grdCatg.CurrentCell.Value = sender.text
        grdCatg.CurrentRow.Cells("Mode").Value = Mode
    End Sub

    Private Sub ToolStripMenuItem1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripMenuItem1.Click
        grdCatg.CurrentCell.Value = sender.text
        grdCatg.CurrentRow.Cells("Mode").Value = Mode
    End Sub

    Private Sub ToolStripMenuItem2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripMenuItem2.Click
        grdCatg.CurrentCell.Value = sender.text
        grdCatg.CurrentRow.Cells("Mode").Value = Mode
    End Sub
End Class