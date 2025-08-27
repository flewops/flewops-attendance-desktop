
Public Class frmTrnManAttnManual
    Dim TbMon As DataTable
    Dim TbLeave As DataTable
    Dim TbDaily As DataTable
    Dim TbShiftMas As DataTable
    Dim TbAttAbbr As DataTable
    Dim Rws As DataRow
    Dim FindLeaveRow() As DataRow
    Dim FindShiftRow() As DataRow
    Dim FindViewResult() As DataRow
    Dim Sb, Bb, Kb As Integer
    Dim GrRw, GrCl As Integer
    Dim SenderCall As Object
    Dim ECall As System.EventArgs
    Dim EmpCd As String
    Dim CurDay, CurMon, CurYear As String
    Dim AtDateYMD As String
    Dim CurDate As Date
    Dim DumDate, SelDate As Date
    Dim MaxDt, MinDt As Date
    Dim ActPer, CpWork As Single
    Dim CpLeave, ClWork As Single
    Dim HrAtDay, nLvDay As Single
    Dim nAbsDay, WkOffDay, NfhDay As Single
    Dim ShiftCd, ShiftDetl As String
    Dim YrMonName As String
    Dim PnPnPn As String
    Dim BfCd, NxCd As String
    Dim SfFrTm, SfToTm As Date
    Dim SfStMn, SfEdMn As Integer
    Dim ActWorkMin As Integer
    Dim ActOtHr As Integer
    Dim BfEdMn, NxStMn As Date
    Dim AdStr As String
    Dim DocNo As Integer
    Dim DelLog As String
    Dim AddItemText, TestText As String
    Dim HeaderToolTip As String
    Dim FltText, FindText As String
    Dim MustMark As String
    Dim ActStTm, ActEdTm As Date
    Dim TotWoDay, NfhWkOff As Single
    Dim OtHrs As Single
    Dim BrkHrs As Single
    Dim SplAttn As Single
    Dim ClClNmNm As String
    Dim OtAllowedFlag, LunchDeduFlag As Boolean
    Dim OtMinTm, LunchMinTm As Integer
    Dim PreNxtDate As Date
    Dim FromToTimeAdd As Date
    Dim CalcPlace As String
    Dim LateOut_OTMin As Integer
    Dim LeaveEditFlg As Boolean
    Dim LeaveTot As Single
    Dim CurLvCode As String
    Dim ManAttnCode As Integer
    Dim ManAttnAbbr, ManBranCode As String
    Dim ManWeekOffFlg, ManHoliFlag As Boolean
    Dim ManWeekOffDay As Int16
    Dim ManOtMinute, ManLateinMinute As Single
    Dim ManEarlyInMinute, ManEarlyOutMinute As Single
    Dim ManBreakinMinute As Single
    Dim TmpDayNo, LastDAyNo As Integer
    Dim ReminderMinute As Integer
    Dim MinCalc As Single
    Dim GridColNo As Integer
    Dim LoopDate As Date
    Dim MaxLvNo As Integer
    Dim LeaveCalc As String
    Dim QryFilter As String
    Dim SbCnt As Integer
    Dim DataRw As DataRow
    Dim CompTake As Single

    Private Sub frmManAttnAll_Deactivate(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Deactivate
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, False, False, False, False, False, False, False)
        Mode = ""
        MDI.ToolStripLabel1.Text = ""
        MDI.ToolStripLabel3.Text = ""
        MDI.MenuStrip.Visible = True
    End Sub

    Private Sub frmManAttnAll_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.MdiParent = MDI
        MDI.MenuStrip.Visible = False
        MDI.ToolStripLabel1.Text = "MANUAL ATTENDANCE"
        MDI.ToolStripLabel3.Text = ""
        Call Frm_Clear(Me)
        Call GridStru()
        Call glblMonth()

        'ContextMenuStrip1.Enabled = False
        cmbMonth.Items.Clear()
        gsSql = "select distinct year(lAttDate) as nYear, month(lAttdate) as nMon from BbAtten..PrDlyAttn " _
                & "order by nYear desc, nMon desc "
        Dim gDataSetMonDetl As New DataSet
        Call DataSet_Filling(gDataSetMonDetl, gsSql)
        If gDataSetMonDetl.Tables(0).Rows.Count > 0 Then
            For Each dtRow As DataRow In gDataSetMonDetl.Tables(0).Rows
                cmbMonth.Items.Add(dtRow("nYear") & " ~ " & glbMonth(dtRow("nMon"), 2))
            Next
        Else
            cmbMonth.Items.Add(gdProcessDate.Year & " ~ JANUARY")
            cmbMonth.Items.Add(gdProcessDate.Year & " ~ FEBRUARY")
            cmbMonth.Items.Add(gdProcessDate.Year & " ~ MARCH")
            cmbMonth.Items.Add(gdProcessDate.Year & " ~ APRIL")
            cmbMonth.Items.Add(gdProcessDate.Year & " ~ MAY")
            cmbMonth.Items.Add(gdProcessDate.Year & " ~ JUNE")
            cmbMonth.Items.Add(gdProcessDate.Year & " ~ JULY")
            cmbMonth.Items.Add(gdProcessDate.Year & " ~ AUGUST")
            cmbMonth.Items.Add(gdProcessDate.Year & " ~ SEPTEMBER")
            cmbMonth.Items.Add(gdProcessDate.Year & " ~ OCTOBER")
            cmbMonth.Items.Add(gdProcessDate.Year & " ~ NOVEMBER")
            cmbMonth.Items.Add(gdProcessDate.Year & " ~ DECEMBER")
        End If
        Call pprReset()
        cmbMonth.Enabled = False
        Call ShiftFilling()
    End Sub

    Public Sub pprSave()
        'dsgdsgas
    End Sub

    Public Sub pprReset()
        Call Frm_Clear(Me)
        Call Mdi_ToolBar_Ctrl(False, True, False, False, False, False, True, True, False, False, False, False)
        MDI.ToolStripLabel3.Text = ""
        Me.WindowState = FormWindowState.Maximized
        txtEmpl.ReadOnly = True
        TbMon.Clear()
        cmbMonth.Enabled = False
        txtShift.Text = ""
        lblStart.Text = ""
        lblEnd.Text = ""
        PnlAdj.Visible = False
        lblDate.Text = "Date: "
        EmpCd = ""
        TbMon.DefaultView.RowFilter = Nothing
        grdMon.Columns(0).HeaderCell.ToolTipText = "! NONE !"
        grdMon.Columns(1).HeaderCell.ToolTipText = "! NONE !"
        grdMon.Columns(2).HeaderCell.ToolTipText = "! NONE !"
        grdMon.Columns(3).HeaderCell.ToolTipText = "! NONE !"
        txtBranch.Text = "ALL"
        txtDept.Text = "ALL"
        txtBranch.ReadOnly = True
        txtDept.ReadOnly = True
    End Sub

    Public Sub pprModify()
        Call Frm_Clear(Me)
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, False, True, False, False, False, False, False)
        MDI.ToolStripLabel3.Text = "MODIFY"
        lbl01.ForeColor = Color.Maroon
        lbl02.ForeColor = Color.Maroon
        lbl03.ForeColor = Color.Maroon
        lbl04.ForeColor = Color.Maroon
        lbl07.ForeColor = Color.Maroon
        lbl08.ForeColor = Color.Maroon
        lbl09.ForeColor = Color.Maroon
        lbl10.ForeColor = Color.Maroon
        lbl11.ForeColor = Color.Maroon
        lbl14.ForeColor = Color.Maroon
        cmbMonth.Enabled = True
        cmbMonth.Focus()
        TbMon.Clear()
        grdMon.Refresh()
        PnlAdj.Visible = False
        txtBranch.Text = "ALL"
        txtDept.Text = "ALL"
        txtBranch.ReadOnly = True
        txtDept.ReadOnly = True
    End Sub

    Private Sub GridStru()
        TbMon = New DataTable("MonAttn")
        TbMon.Columns.Add(New DataColumn("Enroll", GetType(String)))    '0
        TbMon.Columns.Add(New DataColumn("EName", GetType(String)))     '1
        TbMon.Columns.Add(New DataColumn("BranName", GetType(String)))
        TbMon.Columns.Add(New DataColumn("CatgName", GetType(String)))  '2
        TbMon.Columns.Add(New DataColumn("Dept", GetType(String)))      '3    
        TbMon.Columns.Add(New DataColumn("MisPun", GetType(Single)))
        TbMon.Columns.Add(New DataColumn("D01", GetType(String)))       '5
        TbMon.Columns.Add(New DataColumn("D02", GetType(String)))       '6
        TbMon.Columns.Add(New DataColumn("D03", GetType(String)))       '7
        TbMon.Columns.Add(New DataColumn("D04", GetType(String)))       '8
        TbMon.Columns.Add(New DataColumn("D05", GetType(String)))       '9
        TbMon.Columns.Add(New DataColumn("D06", GetType(String)))       '10
        TbMon.Columns.Add(New DataColumn("D07", GetType(String)))       '11
        TbMon.Columns.Add(New DataColumn("D08", GetType(String)))       '12
        TbMon.Columns.Add(New DataColumn("D09", GetType(String)))       '13
        TbMon.Columns.Add(New DataColumn("D10", GetType(String)))       '14
        TbMon.Columns.Add(New DataColumn("D11", GetType(String)))       '15
        TbMon.Columns.Add(New DataColumn("D12", GetType(String)))       '16
        TbMon.Columns.Add(New DataColumn("D13", GetType(String)))       '17
        TbMon.Columns.Add(New DataColumn("D14", GetType(String)))       '18
        TbMon.Columns.Add(New DataColumn("D15", GetType(String)))       '19
        TbMon.Columns.Add(New DataColumn("D16", GetType(String)))       '20
        TbMon.Columns.Add(New DataColumn("D17", GetType(String)))       '21
        TbMon.Columns.Add(New DataColumn("D18", GetType(String)))       '22
        TbMon.Columns.Add(New DataColumn("D19", GetType(String)))       '23
        TbMon.Columns.Add(New DataColumn("D20", GetType(String)))       '24
        TbMon.Columns.Add(New DataColumn("D21", GetType(String)))       '25
        TbMon.Columns.Add(New DataColumn("D22", GetType(String)))       '26
        TbMon.Columns.Add(New DataColumn("D23", GetType(String)))       '27
        TbMon.Columns.Add(New DataColumn("D24", GetType(String)))       '28
        TbMon.Columns.Add(New DataColumn("D25", GetType(String)))       '29
        TbMon.Columns.Add(New DataColumn("D26", GetType(String)))       '30
        TbMon.Columns.Add(New DataColumn("D27", GetType(String)))       '31
        TbMon.Columns.Add(New DataColumn("D28", GetType(String)))       '32
        TbMon.Columns.Add(New DataColumn("D29", GetType(String)))       '33
        TbMon.Columns.Add(New DataColumn("D30", GetType(String)))       '34
        TbMon.Columns.Add(New DataColumn("D31", GetType(String)))       '35
        TbMon.Columns.Add(New DataColumn("ActPre", GetType(Single)))    '43
        TbMon.Columns.Add(New DataColumn("MOtHr", GetType(Single)))     '51
        TbMon.Columns.Add(New DataColumn("nLeave", GetType(Single)))    '44
        TbMon.Columns.Add(New DataColumn("SalLv", GetType(Single)))     '52
        TbMon.Columns.Add(New DataColumn("Absent", GetType(Single)))    '45
        TbMon.Columns.Add(New DataColumn("WkOff", GetType(Single)))     '46
        TbMon.Columns.Add(New DataColumn("NFH", GetType(Single)))       '47
        TbMon.Columns.Add(New DataColumn("NfhWeekOff", GetType(Single))) '48
        TbMon.Columns.Add(New DataColumn("HrAttn", GetType(Single)))    '49
        TbMon.Columns.Add(New DataColumn("TotWorkDay", GetType(Single))) '50 
        TbMon.Columns.Add(New DataColumn("MLteIn", GetType(Single)))    '62
        TbMon.Columns.Add(New DataColumn("MEarOut", GetType(Single)))   '63
        TbMon.Columns.Add(New DataColumn("MBrkMin", GetType(Single)))   '59
        TbMon.Columns.Add(New DataColumn("CmBal", GetType(Single)))     '40
        TbMon.Columns.Add(New DataColumn("CWork", GetType(Single)))     '41
        TbMon.Columns.Add(New DataColumn("CLeave", GetType(Single)))    '42        
        TbMon.Columns.Add(New DataColumn("CmBal_Old", GetType(Single))) '4        
        TbMon.Columns.Add(New DataColumn("ECode", GetType(String)))     '36
        TbMon.Columns.Add(New DataColumn("Mode", GetType(String)))      '37
        TbMon.Columns.Add(New DataColumn("Bran", GetType(String)))      '38
        TbMon.Columns.Add(New DataColumn("WOff", GetType(String)))      '39
        TbMon.Columns.Add(New DataColumn("CatgCd", GetType(String)))    '55
        TbMon.Columns.Add(New DataColumn("ShiftGroup", GetType(String))) '56
        TbMon.Columns.Add(New DataColumn("AttnFrom", GetType(String)))  '57
        TbMon.Columns.Add(New DataColumn("MShiftHr", GetType(Single)))  '58
        TbMon.Columns.Add(New DataColumn("CatgWeek", GetType(String)))  '60
        TbMon.Columns.Add(New DataColumn("CatgNhf", GetType(String)))   '61
        grdMon.DataSource = TbMon
        grdMon.Refresh()

        Call Grid_Coloum(grdMon, True, True, 16, 16, "Enroll", "ENROLL NO", 50, "", 1)
        Call Grid_Coloum(grdMon, True, True, 16, 16, "EName", "EMPLOYEE NAME", 160, "", 1)
        Call Grid_Coloum(grdMon, True, True, 16, 16, "BranName", "BRANCH", 100, "", 1)
        Call Grid_Coloum(grdMon, True, True, 16, 16, "CatgName", "CATEGORY", 100, "", 1)
        Call Grid_Coloum(grdMon, True, True, 16, 16, "Dept", "DEPART MENT", 100, "", 1)
        Call Grid_Coloum(grdMon, True, False, 32, 32, "MisPun", "Mis Punch", 0, "", 1)
        Call Grid_Coloum(grdMon, True, True, 32, 32, "D01", "1", 30, "", 1)
        Call Grid_Coloum(grdMon, True, True, 32, 32, "D02", "2", 30, "", 1)
        Call Grid_Coloum(grdMon, True, True, 32, 32, "D03", "3", 30, "", 1)
        Call Grid_Coloum(grdMon, True, True, 32, 32, "D04", "4", 30, "", 1)
        Call Grid_Coloum(grdMon, True, True, 32, 32, "D05", "5", 30, "", 1)
        Call Grid_Coloum(grdMon, True, True, 32, 32, "D06", "6", 30, "", 1)
        Call Grid_Coloum(grdMon, True, True, 32, 32, "D07", "7", 30, "", 1)
        Call Grid_Coloum(grdMon, True, True, 32, 32, "D08", "8", 30, "", 1)
        Call Grid_Coloum(grdMon, True, True, 32, 32, "D09", "9", 30, "", 1)
        Call Grid_Coloum(grdMon, True, True, 32, 32, "D10", "10", 30, "", 1)
        Call Grid_Coloum(grdMon, True, True, 32, 32, "D11", "11", 30, "", 1)
        Call Grid_Coloum(grdMon, True, True, 32, 32, "D12", "12", 30, "", 1)
        Call Grid_Coloum(grdMon, True, True, 32, 32, "D13", "13", 30, "", 1)
        Call Grid_Coloum(grdMon, True, True, 32, 32, "D14", "14", 30, "", 1)
        Call Grid_Coloum(grdMon, True, True, 32, 32, "D15", "15", 30, "", 1)
        Call Grid_Coloum(grdMon, True, True, 32, 32, "D16", "16", 30, "", 1)
        Call Grid_Coloum(grdMon, True, True, 32, 32, "D17", "17", 30, "", 1)
        Call Grid_Coloum(grdMon, True, True, 32, 32, "D18", "18", 30, "", 1)
        Call Grid_Coloum(grdMon, True, True, 32, 32, "D19", "19", 30, "", 1)
        Call Grid_Coloum(grdMon, True, True, 32, 32, "D20", "20", 30, "", 1)
        Call Grid_Coloum(grdMon, True, True, 32, 32, "D21", "21", 30, "", 1)
        Call Grid_Coloum(grdMon, True, True, 32, 32, "D22", "22", 30, "", 1)
        Call Grid_Coloum(grdMon, True, True, 32, 32, "D23", "23", 30, "", 1)
        Call Grid_Coloum(grdMon, True, True, 32, 32, "D24", "24", 30, "", 1)
        Call Grid_Coloum(grdMon, True, True, 32, 32, "D25", "25", 30, "", 1)
        Call Grid_Coloum(grdMon, True, True, 32, 32, "D26", "26", 30, "", 1)
        Call Grid_Coloum(grdMon, True, True, 32, 32, "D27", "27", 30, "", 1)
        Call Grid_Coloum(grdMon, True, True, 32, 32, "D28", "28", 30, "", 1)
        Call Grid_Coloum(grdMon, True, False, 32, 32, "D29", "29", 30, "", 1)
        Call Grid_Coloum(grdMon, True, False, 32, 32, "D30", "30", 30, "", 1)
        Call Grid_Coloum(grdMon, True, False, 32, 32, "D31", "31", 30, "", 1)
        Call Grid_Coloum(grdMon, True, True, 16, 64, "CmBal", "Comp Opg", 50, "", 1)
        Call Grid_Coloum(grdMon, True, True, 16, 64, "CWork", "Comp Work", 50, "", 1)
        Call Grid_Coloum(grdMon, True, True, 16, 64, "CLeave", "Comp Leaves", 50, "", 1)
        Call Grid_Coloum(grdMon, True, True, 16, 64, "ActPre", "Actual Pres", 50, "", 1)
        Call Grid_Coloum(grdMon, True, True, 16, 64, "nLeave", "Leave", 50, "", 1)
        Call Grid_Coloum(grdMon, True, True, 16, 64, "Absent", "Absent", 50, "", 1)
        Call Grid_Coloum(grdMon, True, True, 16, 64, "WkOff", "Week Off", 50, "", 1)
        Call Grid_Coloum(grdMon, True, True, 16, 64, "NFH", "N.F.H", 50, "", 1)
        Call Grid_Coloum(grdMon, True, True, 16, 64, "NfhWeekOff", "NFH & Weekly", 60, "", 1)
        Call Grid_Coloum(grdMon, True, True, 16, 64, "HrAttn", "Salary Calc Days", 50, "", 1)
        Call Grid_Coloum(grdMon, True, True, 16, 64, "TotWorkDay", "Mon. Calc Days", 50, "", 1)
        Call Grid_Coloum(grdMon, True, True, 16, 64, "MOtHr", "O.T. Min", 50, "", 1)
        Call Grid_Coloum(grdMon, True, True, 16, 64, "SalLv", "Salary Paid Leaves", 50, "", 1)
        Call Grid_Coloum(grdMon, True, True, 16, 64, "MLteIn", "Late In", 50, "", 1)
        Call Grid_Coloum(grdMon, True, True, 16, 64, "MEarOut", "Early Out", 50, "", 1)
        Call Grid_Coloum(grdMon, True, False, 16, 16, "CmBal_Old", "", 0, "", 1)
        Call Grid_Coloum(grdMon, True, False, 16, 16, "ECode", "cEmpCode", 0, "", 1)
        Call Grid_Coloum(grdMon, True, False, 16, 16, "Mode", "Mode", 0, "", 1)
        Call Grid_Coloum(grdMon, True, False, 16, 16, "Bran", "cBranCode", 0, "", 1)
        Call Grid_Coloum(grdMon, True, False, 16, 64, "WOff", "nWeekOff", 0, "", 1)
        Call Grid_Coloum(grdMon, True, False, 16, 64, "CatgCd", "CatgCd", 0, "", 1)
        Call Grid_Coloum(grdMon, True, False, 16, 64, "ShiftGroup", "ShiftGroup", 0, "", 1)
        Call Grid_Coloum(grdMon, True, False, 16, 64, "AttnFrom", "AttnFrom", 0, "", 1)
        Call Grid_Coloum(grdMon, True, False, 16, 64, "MShiftHr", "nOtHrs", 0, "", 1)
        Call Grid_Coloum(grdMon, True, True, 16, 64, "MBrkMin", "Break Min", 50, "", 1)
        Call Grid_Coloum(grdMon, True, False, 16, 64, "CatgWeek", "cWeekElig", 0, "", 1)
        Call Grid_Coloum(grdMon, True, False, 16, 64, "CatgNhf", "cNfhElig", 0, "", 1)


        'freeze
        grdMon.Columns("Dept").Frozen = True
        'format
        grdMon.Columns("WOff").DefaultCellStyle.Format = "#0.0"
        grdMon.Columns("CmBal").DefaultCellStyle.Format = "#0.0"
        grdMon.Columns("CWork").DefaultCellStyle.Format = "#0.0"
        grdMon.Columns("CLeave").DefaultCellStyle.Format = "#0.0"
        grdMon.Columns("ActPre").DefaultCellStyle.Format = "#0.0"
        grdMon.Columns("nLeave").DefaultCellStyle.Format = "#0.0"
        grdMon.Columns("Absent").DefaultCellStyle.Format = "#0.0"
        grdMon.Columns("WkOff").DefaultCellStyle.Format = "#0.0"
        grdMon.Columns("NFH").DefaultCellStyle.Format = "#0.0"
        grdMon.Columns("NfhWeekOff").DefaultCellStyle.Format = "#0.0"
        grdMon.Columns("HrAttn").DefaultCellStyle.Format = "#0.0"
        grdMon.Columns("TotWorkDay").DefaultCellStyle.Format = "#0.0"
        grdMon.Columns("MOtHr").DefaultCellStyle.Format = "#0.00"
        grdMon.Columns("SalLv").DefaultCellStyle.Format = "#0.00"
        grdMon.Columns("MBrkMin").DefaultCellStyle.Format = "#0.00"
        grdMon.Columns("MLteIn").DefaultCellStyle.Format = "#0.00"
        grdMon.Columns("MEarOut").DefaultCellStyle.Format = "#0.00"

        'DAILY ATTENDANCE
        TbDaily = New DataTable("DailyAttn")
        TbDaily.Columns.Add(New DataColumn("DayNo", GetType(Single)))
        TbDaily.Columns.Add(New DataColumn("DayAttn", GetType(String)))
        TbDaily.Columns.Add(New DataColumn("DayLateIn", GetType(Single)))
        TbDaily.Columns.Add(New DataColumn("DayEarlyIn", GetType(Single)))
        TbDaily.Columns.Add(New DataColumn("DayEarlyOut", GetType(Single)))
        TbDaily.Columns.Add(New DataColumn("DayBrkHrs", GetType(Single)))
        TbDaily.Columns.Add(New DataColumn("DayOtHrs", GetType(Single)))
        TbDaily.Columns.Add(New DataColumn("DayPerm", GetType(Single)))
        TbDaily.Columns.Add(New DataColumn("DayOnDuty", GetType(Single)))
        TbDaily.Columns.Add(New DataColumn("DayTotHrs", GetType(Single)))
        TbDaily.Columns.Add(New DataColumn("DayShiftTime", GetType(String)))
        TbDaily.Columns.Add(New DataColumn("DayPun01", GetType(String)))
        TbDaily.Columns.Add(New DataColumn("DayPun02", GetType(String)))
        TbDaily.Columns.Add(New DataColumn("DayPun03", GetType(String)))
        TbDaily.Columns.Add(New DataColumn("DayPun04", GetType(String)))
        TbDaily.Columns.Add(New DataColumn("DayPun05", GetType(String)))
        TbDaily.Columns.Add(New DataColumn("DayPun06", GetType(String)))
        TbDaily.Columns.Add(New DataColumn("DayPun07", GetType(String)))
        TbDaily.Columns.Add(New DataColumn("DayPun08", GetType(String)))
        TbDaily.Columns.Add(New DataColumn("DayPun09", GetType(String)))
        TbDaily.Columns.Add(New DataColumn("DayPun10", GetType(String)))
        TbDaily.Columns.Add(New DataColumn("DayActAttn", GetType(String)))
        grdDaily.DataSource = TbDaily
        grdDaily.Refresh()

        Call Grid_Coloum(grdDaily, True, True, 32, 32, "DayNo", "Day", 40, "", 0)
        Call Grid_Coloum(grdDaily, True, True, 32, 32, "DayAttn", "Atten", 40, "", 0)
        Call Grid_Coloum(grdDaily, True, True, 32, 64, "DayTotHrs", "Total", 40, "", 0)
        Call Grid_Coloum(grdDaily, True, True, 32, 64, "DayLateIn", "Late", 40, "", 0)
        Call Grid_Coloum(grdDaily, True, True, 32, 64, "DayEarlyOut", "E.Out", 40, "", 0)
        Call Grid_Coloum(grdDaily, True, True, 32, 64, "DayEarlyIn", "E.In", 40, "", 0)
        Call Grid_Coloum(grdDaily, True, True, 32, 64, "DayOtHrs", "O.T.", 40, "", 0)
        Call Grid_Coloum(grdDaily, True, True, 32, 64, "DayBrkHrs", "Break", 40, "", 0)
        Call Grid_Coloum(grdDaily, True, True, 32, 64, "DayPerm", "Permis", 40, "", 0)
        Call Grid_Coloum(grdDaily, True, True, 32, 64, "DayOnDuty", "O.D.", 40, "", 0)
        Call Grid_Coloum(grdDaily, True, False, 32, 16, "DayShiftTime", "Shift Time", 90, "", 0)
        Call Grid_Coloum(grdDaily, True, False, 32, 64, "DayPun01", "IN", 40, "", 0)
        Call Grid_Coloum(grdDaily, True, False, 32, 64, "DayPun02", "OUT", 40, "", 0)
        Call Grid_Coloum(grdDaily, True, False, 32, 64, "DayPun03", "IN", 40, "", 0)
        Call Grid_Coloum(grdDaily, True, False, 32, 64, "DayPun04", "OUT", 40, "", 0)
        Call Grid_Coloum(grdDaily, True, False, 32, 64, "DayPun05", "IN", 40, "", 0)
        Call Grid_Coloum(grdDaily, True, False, 32, 64, "DayPun06", "OUT", 40, "", 0)
        Call Grid_Coloum(grdDaily, True, False, 32, 64, "DayPun07", "IN", 40, "", 0)
        Call Grid_Coloum(grdDaily, True, False, 32, 64, "DayPun08", "OUT", 40, "", 0)
        Call Grid_Coloum(grdDaily, True, False, 32, 64, "DayPun09", "IN", 40, "", 0)
        Call Grid_Coloum(grdDaily, True, False, 32, 64, "DayPun10", "OUT", 40, "", 0)
        Call Grid_Coloum(grdDaily, True, False, 32, 64, "DayActAttn", "Actual Attendance", 0, "", 0)



        grdDaily.Columns("DayShiftTime").Frozen = True
        'grdDaily.Columns("DayAttn").Frozen = True
        'grdDaily.Columns("DayBrkHrs").Frozen = True

        grdDaily.Columns("DayTotHrs").DefaultCellStyle.Format = "#0.00"
        grdDaily.Columns("DayLateIn").DefaultCellStyle.Format = "#0.00"
        grdDaily.Columns("DayEarlyOut").DefaultCellStyle.Format = "#0.00"
        grdDaily.Columns("DayEarlyIn").DefaultCellStyle.Format = "#0.00"
        grdDaily.Columns("DayOtHrs").DefaultCellStyle.Format = "#0.00"
        grdDaily.Columns("DayBrkHrs").DefaultCellStyle.Format = "#0.00"
        grdDaily.Columns("DayPerm").DefaultCellStyle.Format = "#0.00"
        grdDaily.Columns("DayOnDuty").DefaultCellStyle.Format = "#0.00"




        'LEAVE DETAILS
        TbLeave = New DataTable("LeaveDetl")
        TbLeave.Columns.Add(New DataColumn("LvHead", GetType(String)))
        TbLeave.Columns.Add(New DataColumn("LvAbbr", GetType(String)))
        TbLeave.Columns.Add(New DataColumn("LvOpg", GetType(Single)))
        TbLeave.Columns.Add(New DataColumn("LvTake", GetType(Single)))
        TbLeave.Columns.Add(New DataColumn("LvCls", GetType(Single)))
        TbLeave.Columns.Add(New DataColumn("LvAdj", GetType(Single)))
        TbLeave.Columns.Add(New DataColumn("LvCode", GetType(String)))
        grdLeave.DataSource = TbLeave
        grdLeave.Refresh()

        Call Grid_Coloum(grdLeave, True, False, 16, 32, "LvCode", "", 0)
        Call Grid_Coloum(grdLeave, True, True, 16, 16, "LvHead", "LEAVE HEAD", 150)
        Call Grid_Coloum(grdLeave, True, True, 16, 16, "LvAbbr", "ABBRIVATION", 80)
        Call Grid_Coloum(grdLeave, True, True, 64, 64, "LvOpg", "OPENING", 70)
        Call Grid_Coloum(grdLeave, True, True, 64, 64, "LvTake", "TAKEN", 70)
        Call Grid_Coloum(grdLeave, True, True, 64, 64, "LvCls", "CLOSING", 70)
        Call Grid_Coloum(grdLeave, True, True, 64, 64, "LvAdj", "ADJUST", 70)
        grdLeave.Columns("LvOpg").DefaultCellStyle.Format = "#0.0"
        grdLeave.Columns("LvTake").DefaultCellStyle.Format = "#0.0"
        grdLeave.Columns("LvCls").DefaultCellStyle.Format = "#0.0"
        grdLeave.Columns("LvAdj").DefaultCellStyle.Format = "#0.0"
        grdLeave.Refresh()

        TbLeave.Clear()
        gsSql = "select * from BbPAGen..PrLeavMas order by cLeaveNo"
        Dim gDataSetLvMas As New DataSet
        Call DataSet_Filling(gDataSetLvMas, gsSql)
        For Each dtRow As DataRow In gDataSetLvMas.Tables(0).Rows
            DataRw = TbLeave.NewRow()
            DataRw.Item("LvCode") = dtRow("cLeaveNo")
            DataRw.Item("LvHead") = dtRow("cLeavDesc")
            DataRw.Item("LvAbbr") = dtRow("cLeavAbbr")
            DataRw.Item("LvOpg") = 0
            DataRw.Item("LvCls") = 0
            DataRw.Item("LvTake") = 0
            DataRw.Item("LvAdj") = 0
            TbLeave.Rows.Add(DataRw)
        Next

        'SHIFT MAS TABLE
        TbShiftMas = New DataTable("ShiftMas")
        TbShiftMas.Columns.Add(New DataColumn("SmSfCode", GetType(String)))
        TbShiftMas.Columns.Add(New DataColumn("SmSfName", GetType(String)))
        TbShiftMas.Columns.Add(New DataColumn("SmStart", GetType(String)))
        TbShiftMas.Columns.Add(New DataColumn("SmEnd", GetType(String)))
        TbShiftMas.Columns.Add(New DataColumn("SmDuration", GetType(Single)))
        TbShiftMas.Columns.Add(New DataColumn("SmLunBrkMin", GetType(Single)))
        TbShiftMas.Columns.Add(New DataColumn("SmLunStart", GetType(String)))
        TbShiftMas.Columns.Add(New DataColumn("SmLunEnd", GetType(String)))
        TbShiftMas.Columns.Add(New DataColumn("SmDayCalc", GetType(String)))
        TbShiftMas.Columns.Add(New DataColumn("SmAlice", GetType(String)))
        TbShiftMas.Columns.Add(New DataColumn("SmOtAllowed", GetType(Boolean)))
        TbShiftMas.Columns.Add(New DataColumn("SmOtMin", GetType(String)))

        'ATTANDANCE ABBRIVATION FILL
        TbAttAbbr = New DataTable("AttnAbbrMas")
        TbAttAbbr.Columns.Add(New DataColumn("AtAttnCode", GetType(Single)))
        TbAttAbbr.Columns.Add(New DataColumn("AtAttnAbbr", GetType(String)))
        TbAttAbbr.Columns.Add(New DataColumn("AtAttnName", GetType(String)))

        'BRANCH TABLE
        ContFindBran.Items.Clear()
        ContFindBran.Items.Add("ALL")
        ContFindBran.Items(0).Tag = "ALL"
        gsSql = "select * from BbPAGen..PrBranMas where cBranCode <> 'A0' order by cBranName "
        SbCnt = 1
        Dim gDataSetBran As New DataSet
        Call DataSet_Filling(gDataSetBran, gsSql)
        For Each dtRow As DataRow In gDataSetBran.Tables(0).Rows
            ContFindBran.Items.Add(dtRow("cBranName"))
            ContFindBran.Items(SbCnt).Tag = dtRow("cBranCode")
            SbCnt += 1
        Next

        'DEPARTMENT
        ContFindDept.Items.Clear()
        ContFindDept.Items.Add("ALL")
        ContFindDept.Items(0).Tag = "ALL"
        gsSql = "select * from BbPAGen..PrDeptMas where cDeptCode <> 'A0' order by cDeptName "
        SbCnt = 1
        Dim gDataSetDept As New DataSet
        Call DataSet_Filling(gDataSetDept, gsSql)
        For Each dtRow As DataRow In gDataSetDept.Tables(0).Rows
            ContFindDept.Items.Add(dtRow("cDeptAbbr"))
            ContFindDept.Items(SbCnt).Tag = dtRow("cDeptCode")
            SbCnt += 1
        Next
    End Sub

    Private Sub ShiftFilling()
         Dim AddItemText As String
        'ContDailyShiftFill.Items.Clear()
        gsSql = "select a.* from BbAtten..PrShiftMas a order by a.cShiftName, a.cAlice "
        Dim gDataSetBran As New DataSet
        Call DataSet_Filling(gDataSetBran, gsSql)
        For Each dtRow As DataRow In gDataSetBran.Tables(0).Rows
            AddItemText = dtRow("cAlice") & "  [" & dtRow("cShiftName") & " {" & Strings.Left(dtRow("cStTime"), 5) & " To " & Strings.Left(dtRow("cEdTime"), 5) & "}]"
            'ContDailyShiftFill.Items.Add(AddItemText)
            'ContDailyShiftFill.Items(ContDailyShiftFill.Items.Count - 1).Name = dtRow("cShift").ToString.Trim
            'ContDailyShiftFill.Items(ContDailyShiftFill.Items.Count - 1).ForeColor = Color.Green
            DataRw = TbShiftMas.NewRow()
            DataRw.Item("SmSfCode") = dtRow("cShift").ToString.Trim
            DataRw.Item("SmSfName") = dtRow("cShiftName").ToString.Trim
            DataRw.Item("SmStart") = dtRow("cStTime").ToString.Trim
            DataRw.Item("SmEnd") = dtRow("cEdTime").ToString.Trim
            DataRw.Item("SmDuration") = dtRow("nDurTime").ToString.Trim
            DataRw.Item("SmLunBrkMin") = dtRow("nMBrkTime").ToString.Trim
            DataRw.Item("SmLunStart") = dtRow("cMBrkFr").ToString.Trim
            DataRw.Item("SmLunEnd") = dtRow("cMBrkTo").ToString.Trim
            DataRw.Item("SmDayCalc") = dtRow("cDayCalc").ToString.Trim
            DataRw.Item("SmAlice") = dtRow("cAlice").ToString.Trim
            DataRw.Item("SmOtAllowed") = dtRow("cOtAllowed")
            DataRw.Item("SmOtMin") = dtRow("nOtMinimum")
            TbShiftMas.Rows.Add(DataRw)
        Next

        ''attandance abbrivation fill
        ContAbbr.Items.Clear()
        gsSql = "select * from BbAtten..PrAttAbbr where nAttCode not in(4,5,6,7,12,16,17,18,20) order by nAttCode "
        Dim gDsAbbr As New DataSet
        DataSet_Filling(gDsAbbr, gsSql)
        For Each DtRw As DataRow In gDsAbbr.Tables(0).Rows
            ContAbbr.Items.Add(DtRw("cAttAbbr").ToString.Trim & " ~ " & DtRw("cAttName").ToString.Trim)
            ContAbbr.Items(ContAbbr.Items.Count - 1).Name = DtRw("nAttCode").ToString.Trim
            ContAbbr.Items(ContAbbr.Items.Count - 1).ForeColor = Color.Green
            Rws = TbAttAbbr.NewRow()
            Rws.Item("AtAttnCode") = DtRw("nAttCode").ToString.Trim
            Rws.Item("AtAttnAbbr") = DtRw("cAttAbbr").ToString.Trim
            Rws.Item("AtAttnName") = DtRw("cAttName").ToString.Trim
            TbAttAbbr.Rows.Add(Rws)
        Next
    End Sub

    Private Sub EmpFill()
        TbMon.Clear()
        grdMon.Refresh()
        CurYear = Trim(Fun_GetString(cmbMonth.Text, 1, " ~ "))
        YrMonName = Trim(Fun_GetString(cmbMonth.Text, 2, " ~ "))
        If YrMonName.ToUpper.Trim = "JANUARY" Then
            CurMon = "01"
        ElseIf YrMonName.ToUpper.Trim = "FEBRUARY" Then
            CurMon = "02"
        ElseIf YrMonName.ToUpper.Trim = "MARCH" Then
            CurMon = "03"
        ElseIf YrMonName.ToUpper.Trim = "APRIL" Then
            CurMon = "04"
        ElseIf YrMonName.ToUpper.Trim = "MAY" Then
            CurMon = "05"
        ElseIf YrMonName.ToUpper.Trim = "JUNE" Then
            CurMon = "06"
        ElseIf YrMonName.ToUpper.Trim = "JULY" Then
            CurMon = "07"
        ElseIf YrMonName.ToUpper.Trim = "AUGUST" Then
            CurMon = "08"
        ElseIf YrMonName.ToUpper.Trim = "SEPTEMBER" Then
            CurMon = "09"
        ElseIf YrMonName.ToUpper.Trim = "OCTOBER" Then
            CurMon = "10"
        ElseIf YrMonName.ToUpper.Trim = "NOVEMBER" Then
            CurMon = "11"
        Else
            CurMon = "12"
        End If
        CurMon = glbMonth(CurMon, 1)
        MinDt = CDate(CurYear & "/" & CurMon & "/01")
        MaxDt = CDate(CurYear & "/" & CurMon & "/28")
        grdMon.Columns("D29").Visible = False
        grdMon.Columns("D30").Visible = False
        grdMon.Columns("D31").Visible = False
        For Kb = 1 To 3
            MaxDt = MaxDt.AddDays(1)
            If MaxDt.Month = Val(CurMon) Then
                grdMon.Columns("D" & MaxDt.Day).Visible = True
            Else
                MaxDt = MaxDt.AddDays(-1)
                Exit For
            End If
        Next
        grdMon.Refresh()

        cmbMonth.Enabled = False
        For Sb = 1 To 7
            If CDate(Sb & "/" & CurMon & "/" & CurYear).DayOfWeek = 0 Then
                WkOffDay = Sb
                Exit For
            End If
        Next
        gsSql = "exec BbAtten..sp_TAt_Muster_Form_Manual '" & Format(MinDt, "yyyy/MM/dd") & "', '" & Format(MaxDt, "yyyy/MM/dd") & "', ''"
        SbCnt = 1
        Dim gDataSetEmpFill As New DataSet
        Call DataSet_Filling(gDataSetEmpFill, gsSql)
        For Each DtRw As DataRow In gDataSetEmpFill.Tables(0).Rows
            If (Mode = "MOD" And DtRw("cPayGen").ToString.Trim = "N") Or Mode = "FIND" Then
                Rws = TbMon.NewRow()
                Rws.Item("Enroll") = DtRw("cTickNo")
                Rws.Item("EName") = DtRw("cEmpName")
                Rws.Item("BranName") = DtRw("cBranName")
                Rws.Item("CatgCd") = DtRw("cCatg")
                Rws.Item("CatgName") = DtRw("cCatgName")
                Rws.Item("Dept") = DtRw("cDeptAbbr")
                Rws.Item("ECode") = DtRw("cEmpCode")
                Rws.Item("Bran") = DtRw("cBranCode")
                Rws.Item("WOff") = DtRw("nWeekOff")
                Rws.Item("Mode") = ""
                Rws.Item("CmBal") = 0
                Rws.Item("D01") = DtRw("C01")
                Rws.Item("D02") = DtRw("C02")
                Rws.Item("D03") = DtRw("C03")
                Rws.Item("D04") = DtRw("C04")
                Rws.Item("D05") = DtRw("C05")
                Rws.Item("D06") = DtRw("C06")
                Rws.Item("D07") = DtRw("C07")
                Rws.Item("D08") = DtRw("C08")
                Rws.Item("D09") = DtRw("C09")
                Rws.Item("D10") = DtRw("C10")
                Rws.Item("D11") = DtRw("C11")
                Rws.Item("D12") = DtRw("C12")
                Rws.Item("D13") = DtRw("C13")
                Rws.Item("D14") = DtRw("C14")
                Rws.Item("D15") = DtRw("C15")
                Rws.Item("D16") = DtRw("C16")
                Rws.Item("D17") = DtRw("C17")
                Rws.Item("D18") = DtRw("C18")
                Rws.Item("D19") = DtRw("C19")
                Rws.Item("D20") = DtRw("C20")
                Rws.Item("D21") = DtRw("C21")
                Rws.Item("D22") = DtRw("C22")
                Rws.Item("D23") = DtRw("C23")
                Rws.Item("D24") = DtRw("C24")
                Rws.Item("D25") = DtRw("C25")
                Rws.Item("D26") = DtRw("C26")
                Rws.Item("D27") = DtRw("C27")
                Rws.Item("D28") = DtRw("C28")
                Rws.Item("D29") = DtRw("C29")
                Rws.Item("D30") = DtRw("C30")
                Rws.Item("D31") = DtRw("C31")
                Rws.Item("ActPre") = 0
                Rws.Item("CWork") = 0
                Rws.Item("CLeave") = 0
                Rws.Item("HrAttn") = 0
                Rws.Item("nLeave") = 0
                Rws.Item("Absent") = 0
                Rws.Item("WkOff") = DtRw("nWeekCalc")
                Rws.Item("NFH") = DtRw("nNFhCalc")
                Rws.Item("MOtHr") = DtRw("nOtMin")
                Rws.Item("MShiftHr") = 0
                Rws.Item("ShiftGroup") = DtRw("cGenCode")
                Rws.Item("AttnFrom") = DtRw("cAttnFrom")
                Rws.Item("TotWorkDay") = 0
                Rws.Item("SalLv") = DtRw("nSalLv")
                Rws.Item("MBrkMin") = DtRw("nBrkTm")
                Rws.Item("CatgWeek") = DtRw("cWeekElig")
                Rws.Item("CatgNhf") = DtRw("cNfhElig")
                Rws.Item("MLteIn") = DtRw("nLateIn")
                Rws.Item("MEarOut") = DtRw("nEarlyOut")
                Rws.Item("MisPun") = 0
                TbMon.Rows.Add(Rws)
                Sb = Sb + 1
            End If
        Next
        Call AttnAllCalc()
    End Sub

    Private Sub EmpSinglFill(ByVal SingleEmpCode As String)
        gsSql = "exec BbAtten..sp_TAt_Muster_Form_Manual '" & Format(MinDt, "yyyy/MM/dd") & "', '" & Format(MaxDt, "yyyy/MM/dd") & "', '" & SingleEmpCode & "'"
        Dim gDataSetEmpFill As New DataSet
        Call DataSet_Filling(gDataSetEmpFill, gsSql)
        For Each DtRw As DataRow In gDataSetEmpFill.Tables(0).Rows
            grdMon.CurrentRow.Cells("CmBal").Value = 0
            grdMon.CurrentRow.Cells("D01").Value = DtRw("C01")
            grdMon.CurrentRow.Cells("D02").Value = DtRw("C02")
            grdMon.CurrentRow.Cells("D03").Value = DtRw("C03")
            grdMon.CurrentRow.Cells("D04").Value = DtRw("C04")
            grdMon.CurrentRow.Cells("D05").Value = DtRw("C05")
            grdMon.CurrentRow.Cells("D06").Value = DtRw("C06")
            grdMon.CurrentRow.Cells("D07").Value = DtRw("C07")
            grdMon.CurrentRow.Cells("D08").Value = DtRw("C08")
            grdMon.CurrentRow.Cells("D09").Value = DtRw("C09")
            grdMon.CurrentRow.Cells("D10").Value = DtRw("C10")
            grdMon.CurrentRow.Cells("D11").Value = DtRw("C11")
            grdMon.CurrentRow.Cells("D12").Value = DtRw("C12")
            grdMon.CurrentRow.Cells("D13").Value = DtRw("C13")
            grdMon.CurrentRow.Cells("D14").Value = DtRw("C14")
            grdMon.CurrentRow.Cells("D15").Value = DtRw("C15")
            grdMon.CurrentRow.Cells("D16").Value = DtRw("C16")
            grdMon.CurrentRow.Cells("D17").Value = DtRw("C17")
            grdMon.CurrentRow.Cells("D18").Value = DtRw("C18")
            grdMon.CurrentRow.Cells("D19").Value = DtRw("C19")
            grdMon.CurrentRow.Cells("D20").Value = DtRw("C20")
            grdMon.CurrentRow.Cells("D21").Value = DtRw("C21")
            grdMon.CurrentRow.Cells("D22").Value = DtRw("C22")
            grdMon.CurrentRow.Cells("D23").Value = DtRw("C23")
            grdMon.CurrentRow.Cells("D24").Value = DtRw("C24")
            grdMon.CurrentRow.Cells("D25").Value = DtRw("C25")
            grdMon.CurrentRow.Cells("D26").Value = DtRw("C26")
            grdMon.CurrentRow.Cells("D27").Value = DtRw("C27")
            grdMon.CurrentRow.Cells("D28").Value = DtRw("C28")
            grdMon.CurrentRow.Cells("D29").Value = DtRw("C29")
            grdMon.CurrentRow.Cells("D30").Value = DtRw("C30")
            grdMon.CurrentRow.Cells("D31").Value = DtRw("C31")
            grdMon.CurrentRow.Cells("ActPre").Value = 0
            grdMon.CurrentRow.Cells("CWork").Value = 0
            grdMon.CurrentRow.Cells("CLeave").Value = 0
            grdMon.CurrentRow.Cells("HrAttn").Value = 0
            grdMon.CurrentRow.Cells("nLeave").Value = 0
            grdMon.CurrentRow.Cells("Absent").Value = 0
            grdMon.CurrentRow.Cells("WkOff").Value = DtRw("nWeekCalc")
            grdMon.CurrentRow.Cells("NFH").Value = DtRw("nNFhCalc")
            grdMon.CurrentRow.Cells("MOtHr").Value = DtRw("nOtMin")
            grdMon.CurrentRow.Cells("MShiftHr").Value = 0
            grdMon.CurrentRow.Cells("ShiftGroup").Value = DtRw("cGenCode")
            grdMon.CurrentRow.Cells("AttnFrom").Value = DtRw("cAttnFrom")
            'grdMon.CurrentRow.Cells("TotWorkDay").Value = 0
            grdMon.CurrentRow.Cells("SalLv").Value = DtRw("nSalLv")
            grdMon.CurrentRow.Cells("MBrkMin").Value = DtRw("nBrkTm")
            grdMon.CurrentRow.Cells("CatgWeek").Value = DtRw("cWeekElig")
            grdMon.CurrentRow.Cells("CatgNhf").Value = DtRw("cNfhElig")
            grdMon.CurrentRow.Cells("MLteIn").Value = DtRw("nLateIn")
            grdMon.CurrentRow.Cells("MEarOut").Value = DtRw("nEarlyOut")
            grdMon.CurrentRow.Cells("MisPun").Value = 0
        Next

    End Sub

    Public Sub pprFind()
        Call Frm_Clear(Me)
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, False, True, False, False, False, False, False)
        MDI.ToolStripLabel3.Text = "FIND"
        lbl01.ForeColor = Color.Maroon
        lbl02.ForeColor = Color.Maroon
        lbl03.ForeColor = Color.Maroon
        lbl04.ForeColor = Color.Maroon
        lbl07.ForeColor = Color.Maroon
        lbl08.ForeColor = Color.Maroon
        lbl09.ForeColor = Color.Maroon
        lbl10.ForeColor = Color.Maroon
        lbl11.ForeColor = Color.Maroon
        lbl14.ForeColor = Color.Maroon
        cmbMonth.Enabled = True
        cmbMonth.Focus()
        TbMon.Clear()
        grdMon.Refresh()
        PnlAdj.Visible = False
        txtBranch.Text = "ALL"
        txtDept.Text = "ALL"
        txtBranch.ReadOnly = True
        txtDept.ReadOnly = True
    End Sub

    Public Sub pprNavi(ByVal pos As String)
        ' not applicable
    End Sub

    Public Sub Retrieve_Detail(ByVal uCd As String)
        ' not applicable
    End Sub



    Private Sub Attn_Posting()
        If Mode = "ADD" Or Mode = "MOD" Then
            ActPer = 0
            CpWork = 0
            CpLeave = 0
            HrAtDay = 0
            nLvDay = 0
            WkOffDay = 0
            NfhDay = 0
            nAbsDay = 0
            TotWoDay = 0
            NfhWkOff = 0
            SplAttn = 0
            For Bb = 1 To MaxDt.Day
                ClClNmNm = "D" & Strings.Right(("0" & Bb), 2)
                MustMark = ""
                If grdMon.CurrentRow.Cells(ClClNmNm).Value Is Nothing Then grdMon.CurrentRow.Cells(ClClNmNm).Value = " "
                MustMark = grdMon.CurrentRow.Cells(ClClNmNm).Value.ToString.Trim
                If MustMark = "HW" Then
                    NfhWkOff += 1
                    WkOffDay += 1
                ElseIf MustMark = "-H" Or MustMark = "+H" Or MustMark = "H" Then
                    'AFDSADS
                ElseIf MustMark = "-W" Or MustMark = "+W" Or MustMark = "W" Then
                    WkOffDay += 1
                ElseIf MustMark = "PW" Then
                    CpWork += 1
                    SplAttn += 1
                    WkOffDay += 1
                ElseIf MustMark = "HP" Then
                    CpWork += 1
                    SplAttn += 1
                ElseIf MustMark = "PHW" Then
                    CpWork += 1
                    NfhWkOff += 1
                    SplAttn += 1
                    WkOffDay += 1
                ElseIf MustMark = "L" Then
                    nLvDay += 1
                ElseIf MustMark = "LX" Or MustMark = "XL" Then
                    nLvDay += 0.5
                    ActPer += 0.5
                ElseIf MustMark = "LH" Then
                    nLvDay += 1
                ElseIf MustMark = "X" Or MustMark = "OD" Or MustMark = "O" Then
                    ActPer += 1
                ElseIf MustMark = "" Or MustMark = "A" Then
                    nAbsDay += 1
                End If
            Next

            grdMon.CurrentRow.Cells("ActPre").Value = ActPer
            grdMon.CurrentRow.Cells("CWork").Value = CpWork
            grdMon.CurrentRow.Cells("HrAttn").Value = ActPer + Val(grdMon.CurrentRow.Cells("SalLv").Value)
            grdMon.CurrentRow.Cells("nLeave").Value = nLvDay
            grdMon.CurrentRow.Cells("Absent").Value = nAbsDay
            grdMon.CurrentRow.Cells("NfhWeekOff").Value = NfhWkOff

            If grdMon.CurrentRow.Cells("CatgWeek").Value.ToString.Trim = "Y" Then
                grdMon.CurrentRow.Cells("HrAttn").Value += grdMon.CurrentRow.Cells("WkOff").Value
            End If
            If grdMon.CurrentRow.Cells("CatgNhf").Value.ToString.Trim = "Y" Then
                grdMon.CurrentRow.Cells("HrAttn").Value += grdMon.CurrentRow.Cells("NFH").Value
            End If
            If Mode = "MOD" Then
                gsSql = "delete from BbPayroll..PrAttnHead where cEmpCode = '" & grdMon.CurrentRow.Cells("ECode").Value _
                        & "' and cYear = '" & CurYear & "' and cMonth = '" & CurMon & "' "
                LineDeleteAdapeter(gsSql)

                gsSql = "insert into BbPayroll..PrAttnHead(cdivcode, cYear, cMonth, cEmpCode, cCatg, nTotWork, " _
                        & "nWeekOff, nHolyDay, nWorkDay, nOtDay, nComDay, nComLeav, nTotLeave, nAttnDay, cPayGen, " _
                        & "nLvSalDay, nSalDay, nPfDay, nEsiDay, nBrkHr, cAttnFrom) values('" _
                        & DivCode & "','" & CurYear & "','" & CurMon & "','" & grdMon.CurrentRow.Cells("ECode").Value & "','" _
                        & grdMon.CurrentRow.Cells("CatgCd").Value & "'," & grdMon.CurrentRow.Cells("TotWorkDay").Value & "," _
                        & grdMon.CurrentRow.Cells("WkOff").Value & "," & grdMon.CurrentRow.Cells("NFH").Value & "," _
                        & grdMon.CurrentRow.Cells("HrAttn").Value & "," & grdMon.CurrentRow.Cells("MOtHr").Value & ", 0, 0, " _
                        & (grdMon.CurrentRow.Cells("nLeave").Value + grdMon.CurrentRow.Cells("Absent").Value) & "," _
                        & grdMon.CurrentRow.Cells("ActPre").Value & ", 'N', " & grdMon.CurrentRow.Cells("SalLv").Value & "," _
                        & grdMon.CurrentRow.Cells("HrAttn").Value & "," & grdMon.CurrentRow.Cells("HrAttn").Value & "," _
                        & grdMon.CurrentRow.Cells("HrAttn").Value & "," & grdMon.CurrentRow.Cells("MBrkMin").Value & ", 'M') "
                LineInsertAdapeter(gsSql)
            End If

        End If
    End Sub

    Private Sub grdMon_CellEnter(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles grdMon.CellEnter
        If Mode = "MOD" Then
            If grdMon.CurrentCell.ColumnIndex = 1 Then
                grdMon.ContextMenuStrip = ContextMenuStrip4
            End If
        End If
    End Sub

    Private Sub grdMon_CellLeave(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles grdMon.CellLeave
        grdMon.ContextMenuStrip = Nothing
    End Sub

    Private Sub AttnAllCalc()
        For Each drow As DataRow In TbMon.Rows
            ActPer = 0
            CpWork = 0
            CpLeave = 0
            HrAtDay = 0
            nLvDay = 0
            WkOffDay = 0
            NfhDay = 0
            nAbsDay = 0
            NfhWkOff = 0
            SplAttn = 0

            For Sb = 1 To MaxDt.Day
                MustMark = ""
                If Not IsDBNull(drow(("D" & Strings.Right("0" & Sb, 2)))) Then
                    MustMark = drow(("D" & Strings.Right("0" & Sb, 2)))
                End If
                If MustMark = "HW" Then
                    NfhWkOff += 1
                    WkOffDay += 1
                ElseIf MustMark = "-H" Or MustMark = "+H" Or MustMark = "H" Then
                    'AFDSADS
                ElseIf MustMark = "-W" Or MustMark = "+W" Or MustMark = "W" Then
                    WkOffDay += 1
                ElseIf MustMark = "PW" Then
                    CpWork += 1
                    SplAttn += 1
                    WkOffDay += 1
                ElseIf MustMark = "HP" Then
                    CpWork += 1
                    SplAttn += 1
                ElseIf MustMark = "PHW" Then
                    CpWork += 1
                    NfhWkOff += 1
                    SplAttn += 1
                    WkOffDay += 1
                ElseIf MustMark = "L" Then
                    nLvDay += 1
                ElseIf MustMark = "LX" Or MustMark = "XL" Then
                    nLvDay += 0.5
                    ActPer += 0.5
                ElseIf MustMark = "LH" Then
                    nLvDay += 1
                ElseIf MustMark = "X" Or MustMark = "OD" Or MustMark = "O" Then
                    ActPer += 1
                ElseIf MustMark = "" Or MustMark = "A" Then
                    nAbsDay += 1
                End If
            Next

            drow("ActPre") = ActPer
            drow("CWork") = CpWork
            drow("HrAttn") = ActPer + drow("SalLv")
            drow("nLeave") = nLvDay
            drow("Absent") = nAbsDay
            drow("NfhWeekOff") = NfhWkOff           'nfh and weekly off

            drow("TotWorkDay") = MaxDt.Day

            If drow("CatgWeek").ToString.ToUpper.Trim = "Y" Then    'WEEKLY OFF ELIGIGLE
                'drow("TotWorkDay") += drow("WkOff")
                drow("HrAttn") += drow("WkOff")
            Else
                drow("TotWorkDay") -= WkOffDay
            End If
            If drow("CatgNhf").ToString.ToUpper.Trim = "Y" Then     'NFH ELIGIBLE
                'drow("TotWorkDay") += drow("NFH")
                drow("HrAttn") += drow("NFH")
            End If

            If Mode = "MOD" Then
                'old record delete
                gsSql = "delete from BbPayroll..PrAttnHead where cEmpCode = '" & drow("ECode") _
                        & "' and cYear = '" & CurYear & "' and cMonth = '" & CurMon & "' "
                LineDeleteAdapeter(gsSql)
                'insert new record
                gsSql = "insert into BbPayroll..PrAttnHead(cdivcode, cYear, cMonth, cEmpCode, cCatg, nTotWork, nWeekOff, " _
                        & "nHolyDay, nWorkDay, nOtDay, nComDay, nComLeav, nTotLeave, nAttnDay, cPayGen, nLvSalDay, " _
                        & "nSalDay, nPfDay, nEsiDay, nBrkHr, cAttnFrom) values('" _
                        & DivCode & "','" & CurYear & "','" & CurMon & "','" & drow("ECode") & "','" _
                        & drow("CatgCd") & "'," & drow("TotWorkDay") & "," & drow("WkOff") & "," _
                        & drow("NFH") & "," & drow("HrAttn") & "," & drow("MOtHr") & ", 0, 0, " _
                        & (drow("nLeave") + drow("Absent")) & "," & drow("ActPre") & ", 'N', " _
                        & drow("SalLv") & "," & drow("HrAttn") & "," & drow("HrAttn") & "," _
                        & drow("HrAttn") & "," & drow("MBrkMin") & ", 'M') "
                LineInsertAdapeter(gsSql)
            End If
        Next
    End Sub

    Private Sub CancelToolStripMenuItem_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles CancelToolStripMenuItem.Click
        grdMon.ContextMenuStrip = Nothing
        PnlAdj.Visible = False
    End Sub

    Private Sub EditToolStripMenuItem_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles EditToolStripMenuItem.Click
        Panel7.Visible = True
        grdMon.ContextMenuStrip = Nothing
        If Mode = "MOD" Then
            Call ManualEditRefresh()
            cmdUpd.Enabled = True
            cmdClear.Enabled = True
            Panel7.Enabled = True
            txtShift.ReadOnly = True
            txtDuration.ReadOnly = True
            txtDAttandance.ReadOnly = True
            CurDay = "01"
            CurDay = Strings.Right("0" + (grdDaily.CurrentRow.Cells("DayNo").Value).ToString, 2)
            CurDate = CDate(CurYear & "/" & CurMon & "/" & CurDay)
            lblDate.Text = "Date: " & Format(CurDate, "dd.MM.yyyy")
            SelDate = CurDate
            If Not IsDBNull(grdDaily.CurrentRow.Cells("DayOtHrs").Value) Then
                txtDOtHours.Text = Format(grdDaily.CurrentRow.Cells("DayOtHrs").Value, "#0.00")
            Else
                txtDOtHours.Text = "0.00"
            End If
            If Not IsDBNull(grdDaily.CurrentRow.Cells("DayLateIn").Value) Then
                txtDLateIn.Text = Format(grdDaily.CurrentRow.Cells("DayLateIn").Value, "#0.00")
            Else
                txtDLateIn.Text = "0.00"
            End If
            If Not IsDBNull(grdDaily.CurrentRow.Cells("DayEarlyIn").Value) Then
                txtDEarlyIn.Text = Format(grdDaily.CurrentRow.Cells("DayEarlyIn").Value, "#0.00")
            Else
                txtDEarlyIn.Text = "0.00"
            End If
            If Not IsDBNull(grdDaily.CurrentRow.Cells("DayEarlyOut").Value) Then
                txtDEarlyOut.Text = Format(grdDaily.CurrentRow.Cells("DayEarlyOut").Value, "#0.00")
            Else
                txtDEarlyOut.Text = "0.00"
            End If
            If Not IsDBNull(grdDaily.CurrentRow.Cells("DayBrkHrs").Value) Then
                txtDBreakHours.Text = Format(grdDaily.CurrentRow.Cells("DayBrkHrs").Value, "#0.00")
            Else
                txtDBreakHours.Text = "0.00"
            End If

            'WEEK OFF FLAG SETTING
            If DatePart(DateInterval.Weekday, CurDate) = ManWeekOffDay Then
                ManWeekOffFlg = True
            Else
                ManWeekOffFlg = False
            End If
            'NFH FLAG SET
            ManHoliFlag = False
            gsSql = "select * from BbPAGen..PrHolyMas where cBranCode = '" & ManBranCode & "' and lHolyDate = '" & Format(CurDate, "yyyy/MM/dd") & "'"
            Dim gDsNfhFlg As New DataSet
            DataSet_Filling(gDsNfhFlg, gsSql)
            If gDsNfhFlg.Tables(0).Rows.Count > 0 Then
                ManHoliFlag = True
            End If
            txtDAttandance.Text = grdDaily.CurrentRow.Cells("DayActAttn").Value.ToString.Trim
            FindShiftRow = TbAttAbbr.Select("AtAttnAbbr = '" & txtDAttandance.Text & "' ", "AtAttnAbbr")
            If FindShiftRow.Length > 0 Then
                ManAttnCode = FindShiftRow(0).Item("AtAttnCode")
                ManAttnAbbr = FindShiftRow(0).Item("AtAttnAbbr")
                txtDAttandance.Text = FindShiftRow(0).Item("AtAttnAbbr").ToString.Trim & "  ~  " & FindShiftRow(0).Item("AtAttnName").ToString.Trim
            End If

            gsSql = "select * from BbAtten..PrPermOdDetl where cEmpCode = '" & EmpCd.Trim & "' and lAttDate = '" & Format(CurDate, "yyyy/MM/dd") & "' "
            Dim gDsPerm As New DataSet
            DataSet_Filling(gDsPerm, gsSql)
            For Each DtRw As DataRow In gDsPerm.Tables(0).Rows
                If DtRw("cPermOdFlg") = "P" Then
                    chkPermission.Checked = True
                    If DtRw("cCalcPlace").ToString.Trim = "S" Then
                        optPermStart.Checked = True
                    ElseIf DtRw("cCalcPlace").ToString.Trim = "M" Then
                        optPermMidle.Checked = True
                    Else
                        optPermEnd.Checked = True
                    End If
                    txtPermMinute.Text = DtRw("nPermOdMin")
                    dtpPermFrom = DtRw("lFromTime")
                    dtpPermTo = DtRw("lToTime")
                Else
                    chkOnDuty.Checked = True
                    If DtRw("cCalcPlace") = "S" Then
                        optOnDutyStart.Checked = True
                    ElseIf DtRw("cCalcPlace") = "S" Then
                        optOnDutyMidle.Checked = True
                    Else
                        optOnDutyEnd.Checked = True
                    End If
                    txtOndutyMinute.Text = DtRw("nPermOdMin")
                    dtpOnDutyFrom = DtRw("lFromTime")
                    dtpOnDutyTo = DtRw("lToTime")
                End If
            Next

            Call LeaveSumFill()
            LeaveEditFlg = True
            LeaveTot = 0
            gsSql = "select a.*, b.lFrDate, b.lToDate, b.cReason from BbAtten..PrLeavTrnLn a, BbAtten..PrLeavTrnHd b " _
                    & "where a.cEmpCode = '" & EmpCd & "' and a.lLeavDate = '" & Format(CurDate, "yyyy/MM/dd") _
                    & "' and b.cLvYear = a.cLvYear and b.nLvNo = a.nLvNo "
            Dim gDataSetLvDetl As New DataSet
            Call DataSet_Filling(gDataSetLvDetl, gsSql)
            If gDataSetLvDetl.Tables(0).Rows.Count > 0 Then
                chkLeave.Checked = True
                txtLvReason.Text = gDataSetLvDetl.Tables(0).Rows(0).Item("cReason").ToString.Trim
                'MUTIFILE DATE LEAVE RECORD NOT ALLOWED DELETE
                If gDataSetLvDetl.Tables(0).Rows(0).Item("lFrDate") <> gDataSetLvDetl.Tables(0).Rows(0).Item("lToDate") Then
                    LeaveEditFlg = False
                End If
                For Each DtRw As DataRow In gDataSetLvDetl.Tables(0).Rows
                    FindLeaveRow = TbLeave.Select("LvCode = '" & DtRw("cLeaveNo").ToString.Trim & "' ", "LvCode")
                    If FindLeaveRow.Length > 0 Then
                        If DtRw("cLeavDay").ToString.Trim = "T" Then
                            FindLeaveRow(0).Item("LvTake") -= 1
                            FindLeaveRow(0).Item("LvAdj") = 1
                            FindLeaveRow(0).Item("LvCls") += 1
                            LeaveTot += 1
                        Else
                            FindLeaveRow(0).Item("LvTake") -= 0.5
                            FindLeaveRow(0).Item("LvAdj") = 0.5
                            FindLeaveRow(0).Item("LvCls") += 0.5
                            LeaveTot += 0.5
                        End If
                    End If
                Next
                If LeaveTot = 1 Then
                    optLeaveFull.Checked = True
                Else
                    If gDataSetLvDetl.Tables(0).Rows(0).Item("cLeavDay").ToString.Trim = "T" Then
                        optLeaveFirst.Checked = True
                    Else
                        optLeaveSecond.Checked = True
                    End If
                End If

            End If
        End If
    End Sub

    Private Sub LeaveSumFill()
        For Each drow As DataRow In TbLeave.Rows
            drow("LvOpg") = 0
            drow("LvCls") = 0
            drow("LvTake") = 0
            drow("LvAdj") = 0
        Next
        'CURRENT STATUS
        gsSql = "select a.* from BbPAGen..PrLeavAlw a where a.cEmpCode = '" & EmpCd & "' and a.cPrYear = '" & CurDate.Year & "' "
        Dim gDataSetSum As New DataSet
        Call DataSet_Filling(gDataSetSum, gsSql)
        For Each DtRw As DataRow In gDataSetSum.Tables(0).Rows
            FindLeaveRow = TbLeave.Select("LvCode = '" & DtRw("cLeaveNo").ToString.Trim & "' ", "LvCode")
            If FindLeaveRow.Length > 0 Then
                FindLeaveRow(0).Item("LvOpg") = DtRw("nAlwDay")
                FindLeaveRow(0).Item("LvCls") = DtRw("nAlwDay") - DtRw("nTakeDay")
                FindLeaveRow(0).Item("LvTake") = DtRw("nTakeDay")
                FindLeaveRow(0).Item("LvAdj") = 0
            End If
        Next
        'COMPANSATE LEAVE ALLOWED
        gsSql = "select isnull(sum(case when cWork = 'X' then 1 else 0.5 end),0) as nAlwDay, " _
                    & "isnull(sum(case when year(lLeaveDate) > 2005 then (case when cWork = 'X' " _
                    & "then 1 else 0.5 end) else 0 end),0) as nTakeDay from BbAtten..PrCompWork " _
                    & "where cEmpCode = '" & EmpCd & "'"
        Dim gDataSetComp As New DataSet
        Call DataSet_Filling(gDataSetComp, gsSql)
        If gDataSetComp.Tables(0).Rows.Count > 0 Then
            'CompWork = Val(gDataSetComp.Tables(0).Rows(0).Item("nAlwDay"))
            'CompTake = Val(gDataSetComp.Tables(0).Rows(0).Item("nTakeDay"))
            FindLeaveRow = TbLeave.Select("LvCode = 'A1' ", "LvCode")
            If FindLeaveRow.Length > 0 Then
                FindLeaveRow(0).Item("LvOpg") = gDataSetComp.Tables(0).Rows(0).Item("nAlwDay")
                FindLeaveRow(0).Item("LvCls") = gDataSetComp.Tables(0).Rows(0).Item("nAlwDay") - gDataSetComp.Tables(0).Rows(0).Item("nTakeDay")
                FindLeaveRow(0).Item("LvTake") = gDataSetComp.Tables(0).Rows(0).Item("nTakeDay")
                FindLeaveRow(0).Item("LvAdj") = 0
            End If
        End If
    End Sub


    Private Sub cmbMonth_KeyDown1(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles cmbMonth.KeyDown
        If e.KeyCode = Keys.Enter Then
            If cmbMonth.Text <> "" And cmbMonth.SelectedIndex > -1 Then
                Call EmpFill()
                txtEmpl.ReadOnly = False
            End If
        End If
    End Sub

    Private Sub cmdCan_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdCan.Click
        PnlAdj.Visible = False
        grdMon.Enabled = True
    End Sub

    Private Sub ActualTimeWorked()
        'txtActWork.Text = "0"
        'txtOTCalc.Text = "0"
        'ActStTm = MaxDt.AddDays(30)
        'ActEdTm = CDate("2000/01/01")
        'For Each drow As DataRow In TbPun.Rows
        '    If drow("PunTimeYrMn") < ActStTm Then
        '        ActStTm = drow("PunTimeYrMn")
        '    End If
        '    If drow("PunTimeYrMn") > ActEdTm Then
        '        ActEdTm = drow("PunTimeYrMn")
        '    End If
        'Next

        ''ACTUAL WORK AND OT CALCULATE
        'If grdPun.Rows.Count > 1 Then
        '    txtActWork.Text = DateDiff(DateInterval.Minute, ActStTm, ActEdTm)
        '    If OtMinTm > 0 Then
        '        If Val(txtDuration.Text) < Val(txtActWork.Text) Then
        '            LateOut_OTMin = Val(txtActWork.Text) - Val(txtDuration.Text)
        '            If OtAllowedFlag = True Then
        '                If LateOut_OTMin >= OtMinTm Then
        '                    ActOtHr = Int(LateOut_OTMin / OtMinTm)
        '                    ActOtHr = OtMinTm * ActOtHr
        '                    If (LateOut_OTMin - ActOtHr) >= (OtMinTm / 2) Then
        '                        ActOtHr += OtMinTm
        '                    End If
        '                    LateOut_OTMin = ActOtHr
        '                Else
        '                    LateOut_OTMin = 0
        '                End If
        '            Else
        '                LateOut_OTMin = 0
        '            End If
        '            txtOTCalc.Text = LateOut_OTMin
        '        End If
        '    End If
        'Else
        '    txtActWork.Text = 0
        '    txtOTCalc.Text = 0
        'End If
    End Sub

    Protected Overrides Sub Finalize()
        MyBase.Finalize()
    End Sub

    Private Sub cmdUpd_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmdUpd.Click
        Panel7.Visible = False
        If chkPermission.Checked Then
            If Val(txtPermMinute.Text) < 10 Then MessageBox.Show("Should be Enter Permission Minimum 10 Minutes ...") : Exit Sub
            If optPermStart.Checked = False And optPermMidle.Checked = False And optPermEnd.Checked = False Then MessageBox.Show("Should be select Permission Start/Midile/End ...") : Exit Sub
        End If
        If chkOnDuty.Checked Then
            If Val(txtOndutyMinute.Text) < 10 Then MessageBox.Show("Should be Enter On Duty Minimum 10 Minutes ...") : Exit Sub
            If optOnDutyStart.Checked = False And optOnDutyMidle.Checked = False And optOnDutyEnd.Checked = False Then MessageBox.Show("Should be select On Duty Start/Midile/End ...") : Exit Sub
        End If
        If chkLeave.Checked Then
            If LeaveEditFlg Then
                If optLeaveFirst.Checked = False And optLeaveFull.Checked = False And optLeaveSecond.Checked = False Then MessageBox.Show("Should be select On Duty Full Day/First Half/Second Half ...") : Exit Sub
                LeaveTot = 0
                FindLeaveRow = TbLeave.Select("LvCode <> '' ", "LvCode")
                For BbNo As Integer = 0 To FindLeaveRow.Length - 1
                    LeaveTot += FindLeaveRow(BbNo).Item("LvAdj")
                Next
                If LeaveTot > 1 Or LeaveTot = 0 Then
                    MessageBox.Show("Check Leave Adjusment ...")
                    Exit Sub
                ElseIf (LeaveTot = 1 And optLeaveFull.Checked = False) Or (LeaveTot < 1 And optLeaveFull.Checked = True) Then
                    MessageBox.Show("Check Leave Adjusment ...")
                    Exit Sub
                ElseIf LeaveTot = 1 And (optLeaveFirst.Checked Or optLeaveSecond.Checked) Then
                    MessageBox.Show("Check Leave Adjusment ...")
                    Exit Sub
                End If
            Else
                MessageBox.Show("This Day's Leave Adjustment was besed on Leave form Entry...")
            End If
        End If
        'PERMISSION AND ON DUTY ENTRY DELETED
        gsSql = "Delete from BbAtten..PrPermOdDetl where cEmpCode = '" & EmpCd & "' and lAttDate = '" & Format(SelDate, "yyyy/MM/dd") & "'"
        'PERMISSION ENTRY 
        LineDeleteAdapeter(gsSql)
        If chkPermission.Checked Then
            If optPermStart.Checked Then
                CalcPlace = "S"
            ElseIf optPermMidle.Checked Then
                CalcPlace = "M"
            Else
                CalcPlace = "E"
            End If
            gsSql = "Insert into BbAtten..PrPermOdDetl(cEmpCode, lAttDAte, cPermOdFlg, lFromTime, lToTime, cCalcPlace, nPermOdMin) values('" _
                    & EmpCd & "','" & Format(SelDate, "yyyy/MM/dd") & "','P','" & Format(dtpPermFrom.Value, "yyyy/MM/dd HH:mm:ss") & "','" _
                    & Format(dtpPermTo.Value, "yyyy/MM/dd HH:mm:ss") & "','" & CalcPlace & "'," & Val(txtPermMinute.Text) & ")"
            LineInsertAdapeter(gsSql)
        End If
        'ON DUTY ENTRY 
        If chkOnDuty.Checked Then
            If optOnDutyStart.Checked Then
                CalcPlace = "S"
            ElseIf optOnDutyMidle.Checked Then
                CalcPlace = "M"
            Else
                CalcPlace = "E"
            End If
            gsSql = "Insert into BbAtten..PrPermOdDetl(cEmpCode, lAttDAte, cPermOdFlg, lFromTime, lToTime, cCalcPlace, nPermOdMin) values('" _
                    & EmpCd & "','" & Format(SelDate, "yyyy/MM/dd") & "','O','" & Format(dtpOnDutyFrom.Value, "yyyy/MM/dd HH:mm:ss") & "','" _
                    & Format(dtpOnDutyTo.Value, "yyyy/MM/dd HH:mm:ss") & "','" & CalcPlace & "'," & Val(txtOndutyMinute.Text) & ")"
            LineInsertAdapeter(gsSql)
        End If

        If LeaveEditFlg Then
            Call LeavePosting_Insert()
        End If

        'CURRENT MANURAL ATTENDANCE READ
        gsSql = "select * from BbAtten..PrManualAttn where cYear = '" & CurYear & "' and cMonth = '" & CurMon & "' and cEmpCode = '" & EmpCd & "'"
        Dim gDsManAtt As New DataSet
        DataSet_Filling(gDsManAtt, gsSql)
        For Each DtRw As DataRow In gDsManAtt.Tables(0).Rows
            ManOtMinute = HourConvertMinute(DtRw("nOtHour"))
            ManLateinMinute = HourConvertMinute(DtRw("nLateInHour"))
            ManEarlyInMinute = HourConvertMinute(DtRw("nEarlyInHour"))
            ManEarlyOutMinute = HourConvertMinute(DtRw("nEarlyOutHour"))
            ManBreakinMinute = HourConvertMinute(DtRw("nBrkHour"))
        Next
        'CURRENT MANUAL OT AND OTHER DETAIL READ
        gsSql = "select * from BbAtten..PrManualDetl where cEmpCode = '" & EmpCd & "' and lAttDate = '" & Format(SelDate, "yyyy/MM/dd") & "'"
        Dim gDsManOtr As New DataSet
        DataSet_Filling(gDsManOtr, gsSql)
        For Each DtRw As DataRow In gDsManOtr.Tables(0).Rows
            ManOtMinute -= DtRw("nOtMinute")
            ManLateinMinute -= DtRw("nLtInMinute")
            ManEarlyInMinute -= DtRw("nEarlyInMinute")
            ManEarlyOutMinute -= DtRw("nEarlyOutMinute")
            ManBreakinMinute -= DtRw("nBreakMinute")
            gsSql = "Delete from BbAtten..PrManualDetl where cEmpCode = '" & EmpCd & "' and lAttDate = '" & Format(SelDate, "yyyy/MM/dd") & "'"
            LineDeleteAdapeter(gsSql)
        Next
        If Val(txtDOtHours.Text) > 0 Or Val(txtDLateIn.Text) > 0 Or Val(txtDEarlyIn.Text) > 0 Or Val(txtDEarlyOut.Text) > 0 Or Val(txtDBreakHours.Text) > 0 Then
            gsSql = "insert into BbAtten..PrManualDetl(cEmpCode, lAttDate, nOtMinute, nLtInMinute, nEarlyInMinute, nEarlyOutMinute, " _
                    & "nBreakMinute) values('" & EmpCd & "','" & Format(SelDate, "yyyy/MM/dd") & "'," _
                    & HourConvertMinute(Val(txtDOtHours.Text)) & "," & HourConvertMinute(Val(txtDLateIn.Text)) & "," _
                    & HourConvertMinute(Val(txtDEarlyIn.Text)) & "," & HourConvertMinute(Val(txtDEarlyOut.Text)) & "," _
                    & HourConvertMinute(Val(txtDBreakHours.Text)) & ")"
            LineInsertAdapeter(gsSql)
            'add in monthly posting
            ManOtMinute += HourConvertMinute(Val(txtDOtHours.Text))
            ManLateinMinute += HourConvertMinute(Val(txtDLateIn.Text))
            ManEarlyInMinute += HourConvertMinute(Val(txtDEarlyIn.Text))
            ManEarlyOutMinute += HourConvertMinute(Val(txtDEarlyOut.Text))
            ManBreakinMinute += HourConvertMinute(Val(txtDBreakHours.Text))
        End If
        'minute conver to hour
        ManOtMinute = MinuteConvertHour(ManOtMinute)
        ManLateinMinute = MinuteConvertHour(ManLateinMinute)
        ManEarlyInMinute = MinuteConvertHour(ManEarlyInMinute)
        ManEarlyOutMinute = MinuteConvertHour(ManEarlyOutMinute)
        ManBreakinMinute = MinuteConvertHour(ManBreakinMinute)

        gsSql = "update BbAtten..PrManualAttn set nP" & Format(SelDate, "dd") & " = " & ManAttnCode _
                & ", nOtHour = " & ManOtMinute & ", nLateInHour = " & ManLateinMinute _
                & ", nEarlyInHour = " & ManEarlyInMinute & ", nEarlyOutHour = " & ManEarlyOutMinute _
                & ", nBrkHour = " & ManBreakinMinute & " where cYear = '" & CurYear & "' and cMonth = '" _
                & CurMon & "' and cEmpCode = '" & EmpCd & "'"
        LineUpdateAdapeter(gsSql)
        Call EmpSinglFill(EmpCd.Trim)

        Call Attn_Posting()
        Call DailyDataFill()
        Call ManualEditRefresh()
        Call LeaveSumFill()
        cmdUpd.Enabled = False
        cmdClear.Enabled = False
        MessageBox.Show("Reocrd Successfuly Updated...", "Fine Tune")
    End Sub


    Private Sub ContextMenuStrip5_ItemClicked(ByVal sender As Object, ByVal e As System.Windows.Forms.ToolStripItemClickedEventArgs) Handles ContAbbr.ItemClicked
        If ManWeekOffFlg And ManHoliFlag Then
            If e.ClickedItem.Name = 15 Or e.ClickedItem.Name = 21 Then
                ManAttnCode = e.ClickedItem.Name
                txtDAttandance.Text = e.ClickedItem.Text
            Else
                ContAbbr.Visible = False
                MessageBox.Show("Shoud be select HW (Holiday & Weekly Off) or PHW (Present On Holiday & WeekOff Day)...", "ATTENDANCE", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Exit Sub
            End If
        ElseIf ManWeekOffFlg Then
            If e.ClickedItem.Name = 8 Or e.ClickedItem.Name = 13 Then
                ManAttnCode = e.ClickedItem.Name
                txtDAttandance.Text = e.ClickedItem.Text
            Else
                ContAbbr.Visible = False
                MessageBox.Show("Shoud be select W (Weekly Off) or PW (Present On WeekOff Day)...", "ATTENDANCE", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Exit Sub
            End If
        ElseIf ManHoliFlag Then
            If e.ClickedItem.Name = 9 Or e.ClickedItem.Name = 14 Then
                ManAttnCode = e.ClickedItem.Name
                txtDAttandance.Text = e.ClickedItem.Text
            Else
                ContAbbr.Visible = False
                MessageBox.Show("Shoud be select H (Holiday) or HP (Present On Holiday)...", "ATTENDANCE", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Exit Sub
            End If
        Else
            If e.ClickedItem.Name = 1 Or e.ClickedItem.Name = 2 Or e.ClickedItem.Name = 3 Or e.ClickedItem.Name = 4 Or e.ClickedItem.Name = 10 Or e.ClickedItem.Name = 11 Then
                ManAttnCode = e.ClickedItem.Name
                txtDAttandance.Text = e.ClickedItem.Text
            Else
                ContAbbr.Visible = False
                MessageBox.Show("Shoud be select Preset or Absent Or leave...", "ATTENDANCE", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Exit Sub
            End If
        End If
    End Sub

    Private Sub ADJUSTMONTHLYATTENDANCEToolStripMenuItem_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles ADJUSTMONTHLYATTENDANCEToolStripMenuItem.Click
        PnlAdj.Visible = True
        Panel7.Visible = False
        cmdUpd.Enabled = False
        cmdClear.Enabled = False
        Panel7.Enabled = False
        Call ManualEditRefresh()
        Panel5.BackColor = Color.White
        lblDate.ForeColor = Color.Coral
        lblStart.ForeColor = Color.Coral
        lblEnd.ForeColor = Color.Coral
        lblEnroll.ForeColor = Color.Coral
        lblEmpName.ForeColor = Color.Coral
        lblDeptName.ForeColor = Color.Coral
        EmpCd = grdMon.CurrentRow.Cells("ECode").Value.ToString.Trim
        lblEmpName.Text = grdMon.CurrentRow.Cells("EName").Value    '"Employee : " & 
        lblEnroll.Text = "Enroll No. : " & grdMon.CurrentRow.Cells("Enroll").Value
        lblDeptName.Text = grdMon.CurrentRow.Cells("Dept").Value    '"Department : " & 
        gsSql = "select * from BbPAGen..PrEmpMas where cEmpCode = '" & EmpCd & "' "
        Dim gDsEmpMs As New DataSet
        DataSet_Filling(gDsEmpMs, gsSql)
        For Each DtRw As DataRow In gDsEmpMs.Tables(0).Rows
            OtMinTm = DtRw("nOtMin")
            OtAllowedFlag = DtRw("bOtSalCalc")
            LunchDeduFlag = DtRw("bLunchDedu")
            LunchMinTm = DtRw("nLunchBrk")
        Next
        Call DailyDataFill()
        Call LeaveSumFill()
    End Sub

    Private Sub ManualEditRefresh()
        chkPermission.Checked = False
        GroupPermission.Enabled = False
        chkOnDuty.Checked = False
        GroupOnduty.Enabled = False
        chkLeave.Checked = False
        GroupLeave.Enabled = False
        txtPermMinute.Text = ""
        optPermStart.Checked = False
        optPermMidle.Checked = False
        optPermEnd.Checked = False
        txtOndutyMinute.Text = ""
        optOnDutyStart.Checked = False
        optOnDutyMidle.Checked = False
        optOnDutyEnd.Checked = False
        optLeaveFull.Checked = False
        optLeaveFirst.Checked = False
        optLeaveSecond.Checked = False
        txtLvReason.Text = ""
        lblDate.Text = "Date:"
        'lblStart.Text = "Start :"
        'lblEnd.Text = "End :"
        txtDAttandance.Text = ""
        txtDOtHours.Text = ""
        txtDLateIn.Text = ""
        txtDEarlyIn.Text = ""
        txtDEarlyOut.Text = ""
        txtDBreakHours.Text = ""
        grdLeave.Columns("LvAdj").ReadOnly = True
    End Sub


    Private Sub DailyDataFill()
        grdMon.ContextMenuStrip = Nothing
        txtMTotHours.Text = 0
        txtMOtHours.Text = 0
        txtMPermission.Text = 0
        txtMLateIn.Text = 0
        txtMEarlyIn.Text = 0
        txtMEarlyOut.Text = 0
        txtMBrkHours.Text = 0
        txtMPresnet.Text = 0
        txtMAbsent.Text = 0
        txtMLeave.Text = 0
        txtMSalaryLeave.Text = 0
        txtMSalaryDays.Text = 0
        txtMWeek.Text = 0
        txtMHoliday.Text = 0
        'shift detail capture
        ShiftCd = ""
        gsSql = "select b.*, a.nWeekOff, a.cBranCode from BbPAGen..PrEmpMas a, BbAtten..PrShiftMas  b where a.cEmpCode = '" & EmpCd & "' and b.cShift = a.cGenCode "
        Dim gDsEmpDtl As New DataSet
        DataSet_Filling(gDsEmpDtl, gsSql)
        For Each DtRw As DataRow In gDsEmpDtl.Tables(0).Rows
            ShiftCd = DtRw("cShift").ToString.Trim
            lblStart.Text = "Start :" & Strings.Left(DtRw("cStTime").ToString.Trim, 5)
            lblEnd.Text = "End :" & Strings.Left(DtRw("cEdTime").ToString.Trim, 5)
            txtShift.Text = DtRw("cAlice") & "  [" & DtRw("cShiftName") & " {" & Strings.Left(DtRw("cStTime"), 5) & " To " & Strings.Left(DtRw("cEdTime"), 5) & "}]"
            Math.DivRem(DtRw("nDurTime"), 60, ReminderMinute)
            MinCalc = Int(DtRw("nDurTime") / 60) + (ReminderMinute / 100)
            txtDuration.Text = Format(MinCalc, "#.00")
            ShiftDetl = Strings.Left(DtRw("cStTime"), 5) & " To " & Strings.Left(DtRw("cEdTime"), 5)
            ManWeekOffDay = DtRw("nWeekOff")
            ManBranCode = DtRw("cBranCode")
        Next
        'REAL PUNCH
        gsSql = "select lPunch as RealPunch, '' as lAttDate, cStatus  from BbAtten..PrGenPunch a where Year(a.lPunch) = " & CurYear _
                & " and month(a.lPunch) = " & CurMon & " and a.cEmpCode = '" & EmpCd & "' and cStatus = 'D' order by RealPunch "
        Dim gDSMisPun As New DataSet
        DataSet_Filling(gDSMisPun, gsSql)

        'MANUAL MONTH ATTENDANCE READ
        gsSql = "select * from BbAtten..PrManualAttn where cYear = '" & CurYear & "' and cMonth = '" & CurMon & "' and cEmpCode = '" & EmpCd & "'"
        Dim gDsManPun As New DataSet
        DataSet_Filling(gDsManPun, gsSql)

        'DAILY ATTENDANCE TABILE 
        LastDAyNo = 1
        TbDaily.Clear()
        gsSql = "select d.* from BbAtten..PrInOutPun d where Year(d.lAttDate) = " & CurYear & " and month(d.lAttDate) = " & CurMon _
                & " and d.cEmpCode = '" & grdMon.CurrentRow.Cells("ECode").ToString.Trim & "' Order by d.lAttDate, d.nDayPun "
        Dim gDsInOutPun As New DataSet
        DataSet_Filling(gDsInOutPun, gsSql)

        gsSql = "select a.*, b.cAttAbbr from BbAtten..PrDlyAttn a, BbAtten..PrAttAbbr b " _
                & "where Year(a.lAttDate) = " & CurYear & " and month(a.lAttDate) = " & CurMon _
                & " and a.cEmpCode = '" & grdMon.CurrentRow.Cells("ECode").ToString.Trim & "' and b.nAttCode = a.nAttType " _
                & "Order by a.lAttDate "
        Dim gDsDlyAt As New DataSet
        DataSet_Filling(gDsDlyAt, gsSql)

        FindViewResult = TbMon.Select("ECode = '" & EmpCd & "' ", "ECode")
        If FindViewResult.Length > 0 Then
            txtMPresnet.Text = Format(FindViewResult(0).Item("ActPre"), "#0.0")
            txtMAbsent.Text = Format(FindViewResult(0).Item("Absent"), "#0.0")
            txtMLeave.Text = Format(FindViewResult(0).Item("nLeave"), "#0.0")
            txtMSalaryLeave.Text = Format(FindViewResult(0).Item("SalLv"), "#0.0")
            txtMSalaryDays.Text = Format(FindViewResult(0).Item("HrAttn"), "#0.0")
            txtMWeek.Text = Format(FindViewResult(0).Item("WkOff"), "#0.0")
            txtMHoliday.Text = Format(FindViewResult(0).Item("NFH"), "#0.0")
        End If

        For Sb = 1 To MaxDt.Day
            Rws = TbDaily.NewRow()
            Rws.Item("DayNo") = Sb
            Rws.Item("DayShiftTime") = ShiftDetl
            'DAILY ATTENDANCE MARKING FROM MONTHLY GRID
            If FindViewResult.Length > 0 Then
                Rws.Item("DayAttn") = FindViewResult(0).Item("D" & Strings.Right("0" & Sb, 2))
            End If

            'ACTUAL ATTENDANCE MARKING
            If gDsManPun.Tables(0).Rows.Count > 0 Then
                ManAttnCode = gDsManPun.Tables(0).Rows(0).Item("nP" & Strings.Right("0" & Sb, 2))
                FindShiftRow = TbAttAbbr.Select("AtAttnCode = '" & ManAttnCode & "' ", "AtAttnCode")
                If FindShiftRow.Length > 0 Then
                    Rws.Item("DayActAttn") = FindShiftRow(0).Item("AtAttnAbbr")
                End If
            End If

            For Each DlyRw As DataRow In gDsDlyAt.Tables(0).Rows
                LoopDate = DlyRw("lAttDate")
                If LoopDate.Day = Sb Then
                    'TOTAL HOURS
                    If DlyRw("nTotMin") > 0 Then
                        txtMTotHours.Text = Val(txtMTotHours.Text) + DlyRw("nTotMin")
                        Math.DivRem(DlyRw("nTotMin"), 60, ReminderMinute)
                        MinCalc = Int(DlyRw("nTotMin") / 60) + (ReminderMinute / 100)
                        Rws.Item("DayTotHrs") = MinCalc
                    End If
                    GridColNo = 0

                    'IN OUT PUNCH
                    For Each InOut As DataRow In gDsInOutPun.Tables(0).Rows
                        If DlyRw("lAttDate") = InOut("lAttDate") Then
                            GridColNo += 1
                            Rws.Item(("DayPun" & Strings.Right("0" & GridColNo, 2))) = Format(InOut("cInTime"), "HH:mm")
                            GridColNo += 1
                            Rws.Item(("DayPun" & Strings.Right("0" & GridColNo, 2))) = Format(InOut("cOutTime"), "HH:mm")
                        ElseIf InOut("lAttDate") > DlyRw("lAttDate") Then
                            Exit For
                        End If
                    Next
                    'Missed punch
                    For Each MsPn As DataRow In gDSMisPun.Tables(0).Rows
                        If Format(DlyRw("lAttDate"), "yyyy/MM/dd") = Format(MsPn("RealPunch"), "yyyy/MM/dd") Then
                            GridColNo += 1
                            Rws.Item(("DayPun" & Strings.Right("0" & GridColNo, 2))) = Format(MsPn("RealPunch"), "HH:mm")
                        End If
                    Next
                    Exit For
                ElseIf LoopDate.Day > Sb Then
                    Exit For
                End If
            Next
            TbDaily.Rows.Add(Rws)
        Next

        'MANUAL MONTH OT AND EXTRA READ
        gsSql = "select * from BbAtten..PrManualDetl where cEmpCode = '" & EmpCd & "' and lAttDate between '" & Format(MinDt, "yyyy/MM/dd") _
                & "' and '" & Format(MaxDt, "yyyy/MM/dd") & "' "
        Dim gDsExtr As New DataSet
        DataSet_Filling(gDsExtr, gsSql)
        For Each ExRw As DataRow In gDsExtr.Tables(0).Rows
            FindViewResult = TbDaily.Select("DayNo = " & Format(ExRw("lAttDate"), "dd") & " ", "DayNo")
            If FindViewResult.Length > 0 Then
                '  FindViewResult(0).Item("DayAttn") = FindViewResult(0).Item("D" & Strings.Right("0" & TmpDayNo, 2))
                'LATE IN
                If ExRw("nLtInMinute") > 0 Then
                    txtMLateIn.Text = Val(txtMLateIn.Text) + ExRw("nLtInMinute")
                    Math.DivRem(ExRw("nLtInMinute"), 60, ReminderMinute)
                    MinCalc = Int(ExRw("nLtInMinute") / 60) + (ReminderMinute / 100)
                    FindViewResult(0).Item("DayLateIn") = MinCalc
                End If

                'EARLY In
                If ExRw("nEarlyInMinute") > 0 Then
                    txtMEarlyIn.Text = Val(txtMEarlyIn.Text) + ExRw("nEarlyInMinute")
                    Math.DivRem(ExRw("nEarlyInMinute"), 60, ReminderMinute)
                    MinCalc = Int(ExRw("nEarlyInMinute") / 60) + (ReminderMinute / 100)
                    FindViewResult(0).Item("DayEarlyIn") = MinCalc
                End If

                'EARLY OUT
                If ExRw("nEarlyOutMinute") > 0 Then
                    txtMEarlyOut.Text = Val(txtMEarlyOut.Text) + ExRw("nEarlyOutMinute")
                    Math.DivRem(ExRw("nEarlyOutMinute"), 60, ReminderMinute)
                    MinCalc = Int(ExRw("nEarlyOutMinute") / 60) + (ReminderMinute / 100)
                    FindViewResult(0).Item("DayEarlyOut") = MinCalc
                End If

                'OT Hours
                If ExRw("nOtMinute") > 0 Then
                    txtMOtHours.Text = Val(txtMOtHours.Text) + ExRw("nOtMinute")
                    Math.DivRem(ExRw("nOtMinute"), 60, ReminderMinute)
                    MinCalc = Int(ExRw("nOtMinute") / 60) + (ReminderMinute / 100)
                    FindViewResult(0).Item("DayOtHrs") = MinCalc
                End If

                'BREAK TIME
                If ExRw("nBreakMinute") > 0 Then
                    txtMBrkHours.Text = Val(txtMBrkHours.Text) + ExRw("nBreakMinute")
                    Math.DivRem(ExRw("nBreakMinute"), 60, ReminderMinute)
                    MinCalc = Int(ExRw("nBreakMinute") / 60) + (ReminderMinute / 100)
                    FindViewResult(0).Item("DayBrkHrs") = MinCalc
                End If
            End If
        Next
       
        '(cEmpCode, lAttDAte, cPermOdFlg, lFromTime, lToTime, cCalcPlace, )
        gsSql = "select * from BbAtten..PrPermOdDetl where cEmpCode = '" & EmpCd & "' and lAttDate between '" & Format(MinDt, "yyyy/MM/dd") _
                & "' and '" & Format(MaxDt, "yyyy/MM/dd") & "' "
        Dim gDsOdDl As New DataSet
        DataSet_Filling(gDsOdDl, gsSql)
        For Each OdRw As DataRow In gDsOdDl.Tables(0).Rows
            FindViewResult = TbDaily.Select("DayNo = " & Format(OdRw("lAttDate"), "dd") & " ", "DayNo")
            If FindViewResult.Length > 0 Then
                If OdRw("cPermOdFlg") <> "P" Then
                    'O.D. Hours
                    If OdRw("nPermOdMin") > 0 Then
                        Math.DivRem(OdRw("nPermOdMin"), 60, ReminderMinute)
                        MinCalc = Int(OdRw("nPermOdMin") / 60) + (ReminderMinute / 100)
                        FindViewResult(0).Item("DayOnDuty") = MinCalc
                    End If
                Else
                    'Permission
                    If OdRw("nPermOdMin") > 0 Then
                        txtMPermission.Text = Val(txtMPermission.Text) + OdRw("nPermOdMin")
                        Math.DivRem(OdRw("nPermOdMin"), 60, ReminderMinute)
                        MinCalc = Int(OdRw("nPermOdMin") / 60) + (ReminderMinute / 100)
                        FindViewResult(0).Item("DayPerm") = MinCalc
                    End If
                End If
            End If
        Next

        txtMTotHours.Text = Format(MinuteConvertHour(Val(txtMTotHours.Text)), "#0.00")
        txtMOtHours.Text = Format(MinuteConvertHour(Val(txtMOtHours.Text)), "#0.00")
        txtMPermission.Text = Format(MinuteConvertHour(Val(txtMPermission.Text)), "#0.00")
        txtMLateIn.Text = Format(MinuteConvertHour(Val(txtMLateIn.Text)), "#0.00")
        txtMEarlyIn.Text = Format(MinuteConvertHour(Val(txtMEarlyIn.Text)), "#0.00")
        txtMEarlyOut.Text = Format(MinuteConvertHour(Val(txtMEarlyOut.Text)), "#0.00")
        txtMBrkHours.Text = Format(MinuteConvertHour(Val(txtMBrkHours.Text)), "#0.00")
    End Sub

    Private Sub cmdClear_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdClear.Click
        chkPermission.Checked = False
        chkOnDuty.Checked = False
        chkLeave.Checked = False
        Panel7.Visible = False
        Panel7.Enabled = False
        cmdUpd.Enabled = False
        cmdClear.Enabled = False
        Call ManualEditRefresh()
    End Sub


    Private Sub chkPermission_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkPermission.CheckedChanged
        If chkPermission.Checked Then
            GroupPermission.Enabled = True
            dtpPermTo.Enabled = False
        Else
            GroupPermission.Enabled = False
            dtpPermTo.Enabled = False
        End If

    End Sub

    Private Sub chkOnDuty_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkOnDuty.CheckedChanged
        If chkOnDuty.Checked Then
            GroupOnduty.Enabled = True
            txtOndutyMinute.ReadOnly = True
        Else
            GroupOnduty.Enabled = False
            txtOndutyMinute.ReadOnly = True
        End If
    End Sub

    Private Sub chkLeave_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkLeave.CheckedChanged
        If chkLeave.Checked Then
            GroupLeave.Enabled = True
            grdLeave.Columns("LvAdj").ReadOnly = False
        Else
            GroupLeave.Enabled = False
            grdLeave.Columns("LvAdj").ReadOnly = True
        End If
    End Sub

    Private Sub txtPermMinute_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtPermMinute.KeyPress, txtOndutyMinute.KeyPress
        e.KeyChar = Numeric_Only(e.KeyChar)
    End Sub

    Private Sub txtPermMinute_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtPermMinute.TextChanged
        If chkPermission.Checked Then
            FromToTimeAdd = dtpPermFrom.Value
            dtpPermTo.Value = FromToTimeAdd.AddMinutes(Val(txtPermMinute.Text))
        End If
    End Sub

    Private Sub dtpPermFrom_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles dtpPermFrom.ValueChanged
        If chkPermission.Checked Then
            FromToTimeAdd = dtpPermFrom.Value
            dtpPermTo.Value = FromToTimeAdd.AddMinutes(Val(txtPermMinute.Text))
        End If
    End Sub

    Private Sub dtpOnDutyFrom_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles dtpOnDutyFrom.ValueChanged, dtpOnDutyTo.ValueChanged
        If chkOnDuty.Checked Then
            txtOndutyMinute.Text = DateDiff(DateInterval.Minute, dtpOnDutyFrom.Value, dtpOnDutyTo.Value)
        End If
    End Sub


    Private Sub grdLeave_CellEndEdit(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles grdLeave.CellEndEdit
        'CurLvCode = grdLeave.CurrentRow.Cells("LvCode").Value.ToString.Trim
        If Val(grdLeave.CurrentRow.Cells("LvAdj").Value) > 0 Then
            If Val(grdLeave.CurrentRow.Cells("LvAdj").Value) < 0.8 Then
                grdLeave.CurrentRow.Cells("LvAdj").Value = 0.5
            Else
                grdLeave.CurrentRow.Cells("LvAdj").Value = 1
            End If
        End If
        LeaveTot = 0
        FindLeaveRow = TbLeave.Select("LvCode <> '" & grdLeave.CurrentRow.Cells("LvCode").Value.ToString.Trim & "' ", "LvCode")
        For BbNo As Integer = 0 To FindLeaveRow.Length - 1
            LeaveTot += FindLeaveRow(BbNo).Item("LvAdj")
        Next
        If LeaveTot > 1 Then LeaveTot = 1
        If Val(grdLeave.CurrentRow.Cells("LvAdj").Value) > (1 - LeaveTot) Then
            grdLeave.CurrentRow.Cells("LvAdj").Value = (1 - LeaveTot)
        End If
        If Val(grdLeave.CurrentRow.Cells("LvAdj").Value) > Val(grdLeave.CurrentRow.Cells("LvCls").Value) Then
            grdLeave.CurrentRow.Cells("LvAdj").Value = Val(grdLeave.CurrentRow.Cells("LvCls").Value)
        End If
    End Sub

    Private Sub txtDOtHours_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtDOtHours.KeyPress, txtDLateIn.KeyPress, txtDEarlyIn.KeyPress, txtDEarlyOut.KeyPress, txtDBreakHours.KeyPress
        e.KeyChar = Numeric_Only(e.KeyChar)
    End Sub

    Private Function HourValidate(ByVal RecHour As Double) As Double
        If Val(RecHour) > 12 Then
            HourValidate = 12.0
            Exit Function
        End If
        If RecHour - Int(RecHour) >= 0.6 Then
            HourValidate = Int(RecHour) + 1
        Else
            HourValidate = RecHour
        End If
    End Function
    Private Sub txtDOtHours_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtDOtHours.Leave
        txtDOtHours.Text = Format(HourValidate(Val(txtDOtHours.Text)), "#0.00")
    End Sub

    Private Sub txtDBreakHours_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtDBreakHours.Leave
        txtDBreakHours.Text = Format(HourValidate(Val(txtDBreakHours.Text)), "#0.00")
    End Sub

    Private Sub txtDEarlyIn_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtDEarlyIn.Leave
        txtDEarlyIn.Text = Format(HourValidate(Val(txtDEarlyIn.Text)), "#0.00")
    End Sub

    Private Sub txtDEarlyOut_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtDEarlyOut.Leave
        txtDEarlyOut.Text = Format(HourValidate(Val(txtDEarlyOut.Text)), "#0.00")
    End Sub

    Private Sub txtDLateIn_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtDLateIn.Leave
        txtDLateIn.Text = Format(HourValidate(Val(txtDLateIn.Text)), "#0.00")
    End Sub

   Private Sub LeavePosting_Insert()
        gsSql = "select * from BbAtten..PrLeavTrnLn where cEmpCode = '" & EmpCd & "' and lLeavDate = '" & Format(SelDate, "yyyy/MM/dd") & "'"
        Dim gDataSetDept As New DataSet
        Call DataSet_Filling(gDataSetDept, gsSql)
        For Each DtRow As DataRow In gDataSetDept.Tables(0).Rows
            gsSql = "delete from BbAtten..PrLeavTrnLn where cEmpCode = '" & EmpCd & "' and cLvYear = '" & DtRow("cLvYear") _
                    & "' and nLvNo = " & DtRow("nLvNo")
            LineDeleteAdapeter(gsSql)
            gsSql = "delete from BbAtten..PrLeavTrnHd where cEmpCode = '" & EmpCd & "' and cLvYear = '" & DtRow("cLvYear") _
                    & "' and nLvNo = " & DtRow("nLvNo")
            LineDeleteAdapeter(gsSql)
            If DtRow("nLvNo").ToString.Trim <> "A1" Then
                gsSql = "update BbPAGen..PrLeavAlw set nTakeDay = nTakeDay - " & IIf(DtRow("cLeavDay").ToString.Trim = "T", 1, 0.5) _
                        & " where cEmpCode = '" & EmpCd & "' and cPrYear = '" & DtRow("cLvYear") _
                        & "' and cLeaveNo = '" & DtRow("nLvNo") & "'"
                LineUpdateAdapeter(gsSql)
            Else
                gsSql = "update BbAtten..PrCompWork set lLeaveDate = '' where cEmpCode = '" & EmpCd & "' and lLeaveDate = '" _
                        & Format(SelDate, "yyyy/MM/dd") & "'"
                LineUpdateAdapeter(gsSql)
            End If
        Next
        If chkLeave.Checked Then
            MaxLvNo = 0
            gsSql = "select isnull(Max(nLvNo),0) from BbAtten..PrLeavTrnHd where cLvYear = '" & gsFinyear & "' "
            Dim gDataSetMaxLv As New DataSet
            Call DataSet_Filling(gDataSetMaxLv, gsSql)
            If gDataSetMaxLv.Tables(0).Rows.Count > 0 Then
                MaxLvNo = gDataSetMaxLv.Tables(0).Rows(0).Item(0)
            End If
            MaxLvNo += 1
            gsSql = "insert into BbAtten..PrLeavTrnHd(cDivCode, cLvYear, nLvNo, cEmpCode, lAplyDate, lFrDate, lToDate, " _
                    & "cReason, cSancCode, nLvDays) values('" & DivCode & "','" & gsFinyear & "'," & MaxLvNo & ",'" _
                    & EmpCd & "', getdate(), '" & Format(SelDate, "yyyy/MM/dd") & "','" & Format(SelDate, "yyyy/MM/dd") & "','" _
                    & txtLvReason.Text.Trim & "','H.R.'," & LeaveTot & ")"
            LineInsertAdapeter(gsSql)
            FindLeaveRow = TbLeave.Select("LvAdj > 0 ", "LvAdj")
            For BbNo As Integer = 0 To FindLeaveRow.Length - 1
                LeaveCalc = "T"
                If optLeaveFirst.Checked Then
                    LeaveCalc = "F"
                ElseIf optLeaveSecond.Checked Then
                    LeaveCalc = "S"
                End If
                gsSql = "insert into BbAtten..PrLeavTrnLn(cDivCode, cLvYear, nLvNo,nLvSno, cEmpCode, cLeaveNo, lLeavDate, " _
                        & "cLeavDay, bTake) values('" & DivCode & "','" & gsFinyear & "'," & MaxLvNo & "," & BbNo + 1 & ",'" _
                        & EmpCd & "','" & FindLeaveRow(BbNo).Item("LvCode") & "','" & Format(SelDate, "yyyy/MM/dd") & "','" & LeaveCalc & "', 0)"
                LineInsertAdapeter(gsSql)
                If FindLeaveRow(BbNo).Item("LvCode").ToString.Trim <> "A1" Then
                    gsSql = "update BbPAGen..PrLeavAlw set nTakeDay = nTakeDay + " & IIf(LeaveCalc.Trim = "T", 1, 0.5) _
                            & " where cEmpCode = '" & EmpCd & "' and cPrYear = '" & gsFinyear _
                            & "' and cLeaveNo = '" & FindLeaveRow(BbNo).Item("LvCode") & "'"
                    LineUpdateAdapeter(gsSql)
                Else
                    CompTake = FindLeaveRow(BbNo).Item("LvAdj")
                    If CompTake > 0 Then Call ComponSatePosting()
                End If
            Next
        End If
    End Sub

    Private Sub ComponSatePosting()

        gsSql = "select * from BbAtten..PrCompWork where cEmpCode = '" & EmpCd & "' and lLeaveDate < '2005/01/01' "
        Dim gDataSetDept As New DataSet
        Call DataSet_Filling(gDataSetDept, gsSql)
        For Each DtRwTk As DataRow In gDataSetDept.Tables(0).Rows
            If CompTake = 1 Then
                If DtRwTk("cWork") = "X" Then
                    gsSql = "update BbAtten..PrCompWork set lLeaveDate = '" & Format(SelDate, "yyyy/MM/dd") _
                            & "' where cEmpCode = '" & EmpCd & "' and lCompDate = '" _
                            & Format(DtRwTk("lCompDate"), "yyyy/MM/dd") _
                            & "' AND cWork = '" & DtRwTk("cWork") & "' "
                    LineUpdateAdapeter(gsSql)
                    CompTake = 0
                End If
            Else
                If DtRwTk("cWork") <> "X" Then
                    gsSql = "update BbAtten..PrCompWork set lLeaveDate = '" & Format(SelDate, "yyyy/MM/dd") _
                            & "' where cEmpCode = '" & EmpCd & "' and lCompDate = '" _
                            & Format(DtRwTk("lCompDate"), "yyyy/MM/dd") _
                            & "' AND cWork = '" & DtRwTk("cWork") & "' "
                    LineUpdateAdapeter(gsSql)
                    CompTake = 0
                End If
            End If
        Next
        'FULL DAY ADJUST IN TOW HALF DAY
        If CompTake = 1 Then
            For Each DtRwTk As DataRow In gDataSetDept.Tables(0).Rows
                If CompTake = 1 Then
                    If DtRwTk("cWork") <> "X" Then
                        gsSql = "update BbAtten..PrCompWork set lLeaveDate = '" & Format(SelDate, "yyyy/MM/dd") _
                                & "' where cEmpCode = '" & EmpCd & "' and lCompDate = '" _
                                & Format(DtRwTk("lCompDate"), "yyyy/MM/dd") _
                            & "' AND cWork = '" & DtRwTk("cWork") & "' "
                        LineUpdateAdapeter(gsSql)
                        CompTake -= 0.5
                    End If
                Else
                    If DtRwTk("cWork") <> "X" Then
                        gsSql = "update BbAtten..PrCompWork set lLeaveDate = '" & Format(SelDate, "yyyy/MM/dd") _
                                & "' where cEmpCode = '" & EmpCd & "' and lCompDate = '" _
                                & Format(DtRwTk("lCompDate"), "yyyy/MM/dd") _
                            & "' AND cWork = '" & DtRwTk("cWork") & "' "
                        LineUpdateAdapeter(gsSql)
                        CompTake = 0
                    End If
                End If
            Next
        ElseIf CompTake > 0 Then    'FULL ATTENDANCE SPLIT TWO HALF DAY
            For Each DtRwTk As DataRow In gDataSetDept.Tables(0).Rows
                If DtRwTk("cWork") = "X" Then
                    'DELETE FULL DAY ENTRY
                    gsSql = "delete BbAtten..PrCompWork where cEmpCode = '" & EmpCd _
                            & "' and lCompDate = '" & Format(DtRwTk("lCompDate"), "yyyy/MM/dd") & "' "
                    LineDeleteAdapeter(gsSql)
                    'morning
                    gsSql = "Insert into BbAtten..PrCompWork(cEmpCode, lCompDate, cWork, lLeaveDate) values('" _
                            & EmpCd & "','" & Format(DtRwTk("lCompDate"), "yyyy/MM/dd") & "','M', '' )"
                    LineInsertAdapeter(gsSql)
                    'Evening
                    gsSql = "Insert into BbAtten..PrCompWork(cEmpCode, lCompDate, cWork, lLeaveDate) values('" _
                            & EmpCd & "','" & Format(DtRwTk("lCompDate"), "yyyy/MM/dd") & "','E', '' )"
                    LineInsertAdapeter(gsSql)
                    'UPDATE
                    gsSql = "update BbAtten..PrCompWork set lLeaveDate = '" & Format(SelDate, "yyyy/MM/dd") _
                            & "' where cEmpCode = '" & EmpCd & "' and lCompDate = '" _
                            & Format(DtRwTk("lCompDate"), "yyyy/MM/dd") & "' AND cWork = 'M' "
                    LineUpdateAdapeter(gsSql)
                    CompTake = 0
                End If
            Next
        End If

    End Sub

    Private Sub ContBran_ItemClicked(ByVal sender As Object, ByVal e As System.Windows.Forms.ToolStripItemClickedEventArgs) Handles ContFindBran.ItemClicked
        If Mode = "ADD" Or Mode = "MOD" Then
            txtBranch.Text = e.ClickedItem.Text.Trim
            Call PlanRow_Filter()
        End If
    End Sub

    Private Sub ContDept_ItemClicked(ByVal sender As Object, ByVal e As System.Windows.Forms.ToolStripItemClickedEventArgs) Handles ContFindDept.ItemClicked
        If Mode = "ADD" Or Mode = "MOD" Then
            txtDept.Text = e.ClickedItem.Text.Trim
            Call PlanRow_Filter()
        End If
    End Sub


    Private Sub PlanRow_Filter()
        Try
            QryFilter = ""
            If txtEmpl.Text.Trim <> "" Then
                QryFilter = "EName like '%" & txtEmpl.Text.Trim & "%'"
            End If
            'BRANCH FILTER
            If txtBranch.Text.Trim <> "ALL" Then
                If QryFilter.Trim = "" Then
                    QryFilter = "BranName = '" & txtBranch.Text.Trim & "'"
                Else
                    QryFilter = QryFilter & " AND BranName = '" & txtBranch.Text.Trim & "'"
                End If
            End If
            'DEPARTMENT FILTER
            If txtDept.Text.Trim <> "ALL" Then
                If QryFilter.Trim = "" Then
                    QryFilter = "Dept = '" & txtDept.Text.Trim & "'"
                Else
                    QryFilter = QryFilter & " AND Dept = '" & txtDept.Text.Trim & "'"
                End If
            End If
            If QryFilter.Trim = "" Then
                TbMon.DefaultView.RowFilter = Nothing
            Else
                TbMon.DefaultView.RowFilter = QryFilter
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub txtEmpl_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtEmpl.TextChanged
        If Mode = "MOD" Or Mode = "ADD" Then
            Call PlanRow_Filter()
        End If
    End Sub
End Class
