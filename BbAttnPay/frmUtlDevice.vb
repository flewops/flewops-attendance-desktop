Imports System.Text
Imports System.Net.NetworkInformation.Ping

Public Class frmUtlDevice

    Dim AxCZKEM1 As New zkemkeeper.CZKEM
    Dim TbDeviDetl As DataTable
    Dim TbEmpBio As DataTable
    Dim TbDelUser As DataTable
    Dim TbTotEmp As DataTable
    Dim dRow As DataRow
    Dim SeekRow() As DataRow
    Dim MaxIpAdd As String
    Dim DeviMode As String
    Dim Sb, Bb As Integer
    Dim bConn As Boolean
    Dim vMachineNumber As Integer
    Dim dwEnrollNmber As String
    Dim dwEnrollNumber1 As String
    Dim NameInDv, NameInDBase As String
    Dim DvPassword As String
    Dim vPrivilege As Integer
    Dim bEnabled As Boolean
    Dim tmpLength As Integer
    Dim tempstr As String
    Dim test As Boolean
    Dim EmpCd As String
    Dim TmpAvail As String
    Dim WrkStat As String
    Dim SeleItemCnt As Integer
    Dim UpCnt, UpPer As Integer
    Dim idwFingerIndex, iFlag As Integer
    Dim sTmpData As String
    Dim CardNo As Long
    Dim DbUpdFlg As Boolean
    Dim StrVersion As String
    Dim sCardnumber As String = ""
    Dim MaxDeviNo As Integer
    Dim ChkUpdFlg As Boolean
    Dim TmYear, TmMon, Tmday As Integer
    Dim TmHour, TmMinute, TmSec As Integer
    Dim DeviceEnabled As Boolean
    Dim iLength As Single




    Public Sub GridStruct()
        TbDeviDetl = New DataTable
        TbDeviDetl.Columns.Add(New DataColumn("DevSel", GetType(Boolean)))
        TbDeviDetl.Columns.Add(New DataColumn("DevSno", GetType(String)))
        TbDeviDetl.Columns.Add(New DataColumn("DevName", GetType(String)))
        TbDeviDetl.Columns.Add(New DataColumn("DevIpAdd", GetType(String)))
        TbDeviDetl.Columns.Add(New DataColumn("DevMchNo", GetType(String)))
        TbDeviDetl.Columns.Add(New DataColumn("DevVersion", GetType(String)))
        TbDeviDetl.Columns.Add(New DataColumn("DevReadType", GetType(String)))
        TbDeviDetl.Columns.Add(New DataColumn("DevStat", GetType(String)))
        TbDeviDetl.Columns.Add(New DataColumn("DevUpload", GetType(String)))
        TbDeviDetl.Columns.Add(New DataColumn("DevCode", GetType(Single)))
        grdDevice.DataSource = TbDeviDetl
        grdDevice.Refresh()

        Call Grid_Coloum(grdDevice, False, True, 32, 32, "DevSel", "Sele", 40, "", 0)
        Call Grid_Coloum(grdDevice, True, True, 32, 32, "DevSno", "SNo", 40, "", 0)
        Call Grid_Coloum(grdDevice, True, True, 16, 16, "DevName", "Device Name", 90, "", 0)
        Call Grid_Coloum(grdDevice, True, True, 16, 16, "DevIpAdd", "IP Address", 90, "", 0)
        Call Grid_Coloum(grdDevice, True, False, 16, 32, "DevMchNo", "Machine No", 0, "", 0)
        Call Grid_Coloum(grdDevice, True, True, 16, 32, "DevVersion", "Firmware Version", 40, "", 0)
        Call Grid_Coloum(grdDevice, True, True, 16, 32, "DevReadType", "Read Type", 40, "", 0)
        Call Grid_Coloum(grdDevice, True, True, 16, 16, "DevStat", "Connection" & vbNewLine & "Status", 80, "", 0)
        Call Grid_Coloum(grdDevice, True, True, 16, 16, "DevUpload", "Upload" & vbNewLine & "Status", 120, "", 0)
        Call Grid_Coloum(grdDevice, True, False, 16, 32, "DevCode", "nSrno", 0, "", 0)
        grdDevice.Refresh()


        TbEmpBio = New DataTable
        TbEmpBio.Columns.Add(New DataColumn("ESelect", GetType(Boolean)))
        TbEmpBio.Columns.Add(New DataColumn("EUserId", GetType(Double)))
        TbEmpBio.Columns.Add(New DataColumn("EDeviName", GetType(String)))
        TbEmpBio.Columns.Add(New DataColumn("EDbaseName", GetType(String)))
        TbEmpBio.Columns.Add(New DataColumn("EPriv", GetType(String)))
        TbEmpBio.Columns.Add(New DataColumn("EPass", GetType(String)))
        TbEmpBio.Columns.Add(New DataColumn("ECard", GetType(String)))
        TbEmpBio.Columns.Add(New DataColumn("ETemp", GetType(String)))
        TbEmpBio.Columns.Add(New DataColumn("EWork", GetType(String)))
        grdUser.DataSource = TbEmpBio
        grdUser.Refresh()

        Call Grid_Coloum(grdUser, False, True, 16, 16, "ESelect", "", 30, "", 1)
        Call Grid_Coloum(grdUser, True, True, 16, 16, "EUserId", "User ID", 100, "", 1)
        Call Grid_Coloum(grdUser, True, True, 16, 16, "EDeviName", "Name in Device", 160, "", 1)
        Call Grid_Coloum(grdUser, True, True, 16, 16, "EDbaseName", "Name In DB", 160, "", 1)
        Call Grid_Coloum(grdUser, True, True, 16, 32, "EPriv", "Privilege", 80, "", 1)
        Call Grid_Coloum(grdUser, True, True, 16, 32, "EPass", "Password", 60, "", 1)
        Call Grid_Coloum(grdUser, True, True, 16, 32, "ECard", "Card", 70, "", 1)
        Call Grid_Coloum(grdUser, True, True, 16, 32, "ETemp", "Fact / Finger Template", 50, "", 1)
        Call Grid_Coloum(grdUser, True, True, 16, 32, "EWork", "Working", 60, "", 1)
        grdUser.Refresh()


        TbDelUser = New DataTable
        TbDelUser.Columns.Add(New DataColumn("DelUserId", GetType(Double)))
        TbDelUser.Columns.Add(New DataColumn("DelIndex", GetType(Single)))
        grdDelUser.DataSource = TbDelUser
        grdDelUser.Refresh()

        Call Grid_Coloum(grdDelUser, False, True, 16, 16, "DelUserId", "", 30, "", 1)
        Call Grid_Coloum(grdDelUser, True, True, 16, 16, "DelIndex", "User ID", 100, "", 1)
        grdDelUser.Refresh()

        TbTotEmp = New DataTable
        TbTotEmp.Columns.Add(New DataColumn("ExEmpCard", GetType(Double)))
        TbTotEmp.Columns.Add(New DataColumn("ExEmpCode", GetType(String)))
        TbTotEmp.Columns.Add(New DataColumn("ExEmpName", GetType(String)))
        TbTotEmp.Columns.Add(New DataColumn("ExEmpWork", GetType(Boolean)))
       
    End Sub

    Public Sub pprReset()
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, False, True, False, False, False, False, False)
        Call Frm_Clear(Me)
        PanelMessage.Visible = False
        PanelMessage.Width = Me.Width
        PanelMessage.Top = (Me.Height - PanelMessage.Height) / 2
        MDI.ToolStripLabel3.Text = ""
        SplitContainer1.SplitterDistance = 500
        TbEmpBio.Clear()
        PanelEdit.Visible = False
        btnViewDatabaseData.Visible = True
        btnSetDate.Visible = True
        btnRestart.Visible = True
        btnClearAdmin.Visible = True
        btnViewDeviceData.Visible = False
        btnDownloadUserTmp.Visible = False
        btnDeviceDisconnect.Visible = False
        btnUploadDevice.Visible = False
        btnPrivilege.Visible = False
        btnDeleteUserData.Visible = False
        lblPrivilege.Visible = False
        cmbPrivilege.Visible = False
        ProgressBar1.Visible = False
        txtVersion.ReadOnly = True
        grdDelUser.Visible = False
        lblHead.Visible = False
        ContMain.Enabled = True

        'DEVICE DATA FILLING        
        TbDeviDetl.Clear()
        TbDeviDetl.DefaultView.RowFilter = Nothing
        gsSql = "select * from BbAtten..PrMacIpAdd order by nSrno "
        Dim gDsMacIp As New DataSet
        DataSet_Filling(gDsMacIp, gsSql)
        For Each DtRw As DataRow In gDsMacIp.Tables(0).Rows
            dRow = TbDeviDetl.NewRow
            dRow("DevSel") = False
            dRow("DevSno") = TbDeviDetl.Rows.Count + 1
            dRow("DevCode") = DtRw("nSrno")
            dRow("DevName") = DtRw("cDeviName")
            dRow("DevIpAdd") = DtRw("cIpNo")
            dRow("DevStat") = ""
            dRow("DevUpload") = ""
            dRow("DevMchNo") = DtRw("nMacNo")
            dRow("DevVersion") = DtRw("nVersion")
            Try
                If Not IsDBNull(DtRw("cReadInOut")) Then
                    If DtRw("cReadInOut").ToString.ToUpper.Trim = "I" Then
                        dRow("DevReadType") = "IN"
                    ElseIf DtRw("cReadInOut").ToString.ToUpper.Trim = "O" Then
                        dRow("DevReadType") = "OUT"

                    Else
                        dRow("DevReadType") = "COMMON"
                    End If
                End If
            Catch ex As Exception

            End Try
            TbDeviDetl.Rows.Add(dRow)
        Next

        grdUser.Columns("ESelect").HeaderText = ""
        grdUser.Columns("EUserId").HeaderText = "User ID"
        grdUser.Columns("EDeviName").HeaderText = "Name in Device"
        grdUser.Columns("EDbaseName").HeaderText = "Name In DB"
        grdUser.Columns("EPriv").HeaderText = "Privilege"
        grdUser.Columns("EPass").HeaderText = "Password"
        grdUser.Columns("ECard").HeaderText = "Card"
        grdUser.Columns("ETemp").HeaderText = "Fact / Finger Template"
        grdUser.Columns("EWork").HeaderText = "Working"
        grdUser.Refresh()

    End Sub

    Public Sub pprNew()
        Call Mdi_ToolBar_Ctrl(False, False, False, True, True, True, True, False, False, False, False, False)
    End Sub

    Public Sub pprPlus()
        'If Mode = "ADD" Then
        'End If
    End Sub

    Public Sub pprFind()
        'If Mode = "ADD" Then
        'End If
    End Sub

    Public Sub pprMinus()
        'If Mode = "ADD" Then
        'End If
    End Sub

    Public Sub pprModify()
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, True, True, False, False, False, False, False)
    End Sub

    Public Sub pprDelete()
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, True, True, False, False, False, False, False)
    End Sub

    Private Sub frmUtlDevice_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed
        bConn = Nothing
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, False, False, False, False, False, False, False)
        Mode = ""
        MDI.ToolStripLabel1.Text = ""
        MDI.ToolStripLabel3.Text = ""
        MDI.MenuStrip.Visible = True
        MDI.Refresh()
        Try
            AxCZKEM1.Disconnect()
        Catch ex As Exception

        End Try
    End Sub

    Private Sub frmSetBrn_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.MdiParent = MDI
        MDI.MenuStrip.Visible = False
        MDI.ToolStripLabel1.Text = "DEVICE MANAGEMENT"
        MDI.ToolStripLabel3.Text = ""
        Me.Dock = DockStyle.Fill
        MDI.Refresh()
        DeviMode = ""
        Call Frm_Clear(Me)
        Call GridStruct()
        Call pprReset()
        vMachineNumber = 1
    End Sub


    Private Sub btnCan_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        PanelEdit.Visible = False
        grdUser.ContextMenuStrip = Nothing
        txtDevi.Text = ""
        txtIP01.Text = ""
        txtIp02.Text = ""
        txtIP03.Text = ""
        txtIP04.Text = ""
        ContMain.Enabled = True
        bConn = Nothing
        TbEmpBio.Clear()
        grdUser.Refresh()
        AxCZKEM1.Disconnect()
        lblHead.Visible = False
        lblPrivilege.Visible = False
        cmbPrivilege.Visible = False
        btnPrivilege.Visible = False
        btnDeleteUserData.Visible = False
        Call pprReset()
    End Sub

    Private Sub AddToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddToolStripMenuItem.Click
        If PanelEdit.Visible Then Exit Sub
        MDI.ToolStripLabel3.Text = "ADD NEW DEVICE IP ADDRESS"
        lblMode.Text = "MODE : ADD"
        PanelEdit.Visible = True
        TbEmpBio.Clear()
        DeviMode = "ADD"
        If grdDevice.RowCount = 0 Then
            txtDevi.Text = ""
            txtIP01.Text = "192"
            txtIp02.Text = "168"
            txtIP03.Text = "1"
            txtIP04.Text = "201"
        Else
            MaxIpAdd = grdDevice.Rows(grdDevice.Rows.Count - 1).Cells("DevIpAdd").Value
            txtDevi.Text = ""
            txtIP01.Text = Trim(Fun_GetString(MaxIpAdd, 1, "."))
            txtIp02.Text = Trim(Fun_GetString(MaxIpAdd, 2, "."))
            txtIP03.Text = Trim(Fun_GetString(MaxIpAdd, 3, "."))
            txtIP04.Text = ""
        End If
        txtVersion.Text = 10
        ContMain.Enabled = False
        btnSetDate.Visible = False
        btnViewDeviceData.Visible = False
        btnDownloadUserTmp.Visible = False
        btnDeviceDisconnect.Visible = False
        btnViewDatabaseData.Visible = False
        btnRestart.Visible = False
        btnClearAdmin.Visible = False
        btnUploadDevice.Visible = False
        btnPrivilege.Visible = False
        btnDeleteUserData.Visible = False
        lblPrivilege.Visible = False
        cmbPrivilege.Visible = False
        ProgressBar1.Visible = False
        lblHead.Visible = False
        chkAll.Checked = False
    End Sub

    Private Sub EditToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EditToolStripMenuItem.Click
        If PanelEdit.Visible Then Exit Sub
        lblMode.Text = "MODE : EDIT"
        PanelEdit.Visible = True
        grdUser.ContextMenuStrip = Nothing
        TbEmpBio.Clear()
        If grdDevice.Rows.Count > 0 Then
            If grdDevice.CurrentRow.Index >= 0 Then
                DeviMode = "MOD"
                txtDevi.Text = grdDevice.CurrentRow.Cells("DevName").Value
                vMachineNumber = grdDevice.CurrentRow.Cells("DevMchNo").Value
                MaxIpAdd = grdDevice.CurrentRow.Cells("DevIpAdd").Value
                txtVersion.Text = grdDevice.CurrentRow.Cells("DevVersion").Value
                txtReadType.Text = grdDevice.CurrentRow.Cells("DevReadType").Value
                txtIP01.Text = Trim(Fun_GetString(MaxIpAdd, 1, "."))
                txtIp02.Text = Trim(Fun_GetString(MaxIpAdd, 2, "."))
                txtIP03.Text = Trim(Fun_GetString(MaxIpAdd, 3, "."))
                txtIP04.Text = Trim(Fun_GetString(MaxIpAdd, 4, "."))
                MDI.ToolStripLabel3.Text = "EDIT " & MaxIpAdd & "'s - DEVICE DETAILS"
            End If
            ContMain.Enabled = False
            btnSetDate.Visible = False
            btnViewDeviceData.Visible = False
            btnDownloadUserTmp.Visible = False
            btnDeviceDisconnect.Visible = False
            btnViewDatabaseData.Visible = False
            btnRestart.Visible = False
            btnClearAdmin.Visible = False
            btnUploadDevice.Visible = False
            btnPrivilege.Visible = False
            btnDeleteUserData.Visible = False
            lblPrivilege.Visible = False
            cmbPrivilege.Visible = False
            ProgressBar1.Visible = False
            lblHead.Visible = False
            chkAll.Checked = False
        End If
    End Sub

    Private Sub txtDevi_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtDevi.KeyPress, txtReadType.KeyPress
        If e.KeyChar = "'" Then e.KeyChar = ""
        e.KeyChar = UC_Valid(e.KeyChar)
    End Sub

    Private Sub txtIP01_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtIP01.KeyDown, txtIp02.KeyDown, txtIP03.KeyDown, txtIP04.KeyDown, txtVersion.KeyDown
        If e.KeyCode = 190 Or e.KeyCode = 13 Then SendKeys.Send("{TAB}")
    End Sub

    Private Sub txtIP01_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtIP01.KeyPress, txtIp02.KeyPress, txtIP03.KeyPress, txtIP04.KeyPress, txtVersion.KeyPress
        If (e.KeyChar >= "0" And e.KeyChar <= "9") Or e.KeyChar = Chr(8) Or e.KeyChar = Chr(13) Then

        Else
            e.KeyChar = ""
        End If
    End Sub

    Private Sub txtIP01_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtIP01.Leave, txtIp02.Leave, txtIP03.Leave, txtIP04.Leave, txtVersion.Leave
        If Val(sender.text) > 255 Then sender.text = 255
    End Sub

    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click

        If txtDevi.Text.Trim = "" Then MessageBox.Show("Should be Enter Device Name...") : Exit Sub
        If Val(txtVersion.Text) = 0 Then MessageBox.Show("Should be Select Version...") : Exit Sub
        If txtIP01.Text.Trim = "" Or txtIp02.Text.Trim = "" Or txtIP03.Text.Trim = "" Or txtIP04.Text.Trim = "" Then MessageBox.Show("Should be Enter IP Address Properly...") : Exit Sub
        If txtReadType.Text.Trim = "" Then MessageBox.Show("Should Select Read Type ...") : Exit Sub
        MaxIpAdd = Val(txtIP01.Text) & "." & Val(txtIp02.Text) & "." & Val(txtIP03.Text) & "." & Val(txtIP04.Text)
        If DeviMode = "ADD" Then
            'IP DUPLICATE VALIDATE
            For Each drow As DataRow In TbDeviDetl.Rows
                If drow("DevIpAdd") = MaxIpAdd Then
                    MessageBox.Show("The IP Address Already Entered...")
                    Exit Sub
                End If
            Next
            MaxDeviNo = 0
            gsSql = "select isnull(max(nSrno),0) as nSrno from BbAtten..PrMacIpAdd "
            Dim gDsMaxNo As New DataSet
            DataSet_Filling(gDsMaxNo, gsSql)
            If gDsMaxNo.Tables(0).Rows.Count > 0 Then
                MaxDeviNo = gDsMaxNo.Tables(0).Rows(0).Item("nSrno")
            End If
            MaxDeviNo += 1
            gsSql = "insert into BbAtten..PrMacIpAdd(nSrno, cIpNo, nMacNo, nPwd, cMake, cDeviName, cConType, cDeviType, nVersion, cReadInOut) values(" _
                    & MaxDeviNo & ",'" & MaxIpAdd & "',1,0,'E','" & txtDevi.Text.Trim & "','TCP/IP','A'," & Val(txtVersion.Text) & ",'" _
                    & Strings.Left(txtReadType.Text.Trim, 1).ToString.ToUpper & "')"
            LineInsertAdapeter(gsSql)
        Else
            For Each drow As DataRow In TbDeviDetl.Rows
                If drow("DevSno") <> grdDevice.CurrentRow.Cells("DevSno").Value Then
                    If drow("DevIpAdd") = MaxIpAdd Then
                        MessageBox.Show("The IP Address Already Entered...")
                        Exit Sub
                    End If
                End If
            Next
            grdDevice.CurrentRow.Cells("DevName").Value = txtDevi.Text.Trim
            grdDevice.CurrentRow.Cells("DevIpAdd").Value = MaxIpAdd
            grdDevice.CurrentRow.Cells("DevVersion").Value = Val(txtVersion.Text)
            grdDevice.CurrentRow.Cells("DevReadType").Value = txtReadType.Text.Trim
            gsSql = "update BbAtten..PrMacIpAdd set cIpNo = '" & MaxIpAdd & "', cDeviName = '" & txtDevi.Text.Trim _
                    & "', cReadInOut = '" & Strings.Left(txtReadType.Text.Trim, 1).ToString.ToUpper _
                    & "', nVersion = " & Val(txtVersion.Text) & " where nSrno = " & grdDevice.CurrentRow.Cells("DevCode").Value
            LineUpdateAdapeter(gsSql)
        End If
        txtDevi.Text = ""
        txtIP01.Text = ""
        txtIp02.Text = ""
        txtIP03.Text = ""
        txtIP04.Text = ""
        ContMain.Enabled = True
        AxCZKEM1.Disconnect()
        lblHead.Visible = False
        PanelEdit.Visible = False
        MessageBox.Show("The Device Details has Update...")
        Call pprReset()
    End Sub

    Private Sub btnUploadUser_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnViewDatabaseData.Click
        Try
            MDI.ToolStripLabel3.Text = "MASTER TEMPLATE (USER BIOMETRIC TEMPLATE)"
            ContMain.Enabled = False
            lblHead.Visible = True
            grdUser.ContextMenuStrip = ContDeviceData
            btnSetDate.Visible = False
            btnViewDeviceData.Visible = False
            btnDownloadUserTmp.Visible = False
            btnDownloadUserTmp.Visible = False
            btnDeviceDisconnect.Visible = False
            btnViewDatabaseData.Visible = False
            btnRestart.Visible = False
            btnClearAdmin.Visible = False
            btnUploadDevice.Visible = True
            ProgressBar1.Visible = True
            btnPrivilege.Visible = False
            grdUser.Columns("ESelect").HeaderText = ""
            grdUser.Columns("EUserId").HeaderText = "User ID"
            grdUser.Columns("EDeviName").HeaderText = "Employe Name"
            grdUser.Columns("EDbaseName").HeaderText = "Department"
            grdUser.Columns("EPriv").HeaderText = "Designation"
            grdUser.Columns("EPass").HeaderText = "Unit"
            grdUser.Columns("ECard").HeaderText = "Card"
            grdUser.Columns("ETemp").HeaderText = "Fact / Finger Template"
            grdUser.Columns("EWork").HeaderText = "Working"

            TbEmpBio.Clear()
            gsSql = "select distinct a.cCardNo, a.nRfId, b.cDivCode, b.cEmpName, b.cDesgName, c.cDeptName from BbPAGen..PrEmpBio a, BbPAGen..PrEmpMas b, " _
                    & "BbPAGen..PrDeptMas c where b.cCardNo = a.cCardNo and b.bWorking = 1 and c.cDeptCode = b.cDeptCode order by a.cCardNo "
            Dim gDsEmpDetl As New DataSet
            DataSet_Filling(gDsEmpDetl, gsSql)
            For Each DtRw As DataRow In gDsEmpDetl.Tables(0).Rows
                dRow = TbEmpBio.NewRow
                dRow("ESelect") = False
                dRow("EUserId") = DtRw("cCardNo")
                dRow("EDeviName") = DtRw("cEmpName")
                dRow("EDbaseName") = DtRw("cDeptName")
                dRow("EPriv") = DtRw("cDesgName")
                dRow("EPass") = DtRw("cDivCode")
                dRow("ECard") = DtRw("nRfId")
                dRow("ETemp") = "1"
                dRow("EWork") = "YES"
                TbEmpBio.Rows.Add(dRow)
            Next
        Catch ex As Exception

            MessageBox.Show(ex.Message)
        End Try

    End Sub

    Private Sub btnViewDeviceData_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnViewDeviceData.Click
        Try
            TbTotEmp.Clear()
            gsSql = "select cEmpCode, cEmpName, cCardNo, bWorking from BbPAGen..PrEmpMas order by cCardNo "
            Dim gDsExEmp As New DataSet
            DataSet_Filling(gDsExEmp, gsSql)
            For Each DtRw As DataRow In gDsExEmp.Tables(0).Rows
                dRow = TbTotEmp.NewRow
                dRow("ExEmpCard") = Val(DtRw("cCardNo"))
                dRow("ExEmpCode") = DtRw("cEmpCode")
                dRow("ExEmpName") = DtRw("cEmpName")
                dRow("ExEmpWork") = DtRw("bWorking")
                TbTotEmp.Rows.Add(dRow)
            Next
            EmpCd = ""
            gsSql = "select isnull(max(cEmpCode),'') from BbPAGen..PrEmpMas "
            Dim gDsMaxEmp As New DataSet
            DataSet_Filling(gDsMaxEmp, gsSql)
            If gDsMaxEmp.Tables(0).Rows.Count > 0 Then
                EmpCd = gDsMaxEmp.Tables(0).Rows(0).Item(0).ToString.Trim
            End If
            grdUser.ContextMenuStrip = ContDeviceData
            TbEmpBio.Clear()
            lblHead.Visible = False
            btnViewDatabaseData.Visible = False
            btnSetDate.Visible = False
            btnRestart.Visible = False
            btnClearAdmin.Visible = False
            btnViewDeviceData.Visible = False
            btnUploadDevice.Visible = False
            ProgressBar1.Visible = False
            btnDownloadUserTmp.Visible = True
            btnDeleteUserData.Visible = True
            lblPrivilege.Visible = True
            cmbPrivilege.Visible = True
            btnPrivilege.Visible = True
            grdUser.Columns(0).HeaderText = ""
            grdUser.Columns(1).HeaderText = "User ID"
            grdUser.Columns(2).HeaderText = "Name in Device"
            grdUser.Columns(3).HeaderText = "Name In DB"
            grdUser.Columns(4).HeaderText = "Privilege"
            grdUser.Columns(5).HeaderText = "Pass word"
            grdUser.Columns(6).HeaderText = "Card"
            grdUser.Columns(7).HeaderText = "Finger Template"
            grdUser.Columns(8).HeaderText = "Working"
            If bConn Then
                If AxCZKEM1.ReadAllTemplate(1) Then
                    While AxCZKEM1.SSR_GetAllUserInfo(1, dwEnrollNmber, NameInDv, DvPassword, vPrivilege, bEnabled)
                        dwEnrollNumber1 = dwEnrollNmber
                        SeekRow = TbTotEmp.Select("ExEmpCard = " & Val(dwEnrollNumber1))
                        If SeekRow.Length > 0 Then
                            NameInDBase = SeekRow(0).Item("ExEmpName").ToString.Trim
                            If SeekRow(0).Item("ExEmpWork") Then
                                WrkStat = "YES"
                            Else
                                WrkStat = "NO"
                            End If
                        Else
                            EmpCd = Next_Code(EmpCd.Trim, 5)
                            gsSql = "insert into  BbPAGen..PrEmpMas(cDivCode, cEmpCode, cEmpName, ccatg, cDeptCode, cfhname, cDesgName, csex, " _
                                    & "lbirthdate, ljoindate, cpfflag, cPfNo, besielig, cesino, cesilocat, cbkacno, nweekoff, bdaflag, cTickNo, " _
                                    & "cFPfNo, lresigndate, creason, bWorking, cPayType, cBankCode, cShiftType, cGenCode, cEGrpCode, lPfdate, " _
                                    & "lEsiDate, cPanNo, cCardNo, cMailId, cBranCode, cPhone, cMobile, cBankAcNm, cCadre, cNatWrk, cWrkCnCode, " _
                                    & "cAttnFrom, nEePfPer, nErPfper, nErFpfPer, nEeEsiPer, nErEsiPer, nEePfCeil, nErPfCeil, nLunchBrk, nOtMin, " _
                                    & "bOtSalCalc, bLunchDedu, cSalIssue, cWeekStart, nOtFact)" & " values ('" & DivCode & "', '" & EmpCd.Trim & "','" _
                                    & dwEnrollNumber1 & "','A0','A0','','-','M','','" & Format(Now, "yyyy/MM/dd") & "','A','',0,'','','',1,1,'" _
                                    & dwEnrollNumber1 & "','','','',1,'C','','R','AAA','','','','','" & dwEnrollNumber1 _
                                    & "','','A0','','','','W', 'B', '','R', 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 'M','', 12)"
                            LineInsertAdapeter(gsSql)
                            gsSql = "insert into BbPAGen..PrEmpPer(cEmpCode, cAdd1, cAdd2, cAdd3, cCityName, cPinCode, cStateName, cQual, " _
                                    & "cBlood, nExpYear, nExpMonth, cConPerson, cPerMail, cPerMobile, cComAdd1, cComAdd2, cComAdd3, cComCity, " _
                                    & "cComState, cComPin) values('" & Trim(EmpCd) & "','','','','','','','','',0,0,'','','','','','','','','') "
                            LineInsertAdapeter(gsSql)
                            NameInDBase = dwEnrollNumber1
                            WrkStat = "YES"
                        End If
                        sCardnumber = ""
                        Try
                            AxCZKEM1.GetStrCardNumber(sCardnumber)
                        Catch ex As Exception

                        End Try
                        TmpAvail = "0"
                        For kLogs = 0 To 0
                            test = AxCZKEM1.SSR_GetUserTmpStr(1, dwEnrollNumber1, CLng(kLogs), tempstr, tmpLength)
                            If test Then
                                TmpAvail = "1"
                            End If
                        Next
                        dRow = TbEmpBio.NewRow
                        dRow("ESelect") = False
                        dRow("EUserId") = dwEnrollNumber1
                        dRow("EDeviName") = NameInDv
                        dRow("EDbaseName") = NameInDBase
                        If vPrivilege = 3 Then
                            dRow("EPriv") = "Super Admin"
                        ElseIf vPrivilege = 2 Then
                            dRow("EPriv") = "Admin"
                        ElseIf vPrivilege = 1 Then
                            dRow("EPriv") = "Registant"
                        Else
                            dRow("EPriv") = "User"
                        End If
                        dRow("EPass") = IIf(DvPassword.Trim = "", "NO", "YES")
                        dRow("ECard") = sCardnumber
                        dRow("ETemp") = TmpAvail
                        dRow("EWork") = WrkStat
                        TbEmpBio.Rows.Add(dRow)
                    End While
                    If AxCZKEM1.ReadAllUserID(1) Then
                    End If
                End If
            Else
                MessageBox.Show("Not Connected...")
            End If
        Catch ex As Exception

            MessageBox.Show(ex.Message)
        End Try

    End Sub

    Private Sub btnRestart_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnRestart.Click
        Try
            ChkUpdFlg = True
            PanelMessage.Visible = True
            For Each DsRow As DataRow In TbDeviDetl.Rows
                If DsRow("DevSel") Then
                    ChkUpdFlg = False
                    lblMessage.Text = "Plese Wait. Device No." & DsRow("DevSno") & " (" & DsRow("DevIpAdd") & ") Connection check && Restarting..."
                    Me.Refresh()
                    'If Val(GetPingMs(DsRow("DevIpAdd"))) > 0 Then
                    bConn = AxCZKEM1.Connect_Net(DsRow("DevIpAdd"), 4370) 'this coding only in Out separate devices            
                    If bConn Then
                        AxCZKEM1.RestartDevice(1)
                        DsRow("DevStat") = "CONNECTED..."
                        DsRow("DevUpload") = "RESTARTED"
                    Else
                        DsRow("DevStat") = "NOT CONNECTED..."
                        DsRow("DevUpload") = "NOT RESTARING"
                    End If
                    'Else
                    '    DsRow("DevStat") = "NOT CONNECTED..."
                    '    DsRow("DevUpload") = "NOT RESTARTED"
                    'End If
                End If
            Next
            PanelMessage.Visible = False
            If ChkUpdFlg Then
                MessageBox.Show("Should be select Minimum One Device...")
            Else
                MessageBox.Show("Process Finished ...")
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
        lblHead.Visible = False
    End Sub

    Public Shared Function GetPingMs(ByRef hostNameOrAddress As String) As String
        'Dim ping As New System.Net.NetworkInformation.Ping
        'Return ping.Send(hostNameOrAddress).RoundtripTime
    End Function

    Private Sub btnSetDate_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSetDate.Click
        Try
            ChkUpdFlg = True
            PanelMessage.Visible = True
            For Each DsRow As DataRow In TbDeviDetl.Rows
                If DsRow("DevSel") Then
                    ChkUpdFlg = False
                    lblMessage.Text = "Plese Wait. Device No." & DsRow("DevSno") & " (" & DsRow("DevIpAdd") & ") Connection check && Time Reseting"
                    Me.Refresh()
                    'If Val(GetPingMs(DsRow("DevIpAdd"))) > 0 Then
                    bConn = AxCZKEM1.Connect_Net(DsRow("DevIpAdd"), 4370) 'this coding only in Out separate devices            
                    If bConn Then
                        DeviceEnabled = AxCZKEM1.EnableDevice(1, False)
                        DsRow("DevStat") = "CONNECTED..."
                        DsRow("DevUpload") = "TIME UPDATE"
                        AxCZKEM1.SetDeviceTime(1)
                        'AxCZKEM1.GetDeviceTime(1, TmYear, TmMon, Tmday, TmHour, TmMinute, TmSec)
                        'DsRow("DevDeviTime") = TmYear & "/" & Strings.Right("0" & TmMon, 2) & "/" & Strings.Right("0" & Tmday, 2) & " " & Strings.Right("0" & TmHour, 2) & ":" & Strings.Right("0" & TmMinute, 2) & ":" & Strings.Right("0" & TmSec, 2)
                        AxCZKEM1.RefreshData(1)
                        DeviceEnabled = AxCZKEM1.EnableDevice(1, True)
                        AxCZKEM1.Disconnect()
                    Else
                        DsRow("DevStat") = "NOT CONNECTED..."
                        DsRow("DevUpload") = "TIME NOT UPDATE"
                        'DsRow("DevDeviTime") = ""
                    End If
                    'DsRow("DevSysTime") = Format(Now, "yyyy/MM/dd HH:mm:ss")
                    'Else
                    '    DsRow("DevStat") = "NOT CONNECTED..."
                    '    DsRow("DevUpload") = "TIME NOT UPDATE"
                    'End If
                End If
            Next
            PanelMessage.Visible = False
            If ChkUpdFlg Then
                MessageBox.Show("Should be select Minimum One Device...")
            Else
                MessageBox.Show("Process Finished ...")
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub chkAll_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAll.CheckedChanged
        If grdUser.Rows.Count > 0 Then
            If chkAll.Checked Then
                For Each drow As DataRow In TbEmpBio.Rows
                    drow("ESelect") = True
                Next
            Else
                For Each drow As DataRow In TbEmpBio.Rows
                    drow("ESelect") = False
                Next
            End If
        End If
    End Sub

    Private Sub btnUpdPriv_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnPrivilege.Click
        btnPrivilege.Visible = False
        btnDeviceDisconnect.Visible = False
        btnDownloadUserTmp.Visible = False
        btnDeleteUserData.Visible = False
        PanelMessage.Visible = True
        lblMessage.Text = "Plese Wait. Privilege Uploading..."
        SeleItemCnt = 0
        If cmbPrivilege.SelectedIndex = -1 Then
            MessageBox.Show("Should select Privilege ...")
            Exit Sub
        End If
        For Each drow As DataRow In TbEmpBio.Rows
            If drow("ESelect") Then
                SeleItemCnt = SeleItemCnt + 1
                AxCZKEM1.SSR_SetUserInfo(dwEnrollNumber1, Int(drow("EUserId")), drow("EDbaseName"), "", cmbPrivilege.SelectedIndex, True)
            End If
        Next
        If SeleItemCnt = 0 Then
            MessageBox.Show("Should be Select Minimum One User...")
            btnPrivilege.Visible = True
            btnDeviceDisconnect.Visible = True
        Else
            MessageBox.Show("Privilege Updated, Restart the Device...")
            Call pprReset()
        End If
    End Sub


    Private Sub btnClrAdmin_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClearAdmin.Click
        Try
            ChkUpdFlg = True
            PanelMessage.Visible = True
            For Each DsRow As DataRow In TbDeviDetl.Rows
                If DsRow("DevSel") Then
                    ChkUpdFlg = False
                    lblMessage.Text = "Plese Wait. Device No." & DsRow("DevSno") & " (" & DsRow("DevIpAdd") & ") Connection check && Clear Administrator Rights..."
                    Me.Refresh()
                    'If Val(GetPingMs(DsRow("DevIpAdd"))) > 0 Then
                    bConn = AxCZKEM1.Connect_Net(DsRow("DevIpAdd"), 4370) 'this coding only in Out separate devices            
                    If bConn Then
                        DeviceEnabled = AxCZKEM1.EnableDevice(1, False)
                        AxCZKEM1.ClearAdministrators(1)
                        DsRow("DevStat") = "CONNECTED..."
                        DsRow("DevUpload") = "CLEARED ADMINISTRATOR RIGHTS"
                        AxCZKEM1.RefreshData(1)
                        DeviceEnabled = AxCZKEM1.EnableDevice(1, True)
                        AxCZKEM1.Disconnect()
                    Else
                        DsRow("DevStat") = "NOT CONNECTED..."
                        DsRow("DevUpload") = "NOT CLEARED ADMINISTRATOR RIGHTS"
                    End If
                    'Else
                    '    DsRow("DevStat") = "NOT CONNECTED..."
                    '    DsRow("DevUpload") = "NOT CLEARED ADMINISTRATOR RIGHTS"
                    'End If
                End If
            Next
            PanelMessage.Visible = False
            If ChkUpdFlg Then
                MessageBox.Show("Should be select Minimum One Device...")
            Else
                MessageBox.Show("Process Finished ...")
            End If

        Catch ex As Exception

            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub btnUploadDevice_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnUploadDevice.Click
        Try
            SeleItemCnt = 0
            For Each drow As DataRow In TbEmpBio.Rows
                If drow("ESelect") Then
                    SeleItemCnt = SeleItemCnt + 1
                End If
            Next
            If SeleItemCnt = 0 Then
                MessageBox.Show("Should be Select Minimum One User...")
                Exit Sub
            End If
            PanelMessage.Visible = True
            gsSql = "select * from BbPAGen..PrEmpBio order by cCardNo, nBioID "
            Dim gDsBio As New DataSet
            DataSet_Filling(gDsBio, gsSql)
            ChkUpdFlg = True
            For Each DsRow As DataRow In TbDeviDetl.Rows
                If DsRow("DevSel") Then
                    ChkUpdFlg = False
                    lblMessage.Text = "Plese Wait. Device No." & DsRow("DevSno") & " (" & DsRow("DevIpAdd") & ") Connection check && User Template Uploading..."
                    Me.Refresh()
                    'If Val(GetPingMs(DsRow("DevIpAdd"))) > 0 Then
                    bConn = AxCZKEM1.Connect_Net(DsRow("DevIpAdd"), 4370) 'this coding only in Out separate devices            
                    If bConn Then
                        DeviceEnabled = AxCZKEM1.EnableDevice(1, False)
                        UpCnt = 0
                        UpPer = 0
                        ProgressBar1.Value = UpPer
                        Me.Refresh()
                        For Each drow As DataRow In TbEmpBio.Rows
                            If drow("ESelect") Then
                                SeekRow = gDsBio.Tables(0).Select("cCardNo = '" & drow("EUserId") & "' ")
                                For SbCnt = 0 To SeekRow.Length - 1
                                    dwEnrollNumber1 = Int(Val(SeekRow(SbCnt).Item("cCardNo")))
                                    NameInDBase = drow("EDeviName")
                                    DvPassword = ""
                                    vPrivilege = 0
                                    idwFingerIndex = SeekRow(SbCnt).Item("nBioID")
                                    CardNo = SeekRow(SbCnt).Item("nRfId")
                                    iFlag = 0
                                    sTmpData = SeekRow(SbCnt).Item("BioTemp")
                                    bEnabled = True
                                    Try
                                        AxCZKEM1.SetStrCardNumber(CardNo)
                                    Catch ex As Exception

                                    End Try
                                    If AxCZKEM1.SSR_SetUserInfo(1, dwEnrollNumber1, NameInDBase, DvPassword, vPrivilege, bEnabled) Then 'upload user information to the device
                                        AxCZKEM1.SetUserTmpExStr(1, dwEnrollNumber1, idwFingerIndex, iFlag, sTmpData) 'upload templates information to the device
                                        Try
                                            If idwFingerIndex < 50 Then
                                                AxCZKEM1.SSR_SetUserTmpStr(1, dwEnrollNumber1, idwFingerIndex, sTmpData)
                                            Else
                                                AxCZKEM1.SetUserFaceStr(1, dwEnrollNumber1, idwFingerIndex, tempstr, iLength)
                                            End If

                                        Catch ex As Exception

                                        End Try

                                    End If
                                    UpCnt = UpCnt + 1
                                    UpPer = Int((UpCnt / SeleItemCnt) * 100)
                                    If UpPer > 100 Then UpPer = 100
                                    ProgressBar1.Value = UpPer
                                    Me.Refresh()
                                Next
                            End If
                        Next
                        AxCZKEM1.RefreshData(1)
                        DeviceEnabled = AxCZKEM1.EnableDevice(1, True)
                        'AxCZKEM1.RestartDevice(1)
                        AxCZKEM1.Disconnect()
                        DsRow("DevStat") = "CONNECTED..."
                        DsRow("DevUpload") = "MASTER DATA UPDATED"
                    Else
                        DsRow("DevStat") = "NOT CONNECTED..."
                        DsRow("DevUpload") = "NOT UPDATED"
                    End If
                    'Else
                    '    DsRow("DevStat") = "NOT CONNECTED..."
                    '    DsRow("DevUpload") = "NOT UPDATED"
                    'End If
                End If
            Next
            If ChkUpdFlg Then
                MessageBox.Show("Should be select Minimum One Device...")
            Else
                MessageBox.Show("Process Finished, Restart the Device(s) ...")
                Call pprReset()
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try

        'If rs("cBioType").Value = "F" Then
        '    If AxCZKEM1.SSR_SetUserInfo(1, dwEnrollNumber1, NameInDBase, DvPassword, vPrivilege, bEnabled) Then 'upload user information to the device
        '        test = AxCZKEM1.SSR_SetUserTmpStr(1, dwEnrollNumber1, idwFingerIndex, sTmpData)
        '        'AxCZKEM1.SetUserTmpExStr(1, dwEnrollNumber1, idwFingerIndex, iFlag, sTmpData) 'upload templates information to the device
        '        'AxCZKEM1.SSR_SetUserTmp(1, dwEnrollNumber1, idwFingerIndex, sTmpData)
        '        'test = AxCZKEM1.SetUserTmpExStr(1, dwEnrollNumber1, idwFingerIndex, iFlag, sTmpData)
        '        AxCZKEM1.RefreshData(1)
        '    End If
        'Else
        '    AxCZKEM1.set_CardNumber(0, CardNo)
        '    test = AxCZKEM1.SSR_SetUserInfo(1, dwEnrollNumber1, NameInDBase, DvPassword, vPrivilege, bEnabled)
        '    AxCZKEM1.RefreshData(1)
        'End If
    End Sub

    Private Sub DeleteToolStripMenuItem_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles DeleteToolStripMenuItem.Click
        If PanelEdit.Visible Then Exit Sub
        TbEmpBio.Clear()
        If grdDevice.Rows.Count > 0 Then
            If grdDevice.CurrentRow.Index >= 0 Then
                DeviMode = "DEL"
                If MessageBox.Show("Are You Delete this " & grdDevice.CurrentRow.Cells("DevIpAdd").Value & " Ip Address ?", "IP ADDRESS DELETE", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly, False) = Windows.Forms.DialogResult.Yes Then
                    gsSql = "delete from BbAtten..PrMacIpAdd where cIpNo = '" & grdDevice.CurrentRow.Cells("DevIpAdd").Value & "'"
                    LineDeleteAdapeter(gsSql)
                    MessageBox.Show(grdDevice.CurrentRow.Cells("DevIpAdd").Value & " IP Address have Deleted...")
                    Call pprReset()
                End If
            End If
        End If
    End Sub

    Private Sub Version10ToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Version10ToolStripMenuItem.Click
        txtVersion.Text = 10
    End Sub

    Private Sub Version9ToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Version9ToolStripMenuItem.Click
        txtVersion.Text = 9
    End Sub

    Private Sub SelectToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SelectToolStripMenuItem.Click
        For BbSel = 0 To grdUser.SelectedCells.Count - 1
            grdUser.Rows(grdUser.SelectedCells(BbSel).RowIndex).Cells("ESelect").Value = True
        Next
        If grdUser.SelectedCells.Count - 1 > -1 Then
            grdUser.CurrentCell = grdUser.Rows(grdUser.SelectedCells(grdUser.SelectedCells.Count - 1).RowIndex).Cells("EUserId")
        End If
    End Sub

    Private Sub INToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles INToolStripMenuItem.Click
        txtReadType.Text = "IN"
    End Sub

    Private Sub OUTToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OUTToolStripMenuItem.Click
        txtReadType.Text = "OUT"
    End Sub

    Private Sub ConnectDeviceToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ConnectDeviceToolStripMenuItem.Click
        Try
            bConn = Nothing
            bConn = AxCZKEM1.Connect_Net(grdDevice.CurrentRow.Cells("DevIpAdd").Value.ToString.Trim, 4370)
            If bConn Then
                MDI.ToolStripLabel3.Text = grdDevice.CurrentRow.Cells("DevIpAdd").Value.ToString.Trim & " IS CONNECTED"
                TbDeviDetl.DefaultView.RowFilter = "DevSno = 0"
                ContMain.Enabled = False
                btnViewDatabaseData.Visible = False
                btnSetDate.Visible = False
                btnRestart.Visible = False
                btnClearAdmin.Visible = False
                btnViewDeviceData.Visible = True
                btnDownloadUserTmp.Visible = False
                btnDeviceDisconnect.Visible = True
                cmbPrivilege.Items.Clear()
                cmbPrivilege.Items.Add("User")
                cmbPrivilege.Items.Add("Registant")
                cmbPrivilege.Items.Add("Administrator")
                cmbPrivilege.Items.Add("Super Administrator")
                MessageBox.Show("Connected...")
            Else
                MessageBox.Show("Not Connected...")
            End If
        Catch ex As Exception

            MessageBox.Show(ex.Message)
        End Try
    End Sub


    Private Sub COMMONToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles COMMONToolStripMenuItem.Click
        txtReadType.Text = "COMMON"
    End Sub

    Private Sub btnDeviceDisconnect_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDeviceDisconnect.Click
        Try
            AxCZKEM1.Disconnect()
            Call pprReset()
        Catch ex As Exception

        End Try
    End Sub

    Private Sub btnDownloadUserTmp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDownloadUserTmp.Click
        SeleItemCnt = 0
        UpCnt = 0
        UpPer = 0
        ProgressBar1.Value = UpPer
        For Each drow As DataRow In TbEmpBio.Rows
            If drow("ESelect") Then
                SeleItemCnt = SeleItemCnt + 1
            End If
        Next
        If SeleItemCnt = 0 Then
            MessageBox.Show("Should be Select Minimum One User...")
            Exit Sub
        End If
        btnDownloadUserTmp.Visible = False
        btnDeviceDisconnect.Visible = False
        btnDeleteUserData.Visible = False
        btnPrivilege.Visible = False
        lblPrivilege.Visible = False
        cmbPrivilege.Visible = False
        PanelMessage.Visible = True
        ProgressBar1.Visible = True
        lblHead.Visible = True
        lblHead.Text = "DOWNLOAD USER"
        lblMessage.Text = "Plese Wait. User Template Downloading..."
        DeviceEnabled = AxCZKEM1.EnableDevice(1, False)
        For Each drow As DataRow In TbEmpBio.Rows
            If drow("ESelect") Then
                dwEnrollNumber1 = Int(drow("EUserId"))
                DbUpdFlg = False
                For kLogs = 0 To 9
                    test = AxCZKEM1.SSR_GetUserTmpStr(1, dwEnrollNumber1, CLng(kLogs), tempstr, tmpLength)
                    If test Then
                        gsSql = "delete BbPAGen..PrEmpBio where cCardNo = '" & dwEnrollNumber1 & "' and nBioId = " & kLogs
                        LineDeleteAdapeter(gsSql)
                        gsSql = "insert into BbPAGen..PrEmpBio(cCardNo, nBioId, cBioType, nBioVer, nRFId, BioTemp) values('" & dwEnrollNumber1 _
                                & "'," & kLogs & ",'F'," & IIf(tmpLength < 1000, 9, 10) & "," & drow("ECard") & ",'" & tempstr & "')"
                        LineInsertAdapeter(gsSql)
                        Debug.Print(tempstr)
                        DbUpdFlg = True
                    End If
                Next

                '' FACE READER DOWNLOAS
                Try
                    test = AxCZKEM1.GetUserFaceStr(1, dwEnrollNumber1, 50, tempstr, tmpLength)
                    If test Then
                        gsSql = "delete BbPAGen..PrEmpBio where cUserId = '" & dwEnrollNumber1 & "' and nBioId = 50 "
                        LineDeleteAdapeter(gsSql)
                        gsSql = "insert into BbPAGen..PrEmpBio(cUserId, nBioId, cBioType, nBioVer, nRFId, BioTemp, nBioLength) values('" _
                                & dwEnrollNumber1 & "',50,'I',10, 0,'" & tempstr & "', " & tmpLength & ")"
                        LineInsertAdapeter(gsSql)
                        Debug.Print(tempstr)
                        DbUpdFlg = True
                    End If
                Catch ex As Exception

                End Try

                If DbUpdFlg = False Then
                    gsSql = "delete BbPAGen..PrEmpBio where cCardNo = '" & dwEnrollNumber1 & "'"
                    LineDeleteAdapeter(gsSql)
                    gsSql = "insert into BbPAGen..PrEmpBio(cCardNo, nBioId, cBioType, nBioVer, nRFId, BioTemp) values('" & dwEnrollNumber1 _
                            & "',0,'C',9," & drow("ECard") & ",'')"
                    LineInsertAdapeter(gsSql)
                End If
                UpCnt = UpCnt + 1
                UpPer = Int((UpCnt / SeleItemCnt) * 100)
                ProgressBar1.Value = UpPer
            End If
        Next
        DeviceEnabled = AxCZKEM1.EnableDevice(1, True)
        AxCZKEM1.Disconnect()
        MessageBox.Show("User Data Updated...")
        ProgressBar1.Visible = False
        lblHead.Visible = False
        lblHead.Text = ""
        Call pprReset()
    End Sub

    Private Sub btnDeleteUserData_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDeleteUserData.Click
        Dim CdNo As Double
        btnDeleteUserData.Visible = False
        btnDeviceDisconnect.Visible = False
        btnDownloadUserTmp.Visible = False
        btnPrivilege.Visible = False
        lblPrivilege.Visible = False
        cmbPrivilege.Visible = False
        lblHead.Visible = True
        lblHead.Text = "DELETE STATUS"
        PanelMessage.Visible = True
        lblMessage.Text = "Plese Wait. It's Take Some Time. User Template Deleting ..."
        ProgressBar1.Visible = True
        CdNo = 0
        SeleItemCnt = 0
        UpCnt = 0
        UpPer = 0
        vMachineNumber = 1
        ProgressBar1.Value = UpPer
        Me.Refresh()
        TbDelUser.Clear()
        If bConn = False Then
            MessageBox.Show("Connection Failed....")
            Exit Sub
        End If
        For Each Sdrow As DataRow In TbEmpBio.Rows
            If Sdrow("ESelect") Then
                SeleItemCnt = SeleItemCnt + 1
                For kLogs = 0 To 9
                    test = AxCZKEM1.SSR_GetUserTmpStr(1, Sdrow("EUserId"), CLng(kLogs), tempstr, tmpLength)
                    If test Then
                        dRow = TbDelUser.NewRow
                        dRow("DelUserId") = Sdrow("EUserId")
                        dRow("DelIndex") = kLogs
                        TbDelUser.Rows.Add(dRow)
                    End If
                Next
            End If
        Next
        If SeleItemCnt = 0 Then
            MessageBox.Show("Should be Select Minimum One User...")
            btnDeleteUserData.Visible = True
            btnDeviceDisconnect.Visible = True
            Exit Sub
        End If
        DeviceEnabled = AxCZKEM1.EnableDevice(1, False)
        For Each Sdrow As DataRow In TbDelUser.Rows
            AxCZKEM1.SSR_DeleteEnrollData(1, Sdrow("DelUserId"), Sdrow("DelIndex"))
            AxCZKEM1.SSR_DeleteEnrollDataExt(1, Sdrow("DelUserId"), Sdrow("DelIndex"))
            If CdNo <> Sdrow("DelUserId") Then
                CdNo = Sdrow("DelUserId")
                UpCnt = UpCnt + 1
                UpPer = Int((UpCnt / SeleItemCnt) * 100)
                If UpPer > 100 Then UpPer = 100
                ProgressBar1.Value = UpPer
                ProgressBar1.Refresh()
                Me.Refresh()
                Thread.Sleep(500)
            End If
        Next
        AxCZKEM1.RefreshData(1)
        DeviceEnabled = AxCZKEM1.EnableDevice(1, True)
        lblMessage.Text = "Plese Wait. The Device has Restarting ..."
        ProgressBar1.Value = 100
        Me.Refresh()
        Thread.Sleep(500)
        AxCZKEM1.RestartDevice(1)
        MessageBox.Show("User Data Deleted...")
        Call pprReset()
    End Sub
End Class