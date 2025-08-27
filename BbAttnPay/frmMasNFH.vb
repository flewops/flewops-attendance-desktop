Public Class frmMasNFH
    Dim obj As New DateTimePicker
    Dim TbHolidayDetl As DataTable
    Dim TbPosting As DataTable
    Dim FindLeaveRow() As DataRow
    Dim Sb, Bb, Kb As Integer
    Dim dRow As DataRow
    Dim MaxYr As String
    Dim HolYr, HolBrn, Yr As String
    Dim QryFlilter As String

    Private Sub frmSetHoli_Deactivate(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Deactivate
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, False, False, False, False, False, False, False)
        Mode = ""
        MDI.ToolStripLabel1.Text = ""
        MDI.ToolStripLabel3.Text = ""
        MDI.MenuStrip.Visible = True
    End Sub

    Private Sub frmSetHoli_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.MdiParent = MDI
        Me.Dock = DockStyle.Fill
        MDI.ToolStripLabel1.Text = "NATIONAL FESTIVAL HOLIDAYS"
        MDI.ToolStripLabel3.Text = ""
        MDI.MenuStrip.Visible = False
        Call Frm_Clear(Me)
        Call GridStruct()
        Call pprReset()
    End Sub

    Public Sub Retrieve_Details(ByVal YearYear As String)
        Dim HDate As Date
        HDate = CDate("1900/01/01")
        Bb = grdHoli.ColumnCount - 3
        gsSql = "select a.* from BbPAGen..PrHolyMas a where a.cYear = '" & YearYear & "' order by a.lHolyDate "
        Dim gDataSetRetv As New DataSet
        Call DataSet_Filling(gDataSetRetv, gsSql)
        For Each dtRow As DataRow In gDataSetRetv.Tables(0).Rows
            If HDate <> dtRow("lHolyDate") Then
                HDate = dtRow("lHolyDate")
                dRow = TbHolidayDetl.NewRow
                dRow("HSNo") = TbHolidayDetl.Rows.Count + 1
                dRow("HolDat") = Format(dtRow("lHolyDate"), "dd/MM/yyyy")
                dRow("HolNam") = dtRow("cHolyName")
                dRow("HolDatFor") = Format(dtRow("lHolyDate"), "yyyy/MM/dd")
                For BbCnt = 4 To grdHoli.ColumnCount - 1
                    Sb = BbCnt - 3
                    dRow(("Brn" & Strings.Right(("0" & Sb), 2))) = False
                Next
                TbHolidayDetl.Rows.Add(dRow)
            End If
        Next

        'BRANCH UPDATE
        For Each dtRow As DataRow In gDataSetRetv.Tables(0).Rows
            For KbCnt = 0 To grdHoli.Rows.Count - 1
                HDate = CDate(grdHoli.Rows(KbCnt).Cells(3).Value)
                If HDate = dtRow("lHolyDate") Then
                    For BbCnt = 4 To grdHoli.ColumnCount - 1
                        If grdHoli.Columns(BbCnt).HeaderCell.Tag = dtRow("cBranCode") Then
                            grdHoli.Rows(KbCnt).Cells(BbCnt).Value = True
                            Exit For
                        End If
                    Next
                    Exit For
                End If
            Next
        Next
    End Sub

    Public Sub pprReset()
        Call Mdi_ToolBar_Ctrl(True, True, False, False, False, False, True, True, False, False, False, False)
        Call Frm_Clear(Me)
        MDI.ToolStripLabel3.Text = ""
        cmbYr.Enabled = True
        cmbYr.Text = ""
        cmbYr.Items.Clear()
        Panel1.Visible = False
        TbHolidayDetl.Clear()
        grdHoli.Refresh()
        dtpHoli.MinDate = CDate("1990/01/01")
        dtpHoli.MaxDate = CDate("9998/12/31")
        Panel2.Enabled = False
    End Sub

    Public Sub pprNew()
        Call pprReset()
        Call Mdi_ToolBar_Ctrl(False, False, False, True, True, True, True, False, False, False, False, False)
        Panel2.Enabled = True
        MDI.ToolStripLabel3.Text = "NEW"
        cmbYr.Items.Clear()
        gsSql = "select isnull(max(cYear), (year(getdate())-1)) as cYear from BbPAGen..PrHolyMas order by cYear "
        Dim gDataSetMaxYr As New DataSet
        Call DataSet_Filling(gDataSetMaxYr, gsSql)
        If gDataSetMaxYr.Tables(0).Rows.Count > 0 Then
            cmbYr.Items.Add(Val(gDataSetMaxYr.Tables(0).Rows(0).Item(0)) + 1)
        End If
        For SbCnt = 4 To grdHoli.Columns.Count - 1
            grdHoli.Columns(SbCnt).ReadOnly = False
        Next
    End Sub

    Public Sub pprModify()
        Call pprReset()
        Call Mdi_ToolBar_Ctrl(False, False, False, True, True, True, True, False, False, False, False, False)
        Panel2.Enabled = True
        MDI.ToolStripLabel3.Text = "MODIFICATION"
        cmbYr.Items.Clear()
        gsSql = "select distinct cYear from BbPAGen..PrHolyMas order by cYear "
        Dim gDataSetMaxYr As New DataSet
        Call DataSet_Filling(gDataSetMaxYr, gsSql)
        For Each dtRow As DataRow In gDataSetMaxYr.Tables(0).Rows
            cmbYr.Items.Add(dtRow("cYear"))
        Next
        For KbCnt = 4 To grdHoli.Columns.Count - 1
            grdHoli.Columns(KbCnt).ReadOnly = False
        Next
    End Sub

    Public Sub pprDelete()
        Call pprReset()
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, True, True, False, False, False, False, False)
        Panel2.Enabled = True
        MDI.ToolStripLabel3.Text = "DELETE"
        cmbYr.Items.Clear()
    End Sub

    Public Sub pprFind()
        Call pprReset()
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, False, True, False, False, False, False, False)
        Panel2.Enabled = True
        MDI.ToolStripLabel3.Text = "FIND"
        cmbYr.Items.Clear()
        gsSql = "select distinct cYear from BbPAGen..PrHolyMas order by cYear "
        Dim gDataSetMaxYr As New DataSet
        Call DataSet_Filling(gDataSetMaxYr, gsSql)
        For Each dtRow As DataRow In gDataSetMaxYr.Tables(0).Rows
            cmbYr.Items.Add(dtRow("cYear"))
        Next
        For KbCnt = 4 To grdHoli.Columns.Count - 1
            grdHoli.Columns(KbCnt).ReadOnly = False
        Next
    End Sub

    Public Sub pprSave()
        If Mode = "ADD" Or Mode = "MOD" Then
            For Each drow As DataRow In TbHolidayDetl.Rows
                'date 
                If IsDBNull(drow("HolDat")) Then drow("HolDat") = ""
                If drow("HolDat") = "" Then
                    MessageBox.Show("Enter the Holiday Date...")
                    Exit Sub
                End If
                'holiday name
                If IsDBNull(drow("HolNam")) Then drow("HolNam") = ""
                If drow("HolNam") = "" Then
                    MessageBox.Show("Enter the Holiday Name...")
                    Exit Sub
                End If
                'year checking
                If Not HolYr = Year(drow("HolDat")) Then
                    MessageBox.Show("The Year should be " & HolYr)
                    Exit Sub
                End If
            Next
        End If
        If Mode = "ADD" Or Mode = "MOD" Then
            TbPosting.Clear()
            gsSql = "select distinct cBranCode, lHolyDate from BbPAGen..PrHolyMas where cYear = '" & Val(cmbYr.Text) & "' "
            Dim gDataSetBranPos As New DataSet
            Call DataSet_Filling(gDataSetBranPos, gsSql)
            For Each dtRow As DataRow In gDataSetBranPos.Tables(0).Rows
                dRow = TbPosting.NewRow
                dRow("PosBran") = dtRow("cBranCode")
                dRow("PosDate") = Format(dtRow("lHolyDate"), "yyyy/MM/dd")
                dRow("PosNew") = "N"
                dRow("PosDel") = "Y"
                TbPosting.Rows.Add(dRow)
            Next
            gsSql = "delete BbPAGen..PrHolyMas where cYear = '" & Val(cmbYr.Text) & "' "
            LineDeleteAdapeter(gsSql)
            For Each DsDsRow As DataRow In TbHolidayDetl.Rows
                For BbCnt = 4 To grdHoli.ColumnCount - 1
                    Sb = BbCnt - 3
                    If DsDsRow(("Brn" & Strings.Right(("0" & Sb), 2))) = True Then
                        gsSql = "insert into BbPAGen..PrHolyMas(cYear, cBranCode, lHolyDate, cHolyName) values ('" & Val(cmbYr.Text) & "','" _
                                & grdHoli.Columns(BbCnt).HeaderCell.Tag & "','" & DsDsRow("HolDatFor") & "','" _
                                & Strings.Left(DsDsRow("HolNam").ToString.ToUpper.Trim, 20) & "')"
                        LineInsertAdapeter(gsSql)
                        Try
                            QryFlilter = "PosBran = '" & grdHoli.Columns(BbCnt).HeaderCell.Tag & "' AND PosDate = '" & DsDsRow("HolDatFor") & "'"
                            FindLeaveRow = TbPosting.Select(QryFlilter, "PosBran")
                            If FindLeaveRow.Length > 0 Then
                                FindLeaveRow(0).Item("PosNew") = "Y"
                            Else
                                dRow = TbPosting.NewRow
                                dRow("PosBran") = grdHoli.Columns(BbCnt).HeaderCell.Tag
                                dRow("PosDate") = DsDsRow("HolDatFor")
                                dRow("PosNew") = "Y"
                                dRow("PosDel") = "N"
                                TbPosting.Rows.Add(dRow)
                            End If
                        Catch ex As Exception

                        End Try
                    End If
                Next
            Next
            'Update All Employees Holiday Posting 
            For Each DsDsRow As DataRow In TbPosting.Rows
                If DsDsRow("PosNew") <> DsDsRow("PosDel") Then
                    gsSql = "select distinct a.cEmpCode from BbAtten..PrDlyAttn a, BbPAGen..PrEmpMas b where a.lAttDAte = '" _
                            & DsDsRow("PosDate") & "' and b.cEmpCode = a.cEmpCode and b.cBranCode = '" & DsDsRow("PosBran") & "' "
                    Dim gDataSetDept As New DataSet
                    Call DataSet_Filling(gDataSetDept, gsSql)
                    For Each dtRow As DataRow In gDataSetDept.Tables(0).Rows
                        Call DailyAtt(dtRow("cEmpCode"), CDate(DsDsRow("PosDate")))
                    Next
                End If
            Next
            If Mode = "ADD" Then
                Call MsgFlash("Record(s) Sussessfully Insert...", Me)
            Else
                Call MsgFlash("Record(s) Sussessfully Updated...", Me)
            End If
        ElseIf Mode = "DEL" Then
            'gsSql = "delete BbPAGen..PrHolyMas where cYear = '" & Val(cmbYr.Text) & "' "
            'gConnection.Execute(gsSql)
            'Call MsgFlash("Record(s) Sussessfully Deleted...", Me)
        End If
    End Sub

    Public Sub pprplus()
        If Mode = "ADD" Or Mode = "MOD" Then
            dRow = TbHolidayDetl.NewRow
            dRow("HSNo") = TbHolidayDetl.Rows.Count + 1
            dRow("HolDat") = "" 'Format(gdProcessDate, "dd/MM/yyyy")
            dRow("HolNam") = ""
            dRow("HolDatFor") = ""
            For BbCnt = 4 To grdHoli.ColumnCount - 1
                Sb = BbCnt - 3
                dRow(("Brn" & Strings.Right(("0" & Sb), 2))) = False
            Next
            TbHolidayDetl.Rows.Add(dRow)
        End If
    End Sub

    Public Sub pprminus()
        For Each StRow In TbHolidayDetl.Select
            If StRow("HSNo") = grdHoli.Rows.Count And StRow("mode") = "ADD" Then
                StRow.Delete()
            End If
            TbHolidayDetl.AcceptChanges()
            grdHoli.Refresh()
        Next
    End Sub
    Public Sub GridStruct()
        'MODIFICATION POSTING
        TbPosting = New DataTable("Missed Posting")
        TbPosting.Columns.Add(New DataColumn("PosBran", GetType(String)))
        TbPosting.Columns.Add(New DataColumn("PosDate", GetType(String)))
        TbPosting.Columns.Add(New DataColumn("PosNew", GetType(String)))
        TbPosting.Columns.Add(New DataColumn("PosDel", GetType(String)))
        'HOLIDAY
        TbHolidayDetl = New DataTable("HolidayMas")
        TbHolidayDetl.Columns.Add(New DataColumn("HSNo", GetType(Single)))
        TbHolidayDetl.Columns.Add(New DataColumn("HolDat", GetType(String)))
        TbHolidayDetl.Columns.Add(New DataColumn("HolNam", GetType(String)))
        TbHolidayDetl.Columns.Add(New DataColumn("HolDatFor", GetType(String)))

        grdHoli.DataSource = TbHolidayDetl
        grdHoli.Refresh()

        Call Grid_Coloum(grdHoli, True, True, 32, 32, "HSNo", "S.No.", 40)
        Call Grid_Coloum(grdHoli, True, True, 16, 16, "HolDat", "Date", 100)
        Call Grid_Coloum(grdHoli, True, True, 16, 16, "HolNam", "Description", 200)
        Call Grid_Coloum(grdHoli, True, False, 16, 16, "HolDatFor", "Year Date", 0)

        'BRANCH MAST
        gsSql = "select cBranCode, cBranName from BbPAGen..PrBranMas where cBranCode <> 'A0' Order by cBranName"
        Dim gDataSetBrnCnt As New DataSet
        Call DataSet_Filling(gDataSetBrnCnt, gsSql)
        For SbCnt = 1 To gDataSetBrnCnt.Tables(0).Rows.Count
            TbHolidayDetl.Columns.Add(New DataColumn(("Brn" & Strings.Right("0" & SbCnt, 2)), GetType(Boolean)))
        Next

        'If rs.State = 1 Then rs.Close()
        'rs.Open(gsSql, gConnection, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockReadOnly)
        'If rs.RecordCount >= 1 Then TbHolidayDetl.Columns.Add(New DataColumn("Brn01", GetType(Boolean)))
        'If rs.RecordCount >= 2 Then TbHolidayDetl.Columns.Add(New DataColumn("Brn02", GetType(Boolean)))
        'If rs.RecordCount >= 3 Then TbHolidayDetl.Columns.Add(New DataColumn("Brn03", GetType(Boolean)))
        'If rs.RecordCount >= 4 Then TbHolidayDetl.Columns.Add(New DataColumn("Brn04", GetType(Boolean)))
        'If rs.RecordCount >= 5 Then TbHolidayDetl.Columns.Add(New DataColumn("Brn05", GetType(Boolean)))
        'If rs.RecordCount >= 6 Then TbHolidayDetl.Columns.Add(New DataColumn("Brn06", GetType(Boolean)))
        'If rs.RecordCount >= 7 Then TbHolidayDetl.Columns.Add(New DataColumn("Brn07", GetType(Boolean)))
        'If rs.RecordCount >= 8 Then TbHolidayDetl.Columns.Add(New DataColumn("Brn08", GetType(Boolean)))
        'If rs.RecordCount >= 9 Then TbHolidayDetl.Columns.Add(New DataColumn("Brn09", GetType(Boolean)))
        'If rs.RecordCount >= 10 Then TbHolidayDetl.Columns.Add(New DataColumn("Brn10", GetType(Boolean)))
        'If rs.RecordCount >= 11 Then TbHolidayDetl.Columns.Add(New DataColumn("Brn11", GetType(Boolean)))
        'If rs.RecordCount >= 12 Then TbHolidayDetl.Columns.Add(New DataColumn("Brn12", GetType(Boolean)))
        'If rs.RecordCount >= 13 Then TbHolidayDetl.Columns.Add(New DataColumn("Brn13", GetType(Boolean)))
        'If rs.RecordCount >= 14 Then TbHolidayDetl.Columns.Add(New DataColumn("Brn14", GetType(Boolean)))
        'If rs.RecordCount >= 15 Then TbHolidayDetl.Columns.Add(New DataColumn("Brn15", GetType(Boolean)))
        'If rs.RecordCount >= 16 Then TbHolidayDetl.Columns.Add(New DataColumn("Brn16", GetType(Boolean)))
        'If rs.RecordCount >= 17 Then TbHolidayDetl.Columns.Add(New DataColumn("Brn17", GetType(Boolean)))
        'If rs.RecordCount >= 18 Then TbHolidayDetl.Columns.Add(New DataColumn("Brn18", GetType(Boolean)))
        'If rs.RecordCount >= 19 Then TbHolidayDetl.Columns.Add(New DataColumn("Brn19", GetType(Boolean)))
        'If rs.RecordCount >= 20 Then TbHolidayDetl.Columns.Add(New DataColumn("Brn20", GetType(Boolean)))
        'If rs.RecordCount >= 21 Then TbHolidayDetl.Columns.Add(New DataColumn("Brn21", GetType(Boolean)))
        'If rs.RecordCount >= 22 Then TbHolidayDetl.Columns.Add(New DataColumn("Brn22", GetType(Boolean)))
        'If rs.RecordCount >= 23 Then TbHolidayDetl.Columns.Add(New DataColumn("Brn23", GetType(Boolean)))
        'If rs.RecordCount >= 24 Then TbHolidayDetl.Columns.Add(New DataColumn("Brn24", GetType(Boolean)))
        'If rs.RecordCount >= 25 Then TbHolidayDetl.Columns.Add(New DataColumn("Brn25", GetType(Boolean)))
        Bb = 3
        If gDataSetBrnCnt.Tables(0).Rows.Count > 0 Then
            Sb = 0
            For Each dtRow As DataRow In gDataSetBrnCnt.Tables(0).Rows
                Sb += 1
                Bb += 1
                Call Grid_Coloum(grdHoli, True, True, 32, 32, ("Brn" & Strings.Right("0" & Sb, 2)), dtRow("cBranName"), 80, "", 1)
                grdHoli.Columns("Brn" & Strings.Right("0" & Sb, 2)).HeaderCell.Tag = dtRow("cBranCode").ToString.Trim
            Next
        End If
        'If rs.RecordCount > 0 Then
        '    rs.MoveFirst()
        '    While Not rs.EOF

        '        grdHoli.Columns(Bb).HeaderText = rs("cBranName").Value.ToString.Trim
        '        grdHoli.Columns(Bb).Width = 80
        '        grdHoli.Columns(Bb).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
        '        grdHoli.Columns(Bb).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        '        grdHoli.Columns(Bb).ReadOnly = False
        '        rs.MoveNext()
        '    End While
        'End If

    End Sub

    Private Sub grdHoli_CellBeginEdit(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellCancelEventArgs) Handles grdHoli.CellBeginEdit
        MDI.ToolStrip.Items(7).Enabled = False
    End Sub

    Private Sub grdHoli_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles grdHoli.CellDoubleClick
        If Mode = "ADD" Or Mode = "MOD" Then
            If grdHoli.CurrentCell.ColumnIndex = 1 Then
                If IsDate(grdHoli.CurrentCell.Value) Then
                    dtpHoli.Value = grdHoli.CurrentCell.Value
                Else
                    dtpHoli.Value = CDate(Val(cmbYr.Text) & "/01/01")
                End If
                Panel1.Visible = True
            End If
        End If
    End Sub

    Private Sub grdHoli_CellEndEdit(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles grdHoli.CellEndEdit
        MDI.ToolStrip.Items(7).Enabled = True
    End Sub

    Private Sub cmbYr_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles cmbYr.KeyDown
        If e.KeyCode = 13 Then
            If cmbYr.SelectedIndex > -1 Then
                cmbYr.Text = cmbYr.SelectedText
                HolYr = cmbYr.Text
                cmbYr.Enabled = False
            Else
                MessageBox.Show("Select the Year...")
            End If
            dtpHoli.MinDate = CDate("1990/01/01")
            dtpHoli.MaxDate = CDate("9998/12/31")
            dtpHoli.MinDate = CDate(Val(cmbYr.Text) & "/01/01")
            dtpHoli.MaxDate = CDate(Val(cmbYr.Text) & "/12/31")
            Call Retrieve_Details(cmbYr.Text)
            If Mode = "ADD" Then
                Call pprplus()
            End If

        End If
    End Sub

    Private Sub grdHoli_CellEnter(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles grdHoli.CellEnter
        If Mode = "ADD" Then
            If grdHoli.CurrentCell.ColumnIndex = 1 And grdHoli.CurrentCell.Value.ToString.Trim = "" Then
                Panel1.Visible = True
            Else
                Panel1.Visible = False
                If grdHoli.CurrentCell.ColumnIndex >= 2 Then
                    grdHoli.CurrentCell.ReadOnly = False
                Else
                    grdHoli.CurrentCell.ReadOnly = True
                End If
            End If
        ElseIf Mode = "MOD" Then
            If grdHoli.CurrentCell.ColumnIndex = 1 And grdHoli.CurrentCell.Value.ToString.Trim = "" Then
                Panel1.Visible = True
            Else
                If grdHoli.CurrentCell.ColumnIndex >= 2 Then
                    grdHoli.CurrentCell.ReadOnly = False
                Else
                    grdHoli.CurrentCell.ReadOnly = True
                End If
            End If
        End If
    End Sub

    Private Sub grdHoli_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles grdHoli.KeyDown
        If e.KeyCode = 13 Then SendKeys.Send("{Right}")
    End Sub

    Private Sub cmdOk_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmdOk.Click
        Panel1.Visible = False
        grdHoli.CurrentCell.Value = Format(dtpHoli.Value, "dd/MM/yyyy")
        grdHoli.CurrentRow.Cells(3).Value = Format(dtpHoli.Value, "yyyy/MM/dd")
        'grdHoli.CurrentCell(grdHoli.CurrentRow, 2)

    End Sub
End Class