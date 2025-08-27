Public Class frmMasEarn
    Dim Sb As Integer
    Dim TbEarningDetl As DataTable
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
        Call Grid_Coloum(grdEarn, True, False, 32, 32, "mode", "MODE", 50, "", 1)
        Call pprPlus()
    End Sub

    Public Sub pprModify()
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, True, True, False, False, False, False, False)
        MDI.ToolStripLabel3.Text = "MODIFICATION"
        Call Grid_Coloum(grdEarn, True, False, 32, 32, "mode", "MODE", 50, "", 1)
    End Sub

    Public Sub pprDelete()
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, True, True, False, False, False, False, False)
        MDI.ToolStripLabel3.Text = "DELETE"
        Call Grid_Coloum(grdEarn, True, True, 32, 32, "mode", "MODE", 50, "", 1)
    End Sub

    Public Sub pprFind()
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, False, True, False, False, False, False, False)
        MDI.ToolStripLabel3.Text = "FIND"
        Call Grid_Coloum(grdEarn, True, False, 32, 32, "mode", "MODE", 50, "", 1)
    End Sub

    Public Sub pprMinus()
        For Each DRow As DataRow In TbEarningDetl.Select
            If DRow("Sno") = grdEarn.Rows.Count And DRow("mode") = "ADD" Then
                DRow.Delete()
            End If
        Next
        TbEarningDetl.AcceptChanges()
        grdEarn.Refresh()
    End Sub

    Public Sub pprPlus()
        For Each drow As DataRow In TbEarningDetl.Rows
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
                If IsDBNull(drow("ET")) Then drow("ET") = ""
                If drow("ET") = "E" Then
                    If IsDBNull(drow("OutOff")) Then drow("OutOff") = 0
                    If Val(drow("OutOff")) = 0 Then
                        Exit Sub
                    End If
                End If
            End If
        Next
        If Mode = "ADD" Then
            DRow = TbEarningDetl.NewRow
            DRow("Sno") = TbEarningDetl.Rows.Count + 1
            DRow("Vcode") = ""
            DRow("VName") = ""
            DRow("Abbvr") = ""
            DRow("Ord") = TbEarningDetl.Rows.Count + 1
            DRow("Type") = ""
            DRow("Bon") = False
            DRow("PF") = False
            DRow("ESI") = False
            DRow("OutOff") = 0
            DRow("OT") = False
            DRow("ET") = "E"
            DRow("SalOth") = ""
            DRow("mode") = "ADD"
            TbEarningDetl.Rows.Add(DRow)
        End If

    End Sub

    Public Sub pprSave()
        If Mode = "ADD" Or Mode = "MOD" Then
            For Each drow As DataRow In TbEarningDetl.Rows
                If drow("mode") = "ADD" Or drow("mode") = "MOD" Then
                    If IsDBNull(drow("VName")) Then drow("VName") = ""
                    If drow("VName") = "" Then
                        MsgBox("Enter the Earning Head")
                        Exit Sub
                    End If
                    If IsDBNull(drow("Abbvr")) Then drow("Abbvr") = ""
                    If drow("Abbvr") = "" Then
                        MsgBox("Enter the abbreviation")
                        Exit Sub
                    End If
                    If IsDBNull(drow("Ord")) Then drow("Ord") = 0
                    'If Val(drow("Ord")) = 0 Then
                    '    MsgBox("Enter the order no.")
                    '    Exit Sub
                    'End If
                    If IsDBNull(drow("Type")) Then drow("Type") = ""
                    If drow("Type") = "" Then
                        MsgBox("Select the type")
                        Exit Sub
                    End If
                    If grdEarn.CurrentRow.Cells("ET").Value = "E" Then
                        If IsDBNull(drow("OutOff")) Then drow("OutOff") = ""
                        If Val(drow("OutOff")) = 0 Then
                            MsgBox("Enter the out off %")
                            Exit Sub
                        End If
                    End If
                End If
            Next
        End If
        If Mode = "ADD" Then
            TmpCd = ""
            gsSql = "select isnull(Max(cVarCode),'') from BbPAGen..PrVarMas where cVarType = 'E' "
            Dim gDataSetMax As New DataSet
            Call DataSet_Filling(gDataSetMax, gsSql)
            If gDataSetMax.Tables(0).Rows.Count > 0 Then
                TmpCd = gDataSetMax.Tables(0).Rows(0).Item(0).ToString.Trim
            End If
            'CODE GENERATE
            For Each drow As DataRow In TbEarningDetl.Rows
                If drow("mode") = "ADD" Then
                    TmpCd = "E" & Strings.Right(("000" & (Val(Strings.Right(TmpCd, 3)) + 1)), 3)
                    drow("VCode") = TmpCd.Trim
                End If
            Next
            Sb = 0
            For Each drow As DataRow In TbEarningDetl.Rows
                If drow("mode") = "ADD" Then
                    drow("mode") = ""
                    gsSql = "insert into BbPAGen..PrVarMas(cVarCode, cVarName, cAbbrev, nSeqNo, bbonelig, bpfelig, besielig, cDeduType, " _
                            & "cEarnType, cVarType, nOutOff, bOtCalc, cSalOther) values('" & Trim(drow("VCode").ToString.ToUpper.Trim) & "','" _
                            & Strings.Left(drow("VName").ToString.ToUpper.Trim, 20) & "','" & Strings.Left(drow("Abbvr").ToString.ToUpper.Trim, 8) & "'," _
                            & Val(drow("Ord").ToString) & "," & IIf(drow("Bon") = True, 1, 0) & "," & IIf(drow("PF") = True, 1, 0) & "," _
                            & IIf(drow("ESI") = True, 1, 0) & ",'N','" & Trim(drow("ET").ToString) & "','E'," & Val(drow("OutOff").ToString) & "," _
                            & IIf(drow("OT") = True, 1, 0) & ",'" & Strings.Left(drow("SalOth").ToString.Trim, 1) & "') "
                    LineInsertAdapeter(gsSql)
                    Sb += 1
                End If
            Next
            If Sb > 0 Then MsgFlash("Record Successfully Inserted", Me)
        ElseIf Mode = "MOD" Then
            For Each drow As DataRow In TbEarningDetl.Rows
                If drow("mode") = "MOD" Then
                    gsSql = "update BbPAGen..PrVarMas set cVarName='" & Strings.Left(drow("VName").ToString.ToUpper.Trim, 20) _
                            & "', cAbbrev='" & Strings.Left(drow("Abbvr").ToString.ToUpper.Trim, 8) _
                            & "', nSeqNo=" & Val(drow("Ord").ToString) & ", bbonelig=" & IIf(drow("Bon") = True, 1, 0) _
                            & ", bpfelig=" & IIf(drow("PF") = True, 1, 0) & ", besielig=" & IIf(drow("ESI") = True, 1, 0) _
                            & ", cEarnType='" & drow("ET").ToString.Trim & "', cSalOther='" & Strings.Left(drow("SalOth").ToString.Trim, 1) _
                            & "', nOutOff=" & Val(drow("OutOff").ToString) & ", bOtCalc=" & IIf(drow("OT") = True, 1, 0) _
                            & " where cvarcode='" & drow("VCode").ToString.Trim & "'"
                    LineUpdateAdapeter(gsSql)
                    Sb += 1
                End If
            Next
            If Sb > 0 Then MsgFlash("Record Successfully Updated", Me)
        ElseIf Mode = "DEL" Then
            For Each drow As DataRow In TbEarningDetl.Rows
                If drow("mode") = "DEL" Then
                    gsSql = "delete from BbPAGen..PrVarMas  where cVarCode='" & Trim(drow("VCode")) & "'"
                    LineDeleteAdapeter(gsSql)
                    Sb += 1
                End If
            Next
            If Sb > 0 Then MsgFlash("Record Successfully Deleted", Me)
        End If
        'Call pprReset()
    End Sub

    Public Sub pprReset()
        Call Mdi_ToolBar_Ctrl(True, True, True, False, False, False, True, False, False, False, False, False)
        Mode = ""
        Call GridStruct()
        MDI.ToolStripLabel3.Text = ""
        gsSql = "select * from BbPAGen..PrVarMas where cVarType = 'E' order by cvarcode"
        Dim gDataSetEarn As New DataSet
        Call DataSet_Filling(gDataSetEarn, gsSql)
        For Each dtRow As DataRow In gDataSetEarn.Tables(0).Rows
            DRow = TbEarningDetl.NewRow
            DRow("Sno") = TbEarningDetl.Rows.Count + 1
            DRow("Vcode") = dtRow("cvarcode")
            DRow("VName") = dtRow("cvarname")
            DRow("Abbvr") = dtRow("cabbrev")
            DRow("Ord") = dtRow("nseqno")
            Select Case dtRow("cearntype")
                Case "A"
                    DRow("Type") = "ATTENDANCE BASED"
                Case "B"
                    DRow("Type") = "FULL /FIXED"
                Case "C"
                    DRow("Type") = "BOOSTER PERCENTAGE"
                Case "D"
                    DRow("Type") = "CHANGEABLE"
                Case "E"
                    DRow("Type") = "PERFOMANCE PERCENTAGE"
            End Select
            DRow("Bon") = dtRow("bbonelig")
            DRow("PF") = dtRow("bpfelig")
            DRow("ESI") = dtRow("besielig")
            DRow("OutOff") = dtRow("noutoff")
            DRow("OT") = dtRow("botcalc")
            DRow("ET") = dtRow("cearntype")
            If dtRow("cSalOther") = "S" Then
                DRow("SalOth") = "SALARY"
            Else
                DRow("SalOth") = "OTHERS"
            End If
            DRow("mode") = ""
            TbEarningDetl.Rows.Add(DRow)
            Call Grid_Coloum(grdEarn, True, False, 32, 32, "mode", "MODE", 50, "", 1)
        Next
    End Sub

    Public Sub GridStruct()
        TbEarningDetl = New DataTable("EarningHeadMas")
        TbEarningDetl.Columns.Add(New DataColumn("SNo", GetType(Single)))
        TbEarningDetl.Columns.Add(New DataColumn("VCode", GetType(String)))
        TbEarningDetl.Columns.Add(New DataColumn("VName", GetType(String)))
        TbEarningDetl.Columns.Add(New DataColumn("mode", GetType(String)))
        TbEarningDetl.Columns.Add(New DataColumn("Abbvr", GetType(String)))
        TbEarningDetl.Columns.Add(New DataColumn("Ord", GetType(Single)))
        TbEarningDetl.Columns.Add(New DataColumn("Type", GetType(String)))
        TbEarningDetl.Columns.Add(New DataColumn("Bon", GetType(Boolean)))
        TbEarningDetl.Columns.Add(New DataColumn("PF", GetType(Boolean)))
        TbEarningDetl.Columns.Add(New DataColumn("ESI", GetType(Boolean)))
        TbEarningDetl.Columns.Add(New DataColumn("OutOff", GetType(Double)))
        TbEarningDetl.Columns.Add(New DataColumn("OT", GetType(Boolean)))
        TbEarningDetl.Columns.Add(New DataColumn("ET", GetType(String)))
        TbEarningDetl.Columns.Add(New DataColumn("SalOth", GetType(String)))
        grdEarn.DataSource = TbEarningDetl
        grdEarn.Refresh()

        Call Grid_Coloum(grdEarn, True, True, 32, 32, "SNo", "S.No.", 50, "", 1)
        Call Grid_Coloum(grdEarn, True, False, 32, 32, "VCode", "Code", 0, "", 1)
        Call Grid_Coloum(grdEarn, True, True, 32, 16, "VName", "Earning Head", 180, "", 1)
        Call Grid_Coloum(grdEarn, True, False, 32, 32, "mode", "MODE", 50, "", 1)
        Call Grid_Coloum(grdEarn, True, True, 32, 32, "Abbvr", "Abbr.", 80, "", 1)
        Call Grid_Coloum(grdEarn, True, False, 32, 32, "Ord", "Order", 0, "", 1)
        Call Grid_Coloum(grdEarn, True, True, 32, 16, "Type", "Earn Type", 150, "", 1)
        Call Grid_Coloum(grdEarn, True, True, 32, 32, "Bon", "Bonus", 50, "", 1)
        Call Grid_Coloum(grdEarn, True, True, 32, 32, "PF", "PF", 50, "", 1)
        Call Grid_Coloum(grdEarn, True, True, 32, 32, "ESI", "ESI", 50, "", 1)
        Call Grid_Coloum(grdEarn, True, True, 32, 32, "OutOff", "Out Off", 50, "", 1)
        Call Grid_Coloum(grdEarn, True, True, 32, 32, "OT", "OT", 50, "", 1)
        Call Grid_Coloum(grdEarn, True, False, 32, 32, "ET", "", 0, "", 1)
        Call Grid_Coloum(grdEarn, True, True, 32, 16, "SalOth", "Calculate", 80, "", 1)


    End Sub

    Private Sub frmSetEarn_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Me.MdiParent = MDI
        Me.Dock = DockStyle.Fill
        MDI.ToolStripLabel1.Text = "EARNING HEADS"
        MDI.ToolStripLabel3.Text = ""
        MDI.MenuStrip.Visible = False
        Call Frm_Clear(Me)
        Call pprReset()
    End Sub


    Private Sub DGridBank_CellEndEdit(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles grdEarn.CellEndEdit
        If grdEarn.CurrentCell.ColumnIndex = 2 Or grdEarn.CurrentCell.ColumnIndex = 4 Then 'CODE
            If grd_Data_Duplication(grdEarn, grdEarn.CurrentCell.ColumnIndex, grdEarn.CurrentCell.RowIndex, False) = True Then
                If grdEarn.CurrentCell.ColumnIndex = 2 Then
                    MsgBox("The Earning Name Already Enter ...")
                ElseIf grdEarn.CurrentCell.ColumnIndex = 4 Then
                    MsgBox("The Earning Abbrivation Already Enter ...")
                End If
                grdEarn.CurrentCell.Value = ""
                Exit Sub
            End If
            'ElseIf grdEarn.CurrentCell.ColumnIndex = 5 Then
            '    If grd_Data_Duplication(grdEarn, grdEarn.CurrentCell.ColumnIndex, grdEarn.CurrentCell.RowIndex, True) = True Then
            '        If grdEarn.CurrentCell.ColumnIndex = 5 Then
            '            MsgBox("The Order No Already Enter ...")
            '        End If
            '        grdEarn.CurrentCell.Value = 0
            '        Exit Sub
            '    End If
        End If
    End Sub


    Private Sub DGridBank_CellEnter(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles grdEarn.CellEnter
        If Mode = "ADD" Then
            If grdEarn.CurrentRow.Cells("mode").Value = "ADD" Then
                If grdEarn.CurrentCell.ColumnIndex >= 2 And grdEarn.CurrentCell.ColumnIndex <= 11 Then
                    If grdEarn.CurrentCell.ColumnIndex = 3 Or grdEarn.CurrentCell.ColumnIndex = 6 Or grdEarn.CurrentCell.ColumnIndex = 13 Then
                        grdEarn.CurrentCell.ReadOnly = True
                    Else
                        grdEarn.CurrentCell.ReadOnly = False
                    End If
                    If grdEarn.CurrentRow.Cells("ET").Value = "E" And grdEarn.CurrentCell.ColumnIndex = 10 Then
                        grdEarn.CurrentCell.ReadOnly = False
                    ElseIf grdEarn.CurrentRow.Cells("ET").Value <> "E" And grdEarn.CurrentCell.ColumnIndex = 10 Then
                        grdEarn.CurrentCell.ReadOnly = True
                    End If
                Else
                    grdEarn.CurrentCell.ReadOnly = True
                End If
            End If
        ElseIf Mode = "MOD" Then
            If grdEarn.CurrentCell.ColumnIndex >= 2 And grdEarn.CurrentCell.ColumnIndex <= 13 Then
                If grdEarn.CurrentCell.ColumnIndex = 3 Or grdEarn.CurrentCell.ColumnIndex = 6 Or grdEarn.CurrentCell.ColumnIndex = 13 Then
                    grdEarn.CurrentCell.ReadOnly = True
                Else
                    grdEarn.CurrentCell.ReadOnly = False
                End If
                If grdEarn.CurrentRow.Cells("ET").Value = "E" And grdEarn.CurrentCell.ColumnIndex = 10 Then
                    grdEarn.CurrentCell.ReadOnly = False
                ElseIf grdEarn.CurrentRow.Cells("ET").Value <> "E" And grdEarn.CurrentCell.ColumnIndex = 10 Then
                    grdEarn.CurrentCell.ReadOnly = True
                End If
                grdEarn.CurrentRow.Cells("mode").Value = "MOD"
            Else
                grdEarn.CurrentCell.ReadOnly = True
            End If
        ElseIf Mode = "DEL" Then
            If grdEarn.CurrentRow.Cells("mode").Value = "DEL" Then
                grdEarn.CurrentRow.Cells("mode").Value = ""
            Else
                If VarCode_Valid(grdEarn.CurrentRow.Cells("VCode").Value) Then
                    grdEarn.CurrentRow.Cells("mode").Value = ""
                    MessageBox.Show("The Earning Head was used. Deletion Not Possible...")
                Else
                    grdEarn.CurrentRow.Cells("mode").Value = "DEL"
                End If
            End If
        End If
    End Sub

    Private Function VarCode_Valid(ByVal VarVarCd As String) As Boolean
        gsSql = "select distinct cVarCode from BbPAGen..PrEarnDedu where cVarCode = '" & VarVarCd & "' union select distinct cVarCode from BbPAGen..PrEarnPer " _
                & "where cVarCode = '" & VarVarCd & "' union select distinct cEarnCode from BbPayroll..PrPayEarn where cEarnCode = '" & VarVarCd & "'"
        Dim gDataSetVarCd As New DataSet
        Call DataSet_Filling(gDataSetVarCd, gsSql)
        If gDataSetVarCd.Tables(0).Rows.Count > 0 Then
            VarCode_Valid = True
        Else
            VarCode_Valid = False
        End If
    End Function

    Private Sub grdEarn_CellMouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellMouseEventArgs) Handles grdEarn.CellMouseClick
        If e.Button = Windows.Forms.MouseButtons.Left Then
            grdEarn.ContextMenuStrip = Nothing
            If (Mode = "ADD" Or Mode = "MOD") And grdEarn.CurrentRow.Cells("SNo").Value > 2 Then
                If e.ColumnIndex = 6 Then
                    grdEarn.ContextMenuStrip = ContextMenuStrip1
                ElseIf e.ColumnIndex = 13 Then
                    grdEarn.ContextMenuStrip = ContextMenuStrip2
                End If
            End If
        End If
    End Sub

    Private Sub DGridBank_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles grdEarn.KeyDown
        If e.KeyCode = Keys.Enter Then
            SendKeys.Send("{RIGHT}")
        End If
    End Sub

    Private Sub DGridBank_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles grdEarn.KeyPress
        If grdEarn.CurrentCell.ColumnIndex = 5 Or grdEarn.CurrentCell.ColumnIndex = 10 Then
            e.KeyChar = Numeric_Only(e.KeyChar)
        ElseIf e.KeyChar = "'" Then
            e.KeyChar = ""
        End If
    End Sub


    Private Sub ATTENDANCEBASEDToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ATTENDANCEBASEDToolStripMenuItem.Click
        If grdEarn.CurrentCell.ColumnIndex = 6 Then
            grdEarn.CurrentRow.Cells("Type").Value = sender.text
            grdEarn.CurrentRow.Cells("ET").Value = "A"
        End If
    End Sub

    Private Sub FULLFIXEDToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles FULLFIXEDToolStripMenuItem.Click
        If grdEarn.CurrentCell.ColumnIndex = 6 Then
            grdEarn.CurrentRow.Cells("Type").Value = sender.text
            grdEarn.CurrentRow.Cells("ET").Value = "B"
        End If
    End Sub

    Private Sub BOOSTERPERCENTAGEToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BOOSTERPERCENTAGEToolStripMenuItem.Click
        If grdEarn.CurrentCell.ColumnIndex = 6 Then
            grdEarn.CurrentRow.Cells("Type").Value = sender.text
            grdEarn.CurrentRow.Cells("ET").Value = "C"
        End If
    End Sub

    Private Sub CHANGEABLEToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CHANGEABLEToolStripMenuItem.Click
        If grdEarn.CurrentCell.ColumnIndex = 6 Then
            grdEarn.CurrentRow.Cells("Type").Value = sender.text
            grdEarn.CurrentRow.Cells("ET").Value = "D"
        End If
    End Sub

    Private Sub PERFOMANCEPERCENTAGEToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PERFOMANCEPERCENTAGEToolStripMenuItem.Click
        If grdEarn.CurrentCell.ColumnIndex = 6 Then
            grdEarn.CurrentRow.Cells("Type").Value = sender.text
            grdEarn.CurrentRow.Cells("ET").Value = "E"
        End If
    End Sub

    Private Sub SALARYToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SALARYToolStripMenuItem.Click
        If grdEarn.CurrentCell.ColumnIndex = 13 Then
            grdEarn.CurrentRow.Cells("SalOth").Value = sender.text
        End If
    End Sub

    Private Sub OTHERSToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OTHERSToolStripMenuItem.Click
        If grdEarn.CurrentCell.ColumnIndex = 13 Then
            grdEarn.CurrentRow.Cells("SalOth").Value = sender.text
        End If
    End Sub
End Class