Public Class frmMasDepartment
    Dim flg As Boolean
    Dim tmpCd As String
    Dim CurCell As DataGridViewCell
    Dim Row1 As DataRow
    Dim TbDeptDetl As DataTable
    Dim savefn As Boolean
    Dim MaxNo As Integer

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
        MDI.ToolStripLabel1.Text = "DEPARTMET MASTER"
        MDI.ToolStripLabel3.Text = ""
        MDI.MenuStrip.Visible = False
        Call Frm_Clear(Me)
        Call GridStruc()
        Call pprReset()
    End Sub

    Public Sub pprNew()
        Call Mdi_ToolBar_Ctrl(False, False, False, True, True, True, True, False, False, False, False, False)
        MDI.ToolStripLabel3.Text = "NEW"
        grdDept.Columns(3).Visible = True
        Call pprPlus()
    End Sub

    Public Sub pprModify()
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, True, True, False, False, False, False, False)
        MDI.ToolStripLabel3.Text = "MODIFY"
        grdDept.Columns(3).Visible = True
    End Sub

    Public Sub pprDelete()
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, True, True, False, False, False, False, False)
        MDI.ToolStripLabel3.Text = "DELETE"
        grdDept.Columns(3).Visible = True
    End Sub

    Public Sub pprPlus()
        If Mode = "ADD" Then
            MaxNo = 0
            For Each Rw As DataRow In TbDeptDetl.Rows
                If IsDBNull(Rw("DeptName")) Then Rw("DeptName") = ""
                If Rw("DeptName") = "" Then MessageBox.Show("Should Enter the Department Name...") : Exit Sub
                If IsDBNull(Rw("Abbr")) Then Rw("Abbr") = ""
                If Rw("Abbr") = "" Then MessageBox.Show("Should Enter the Abbrivation...") : Exit Sub
                If IsDBNull(Rw("OrderNo")) Then Rw("OrderNo") = 0
                If Rw("OrderNo") = 0 Then MessageBox.Show("Should Enter the Order No. ...") : Exit Sub
                If MaxNo < Rw("OrderNo") Then
                    MaxNo = Rw("OrderNo")
                End If
            Next
            Row1 = TbDeptDetl.NewRow()
            Row1.Item("Sno") = TbDeptDetl.Rows.Count() + 1
            Row1.Item("Code") = ""
            Row1.Item("DeptName") = ""
            Row1.Item("Mode") = "ADD"
            Row1.Item("Abbr") = ""
            Row1.Item("OrderNo") = (MaxNo + 1)
            TbDeptDetl.Rows.Add(Row1)
            Me.grdDept.CurrentCell = Me.grdDept.Rows(grdDept.Rows.Count - 1).Cells(2)
            Mode = "ADD"
        End If
    End Sub

    Public Sub pprMinus()
        For Each Rw As DataRow In TbDeptDetl.Select
            If Rw("Sno") = grdDept.Rows.Count And Rw("Mode") = "ADD" Then
                Rw.Delete()
            End If
        Next
        'TbWork.AcceptChanges()
        grdDept.Refresh()

    End Sub

    Public Sub pprSave()
        'GRID VALIDATION
        savefn = True
        Me.grdDept.CurrentCell = Me.grdDept.Rows(grdDept.Rows.Count - 1).Cells(0)
        For Each Rw As DataRow In TbDeptDetl.Rows
            If IsDBNull(Rw("DeptName")) Then Rw("DeptName") = ""
            If Rw("DeptName") = "" Then MessageBox.Show("Enter the Department Name...") : Exit Sub
            If IsDBNull(Rw("Abbr")) Then Rw("Abbr") = ""
            If Rw("Abbr") = "" Then MessageBox.Show("Enter the Dept Abbr....") : Exit Sub
            If IsDBNull(Rw("OrderNo")) Then Rw("OrderNo") = 0
        Next
        If Mode = "ADD" Then
            tmpCd = ""
            gsSql = "select Max(cDeptCode) from BbPAGen..PrDeptMas "
            Dim gDataSetMaxCode As New DataSet
            Call DataSet_Filling(gDataSetMaxCode, gsSql)
            If gDataSetMaxCode.Tables(0).Rows.Count > 0 Then
                tmpCd = gDataSetMaxCode.Tables(0).Rows(0).Item(0).ToString.Trim
            End If
            'CODE GENERATE
            For Each Rw As DataRow In TbDeptDetl.Rows
                If Rw("Mode") = "ADD" Then
                    tmpCd = Trim(Next_Code(Trim(tmpCd), 2))
                    Rw("Code") = Trim(tmpCd)
                End If
            Next
            'INSERT THE TABLE
            For Each Rw As DataRow In TbDeptDetl.Rows
                If Rw("Mode") = "ADD" Then
                    Rw("Mode") = ""
                    gsSql = "insert into BbPAGen..PrDeptMas(cDeptCode, cDeptName, cDeptAbbr, nOrdNo) values ('" _
                        & Rw("Code").ToString.ToUpper.Trim & "','" & Strings.Left(Rw("DeptName").ToString.ToUpper.Trim, 20) & "','" _
                        & Strings.Left(Rw("Abbr").ToString.ToUpper.Trim, 5) & "'," & Val(Rw("OrderNo")) & ")"
                    LineInsertAdapeter(gsSql)
                End If
            Next
            Call MsgFlash("Record(s) Sussessfully Inserted...", Me)
        ElseIf Mode = "MOD" Then
            'GRID VALIDATION
            For Each Rw As DataRow In TbDeptDetl.Rows
                If Rw("Mode") = "MOD" Then
                    Rw("Mode") = ""
                    gsSql = "update BbPAGen..PrDeptMas set cDeptName = '" & Strings.Left(Rw("DeptName").ToString.ToUpper.Trim, 20) _
                            & "', cDeptAbbr = '" & Strings.Left(Rw("Abbr").ToString.ToUpper.Trim, 5) _
                            & "', nOrdNo = " & Val(Rw("OrderNo")) _
                            & " where cDeptCode = '" & Rw("Code").ToString.ToUpper.Trim & "'"
                    LineUpdateAdapeter(gsSql)
                End If
            Next
            Call MsgFlash("Record(s) Sussessfully Updated...", Me)
        ElseIf Mode = "DEL" Then
            For Each Rw As DataRow In TbDeptDetl.Rows
                If Rw("Mode") = "DEL" Then
                    gsSql = "delete from BbPAGen..PrDeptMas where cDeptCode = '" & Rw("Code").ToString.ToUpper.Trim & "'"
                    LineDeleteAdapeter(gsSql)
                End If
            Next
            Call MsgFlash("Record(s) Sussessfully Deleted...", Me)
        End If
    End Sub

    Public Sub pprReset()
        Call Mdi_ToolBar_Ctrl(True, True, True, True, True, False, True, True, False, False, False, False)
        TbDeptDetl.Clear()
        gsSql = "select * from BbPAGen..PrDeptMas where cDeptCode <> 'A0' order by nOrdNo "
        Dim gDsDept As New DataSet
        DataSet_Filling(gDsDept, gsSql)
        For Each DtRw As DataRow In gDsDept.Tables(0).Rows
            Row1 = TbDeptDetl.NewRow()
            Row1.Item("Sno") = TbDeptDetl.Rows.Count + 1
            Row1.Item("Code") = DtRw("cDeptCode")
            Row1.Item("DeptName") = DtRw("cDeptName")
            Row1.Item("Mode") = ""
            Row1.Item("Abbr") = DtRw("cDeptAbbr")
            Row1.Item("OrderNo") = DtRw("nOrdNo")
            TbDeptDetl.Rows.Add(Row1)
        Next
        savefn = False
        grdDept.Columns(3).Visible = False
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
        TbDeptDetl = New DataTable("Department")
        TbDeptDetl.Columns.Add(New DataColumn("Sno", GetType(Single)))
        TbDeptDetl.Columns.Add(New DataColumn("Code", GetType(String)))
        TbDeptDetl.Columns.Add(New DataColumn("DeptName", GetType(String)))
        TbDeptDetl.Columns.Add(New DataColumn("Mode", GetType(String)))
        TbDeptDetl.Columns.Add(New DataColumn("Abbr", GetType(String)))
        TbDeptDetl.Columns.Add(New DataColumn("OrderNo", GetType(String)))
        grdDept.DataSource = TbDeptDetl
        grdDept.Refresh()

        Call Grid_Coloum(grdDept, True, True, 32, 32, "Sno", "Sno", 50)
        Call Grid_Coloum(grdDept, True, False, 32, 32, "Code", "Code", 50)
        Call Grid_Coloum(grdDept, True, True, 16, 16, "DeptName", "Department Name", 300)
        Call Grid_Coloum(grdDept, True, False, 32, 32, "Mode", "Mode", 50)
        Call Grid_Coloum(grdDept, True, True, 32, 32, "Abbr", "Abbrivation", 100)
        Call Grid_Coloum(grdDept, True, False, 32, 32, "OrderNo", "Order No", 50)
    End Sub


    Private Sub grdSet_CellEndEdit(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles grdDept.CellEndEdit
        'If grdSet.CurrentRow.Cells(3).Value = "ADD" Or grdSet.CurrentRow.Cells(3).Value = "MOD" Then
        '    If grdSet.CurrentCell.ColumnIndex = 5 Then

        '        'Call Dec_Valid(grdSet.CurrentRow.Cells(5).Value , 3, 0)
        '    End If
        'End If

        If Mode = "ADD" Or Mode = "MOD" Then
            If grdDept.CurrentCell.ColumnIndex = 5 Then
                If Len(grdDept.CurrentCell.Value.ToString.Trim) > 4 Then
                    grdDept.CurrentCell.Value = 0
                    'Exit Sub
                End If
                If grd_Data_Duplication(grdDept, grdDept.CurrentCell.ColumnIndex, grdDept.CurrentCell.RowIndex, False) = True Then
                    MessageBox.Show("The Order No Already Enter ...")
                    grdDept.CurrentCell.Value = ""
                End If
                Exit Sub
            End If
            If grdDept.CurrentCell.ColumnIndex = 2 Then
                If grd_Data_Duplication(grdDept, grdDept.CurrentCell.ColumnIndex, grdDept.CurrentCell.RowIndex, False) = True Then
                    MessageBox.Show("The Department Name Already Enter ...")
                    grdDept.CurrentCell.Value = ""
                End If
                Exit Sub
            End If
            If grdDept.CurrentCell.ColumnIndex = 4 Then
                If grd_Data_Duplication(grdDept, grdDept.CurrentCell.ColumnIndex, grdDept.CurrentCell.RowIndex, False) = True Then
                    MessageBox.Show("The Dept. Abbr. Already Enter ...")
                    grdDept.CurrentCell.Value = ""
                End If
                Exit Sub
            End If

        End If
    End Sub

    Private Sub grdSet_CellEnter(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles grdDept.CellEnter
        If savefn = True Then Exit Sub

        If Mode = "ADD" Then
            If grdDept.CurrentRow.Cells(3).Value = "ADD" Then
                If grdDept.CurrentCell.ColumnIndex = 2 Or grdDept.CurrentCell.ColumnIndex = 4 Or grdDept.CurrentCell.ColumnIndex = 5 Then
                    grdDept.CurrentCell.ReadOnly = False
                Else
                    grdDept.CurrentCell.ReadOnly = True
                End If
            End If

        ElseIf Mode = "MOD" Then
            If grdDept.CurrentCell.ColumnIndex = 2 Or grdDept.CurrentCell.ColumnIndex = 4 Or grdDept.CurrentCell.ColumnIndex = 5 Then
                ' grdSet.CurrentCell = grdcolCmb
                grdDept.CurrentCell.ReadOnly = False
                grdDept.CurrentRow.Cells(3).Value = "MOD"
            Else
                grdDept.CurrentCell.ReadOnly = True
            End If
        ElseIf Mode = "DEL" Then
            gsSql = "select distinct cDeptcode from BbPAGen..PrEmpMas where cDeptcode='" & grdDept.CurrentRow.Cells("Code").Value.ToString.Trim & "'"
            Dim gDataSetFindCode As New DataSet
            Call DataSet_Filling(gDataSetFindCode, gsSql)
            If gDataSetFindCode.Tables(0).Rows.Count > 0 Then
                MessageBox.Show("The " & grdDept.CurrentRow.Cells("DeptName").Value.ToString.Trim & " Department was Used...")
            Else
                grdDept.CurrentRow.Cells(3).Value = "DEL"
            End If
        End If
    End Sub


    Private Sub grdSet_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles grdDept.DoubleClick
        'If grdSet.CurrentCell.ColumnIndex = 4 Or grdSet.CurrentCell.ColumnIndex = 6 Or grdSet.CurrentCell.ColumnIndex = 7 Then
        '    'GrdList.Left = 150
        '    grdList.Visible = True
        '    grdList.Focus()
        'End If


    End Sub


    Private Sub grdSet_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles grdDept.KeyDown
        'If e.KeyCode = 13 Then
        '    SendKeys.Send("{RIGHT}")
        'End If
    End Sub

    Private Sub grdSet_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles grdDept.KeyPress
        'If grdSet.CurrentCell.ColumnIndex = 2 Then
        '    e.KeyChar = GrdFirstCaps(e.KeyChar, grdSet.CurrentCell.Value)
        'End If
    End Sub
End Class