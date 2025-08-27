Imports System.Math

Public Class frmMasLeaveAlowed
    Dim gDataSetNavi As New DataSet
    Dim NaviRowIndex As Single
    Dim TbLeave As DataTable
    Dim Rws As DataRow
    Dim SeekRow() As DataRow
    Dim MaxDay As Integer
    Dim ColCount As Integer
    Dim Arr(50) As String
    Dim ArrTakeDay(6, 50) As Integer
    Dim col As Object
    Dim Sb, Bb As Integer
    Dim LsPay As Integer
    Dim HalfDay As Single
    Dim GrRw, GrCl As Integer
    Dim Ta, Tb As Integer
    Dim CpyInt As Integer
    Dim Xb, Yb As Integer
    Dim FebLastDate As Date
    Dim SelRow As Integer
    Dim HdLvCode(11) As String
    Dim TotalLeavHead As Integer
    Dim QryFilter As String


    Public Sub pprNew()
        Call pprReset()
        Call Mdi_ToolBar_Ctrl(False, False, False, True, True, True, True, False, False, False, False, False)
        MDI.ToolStripLabel3.Text = "NEW"
        panel1.Enabled = True
        CmbYr.Enabled = True
        lblDays.Visible = False
        CmbYr.Items.Clear()
        gsSql = "select isnull(max(cPrYear), (year(getdate())-1)) as cPrYear from BbPAGen..PrLeavAlw "
        CmbYr.Items.Clear()
        Dim gDataSetMaxYear As New DataSet
        Call DataSet_Filling(gDataSetMaxYear, gsSql)
        If gDataSetMaxYear.Tables(0).Rows.Count > 0 Then
            If Not IsDBNull(gDataSetMaxYear.Tables(0).Rows(0).Item("cPrYear")) Then
                CmbYr.Items.Add(Val(gDataSetMaxYear.Tables(0).Rows(0).Item("cPrYear")) + 1)
            Else
                CmbYr.Items.Add(gdProcessDate.Year)
            End If
        End If
        CmbYr.Focus()
    End Sub

    Public Sub pprModify()
        Call pprReset()
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, True, True, False, False, False, False, False)
        MDI.ToolStripLabel3.Text = "MODIFY"
        panel1.Enabled = True
        lblDays.Visible = False
        CmbYr.Enabled = True
        gsSql = "select distinct cPrYear from BbPAGen..PrLeavAlw order by cPrYear "
        CmbYr.Items.Clear()
        Dim gDataSetMaxYear As New DataSet
        Call DataSet_Filling(gDataSetMaxYear, gsSql)
        For Each dtRow As DataRow In gDataSetMaxYear.Tables(0).Rows
            CmbYr.Items.Add(dtRow("cPrYear"))
        Next
        CmbYr.Focus()
    End Sub

    Public Sub pprDelete()
        Call pprReset()
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, True, True, False, False, False, False, False)
        MDI.ToolStripLabel3.Text = "DELETE"
        panel1.Enabled = True
        CmbYr.Enabled = True
        lblDays.Visible = False
        gsSql = "select distinct cPrYear from BbPAGen..PrLeavAlw order by  cPrYear "
        CmbYr.Items.Clear()
        Dim gDataSetMaxYear As New DataSet
        Call DataSet_Filling(gDataSetMaxYear, gsSql)
        For Each dtRow As DataRow In gDataSetMaxYear.Tables(0).Rows
            CmbYr.Items.Add(dtRow("cPrYear"))
        Next
        CmbYr.Focus()
    End Sub

    Public Sub pprSave()
        TbLeave.DefaultView.RowFilter = Nothing
        If Mode = "ADD" Or Mode = "MOD" Then
            If grdLeave.Columns.Count < 8 Then Exit Sub
            If grdLeave.Rows.Count < 0 Then Exit Sub
        End If
        If Mode = "ADD" Or Mode = "MOD" Then
            For Each dRow As DataRow In TbLeave.Rows
                For BbCnt = 1 To TotalLeavHead
                    If dRow("LvMode") = "MOD" Or dRow("LvMode") = "ADD" Then
                        If dRow("LvMode") = "MOD" Then
                            gsSql = "delete BbPAGen..PrLeavAlw where cPrYear = '" & Trim(CmbYr.Text) & "' and  cEmpCode = '" _
                                    & dRow("LvEmpCode") & "' AND cLeaveNo = '" & HdLvCode(BbCnt) & "' "
                            LineDeleteAdapeter(gsSql)
                        End If
                        gsSql = "insert into  BbPAGen..PrLeavAlw(cDivCode, cPrYear, cEmpCode, cLeaveNo, nAlwDay, nTakeDay) values ('" _
                               & DivCode & "', '" & CmbYr.Text.Trim & "','" & dRow("LvEmpCode") & "','" & HdLvCode(BbCnt) & "'," _
                               & dRow("LvHead" & Strings.Right("0" & BbCnt, 2)) & "," & dRow("LvTake" & Strings.Right("0" & BbCnt, 2)) & ")"
                        LineInsertAdapeter(gsSql)
                    End If
                Next
                gsSql = "delete BbPAGen..PrLeavAlw where cPrYear = '" & Trim(CmbYr.Text) & "' and  cEmpCode = '" _
                      & dRow("LvEmpCode") & "' AND cLeaveNo = 'A0' "
                LineDeleteAdapeter(gsSql)
                gsSql = "insert into  BbPAGen..PrLeavAlw(cDivCode, cPrYear, cEmpCode, cLeaveNo, nAlwDay, nTakeDay) values ('" _
                         & DivCode & "', '" & CmbYr.Text.Trim & "','" & dRow("LvEmpCode") & "','A0'," & dRow("LvLopDays") _
                         & "," & dRow("LvLopTake") & ")"
                LineInsertAdapeter(gsSql)
            Next
            If Mode = "ADD" Then
                Call MsgFlash("Record(s) Sussessfully Inserted", Me)
            Else
                Call MsgFlash("Record(s) Sussessfully Modified", Me)
            End If
        ElseIf Mode = "DEL" Then
            Tb = 0
            If MsgBox("Do you want to delete?", vbYesNo) = vbYes Then
                If MsgBox("It is not possible to retrieve the deleted data in future." & vbNewLine & "Are you sure do you want to continue?", vbYesNo) = vbYes Then
                    If Mode = "DEL" Then
                        For SbCnt = 0 To grdLeave.Rows.Count - 1
                            If grdLeave.Rows(SbCnt).Cells("LvMode").Value = "DEL" Then
                                For BbCnt = 8 To grdLeave.Columns.Count - 1
                                    If ArrTakeDay(SbCnt, BbCnt) > 0 Then
                                        Ta = Ta + 1
                                        grdLeave.Rows(SbCnt).Cells("LvMode").Value = " "
                                        Exit For
                                    End If
                                Next
                                If Ta > 0 Then
                                    MessageBox.Show(grdLeave.Rows(SbCnt).Cells(1).Value & "'s Record in use cannot Perform delete option..")
                                Else
                                    Tb = 1
                                    gsSql = "delete BbPAGen..PrLeavAlw where cEmpCode = '" & grdLeave.Rows(SbCnt).Cells(7).Value.ToString.Trim _
                                            & "'and cPrYear = '" & Trim(CmbYr.Text) & "'"
                                    LineDeleteAdapeter(gsSql)
                                End If

                            End If
                        Next
                    End If

                    If Tb <> 0 Then Call MsgFlash("Record(s) Sussessfully Deleted", Me)
                Else
                    MsgBox("Deletion Aborted ...")
                End If
            Else
                MsgBox("Deletion Aborted ...")
            End If
        End If
    End Sub

    Public Sub pprFind()
        Call pprReset()
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, False, True, False, False, False, False, False)
        MDI.ToolStripLabel3.Text = "FIND"
        Panel1.Enabled = True
        lblDays.Visible = False
        grdLeave.Enabled = False
    End Sub

    Public Sub pprPlus()
        'asdgfsf
    End Sub

    Public Sub pprMinus()
        'asdfdasf
    End Sub

    Public Sub pprReset()
        Call Frm_Clear(Me)
        Call Mdi_ToolBar_Ctrl(True, True, True, False, False, False, True, True, True, True, True, True)
        MDI.ToolStripLabel3.Text = ""
        Panel1.Enabled = False
        CmbYr.Text = ""
        lblDays.Visible = False
        TbLeave.Clear()
        grdLeave.Refresh()
        Call Grid_Coloum(grdLeave, True, False, 16, 64, "LvHead01", "", 60, "", 1)
        Call Grid_Coloum(grdLeave, True, False, 16, 64, "LvHead02", "", 60, "", 1)
        Call Grid_Coloum(grdLeave, True, False, 16, 64, "LvHead03", "", 60, "", 1)
        Call Grid_Coloum(grdLeave, True, False, 16, 64, "LvHead04", "", 60, "", 1)
        Call Grid_Coloum(grdLeave, True, False, 16, 64, "LvHead05", "", 60, "", 1)
        Call Grid_Coloum(grdLeave, True, False, 16, 64, "LvHead06", "", 60, "", 1)
        Call Grid_Coloum(grdLeave, True, False, 16, 64, "LvHead07", "", 60, "", 1)
        Call Grid_Coloum(grdLeave, True, False, 16, 64, "LvHead08", "", 60, "", 1)
        Call Grid_Coloum(grdLeave, True, False, 16, 64, "LvHead09", "", 60, "", 1)
        Call Grid_Coloum(grdLeave, True, False, 16, 64, "LvHead10", "", 60, "", 1)
        Call Grid_Coloum(grdLeave, True, False, 16, 64, "LvLopDays", "Loss Of Pay", 60, "", 1)
        For SbCnt = 0 To 10
            HdLvCode(SbCnt) = ""
        Next
        TotalLeavHead = 0
        txtFindBranch.Text = "ALL"
        txtFindDept.Text = "ALL"
        txtFindCatg.Text = "ALL"
        txtFindBranch.ReadOnly = True
        txtFindDept.ReadOnly = True
        txtFindCatg.ReadOnly = True
        gsSql = "select distinct a.cPrYear from BbPAGen..PrLeavAlw a where a.cDivCode='" & DivCode & "' order by a.cPrYear "
        gDataSetNavi.Clear()
        Call DataSet_Filling(gDataSetNavi, gsSql)
        NaviRowIndex = 0
    End Sub

    Public Sub GridStruct()
        TbLeave = New DataTable("LeaveAllowed")
        TbLeave.Columns.Add(New DataColumn("LvEnroll", GetType(String)))
        TbLeave.Columns.Add(New DataColumn("LvEmpName", GetType(String)))
        TbLeave.Columns.Add(New DataColumn("LvUserId", GetType(Single)))
        TbLeave.Columns.Add(New DataColumn("LvBranName", GetType(String)))
        TbLeave.Columns.Add(New DataColumn("LvDeptName", GetType(String)))
        TbLeave.Columns.Add(New DataColumn("LvCatgName", GetType(String)))
        TbLeave.Columns.Add(New DataColumn("LvTotDays", GetType(Single)))
        TbLeave.Columns.Add(New DataColumn("LvHead01", GetType(Single)))
        TbLeave.Columns.Add(New DataColumn("LvHead02", GetType(Single)))
        TbLeave.Columns.Add(New DataColumn("LvHead03", GetType(Single)))
        TbLeave.Columns.Add(New DataColumn("LvHead04", GetType(Single)))
        TbLeave.Columns.Add(New DataColumn("LvHead05", GetType(Single)))
        TbLeave.Columns.Add(New DataColumn("LvHead06", GetType(Single)))
        TbLeave.Columns.Add(New DataColumn("LvHead07", GetType(Single)))
        TbLeave.Columns.Add(New DataColumn("LvHead08", GetType(Single)))
        TbLeave.Columns.Add(New DataColumn("LvHead09", GetType(Single)))
        TbLeave.Columns.Add(New DataColumn("LvHead10", GetType(Single)))
        TbLeave.Columns.Add(New DataColumn("LvLopDays", GetType(Single)))
        TbLeave.Columns.Add(New DataColumn("LvTake01", GetType(Single)))
        TbLeave.Columns.Add(New DataColumn("LvTake02", GetType(Single)))
        TbLeave.Columns.Add(New DataColumn("LvTake03", GetType(Single)))
        TbLeave.Columns.Add(New DataColumn("LvTake04", GetType(Single)))
        TbLeave.Columns.Add(New DataColumn("LvTake05", GetType(Single)))
        TbLeave.Columns.Add(New DataColumn("LvTake06", GetType(Single)))
        TbLeave.Columns.Add(New DataColumn("LvTake07", GetType(Single)))
        TbLeave.Columns.Add(New DataColumn("LvTake08", GetType(Single)))
        TbLeave.Columns.Add(New DataColumn("LvTake09", GetType(Single)))
        TbLeave.Columns.Add(New DataColumn("LvTake10", GetType(Single)))
        TbLeave.Columns.Add(New DataColumn("LvLopTake", GetType(Single)))
        TbLeave.Columns.Add(New DataColumn("LvMode", GetType(String)))
        TbLeave.Columns.Add(New DataColumn("LvEmpCode", GetType(String)))
        grdLeave.DataSource = TbLeave
        grdLeave.Refresh()

        Call Grid_Coloum(grdLeave, True, True, 16, 16, "LvEnroll", "Enroll No", 80, "", 1)
        Call Grid_Coloum(grdLeave, True, True, 16, 16, "LvEmpName", "Employee Name", 200, "", 1)
        Call Grid_Coloum(grdLeave, True, False, 16, 64, "LvUserId", "User Id.", 80, "", 1)
        Call Grid_Coloum(grdLeave, True, True, 16, 16, "LvBranName", "Branch", 150, "", 1)
        Call Grid_Coloum(grdLeave, True, True, 16, 16, "LvDeptName", "Department", 150, "", 1)
        Call Grid_Coloum(grdLeave, True, True, 16, 16, "LvCatgName", "Category", 150, "", 1)
        Call Grid_Coloum(grdLeave, True, True, 16, 64, "LvTotDays", "Total Days", 60, "", 1)
        Call Grid_Coloum(grdLeave, True, True, 16, 64, "LvHead01", "", 60, "", 1)
        Call Grid_Coloum(grdLeave, True, True, 16, 64, "LvHead02", "", 60, "", 1)
        Call Grid_Coloum(grdLeave, True, True, 16, 64, "LvHead03", "", 60, "", 1)
        Call Grid_Coloum(grdLeave, True, True, 16, 64, "LvHead04", "", 60, "", 1)
        Call Grid_Coloum(grdLeave, True, True, 16, 64, "LvHead05", "", 60, "", 1)
        Call Grid_Coloum(grdLeave, True, True, 16, 64, "LvHead06", "", 60, "", 1)
        Call Grid_Coloum(grdLeave, True, True, 16, 64, "LvHead07", "", 60, "", 1)
        Call Grid_Coloum(grdLeave, True, True, 16, 64, "LvHead08", "", 60, "", 1)
        Call Grid_Coloum(grdLeave, True, True, 16, 64, "LvHead09", "", 60, "", 1)
        Call Grid_Coloum(grdLeave, True, True, 16, 64, "LvHead10", "", 60, "", 1)
        Call Grid_Coloum(grdLeave, True, True, 16, 64, "LvLopDays", "Loss Of Pay", 60, "", 1)
        Call Grid_Coloum(grdLeave, True, False, 16, 16, "LvTake01", "Take01", 0, "", 1)
        Call Grid_Coloum(grdLeave, True, False, 16, 16, "LvTake02", "Take02", 0, "", 1)
        Call Grid_Coloum(grdLeave, True, False, 16, 16, "LvTake03", "Take03", 0, "", 1)
        Call Grid_Coloum(grdLeave, True, False, 16, 16, "LvTake04", "Take04", 0, "", 1)
        Call Grid_Coloum(grdLeave, True, False, 16, 16, "LvTake05", "Take05", 0, "", 1)
        Call Grid_Coloum(grdLeave, True, False, 16, 16, "LvTake06", "Take06", 0, "", 1)
        Call Grid_Coloum(grdLeave, True, False, 16, 16, "LvTake07", "Take07", 0, "", 1)
        Call Grid_Coloum(grdLeave, True, False, 16, 16, "LvTake08", "Take08", 0, "", 1)
        Call Grid_Coloum(grdLeave, True, False, 16, 16, "LvTake09", "Take09", 0, "", 1)
        Call Grid_Coloum(grdLeave, True, False, 16, 16, "LvTake10", "Take10", 0, "", 1)
        Call Grid_Coloum(grdLeave, True, False, 16, 16, "LvLopTake", "Lop Taken", 0, "", 1)
        Call Grid_Coloum(grdLeave, True, False, 32, 32, "LvMode", "Mode", 80, "", 1)
        Call Grid_Coloum(grdLeave, True, False, 16, 16, "LvEmpCode", "EmpCode", 0, "", 1)
        grdLeave.Refresh()

        'BRANCH TABLE
        ContFindBran.Items.Clear()
        ContFindBran.Items.Add("ALL")
        ContFindBran.Items(0).Tag = "ALL"
        gsSql = "select * from BbPAGen..PrBranMas where cBranCode <> 'A0' order by cBranName "
        Sb = 1
        Dim gDataSetBran As New DataSet
        Call DataSet_Filling(gDataSetBran, gsSql)
        For Each dtRow As DataRow In gDataSetBran.Tables(0).Rows
            ContFindBran.Items.Add(dtRow("cBranName"))
            ContFindBran.Items(Sb).Tag = dtRow("cBranCode")
            Sb = Sb + 1
        Next

        'DEPARTMENT
        ContFindDept.Items.Clear()
        ContFindDept.Items.Add("ALL")
        ContFindDept.Items(0).Tag = "ALL"
        gsSql = "select * from BbPAGen..PrDeptMas where cDeptCode <> 'A0' order by cDeptName "
        Sb = 1
        Dim gDataSetDept As New DataSet
        Call DataSet_Filling(gDataSetDept, gsSql)
        For Each dtRow As DataRow In gDataSetDept.Tables(0).Rows
            ContFindDept.Items.Add(dtRow("cDeptName"))
            ContFindDept.Items(Sb).Tag = dtRow("cDeptCode")
            Sb = Sb + 1
        Next

        'CATEGORY
        ContFindCatg.Items.Clear()
        ContFindCatg.Items.Add("ALL")
        ContFindCatg.Items(0).Tag = "ALL"
        gsSql = "select cCatg, cCatgName from BbPAGen..PrCategory order by cCatgName"
        Sb = 1
        Dim gDataSetCatg As New DataSet
        Call DataSet_Filling(gDataSetCatg, gsSql)
        For Each dtRow As DataRow In gDataSetCatg.Tables(0).Rows
            ContFindCatg.Items.Add(dtRow("cCatgName"))
            ContFindCatg.Items(Sb).Tag = dtRow("cCatg")
            Sb += 1
        Next

    End Sub

    Public Sub pprNavi(ByVal pos As String)
        If gDataSetNavi.Tables(0).Rows.Count = 0 Then Exit Sub
        Select Case pos
            Case "FIRST"
                NaviRowIndex = 0
            Case "PREVIOUS"
                If NaviRowIndex <= 0 Then
                    MsgBox("First Record Reached..", vbInformation)
                    NaviRowIndex = 0
                Else
                    NaviRowIndex -= 1
                End If
            Case "NEXT"
                If NaviRowIndex >= gDataSetNavi.Tables(0).Rows.Count - 1 Then
                    MsgBox("Last Record Reached..", vbInformation)
                    NaviRowIndex = gDataSetNavi.Tables(0).Rows.Count - 1
                Else
                    NaviRowIndex += 1
                End If
            Case "LAST"
                NaviRowIndex = gDataSetNavi.Tables(0).Rows.Count - 1
        End Select
        Call Retrieve_Detail(gDataSetNavi.Tables(0).Rows(NaviRowIndex).Item("cPrYear"))
    End Sub

    Private Sub frmMasLeave_Deactivate(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Deactivate
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, False, False, False, False, False, False, False)
        Mode = ""
        MDI.ToolStripLabel1.Text = ""
        MDI.ToolStripLabel3.Text = ""
        MDI.MenuStrip.Visible = True
    End Sub


    Private Sub frmMasLeave_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.MdiParent = MDI
        Me.Dock = DockStyle.Fill
        Call GridStruct()
        Call pprReset()
        AddHandler grdLeave.EditingControlShowing, AddressOf grdLeave_EditingControlShowing
        MDI.ToolStripLabel1.Text = "YEARLY LEAVE CEILING"
        MDI.ToolStripLabel3.Text = ""
        MDI.MenuStrip.Visible = False
    End Sub

    Private Sub grdLeave_CellBeginEdit(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellCancelEventArgs) Handles grdLeave.CellBeginEdit
        If Mode = "MOD" And grdLeave.CurrentRow.Cells("LvMode").Value = "" Then
            grdLeave.CurrentRow.Cells("LvMode").Value = "MOD"
        End If
        If Mode = "ADD" Or Mode = "MOD" Then
            MDI.TsbSave.Enabled = False
        End If
    End Sub

    Private Sub grdLeave_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles grdLeave.CellClick
        If Mode = "DEL" Then
            If grdLeave.CurrentRow.Cells("LvMode").Value = "" Then
                grdLeave.CurrentRow.Cells("LvMode").Value = "DEL"
            Else
                grdLeave.CurrentRow.Cells("LvMode").Value = ""
            End If
        End If
    End Sub


    Private Sub CmbYr_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles CmbYr.KeyDown
        If e.KeyCode = 13 Then
            If CmbYr.SelectedIndex > -1 Then
                CmbYr.Enabled = False
                If Mode = "ADD" Then
                    Call GridFill()
                Else
                    Call Retrieve_Detail(Trim(CmbYr.Text))
                End If
            Else
                MessageBox.Show("Select the year...", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        End If
    End Sub

    Public Sub Retrieve_Detail(ByVal YearYear As String)
        tmpMode = Mode
        Call GridFill()
        Mode = ""
        gsSql = "select a.* from  BbPAGen..PrLeavAlw a where a.cDivCode='" & DivCode & "' and cPrYear = '" & YearYear _
                & "' and cLeaveNo not in ('A0','A1') and a.nAlwDay > 0 order by a.cEmpCode, a.cLeaveNo "
        Dim gDataSetRet As New DataSet
        Call DataSet_Filling(gDataSetRet, gsSql)
        If gDataSetRet.Tables(0).Rows.Count > 0 Then
            CmbYr.Items.Clear()
            CmbYr.Items.Add(gDataSetRet.Tables(0).Rows(0).Item("cPrYear"))
            CmbYr.SelectedIndex = 0
            For Each dtRow As DataRow In gDataSetRet.Tables(0).Rows
                SeekRow = TbLeave.Select("LvEmpCode = '" & dtRow("cEmpCode") & "' ", "LvEmpCode")
                If SeekRow.Length > 0 Then
                    For BbCnt = 1 To TotalLeavHead
                        If HdLvCode(BbCnt).Trim = dtRow("cLeaveNo").ToString.Trim Then
                            SeekRow(0).Item("LvHead" & Strings.Right("0" & BbCnt, 2)) = dtRow("nAlwDay")
                            SeekRow(0).Item("LvTake" & Strings.Right("0" & BbCnt, 2)) = dtRow("nTakeDay")
                            Exit For
                        End If
                    Next
                End If
            Next
        End If
        Mode = tmpMode
        Call TotLeave()
    End Sub

    Private Sub GridFill()
        FebLastDate = CDate(CmbYr.Text.Trim & "/03/01")
        FebLastDate = FebLastDate.AddDays(-1)
        'Inserting rows 
        gsSql = "select * from BbPAGen..PrParam "
        Dim gDataSetLimit As New DataSet
        Call DataSet_Filling(gDataSetLimit, gsSql)
        For Each dtRow As DataRow In gDataSetLimit.Tables(0).Rows
            lblDays.Visible = True
            lblDays.Text = "Limit: " & dtRow("nMaxLeav") & " Days"
            MaxDay = dtRow("nMaxLeav")
        Next
        TbLeave.Clear()
        gsSql = "select a.cEmpCode, a.cCardNo, a.cTickNo, a.cEmpName, b.cDeptName, c.cCatgName, d.cBranName, isnull((select max(nAlwDay) " _
                & "from BbPAGen..PrLeavAlw where cPrYear = '" & CmbYr.Text.Trim & "' AND cEmpCode = a.cEmpCode AND cLeaveNo = 'A0'),-1) as nAlwDay " _
                & "from BbPAGen..PrEmpMas a, BbPAGen..PrDeptMas b, BbPAGen..PrCategory c, BbPAGen..PrBranMas d  " _
                & "where year(a.lResignDate) >= (case when a.bWorking = 1 then 1900 else " & CmbYr.Text.Trim _
                & " end) and a.lJoinDate < '" & Val(CmbYr.Text) + 1 & "/01/01' and b.cDeptCode = a.cDeptCode and " _
                & "c.cCatg = a.cCatg AND d.cBranCode = a.cBranCode "
        If tmpMode = "DEL" Then
            gsSql = gsSql & " and a.cEmpCode not in (select distinct cEmpCode from BbPayRoll..PrAttnHead where cCatg = a.cCatg ) "
        End If
        gsSql = gsSql & " order by a.cEmpName "
        Dim gDataSetLeave As New DataSet
        Call DataSet_Filling(gDataSetLeave, gsSql)
        For Each dtRow As DataRow In gDataSetLeave.Tables(0).Rows
            Rws = TbLeave.NewRow()
            Rws.Item("LvUserId") = Val(dtRow("cCardNo"))
            Rws.Item("LvEmpName") = dtRow("cEmpName").ToString.Trim
            Rws.Item("LvEnroll") = dtRow("cTickNo").ToString.Trim
            Rws.Item("LvBranName") = dtRow("cBranName").ToString.Trim
            Rws.Item("LvDeptName") = dtRow("cDeptName").ToString.Trim
            Rws.Item("LvCatgName") = dtRow("cCatgName").ToString.Trim
            Rws.Item("LvTotDays") = 0
            If Mode = "ADD" Or Mode = "MOD" Then
                If dtRow("nAlwDay") = -1 Then
                    Rws.Item("LvMode") = "ADD"
                Else
                    Rws.Item("LvMode") = ""
                End If
            Else
                Rws.Item("LvMode") = ""
            End If
            Rws.Item("LvEmpCode") = dtRow("cEmpCode").ToString.Trim
            Rws.Item("LvHead01") = 0
            Rws.Item("LvHead02") = 0
            Rws.Item("LvHead03") = 0
            Rws.Item("LvHead04") = 0
            Rws.Item("LvHead05") = 0
            Rws.Item("LvHead06") = 0
            Rws.Item("LvHead07") = 0
            Rws.Item("LvHead08") = 0
            Rws.Item("LvHead09") = 0
            Rws.Item("LvHead10") = 0
            Rws.Item("LvLopDays") = 0
            Rws.Item("LvTake01") = 0
            Rws.Item("LvTake02") = 0
            Rws.Item("LvTake03") = 0
            Rws.Item("LvTake04") = 0
            Rws.Item("LvTake05") = 0
            Rws.Item("LvTake06") = 0
            Rws.Item("LvTake07") = 0
            Rws.Item("LvTake08") = 0
            Rws.Item("LvTake09") = 0
            Rws.Item("LvTake10") = 0
            Rws.Item("LvLopTake") = 0
            TbLeave.Rows.Add(Rws)
        Next

        'Inserting Columns  
        For SbCnt = 0 To 10
            HdLvCode(SbCnt) = ""   'zero array is not Using. we stat with 1st array
        Next
        Sb = 0
        TotalLeavHead = 0
        gsSql = "select distinct * from BbPAGen..PrLeavMas where cLeaveNo not in ('A0','A1') order by cLeavDesc "
        Dim gDataSetLvHead As New DataSet
        Call DataSet_Filling(gDataSetLvHead, gsSql)
        For Each dtRow As DataRow In gDataSetLvHead.Tables(0).Rows
            Sb += 1
            TotalLeavHead += 1
            Call Grid_Coloum(grdLeave, False, True, 16, 64, ("LvHead" & Strings.Right("0" & Sb, 2)), dtRow("cLeavDesc"), 60, "", 1)
            HdLvCode(Sb) = dtRow("cLeaveNo")
        Next
        grdLeave.Columns("LvLopDays").Visible = True
        If Mode = "MOD" Or Mode = "DEL" Then
            grdLeave.Columns("LvMode").Visible = True
        Else
            grdLeave.Columns("LvMode").Visible = False
        End If
        If Mode = "ADD" Then
            Call TotLeave()
        End If
    End Sub

    Private Sub grdLeave_CellEndEdit(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles grdLeave.CellEndEdit
        If Mode = "ADD" Or Mode = "MOD" Then
            GrRw = grdLeave.CurrentCell.RowIndex
            GrCl = grdLeave.CurrentCell.ColumnIndex
            If grdLeave.CurrentCell.ColumnIndex > 5 And grdLeave.CurrentCell.ColumnIndex < grdLeave.Columns.Count - 1 Then
                grdLeave.Rows(GrRw).Cells(GrCl).Value = Round(Val(grdLeave.Rows(GrRw).Cells(GrCl).Value), 2)
                If Int(Val(grdLeave.Rows(GrRw).Cells(GrCl).Value)) < Val(grdLeave.Rows(GrRw).Cells(GrCl).Value) Then
                    HalfDay = Val(grdLeave.Rows(GrRw).Cells(GrCl).Value) - Int(Val(grdLeave.Rows(GrRw).Cells(GrCl).Value))
                    If HalfDay <= 0.5 Then
                        HalfDay = 0.5
                    Else
                        HalfDay = 1
                    End If
                    grdLeave.Rows(GrRw).Cells(GrCl).Value = Round(Int(grdLeave.Rows(GrRw).Cells(GrCl).Value) + HalfDay, 2)
                End If
                If Val(grdLeave.Rows(GrRw).Cells(GrCl).Value) < 0 Then grdLeave.Rows(GrRw).Cells(GrCl).Value = 0

                If Val(grdLeave.Rows(GrRw).Cells(GrCl).Value) < Val(grdLeave.Rows(GrRw).Cells(GrCl + 11).Value) Then
                    grdLeave.Rows(GrRw).Cells(GrCl).Value = Val(grdLeave.Rows(GrRw).Cells(GrCl + 11).Value)
                    MsgBox("Already Leave Taken = " & Val(grdLeave.Rows(GrRw).Cells(GrCl + 11).Value) & " day(s). Should be Enter Leave Days >= " & Val(grdLeave.Rows(GrRw).Cells(GrCl + 11).Value))
                End If
                If MaxDay > 0 And Val(grdLeave.Rows(GrRw).Cells(5).Value) > MaxDay Then
                    MsgBox("Total Leave Days Exceed. Check It...")
                End If

                grdLeave.Rows(GrRw).Cells("LvTotDays").Value = grdLeave.Rows(GrRw).Cells("LvHead01").Value + grdLeave.Rows(GrRw).Cells("LvHead02").Value + grdLeave.Rows(GrRw).Cells("LvHead03").Value + grdLeave.Rows(GrRw).Cells("LvHead04").Value + grdLeave.Rows(GrRw).Cells("LvHead05").Value + grdLeave.Rows(GrRw).Cells("LvHead06").Value + grdLeave.Rows(GrRw).Cells("LvHead07").Value + grdLeave.Rows(GrRw).Cells("LvHead08").Value + grdLeave.Rows(GrRw).Cells("LvHead09").Value + grdLeave.Rows(GrRw).Cells("LvHead10").Value
                If FebLastDate.Day = 29 Then
                    grdLeave.Rows(GrRw).Cells("LvLopDays").Value = 366 - grdLeave.Rows(GrRw).Cells("LvTotDays").Value
                Else
                    grdLeave.Rows(GrRw).Cells("LvLopDays").Value = 365 - grdLeave.Rows(GrRw).Cells("LvTotDays").Value
                End If
                If grdLeave.Rows(GrRw).Cells("LvLopDays").Value < 0 Then
                    MsgBox("Please Check " & grdLeave.Rows(Sb).Cells(1).Value.ToString.Trim & "'s Total Leave Days ...")
                    Exit Sub
                End If
            End If
        End If
        MDI.TsbSave.Enabled = True
    End Sub

    Private Sub TotLeave()
        For Each dRow As DataRow In TbLeave.Rows
            dRow("LvTotDays") = dRow("LvHead01") + dRow("LvHead02") + dRow("LvHead03") + dRow("LvHead04") + dRow("LvHead05") + dRow("LvHead06") + dRow("LvHead07") + dRow("LvHead08") + dRow("LvHead09") + dRow("LvHead10")
            If FebLastDate.Day = 29 Then
                dRow("LvLopDays") = 366 - dRow("LvTotDays")
            Else
                dRow("LvLopDays") = 365 - dRow("LvTotDays")
            End If
        Next
    End Sub

    Private Sub grdLeave_CellEnter(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles grdLeave.CellEnter
        GrRw = grdLeave.CurrentCell.RowIndex
        GrCl = grdLeave.CurrentCell.ColumnIndex
    End Sub

    Private Sub grdLeave_EditingControlShowing(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewEditingControlShowingEventArgs) Handles grdLeave.EditingControlShowing
        'sfdsf
    End Sub

    Private Sub grdLeave_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles grdLeave.KeyPress
        If Mode = "ADD" Or Mode = "MOD" Then
            If grdLeave.CurrentCell.ReadOnly = False Then
                If Asc(e.KeyChar) = 22 Then
                    If grdLeave.SelectedCells(0).ColumnIndex <> grdLeave.SelectedCells(grdLeave.SelectedCells.Count - 1).ColumnIndex Then
                        MessageBox.Show("Should be Select Single column. Multi Column Copy has Not Working Properly...")
                        Exit Sub
                    End If
                    If grdLeave.CurrentCell.ReadOnly = False Then
                        CpyInt = grdLeave.SelectedCells(grdLeave.SelectedCells.Count - 1).Value
                        For SbCnt = 0 To grdLeave.SelectedCells.Count - 2
                            If grdLeave.SelectedCells(SbCnt).ReadOnly = False Then
                                grdLeave.SelectedCells(SbCnt).Value = CpyInt
                                SelRow = grdLeave.SelectedCells(SbCnt).RowIndex
                                grdLeave.Rows(SelRow).Cells("LvTotDays").Value = grdLeave.Rows(SelRow).Cells("LvHead01").Value + grdLeave.Rows(SelRow).Cells("LvHead02").Value + grdLeave.Rows(SelRow).Cells("LvHead03").Value + grdLeave.Rows(SelRow).Cells("LvHead04").Value + grdLeave.Rows(SelRow).Cells("LvHead05").Value + grdLeave.Rows(SelRow).Cells("LvHead06").Value + grdLeave.Rows(SelRow).Cells("LvHead07").Value + grdLeave.Rows(SelRow).Cells("LvHead08").Value + grdLeave.Rows(SelRow).Cells("LvHead09").Value + grdLeave.Rows(SelRow).Cells("LvHead10").Value
                                If FebLastDate.Day = 29 Then
                                    grdLeave.Rows(SelRow).Cells("LvLopDays").Value = 366 - grdLeave.Rows(SelRow).Cells("LvTotDays").Value
                                Else
                                    grdLeave.Rows(SelRow).Cells("LvLopDays").Value = 365 - grdLeave.Rows(SelRow).Cells("LvTotDays").Value
                                End If
                                If Mode = "MOD" And grdLeave.Rows(SelRow).Cells("LvMode").Value = "" Then
                                    grdLeave.Rows(SelRow).Cells("LvMode").Value = "MOD"
                                End If
                            End If
                        Next
                    End If
                End If
            End If
        End If
    End Sub

    Private Sub ContBran_ItemClicked(ByVal sender As Object, ByVal e As System.Windows.Forms.ToolStripItemClickedEventArgs) Handles ContFindBran.ItemClicked
        If Mode = "ADD" Or Mode = "MOD" Then
            txtFindBranch.Text = e.ClickedItem.Text.Trim
            Call PlanRow_Filter()
        End If
    End Sub

    Private Sub ContDept_ItemClicked(ByVal sender As Object, ByVal e As System.Windows.Forms.ToolStripItemClickedEventArgs) Handles ContFindDept.ItemClicked
        If Mode = "ADD" Or Mode = "MOD" Then
            txtFindDept.Text = e.ClickedItem.Text.Trim
            Call PlanRow_Filter()
        End If
    End Sub


    Private Sub PlanRow_Filter()
        Try
            QryFilter = ""
            'EMPLOYEE NAME
            If txtFindEmpl.Text.Trim <> "" Then
                QryFilter = "LvEmpName like '%" & txtFindEmpl.Text.Trim & "%'"
            End If
            'ENROLL NO
            If txtFindEnroll.Text.Trim <> "" Then
                If QryFilter.Trim = "" Then
                    QryFilter = "LvEnroll like '%" & txtFindEnroll.Text.Trim & "%'"
                Else
                    QryFilter = QryFilter & " AND LvEnroll like '%" & txtFindEnroll.Text.Trim & "%'"
                End If
            End If

            'BRANCH FILTER
            If txtFindBranch.Text.Trim <> "ALL" Then
                If QryFilter.Trim = "" Then
                    QryFilter = "LvBranName = '" & txtFindBranch.Text.Trim & "'"
                Else
                    QryFilter = QryFilter & " AND LvBranName = '" & txtFindBranch.Text.Trim & "'"
                End If
            End If
            'DEPARTMENT FILTER
            If txtFindDept.Text.Trim <> "ALL" Then
                If QryFilter.Trim = "" Then
                    QryFilter = "LvDeptName = '" & txtFindDept.Text.Trim & "'"
                Else
                    QryFilter = QryFilter & " AND LvDeptName = '" & txtFindDept.Text.Trim & "'"
                End If
            End If
            'CATEGORY FILTER
            If txtFindCatg.Text.Trim <> "ALL" Then
                If QryFilter.Trim = "" Then
                    QryFilter = "LvCatgName = '" & txtFindCatg.Text.Trim & "'"
                Else
                    QryFilter = QryFilter & " AND LvCatgName = '" & txtFindCatg.Text.Trim & "'"
                End If
            End If

            If QryFilter.Trim = "" Then
                TbLeave.DefaultView.RowFilter = Nothing
            Else
                TbLeave.DefaultView.RowFilter = QryFilter
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub txtEmpl_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtFindEmpl.TextChanged, txtFindEnroll.TextChanged
        If Mode = "MOD" Or Mode = "ADD" Then
            Call PlanRow_Filter()
        End If
    End Sub

    Private Sub ContFindCatg_ItemClicked(ByVal sender As Object, ByVal e As System.Windows.Forms.ToolStripItemClickedEventArgs) Handles ContFindCatg.ItemClicked
        If Mode = "ADD" Or Mode = "MOD" Then
            txtFindCatg.Text = e.ClickedItem.Text.Trim
            Call PlanRow_Filter()
        End If
    End Sub
End Class