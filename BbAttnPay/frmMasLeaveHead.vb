Public Class frmMasLeaveHead

    Dim TbLeavHeadDetl As DataTable
    Dim DRow As DataRow
    Dim RecCnt As Integer
    Dim LvHdCd As String

    Private Sub frmSetLeave_Deactivate(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Deactivate
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, False, False, False, False, False, False, False)
        Mode = ""
        MDI.ToolStripLabel1.Text = ""
        MDI.ToolStripLabel3.Text = ""
        MDI.MenuStrip.Visible = True
    End Sub

    Private Sub frmSetLeave_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Me.MdiParent = MDI
        Me.Dock = DockStyle.Fill
        MDI.ToolStripLabel1.Text = "LEAVE HEAD"
        MDI.ToolStripLabel3.Text = ""
        MDI.MenuStrip.Visible = False
        Call Frm_Clear(Me)
        Call GridStruct()
        Call pprReset()
    End Sub

    Public Sub pprReset()
        Call Mdi_ToolBar_Ctrl(True, True, True, False, False, False, True, False, False, False, False, False)
        MDI.ToolStripLabel3.Text = ""
        TbLeavHeadDetl.Clear()
        grdLeave.Columns(0).ReadOnly = True
        grdLeave.Columns(1).ReadOnly = True
        grdLeave.Columns(2).ReadOnly = True
        grdLeave.Columns(3).ReadOnly = True
        grdLeave.Columns(4).ReadOnly = True
        grdLeave.Columns(5).ReadOnly = True
        grdLeave.Columns(6).ReadOnly = True
        grdLeave.Columns(7).Visible = False
        grdLeave.Columns(8).Visible = False

        grdLeave.Columns(0).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        grdLeave.Columns(1).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
        grdLeave.Columns(2).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
        grdLeave.Columns(3).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        grdLeave.Columns(4).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
        grdLeave.Columns(5).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        grdLeave.Columns(6).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        grdLeave.Columns(7).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
        grdLeave.Refresh()

        gsSql = "select *,case when bSalCalc = 1 then 'YES' else 'NO' end as SalCalc, case when bPF = 1 then 'YES' else 'NO' end as cPF, " _
                    & "case when bEsi = 1 then 'YES' else 'NO' end as cEsi from BbPAGen..PrLeavMas where cLeaveNo  not in ('A0','A1') order by nSeqNo "
        Dim gDataSetDept As New DataSet
        Call DataSet_Filling(gDataSetDept, gsSql)
        For Each dtRow As DataRow In gDataSetDept.Tables(0).Rows
            DRow = TbLeavHeadDetl.NewRow
            DRow("LvSno") = TbLeavHeadDetl.Rows.Count + 1
            DRow("LvLeavHd") = dtrow("cLeavDesc")
            DRow("LvAbbr") = dtrow("cLeavAbbr")
            DRow("LvSal") = IIf(dtrow("SalCalc") = "YES", 1, 0)
            DRow("LvFact") = dtrow("nsalFactor")
            DRow("LvPf") = IIf(dtRow("cPf") = "YES", 1, 0)
            DRow("LvEsi") = IIf(dtRow("cEsi") = "YES", 1, 0)
            DRow("LvMode") = ""
            DRow("LvCode") = dtrow("cLeaveno")
            TbLeavHeadDetl.Rows.Add(DRow)
        Next
    End Sub
    Public Sub pprNew()
        Call Mdi_ToolBar_Ctrl(False, False, False, True, True, True, True, False, False, False, False, False)
        MDI.ToolStripLabel3.Text = "NEW"
        Call pprPlus()
    End Sub
    Public Sub pprModify()
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, True, True, False, False, False, False, False)
        MDI.ToolStripLabel3.Text = "MODIFY"
        grdLeave.Columns(7).Visible = True

    End Sub

    Public Sub pprDelete()
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, True, True, False, False, False, False, False)
        MDI.ToolStripLabel3.Text = "DELETE"
        grdLeave.Columns(7).Visible = True
    End Sub

    Public Sub pprFind()
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, False, True, False, False, False, False, False)
        MDI.ToolStripLabel3.Text = "FIND"
        grdLeave.Columns(7).Visible = True
    End Sub

    Public Sub pprSave()
        grdLeave.CurrentCell = grdLeave.Rows(grdLeave.Rows.Count - 1).Cells("LvSno")
        If Mode = "ADD" Or Mode = "MOD" Then
            For Each drow As DataRow In TbLeavHeadDetl.Rows
                If drow("LvMode") = "ADD" Or drow("LvMode") = "MOD" Then

                    If IsDBNull(drow("LvLeavHd")) Then drow("LvLeavHd") = ""
                    If drow("LvLeavHd") = "" Then
                        MessageBox.Show("Enter the Leave Designation...")
                        Exit Sub
                    End If

                    If IsDBNull(drow("LvAbbr")) Then drow("LvAbbr") = ""
                    If drow("LvAbbr") = "" Then
                        MessageBox.Show("Enter the Abbrevation...")
                        Exit Sub
                    End If

                    If IsDBNull(drow("LvFact")) Then drow("LvFact") = 0
                    If drow("LvFact") = 0 Then
                        MessageBox.Show("Enter the Factor%...")
                        Exit Sub
                    End If
                End If
            Next
        End If
        If Mode = "ADD" Then
            RecCnt = 0
            gsSql = "select isnull(Max(cLeaveNo),'') from BbPAGen..PrLeavMas "
            Dim gDataSetMaxCd As New DataSet
            Call DataSet_Filling(gDataSetMaxCd, gsSql)
            If gDataSetMaxCd.Tables(0).Rows.Count > 0 Then
                LvHdCd = gDataSetMaxCd.Tables(0).Rows(0).Item(0).ToString.Trim
            End If
            For Each drow As DataRow In TbLeavHeadDetl.Rows
                If drow("LvMode") = "ADD" Then
                    LvHdCd = Next_Code(LvHdCd.Trim, 2)
                    drow("LvCode") = LvHdCd.Trim
                    gsSql = "insert into BbPAGen..PrLeavMas(cLeaveNo, cLeavDesc, cLeavAbbr, nSeqNo, bSalCalc, bPF, bEsi, nSalFactor, nPayRow, nPayCol) values ('" _
                            & drow("LvCode") & "','" & Strings.Left(drow("LvLeavHd").ToString.ToUpper.Trim, 20) & "','" _
                            & Strings.Left(drow("LvAbbr").ToString.ToUpper.Trim, 5) & "',0,'" & IIf(drow("LvSal") = True, 1, 0) & "','" _
                            & IIf(drow("LvPf") = True, 1, 0) & "','" & IIf(drow("LvEsi") = True, 1, 0) & "','" & drow("LvFact") & "',0,0) "
                    LineInsertAdapeter(gsSql)
                    RecCnt = RecCnt + 1
                End If
            Next
            If RecCnt <> 0 Then Call MsgFlash("Record(s) Sussessfully Inserted...", Me)

        ElseIf Mode = "MOD" Then
            RecCnt = 0
            For Each drow As DataRow In TbLeavHeadDetl.Rows
                If drow("LvMode") = "MOD" Then
                    gsSql = "update BbPAGen..PrLeavMas set cLeavDesc = '" & Strings.Left(drow("LvLeavHd").ToString.ToUpper.Trim, 20) _
                        & "', cLeavAbbr = '" & Strings.Left(drow("LvAbbr").ToString.ToUpper.Trim, 5) _
                        & "', bSalCalc = " & IIf(drow("LvSal") = True, 1, 0) & ", bPF = " & IIf(drow("LvPf") = True, "1", "0") _
                        & ", bEsi = " & IIf(drow("LvEsi") = True, "1", "0") & ", nSalFactor = " & drow("LvFact") _
                        & " where cLeaveNo = '" & drow("LvCode").ToString.ToUpper.Trim & "'"
                    LineUpdateAdapeter(gsSql)
                    RecCnt = RecCnt + 1
                End If
            Next
            If RecCnt <> 0 Then Call MsgFlash("Record(s) Sussessfully Updated...", Me)
        Else
            If Mode = "DEL" Then
                RecCnt = 0
                For Each drow As DataRow In TbLeavHeadDetl.Select
                    If drow("LvMode") = "DEL" Then
                        gsSql = "delete from BbPAGen..PrLeavMas where cLeaveNo = '" _
                                & drow("LvCode").ToString.ToUpper.Trim & "'"
                        LineDeleteAdapeter(gsSql)
                        RecCnt = RecCnt + 1
                    End If
                Next
                If RecCnt <> 0 Then Call MsgFlash("Record(s) Sussessfully  Deleted...", Me)
            End If
        End If
    End Sub

    Public Sub pprPlus()
        If Mode = "ADD" Then
            For Each StDRow In TbLeavHeadDetl.Rows
                If StDRow("LvLeavHd") = "" Then Exit Sub
            Next
            DRow = TbLeavHeadDetl.NewRow
            DRow("LvSno") = TbLeavHeadDetl.Rows.Count + 1
            DRow("LvLeavHd") = ""
            DRow("LvAbbr") = ""
            DRow("LvSal") = 0
            DRow("LvFact") = 0
            DRow("LvPf") = 0
            DRow("LvEsi") = 0
            DRow("LvMode") = "ADD"
            DRow("LvCode") = ""
            TbLeavHeadDetl.Rows.Add(DRow)
            grdLeave.CurrentCell = grdLeave.Rows(grdLeave.Rows.Count - 1).Cells("LvSno")

        End If
    End Sub
    Public Sub pprMinus()
        For Each DRow As DataRow In TbLeavHeadDetl.Select
            If DRow("LvSno") = grdLeave.Rows.Count And DRow("LvMode") = "ADD" Then
                DRow.Delete()
            End If
        Next
        TbLeavHeadDetl.AcceptChanges()
        grdLeave.Refresh()

    End Sub

    Public Sub GridStruct()
        TbLeavHeadDetl = New DataTable
        TbLeavHeadDetl.Columns.Add(New DataColumn("LvSno", GetType(Single)))
        TbLeavHeadDetl.Columns.Add(New DataColumn("LvLeavHd", GetType(String)))
        TbLeavHeadDetl.Columns.Add(New DataColumn("LvAbbr", GetType(String)))
        TbLeavHeadDetl.Columns.Add(New DataColumn("LvSal", GetType(Boolean)))
        TbLeavHeadDetl.Columns.Add(New DataColumn("LvFact", GetType(Int16)))
        TbLeavHeadDetl.Columns.Add(New DataColumn("LvPf", GetType(Boolean)))
        TbLeavHeadDetl.Columns.Add(New DataColumn("LvEsi", GetType(Boolean)))
        TbLeavHeadDetl.Columns.Add(New DataColumn("LvMode", GetType(String)))
        TbLeavHeadDetl.Columns.Add(New DataColumn("LvCode", GetType(String)))
        grdLeave.Refresh()
        grdLeave.DataSource = TbLeavHeadDetl

        Call Grid_Coloum(grdLeave, True, True, 16, 16, "LvSno", "LvSno", 60, "", 1)
        Call Grid_Coloum(grdLeave, True, True, 16, 16, "LvLeavHd", "Leave Heads", 200, "", 1)
        Call Grid_Coloum(grdLeave, True, True, 16, 16, "LvAbbr", "Abbr.", 80, "", 1)
        Call Grid_Coloum(grdLeave, True, True, 16, 16, "LvSal", "Salary", 50, "", 1)
        Call Grid_Coloum(grdLeave, True, True, 16, 16, "LvFact", "Factor %", 80, "", 1)
        Call Grid_Coloum(grdLeave, True, True, 16, 16, "LvPf", "P.F.", 50, "", 1)
        Call Grid_Coloum(grdLeave, True, True, 16, 16, "LvEsi", "E.S.I.", 50, "", 1)
        Call Grid_Coloum(grdLeave, True, False, 16, 16, "LvMode", "mode", 0, "", 1)
        Call Grid_Coloum(grdLeave, True, False, 16, 16, "LvCode", "code", 0, "", 1)
    End Sub


    Private Sub grdLeave_CellEnter(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles grdLeave.CellEnter
        If Mode = "ADD" Then
            If grdLeave.CurrentRow.Cells("LvMode").Value = "ADD" Then
                If grdLeave.CurrentCell.ColumnIndex = 1 Or grdLeave.CurrentCell.ColumnIndex = 2 Or grdLeave.CurrentCell.ColumnIndex = 3 Or grdLeave.CurrentCell.ColumnIndex = 4 Or grdLeave.CurrentCell.ColumnIndex = 5 Or grdLeave.CurrentCell.ColumnIndex = 6 Then
                    grdLeave.CurrentCell.ReadOnly = False
                Else
                    grdLeave.CurrentCell.ReadOnly = True
                End If
            End If

        ElseIf Mode = "MOD" Then
            If grdLeave.CurrentCell.ColumnIndex = 1 Or grdLeave.CurrentCell.ColumnIndex = 2 Or grdLeave.CurrentCell.ColumnIndex = 3 Or grdLeave.CurrentCell.ColumnIndex = 4 Or grdLeave.CurrentCell.ColumnIndex = 5 Or grdLeave.CurrentCell.ColumnIndex = 6 Then
                grdLeave.CurrentCell.ReadOnly = False
                grdLeave.CurrentRow.Cells("LvMode").Value = "MOD"
            Else
                grdLeave.CurrentCell.ReadOnly = True
            End If
        ElseIf Mode = "DEL" Then
            If grdLeave.CurrentCell.ColumnIndex = 1 Or grdLeave.CurrentCell.ColumnIndex = 2 Or grdLeave.CurrentCell.ColumnIndex = 3 Or grdLeave.CurrentCell.ColumnIndex = 4 Or grdLeave.CurrentCell.ColumnIndex = 5 Or grdLeave.CurrentCell.ColumnIndex = 6 Then
                grdLeave.CurrentRow.Cells("LvMode").Value = "DEL"
            End If
        End If
    End Sub
    Private Sub grdLeave_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles grdLeave.KeyDown
        If e.KeyCode = 13 Then SendKeys.Send("{RIGHT}")
    End Sub

    Private Sub grdLeave_DataError(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewDataErrorEventArgs) Handles grdLeave.DataError
        MessageBox.Show("Type only Numeric value", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Sub

End Class