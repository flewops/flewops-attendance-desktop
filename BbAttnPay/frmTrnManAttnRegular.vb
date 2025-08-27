
Public Class frmTrnManAttnRegular
    Dim TbMon As DataTable
    Dim TbPun As DataTable
    Dim TbLeave As DataTable
    Dim TbDaily As DataTable
    Dim TbMisPun As DataTable
    Dim TbShiftMas As DataTable
    Dim TbYearMonDetl As DataTable
    Dim Rws As DataRow
    Dim DRow As DataRow
    Dim FindLeaveRow() As DataRow
    Dim FindShiftRow() As DataRow
    Dim FindViewResult() As DataRow
    Dim SbCnt As Integer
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
    Dim ShiftCd As String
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
    Dim PfDay, EsiDay As Single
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
    Dim TmpDayNo, LastDAyNo As Integer
    Dim ReminderMinute As Integer
    Dim MinCalc As Single
    Dim DayShiftCode As String
    Dim GridColNo As Integer
    Dim ShiftStartSchedule, ShiftEndSchedule As Date
    Dim MaxLvNo As Integer
    Dim LeaveCalc As String
    Dim QryFilter As String
    Dim UpdStTime, UpdEdTime As Date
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
        Me.Dock = DockStyle.Fill
        MDI.MenuStrip.Visible = False
        MDI.ToolStripLabel1.Text = "ATTENDANCE REGULAR"
        MDI.ToolStripLabel3.Text = ""
        Call Frm_Clear(Me)
        Call GridStru()
        Call glblMonth()
        Panel1.Height = 24
        Panel5.Height = 24
        cmdCan.Height = 24
        'ContextMenuStrip1.Enabled = False
        gsSql = "select distinct year(lAttDate) as nYear, month(lAttdate) as nMon, UPPER(DATENAME(m,lAttdate)) as cMonthName " _
                & "from BbAtten..PrDlyAttn order by nYear desc, nMon desc "
        Dim gDataSetMonDetl As New DataSet
        Call DataSet_Filling(gDataSetMonDetl, gsSql)
        For Each dtRow As DataRow In gDataSetMonDetl.Tables(0).Rows
            DRow = TbYearMonDetl.NewRow
            DRow("YmYear") = dtRow("nYear")
            DRow("YmMonth") = dtRow("cMonthName")
            DRow("YmMonNo") = dtRow("nMon")
            TbYearMonDetl.Rows.Add(DRow)
        Next
        Call pprReset()
        Call ShiftFilling()
    End Sub

    Public Sub pprSave()
        'dsgdsgas
    End Sub

    Public Sub pprReset()
        Call Frm_Clear(Me)
        Call Mdi_ToolBar_Ctrl(False, True, False, False, False, False, True, False, False, False, False, False)
        grdYearMonth.Top = 25
        grdYearMonth.Left = 37
        grdYearMonth.Height = Me.Height - 28
        grdYearMonth.Width = 300
        grdYearMonth.Visible = False
        MDI.ToolStripLabel3.Text = ""
        txtFindEmpl.ReadOnly = True
        TbMon.Clear()
        TbPun.Clear()
        txtShift.Text = ""
        lblStart.Text = ""
        lblEnd.Text = ""
        PnlAdj.Visible = False
        lblDate.Text = "Date: "
        EmpCd = ""
        TbMon.DefaultView.RowFilter = Nothing
        TbYearMonDetl.DefaultView.RowFilter = Nothing
        txtFindBranch.Text = "ALL"
        txtFindDept.Text = "ALL"
        txtFindBranch.ReadOnly = True
        txtFindDept.ReadOnly = True
    End Sub

    Public Sub pprModify()
        Call Frm_Clear(Me)
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, False, True, False, False, False, False, False)
        MDI.ToolStripLabel3.Text = "MODIFY"
        TbMon.Clear()
        grdMon.Refresh()
        PnlAdj.Visible = False
        txtFindBranch.Text = "ALL"
        txtFindDept.Text = "ALL"
        TbYearMonDetl.DefaultView.RowFilter = Nothing
        grdYearMonth.Visible = True
        txtYear.ReadOnly = False
        txtMonth.ReadOnly = False
        txtYear.Focus()
    End Sub

    Private Sub GridStru()
        TbMon = New DataTable("MonAttn")
        TbMon.Columns.Add(New DataColumn("Enroll", GetType(String)))    '0
        TbMon.Columns.Add(New DataColumn("EName", GetType(String)))     '1
        TbMon.Columns.Add(New DataColumn("HrAttn", GetType(Single)))    '49
        TbMon.Columns.Add(New DataColumn("MOtHr", GetType(Single)))     '51
        TbMon.Columns.Add(New DataColumn("MisPun", GetType(Single)))
        TbMon.Columns.Add(New DataColumn("BranName", GetType(String)))
        TbMon.Columns.Add(New DataColumn("CatgName", GetType(String)))  '2
        TbMon.Columns.Add(New DataColumn("Dept", GetType(String)))      '3    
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
        TbMon.Columns.Add(New DataColumn("nLeave", GetType(Single)))    '44
        TbMon.Columns.Add(New DataColumn("SalLv", GetType(Single)))     '52
        TbMon.Columns.Add(New DataColumn("Absent", GetType(Single)))    '45
        TbMon.Columns.Add(New DataColumn("WkOff", GetType(Single)))     '46
        TbMon.Columns.Add(New DataColumn("NFH", GetType(Single)))       '47
        TbMon.Columns.Add(New DataColumn("NfhWeekOff", GetType(Single))) '48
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
        TbMon.Columns.Add(New DataColumn("PfLv", GetType(Single)))      '53
        TbMon.Columns.Add(New DataColumn("EsiLv", GetType(Single)))     '54
        TbMon.Columns.Add(New DataColumn("FindEnroll", GetType(String)))
        grdMon.DataSource = TbMon
        grdMon.Refresh()

        Call Grid_Coloum(grdMon, True, True, 16, 16, "Enroll", "ENROLL NO", 50, "", 1)
        Call Grid_Coloum(grdMon, True, True, 16, 16, "EName", "EMPLOYEE NAME", 160, "", 1)
        Call Grid_Coloum(grdMon, True, True, 16, 16, "BranName", "DESIGNATION", 100, "", 1)
        Call Grid_Coloum(grdMon, True, True, 16, 16, "CatgName", "CATEGORY", 100, "", 1)
        Call Grid_Coloum(grdMon, True, True, 16, 16, "Dept", "DEPARTMENT", 100, "", 1)
        Call Grid_Coloum(grdMon, True, True, 32, 32, "MisPun", "Mis Punch", 40, "", 1)
        Call Grid_Coloum(grdMon, True, True, 32, 32, "D01", "1", 40, "", 1)
        Call Grid_Coloum(grdMon, True, True, 32, 32, "D02", "2", 40, "", 1)
        Call Grid_Coloum(grdMon, True, True, 32, 32, "D03", "3", 40, "", 1)
        Call Grid_Coloum(grdMon, True, True, 32, 32, "D04", "4", 40, "", 1)
        Call Grid_Coloum(grdMon, True, True, 32, 32, "D05", "5", 40, "", 1)
        Call Grid_Coloum(grdMon, True, True, 32, 32, "D06", "6", 40, "", 1)
        Call Grid_Coloum(grdMon, True, True, 32, 32, "D07", "7", 40, "", 1)
        Call Grid_Coloum(grdMon, True, True, 32, 32, "D08", "8", 40, "", 1)
        Call Grid_Coloum(grdMon, True, True, 32, 32, "D09", "9", 40, "", 1)
        Call Grid_Coloum(grdMon, True, True, 32, 32, "D10", "10", 40, "", 1)
        Call Grid_Coloum(grdMon, True, True, 32, 32, "D11", "11", 40, "", 1)
        Call Grid_Coloum(grdMon, True, True, 32, 32, "D12", "12", 40, "", 1)
        Call Grid_Coloum(grdMon, True, True, 32, 32, "D13", "13", 40, "", 1)
        Call Grid_Coloum(grdMon, True, True, 32, 32, "D14", "14", 40, "", 1)
        Call Grid_Coloum(grdMon, True, True, 32, 32, "D15", "15", 40, "", 1)
        Call Grid_Coloum(grdMon, True, True, 32, 32, "D16", "16", 40, "", 1)
        Call Grid_Coloum(grdMon, True, True, 32, 32, "D17", "17", 40, "", 1)
        Call Grid_Coloum(grdMon, True, True, 32, 32, "D18", "18", 40, "", 1)
        Call Grid_Coloum(grdMon, True, True, 32, 32, "D19", "19", 40, "", 1)
        Call Grid_Coloum(grdMon, True, True, 32, 32, "D20", "20", 40, "", 1)
        Call Grid_Coloum(grdMon, True, True, 32, 32, "D21", "21", 40, "", 1)
        Call Grid_Coloum(grdMon, True, True, 32, 32, "D22", "22", 40, "", 1)
        Call Grid_Coloum(grdMon, True, True, 32, 32, "D23", "23", 40, "", 1)
        Call Grid_Coloum(grdMon, True, True, 32, 32, "D24", "24", 40, "", 1)
        Call Grid_Coloum(grdMon, True, True, 32, 32, "D25", "25", 40, "", 1)
        Call Grid_Coloum(grdMon, True, True, 32, 32, "D26", "26", 40, "", 1)
        Call Grid_Coloum(grdMon, True, True, 32, 32, "D27", "27", 40, "", 1)
        Call Grid_Coloum(grdMon, True, True, 32, 32, "D28", "28", 40, "", 1)
        Call Grid_Coloum(grdMon, True, False, 32, 32, "D29", "29", 40, "", 1)
        Call Grid_Coloum(grdMon, True, False, 32, 32, "D30", "30", 40, "", 1)
        Call Grid_Coloum(grdMon, True, False, 32, 32, "D31", "31", 40, "", 1)
        Call Grid_Coloum(grdMon, True, True, 16, 64, "CmBal", "Comp Opg", 50, "#0.0", 1)
        Call Grid_Coloum(grdMon, True, True, 16, 64, "CWork", "Comp Work", 50, "#0.0", 1)
        Call Grid_Coloum(grdMon, True, True, 16, 64, "CLeave", "Comp Leaves", 50, "#0.0", 1)
        Call Grid_Coloum(grdMon, True, True, 16, 64, "ActPre", "Actual Pres", 50, "#0.0", 1)
        Call Grid_Coloum(grdMon, True, True, 16, 64, "nLeave", "Leave", 50, "#0.0", 1)
        Call Grid_Coloum(grdMon, True, True, 16, 64, "Absent", "Absent", 50, "#0.0", 1)
        Call Grid_Coloum(grdMon, True, True, 16, 64, "WkOff", "Week Off", 50, "#0.0", 1)
        Call Grid_Coloum(grdMon, True, True, 16, 64, "NFH", "N.F.H", 50, "#0.0", 1)
        Call Grid_Coloum(grdMon, True, True, 16, 64, "NfhWeekOff", "NFH & Weekly", 60, "#0.0", 1)
        Call Grid_Coloum(grdMon, True, True, 16, 64, "HrAttn", "Salary Calc Days", 50, "#0.0", 1)
        Call Grid_Coloum(grdMon, True, True, 16, 64, "TotWorkDay", "Mon. Calc Days", 50, "#0.0", 1)
        Call Grid_Coloum(grdMon, True, True, 16, 64, "MOtHr", "O.T. Min", 50, "#0.0", 1)
        Call Grid_Coloum(grdMon, True, True, 16, 64, "SalLv", "Salary Paid Leaves", 50, "#0.0", 1)
        Call Grid_Coloum(grdMon, True, True, 16, 64, "MLteIn", "Late In", 50, "#0.0", 1)
        Call Grid_Coloum(grdMon, True, True, 16, 64, "MEarOut", "Early Out", 50, "#0.0", 1)
        Call Grid_Coloum(grdMon, True, False, 16, 16, "CmBal_Old", "", 0, "", 1)
        Call Grid_Coloum(grdMon, True, False, 16, 16, "ECode", "cEmpCode", 0, "", 1)
        Call Grid_Coloum(grdMon, True, False, 16, 16, "Mode", "Mode", 0, "", 1)
        Call Grid_Coloum(grdMon, True, False, 16, 16, "Bran", "cBranCode", 0, "", 1)
        Call Grid_Coloum(grdMon, True, False, 16, 64, "WOff", "nWeekOff", 0, "#0.0", 1)
        Call Grid_Coloum(grdMon, True, False, 16, 64, "PfLv", "PF Leaves", 0, "", 1)
        Call Grid_Coloum(grdMon, True, False, 16, 64, "EsiLv", "ESI Leaves", 0, "", 1)
        Call Grid_Coloum(grdMon, True, False, 16, 64, "CatgCd", "CatgCd", 0, "", 1)
        Call Grid_Coloum(grdMon, True, False, 16, 64, "ShiftGroup", "ShiftGroup", 0, "", 1)
        Call Grid_Coloum(grdMon, True, False, 16, 64, "AttnFrom", "AttnFrom", 0, "", 1)
        Call Grid_Coloum(grdMon, True, False, 16, 64, "MShiftHr", "nOtHrs", 0, "", 1)
        Call Grid_Coloum(grdMon, True, True, 16, 64, "MBrkMin", "Break Min", 50, "#0.0", 1)
        Call Grid_Coloum(grdMon, True, False, 16, 64, "CatgWeek", "cWeekElig", 0, "", 1)
        Call Grid_Coloum(grdMon, True, False, 16, 64, "CatgNhf", "cNfhElig", 0, "", 1)
        Call Grid_Coloum(grdMon, True, False, 16, 64, "FindEnroll", "FILTER PURPOSE", 0, "", 1)
        grdMon.Columns("MisPun").Frozen = True
        grdMon.Columns("D01").DefaultCellStyle.WrapMode = DataGridViewTriState.True
        grdMon.Columns("D02").DefaultCellStyle.WrapMode = DataGridViewTriState.True
        grdMon.Columns("D03").DefaultCellStyle.WrapMode = DataGridViewTriState.True
        grdMon.Columns("D04").DefaultCellStyle.WrapMode = DataGridViewTriState.True
        grdMon.Columns("D05").DefaultCellStyle.WrapMode = DataGridViewTriState.True
        grdMon.Columns("D06").DefaultCellStyle.WrapMode = DataGridViewTriState.True
        grdMon.Columns("D07").DefaultCellStyle.WrapMode = DataGridViewTriState.True
        grdMon.Columns("D08").DefaultCellStyle.WrapMode = DataGridViewTriState.True
        grdMon.Columns("D09").DefaultCellStyle.WrapMode = DataGridViewTriState.True
        grdMon.Columns("D10").DefaultCellStyle.WrapMode = DataGridViewTriState.True
        grdMon.Columns("D11").DefaultCellStyle.WrapMode = DataGridViewTriState.True
        grdMon.Columns("D12").DefaultCellStyle.WrapMode = DataGridViewTriState.True
        grdMon.Columns("D13").DefaultCellStyle.WrapMode = DataGridViewTriState.True
        grdMon.Columns("D14").DefaultCellStyle.WrapMode = DataGridViewTriState.True
        grdMon.Columns("D15").DefaultCellStyle.WrapMode = DataGridViewTriState.True
        grdMon.Columns("D16").DefaultCellStyle.WrapMode = DataGridViewTriState.True
        grdMon.Columns("D17").DefaultCellStyle.WrapMode = DataGridViewTriState.True
        grdMon.Columns("D18").DefaultCellStyle.WrapMode = DataGridViewTriState.True
        grdMon.Columns("D19").DefaultCellStyle.WrapMode = DataGridViewTriState.True
        grdMon.Columns("D20").DefaultCellStyle.WrapMode = DataGridViewTriState.True
        grdMon.Columns("D21").DefaultCellStyle.WrapMode = DataGridViewTriState.True
        grdMon.Columns("D22").DefaultCellStyle.WrapMode = DataGridViewTriState.True
        grdMon.Columns("D23").DefaultCellStyle.WrapMode = DataGridViewTriState.True
        grdMon.Columns("D24").DefaultCellStyle.WrapMode = DataGridViewTriState.True
        grdMon.Columns("D25").DefaultCellStyle.WrapMode = DataGridViewTriState.True
        grdMon.Columns("D26").DefaultCellStyle.WrapMode = DataGridViewTriState.True
        grdMon.Columns("D27").DefaultCellStyle.WrapMode = DataGridViewTriState.True
        grdMon.Columns("D28").DefaultCellStyle.WrapMode = DataGridViewTriState.True
        grdMon.Columns("D29").DefaultCellStyle.WrapMode = DataGridViewTriState.True
        grdMon.Columns("D30").DefaultCellStyle.WrapMode = DataGridViewTriState.True
        grdMon.Columns("D31").DefaultCellStyle.WrapMode = DataGridViewTriState.True


        'DAILY ATTENDANCE
        TbDaily = New DataTable("DailyAttn")
        TbDaily.Columns.Add(New DataColumn("DayNo", GetType(Single)))
        TbDaily.Columns.Add(New DataColumn("DayShiftTime", GetType(String)))
        TbDaily.Columns.Add(New DataColumn("DayAlice", GetType(String)))

        TbDaily.Columns.Add(New DataColumn("DayTotHrs", GetType(Single)))
        TbDaily.Columns.Add(New DataColumn("DayAttn", GetType(String)))
        TbDaily.Columns.Add(New DataColumn("DayOtHrs", GetType(Single)))
        TbDaily.Columns.Add(New DataColumn("DayPerm", GetType(Single)))
        TbDaily.Columns.Add(New DataColumn("DayOnDuty", GetType(Single)))
        TbDaily.Columns.Add(New DataColumn("DayLateIn", GetType(Single)))
        TbDaily.Columns.Add(New DataColumn("DayEarlyIn", GetType(Single)))
        TbDaily.Columns.Add(New DataColumn("DayEarlyOut", GetType(Single)))
        TbDaily.Columns.Add(New DataColumn("DayBrkHrs", GetType(Single)))
        TbDaily.Columns.Add(New DataColumn("DaySalPaid", GetType(String)))
        TbDaily.Columns.Add(New DataColumn("DayOtPaid", GetType(String)))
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
        grdDaily.DataSource = TbDaily
        grdDaily.Refresh()

        Call Grid_Coloum(grdDaily, True, True, 32, 32, "DayNo", "Day", 40, "", 0)
        Call Grid_Coloum(grdDaily, True, True, 32, 32, "DayAttn", "Atten", 40, "", 0)
        Call Grid_Coloum(grdDaily, True, True, 32, 32, "DayAlice", "Alice", 60, "", 0)
        Call Grid_Coloum(grdDaily, True, True, 32, 64, "DayTotHrs", "Total", 40, "#0.00", 0)
        Call Grid_Coloum(grdDaily, True, True, 32, 64, "DayLateIn", "Late", 40, "#0.00", 0)
        Call Grid_Coloum(grdDaily, True, True, 32, 64, "DayEarlyOut", "E.Out", 40, "#0.00", 0)
        Call Grid_Coloum(grdDaily, True, True, 32, 64, "DayEarlyIn", "E.In", 40, "#0.00", 0)
        Call Grid_Coloum(grdDaily, True, True, 32, 64, "DayOtHrs", "O.T.", 50, "#0.00", 0)
        Call Grid_Coloum(grdDaily, True, True, 32, 64, "DayBrkHrs", "Break", 40, "#0.00", 0)
        Call Grid_Coloum(grdDaily, True, True, 32, 64, "DayPerm", "Permis", 40, "#0.00", 0)
        Call Grid_Coloum(grdDaily, True, True, 32, 64, "DayOnDuty", "O.D.", 40, "#0.00", 0)
        Call Grid_Coloum(grdDaily, True, True, 32, 16, "DayShiftTime", "Shift Time", 100, "", 0)
        Call Grid_Coloum(grdDaily, True, True, 32, 64, "DayPun01", "IN", 40, "", 0)
        Call Grid_Coloum(grdDaily, True, True, 32, 64, "DayPun02", "OUT", 40, "", 0)
        Call Grid_Coloum(grdDaily, True, True, 32, 64, "DayPun03", "IN", 40, "", 0)
        Call Grid_Coloum(grdDaily, True, True, 32, 64, "DayPun04", "OUT", 40, "", 0)
        Call Grid_Coloum(grdDaily, True, True, 32, 64, "DayPun05", "IN", 40, "", 0)
        Call Grid_Coloum(grdDaily, True, True, 32, 64, "DayPun06", "OUT", 40, "", 0)
        Call Grid_Coloum(grdDaily, True, True, 32, 64, "DayPun07", "IN", 40, "", 0)
        Call Grid_Coloum(grdDaily, True, True, 32, 64, "DayPun08", "OUT", 40, "", 0)
        Call Grid_Coloum(grdDaily, True, True, 32, 64, "DayPun09", "IN", 40, "", 0)
        Call Grid_Coloum(grdDaily, True, True, 32, 64, "DayPun10", "OUT", 40, "", 0)
        Call Grid_Coloum(grdDaily, True, True, 32, 32, "DaySalPaid", "Salary" & vbNewLine & "Status", 60, "", 0)
        Call Grid_Coloum(grdDaily, True, True, 32, 32, "DayOtPaid", "O.T." & vbNewLine & "Status", 60, "", 0)
        grdDaily.Columns("DayNo").Frozen = True


        'MISSED PUNCH
        TbMisPun = New DataTable("MissedPunch")
        TbMisPun.Columns.Add(New DataColumn("MisPunchDate", GetType(String)))
        TbMisPun.Columns.Add(New DataColumn("MisPunchTime", GetType(String)))
        TbMisPun.Columns.Add(New DataColumn("MisPunchType", GetType(String)))
        grdMisPun.DataSource = TbMisPun
        Call Grid_Coloum(grdMisPun, True, True, 32, 32, "MisPunchDate", "Date", 50, "", 0)
        Call Grid_Coloum(grdMisPun, True, True, 32, 32, "MisPunchTime", "Time", 50, "", 1)
        Call Grid_Coloum(grdMisPun, True, True, 32, 32, "MisPunchType", "In" & vbNewLine & "Out", 40, "", 1)
        grdMisPun.ReadOnly = True
        grdMisPun.Refresh()


        'PUNCHING DATA GRID TABLE
        TbPun = New DataTable("PunchData")
        TbPun.Columns.Add(New DataColumn("PunSno", GetType(Single)))
        TbPun.Columns.Add(New DataColumn("PunTime", GetType(String)))
        TbPun.Columns.Add(New DataColumn("PunInOut", GetType(String)))
        TbPun.Columns.Add(New DataColumn("PunFrom", GetType(String)))
        TbPun.Columns.Add(New DataColumn("PunTimeYrMn", GetType(String)))
        grdPun.DataSource = TbPun

        Call Grid_Coloum(grdPun, True, True, 16, 32, "PunSno", "SNo.", 50, "", 0)
        Call Grid_Coloum(grdPun, True, True, 16, 16, "PunTime", "Log / Punch Time", 160, "", 0)
        Call Grid_Coloum(grdPun, True, True, 32, 32, "PunInOut", "In /" & Chr(13) & "Out", 60, "", 0)
        Call Grid_Coloum(grdPun, True, True, 16, 32, "PunFrom", "Card /" & Chr(13) & "Manual", 80, "", 0)
        Call Grid_Coloum(grdPun, True, False, 16, 32, "PunTimeYrMn", "", 0, "", 0)
        grdPun.Refresh()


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

        Call Grid_Coloum(grdLeave, True, False, 16, 32, "LvCode", "", 0, "", 0)
        Call Grid_Coloum(grdLeave, True, True, 16, 16, "LvHead", "LEAVE HEAD", 100, "", 0)
        Call Grid_Coloum(grdLeave, True, True, 16, 16, "LvAbbr", "ABBR.", 60, "", 0)
        Call Grid_Coloum(grdLeave, True, True, 64, 64, "LvOpg", "OPENING", 60, "#0.0", 0)
        Call Grid_Coloum(grdLeave, True, True, 64, 64, "LvTake", "TAKEN", 60, "#0.0", 0)
        Call Grid_Coloum(grdLeave, True, True, 64, 64, "LvCls", "CLOSING", 60, "#0.0", 0)
        Call Grid_Coloum(grdLeave, True, True, 64, 64, "LvAdj", "ADJUST", 60, "#0.0", 0)
        grdLeave.Refresh()

        TbLeave.Clear()
        gsSql = "select * from BbPAGen..PrLeavMas order by cLeaveNo "
        Dim gDataSetLvMas As New DataSet
        Call DataSet_Filling(gDataSetLvMas, gsSql)
        For Each dtRow As DataRow In gDataSetLvMas.Tables(0).Rows
            Rws = TbLeave.NewRow()
            Rws.Item("LvCode") = dtRow("cLeaveNo")
            Rws.Item("LvHead") = dtRow("cLeavDesc")
            Rws.Item("LvAbbr") = dtRow("cLeavAbbr")
            Rws.Item("LvOpg") = 0
            Rws.Item("LvCls") = 0
            Rws.Item("LvTake") = 0
            Rws.Item("LvAdj") = 0
            TbLeave.Rows.Add(Rws)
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
        gsSql = "select * from BbPAGen..PrDeptMas where cDeptCode <> 'A0' order by cDeptAbbr "
        SbCnt = 1
        Dim gDataSetDept As New DataSet
        Call DataSet_Filling(gDataSetDept, gsSql)
        For Each dtRow As DataRow In gDataSetDept.Tables(0).Rows
            ContFindDept.Items.Add(dtRow("cDeptAbbr"))
            ContFindDept.Items(SbCnt).Tag = dtRow("cDeptCode")
            SbCnt += 1
        Next


        '   YEAR AND MONTH TABLE
        TbYearMonDetl = New DataTable
        TbYearMonDetl.Columns.Add(New DataColumn("YmYear", GetType(String)))
        TbYearMonDetl.Columns.Add(New DataColumn("YmMonth", GetType(String)))
        TbYearMonDetl.Columns.Add(New DataColumn("YmMonNo", GetType(String)))
        grdYearMonth.DataSource = TbYearMonDetl
        grdYearMonth.Refresh()
        Call Grid_Coloum(grdYearMonth, True, True, 32, 32, "YmYear", "YEAR", 80, "", 1)
        Call Grid_Coloum(grdYearMonth, True, True, 32, 16, "YmMonth", "MONTH", 200, "", 1)
        Call Grid_Coloum(grdYearMonth, True, False, 32, 64, "YmMonNo", "MON NO", 0, "", 1)
        grdYearMonth.Refresh()


    End Sub

    Private Sub ShiftFilling()
        gsSql = "select a.* from BbAtten..PrShiftMas a order by a.cShiftName, a.cAlice "
        Dim gDataSetBran As New DataSet
        Call DataSet_Filling(gDataSetBran, gsSql)
        For Each dtRow As DataRow In gDataSetBran.Tables(0).Rows
            Rws = TbShiftMas.NewRow()
            Rws.Item("SmSfCode") = dtRow("cShift").ToString.Trim
            Rws.Item("SmSfName") = dtRow("cShiftName").ToString.Trim
            Rws.Item("SmStart") = dtRow("cStTime").ToString.Trim
            Rws.Item("SmEnd") = dtRow("cEdTime").ToString.Trim
            Rws.Item("SmDuration") = dtRow("nDurTime").ToString.Trim
            Rws.Item("SmLunBrkMin") = dtRow("nMBrkTime").ToString.Trim
            Rws.Item("SmLunStart") = dtRow("cMBrkFr").ToString.Trim
            Rws.Item("SmLunEnd") = dtRow("cMBrkTo").ToString.Trim
            Rws.Item("SmDayCalc") = dtRow("cDayCalc").ToString.Trim
            Rws.Item("SmAlice") = dtRow("cAlice").ToString.Trim
            Rws.Item("SmOtAllowed") = dtRow("cOtAllowed")
            Rws.Item("SmOtMin") = dtRow("nOtMinimum")
            TbShiftMas.Rows.Add(Rws)
        Next
    End Sub

    Private Sub EmpFill()
        TbMon.Clear()
        grdMon.Refresh()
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
        For Sb = 1 To 7
            If CDate(Sb & "/" & CurMon & "/" & CurYear).DayOfWeek = 0 Then
                WkOffDay = Sb
                Exit For
            End If
        Next
        gsSql = "exec BbAtten..sp_TAt_Muster_Form '" & Format(MinDt, "yyyy/MM/dd") & "', '" & Format(MaxDt, "yyyy/MM/dd") & "', ''"
        SbCnt = 1
        Dim gDataSetEmpFill As New DataSet
        Call DataSet_Filling(gDataSetEmpFill, gsSql)
        For Each DtRw As DataRow In gDataSetEmpFill.Tables(0).Rows
            If (Mode = "MOD" And DtRw("cPayGen").ToString.Trim = "N") Or Mode = "FIND" Then
                Rws = TbMon.NewRow()
                Rws.Item("Enroll") = DtRw("cTickNo")
                Rws.Item("FindEnroll") = DtRw("cTickNo").ToString.Trim
                Rws.Item("EName") = DtRw("cEmpName")
                Rws.Item("BranName") = DtRw("cDesgName")
                Rws.Item("CatgCd") = DtRw("cCatg")
                Rws.Item("CatgName") = DtRw("cCatgName")
                Rws.Item("Dept") = DtRw("cDeptAbbr")
                Rws.Item("ECode") = DtRw("cEmpCode")
                Rws.Item("Bran") = DtRw("cBranCode")
                Rws.Item("WOff") = DtRw("nWeekOff")
                Rws.Item("Mode") = ""
                Rws.Item("CmBal") = DtRw("nCompBal")
                Rws.Item("D01") = DtRw("C01") & vbNewLine & IIf(DtRw("nOt01") > 0, DtRw("nOt01"), "")
                Rws.Item("D02") = DtRw("C02") & vbNewLine & IIf(DtRw("nOt02") > 0, DtRw("nOt02"), "")
                Rws.Item("D03") = DtRw("C03") & vbNewLine & IIf(DtRw("nOt03") > 0, DtRw("nOt03"), "")
                Rws.Item("D04") = DtRw("C04") & vbNewLine & IIf(DtRw("nOt04") > 0, DtRw("nOt04"), "")
                Rws.Item("D05") = DtRw("C05") & vbNewLine & IIf(DtRw("nOt05") > 0, DtRw("nOt05"), "")
                Rws.Item("D06") = DtRw("C06") & vbNewLine & IIf(DtRw("nOt06") > 0, DtRw("nOt06"), "")
                Rws.Item("D07") = DtRw("C07") & vbNewLine & IIf(DtRw("nOt07") > 0, DtRw("nOt07"), "")
                Rws.Item("D08") = DtRw("C08") & vbNewLine & IIf(DtRw("nOt08") > 0, DtRw("nOt08"), "")
                Rws.Item("D09") = DtRw("C09") & vbNewLine & IIf(DtRw("nOt09") > 0, DtRw("nOt09"), "")
                Rws.Item("D10") = DtRw("C10") & vbNewLine & IIf(DtRw("nOt10") > 0, DtRw("nOt10"), "")
                Rws.Item("D11") = DtRw("C11") & vbNewLine & IIf(DtRw("nOt11") > 0, DtRw("nOt11"), "")
                Rws.Item("D12") = DtRw("C12") & vbNewLine & IIf(DtRw("nOt12") > 0, DtRw("nOt12"), "")
                Rws.Item("D13") = DtRw("C13") & vbNewLine & IIf(DtRw("nOt13") > 0, DtRw("nOt13"), "")
                Rws.Item("D14") = DtRw("C14") & vbNewLine & IIf(DtRw("nOt14") > 0, DtRw("nOt14"), "")
                Rws.Item("D15") = DtRw("C15") & vbNewLine & IIf(DtRw("nOt15") > 0, DtRw("nOt15"), "")
                Rws.Item("D16") = DtRw("C16") & vbNewLine & IIf(DtRw("nOt16") > 0, DtRw("nOt16"), "")
                Rws.Item("D17") = DtRw("C17") & vbNewLine & IIf(DtRw("nOt17") > 0, DtRw("nOt17"), "")
                Rws.Item("D18") = DtRw("C18") & vbNewLine & IIf(DtRw("nOt18") > 0, DtRw("nOt18"), "")
                Rws.Item("D19") = DtRw("C19") & vbNewLine & IIf(DtRw("nOt19") > 0, DtRw("nOt19"), "")
                Rws.Item("D20") = DtRw("C20") & vbNewLine & IIf(DtRw("nOt20") > 0, DtRw("nOt20"), "")
                Rws.Item("D21") = DtRw("C21") & vbNewLine & IIf(DtRw("nOt21") > 0, DtRw("nOt21"), "")
                Rws.Item("D22") = DtRw("C22") & vbNewLine & IIf(DtRw("nOt22") > 0, DtRw("nOt22"), "")
                Rws.Item("D23") = DtRw("C23") & vbNewLine & IIf(DtRw("nOt23") > 0, DtRw("nOt23"), "")
                Rws.Item("D24") = DtRw("C24") & vbNewLine & IIf(DtRw("nOt24") > 0, DtRw("nOt24"), "")
                Rws.Item("D25") = DtRw("C25") & vbNewLine & IIf(DtRw("nOt25") > 0, DtRw("nOt25"), "")
                Rws.Item("D26") = DtRw("C26") & vbNewLine & IIf(DtRw("nOt26") > 0, DtRw("nOt26"), "")
                Rws.Item("D27") = DtRw("C27") & vbNewLine & IIf(DtRw("nOt27") > 0, DtRw("nOt27"), "")
                Rws.Item("D28") = DtRw("C28") & vbNewLine & IIf(DtRw("nOt28") > 0, DtRw("nOt28"), "")
                Rws.Item("D29") = DtRw("C29") & vbNewLine & IIf(DtRw("nOt29") > 0, DtRw("nOt29"), "")
                Rws.Item("D30") = DtRw("C30") & vbNewLine & IIf(DtRw("nOt30") > 0, DtRw("nOt30"), "")
                Rws.Item("D31") = DtRw("C31") & vbNewLine & IIf(DtRw("nOt31") > 0, DtRw("nOt31"), "")
                Rws.Item("ActPre") = DtRw("nActPres")
                Rws.Item("CWork") = DtRw("nCompBal")
                Rws.Item("CLeave") = DtRw("nCompLv")
                Rws.Item("nLeave") = DtRw("nTotLeave")
                Rws.Item("Absent") = DtRw("nTotAbs")
                Rws.Item("SalLv") = DtRw("nSalLv")
                Rws.Item("HrAttn") = DtRw("nActPres") + DtRw("nSalLv")
                Rws.Item("PfLv") = DtRw("nPfLv") + DtRw("nSalLv")
                Rws.Item("EsiLv") = DtRw("nActPres") + DtRw("nSalLv")
                'WEEKLY OF APPLICABLE
                If DtRw("cWeekElig").ToString.Trim = "Y" Then
                    Rws.Item("HrAttn") += DtRw("nWeekCalc")
                    Rws.Item("PfLv") += DtRw("nWeekCalc")
                    Rws.Item("EsiLv") += DtRw("nWeekCalc")
                End If
                'NFH OF APPLICABLE
                If DtRw("cNfhElig").ToString.Trim = "Y" Then
                    Rws.Item("HrAttn") += DtRw("nNFhCalc")
                    Rws.Item("PfLv") += DtRw("nNFhCalc")
                    Rws.Item("EsiLv") += DtRw("nNFhCalc")
                End If
                Rws.Item("WkOff") = DtRw("nWeekCalc")
                Rws.Item("NFH") = DtRw("nNFhCalc")
                Rws.Item("NfhWeekOff") = DtRw("nWeekNfh")
                Rws.Item("MOtHr") = DtRw("nOtMin")
                Rws.Item("MShiftHr") = DtRw("nShiftCalcHrs")
                Rws.Item("ShiftGroup") = DtRw("cGenCode")
                Rws.Item("AttnFrom") = DtRw("cAttnFrom")
                Rws.Item("TotWorkDay") = DtRw("nSalMonthDays")
                Rws.Item("MBrkMin") = DtRw("nBrkTm")
                Rws.Item("CatgWeek") = DtRw("cWeekElig")
                Rws.Item("CatgNhf") = DtRw("cNfhElig")
                Rws.Item("MLteIn") = DtRw("nLateIn")
                Rws.Item("MEarOut") = DtRw("nEarlyOut")
                Rws.Item("MisPun") = DtRw("nMissPun")
                If Mode = "MOD" Then
                    'old record delete
                    gsSql = "delete from BbPayroll..PrAttnHead where cEmpCode = '" & DtRw("cEmpCode") _
                            & "' and cYear = '" & CurYear & "' and cMonth = '" & CurMon & "' "
                    LineDeleteAdapeter(gsSql)
                    'insert new record
                    gsSql = "insert into BbPayroll..PrAttnHead(cdivcode, cYear, cMonth, cEmpCode, cCatg, nTotWork, " _
                            & "nWeekOff, nHolyDay, nWorkDay, nOtDay, nComDay, nComLeav, nTotLeave, nAttnDay, cPayGen, " _
                            & "nLvSalDay, nSalDay, nPfDay, nEsiDay, nBrkHr, cAttnFrom) values('" _
                            & DivCode & "','" & CurYear & "','" & CurMon & "','" & DtRw("cEmpCode") & "','" _
                            & Rws.Item("CatgCd") & "'," & Rws.Item("TotWorkDay") & "," & Rws.Item("WkOff") & "," & Rws.Item("NFH") & "," _
                            & Rws.Item("HrAttn") & "," & Rws.Item("MOtHr") & ", 0, 0, " & (Rws.Item("nLeave") + Rws.Item("Absent")) & "," _
                            & Rws.Item("ActPre") & ", 'N', " & Rws.Item("SalLv") & "," & Rws.Item("HrAttn") & "," & Rws.Item("HrAttn") & "," _
                            & Rws.Item("HrAttn") & "," & Rws.Item("MBrkMin") & ", 'F') "
                    LineInsertAdapeter(gsSql)
                    '" & Rws.Item("MOtHr") & "
                End If
                TbMon.Rows.Add(Rws)
                SbCnt = SbCnt + 1
            End If
        Next
    End Sub

    Private Sub EmpSinglFill(ByVal SingleEmpCode As String)
        gsSql = "exec BbAtten..sp_TAt_Muster_Form '" & Format(MinDt, "yyyy/MM/dd") & "', '" & Format(MaxDt, "yyyy/MM/dd") & "', '" & SingleEmpCode & "'"
        Dim gDataSetEmpFill As New DataSet
        Call DataSet_Filling(gDataSetEmpFill, gsSql)
        For Each DtRw As DataRow In gDataSetEmpFill.Tables(0).Rows
            grdMon.CurrentRow.Cells("CmBal").Value = DtRw("nCompBal")
            grdMon.CurrentRow.Cells("D01").Value = DtRw("C01") & vbNewLine & IIf(DtRw("nOt01") > 0, DtRw("nOt01"), "")
            grdMon.CurrentRow.Cells("D02").Value = DtRw("C02") & vbNewLine & IIf(DtRw("nOt02") > 0, DtRw("nOt02"), "")
            grdMon.CurrentRow.Cells("D03").Value = DtRw("C03") & vbNewLine & IIf(DtRw("nOt03") > 0, DtRw("nOt03"), "")
            grdMon.CurrentRow.Cells("D04").Value = DtRw("C04") & vbNewLine & IIf(DtRw("nOt04") > 0, DtRw("nOt04"), "")
            grdMon.CurrentRow.Cells("D05").Value = DtRw("C05") & vbNewLine & IIf(DtRw("nOt05") > 0, DtRw("nOt05"), "")
            grdMon.CurrentRow.Cells("D06").Value = DtRw("C06") & vbNewLine & IIf(DtRw("nOt06") > 0, DtRw("nOt06"), "")
            grdMon.CurrentRow.Cells("D07").Value = DtRw("C07") & vbNewLine & IIf(DtRw("nOt07") > 0, DtRw("nOt07"), "")
            grdMon.CurrentRow.Cells("D08").Value = DtRw("C08") & vbNewLine & IIf(DtRw("nOt08") > 0, DtRw("nOt08"), "")
            grdMon.CurrentRow.Cells("D09").Value = DtRw("C09") & vbNewLine & IIf(DtRw("nOt09") > 0, DtRw("nOt09"), "")
            grdMon.CurrentRow.Cells("D10").Value = DtRw("C10") & vbNewLine & IIf(DtRw("nOt10") > 0, DtRw("nOt10"), "")
            grdMon.CurrentRow.Cells("D11").Value = DtRw("C11") & vbNewLine & IIf(DtRw("nOt11") > 0, DtRw("nOt11"), "")
            grdMon.CurrentRow.Cells("D12").Value = DtRw("C12") & vbNewLine & IIf(DtRw("nOt12") > 0, DtRw("nOt12"), "")
            grdMon.CurrentRow.Cells("D13").Value = DtRw("C13") & vbNewLine & IIf(DtRw("nOt13") > 0, DtRw("nOt13"), "")
            grdMon.CurrentRow.Cells("D14").Value = DtRw("C14") & vbNewLine & IIf(DtRw("nOt14") > 0, DtRw("nOt14"), "")
            grdMon.CurrentRow.Cells("D15").Value = DtRw("C15") & vbNewLine & IIf(DtRw("nOt15") > 0, DtRw("nOt15"), "")
            grdMon.CurrentRow.Cells("D16").Value = DtRw("C16") & vbNewLine & IIf(DtRw("nOt16") > 0, DtRw("nOt16"), "")
            grdMon.CurrentRow.Cells("D17").Value = DtRw("C17") & vbNewLine & IIf(DtRw("nOt17") > 0, DtRw("nOt17"), "")
            grdMon.CurrentRow.Cells("D18").Value = DtRw("C18") & vbNewLine & IIf(DtRw("nOt18") > 0, DtRw("nOt18"), "")
            grdMon.CurrentRow.Cells("D19").Value = DtRw("C19") & vbNewLine & IIf(DtRw("nOt19") > 0, DtRw("nOt19"), "")
            grdMon.CurrentRow.Cells("D20").Value = DtRw("C20") & vbNewLine & IIf(DtRw("nOt20") > 0, DtRw("nOt20"), "")
            grdMon.CurrentRow.Cells("D21").Value = DtRw("C21") & vbNewLine & IIf(DtRw("nOt21") > 0, DtRw("nOt21"), "")
            grdMon.CurrentRow.Cells("D22").Value = DtRw("C22") & vbNewLine & IIf(DtRw("nOt22") > 0, DtRw("nOt22"), "")
            grdMon.CurrentRow.Cells("D23").Value = DtRw("C23") & vbNewLine & IIf(DtRw("nOt23") > 0, DtRw("nOt23"), "")
            grdMon.CurrentRow.Cells("D24").Value = DtRw("C24") & vbNewLine & IIf(DtRw("nOt24") > 0, DtRw("nOt24"), "")
            grdMon.CurrentRow.Cells("D25").Value = DtRw("C25") & vbNewLine & IIf(DtRw("nOt25") > 0, DtRw("nOt25"), "")
            grdMon.CurrentRow.Cells("D26").Value = DtRw("C26") & vbNewLine & IIf(DtRw("nOt26") > 0, DtRw("nOt26"), "")
            grdMon.CurrentRow.Cells("D27").Value = DtRw("C27") & vbNewLine & IIf(DtRw("nOt27") > 0, DtRw("nOt27"), "")
            grdMon.CurrentRow.Cells("D28").Value = DtRw("C28") & vbNewLine & IIf(DtRw("nOt28") > 0, DtRw("nOt28"), "")
            grdMon.CurrentRow.Cells("D29").Value = DtRw("C29") & vbNewLine & IIf(DtRw("nOt29") > 0, DtRw("nOt29"), "")
            grdMon.CurrentRow.Cells("D30").Value = DtRw("C30") & vbNewLine & IIf(DtRw("nOt30") > 0, DtRw("nOt30"), "")
            grdMon.CurrentRow.Cells("D31").Value = DtRw("C31") & vbNewLine & IIf(DtRw("nOt31") > 0, DtRw("nOt31"), "")
            grdMon.CurrentRow.Cells("ActPre").Value = DtRw("nActPres")
            grdMon.CurrentRow.Cells("CWork").Value = DtRw("nCompBal")
            grdMon.CurrentRow.Cells("CLeave").Value = DtRw("nCompLv")
            grdMon.CurrentRow.Cells("nLeave").Value = DtRw("nTotLeave")
            grdMon.CurrentRow.Cells("Absent").Value = DtRw("nTotAbs")
            grdMon.CurrentRow.Cells("SalLv").Value = DtRw("nSalLv")
            grdMon.CurrentRow.Cells("HrAttn").Value = DtRw("nActPres") + DtRw("nSalLv")
            grdMon.CurrentRow.Cells("PfLv").Value = DtRw("nPfLv") + DtRw("nSalLv")
            grdMon.CurrentRow.Cells("EsiLv").Value = DtRw("nActPres") + DtRw("nSalLv")
            'WEEKLY OF APPLICABLE
            If DtRw("cWeekElig").ToString.Trim = "Y" Then
                grdMon.CurrentRow.Cells("HrAttn").Value += DtRw("nWeekCalc")
                grdMon.CurrentRow.Cells("PfLv").Value += DtRw("nWeekCalc")
                grdMon.CurrentRow.Cells("EsiLv").Value += DtRw("nWeekCalc")
            End If
            'NFH OF APPLICABLE
            If DtRw("cNfhElig").ToString.Trim = "Y" Then
                grdMon.CurrentRow.Cells("HrAttn").Value += DtRw("nNFhCalc")
                grdMon.CurrentRow.Cells("PfLv").Value += DtRw("nNFhCalc")
                grdMon.CurrentRow.Cells("EsiLv").Value += DtRw("nNFhCalc")
            End If
            grdMon.CurrentRow.Cells("WkOff").Value = DtRw("nWeekCalc")
            grdMon.CurrentRow.Cells("NFH").Value = DtRw("nNFhCalc")
            grdMon.CurrentRow.Cells("MOtHr").Value = DtRw("nOtMin")
            grdMon.CurrentRow.Cells("MShiftHr").Value = DtRw("nShiftCalcHrs")
            grdMon.CurrentRow.Cells("ShiftGroup").Value = DtRw("cGenCode")
            grdMon.CurrentRow.Cells("AttnFrom").Value = DtRw("cAttnFrom")
            grdMon.CurrentRow.Cells("TotWorkDay").Value = DtRw("nSalMonthDays")
            grdMon.CurrentRow.Cells("MBrkMin").Value = DtRw("nBrkTm")
            grdMon.CurrentRow.Cells("CatgWeek").Value = DtRw("cWeekElig")
            grdMon.CurrentRow.Cells("CatgNhf").Value = DtRw("cNfhElig")
            grdMon.CurrentRow.Cells("MLteIn").Value = DtRw("nLateIn")
            grdMon.CurrentRow.Cells("MEarOut").Value = DtRw("nEarlyOut")
            grdMon.CurrentRow.Cells("MisPun").Value = DtRw("nMissPun")
            If Mode = "MOD" Then
                'old attendance delete
                gsSql = "delete from BbPayroll..PrAttnHead where cEmpCode = '" & grdMon.CurrentRow.Cells("ECode").Value _
                        & "' and cYear = '" & CurYear & "' and cMonth = '" & CurMon & "' "
                LineDeleteAdapeter(gsSql)
                'new attendance posting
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
                        & grdMon.CurrentRow.Cells("HrAttn").Value & "," & grdMon.CurrentRow.Cells("MBrkMin").Value & ", 'F') "
                LineInsertAdapeter(gsSql)
                ' 
            End If
        Next
        grdMon.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells
        grdMon.Refresh()
    End Sub

    Public Sub pprFind()
        Call Frm_Clear(Me)
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, False, True, False, False, False, False, False)
        MDI.ToolStripLabel3.Text = "FIND"
        TbMon.Clear()
        grdMon.Refresh()
        PnlAdj.Visible = False
        txtFindBranch.Text = "ALL"
        txtFindDept.Text = "ALL"
    End Sub

    Public Sub pprNavi(ByVal pos As String)
        ' not applicable
    End Sub

    Public Sub Retrieve_Detail(ByVal uCd As String)
        ' not applicable
    End Sub

    Private Sub grdMon_CellEnter(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles grdMon.CellEnter
        If Mode = "MOD" Then
            If grdMon.CurrentCell.ColumnIndex = 1 Then
                grdMon.ContextMenuStrip = ContEmpDetlEdit
            End If
        End If
    End Sub

    Private Sub grdMon_CellLeave(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles grdMon.CellLeave
        grdMon.ContextMenuStrip = Nothing
    End Sub

    Private Sub grdMon_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles grdMon.LostFocus
        grdMon.ContextMenuStrip = Nothing
    End Sub

    Private Sub CancelToolStripMenuItem_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles CancelToolStripMenuItem.Click
        grdMon.ContextMenuStrip = Nothing
        PnlAdj.Visible = False
    End Sub

    Private Sub EditToolStripMenuItem_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles EditToolStripMenuItem.Click
        If grdDaily.CurrentRow.Cells("DaySalPaid").Value.ToString.ToUpper.Trim = "PAID" Then
            MessageBox.Show("The Day's Salary was Paid. So do not allowed editing...")
            Exit Sub
        End If
        Me.Cursor = Cursors.WaitCursor
        grdMon.ContextMenuStrip = Nothing
        Panel7.Visible = True
        If Mode = "MOD" Then
            Call ManualEditRefresh()
            TbPun.Clear()
            grdPun.Refresh()
            cmdUpd.Enabled = True
            cmdClear.Enabled = True
            Panel7.Enabled = True
            txtShift.ReadOnly = True
            CurDay = "01"
            CurDay = Strings.Right("0" + (grdDaily.CurrentRow.Cells("DayNo").Value).ToString, 2)
            CurDate = CDate(CurYear & "/" & CurMon & "/" & CurDay)
            lblDate.Text = "Date: " & Format(CurDate, "dd.MM.yyyy")
            SelDate = CurDate
            AtDateYMD = CurYear & "/" & CurMon & "/" & CurDay
            cmbMissedDate.Items.Clear()
            SfFrTm = AtDateYMD & " 00:00:00"
            SfToTm = AtDateYMD & " 23:59:00"

            'shift detail capture
            ShiftCd = ""
            gsSql = "select *, b.cShift from BbAtten..PrInOutPun a,BbAtten..PrShiftMas  b where a.cEmpCode = '" & EmpCd _
                    & "' and a.lAttDate = '" & Format(CurDate, "yyyy/MM/dd") & "' AND b.cShift = a.cSfCode "
            Dim gDataSetSf As New DataSet
            Call DataSet_Filling(gDataSetSf, gsSql)
            If gDataSetSf.Tables(0).Rows.Count > 0 Then
                ShiftCd = gDataSetSf.Tables(0).Rows(0).Item("cShift").ToString.Trim
                lblStart.Text = "Start :" & Strings.Left(gDataSetSf.Tables(0).Rows(0).Item("cStTime").ToString.Trim, 5)
                lblEnd.Text = "End :" & Strings.Left(gDataSetSf.Tables(0).Rows(0).Item("cEdTime").ToString.Trim, 5)
                txtShift.Text = gDataSetSf.Tables(0).Rows(0).Item("cAlice") & "  [" & gDataSetSf.Tables(0).Rows(0).Item("cShiftName") & " {" & Strings.Left(gDataSetSf.Tables(0).Rows(0).Item("cStTime"), 5) & " To " & Strings.Left(gDataSetSf.Tables(0).Rows(0).Item("cEdTime"), 5) & "}]"
                txtSDuration.Text = Format(MinuteConvertHour(gDataSetSf.Tables(0).Rows(0).Item("nDurTime")), "#0.00")
            Else
                gsSql = "select *, b.cShift from BbPAGen..PrEmpMas a,BbAtten..PrShiftMas  b where a.cEmpCode = '" & EmpCd _
                        & "'  and b.cShift = a.cGenCode "
                Dim gDataSetGnSf As New DataSet
                Call DataSet_Filling(gDataSetGnSf, gsSql)
                If gDataSetGnSf.Tables(0).Rows.Count > 0 Then
                    ShiftCd = gDataSetGnSf.Tables(0).Rows(0).Item("cShift").ToString.Trim
                    lblStart.Text = "Start :" & Strings.Left(gDataSetGnSf.Tables(0).Rows(0).Item("cStTime").ToString.Trim, 5)
                    lblEnd.Text = "End :" & Strings.Left(gDataSetGnSf.Tables(0).Rows(0).Item("cEdTime").ToString.Trim, 5)
                    txtShift.Text = gDataSetGnSf.Tables(0).Rows(0).Item("cAlice") & "  [" & gDataSetGnSf.Tables(0).Rows(0).Item("cShiftName") & " {" & Strings.Left(gDataSetGnSf.Tables(0).Rows(0).Item("cStTime"), 5) & " To " & Strings.Left(gDataSetGnSf.Tables(0).Rows(0).Item("cEdTime"), 5) & "}]"
                    txtSDuration.Text = Format(MinuteConvertHour(gDataSetGnSf.Tables(0).Rows(0).Item("nDurTime")), "#0.00")
                Else
                    Call ManualEditRefresh()
                    cmdUpd.Enabled = False
                    cmdClear.Enabled = False
                    MessageBox.Show("Employee's Shift Not Define. Check It...")
                    Exit Sub
                End If
            End If

            'CURRENT SHIFT DETIALS      'FindShiftRow(0).Item("").ToString.Trim
            FindShiftRow = TbShiftMas.Select("SmSfCode = '" & ShiftCd & "' ", "SmSfCode")
            If FindShiftRow.Length > 0 Then
                ActWorkMin = FindShiftRow(0).Item("SmDuration").ToString.Trim
                SfFrTm = CDate(AtDateYMD & " " & FindShiftRow(0).Item("SmStart").ToString.Trim)
                SfToTm = CDate(AtDateYMD & " " & FindShiftRow(0).Item("SmEnd").ToString.Trim)
                If SfToTm < SfFrTm Then SfToTm = SfToTm.AddDays(1)
                If FindShiftRow(0).Item("SmDayCalc").ToString.Trim = "N" Then
                    SfFrTm = SfFrTm.AddDays(1)
                    SfToTm = SfToTm.AddDays(1)
                End If
            End If
            ShiftStartSchedule = SfFrTm
            ShiftEndSchedule = SfToTm
            dtpPermFrom.Value = SfFrTm
            dtpPermTo.Value = SfFrTm
            dtpOnDutyFrom.Value = SfFrTm
            dtpOnDutyTo.Value = SfFrTm

            'PREVIOUS SHIFT FIND
            BfCd = ShiftCd 'Assign Same Shift if Before shift not there then
            PreNxtDate = CurDate.AddDays(-1) 'previous date assign
            gsSql = "select *, b.cShift from BbAtten..PrInOutPun a,BbAtten..PrShiftMas  b where a.cEmpCode = '" & EmpCd _
                    & "' and a.lAttDate = '" & Format(PreNxtDate, "yyyy/MM/dd") & "' AND b.cShift = a.cSfCode "
            Dim gDataSetPrSf As New DataSet
            Call DataSet_Filling(gDataSetPrSf, gsSql)
            If gDataSetPrSf.Tables(0).Rows.Count > 0 Then
                BfCd = gDataSetPrSf.Tables(0).Rows(0).Item("cShift").ToString.Trim
            Else
                BfCd = ShiftCd
            End If

            'BEFORE SHIFT END TIME TAKEN
            FindShiftRow = TbShiftMas.Select("SmSfCode = '" & BfCd & "' ", "SmSfCode")
            If FindShiftRow.Length > 0 Then
                BfEdMn = CDate(AtDateYMD & " " & FindShiftRow(0).Item("SmEnd").ToString.Trim)
                If FindShiftRow(0).Item("SmDayCalc").ToString.Trim = "C" Then
                    BfEdMn = BfEdMn.AddDays(-1)
                End If
            End If


            'BEFORE TIME PUNCH CAPTURE
            If DateDiff(DateInterval.Minute, BfEdMn, SfFrTm) > 120 Then
                SfFrTm = SfFrTm.AddMinutes(-120)
            ElseIf DateDiff(DateInterval.Minute, BfEdMn, SfFrTm) > 60 Then
                SfFrTm = SfFrTm.AddMinutes(-60)
            End If

            'NEXT SHIFT FIND
            NxCd = ShiftCd 'the next month rotation shift not generate then
            PreNxtDate = CurDate.AddDays(1) 'Next date assign
            gsSql = "select *, b.cShift from BbAtten..PrInOutPun a,BbAtten..PrShiftMas  b where a.cEmpCode = '" & EmpCd _
                    & "' and a.lAttDate = '" & Format(PreNxtDate, "yyyy/MM/dd") & "' AND b.cShift = a.cSfCode "
            Dim gDataSetNxSf As New DataSet
            Call DataSet_Filling(gDataSetNxSf, gsSql)
            If gDataSetNxSf.Tables(0).Rows.Count > 0 Then
                NxCd = gDataSetNxSf.Tables(0).Rows(0).Item("cShift").ToString.Trim
            Else
                NxCd = ShiftCd
            End If

            'NEXT SHIFT START TIME TAKEN
            FindShiftRow = TbShiftMas.Select("SmSfCode = '" & NxCd & "' ", "SmSfCode")
            If FindShiftRow.Length > 0 Then
                NxStMn = CDate(AtDateYMD & " " & FindShiftRow(0).Item("SmStart").ToString.Trim)
                NxStMn = NxStMn.AddDays(1)
                If FindShiftRow(0).Item("SmDayCalc").ToString.Trim = "N" Then
                    NxStMn = NxStMn.AddDays(1)
                End If
            End If

            'BEFORE TIME PUNCH CAPTURE
            If DateDiff(DateInterval.Minute, SfToTm, NxStMn) > 120 Then
                SfToTm = NxStMn.AddMinutes(-120)
            ElseIf DateDiff(DateInterval.Minute, SfToTm, NxStMn) > 60 Then
                SfToTm = NxStMn.AddMinutes(-60)
            End If

            DumDate = CurDate
            cmbMissedDate.Items.Add(Format(DumDate, "dd/MM/yyyy"))
            DumDate = DumDate.AddDays(1)
            cmbMissedDate.Items.Add(Format(DumDate, "dd/MM/yyyy"))
            If cmbMissedDate.Items.Count > 0 Then cmbMissedDate.SelectedIndex = 0
            If DateDiff(DateInterval.Minute, SfFrTm, SfToTm) > 1440 Then
                SfToTm = SfFrTm.AddDays(1)
            End If

            gsSql = "select MIN(cInTime) as cInTime, Max(cOutTime) as cOutTime from BbAtten..PrInOutPun where cEmpCode = '" & EmpCd.Trim _
                    & "' AND lAttDate = '" & Format(CurDate, "yyyy/MM/dd") & "'"
            Dim gDsSafe As New DataSet
            DataSet_Filling(gDsSafe, gsSql)
            If gDsSafe.Tables(0).Rows.Count > 0 Then
                If Not IsDBNull(gDsSafe.Tables(0).Rows(0).Item("cInTime")) And Not IsDBNull(gDsSafe.Tables(0).Rows(0).Item("cInTime")) Then
                    If gDsSafe.Tables(0).Rows(0).Item("cInTime") < SfFrTm Then
                        SfFrTm = gDsSafe.Tables(0).Rows(0).Item("cInTime")
                    End If
                    If gDsSafe.Tables(0).Rows(0).Item("cOutTime") > SfToTm Then
                        SfToTm = gDsSafe.Tables(0).Rows(0).Item("cOutTime")
                    End If
                End If
            End If

            PnPnPn = ""
            SbCnt = 1
            gsSql = "select a.*, isnull((select max(cPunType) from BbAtten..PrManPunch where cEmpCode = a.cEmpCode and " _
                    & "lManPun = a.lPunch),'C') as cPunType from BbAtten..PrGenInOut a where a.cEmpCode = '" & EmpCd.Trim _
                    & "' and a.lPunch between '" & Format(SfFrTm, "yyyy/MM/dd HH:mm:ss") & "' AND '" & Format(SfToTm, "yyyy/MM/dd HH:mm:ss") _
                    & "' and cStatus in('D','U') order by a.lPunch "
            SbCnt = 1
            Dim gDataSetInOut As New DataSet
            Call DataSet_Filling(gDataSetInOut, gsSql)
            For Each DtRw As DataRow In gDataSetInOut.Tables(0).Rows
                If SbCnt = 1 Then
                    If DtRw("cInOutFlg").ToString.Trim = "O" Then
                        If DtRw("cStatus").ToString.Trim = "D" Then
                            Rws = TbPun.NewRow()
                            Rws.Item("PunSno") = SbCnt
                            Rws.Item("PunTime") = Format(DtRw("lPunch"), "dd/MM/yyyy HH:mm:ss")
                            Rws.Item("PunInOut") = IIf(DtRw("cInOutFlg").ToString.Trim = "I", "IN", "OUT")
                            Rws.Item("PunFrom") = IIf(DtRw("cPunType").ToString.Trim = "C", "CARD", "MANUAL")
                            Rws.Item("PunTimeYrMn") = Format(DtRw("lPunch"), "yyyy/MM/dd HH:mm:ss")
                            TbPun.Rows.Add(Rws)
                        End If
                    Else
                        Rws = TbPun.NewRow()
                        Rws.Item("PunSno") = SbCnt
                        Rws.Item("PunTime") = Format(DtRw("lPunch"), "dd/MM/yyyy HH:mm:ss")
                        Rws.Item("PunInOut") = IIf(DtRw("cInOutFlg").ToString.Trim = "I", "IN", "OUT")
                        Rws.Item("PunFrom") = IIf(DtRw("cPunType").ToString.Trim = "C", "CARD", "MANUAL")
                        Rws.Item("PunTimeYrMn") = Format(DtRw("lPunch"), "yyyy/MM/dd HH:mm:ss")
                        TbPun.Rows.Add(Rws)
                    End If
                Else
                    Rws = TbPun.NewRow()
                    Rws.Item("PunSno") = SbCnt
                    Rws.Item("PunTime") = Format(DtRw("lPunch"), "dd/MM/yyyy HH:mm:ss")
                    Rws.Item("PunInOut") = IIf(DtRw("cInOutFlg").ToString.Trim = "I", "IN", "OUT")
                    Rws.Item("PunFrom") = IIf(DtRw("cPunType").ToString.Trim = "C", "CARD", "MANUAL")
                    Rws.Item("PunTimeYrMn") = Format(DtRw("lPunch"), "yyyy/MM/dd HH:mm:ss")
                    TbPun.Rows.Add(Rws)
                End If
                SbCnt = SbCnt + 1
            Next
            grdPun.Refresh()

            gsSql = "select * from BbAtten..PrPermOdDetl where cEmpCode = '" & EmpCd.Trim & "' and lAttDate = '" _
                    & Format(CurDate, "yyyy/MM/dd") & "' "
            Dim gDataSetPer As New DataSet
            Call DataSet_Filling(gDataSetPer, gsSql)
            For Each DtRw As DataRow In gDataSetPer.Tables(0).Rows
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
                    dtpPermFrom.Value = DtRw("lFromTime")
                    dtpPermTo.Value = DtRw("lToTime")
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
                    dtpOnDutyFrom.Value = DtRw("lFromTime")
                    dtpOnDutyTo.Value = DtRw("lToTime")
                End If
            Next
            Call ActualTimeWorked()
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
        chkWeekOff.Visible = False
        gsSql = "select nWeekOff from BbPAGen..PrEmpMas a where a.cEmpCode = '" & EmpCd & "' "
        Dim gDsWeekManual As New DataSet
        DataSet_Filling(gDsWeekManual, gsSql)
        If gDsWeekManual.Tables(0).Rows.Count > 0 Then
            If gDsWeekManual.Tables(0).Rows(0).Item("nWeekOff") < 1 Then
                chkWeekOff.Visible = True
            End If
        End If

        chkWeekOff.Checked = False
        gsSql = "select * from BbAtten..PrManWeekOff where cEmpCode = '" & EmpCd.Trim & "' and lWkOffDate = '" & Format(SelDate, "yyyy/MM/dd") & "'"
        Dim gDsManWk As New DataSet
        DataSet_Filling(gDsManWk, gsSql)
        If gDsManWk.Tables(0).Rows.Count > 0 Then
            chkWeekOff.Checked = True
        End If


        Me.Cursor = Cursors.Default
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

    Private Sub cmdCan_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdCan.Click
        TbDaily.Clear()
        PnlAdj.Visible = False
        grdMon.Enabled = True
    End Sub

    Private Sub ActualTimeWorked()
        Dim ShiftDurationMin, BreakMinCalc As Integer
        ShiftDurationMin = HourConvertMinute(Val(txtSDuration.Text))
        txtSTotHours.Text = "0"
        txtSOTHours.Text = "0"
        ActStTm = MaxDt.AddDays(30)
        ActEdTm = CDate("2000/01/01")

        For Each drow As DataRow In TbPun.Rows
            If drow("PunTimeYrMn") < ActStTm Then
                ActStTm = drow("PunTimeYrMn")
            End If
            If drow("PunTimeYrMn") > ActEdTm Then
                ActEdTm = drow("PunTimeYrMn")
            End If
        Next
        'ACTUAL WORK AND OT CALCULATE
        If grdPun.Rows.Count > 1 Then
            txtSTotHours.Text = DateDiff(DateInterval.Minute, ActStTm, ActEdTm)
            If OtMinTm > 0 Then
                If Val(ShiftDurationMin) < Val(txtSTotHours.Text) Then
                    LateOut_OTMin = Val(txtSTotHours.Text) - Val(ShiftDurationMin)
                    If OtAllowedFlag = True Then
                        If LateOut_OTMin >= OtMinTm Then
                            ActOtHr = Int(LateOut_OTMin / OtMinTm)
                            ActOtHr = OtMinTm * ActOtHr
                            If (LateOut_OTMin - ActOtHr) >= (OtMinTm / 2) Then
                                ActOtHr += OtMinTm
                            End If
                            LateOut_OTMin = ActOtHr
                        Else
                            LateOut_OTMin = 0
                        End If
                    Else
                        LateOut_OTMin = 0
                    End If
                    txtSOTHours.Text = LateOut_OTMin
                End If
            End If
            'Late In or Early In Calculate
            txtSLateIn.Text = 0
            txtSEarlyIn.Text = 0
            If ShiftStartSchedule > ActStTm Then
                txtSEarlyIn.Text = DateDiff(DateInterval.Minute, ActStTm, ShiftStartSchedule)
            ElseIf SfFrTm < ActStTm Then
                txtSLateIn.Text = DateDiff(DateInterval.Minute, ShiftStartSchedule, ActStTm)
            End If
            'Early Out 
            txtSEarlyOut.Text = 0
            If ShiftEndSchedule > ActEdTm Then
                txtSEarlyOut.Text = DateDiff(DateInterval.Minute, ActEdTm, ShiftEndSchedule)
            End If

            txtSBrkHours.Text = 0
            BreakMinCalc = 0
            For Kb = 2 To grdPun.RowCount - 1 Step 2
                BreakMinCalc += DateDiff(DateInterval.Minute, CDate(grdPun.Rows(Kb - 1).Cells("PunTimeYrMn").Value), CDate(grdPun.Rows(Kb).Cells("PunTimeYrMn").Value))
            Next
            If BreakMinCalc > LunchMinTm Then
                txtSBrkHours.Text = BreakMinCalc - LunchMinTm
            End If
        Else
            txtSTotHours.Text = 0
            txtSOTHours.Text = 0
            txtSLateIn.Text = 0
            txtSEarlyIn.Text = 0
            txtSEarlyOut.Text = 0
            txtSBrkHours.Text = 0
        End If




        txtSTotHours.Text = Format(MinuteConvertHour(Val(txtSTotHours.Text)), "#0.00")
        'O.T. Hours
        If Val(txtSOTHours.Text) > 0 Then
            txtSOTHours.Text = Format(MinuteConvertHour(Val(txtSOTHours.Text)), "#0.00")
        Else
            txtSOTHours.Text = ""
        End If
        'LATE IN
        If Val(txtSLateIn.Text) > 0 Then
            txtSLateIn.Text = Format(MinuteConvertHour(Val(txtSLateIn.Text)), "#0.00")
        Else
            txtSLateIn.Text = ""
        End If
        'EARLY IN
        If Val(txtSEarlyIn.Text) > 0 Then
            txtSEarlyIn.Text = Format(MinuteConvertHour(Val(txtSEarlyIn.Text)), "#0.00")
        Else
            txtSEarlyIn.Text = ""
        End If
        'EARLY OUT
        If Val(txtSEarlyOut.Text) > 0 Then
            txtSEarlyOut.Text = Format(MinuteConvertHour(Val(txtSEarlyOut.Text)), "#0.00")
        Else
            txtSEarlyOut.Text = ""
        End If
        'BREAK HOURS
        If Val(txtSBrkHours.Text) > 0 Then
            txtSBrkHours.Text = Format(MinuteConvertHour(Val(txtSBrkHours.Text)), "#0.00")
        Else
            txtSBrkHours.Text = ""
        End If

    End Sub

    Protected Overrides Sub Finalize()
        MyBase.Finalize()
    End Sub

    Private Sub cmdAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAdd.Click
        If cmbMissedDate.SelectedIndex = -1 Then MsgBox("Should be Select Punch Date...") : Exit Sub
        If Mode = "ADD" Or Mode = "MOD" Then
            AdStr = Trim(Format(dtpMissedTime.Value, "yyyy/MM/dd HH:mm:ss"))
            AdStr = Strings.Right(AdStr, 8)
            'CurDate = CDate(Trim(grdSf.TextMatrix(LastRow, 4)) & " " & AdStr)
            CurDate = CDate(Strings.Right(Trim(cmbMissedDate.Text), 4) & Mid(Trim(cmbMissedDate.Text), 3, 4) & Strings.Left(Trim(cmbMissedDate.Text), 2) & " " & AdStr)
            For Sb = 0 To grdPun.Rows.Count - 1
                If grdPun.Rows(Sb).Cells("PunTime").Value.ToString.Trim = Format(CurDate, "dd/MM/yyyy HH:mm:ss") Then Exit Sub
            Next
            Rws = TbPun.NewRow()
            Rws.Item("PunSno") = grdPun.Rows.Count + 1
            Rws.Item("PunTime") = Format(CurDate, "dd/MM/yyyy HH:mm:ss")
            Rws.Item("PunInOut") = "IN"
            Rws.Item("PunFrom") = "MANUAL"
            Rws.Item("PunTimeYrMn") = Format(CurDate, "yyyy/MM/dd HH:mm:ss")
            TbPun.Rows.Add(Rws)
            grdPun.Refresh()
            grdPun.Sort(grdPun.Columns("PunTimeYrMn"), System.ComponentModel.ListSortDirection.Ascending)
            grdPun.Refresh()
            PnPnPn = ""
            For Sb = 0 To grdPun.Rows.Count - 1
                If Trim(PnPnPn) <> "IN" Then
                    PnPnPn = "IN"
                Else
                    PnPnPn = "OUT"
                End If
                grdPun.Rows(Sb).Cells("PunSno").Value = Sb + 1
                grdPun.Rows(Sb).Cells("PunInOut").Value = PnPnPn
            Next
        End If
        Call ActualTimeWorked()
    End Sub

    Private Sub cmdUpd_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmdUpd.Click
        'UpdStTime = Now
        Me.Cursor = Cursors.WaitCursor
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

        'MANUAL PUNCH CHECKING
        DocNo = 0
        gsSql = "select * from BbAtten..PrManPunch where cEmpCode = '" & Trim(EmpCd) & "' and lAttDate = '" & Format(SelDate, "yyyy/MM/dd") & "' "
        Dim gDataSetMan As New DataSet
        Call DataSet_Filling(gDataSetMan, gsSql)
        If gDataSetMan.Tables(0).Rows.Count > 0 Then
            DocNo = gDataSetMan.Tables(0).Rows(0).Item("nDocNo")
            gsSql = "delete BbAtten..PrManPunch where cEmpCode = '" & Trim(EmpCd) & "' and lAttDate = '" & Format(SelDate, "yyyy/MM/dd") & "' "
            LineDeleteAdapeter(gsSql)
        End If
        If DocNo = 0 Then
            gsSql = "select isnull(max(nDocNo),0) from BbAtten..PrManPunch where cYear = '" & Year(gdProcessDate) & "' "
            Dim gDataSetManMax As New DataSet
            Call DataSet_Filling(gDataSetManMax, gsSql)
            If gDataSetManMax.Tables(0).Rows.Count > 0 Then
                DocNo = gDataSetManMax.Tables(0).Rows(0).Item(0)
            End If
            DocNo = DocNo + 1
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
        'MANUAL WEEK OFF
        gsSql = "Delete from BbAtten..PrManWeekOff where cEmpCode = '" & EmpCd.Trim & "' and lWkOffDate = '" & Format(SelDate, "yyyy/MM/dd") & "'"
        LineDeleteAdapeter(gsSql)
        If chkWeekOff.Checked Then
            gsSql = "Insert Into BbAtten..PrManWeekOff(cEmpCode, lWkOffDate) values('" & EmpCd.Trim & "','" & Format(SelDate, "yyyy/MM/dd") & "')"
            LineInsertAdapeter(gsSql)
        End If

        'SELECTED DATE DELETION
        Call InOutDeleted(Format(SelDate, "yyyy/MM/dd"))

        'PUNCHING TIME WISE UPDATE IN ANOTHER DATE IS INOUT PUNCH DELETED
        gsSql = ""
        For Each DtRow As DataRow In TbPun.Rows
            gsSql = gsSql & IIf(gsSql.Trim <> "", " union ", "") & "select distinct lAttDate from BbAtten..PrInOutPun where cEmpCode = '" _
                        & Trim(EmpCd) & "' and (cInTime = '" & DtRow("PunTimeYrMn").ToString.Trim & "' or cOutTime = '" _
                        & DtRow("PunTimeYrMn").ToString.Trim & "') and lAttDate <> '" & Format(SelDate, "yyyy/MM/dd") & "' "
        Next
        If gsSql.Trim <> "" Then
            Dim gDataSetDept As New DataSet
            Call DataSet_Filling(gDataSetDept, gsSql)
            For Each DtRw As DataRow In gDataSetDept.Tables(0).Rows
                Call InOutDeleted(DtRw("lAttDate"))
            Next
        End If

        SbCnt = 0
        For Each DtRow As DataRow In TbPun.Rows
            If DtRow("PunFrom").ToString.Trim = "MANUAL" Then
                SbCnt = SbCnt + 1
                gsSql = "insert into BbAtten..PrManPunch(cYear, nDocNo, nDocSno, lDocDate, cEmpCode, lAttDate, lManPun, cPunType) values('" _
                        & gdProcessDate.Year & "'," & DocNo & "," & SbCnt & ",'" & Format(gdProcessDate, "yyyy/MM/dd") & "','" & Trim(EmpCd) _
                        & "','" & Format(SelDate, "yyyy/MM/dd") & "','" & DtRow("PunTimeYrMn").ToString.Trim & "','M')"
                LineInsertAdapeter(gsSql)
            End If
            'DELETE MEAN REMOVED 
            gsSql = "delete from BbAtten..PrGenInOut where cEmpCode = '" & Trim(EmpCd) _
                    & "' and lPunch = '" & DtRow("PunTimeYrMn").ToString.Trim & "' "
            LineDeleteAdapeter(gsSql)
            gsSql = "insert into BbAtten..PrGenInOut(cEmpCode, lPunch, cStatus, cInOutFlg, nDeviceSno) values('" _
                    & Trim(EmpCd) & "','" & DtRow("PunTimeYrMn").ToString.Trim & "', 'D', '" _
                    & Strings.Left(DtRow("PunInOut").ToString.ToUpper.Trim, 1) & "', 0)"
            LineInsertAdapeter(gsSql)
        Next


        Call StgOne(Trim(EmpCd))
        If TbPun.Rows.Count < 2 Then Call DailyAtt(Trim(EmpCd), CurDate)
        'UpdEdTime = Now


        ''''Call StgOne("ALL")
        Call EmpSinglFill(EmpCd.Trim)
        Call DailyDataFill()
        Call ManualEditRefresh()
        Call LeaveSumFill()
        cmdUpd.Enabled = False
        cmdClear.Enabled = False
        Panel7.Visible = False
        Me.Cursor = Cursors.Default
        MessageBox.Show(Format(SelDate, "dd/MM/yyyy") & " date's Reocrd Successfuly Updated...", "Fine Tune")
        'MessageBox.Show(UpdStTime & " " & UpdEdTime)
    End Sub

    Private Sub InOutDeleted(ByVal DelDate As Date)
        'CURRENT DAY ATTENDANCE INSIALIZE
        gsSql = "update BbAtten..PrDlyAttn set nAttCalc = 10, nAttType = 10, nDayValid = 0, cLEStat = 'N', nOtMin = 0, " _
                & "nTotMin = 0, nLtIn = 0, nErOut = 0, nErIn = 0, nPermMin = 0, nODMin = 0 where cEmpCode = '" & Trim(EmpCd) _
                & "' and lAttDate = '" & Format(DelDate, "yyyy/MM/dd") & "'"
        LineUpdateAdapeter(gsSql)
        'ATTENDANCE DATE BASE RECORD DELETED
        gsSql = "select * from BbAtten..PrInOutPun where cEmpCode = '" & Trim(EmpCd) & "' and lAttDate = '" & Format(DelDate, "yyyy/MM/dd") & "' "
        Dim gDataSetInUpd As New DataSet
        Call DataSet_Filling(gDataSetInUpd, gsSql)
        For Each StRw As DataRow In gDataSetInUpd.Tables(0).Rows
            'UPDATE IN PUNCH TIME
            gsSql = "Update BbAtten..PrGenInOut set cStatus = 'D' where cEmpCode = '" & Trim(EmpCd) _
                        & "' and lPunch = '" & Format(StRw("cInTime"), "yyyy/MM/dd HH:mm:ss") & "' and cStatus = 'U'"
            LineUpdateAdapeter(gsSql)
            'UPDATE OUT PUNCH TIME
            gsSql = "Update BbAtten..PrGenInOut set cStatus = 'D' where cEmpCode = '" & Trim(EmpCd) _
                        & "' and lPunch = '" & Format(StRw("cOutTime"), "yyyy/MM/dd HH:mm:ss") & "' and cStatus = 'U'"
            LineUpdateAdapeter(gsSql)
        Next
        gsSql = "delete BbAtten..PrInOutPun where cEmpCode = '" & Trim(EmpCd) & "' and lAttDate = '" & Format(DelDate, "yyyy/MM/dd") & "' "
        LineDeleteAdapeter(gsSql)
    End Sub

    Private Sub grdPun_CellMouseDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellMouseEventArgs) Handles grdPun.CellMouseDoubleClick, grdMisPun.CellMouseDoubleClick
        DelLog = grdPun.CurrentRow.Cells("PunTimeYrMn").Value.ToString.Trim
        If MessageBox.Show("Are You Remove this Log...", "Punch Time", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.Yes Then
            gsSql = "Update BbAtten..PrGenInOut set cStatus = 'L' where cEmpCode = '" & EmpCd _
                    & "' and lPunch = '" & DelLog & "' "
            LineUpdateAdapeter(gsSql)
            For Each Rw As DataRow In TbPun.Select
                If Rw("PunTimeYrMn") = DelLog Then
                    Rw.Delete()
                End If
            Next
            grdPun.Sort(grdPun.Columns("PunTimeYrMn"), System.ComponentModel.ListSortDirection.Ascending)
            grdPun.Refresh()
            PnPnPn = ""
            For Sb = 0 To grdPun.Rows.Count - 1
                If Trim(PnPnPn) <> "IN" Then
                    PnPnPn = "IN"
                Else
                    PnPnPn = "OUT"
                End If
                grdPun.Rows(Sb).Cells("PunSno").Value = Sb + 1
                grdPun.Rows(Sb).Cells("PunInOut").Value = PnPnPn
            Next
            Call ActualTimeWorked()
        End If
    End Sub

    Private Sub ADJUSTMONTHLYATTENDANCEToolStripMenuItem_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles ADJUSTMONTHLYATTENDANCEToolStripMenuItem.Click
        Me.Cursor = Cursors.WaitCursor
        PnlAdj.Visible = True
        Panel7.Visible = False
        cmdCan.Left = Me.Width - 110
        cmdCan.Height = 35
        Me.Refresh()
        cmdUpd.Enabled = False
        cmdClear.Enabled = False
        Panel7.Enabled = False
        Call ManualEditRefresh()
        Panel5.BackColor = Color.White
        'lblDate.ForeColor = Color.Coral
        'lblStart.ForeColor = Color.Coral
        'lblEnd.ForeColor = Color.Coral
        'lblEnroll.ForeColor = Color.Coral
        'lblEmpName.ForeColor = Color.Coral
        'lblDeptName.ForeColor = Color.Coral
        EmpCd = grdMon.CurrentRow.Cells("ECode").Value.ToString.Trim
        lblEmpName.Text = grdMon.CurrentRow.Cells("EName").Value    '"Employee : " & 
        lblEnroll.Text = "Enroll No. : " & grdMon.CurrentRow.Cells("Enroll").Value
        lblDeptName.Text = grdMon.CurrentRow.Cells("Dept").Value    '"Department : " & 
        gsSql = "select * from BbPAGen..PrEmpMas where cEmpCode = '" & EmpCd & "' "
        Dim gDataSetEMas As New DataSet
        Call DataSet_Filling(gDataSetEMas, gsSql)
        If gDataSetEMas.Tables(0).Rows.Count > 0 Then
            OtMinTm = gDataSetEMas.Tables(0).Rows(0).Item("nOtMin")
            OtAllowedFlag = gDataSetEMas.Tables(0).Rows(0).Item("bOtSalCalc")
            LunchDeduFlag = gDataSetEMas.Tables(0).Rows(0).Item("bLunchDedu")
            LunchMinTm = gDataSetEMas.Tables(0).Rows(0).Item("nLunchBrk")
        End If
        Call DailyDataFill()
        Call LeaveSumFill()
        Me.Cursor = Cursors.Default
    End Sub

    Private Sub ManualEditRefresh()
        chkPermission.Checked = False
        GroupPermission.Enabled = False
        chkOnDuty.Checked = False
        GroupOnduty.Enabled = False
        chkLeave.Checked = False
        GroupLeave.Enabled = False
        TbPun.Clear()
        grdPun.Refresh()
        cmbMissedDate.Text = ""
        cmbMissedDate.SelectedIndex = -1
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
        lblStart.Text = "Start :"
        lblEnd.Text = "End :"
        txtShift.Text = ""
        txtSDuration.Text = ""
        txtSTotHours.Text = ""
        txtSOTHours.Text = ""
        grdLeave.Columns("LvAdj").ReadOnly = True
        txtSDuration.Text = ""
        txtSTotHours.Text = ""
        txtSOTHours.Text = ""
        txtSLateIn.Text = ""
        txtSEarlyIn.Text = ""
        txtSEarlyOut.Text = ""
        txtSBrkHours.Text = ""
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

        TbDaily.Clear()
        gsSql = "exec BbAtten..sp_Daily_Att_Regu '" & Format(MinDt, "yyyy/MM/dd") & "', '" & Format(MaxDt, "yyyy/MM/dd") & "','" & grdMon.CurrentRow.Cells("ECode").Value.ToString.Trim & "'"
        Dim gDataSetDlyAt As New DataSet
        Call DataSet_Filling(gDataSetDlyAt, gsSql)
        If gDataSetDlyAt.Tables(0).Rows.Count > 0 Then
            txtMTotHours.Text = gDataSetDlyAt.Tables(0).Rows(0).Item("nTotTotTime")
            txtMLateIn.Text = gDataSetDlyAt.Tables(0).Rows(0).Item("nTotLateIn")
            txtMEarlyIn.Text = gDataSetDlyAt.Tables(0).Rows(0).Item("nTotEarlyIn")
            txtMEarlyOut.Text = gDataSetDlyAt.Tables(0).Rows(0).Item("nTotEarlyOut")
            txtMOtHours.Text = gDataSetDlyAt.Tables(0).Rows(0).Item("nTotOtTime")
            txtMBrkHours.Text = gDataSetDlyAt.Tables(0).Rows(0).Item("nTotBreakTime")
            txtMPermission.Text = gDataSetDlyAt.Tables(0).Rows(0).Item("nTotPermTime")
            For Each StRow As DataRow In gDataSetDlyAt.Tables(0).Rows
                Rws = TbDaily.NewRow()
                Rws.Item("DayNo") = Format(StRow("lDay"), "dd")
                Rws.Item("DayAttn") = StRow("cAttAbbr")
                Rws.Item("DayShiftTime") = StRow("cSfTime")
                Rws.Item("DayAlice") = StRow("cAlice")
                Rws.Item("DayTotHrs") = StRow("nTotTime")
                If StRow("nLateIn") > 0 Then Rws.Item("DayLateIn") = StRow("nLateIn")
                If StRow("nEarlyIn") > 0 Then Rws.Item("DayEarlyIn") = StRow("nEarlyIn")
                If StRow("nEarlyOut") > 0 Then Rws.Item("DayEarlyOut") = StRow("nEarlyOut")
                If StRow("nOtTime") > 0 Then Rws.Item("DayOtHrs") = StRow("nOtTime")
                If StRow("nBreakTime") > 0 Then Rws.Item("DayBrkHrs") = StRow("nBreakTime")
                If StRow("nOdTime") > 0 Then Rws.Item("DayOnDuty") = StRow("nOdTime")
                If StRow("nPermTime") > 0 Then Rws.Item("DayPerm") = StRow("nPermTime")
                Rws.Item("DayPun01") = StRow("cIn01")
                Rws.Item("DayPun02") = StRow("cOut01")
                Rws.Item("DayPun03") = StRow("cIn02")
                Rws.Item("DayPun04") = StRow("cOut02")
                Rws.Item("DayPun05") = StRow("cIn03")
                Rws.Item("DayPun06") = StRow("cOut03")
                Rws.Item("DayPun07") = StRow("cIn04")
                Rws.Item("DayPun08") = StRow("cOut04")
                Rws.Item("DayPun09") = StRow("cIn05")
                Rws.Item("DayPun10") = StRow("cOut05")
                'SALARY PAID
                If StRow("cMonPay").ToString.Trim <> "" Or StRow("cWeekPay").ToString.Trim <> "" Or StRow("cFortPay").ToString.Trim <> "" Then
                    Rws.Item("DaySalPaid") = "PAID"
                Else
                    Rws.Item("DaySalPaid") = ""
                End If
                'O.T. PAID 
                If StRow("cOtPay").ToString.Trim = "" Or StRow("cOtPay").ToString.Trim = "M" Then
                    Rws.Item("DayOtPaid") = ""
                Else
                    Rws.Item("DayOtPaid") = "PAID"
                End If
                TbDaily.Rows.Add(Rws)
            Next
            CurDate = CDate(CurYear & "/" & CurMon & "/01")
            CurDate = CurDate.AddMonths(1)
            CurDate = CurDate.AddDays(-1)
        Else
            MessageBox.Show("Should be Create Shift Plannig...")
            PnlAdj.Visible = False
            grdMon.Enabled = True
            Exit Sub
        End If
        'REAL PUNCH
        TbMisPun.Clear()
        gsSql = "select lPunch as RealPunch, '' as lAttDate, cStatus, cInOutFlg  from BbAtten..PrGenInOut a where Year(a.lPunch) = " & CurYear _
                 & " and month(a.lPunch) = " & CurMon & " and a.cEmpCode = '" & EmpCd & "' and cStatus = 'D' order by RealPunch "
        Dim gDataSetReal As New DataSet
        Call DataSet_Filling(gDataSetReal, gsSql)
        For Each DtRw As DataRow In gDataSetReal.Tables(0).Rows
            Rws = TbMisPun.NewRow()
            Rws.Item("MisPunchDate") = Format(DtRw("RealPunch"), "dd/MM")
            Rws.Item("MisPunchTime") = Format(DtRw("RealPunch"), "HH:mm")
            Rws.Item("MisPunchType") = DtRw("cInOutFlg")
            TbMisPun.Rows.Add(Rws)
        Next    '
        grdMisPun.AlternatingRowsDefaultCellStyle.BackColor = Color.PaleGoldenrod
        grdMisPun.Refresh()
    End Sub

    Private Sub cmdClear_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdClear.Click
        chkPermission.Checked = False
        chkOnDuty.Checked = False
        chkLeave.Checked = False
        TbPun.Clear()
        grdPun.Refresh()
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
            'FromToTimeAdd = dtpOnDutyFrom.Value
            'dtpPermTo.Value = FromToTimeAdd.AddMinutes(Val(txtPermMinute.Text))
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

    Private Sub Header_WeekDay()
        Dim HeadDt As Date
        HeadDt = MinDt
        For Sb = 1 To 31
            grdMon.Columns("D" & Strings.Right("0" & Sb, 2)).HeaderText = Sb & vbNewLine & Strings.Left(WeekdayName(Weekday(HeadDt)), 3)
            If HeadDt > MaxDt Then
                grdMon.Columns("D" & Strings.Right("0" & Sb, 2)).Visible = False
            Else
                grdMon.Columns("D" & Strings.Right("0" & Sb, 2)).Visible = True
            End If
            HeadDt = HeadDt.AddDays(1)
        Next
        Me.Cursor = Cursors.Default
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
            If txtFindEmpl.Text.Trim <> "" Then
                QryFilter = "EName like '%" & txtFindEmpl.Text.Trim & "%'"
            End If
            If txtFindEnroll.Text.Trim <> "" Then
                'FindEnroll
                If QryFilter.Trim = "" Then
                    QryFilter = "FindEnroll like '%" & txtFindEnroll.Text.Trim & "%'"
                Else
                    QryFilter = QryFilter & " AND FindEnroll like '%" & txtFindEnroll.Text.Trim & "%'"
                End If
            End If
            'BRANCH FILTER
            If txtFindBranch.Text.Trim <> "ALL" Then
                If QryFilter.Trim = "" Then
                    QryFilter = "BranName = '" & txtFindBranch.Text.Trim & "'"
                Else
                    QryFilter = QryFilter & " AND BranName = '" & txtFindBranch.Text.Trim & "'"
                End If
            End If
            'DEPARTMENT FILTER
            If txtFindDept.Text.Trim <> "ALL" Then
                If QryFilter.Trim = "" Then
                    QryFilter = "Dept = '" & txtFindDept.Text.Trim & "'"
                Else
                    QryFilter = QryFilter & " AND Dept = '" & txtFindDept.Text.Trim & "'"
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

    Private Sub txtEmpl_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtFindEmpl.TextChanged, txtFindEnroll.TextChanged
        If Mode = "MOD" Or Mode = "ADD" Then
            Call PlanRow_Filter()
        End If
    End Sub

    Private Sub txtYear_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtYear.TextChanged, txtMonth.TextChanged
        If grdYearMonth.Visible Then
            If Mode = "MOD" Then
                If txtMonth.Text.Trim = "" And txtYear.Text.Trim = "" Then
                    TbYearMonDetl.DefaultView.RowFilter = Nothing
                ElseIf txtMonth.Text.Trim = "" And txtYear.Text.Trim <> "" Then
                    TbYearMonDetl.DefaultView.RowFilter = "YmYear like '%" & txtYear.Text & "%' "
                ElseIf txtMonth.Text.Trim <> "" And txtYear.Text.Trim = "" Then
                    TbYearMonDetl.DefaultView.RowFilter = "YmMonth like '%" & txtMonth.Text & "%' "
                Else
                    TbYearMonDetl.DefaultView.RowFilter = "YmYear like '%" & txtYear.Text & "%' AND YmMonth like '%" & txtMonth.Text & "%' "
                End If
            End If
        End If
    End Sub

    Private Sub grdMonthYear_CellMouseDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellMouseEventArgs) Handles grdYearMonth.CellMouseDoubleClick
        If Mode = "MOD" Then
            If grdYearMonth.CurrentCell.RowIndex <= -1 Then Exit Sub
            grdYearMonth.Visible = False
            CurYear = grdYearMonth.CurrentRow.Cells("YmYear").Value
            YrMonName = grdYearMonth.CurrentRow.Cells("YmMonth").Value
            CurMon = grdYearMonth.CurrentRow.Cells("YmMonNo").Value
            CurMon = Strings.Right("0" & CurMon.Trim, 2)
            txtYear.Text = CurYear
            txtMonth.Text = YrMonName
            txtYear.ReadOnly = False
            txtMonth.ReadOnly = False
            Me.Cursor = Cursors.WaitCursor
            Me.Refresh()
            Call EmpFill()
            txtFindEmpl.ReadOnly = False
            txtFindEnroll.ReadOnly = False
            Call Header_WeekDay()
            Me.Cursor = Cursors.Default
            txtFindEnroll.Focus()
        End If
    End Sub

    Private Sub grdYearMonth_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles grdYearMonth.KeyDown
        If Mode = "MOD" Then
            If e.KeyCode = Keys.Enter Then
                If grdYearMonth.CurrentCell.RowIndex <= -1 Then Exit Sub
                grdYearMonth.Visible = False
                CurYear = grdYearMonth.CurrentRow.Cells("YmYear").Value
                YrMonName = grdYearMonth.CurrentRow.Cells("YmMonth").Value
                CurMon = grdYearMonth.CurrentRow.Cells("YmMonNo").Value
                CurMon = Strings.Right("0" & CurMon.Trim, 2)
                txtYear.Text = CurYear
                txtMonth.Text = YrMonName
                txtYear.ReadOnly = False
                txtMonth.ReadOnly = False
                Me.Cursor = Cursors.WaitCursor
                Me.Refresh()
                Call EmpFill()
                txtFindEmpl.ReadOnly = False
                txtFindEnroll.ReadOnly = False
                Call Header_WeekDay()
                Me.Cursor = Cursors.Default
                txtFindEnroll.Focus()
            End If
        End If
    End Sub
End Class
