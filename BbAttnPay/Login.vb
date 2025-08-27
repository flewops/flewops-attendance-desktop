Imports System.Data.SqlClient
Imports System.IO

'Imports Microsoft.SqlServer.Management.Common
'Imports Microsoft.SqlServer.Management.Smo

Public Class Login
    Dim ConSer As String
    Dim ConDat As String

    Private Sub Connect()
        txtUName.Text = txtUName.Text.ToLower.Trim

        On Error GoTo ErrorHandle
        gsSql = "Data Source=" & ConSer.Trim & ";Initial Catalog=" & ConDat.Trim & ";Persist Security Info=True;User ID=" & txtUName.Text.ToString.Trim & ";Password=" & txtPWord.Text.ToString.Trim
        gDbConnection.ConnectionString = gsSql
        gDbConnection.Open()
        'MessageBox.Show("1")
        gdProcessDate = CDate(Format(dtpProc.Value, "yyyy/MM/dd"))

        If Val(Format(gdProcessDate, "MM")) < 4 Then
            gsFinyear = CStr(Val(Format(gdProcessDate, "yyyy")) - 1)
        Else
            gsFinyear = CStr(Val(Format(gdProcessDate, "yyyy")))
        End If

        sUserId = txtUName.Text.Trim.ToLower
        sUserPwd = txtPWord.Text.Trim
        sServerName = ConSer
        sDatabaseName = ConDat

        Call glblMonth()
        Call MonthYearFill()
        Call AttnShiftGridStucture()
        Call AttnGridFill()


        Call MDI.AllTableFill()
        MDI.MenuStrip.Visible = True
        MDI.TsbExit.Enabled = True
        MDI.ToolStripButton1.Enabled = True
        If sUserId = "admin" Or sUserId = "paygen" Then
            'all open
        Else
            MDI.EarningHeadMenuItem.Visible = False
            MDI.DeductionHeadMenuItem.Visible = False
            MDI.SalaryAdvanceToolStripMenuItem.Visible = False
            MDI.PayCalculationMenuItem.Visible = False
            MDI.PAYROLLToolStripMenuItem.Visible = False
            MDI.CURRENTSALARYToolStripMenuItem.Visible = False
        End If
        Me.Close()
        Exit Sub

ErrorHandle:
        Dim ErrMsg As String
        ErrMsg = "Login Failed !! Possible Reasons: " & vbNewLine
        ErrMsg = ErrMsg & "    1. Invalid Server Name" & vbNewLine
        ErrMsg = ErrMsg & "    2. Invalid User Name" & vbNewLine
        ErrMsg = ErrMsg & "    3. Invalid Password (CAPS LOCK may be accidently ON)" & vbNewLine
        ErrMsg = ErrMsg & Err.Description
        MessageBox.Show(ErrMsg, "Connection Failed", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button2, MessageBoxOptions.DefaultDesktopOnly, False)
        End
    End Sub

    Private Sub Login_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.MdiParent = MDI
        sUnitName = "B&B SOFTWARE"
        'server name
        'ConSer = "LOGASREE\SQLEXPRESS"
        'ConSer = "YAZHINI"
        'ConSer = "VISHNU\EXPRESS" 97917 44126
        'ConSer = "PRANESH\SQLEXPRESS"
        'ConSer = System.Net.Dns.GetHostName & "\SQLEXPRESS"
        'ConSer = "YAZHINI"
        ConSer = "103.224.34.72"          'JAISON 


        'DataBase Name
        SingleUser = False
        ConDat = "BbPayRoll"
        If ConSer = "LOGASREE\SQLEXPRESS" Or ConSer = "YAZHINI" Or ConSer = "PRANESH\SQLEXPRESS" Or ConSer = "VISHNU\EXPRESS" Then
            txtUName.Text = "soft"
            txtPWord.Text = "soft"
        Else
            'sUnitName = "KRISHNAVENI CORBONS"
            'SingleUser = True
        End If

        DivCode = "01"
        dtpProc.Value = Now
        dtpProc.CalendarForeColor = Color.DarkGreen
        dtpProc.CalendarMonthBackground = Color.PeachPuff
        dtpProc.CalendarTitleBackColor = Color.DarkGreen
        dtpProc.CalendarTitleForeColor = Color.PeachPuff
        dtpProc.CalendarTrailingForeColor = Color.PeachPuff

        'DIVISION NAME FILL
        'gsSql = "Driver={SQL Server};server=" & Trim(ConSer) & ";database=BbPAGen;uid=sa;pwd=;"
        'With gConn_Login
        '    .ConnectionString = gsSql
        '    .CursorLocation = ADODB.CursorLocationEnum.adUseClient
        '    .CommandTimeout = 0
        '    .Open()
        'End With

        ''cmbPlant.Items.Clear()
        ''cmbPlant.Items.Add("PLANT - I")
        ''cmbPlant.SelectedIndex = 0
        ''cmbPlant.Visible = False
        txtUName.Focus()
    End Sub

    Private Sub txtUName_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtUName.KeyPress, txtPWord.KeyPress
        If e.KeyChar = "'" Then e.KeyChar = ""
    End Sub

    Private Sub txtUName_KeyDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtUName.KeyDown, txtPWord.KeyDown
        If e.KeyCode = 13 Then SendKeys.Send("{TAB}")
    End Sub

    Private Sub BtnConnect_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles BtnConnect.Click
        If Trim(txtUName.Text.ToString) = "" Then
            MessageBox.Show("Should be Enter User Name ...", "Login", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.ServiceNotification, False)
        ElseIf Trim(txtPWord.Text.ToString) = "" Then
            MessageBox.Show("Should be Enter Password ...", "Login", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.ServiceNotification, False)
            'ElseIf Trim(cmbPlant.Text.ToString) = "" Or cmbPlant.SelectedIndex = -1 Then
            '    MessageBox.Show("Should be Select Plant ...", "Login", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.ServiceNotification, False)
        Else
            Call Connect()
            Exit Sub
        End If
    End Sub

    Private Sub BtnExit_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles BtnExit.Click
        End
    End Sub
End Class
