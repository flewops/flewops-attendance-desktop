Public Class frmMasDedu
    Dim Sb As Integer
    Dim TbDecutionDetl As DataTable
    Dim DtTbList As DataTable
    Dim DRow As DataRow
    Dim TmpCd As String

    Private Sub frmSetEarn_Deactivate(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Deactivate
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, False, False, False, False, False, False, False)
        Mode = ""
        MDI.ToolStripLabel1.Text = ""
        MDI.ToolStripLabel3.Text = ""
        MDI.MenuStrip.Visible = True
    End Sub


    Public Sub pprNew()
        Call Mdi_ToolBar_Ctrl(False, False, False, True, True, True, True, False, False, False, False, False)
        MDI.ToolStripLabel3.Text = "NEW"
        Call Grid_Coloum(grdDedu, True, False, 32, 32, "mode", "MODE", 50, "", 1)
        Call pprPlus()
    End Sub

    Public Sub pprModify()
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, True, True, False, False, False, False, False)
        MDI.ToolStripLabel3.Text = "MODIFICATION"
        Call Grid_Coloum(grdDedu, True, False, 32, 32, "mode", "MODE", 50, "", 1)
    End Sub

    Public Sub pprDelete()
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, True, True, False, False, False, False, False)
        MDI.ToolStripLabel3.Text = "DELETE"
        Call Grid_Coloum(grdDedu, True, True, 32, 32, "mode", "MODE", 50, "", 1)
    End Sub

    Public Sub pprFind()
        MDI.ToolStripLabel3.Text = "FIND"
        Call Grid_Coloum(grdDedu, True, False, 32, 32, "mode", "MODE", 50, "", 1)
    End Sub

    Public Sub pprMinus()
        For Each DRow As DataRow In TbDecutionDetl.Select
            If DRow("Sno") = grdDedu.Rows.Count And DRow("mode") = "ADD" Then
                DRow.Delete()
            End If
        Next
        TbDecutionDetl.AcceptChanges()
        grdDedu.Refresh()

    End Sub

    Public Sub pprPlus()
        For Each drow As DataRow In TbDecutionDetl.Rows
            If drow("mode") = "ADD" Or drow("mode") = "MOD" Then
                If IsDBNull(drow("VName")) Then drow("VName") = ""
                If drow("VName") = "" Then
                    Exit Sub
                End If
                If IsDBNull(drow("Abbvr")) Then drow("Abbvr") = ""
                If drow("Abbvr") = "" Then
                    Exit Sub
                End If
                If IsDBNull(drow("Ord")) Then drow("Ord") = 0
                If Val(drow("Ord")) = 0 Then
                    Exit Sub
                End If
                If IsDBNull(drow("Type")) Then drow("Type") = ""
                If drow("Type") = "" Then
                    Exit Sub
                End If
            End If
        Next
        If Mode = "ADD" Then
            DRow = TbDecutionDetl.NewRow
            DRow("Sno") = TbDecutionDetl.Rows.Count + 1
            DRow("Vcode") = ""
            DRow("VName") = ""
            DRow("Abbvr") = ""
            DRow("Ord") = TbDecutionDetl.Rows.Count + 1
            DRow("Type") = ""
            DRow("DT") = "D"
            DRow("mode") = "ADD"
            TbDecutionDetl.Rows.Add(DRow)
        End If

    End Sub

    Public Sub pprSave()
        If Mode = "ADD" Or Mode = "MOD" Then
            For Each drow As DataRow In TbDecutionDetl.Rows
                If drow("mode") = "ADD" Or drow("mode") = "MOD" Then
                    If IsDBNull(drow("VName")) Then drow("VName") = ""
                    If drow("VName") = "" Then
                        MsgBox("Enter the variable name")
                        Exit Sub
                    End If
                    If IsDBNull(drow("Abbvr")) Then drow("Abbvr") = ""
                    If drow("Abbvr") = "" Then
                        MsgBox("Enter the abbreviation")
                        Exit Sub
                    End If
                    If IsDBNull(drow("Ord")) Then drow("Ord") = ""
                    If Val(drow("Ord")) = 0 Then
                        MsgBox("Enter the order no.")
                        Exit Sub
                    End If
                    If IsDBNull(drow("Type")) Then drow("Type") = ""
                    If drow("Type") = "" Then
                        MsgBox("Select the type")
                        Exit Sub
                    End If
                End If
            Next
        End If
        If Mode = "ADD" Then

            TmpCd = ""
            gsSql = "select Max(cVarCode) from BbPAGen..PrVarMas where cVarType = 'D' "
            Dim gDataSetMax As New DataSet
            Call DataSet_Filling(gDataSetMax, gsSql)
            If gDataSetMax.Tables(0).Rows.Count > 0 Then
                TmpCd = gDataSetMax.Tables(0).Rows(0).Item(0).ToString.Trim
            End If
            'CODE GENERATE
            For Each drow As DataRow In TbDecutionDetl.Rows
                If drow("mode") = "ADD" Then
                    TmpCd = "D" & Strings.Right(("000" & (Val(Strings.Right(TmpCd, 3)) + 1)), 3)
                    drow("VCode") = Trim(TmpCd)
                End If
            Next
            Sb = 0
            For Each drow As DataRow In TbDecutionDetl.Rows
                If drow("mode") = "ADD" Then
                    drow("mode") = ""
                    gsSql = "insert into BbPAGen..PrVarMas(cVarCode, cVarName, cAbbrev, nSeqNo, bbonelig, bpfelig, besielig, cDeduType, " _
                            & "cEarnType, cVarType, nOutOff, bOtCalc, cSalOther) values('" & drow("VCode").ToString.ToUpper.Trim & "','" _
                            & Strings.Left(drow("VName").ToString.ToUpper.Trim, 20) & "','" & Strings.Left(drow("Abbvr").ToString.ToUpper.Trim, 8) & "'," _
                            & Val(drow("Ord")) & ",0,0,0,'" _
                            & drow("DT").ToString.Trim & "','N','D',0,0,'O')"
                    LineInsertAdapeter(gsSql)
                    Sb += 1
                End If
            Next
            If Sb > 0 Then Call MsgFlash("Record(s) Sussessfully Inserted", Me)
        ElseIf Mode = "MOD" Then
            For Each drow As DataRow In TbDecutionDetl.Rows
                If drow("mode") = "MOD" Then
                    gsSql = "update BbPAGen..PrVarMas set cVarName='" & Strings.Left(drow("VName").ToString.ToUpper.Trim, 20) _
                            & "',cAbbrev='" & Strings.Left(drow("Abbvr").ToString.ToUpper.Trim, 8) & "',nSeqNo=" & Val(drow("Ord")) _
                            & ",cDeduType='" & drow("DT").ToString.Trim & "' where cvarcode='" & drow("VCode").ToString.Trim & "'"
                    LineUpdateAdapeter(gsSql)
                    Sb += 1
                End If
            Next
            If Sb > 0 Then Call MsgFlash("Record(s) Sussessfully Updated", Me)
        ElseIf Mode = "DEL" Then
            For Each drow As DataRow In TbDecutionDetl.Rows
                If drow("mode") = "DEL" Then
                    gsSql = "delete from BbPAGen..PrVarMas  where cVarCode='" & drow("VCode").ToString.ToUpper.Trim & "'"
                    LineDeleteAdapeter(gsSql)
                    Sb += 1
                End If
            Next
            If Sb > 0 Then Call MsgFlash("Record(s) Sussessfully Deleted", Me)
        End If
    End Sub

    Public Sub pprReset()
        Call Mdi_ToolBar_Ctrl(True, True, True, False, False, False, True, False, False, False, False, False)
        Mode = ""
        MDI.ToolStripLabel3.Text = ""
        Call GridStruct()
        gsSql = "select * from BbPAGen..PrVarMas where cVarType = 'D' order by cvarcode"
        Dim gDataSetDedu As New DataSet
        Call DataSet_Filling(gDataSetDedu, gsSql)
        For Each dtRow As DataRow In gDataSetDedu.Tables(0).Rows
            DRow = TbDecutionDetl.NewRow
            DRow("Sno") = TbDecutionDetl.Rows.Count + 1
            DRow("Vcode") = dtRow("cvarcode")
            DRow("VName") = dtRow("cvarname")
            DRow("Abbvr") = dtRow("cabbrev")
            DRow("Ord") = dtRow("nseqno")
            Select Case dtRow("cdedutype")
                Case "A"
                    DRow("Type") = "PERCENTAGE"
                Case "B"
                    DRow("Type") = "ADVANCE"
                Case "C"
                    DRow("Type") = "BANK LOAN/INSURENCE"
                Case "D"
                    DRow("Type") = "FIXED"
                Case "E"
                    DRow("Type") = "CHANGEABLE"
            End Select
            DRow("DT") = dtRow("cdedutype")
            DRow("mode") = ""
            TbDecutionDetl.Rows.Add(DRow)
        Next
        Call Grid_Coloum(grdDedu, True, False, 32, 32, "mode", "MODE", 50, "", 1)
    End Sub

    Public Sub GridStruct()
        TbDecutionDetl = New DataTable("DeductionMas")
        TbDecutionDetl.Columns.Add(New DataColumn("SNo", GetType(Single)))
        TbDecutionDetl.Columns.Add(New DataColumn("VCode", GetType(String)))
        TbDecutionDetl.Columns.Add(New DataColumn("VName", GetType(String)))
        TbDecutionDetl.Columns.Add(New DataColumn("mode", GetType(String)))
        TbDecutionDetl.Columns.Add(New DataColumn("Abbvr", GetType(String)))
        TbDecutionDetl.Columns.Add(New DataColumn("Ord", GetType(Single)))
        TbDecutionDetl.Columns.Add(New DataColumn("Type", GetType(String)))
        TbDecutionDetl.Columns.Add(New DataColumn("DT", GetType(String)))
        grdDedu.DataSource = TbDecutionDetl
        grdDedu.Refresh()

        Call Grid_Coloum(grdDedu, True, True, 32, 32, "SNo", "SNo", 60)
        Call Grid_Coloum(grdDedu, True, False, 16, 16, "VCode", "VCode", 100)
        Call Grid_Coloum(grdDedu, True, True, 16, 16, "VName", "Deduction Head", 200)
        Call Grid_Coloum(grdDedu, True, False, 16, 16, "mode", "mode", 50)
        Call Grid_Coloum(grdDedu, True, True, 16, 16, "Abbvr", "Abbreviation", 90)
        Call Grid_Coloum(grdDedu, True, False, 32, 32, "Ord", "Order", 50)
        Call Grid_Coloum(grdDedu, True, True, 16, 16, "Type", "Dedu Type", 200)
        Call Grid_Coloum(grdDedu, True, False, 16, 16, "DT", "DT", 100)
    End Sub

    Private Sub frmSetEarn_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Me.MdiParent = MDI
        Me.Dock = DockStyle.Fill
        MDI.ToolStripLabel1.Text = "DEDUCTION HEADS"
        MDI.ToolStripLabel3.Text = ""
        MDI.MenuStrip.Visible = False
        Call Frm_Clear(Me)
        Call pprReset()
    End Sub


    Private Sub DGridBank_CellEndEdit(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles grdDedu.CellEndEdit
        If grdDedu.CurrentCell.ColumnIndex = 2 Or grdDedu.CurrentCell.ColumnIndex = 4 Then 'CODE
            If grd_Data_Duplication(grdDedu, grdDedu.CurrentCell.ColumnIndex, grdDedu.CurrentCell.RowIndex, False) = True Then
                If grdDedu.CurrentCell.ColumnIndex = 2 Then
                    MsgBox("The DEDUCTION Name Already Enter ...")
                ElseIf grdDedu.CurrentCell.ColumnIndex = 4 Then
                    MsgBox("The DEDUCTION Abbrivation Already Enter ...")
                End If
                grdDedu.CurrentCell.Value = ""
                Exit Sub
            End If
        End If
    End Sub


    Private Sub DGridBank_CellEnter(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles grdDedu.CellEnter
        If Mode = "ADD" Then
            If grdDedu.CurrentRow.Cells(3).Value = "ADD" Then
                If grdDedu.CurrentCell.ColumnIndex >= 2 And grdDedu.CurrentCell.ColumnIndex <= 11 Then
                    If grdDedu.CurrentCell.ColumnIndex = 3 Or grdDedu.CurrentCell.ColumnIndex = 6 Then
                        grdDedu.CurrentCell.ReadOnly = True
                    Else
                        grdDedu.CurrentCell.ReadOnly = False
                    End If
                Else
                    grdDedu.CurrentCell.ReadOnly = True
                End If
            End If
        ElseIf Mode = "MOD" Then
            If grdDedu.CurrentCell.ColumnIndex >= 2 And grdDedu.CurrentCell.ColumnIndex <= 11 Then
                If grdDedu.CurrentCell.ColumnIndex = 3 Or grdDedu.CurrentCell.ColumnIndex = 6 Then
                    grdDedu.CurrentCell.ReadOnly = True
                Else
                    grdDedu.CurrentCell.ReadOnly = False
                End If
                grdDedu.CurrentRow.Cells(3).Value = "MOD"
            Else
                grdDedu.CurrentCell.ReadOnly = True
            End If
        ElseIf Mode = "DEL" Then
            If grdDedu.CurrentRow.Cells(3).Value = "DEL" Then
                grdDedu.CurrentRow.Cells(3).Value = ""
            Else
                If VarCode_Valid(grdDedu.CurrentRow.Cells("VCode").Value) Then
                    grdDedu.CurrentRow.Cells("mode").Value = ""
                    MessageBox.Show("The Deduction Head was used. Deletion Not Possible...")
                Else
                    grdDedu.CurrentRow.Cells("mode").Value = "DEL"
                End If
            End If
            '    End If
            'End If
        End If
    End Sub

    Private Function VarCode_Valid(ByVal VarVarCd As String) As Boolean
        gsSql = "select distinct cVarCode from BbPAGen..PrEarnDedu where cVarCode = '" & VarVarCd & "' union select distinct cVarCode from BbPAGen..PrDeduPer " _
                & "where cVarCode = '" & VarVarCd & "' union select distinct cDeduCode from BbPayroll..PrPayDedu where cDeduCode = '" & VarVarCd & "'"
        Dim gDataSetVarCd As New DataSet
        Call DataSet_Filling(gDataSetVarCd, gsSql)
        If gDataSetVarCd.Tables(0).Rows.Count > 0 Then
            VarCode_Valid = True
        Else
            VarCode_Valid = False
        End If
    End Function


    Private Sub DGridBank_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles grdDedu.KeyDown
        If e.KeyCode = Keys.Enter Then
            SendKeys.Send("{RIGHT}")
        End If
    End Sub

    Private Sub DGridBank_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles grdDedu.KeyPress
        If grdDedu.CurrentCell.ColumnIndex = 5 Or grdDedu.CurrentCell.ColumnIndex = 10 Then
            e.KeyChar = Numeric_Only(e.KeyChar)
        ElseIf e.KeyChar = "'" Then
            e.KeyChar = ""
        End If
    End Sub

    Private Sub grdDedu_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles grdDedu.CellContentClick

    End Sub

    Private Sub PERCENTAGEToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PERCENTAGEToolStripMenuItem.Click
        If grdDedu.CurrentCell.ColumnIndex = 6 Then
            grdDedu.CurrentRow.Cells(6).Value = sender.text
            grdDedu.CurrentRow.Cells(7).Value = "A"
        End If
    End Sub

    Private Sub ADVANCEToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ADVANCEToolStripMenuItem.Click
        If grdDedu.CurrentCell.ColumnIndex = 6 Then
            grdDedu.CurrentRow.Cells(6).Value = sender.text
            grdDedu.CurrentRow.Cells(7).Value = "B"
        End If
    End Sub

    Private Sub BANKLOANINSURENCEToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BANKLOANINSURENCEToolStripMenuItem.Click
        If grdDedu.CurrentCell.ColumnIndex = 6 Then
            grdDedu.CurrentRow.Cells(6).Value = sender.text
            grdDedu.CurrentRow.Cells(7).Value = "C"
        End If
    End Sub

    Private Sub FIXEDToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles FIXEDToolStripMenuItem.Click
        If grdDedu.CurrentCell.ColumnIndex = 6 Then
            grdDedu.CurrentRow.Cells(6).Value = sender.text
            grdDedu.CurrentRow.Cells(7).Value = "D"
        End If
    End Sub

    Private Sub CHANGEABLEToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CHANGEABLEToolStripMenuItem.Click
        If grdDedu.CurrentCell.ColumnIndex = 6 Then
            grdDedu.CurrentRow.Cells(6).Value = sender.text
            grdDedu.CurrentRow.Cells(7).Value = "E"
        End If
    End Sub

    Private Sub grdDedu_CellMouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellMouseEventArgs) Handles grdDedu.CellMouseClick
        If e.Button = Windows.Forms.MouseButtons.Left Then
            grdDedu.ContextMenuStrip = Nothing
            If (Mode = "ADD" Or Mode = "MOD") And grdDedu.CurrentRow.Cells(0).Value > 2 Then
                If e.ColumnIndex = 6 Then
                    grdDedu.ContextMenuStrip = ContextMenuStrip1
                End If
            End If
        End If
    End Sub
End Class