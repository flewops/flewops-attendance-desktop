Public Class frmMasBranch
    Dim TbBranDetl As DataTable
    Dim dRow As DataRow
    Dim BranCd As String
    Dim Ta As Integer

    Public Sub GridStruct()
        TbBranDetl = New DataTable
        TbBranDetl.Columns.Add(New DataColumn("BrSno", GetType(Single)))
        TbBranDetl.Columns.Add(New DataColumn("BrName", GetType(String)))
        TbBranDetl.Columns.Add(New DataColumn("BrAdd", GetType(String)))
        TbBranDetl.Columns.Add(New DataColumn("BrCity", GetType(String)))
        TbBranDetl.Columns.Add(New DataColumn("BrState", GetType(String)))
        TbBranDetl.Columns.Add(New DataColumn("BrPfNo", GetType(String)))
        TbBranDetl.Columns.Add(New DataColumn("BrMode", GetType(String)))
        TbBranDetl.Columns.Add(New DataColumn("BrCode", GetType(String)))
        grdBrn.DataSource = TbBranDetl
        grdBrn.Refresh()

        Call Grid_Coloum(grdBrn, True, True, 32, 32, "BrSno", "Sno.", 40)
        Call Grid_Coloum(grdBrn, True, True, 16, 16, "BrName", "Branch Name", 250)
        Call Grid_Coloum(grdBrn, True, True, 16, 16, "BrAdd", "Branch Address", 450)
        Call Grid_Coloum(grdBrn, True, True, 16, 16, "BrCity", "Branch City", 200)
        Call Grid_Coloum(grdBrn, True, True, 16, 16, "BrState", "Branch State & Pincode", 180)
        Call Grid_Coloum(grdBrn, True, True, 16, 16, "BrPfNo", "Branch P.F. A/c No.", 200)
        Call Grid_Coloum(grdBrn, True, False, 16, 16, "BrMode", "Mode", 50)
        Call Grid_Coloum(grdBrn, True, False, 16, 16, "BrCode", "", 0)
    End Sub

    Public Sub pprReset()
        Call Mdi_ToolBar_Ctrl(True, True, True, False, False, False, True, False, False, False, False, False)
        MDI.ToolStripLabel3.Text = ""
        Call Grid_Coloum(grdBrn, True, False, 16, 16, "BrMode", "", 100)
        TbBranDetl.Clear()
        gsSql = "select * from BbPAGen..PrBranMas where cBranCode <> 'A0' "
        Dim gDataSetBrnMas As New DataSet
        Call DataSet_Filling(gDataSetBrnMas, gsSql)
        For Each dtRow As DataRow In gDataSetBrnMas.Tables(0).Rows
            dRow = TbBranDetl.NewRow
            dRow("BrSno") = TbBranDetl.Rows.Count + 1
            dRow("BrName") = dtRow("cBranName")
            dRow("BrAdd") = dtRow("cBranAdd")
            dRow("BrCity") = dtRow("cBranCity")
            dRow("BrState") = dtRow("cBranState")
            dRow("BrPfNo") = dtRow("cBranPfNo")
            dRow("BrMode") = ""
            dRow("BrCode") = dtRow("cBranCode")
            TbBranDetl.Rows.Add(dRow)
        Next
        grdBrn.Refresh()
    End Sub

    Public Sub pprNew()
        Call Mdi_ToolBar_Ctrl(False, False, False, True, True, True, True, False, False, False, False, False)
        MDI.ToolStripLabel3.Text = "NEW"
        Call pprPlus()
    End Sub

    Public Sub pprPlus()
        If Mode = "ADD" Then
            dRow = TbBranDetl.NewRow
            dRow("BrSno") = TbBranDetl.Rows.Count + 1
            dRow("BrName") = ""
            dRow("BrMode") = "ADD"
            dRow("BrCode") = ""
            TbBranDetl.Rows.Add(dRow)
        End If
    End Sub

    Public Sub pprMinus()
        For Each dRow As DataRow In TbBranDetl.Select
            If dRow("BrSno") = grdBrn.Rows.Count And dRow("BrMode") = "ADD" Then
                dRow.Delete()
            End If
            TbBranDetl.AcceptChanges()
            grdBrn.Refresh()
        Next
    End Sub

    Public Sub pprModify()
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, True, True, False, False, False, False, False)
        MDI.ToolStripLabel3.Text = "MODIFY"
        Call Grid_Coloum(grdBrn, True, True, 16, 16, "BrMode", "Mode", 50)
    End Sub

    Public Sub pprSave()
        If Mode = "ADD" Or Mode = "MOD" Then
            For Each drow As DataRow In TbBranDetl.Rows
                If drow("BrMode") = "ADD" Or drow("BrMode") = "MOD" Then
                    If IsDBNull(drow("BrName")) Then drow("BrName") = ""
                    If drow("BrName") = "" Then
                        MessageBox.Show("Enter the Branch Name...")
                        Exit Sub
                    End If
                End If
            Next
        End If
        If Mode = "ADD" Then
            gsSql = "select isnull(max(cBranCode),'') from BbPAGen..PrBranMas "
            Dim gDataSetMaxCode As New DataSet
            Call DataSet_Filling(gDataSetMaxCode, gsSql)
            If gDataSetMaxCode.Tables(0).Rows.Count > 0 Then
                BranCd = gDataSetMaxCode.Tables(0).Rows(0).Item(0).ToString.Trim
            End If
            For Each drow As DataRow In TbBranDetl.Rows
                If drow("BrMode") = "ADD" Then
                    BranCd = Next_Code(BranCd, 2)
                    gsSql = "insert into BbPAGen..PrBranMas(cBranCode, cBranName, cBranAdd, cBranCity, cBranState, cBranPfNo)values('" _
                            & BranCd.ToUpper.Trim & "','" & Strings.Left(drow("BrName").ToString.ToUpper.Trim, 30) & "','" _
                            & Strings.Left(drow("BrAdd").ToString.Trim, 250) & "','" & Strings.Left(drow("BrCity").ToString.Trim, 60) & "','" _
                            & Strings.Left(drow("BrState").ToString.Trim, 60) & "','" & Strings.Left(drow("BrPfNo").ToString.Trim, 20) & "')"
                    LineInsertAdapeter(gsSql)
                End If
            Next
            Call MsgFlash("Record Successfully Inserted...", Me)
        ElseIf Mode = "MOD" Then
            For Each drow As DataRow In TbBranDetl.Rows
                If drow("BrMode") = "MOD" Then
                    gsSql = "update BbPAGen..PrBranMas set cBranName = '" & Strings.Left(drow("BrName").ToString.ToUpper.Trim, 30) _
                                & "', cBranAdd = '" & Strings.Left(drow("BrAdd").ToString.Trim, 250) _
                                & "', cBranCity = '" & Strings.Left(drow("BrCity").ToString.Trim, 60) _
                                & "', cBranState = '" & Strings.Left(drow("BrState").ToString.Trim, 60) _
                                & "', cBranPfNo = '" & Strings.Left(drow("BrPfNo").ToString.Trim, 20) _
                                & "'where cBranCode ='" & drow("BrCode").ToString.ToUpper.Trim & "'"
                    LineUpdateAdapeter(gsSql)
                End If
            Next
            Call MsgFlash("Record Successfully Modified...", Me)
        ElseIf Mode = "DEL" Then
            Ta = 0
            For Each drow As DataRow In TbBranDetl.Select
                If drow("BrMode") = "DEL" Then
                    gsSql = "delete from BbPAGen..PrBranMas where cBranCode ='" & drow("BrCode").ToString.ToUpper.Trim _
                            & "' AND cBranCode not in (select distinct cBranCode from bbpagen..PrEmpMas) "
                    LineDeleteAdapeter(gsSql)
                    Ta = Ta + 1
                End If
            Next
            If Ta <> 0 Then Call MsgFlash("Record Sucessfully Deleted...", Me)
        End If
    End Sub

    Public Sub pprDelete()
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, True, True, False, False, False, False, False)
        MDI.ToolStripLabel3.Text = "DELETE"
        Call Grid_Coloum(grdBrn, True, True, 16, 16, "BrMode", "Mode", 50)
    End Sub

    Private Sub frmSetBrn_Deactivate(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Deactivate
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, False, False, False, False, False, False, False)
        Mode = ""
        MDI.ToolStripLabel1.Text = ""
        MDI.ToolStripLabel3.Text = ""
        MDI.MenuStrip.Visible = True
    End Sub

    Private Sub frmSetBrn_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.MdiParent = MDI
        Me.Dock = DockStyle.Fill
        MDI.ToolStripLabel1.Text = "BRANCH MASTER"
        MDI.ToolStripLabel3.Text = ""
        MDI.MenuStrip.Visible = False
        Call Frm_Clear(Me)
        Call GridStruct()
        Call pprReset()
    End Sub

    Private Sub grdBrn_CellBeginEdit(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellCancelEventArgs) Handles grdBrn.CellBeginEdit
        If grdBrn.CurrentCell.ColumnIndex = 1 Then
            MDI.TsbSave.Enabled = False
        End If
    End Sub

    Private Sub grdBrn_CellEndEdit(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles grdBrn.CellEndEdit
        MDI.TsbSave.Enabled = True
    End Sub

    Private Sub grdBrn_CellEnter(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles grdBrn.CellEnter
        If Mode = "ADD" Then
            If grdBrn.CurrentRow.Cells("BrMode").Value = "ADD" Then
                If grdBrn.CurrentCell.ColumnIndex = 1 Or grdBrn.CurrentCell.ColumnIndex = 2 Or grdBrn.CurrentCell.ColumnIndex = 3 Or grdBrn.CurrentCell.ColumnIndex = 4 Or grdBrn.CurrentCell.ColumnIndex = 5 Then
                    grdBrn.CurrentCell.ReadOnly = False
                Else
                    grdBrn.CurrentCell.ReadOnly = True
                End If
            End If
        ElseIf Mode = "MOD" Then
            If grdBrn.CurrentCell.ColumnIndex = 1 Or grdBrn.CurrentCell.ColumnIndex = 2 Or grdBrn.CurrentCell.ColumnIndex = 3 Or grdBrn.CurrentCell.ColumnIndex = 4 Or grdBrn.CurrentCell.ColumnIndex = 5 Then
                grdBrn.CurrentCell.ReadOnly = False
                grdBrn.CurrentRow.Cells("BrMode").Value = "MOD"
            Else
                grdBrn.CurrentCell.ReadOnly = True
            End If
        ElseIf Mode = "DEL" Then
            If grdBrn.CurrentCell.ColumnIndex = 0 Or grdBrn.CurrentCell.ColumnIndex = 1 Or grdBrn.CurrentCell.ColumnIndex = 2 Then
                gsSql = "select distinct cBranCode from BbPAGen..PrEmpMas where cBrancode='" & grdBrn.CurrentRow.Cells("BrCode").Value.ToString.Trim & "'"
                Dim gDataSetFindCode As New DataSet
                Call DataSet_Filling(gDataSetFindCode, gsSql)
                If gDataSetFindCode.Tables(0).Rows.Count > 0 Then
                    MessageBox.Show("The " & grdBrn.CurrentRow.Cells("BrName").Value.ToString.Trim & " Branch was Used...")
                Else
                    grdBrn.CurrentRow.Cells("BrMode").Value = "DEL"
                End If
            End If
        Else
            grdBrn.CurrentCell.ReadOnly = True
        End If
    End Sub

End Class