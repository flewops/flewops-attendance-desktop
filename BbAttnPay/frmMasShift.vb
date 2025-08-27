Public Class frmMasShift
    Dim TbShiftDetl As DataTable
    Dim dRow As DataRow
    Dim ShiftCd As String
    Dim Sb, Bb, Kb As Integer
    Dim SfSfCdCd As String
    Dim SnSn As Single
    Dim LastGroup As String
    Dim GroupCount As Integer

    Public Sub GridStruct()
        TbShiftDetl = New DataTable("Shift")
        TbShiftDetl.Columns.Add(New DataColumn("SfSNo", GetType(Single)))
        TbShiftDetl.Columns.Add(New DataColumn("SfName", GetType(String)))
        TbShiftDetl.Columns.Add(New DataColumn("SfStDate", GetType(String)))
        TbShiftDetl.Columns.Add(New DataColumn("SfSf", GetType(String)))
        TbShiftDetl.Columns.Add(New DataColumn("SfAlice", GetType(String)))
        TbShiftDetl.Columns.Add(New DataColumn("SfStTm", GetType(String)))
        TbShiftDetl.Columns.Add(New DataColumn("SfEdTm", GetType(String)))
        TbShiftDetl.Columns.Add(New DataColumn("SfTotMin", GetType(Single)))
        TbShiftDetl.Columns.Add(New DataColumn("SfStBk", GetType(String)))
        TbShiftDetl.Columns.Add(New DataColumn("SfEdBk", GetType(String)))
        TbShiftDetl.Columns.Add(New DataColumn("SfBkMin", GetType(Single)))
        TbShiftDetl.Columns.Add(New DataColumn("mode", GetType(String)))
        TbShiftDetl.Columns.Add(New DataColumn("SfCode", GetType(String)))
        TbShiftDetl.Columns.Add(New DataColumn("SfOtAllowed", GetType(String)))
        TbShiftDetl.Columns.Add(New DataColumn("SfOtMin", GetType(Single)))
        grdShift.DataSource = TbShiftDetl
        grdShift.Refresh()

        Call Grid_Coloum(grdShift, True, True, 64, 64, "SfSNo", "SNo", 60)
        Call Grid_Coloum(grdShift, True, True, 16, 16, "SfName", "Shift Group Name", 300)
        Call Grid_Coloum(grdShift, True, False, 32, 32, "SfStDate", "Effect From", 100)
        Call Grid_Coloum(grdShift, True, True, 32, 32, "SfSf", "Shift", 60)
        Call Grid_Coloum(grdShift, True, True, 32, 32, "SfAlice", "Alice", 60)
        Call Grid_Coloum(grdShift, True, True, 32, 32, "SfStTm", "Shift Start Time", 60)
        Call Grid_Coloum(grdShift, True, True, 32, 32, "SfEdTm", "Shift End Time", 90)
        Call Grid_Coloum(grdShift, True, True, 32, 32, "SfTotMin", "Shift Minute", 60)
        Call Grid_Coloum(grdShift, True, True, 32, 32, "SfStBk", "Brake Start Time", 90)
        Call Grid_Coloum(grdShift, True, True, 32, 32, "SfEdBk", "Brake End Time", 90)
        Call Grid_Coloum(grdShift, True, True, 32, 32, "SfBkMin", "Brake Minute", 60)
        Call Grid_Coloum(grdShift, True, False, 32, 32, "mode", "mode", 0)
        Call Grid_Coloum(grdShift, True, False, 32, 32, "SfCode", "SfCode", 0)
        Call Grid_Coloum(grdShift, True, True, 32, 32, "SfOtAllowed", "O.T. Allowed", 80)
        Call Grid_Coloum(grdShift, True, True, 32, 32, "SfOtMin", "OT Minimum", 60)
        grdShift.Columns("SfSNo").DefaultCellStyle.Format = "#.0"
        grdShift.Refresh()
    End Sub

    Public Sub pprReset()
        Call Frm_Clear(Me)
        Call Mdi_ToolBar_Ctrl(True, True, True, False, False, False, True, True, True, True, True, True)
        MDI.ToolStripLabel3.Text = ""
        pnlData.Visible = False
        TbShiftDetl.Clear()
        grdShift.Refresh()
        LastGroup = ""
        GroupCount = 0
        SnSn = 0
        gsSql = "select a.* from BbAtten..PrShiftMas a order by a.cShift "
        Dim gDataSetShift As New DataSet
        Call DataSet_Filling(gDataSetShift, gsSql)
        For Each dtRow As DataRow In gDataSetShift.Tables(0).Rows
            dRow = TbShiftDetl.NewRow
            If Strings.Mid(dtRow("cShift"), 2, 1) <> LastGroup.Trim Then
                LastGroup = Strings.Mid(dtRow("cShift"), 2, 1)
                GroupCount += 1
                SnSn = GroupCount + 0.1
            Else
                SnSn += 0.1
            End If
            dRow("SfSNo") = SnSn
            dRow("SfName") = dtRow("cShiftName")
            dRow("SfStDate") = Format(dtRow("lEffDate"), "dd/MM/yyyy")
            dRow("SfSf") = Strings.Right(dtRow("cShift"), 1)
            dRow("SfAlice") = dtRow("cAlice")
            dRow("SfStTm") = dtRow("cStTime")
            dRow("SfEdTm") = dtRow("cEdTime")
            dRow("SfTotMin") = dtRow("nDurTime")
            dRow("SfStBk") = dtRow("cMBrkFr")
            dRow("SfEdBk") = dtRow("cMBrkTo")
            dRow("SfBkMin") = dtRow("nMBrkTime")
            dRow("mode") = ""
            dRow("SfCode") = dtRow("cShift")
            dRow("SfOtAllowed") = IIf(dtRow("cOtAllowed"), "YES", "NO")
            dRow("SfOtMin") = dtRow("nOtMinimum")
            TbShiftDetl.Rows.Add(dRow)
        Next
        Call AttnGridFill()
    End Sub

    Public Sub pprNew()
        Call Frm_Clear(Me)
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, True, True, False, False, False, False, False)
        MDI.ToolStripLabel3.Text = "NEW"
        grdShift.Refresh()
        pnlData.Visible = True
        pnlData.BackColor = Color.DarkOrange
        chkA.Checked = True
        chkA.Enabled = True
        chkB.Checked = True
        ChkC.Checked = True
        chkB.Checked = False
        ChkC.Checked = False
        txtSfMin01.ReadOnly = True
        txtSfMin02.ReadOnly = True
        txtSfMin03.ReadOnly = True
        dtpBkEd01.Enabled = False
        dtpBkEd02.Enabled = False
        dtpBkEd03.Enabled = False
        dtpEff.Value = CDate(Year(gdProcessDate) & "/01/01")
        chkA.Checked = False
        chkB.Checked = False
        ChkC.Checked = False
        dtpSfSt01.Value = Format(Now, "yyyy/MM/dd 00:00:00")
        dtpSfSt02.Value = Format(Now, "yyyy/MM/dd 00:00:00")
        dtpSfSt03.Value = Format(Now, "yyyy/MM/dd 00:00:00")
        dtpSfEd01.Value = Format(Now, "yyyy/MM/dd 00:00:00")
        dtpSfEd02.Value = Format(Now, "yyyy/MM/dd 00:00:00")
        dtpSfEd03.Value = Format(Now, "yyyy/MM/dd 00:00:00")
        dtpBkSt01.Value = Format(Now, "yyyy/MM/dd 00:00:00")
        dtpBkSt02.Value = Format(Now, "yyyy/MM/dd 00:00:00")
        dtpBkSt03.Value = Format(Now, "yyyy/MM/dd 00:00:00")
        dtpBkEd01.Value = Format(Now, "yyyy/MM/dd 00:00:00")
        dtpBkEd02.Value = Format(Now, "yyyy/MM/dd 00:00:00")
        dtpBkEd03.Value = Format(Now, "yyyy/MM/dd 00:00:00")
        txtSfMin01.Text = ""
        txtSfMin02.Text = ""
        txtSfMin03.Text = ""
        txtBkMin01.Text = ""
        txtBkMin02.Text = ""
        txtBkMin03.Text = ""
        txtAliceA.Text = ""
        txtAliceB.Text = ""
        txtAliceC.Text = ""
        txtGroup.Focus()
    End Sub

    Public Sub pprPlus()
        ''If Mode = "ADD" Then
        ''End If
    End Sub

    Public Sub pprMinus()
        ''For Each dRow As DataRow In TbShiftDetl.Select
        ''    If dRow("SNo") = grdShift.Rows.Count And dRow("mode") = "ADD" Then
        ''        dRow.Delete()
        ''    End If
        ''    TbShiftDetl.AcceptChanges()
        ''    grdShift.Refresh()
        ''Next
    End Sub

    Public Sub pprModify()
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, True, True, False, False, False, False, False)
        MDI.ToolStripLabel3.Text = "MODIFICATION"
    End Sub

    Public Sub pprFind()
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, False, True, False, False, False, False, False)
        'MDI.ToolStripLabel3.Text = "FIND"
    End Sub

    Public Sub pprSave()
        If Mode = "ADD" Or Mode = "MOD" Then
            txtGroup.Focus()
            If txtGroup.Text.Trim = "" Then MessageBox.Show("Should be Enter Shift Group Name...") : Exit Sub
            If chkA.Checked Then
                If txtAliceA.Text.Trim = "" Then MessageBox.Show("Should be Enter Shift Alice name in 'A' shift...") : Exit Sub
                If Val(txtSfMin01.Text) < 200 Then MessageBox.Show("The A Shift Total Shift Time is below 200 minute check It...") : Exit Sub
                If Val(txtSfMin01.Text) > 1100 Then MessageBox.Show("The A Shift Total Shift Time is above 1100 minute check It..") : Exit Sub
            End If
            If chkB.Checked Then
                If txtAliceB.Text.Trim = "" Then MessageBox.Show("Should be Enter Shift Alice name in 'B' shift...") : Exit Sub
                If Val(txtSfMin02.Text) < 200 Then MessageBox.Show("The B Shift Total Shift Time is below 200 minute check It...") : Exit Sub
                If Val(txtSfMin02.Text) > 1100 Then MessageBox.Show("The B Shift Total Shift Time is above 1100 minute check It..") : Exit Sub
            End If
            If ChkC.Checked Then
                If txtAliceC.Text.Trim = "" Then MessageBox.Show("Should be Enter Shift Alice name in 'C' shift...") : Exit Sub
                If Val(txtSfMin02.Text) < 200 Then MessageBox.Show("The C Shift Total Shift Time is below 200 minute check It...") : Exit Sub
                If Val(txtSfMin02.Text) > 1100 Then MessageBox.Show("The C Shift Total Shift Time is above 1100 minute check It..") : Exit Sub
            End If
            If chkOt.Checked Then
                If Val(txtOt.Text) <= 0 Then MessageBox.Show("Should be Enter O.T.Minimum minute...") : Exit Sub
                If Val(txtOt.Text) < 15 Then txtOt.Text = 15
                If Val(txtOt.Text) > 120 Then txtOt.Text = 120
            End If
        End If

        If Mode = "ADD" Or Mode = "MOD" Then
            If Mode = "ADD" Then
                SfSfCdCd = ""
                gsSql = "select isnull(max(cShift),'') from BbAtten..PrShiftMas "
                Dim gDataSetMax As New DataSet
                Call DataSet_Filling(gDataSetMax, gsSql)
                If gDataSetMax.Tables(0).Rows.Count > 0 Then
                    SfSfCdCd = Strings.Left(gDataSetMax.Tables(0).Rows(0).Item(0).ToString.Trim, 2)
                End If
                SfSfCdCd = Next_Code(SfSfCdCd, 2)
            ElseIf Mode = "MOD" Then
                gsSql = "delete from BbAtten..PrShiftMas where left(cShift,2) = '" & SfSfCdCd & "'"
                LineDeleteAdapeter(gsSql)
            End If
            If chkA.Checked Then
                gsSql = "insert into BbAtten..PrShiftMas(cDivCode, cShiftName, lEffDate, cShift, cStTime, cEdTime, " _
                        & "nDurTime, nMBrkTime, cMBrkFr, cMBrkTo, nFBrkMin, cFBrkFr, cFBrkTo, " _
                        & "nSBrkMin, cSBrkFr, cSBrkTo, cDayCalc, cAlice, cOtAllowed, nOtMinimum) values ('" _
                        & DivCode & "','" & txtGroup.Text.ToUpper.Trim _
                        & "','" & Format(dtpEff.Value, "yyyy/MM/dd") & "','" & SfSfCdCd & "A" & "','" _
                        & Format(dtpSfSt01.Value, "HH:mm:ss") & "','" & Format(dtpSfEd01.Value, "HH:mm:ss") _
                        & "'," & Val(txtSfMin01.Text) & "," & Val(txtBkMin01.Text) _
                        & ",'" & Format(dtpBkSt01.Value, "HH:mm:ss") & "','" & Format(dtpBkEd01.Value, "HH:mm:ss") _
                        & "',0,'','',0,'','','" & IIf(dtpSfSt01.Value.Hour < 5, "N", "C") _
                        & "','" & txtAliceA.Text.ToUpper.Trim & "','" & IIf(chkOt.Checked, 1, 0) & "'," _
                        & Val(txtOt.Text) & ")"
                LineInsertAdapeter(gsSql)
            End If
            If chkB.Checked Then
                gsSql = "insert into BbAtten..PrShiftMas(cDivCode, cShiftName, lEffDate, cShift, cStTime, cEdTime, " _
                        & "nDurTime, nMBrkTime, cMBrkFr, cMBrkTo, nFBrkMin, cFBrkFr, cFBrkTo, " _
                        & "nSBrkMin, cSBrkFr, cSBrkTo, cDayCalc, cAlice, cOtAllowed, nOtMinimum) values ('" _
                        & DivCode & "','" & txtGroup.Text.ToUpper.Trim _
                        & "','" & Format(dtpEff.Value, "yyyy/MM/dd") & "','" & SfSfCdCd & "B" & "','" _
                        & Format(dtpSfSt02.Value, "HH:mm:ss") & "','" & Format(dtpSfEd02.Value, "HH:mm:ss") _
                        & "'," & Val(txtSfMin02.Text) & "," & Val(txtBkMin02.Text) _
                        & ",'" & IIf(Val(txtBkMin02.Text) > 0, Format(dtpBkSt02.Value, "HH:mm:ss"), "") _
                        & "','" & IIf(Val(txtBkMin02.Text) > 0, Format(dtpBkEd02.Value, "HH:mm:ss"), "") _
                        & "',0,'','',0,'','','" & IIf(dtpSfSt02.Value.Hour < 5, "N", "C") _
                        & "','" & txtAliceB.Text.ToUpper.Trim & "','" & IIf(chkOt.Checked, 1, 0) & "'," _
                        & Val(txtOt.Text) & ")"
                LineInsertAdapeter(gsSql)
            End If
            If ChkC.Checked Then
                gsSql = "insert into BbAtten..PrShiftMas(cDivCode, cShiftName, lEffDate, cShift, cStTime, cEdTime, " _
                        & "nDurTime, nMBrkTime, cMBrkFr, cMBrkTo, nFBrkMin, cFBrkFr, cFBrkTo, " _
                        & "nSBrkMin, cSBrkFr, cSBrkTo, cDayCalc, cAlice, cOtAllowed, nOtMinimum) values ('" & DivCode _
                        & "','" & txtGroup.Text.ToUpper.Trim _
                        & "','" & Format(dtpEff.Value, "yyyy/MM/dd") & "','" & SfSfCdCd & "C" & "','" _
                        & Format(dtpSfSt03.Value, "HH:mm:ss") & "','" & Format(dtpSfEd03.Value, "HH:mm:ss") _
                        & "'," & Val(txtSfMin03.Text) & "," & Val(txtBkMin03.Text) _
                        & ",'" & IIf(Val(txtBkMin03.Text) > 0, Format(dtpBkSt03.Value, "HH:mm:ss"), "") _
                        & "','" & IIf(Val(txtBkMin03.Text) > 0, Format(dtpBkEd03.Value, "HH:mm:ss"), "") _
                        & "',0,'','',0,'','','" & IIf(dtpSfSt03.Value.Hour < 5, "N", "C") _
                        & "','" & txtAliceC.Text.ToUpper.Trim & "','" & IIf(chkOt.Checked, 1, 0) & "'," _
                        & Val(txtOt.Text) & ")"
                LineInsertAdapeter(gsSql)
            End If
            If Mode = "ADD" Then
                Call MsgFlash("Record Successfully Inserted...", Me)
            ElseIf Mode = "MOD" Then
                Call MsgFlash("Record Successfully Modified...", Me)
            End If
        ElseIf Mode = "DEL" Then
            gsSql = "select * from BbAtten..PrInOutPun where left(cSfCode,2) = '" & SfSfCdCd & "'"
            Dim gDataSetChk As New DataSet
            Call DataSet_Filling(gDataSetChk, gsSql)
            If gDataSetChk.Tables(0).Rows.Count = 0 Then
                gsSql = "delete from BbAtten..PrShiftMas where left(cShift,2) = '" & SfSfCdCd & "'"
                LineDeleteAdapeter(gsSql)
                Call MsgFlash("Record Sucessfully Deleted...", Me)
            Else
                MessageBox.Show("The Shift in Use. Deletion Not Allowed....")
                Call pprReset()
            End If
        End If
    End Sub

    Public Sub pprDelete()
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, True, True, False, False, False, False, False)
        MDI.ToolStripLabel3.Text = "DELETE"
        gsSql = "select distinct cShift, cShiftName from BbAtten..PrShiftMas " _
                & "where right(cShift,1) = 'A' and " _
                & " cShift not in (select distinct cSfCode from BbAtten..PrInOutPun) " _
                & " union select cShift, cShiftName from BbAtten..PrShiftMas " _
                & "where left(cShift,1) = 'G' and cShift not in (select distinct cSfCode " _
                & "from BbAtten..PrInOutPun) order by cShiftName "
    End Sub

    Private Sub frmSetShift_Deactivate(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Deactivate
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, False, False, False, False, False, False, False)
        Mode = ""
        MDI.ToolStripLabel1.Text = ""
        MDI.ToolStripLabel3.Text = ""
        MDI.MenuStrip.Visible = True
    End Sub

    Private Sub frmSetBrn_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.MdiParent = MDI
        Me.Dock = DockStyle.Fill
        MDI.ToolStripLabel1.Text = "SHIFT MASTER"
        MDI.ToolStripLabel3.Text = ""
        MDI.MenuStrip.Visible = False
        Call Frm_Clear(Me)
        Call GridStruct()
        Call pprReset()
    End Sub

    Public Sub pprNavi(ByVal pos As String)
        'sdsfsd
    End Sub

    Private Sub Retrieve_Detail(ByVal ShiftGroup As String)
        gsSql = "select * from BbAtten..PrShiftMas where left(cShift,2) = '" & Strings.Left(ShiftGroup, 2) & "'"
        Dim gDataSetRet As New DataSet
        Call DataSet_Filling(gDataSetRet, gsSql)
        SfSfCdCd = Strings.Left(ShiftGroup, 2)
        pnlData.Visible = True
        pnlData.BackColor = Color.DarkOrange
        dtpSfSt02.Enabled = False
        dtpSfSt03.Enabled = False
        dtpSfEd02.Enabled = False
        dtpSfEd03.Enabled = False
        dtpBkSt02.Enabled = False
        dtpBkSt03.Enabled = False
        dtpBkEd02.Enabled = False
        dtpBkEd03.Enabled = False
        txtSfMin01.ReadOnly = True
        txtSfMin02.ReadOnly = True
        txtSfMin03.ReadOnly = True
        chkA.Checked = False
        chkB.Checked = False
        ChkC.Checked = False
        dtpSfSt01.Value = Format(Now, "yyyy/MM/dd 00:00:00")
        dtpSfSt02.Value = Format(Now, "yyyy/MM/dd 00:00:00")
        dtpSfSt03.Value = Format(Now, "yyyy/MM/dd 00:00:00")
        dtpSfEd01.Value = Format(Now, "yyyy/MM/dd 00:00:00")
        dtpSfEd02.Value = Format(Now, "yyyy/MM/dd 00:00:00")
        dtpSfEd03.Value = Format(Now, "yyyy/MM/dd 00:00:00")
        dtpBkSt01.Value = Format(Now, "yyyy/MM/dd 00:00:00")
        dtpBkSt02.Value = Format(Now, "yyyy/MM/dd 00:00:00")
        dtpBkSt03.Value = Format(Now, "yyyy/MM/dd 00:00:00")
        dtpBkEd01.Value = Format(Now, "yyyy/MM/dd 00:00:00")
        dtpBkEd02.Value = Format(Now, "yyyy/MM/dd 00:00:00")
        dtpBkEd03.Value = Format(Now, "yyyy/MM/dd 00:00:00")
        txtSfMin01.Text = ""
        txtSfMin02.Text = ""
        txtSfMin03.Text = ""
        txtBkMin01.Text = ""
        txtBkMin02.Text = ""
        txtBkMin03.Text = ""
        txtAliceA.Text = ""
        txtAliceB.Text = ""
        txtAliceC.Text = ""
        For Each dtRow As DataRow In gDataSetRet.Tables(0).Rows
            txtGroup.Text = dtRow("cShiftName").ToString.Trim
            chkOt.Checked = dtRow("cOtAllowed")
            txtOt.Text = dtRow("nOtMinimum").ToString.Trim
            If Strings.Right(dtRow("cShift").ToString.Trim, 1) = "A" Then
                chkA.Checked = True
                txtAliceA.Text = dtRow("cAlice").ToString.Trim
                dtpSfSt01.Value = Format(Now, ("yyyy/MM/dd " & dtRow("cStTime").ToString.Trim))
                dtpSfEd01.Value = Format(Now, ("yyyy/MM/dd " & dtRow("cEdTime").ToString.Trim))
                txtSfMin01.Text = dtRow("nDurTime").ToString.Trim
                dtpBkSt01.Value = Format(Now, ("yyyy/MM/dd " & dtRow("cMBrkFr").ToString.Trim))
                dtpBkEd01.Value = Format(Now, ("yyyy/MM/dd " & dtRow("cMBrkTo").ToString.Trim))
                txtBkMin01.Text = dtRow("nMBrkTime").ToString.Trim
            ElseIf Strings.Right(dtRow("cShift").ToString.Trim, 1) = "B" Then
                chkB.Checked = True
                txtAliceB.Text = dtRow("cAlice").ToString.Trim
                dtpSfSt02.Value = Format(Now, ("yyyy/MM/dd " & dtRow("cStTime").ToString.Trim))
                dtpSfEd02.Value = Format(Now, ("yyyy/MM/dd " & dtRow("cEdTime").ToString.Trim))
                txtSfMin02.Text = dtRow("nDurTime").ToString.Trim
                dtpBkSt02.Value = Format(Now, ("yyyy/MM/dd " & dtRow("cMBrkFr").ToString.Trim))
                dtpBkEd02.Value = Format(Now, ("yyyy/MM/dd " & dtRow("cMBrkTo").ToString.Trim))
                txtBkMin02.Text = dtRow("nMBrkTime").ToString.Trim
            ElseIf Strings.Right(dtRow("cShift").ToString.Trim, 1) = "C" Then
                ChkC.Checked = True
                txtAliceC.Text = dtRow("cAlice").ToString.Trim
                dtpSfSt03.Value = Format(Now, ("yyyy/MM/dd " & dtRow("cStTime").ToString.Trim))
                dtpSfEd03.Value = Format(Now, ("yyyy/MM/dd " & dtRow("cEdTime").ToString.Trim))
                txtSfMin03.Text = dtRow("nDurTime").ToString.Trim
                dtpBkSt03.Value = Format(Now, ("yyyy/MM/dd " & dtRow("cMBrkFr").ToString.Trim))
                dtpBkEd03.Value = Format(Now, ("yyyy/MM/dd " & dtRow("cMBrkTo").ToString.Trim))
                txtBkMin03.Text = dtRow("nMBrkTime").ToString.Trim
            End If
        Next
    End Sub

    Private Sub chkA_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkA.CheckedChanged
        If Mode = "ADD" Or Mode = "MOD" Then
            If chkA.Checked = False Then
                chkA.Checked = True
            End If
        End If
    End Sub

    Private Sub chkB_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkB.CheckedChanged
        If Mode = "ADD" Or Mode = "MOD" Or Mode = "DEL" Then
            If chkB.Checked Then
                txtAliceB.ReadOnly = False
                txtSfMin02.ReadOnly = True
                txtBkMin02.ReadOnly = False
                dtpSfSt02.Enabled = True
                dtpSfEd02.Enabled = True
                dtpBkSt02.Enabled = True
            Else
                txtAliceB.ReadOnly = True
                txtSfMin02.ReadOnly = True
                txtBkMin02.ReadOnly = True
                dtpSfSt02.Enabled = False
                dtpSfEd02.Enabled = False
                dtpBkSt02.Enabled = False
            End If
        End If
    End Sub

    Private Sub ChkC_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ChkC.CheckedChanged
        If Mode = "ADD" Or Mode = "MOD" Or Mode = "DEL" Then
            If ChkC.Checked Then
                txtAliceC.ReadOnly = False
                txtSfMin03.ReadOnly = True
                txtBkMin03.ReadOnly = False
                dtpSfSt03.Enabled = True
                dtpSfEd03.Enabled = True
                dtpBkSt03.Enabled = True
            Else
                txtAliceC.ReadOnly = True
                txtSfMin03.ReadOnly = True
                txtBkMin03.ReadOnly = True
                dtpSfSt03.Enabled = False
                dtpSfEd03.Enabled = False
                dtpBkSt03.Enabled = False
            End If
        End If
    End Sub

    Private Sub chkOt_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkOt.CheckedChanged
        If chkOt.Checked Then
            txtOt.ReadOnly = False
        Else
            txtOt.ReadOnly = True
            txtOt.Text = 0
        End If
    End Sub

    Private Sub dtpBkEd01_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles dtpBkEd01.KeyDown, txtSfMin01.KeyDown, txtBkMin01.KeyDown, txtAliceB.KeyDown, txtAliceA.KeyDown, dtpSfSt01.KeyDown, dtpSfEd01.KeyDown, dtpEff.KeyDown, dtpBkSt01.KeyDown, chkB.KeyDown, chkA.KeyDown, txtSfMin03.KeyDown, txtSfMin02.KeyDown, txtBkMin03.KeyDown, txtBkMin02.KeyDown, txtAliceC.KeyDown, dtpSfSt03.KeyDown, dtpSfSt02.KeyDown, dtpSfEd03.KeyDown, dtpSfEd02.KeyDown, dtpBkSt03.KeyDown, dtpBkSt02.KeyDown, dtpBkEd03.KeyDown, dtpBkEd02.KeyDown, ChkC.KeyDown, txtGroup.KeyDown, txtOt.KeyDown, chkOt.KeyDown
        If e.KeyCode = Keys.Enter Then SendKeys.Send("{TAB}")
    End Sub

    Private Sub dtpSfEd01_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles dtpSfEd01.Leave
        If Mode = "ADD" Or Mode = "MOD" Then
            txtSfMin01.Text = DateDiff(DateInterval.Minute, dtpSfSt01.Value, dtpSfEd01.Value)
            If Val(txtSfMin01.Text) < 0 Then
                txtSfMin01.Text = 1440 + Val(txtSfMin01.Text)
            End If
        End If
    End Sub

    Private Sub dtpSfEd02_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles dtpSfEd02.Leave
        If Mode = "ADD" Or Mode = "MOD" Then
            txtSfMin02.Text = DateDiff(DateInterval.Minute, dtpSfSt02.Value, dtpSfEd02.Value)
            If Val(txtSfMin02.Text) < 0 Then
                txtSfMin02.Text = 1440 + Val(txtSfMin02.Text)
            End If
        End If
    End Sub

    Private Sub dtpSfEd03_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles dtpSfEd03.Leave
        If Mode = "ADD" Or Mode = "MOD" Then
            txtSfMin03.Text = DateDiff(DateInterval.Minute, dtpSfSt03.Value, dtpSfEd03.Value)
            If Val(txtSfMin03.Text) < 0 Then
                txtSfMin03.Text = 1440 + Val(txtSfMin03.Text)
            End If
        End If
    End Sub

    Private Sub txtBkMin01_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtBkMin01.Leave
        If Mode = "ADD" Or Mode = "MOD" Then
            If Val(txtBkMin01.Text) > 350 Then
                txtBkMin01.Text = 350
            End If
        End If
    End Sub

    Private Sub txtBkMin02_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtBkMin02.Leave
        If Mode = "ADD" Or Mode = "MOD" Then
            If Val(txtBkMin02.Text) > 350 Then
                txtBkMin02.Text = 350
            End If
        End If
    End Sub

    Private Sub txtBkMin03_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtBkMin03.Leave
        If Mode = "ADD" Or Mode = "MOD" Then
            If Val(txtBkMin03.Text) > 350 Then
                txtBkMin03.Text = 350
            End If
        End If
    End Sub

    Private Sub dtpBkSt01_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles dtpBkSt01.Leave
        If Mode = "ADD" Or Mode = "MOD" Then
            If dtpSfSt01.Value > dtpBkSt01.Value Then
                MessageBox.Show("should be Enter The Break Start time > Shift Start Time...")
            End If
            dtpBkEd01.Value = dtpBkSt01.Value.AddMinutes(Val(txtBkMin01.Text))
        End If
    End Sub

    Private Sub dtpBkSt02_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles dtpBkSt02.Leave
        If Mode = "ADD" Or Mode = "MOD" Then
            If dtpSfSt02.Value > dtpBkSt02.Value Then
                MessageBox.Show("should be Enter The Break Start time > Shift Start Time...")
            End If
            dtpBkEd02.Value = dtpBkSt02.Value.AddMinutes(Val(txtBkMin02.Text))
        End If
    End Sub

    Private Sub dtpBkSt03_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles dtpBkSt03.Leave
        If Mode = "ADD" Or Mode = "MOD" Then
            If dtpSfSt03.Value > dtpBkSt03.Value Then
                MessageBox.Show("should be Enter The Break Start time > Shift Start Time...")
            End If
            dtpBkEd03.Value = dtpBkSt03.Value.AddMinutes(Val(txtBkMin03.Text))
        End If
    End Sub


    Private Sub txtOt_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtOt.KeyPress
        e.KeyChar = Numeric_Only(e.KeyChar)
    End Sub

    Private Sub grdShift_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles grdShift.CellDoubleClick
        If Mode = "MOD" Or Mode = "DEL" Then
            Call Retrieve_Detail(grdShift.CurrentRow.Cells("SfCode").Value)
        End If
    End Sub

End Class