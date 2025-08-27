Public Class frmSetBank
    Dim Sb As Integer
    Dim TbBank As DataTable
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
        Call Mdi_ToolBar_Ctrl(False, False, False, True, True, True, True, False, False, False, False, False)
        MDI.ToolStripLabel3.Text = "NEW"
        Call pprPlus()
    End Sub

    Public Sub pprModify()
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, True, True, False, False, False, False, False)
        MDI.ToolStripLabel3.Text = "MODIFICATION"
    End Sub

    Public Sub pprDelete()
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, True, True, False, False, False, False, False)
        MDI.ToolStripLabel3.Text = "DELETE"
    End Sub

    Public Sub pprFind()
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, True, True, False, False, False, False, False)
        MDI.ToolStripLabel3.Text = "FIND"
    End Sub

    Public Sub pprMinus()
        For Each DRow As DataRow In TbBank.Select
            If DRow("Sno") = GrdBank.Rows.Count And DRow("mode") = "ADD" Then
                DRow.Delete()
            End If
        Next
        TbBank.AcceptChanges()
        GrdBank.Refresh()
    End Sub

    Public Sub pprPlus()
        If Mode = "ADD" Then
            DRow = TbBank.NewRow
            DRow("Sno") = TbBank.Rows.Count + 1
            DRow("Bcode") = ""
            DRow("BName") = ""
            DRow("Abbvr") = ""
            DRow("mode") = "ADD"
            TbBank.Rows.Add(DRow)
            Me.GrdBank.CurrentCell = Me.GrdBank.Rows(GrdBank.Rows.Count - 1).Cells("BName")
        End If
    End Sub

    Public Sub pprSave()
        If Mode = "ADD" Or Mode = "MOD" Then
            For Each drow As DataRow In TbBank.Rows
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
            For Each drow As DataRow In TbBank.Rows
                If drow("mode") = "ADD" Then
                    BankCd = Next_Code(BankCd, 2)
                    gsSql = "insert into BbPAGen..PrBankMas (cBankCode,cBankName,cBankAbbr)values('" & BankCd.Trim & "','" _
                            & Strings.Left(drow("BName").ToString.ToUpper.Trim, 30) & "','" & Strings.Left(drow("Abbvr").ToString.ToUpper.Trim, 10) & "')"
                    LineInsertAdapeter(gsSql)
                End If
            Next
            Call MsgFlash("Record Successfully Inserted....", Me)
        ElseIf Mode = "MOD" Then
            For Each drow As DataRow In TbBank.Rows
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
            For Each drow As DataRow In TbBank.Select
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
        TbBank.Clear()
        MDI.ToolStripLabel3.Text = ""
        GrdBank.Refresh()
        gsSql = "select * from BbPAGen..PrBankMas order by cBankName"
        Dim gDataSetBank As New DataSet
        Call DataSet_Filling(gDataSetBank, gsSql)
        For Each dtRow As DataRow In gDataSetBank.Tables(0).Rows
            DRow = TbBank.NewRow
            DRow("Sno") = TbBank.Rows.Count + 1
            DRow("Bcode") = dtRow("cBankCode")
            DRow("BName") = dtRow("cBankName")
            DRow("Abbvr") = dtRow("cBankAbbr")
            DRow("mode") = ""
            TbBank.Rows.Add(DRow)
        Next
    End Sub

    Public Sub GridStruct()
        TbBank = New DataTable()
        TbBank.Columns.Add(New DataColumn("SNo", GetType(Single)))
        TbBank.Columns.Add(New DataColumn("BName", GetType(String)))
        TbBank.Columns.Add(New DataColumn("Abbvr", GetType(String)))
        TbBank.Columns.Add(New DataColumn("mode", GetType(String)))
        TbBank.Columns.Add(New DataColumn("BCode", GetType(String)))
        GrdBank.DataSource = TbBank
        GrdBank.Refresh()

        Call Grid_Coloum(GrdBank, True, True, 32, 32, "SNo", "SNo", 60)
        Call Grid_Coloum(GrdBank, True, True, 16, 16, "BName", "Bank Name", 300)
        Call Grid_Coloum(GrdBank, True, True, 16, 16, "Abbvr", "Abbri vation", 80)
        Call Grid_Coloum(GrdBank, True, False, 16, 16, "mode", "Mode", 80)
        Call Grid_Coloum(GrdBank, True, True, 16, 16, "BCode", "Branch Code", 80)
        

    End Sub

    Private Sub frmSetupBank_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Me.MdiParent = MDI
        Me.Dock = DockStyle.Fill
        MDI.ToolStripLabel1.Text = "BANK MASTER"
        MDI.ToolStripLabel3.Text = ""
        MDI.MenuStrip.Visible = False
        Call Frm_Clear(Me)
        Call GridStruct()
        Call pprReset()
    End Sub


    Private Sub GrdBank_CellBeginEdit(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellCancelEventArgs) Handles GrdBank.CellBeginEdit
        MDI.ToolStrip.Items(7).Enabled = False
    End Sub

    Private Sub GrdBank_CellEndEdit(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles GrdBank.CellEndEdit
        MDI.ToolStrip.Items(7).Enabled = True
    End Sub


    Private Sub GrdBank_CellEnter(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles GrdBank.CellEnter

        If Mode = "ADD" Then
            If GrdBank.CurrentRow.Cells("mode").Value = "ADD" Then
                If GrdBank.CurrentCell.ColumnIndex = 0 Or GrdBank.CurrentCell.ColumnIndex = 1 Or GrdBank.CurrentCell.ColumnIndex = 2 Then
                    GrdBank.CurrentCell.ReadOnly = False
                Else
                    GrdBank.CurrentCell.ReadOnly = True
                End If
            End If

        ElseIf Mode = "MOD" Then
            If GrdBank.CurrentCell.ColumnIndex = 0 Or GrdBank.CurrentCell.ColumnIndex = 1 Or GrdBank.CurrentCell.ColumnIndex = 2 Then
                GrdBank.CurrentCell.ReadOnly = False
                GrdBank.CurrentRow.Cells("mode").Value = "MOD"
            Else
                GrdBank.CurrentCell.ReadOnly = True
            End If

        ElseIf Mode = "DEL" Then
            If GrdBank.CurrentCell.ColumnIndex = 0 Or GrdBank.CurrentCell.ColumnIndex = 1 Or GrdBank.CurrentCell.ColumnIndex = 2 Then
                If BankCode_Valid(GrdBank.CurrentRow.Cells("BCode").Value) Then
                    MessageBox.Show("The BankName is in use.Deletion is not Possible...")
                Else
                    GrdBank.CurrentRow.Cells("mode").Value = "DEL"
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