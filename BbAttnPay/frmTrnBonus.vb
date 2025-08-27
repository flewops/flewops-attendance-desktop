Public Class frmTrnBonus
    Dim Sb As Integer
    Dim TbBonusDetl As DataTable
    Dim TbEmplDetl As DataTable
    Dim DRow As DataRow
    Dim BankCd As String

    Private Sub frmSetupBank_Deactivate(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Deactivate
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, False, False, False, False, False, False, False)
        Mode = ""
        MDI.ToolStripLabel1.Text = ""
        MDI.ToolStripLabel3.Text = ""
        MDI.MenuStrip.Visible = True
    End Sub

    Public Sub pprNew()
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, False, True, False, False, False, False, False)
        MDI.ToolStripLabel3.Text = "NEW"
    End Sub

    Public Sub pprModify()
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, False, True, False, False, False, False, False)
        MDI.ToolStripLabel3.Text = "MODIFICATION"
    End Sub

    Public Sub pprDelete()
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, False, True, False, False, False, False, False)
        MDI.ToolStripLabel3.Text = "DELETE"
    End Sub

    Public Sub pprFind()
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, False, True, False, False, False, False, False)
        MDI.ToolStripLabel3.Text = "FIND"
    End Sub

    Public Sub pprMinus()
        For Each DRow As DataRow In TbBonusDetl.Select
            If DRow("Sno") = grdBonus.Rows.Count And DRow("mode") = "ADD" Then
                DRow.Delete()
            End If
        Next
        TbBonusDetl.AcceptChanges()
        grdBonus.Refresh()
    End Sub

    Public Sub pprPlus()
        'If Mode = "ADD" Then
        '    DRow = TbBonusDetl.NewRow
        '    DRow("Sno") = TbBonusDetl.Rows.Count + 1
        '    DRow("Bcode") = ""
        '    DRow("BName") = ""
        '    DRow("Abbvr") = ""
        '    DRow("mode") = "ADD"
        '    TbBonusDetl.Rows.Add(DRow)
        '    Me.grdBonus.CurrentCell = Me.grdBonus.Rows(grdBonus.Rows.Count - 1).Cells("BName")
        'End If
    End Sub

    Public Sub pprSave()
        If Mode = "ADD" Or Mode = "MOD" Then
            For Each drow As DataRow In TbBonusDetl.Rows
                If drow("mode") = "ADD" Or drow("mode") = "MOD" Then

                    If IsDBNull(drow("BName")) Then drow("BName") = ""
                    If drow("BName") = "" Then
                        MessageBox.Show("Enter the BankName...")
                        Exit Sub
                    End If

                    If IsDBNull(drow("Abbvr")) Then drow("Abbvr") = ""
                    If drow("Abbvr") = "" Then
                        MessageBox.Show("Enter the Abbrevation...")
                        Exit Sub
                    End If

                End If
            Next
        End If
        If Mode = "ADD" Then
            BankCd = ""
            gsSql = "select isnull(max(cBankCode),'') from BbPAGen..PrBankMas "
            Dim gDataSetMax As New DataSet
            Call DataSet_Filling(gDataSetMax, gsSql)
            If gDataSetMax.Tables(0).Rows.Count > 0 Then
                BankCd = gDataSetMax.Tables(0).Rows(0).Item(0).ToString.Trim
            End If
            For Each drow As DataRow In TbBonusDetl.Rows
                If drow("mode") = "ADD" Then
                    BankCd = Next_Code(BankCd, 2)
                    gsSql = "insert into BbPAGen..PrBankMas (cBankCode,cBankName,cBankAbbr)values('" & BankCd.Trim & "','" _
                            & Strings.Left(drow("BName").ToString.ToUpper.Trim, 30) & "','" & Strings.Left(drow("Abbvr").ToString.ToUpper.Trim, 10) & "')"
                    LineInsertAdapeter(gsSql)
                End If
            Next
            Call MsgFlash("Record Successfully Inserted....", Me)
        ElseIf Mode = "MOD" Then
            For Each drow As DataRow In TbBonusDetl.Rows
                If drow("mode") = "MOD" Then
                    gsSql = "update BbPAGen..PrBankMas  set cBankName = '" & Strings.Left(drow("BName").ToString.ToUpper.Trim, 30) & "' ," _
                            & "cBankAbbr='" & Strings.Left(drow("Abbvr").ToString.ToUpper.Trim, 10) _
                            & "' where cBankCode='" & drow("Bcode").ToString.ToUpper.Trim & "'"
                    LineUpdateAdapeter(gsSql)
                End If
            Next
            Call MsgFlash("Record Successfully Modified....", Me)
        ElseIf Mode = "DEL" Then
            Sb = 0
            For Each drow As DataRow In TbBonusDetl.Select
                If drow("mode") = "DEL" Then
                    gsSql = "delete from BbPAGen..PrBankMas  where cBankCode = '" & drow("Bcode").ToString.ToUpper.Trim & "'"
                    LineDeleteAdapeter(gsSql)
                    Sb = Sb + 1
                End If
            Next
            If Sb <> 0 Then Call MsgFlash("Record Successfully Deleted....", Me)
        End If

    End Sub

    Public Sub pprReset()
        Call Mdi_ToolBar_Ctrl(True, True, True, False, False, False, True, False, False, False, False, False)
        TbBonusDetl.Clear()
        MDI.ToolStripLabel3.Text = ""
        grdBonus.Refresh()
        'gsSql = "select * from BbPAGen..PrBankMas order by cBankName"
        'Dim gDataSetBank As New DataSet
        'Call DataSet_Filling(gDataSetBank, gsSql)
        'For Each dtRow As DataRow In gDataSetBank.Tables(0).Rows
        '    DRow = TbBonusDetl.NewRow
        '    DRow("Sno") = TbBonusDetl.Rows.Count + 1
        '    DRow("Bcode") = dtRow("cBankCode")
        '    DRow("BName") = dtRow("cBankName")
        '    DRow("Abbvr") = dtRow("cBankAbbr")
        '    DRow("mode") = ""
        '    TbBonusDetl.Rows.Add(DRow)
        'Next
    End Sub

    Public Sub GridStruct()
        'EMPLOYEE
        TbEmplDetl = New DataTable()
        TbEmplDetl.Columns.Add(New DataColumn("EmSelect", GetType(Boolean)))
        TbEmplDetl.Columns.Add(New DataColumn("EmEnroll", GetType(Single)))
        TbEmplDetl.Columns.Add(New DataColumn("EmEmpName", GetType(String)))
        TbEmplDetl.Columns.Add(New DataColumn("EmBranName", GetType(String)))
        TbEmplDetl.Columns.Add(New DataColumn("EmDeptName", GetType(String)))
        TbEmplDetl.Columns.Add(New DataColumn("EmCatgName", GetType(String)))
        grdEmployee.DataSource = TbEmplDetl
        grdEmployee.Refresh()

        Call Grid_Coloum(grdEmployee, False, True, 32, 32, "EmSelect", "Select", 60, "", 1)
        Call Grid_Coloum(grdEmployee, True, True, 32, 64, "EmEnroll", "Enroll No.", 100, "", 1)
        Call Grid_Coloum(grdEmployee, True, True, 16, 16, "EmEmpName", "Employee Name", 300, "", 1)
        Call Grid_Coloum(grdEmployee, True, True, 16, 16, "EmBranName", "Branch", 300, "", 1)
        Call Grid_Coloum(grdEmployee, True, False, 16, 16, "EmDeptName", "Department", 300, "", 1)
        Call Grid_Coloum(grdEmployee, True, True, 16, 16, "EmCatgName", "Category", 300, "", 1)

        'BONUS
        TbBonusDetl = New DataTable()
        TbBonusDetl.Columns.Add(New DataColumn("BnEnroll", GetType(Single)))
        TbBonusDetl.Columns.Add(New DataColumn("BnEmpName", GetType(String)))
        TbBonusDetl.Columns.Add(New DataColumn("BnBranName", GetType(String)))
        TbBonusDetl.Columns.Add(New DataColumn("BnDeptName", GetType(String)))
        TbBonusDetl.Columns.Add(New DataColumn("BnCatgName", GetType(String)))
        TbBonusDetl.Columns.Add(New DataColumn("BnRateFix", GetType(String)))
        TbBonusDetl.Columns.Add(New DataColumn("BnBonBase01", GetType(Single)))
        TbBonusDetl.Columns.Add(New DataColumn("BnBonEarn01", GetType(Single)))
        TbBonusDetl.Columns.Add(New DataColumn("BnBonBase02", GetType(Single)))
        TbBonusDetl.Columns.Add(New DataColumn("BnBonEarn02", GetType(Single)))
        TbBonusDetl.Columns.Add(New DataColumn("BnBonBase03", GetType(Single)))
        TbBonusDetl.Columns.Add(New DataColumn("BnBonEarn03", GetType(Single)))
        TbBonusDetl.Columns.Add(New DataColumn("BnBonBase04", GetType(Single)))
        TbBonusDetl.Columns.Add(New DataColumn("BnBonEarn04", GetType(Single)))
        TbBonusDetl.Columns.Add(New DataColumn("BnBonBase05", GetType(Single)))
        TbBonusDetl.Columns.Add(New DataColumn("BnBonEarn05", GetType(Single)))
        TbBonusDetl.Columns.Add(New DataColumn("BnBonBase06", GetType(Single)))
        TbBonusDetl.Columns.Add(New DataColumn("BnBonEarn06", GetType(Single)))
        TbBonusDetl.Columns.Add(New DataColumn("BnBonBase07", GetType(Single)))
        TbBonusDetl.Columns.Add(New DataColumn("BnBonEarn07", GetType(Single)))
        TbBonusDetl.Columns.Add(New DataColumn("BnBonBase08", GetType(Single)))
        TbBonusDetl.Columns.Add(New DataColumn("BnBonEarn08", GetType(Single)))
        TbBonusDetl.Columns.Add(New DataColumn("BnBonBase09", GetType(Single)))
        TbBonusDetl.Columns.Add(New DataColumn("BnBonEarn09", GetType(Single)))
        TbBonusDetl.Columns.Add(New DataColumn("BnBonBase10", GetType(Single)))
        TbBonusDetl.Columns.Add(New DataColumn("BnBonEarn10", GetType(Single)))
        TbBonusDetl.Columns.Add(New DataColumn("BnBonBase11", GetType(Single)))
        TbBonusDetl.Columns.Add(New DataColumn("BnBonEarn11", GetType(Single)))
        TbBonusDetl.Columns.Add(New DataColumn("BnBonBase12", GetType(Single)))
        TbBonusDetl.Columns.Add(New DataColumn("BnBonEarn12", GetType(Single)))
        TbBonusDetl.Columns.Add(New DataColumn("BnBonGross", GetType(Single)))
        TbBonusDetl.Columns.Add(New DataColumn("BnBonPer", GetType(Single)))
        TbBonusDetl.Columns.Add(New DataColumn("BnBonActual", GetType(Single)))
        TbBonusDetl.Columns.Add(New DataColumn("BnBonAdvBal", GetType(Single)))
        TbBonusDetl.Columns.Add(New DataColumn("BnBonDeduct", GetType(Single)))
        TbBonusDetl.Columns.Add(New DataColumn("BnBonNet", GetType(Single)))
        grdBonus.DataSource = TbBonusDetl
        grdBonus.Refresh()

        Call Grid_Coloum(grdBonus, True, True, 32, 64, "BnEnroll", "Enroll No.", 60, "", 1)
        Call Grid_Coloum(grdBonus, True, True, 16, 16, "BnEmpName", "Employee Name", 200, "", 1)
        Call Grid_Coloum(grdBonus, True, True, 16, 16, "BnBranName", "Branch", 120, "", 1)
        Call Grid_Coloum(grdBonus, True, False, 16, 16, "BnDeptName", "Department", 120, "", 1)
        Call Grid_Coloum(grdBonus, True, True, 16, 16, "BnCatgName", "Category", 120, "", 1)
        Call Grid_Coloum(grdBonus, True, True, 16, 16, "BnRateFix", "Rate Fix", 80, "#.00", 1)
        Call Grid_Coloum(grdBonus, True, True, 32, 64, "BnBonBase01", "", 80, "#.00", 1)
        Call Grid_Coloum(grdBonus, True, True, 32, 64, "BnBonEarn01", "", 80, "#.00", 1)
        Call Grid_Coloum(grdBonus, True, True, 32, 64, "BnBonBase02", "", 80, "#.00", 1)
        Call Grid_Coloum(grdBonus, True, True, 32, 64, "BnBonEarn02", "", 80, "#.00", 1)
        Call Grid_Coloum(grdBonus, True, True, 32, 64, "BnBonBase03", "", 80, "#.00", 1)
        Call Grid_Coloum(grdBonus, True, True, 32, 64, "BnBonEarn03", "", 80, "#.00", 1)
        Call Grid_Coloum(grdBonus, True, True, 32, 64, "BnBonBase04", "", 80, "#.00", 1)
        Call Grid_Coloum(grdBonus, True, True, 32, 64, "BnBonEarn04", "", 80, "#.00", 1)
        Call Grid_Coloum(grdBonus, True, True, 32, 64, "BnBonBase05", "", 80, "#.00", 1)
        Call Grid_Coloum(grdBonus, True, True, 32, 64, "BnBonEarn05", "", 80, "#.00", 1)
        Call Grid_Coloum(grdBonus, True, True, 32, 64, "BnBonBase06", "", 80, "#.00", 1)
        Call Grid_Coloum(grdBonus, True, True, 32, 64, "BnBonEarn06", "", 80, "#.00", 1)
        Call Grid_Coloum(grdBonus, True, True, 32, 64, "BnBonBase07", "", 80, "#.00", 1)
        Call Grid_Coloum(grdBonus, True, True, 32, 64, "BnBonEarn07", "", 80, "#.00", 1)
        Call Grid_Coloum(grdBonus, True, True, 32, 64, "BnBonBase08", "", 80, "#.00", 1)
        Call Grid_Coloum(grdBonus, True, True, 32, 64, "BnBonEarn08", "", 80, "#.00", 1)
        Call Grid_Coloum(grdBonus, True, True, 32, 64, "BnBonBase09", "", 80, "#.00", 1)
        Call Grid_Coloum(grdBonus, True, True, 32, 64, "BnBonEarn09", "", 80, "#.00", 1)
        Call Grid_Coloum(grdBonus, True, True, 32, 64, "BnBonBase10", "", 80, "#.00", 1)
        Call Grid_Coloum(grdBonus, True, True, 32, 64, "BnBonEarn10", "", 80, "#.00", 1)
        Call Grid_Coloum(grdBonus, True, True, 32, 64, "BnBonBase11", "", 80, "#.00", 1)
        Call Grid_Coloum(grdBonus, True, True, 32, 64, "BnBonEarn11", "", 80, "#.00", 1)
        Call Grid_Coloum(grdBonus, True, True, 32, 64, "BnBonBase12", "", 80, "#.00", 1)
        Call Grid_Coloum(grdBonus, True, True, 32, 64, "BnBonEarn12", "", 80, "#.00", 1)
        Call Grid_Coloum(grdBonus, True, True, 32, 64, "BnBonGross", "Total Earning", 80, "#.00", 1)
        Call Grid_Coloum(grdBonus, True, True, 32, 64, "BnBonPer", "Bonus %", 80, "#.00", 1)
        Call Grid_Coloum(grdBonus, True, True, 32, 64, "BnBonActual", "Bonus", 80, "#.00", 1)
        Call Grid_Coloum(grdBonus, True, True, 32, 64, "BnBonAdvBal", "Advance Balance", 80, "#.00", 1)
        Call Grid_Coloum(grdBonus, True, True, 32, 64, "BnBonDeduct", "Deduction", 80, "#.00", 1)
        Call Grid_Coloum(grdBonus, True, True, 32, 64, "BnBonNet", "Bonus Net", 80, "#.00", 1)

    End Sub

    Private Sub frmSetupBank_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Me.MdiParent = MDI
        Me.Dock = DockStyle.Fill
        MDI.ToolStripLabel1.Text = "BONUS"
        MDI.ToolStripLabel3.Text = ""
        MDI.MenuStrip.Visible = False
        Call Frm_Clear(Me)
        Call GridStruct()
        Call pprReset()
    End Sub


    Private Sub GrdBank_CellBeginEdit(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellCancelEventArgs) Handles grdBonus.CellBeginEdit
        MDI.ToolStrip.Items(7).Enabled = False
    End Sub

    Private Sub GrdBank_CellEndEdit(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles grdBonus.CellEndEdit
        MDI.ToolStrip.Items(7).Enabled = True
    End Sub


    Private Sub GrdBank_CellEnter(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles grdBonus.CellEnter

        If Mode = "ADD" Then
            If grdBonus.CurrentRow.Cells("mode").Value = "ADD" Then
                If grdBonus.CurrentCell.ColumnIndex = 0 Or grdBonus.CurrentCell.ColumnIndex = 1 Or grdBonus.CurrentCell.ColumnIndex = 2 Then
                    grdBonus.CurrentCell.ReadOnly = False
                Else
                    grdBonus.CurrentCell.ReadOnly = True
                End If
            End If

        ElseIf Mode = "MOD" Then
            If grdBonus.CurrentCell.ColumnIndex = 0 Or grdBonus.CurrentCell.ColumnIndex = 1 Or grdBonus.CurrentCell.ColumnIndex = 2 Then
                grdBonus.CurrentCell.ReadOnly = False
                grdBonus.CurrentRow.Cells("mode").Value = "MOD"
            Else
                grdBonus.CurrentCell.ReadOnly = True
            End If

        ElseIf Mode = "DEL" Then
            If grdBonus.CurrentCell.ColumnIndex = 0 Or grdBonus.CurrentCell.ColumnIndex = 1 Or grdBonus.CurrentCell.ColumnIndex = 2 Then
                If BankCode_Valid(grdBonus.CurrentRow.Cells("BCode").Value) Then
                    MessageBox.Show("The BankName is in use.Deletion is not Possible...")
                Else
                    grdBonus.CurrentRow.Cells("mode").Value = "DEL"
                End If

            End If
        End If
    End Sub

    Private Function BankCode_Valid(ByVal BanBanCd As String) As Boolean
        gsSql = "select distinct cBankCode from BbPAGen..PrEmpMas where cBankCode = '" & BanBanCd & "'"
        Dim gDataSetVarCd As New DataSet
        Call DataSet_Filling(gDataSetVarCd, gsSql)
        If gDataSetVarCd.Tables(0).Rows.Count > 0 Then
            BankCode_Valid = True
        Else
            BankCode_Valid = False
        End If
    End Function

End Class