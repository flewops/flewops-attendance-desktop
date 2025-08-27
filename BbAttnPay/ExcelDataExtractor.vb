Imports System.IO
Imports System.Random
Imports Excel = Microsoft.Office.Interop.Excel


Public Class ExcelDataExtractor
    Dim FrDate, ToDate As Date
    Dim OutputPath As String
    Dim InPunch As Boolean
    Dim EmpCd As String
    Dim InPunData, OutPunData As String
    Dim RandomClass As New System.Random()
    Dim RandomNumber As Integer
    Dim DeptNm As String
    Dim RowNo, SCnt, DiffMin As Integer
    Dim ShiftTime As Date



    Private Sub DataExtractor_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.MdiParent = MDI
        dtpCurrent.Value = Now
        txtPath.ReadOnly = True
        OutputPath = "E:\EXPORT_EXCEL"
        txtPath.Text = OutputPath
    End Sub


    Private Sub BrnExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BrnExit.Click
        Me.Close()
    End Sub

    Private Sub BtnDownload_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnLateIn.Click
        Dim sSampleFolder As String
        Dim oExcel As Object
        Dim oBook As Object
        Dim oSheet As Object

        DeptNm = ""
        sSampleFolder = txtPath.Text & "\LateArrival_" & Format(dtpCurrent.Value, "yyyyMMdd") & ".xlsx"
        RandomNumber = RandomClass.Next()
        'Start a new workbook in Excel.
        oExcel = CreateObject("Excel.Application")
        oBook = oExcel.Workbooks.Add
        'Add data to cells of the first worksheet in the new workbook.
        oSheet = oBook.Worksheets(1)
        oSheet.Range("A1").Value = "LATE MAIL REPORT"
        oSheet.Range("A1:I1").MergeCells = True
        oSheet.Range("A1").Font.Bold = True
        oSheet.Range("A1").VerticalAlignment = Excel.Constants.xlCenter ' -4108
        RowNo = 1
        SCnt = 0
        gsSql = "Delete BbAtten..PrRepoDate "
        LineDeleteAdapeter(gsSql)
        gsSql = "insert into BbAtten..PrRepoDate values('" & Format(dtpCurrent.Value, "yyyy/MM/dd") & "', '" & Format(dtpCurrent.Value, "yyyy/MM/dd") & "', 0,0,0,0)"
        LineInsertAdapeter(gsSql)
        'gsSql = "select a.*, b.cempname, b.cTickNo, c.cdeptname, d.cInTime, e.cStTime, e.cAlice from BbAtten..PrDlyAttn a, BbPAGen..PrEmpMas b, " _
        '        & "BbPAGen..PrDeptMas c, BbAtten..PrInOutPun d, BbAtten..PrShiftMas e where a.lAttDate = '" & Format(dtpCurrent.Value, "yyyy/MM/dd") _
        '        & "' AND (a.nLtIn > 0 or nPermMin > 0) AND b.cempcode = a.cEmpCode AND c.cDeptCode = b.cDeptCode AND d.cEmpCode = a.cEmpCode AND " _
        '        & "d.lAttDate = a.lAttDate AND d.nDayPun = 1 AND e.cShift = d.cSfCode order by c.cdeptname, b.cTickNo "
        gsSql = "exec BbAtten..sp_TAt_EmpPrs"
        Dim gDsLtIn As New DataSet
        DataSet_Filling(gDsLtIn, gsSql)
        For Each DtRw As DataRow In gDsLtIn.Tables(0).Rows
            If DtRw("cStatus") <> "A" Then
                DiffMin = DateDiff(DateInterval.Minute, DtRw("lSfStart"), DtRw("lPunTime"))
                If DiffMin > 0 Then
                    If DeptNm.Trim <> DtRw("cdeptname").ToString.Trim Then
                        DeptNm = DtRw("cdeptname").ToString.Trim
                        RowNo += 2
                        SCnt = 0
                        oSheet.Range("A" & RowNo).Value = DtRw("cdeptname")
                        oSheet.Range("A" & RowNo & ":I" & RowNo).MergeCells = True
                        oSheet.Range("A" & RowNo).Font.Bold = True
                        oSheet.Range("A" & RowNo).VerticalAlignment = Excel.Constants.xlCenter ' -4108

                        RowNo += 1
                        oSheet.Range("A" & RowNo).Value = "S.NO"
                        oSheet.Range("B" & RowNo).Value = "T.K.NO"
                        oSheet.Range("C" & RowNo).Value = "NAME"
                        oSheet.Range("D" & RowNo).Value = "SIFT"
                        oSheet.Range("E" & RowNo).Value = "IN TIME"
                        oSheet.Range("F" & RowNo).Value = "LATE HRS"
                        oSheet.Range("G" & RowNo).Value = "DEPARTMENT"
                        oSheet.Range("H" & RowNo).Value = "REMARKS"
                        oSheet.Range("A" & RowNo & ":I" & RowNo).Font.Bold = True
                    End If
                    RowNo += 1
                    SCnt += 1
                    oSheet.Range("A" & RowNo).Value = SCnt
                    oSheet.Range("B" & RowNo).Value = DtRw("cTickNo")
                    oSheet.Range("C" & RowNo).Value = DtRw("cempname")
                    oSheet.Range("D" & RowNo).Value = DtRw("cAlice") & " (" & Format(DtRw("lSfStart"), "HH:mm") & ")"
                    oSheet.Range("E" & RowNo).Value = Format(DtRw("lPunTime"), "HH:mm")
                    oSheet.Range("F" & RowNo).Value = Format(MinuteConvertHour(DiffMin), "#0.00")
                    oSheet.Range("G" & RowNo).Value = DtRw("cdeptname")
                    oSheet.Range("H" & RowNo).Value = ""
                    'If DtRw("nPermMin") > 0 Then
                    '    oSheet.Range("H" & RowNo).Value = "PERMISSION :" & DtRw("nPermMin")
                    '    oSheet.Range("F" & RowNo).Value = Format(MinuteConvertHour(DtRw("nLtIn")), "#0.00")
                    '    ShiftTime = CDate(Format(dtpCurrent.Value, "yyyy/MM/dd") & " " & DtRw("cStTime"))
                    '    DiffMin = DateDiff(DateInterval.Minute, ShiftTime, DtRw("cInTime"))
                    '    oSheet.Range("F" & RowNo).Value = Format(DiffMin, "#0.00")
                    'Else
                    '    oSheet.Range("F" & RowNo).Value = Format(MinuteConvertHour(DtRw("nLtIn")), "#0.00")
                    '    oSheet.Range("H" & RowNo).Value = ""
                    'End If
                End If


            End If
        Next
        oSheet.Range("A1:I" & RowNo + 1).EntireColumn.AutoFit()
        'try
        '    oSheet.Protect(Password:=RandomNumber)
        'Catch ex As Exception

        'End Try

        oBook.SaveAs(sSampleFolder)
        oSheet = Nothing
        oBook = Nothing
        oExcel.Quit()
        oExcel = Nothing
        GC.Collect()
        MessageBox.Show("Export Completed...")
        txtPath.Text = OutputPath
    End Sub

    Private Sub BtnPath_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles BtnPath.Click
        FolderBrowserDialog1.ShowDialog()
        If FolderBrowserDialog1.SelectedPath <> "" Then
            txtPath.Text = FolderBrowserDialog1.SelectedPath
        End If
    End Sub


    Private Sub btnOnDuty_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnOnDuty.Click
        Dim sSampleFolder As String
        Dim oExcel As Object
        Dim oBook As Object
        Dim oSheet As Object

        DeptNm = ""
        sSampleFolder = txtPath.Text & "\OnDuty_" & Format(dtpCurrent.Value, "yyyyMMdd") & ".xlsx"
        RandomNumber = RandomClass.Next()
        'Start a new workbook in Excel.
        oExcel = CreateObject("Excel.Application")
        oBook = oExcel.Workbooks.Add
        'Add data to cells of the first worksheet in the new workbook.
        oSheet = oBook.Worksheets(1)
        oSheet.Range("A1").Value = "ON DUTY REPORT"
        oSheet.Range("A1:I1").MergeCells = True
        oSheet.Range("A1").Font.Bold = True
        oSheet.Range("A1").VerticalAlignment = Excel.Constants.xlCenter ' -4108
        RowNo = 1
        SCnt = 0
        gsSql = "Delete BbAtten..PrRepoDate "
        LineDeleteAdapeter(gsSql)
        gsSql = "insert into BbAtten..PrRepoDate values('" & Format(dtpCurrent.Value, "yyyy/MM/dd") & "', '" & Format(dtpCurrent.Value, "yyyy/MM/dd") & "', 0,0,0,0)"
        LineInsertAdapeter(gsSql)
        gsSql = "exec BbAtten..sp_TAt_EmpPrs"
        Dim gDsLtIn As New DataSet
        DataSet_Filling(gDsLtIn, gsSql)
        For Each DtRw As DataRow In gDsLtIn.Tables(0).Rows
            If DtRw("cStatus") = "O" Then
                If DeptNm.Trim <> DtRw("cdeptname").ToString.Trim Then
                    DeptNm = DtRw("cdeptname").ToString.Trim
                    RowNo += 2
                    SCnt = 0
                    oSheet.Range("A" & RowNo).Value = DtRw("cdeptname")
                    oSheet.Range("A" & RowNo & ":I" & RowNo).MergeCells = True
                    oSheet.Range("A" & RowNo).Font.Bold = True
                    oSheet.Range("A" & RowNo).VerticalAlignment = Excel.Constants.xlCenter ' -4108

                    RowNo += 1
                    oSheet.Range("A" & RowNo).Value = "S.NO"
                    oSheet.Range("B" & RowNo).Value = "T.K.NO"
                    oSheet.Range("C" & RowNo).Value = "NAME"
                    oSheet.Range("D" & RowNo).Value = "SIFT"
                    oSheet.Range("E" & RowNo).Value = "DEPARTMENT"
                    oSheet.Range("F" & RowNo).Value = "IN TIME"
                    oSheet.Range("G" & RowNo).Value = "OUT TIME"
                    oSheet.Range("H" & RowNo).Value = "TOTAL HRS"
                    oSheet.Range("I" & RowNo).Value = "PLACE OF ON DUTY"
                    oSheet.Range("A" & RowNo & ":I" & RowNo).Font.Bold = True
                End If
                RowNo += 1
                SCnt += 1
                oSheet.Range("A" & RowNo).Value = SCnt
                oSheet.Range("B" & RowNo).Value = DtRw("cTickNo")
                oSheet.Range("C" & RowNo).Value = DtRw("cempname")
                oSheet.Range("D" & RowNo).Value = DtRw("cAlice") & " (" & Strings.Left(DtRw("lSfStart"), 5) & ")"
                oSheet.Range("E" & RowNo).Value = DtRw("cdeptname")
                oSheet.Range("F" & RowNo).Value = ""
                oSheet.Range("G" & RowNo).Value = ""
                oSheet.Range("H" & RowNo).Value = ""
                oSheet.Range("I" & RowNo).Value = ""
            End If

        Next
        oSheet.Range("A1:I" & RowNo + 1).EntireColumn.AutoFit()
        'try
        '    oSheet.Protect(Password:=RandomNumber)
        'Catch ex As Exception

        'End Try

        oBook.SaveAs(sSampleFolder)
        oSheet = Nothing
        oBook = Nothing
        oExcel.Quit()
        oExcel = Nothing
        GC.Collect()
        MessageBox.Show("Export Completed...")
        txtPath.Text = OutputPath
    End Sub

    Private Sub btnStaffLeave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnStaffLeave.Click
        Dim sSampleFolder As String
        Dim oExcel As Object
        Dim oBook As Object
        Dim oSheet As Object

        DeptNm = ""
        sSampleFolder = txtPath.Text & "\StaffLeave_" & Format(dtpCurrent.Value, "yyyyMMdd") & ".xlsx"
        RandomNumber = RandomClass.Next()
        'Start a new workbook in Excel.
        oExcel = CreateObject("Excel.Application")
        oBook = oExcel.Workbooks.Add
        'Add data to cells of the first worksheet in the new workbook.
        oSheet = oBook.Worksheets(1)
        oSheet.Range("A1").Value = "STAFF LEAVE REPORT"
        oSheet.Range("A1:I1").MergeCells = True
        oSheet.Range("A1").Font.Bold = True
        oSheet.Range("A1").VerticalAlignment = Excel.Constants.xlCenter ' -4108
        RowNo = 2
        SCnt = 0
        oSheet.Range("A" & RowNo).Value = "S.NO"
        oSheet.Range("B" & RowNo).Value = "T.K.NO"
        oSheet.Range("C" & RowNo).Value = "NAME"
        oSheet.Range("D" & RowNo).Value = "DEPARTMENT"
        oSheet.Range("E" & RowNo).Value = "LEAVE APPLIED"
        oSheet.Range("F" & RowNo).Value = "LEAVE INFORMED THROUGH PHONE"
        oSheet.Range("G" & RowNo).Value = "NO INFORMATION"
        oSheet.Range("H" & RowNo).Value = "REMARKS"
        oSheet.Range("I" & RowNo).Value = "SHIFT TIME"
        oSheet.Range("A" & RowNo & ":I" & RowNo).Font.Bold = True
        gsSql = "Delete BbAtten..PrRepoDate "
        LineDeleteAdapeter(gsSql)
        gsSql = "insert into BbAtten..PrRepoDate values('" & Format(dtpCurrent.Value, "yyyy/MM/dd") & "', '" & Format(dtpCurrent.Value, "yyyy/MM/dd") & "', 0,0,0,0)"
        LineInsertAdapeter(gsSql)
        'LEAVE APPLIED
        gsSql = "exec BbAtten..sp_TAt_EmpPrs"
        Dim gDsLtIn As New DataSet
        DataSet_Filling(gDsLtIn, gsSql)
        For Each DtRw As DataRow In gDsLtIn.Tables(0).Rows
            If DtRw("cCadre") = "S" Then
                If DtRw("cStatus") = "A" Or DtRw("cStatus") = "L" Then
                    RowNo += 1
                    SCnt += 1
                    oSheet.Range("A" & RowNo).Value = SCnt
                    oSheet.Range("B" & RowNo).Value = DtRw("cTickNo")
                    oSheet.Range("C" & RowNo).Value = DtRw("cempname")
                    oSheet.Range("D" & RowNo).Value = DtRw("cdeptname")
                    oSheet.Range("E" & RowNo).Value = ""
                    'If DtRw("cLeavDay") = "T" Then
                    '    oSheet.Range("E" & RowNo).Value = "FULL DAY"
                    'ElseIf DtRw("cLeavDay") = "F" Then
                    '    oSheet.Range("E" & RowNo).Value = "FIRST HALF"
                    'Else
                    '    oSheet.Range("E" & RowNo).Value = "SECOND HALF"
                    'End If
                    oSheet.Range("F" & RowNo).Value = ""
                    oSheet.Range("G" & RowNo).Value = ""
                    oSheet.Range("H" & RowNo).Value = ""
                    oSheet.Range("I" & RowNo).Value = Format(DtRw("lSfStart"), "HH:mm")
                End If
            End If
        Next
        ''ABSENT
        'gsSql = "exec BbAtten..sp_TDt_Absent"
        'Dim gDsAbs As New DataSet
        'DataSet_Filling(gDsAbs, gsSql)
        'For Each DtRw As DataRow In gDsAbs.Tables(0).Rows
        '    If DtRw("cCadre") = "S" Then
        '        RowNo += 1
        '        SCnt += 1
        '        oSheet.Range("A" & RowNo).Value = SCnt
        '        oSheet.Range("B" & RowNo).Value = DtRw("cTickNo")
        '        oSheet.Range("C" & RowNo).Value = DtRw("cempname")
        '        oSheet.Range("D" & RowNo).Value = DtRw("cdeptname")
        '        oSheet.Range("E" & RowNo).Value = ""
        '        oSheet.Range("F" & RowNo).Value = ""
        '        oSheet.Range("G" & RowNo).Value = ""
        '        oSheet.Range("H" & RowNo).Value = ""
        '    End If
        'Next

        oSheet.Range("A1:I" & RowNo + 1).EntireColumn.AutoFit()
        'try
        '    oSheet.Protect(Password:=RandomNumber)
        'Catch ex As Exception

        'End Try

        oBook.SaveAs(sSampleFolder)
        oSheet = Nothing
        oBook = Nothing
        oExcel.Quit()
        oExcel = Nothing
        GC.Collect()
        MessageBox.Show("Export Completed...")
        txtPath.Text = OutputPath
    End Sub

    Private Sub btnWorkerLeave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnWorkerLeave.Click
        Dim sSampleFolder As String
        Dim oExcel As Object
        Dim oBook As Object
        Dim oSheet As Object

        DeptNm = ""
        sSampleFolder = txtPath.Text & "\WorkerLeave_" & Format(dtpCurrent.Value, "yyyyMMdd") & ".xlsx"
        RandomNumber = RandomClass.Next()
        'Start a new workbook in Excel.
        oExcel = CreateObject("Excel.Application")
        oBook = oExcel.Workbooks.Add
        'Add data to cells of the first worksheet in the new workbook.
        oSheet = oBook.Worksheets(1)
        oSheet.Range("A1").Value = "WORKER LEAVE REPORT"
        oSheet.Range("A1:I1").MergeCells = True
        oSheet.Range("A1").Font.Bold = True
        oSheet.Range("A1").VerticalAlignment = Excel.Constants.xlCenter ' -4108
        RowNo = 2
        SCnt = 0
        oSheet.Range("A" & RowNo).Value = "S.NO"
        oSheet.Range("B" & RowNo).Value = "T.K.NO"
        oSheet.Range("C" & RowNo).Value = "NAME"
        oSheet.Range("D" & RowNo).Value = "DEPARTMENT"
        oSheet.Range("E" & RowNo).Value = "LEAVE APPLIED"
        oSheet.Range("F" & RowNo).Value = "LEAVE INFORMED THROUGH PHONE"
        oSheet.Range("G" & RowNo).Value = "NO INFORMATION"
        oSheet.Range("H" & RowNo).Value = "REMARKS"
        oSheet.Range("I" & RowNo).Value = "SHIFT TIME"
        oSheet.Range("A" & RowNo & ":I" & RowNo).Font.Bold = True
        gsSql = "Delete BbAtten..PrRepoDate "
        LineDeleteAdapeter(gsSql)
        gsSql = "insert into BbAtten..PrRepoDate values('" & Format(dtpCurrent.Value, "yyyy/MM/dd") & "', '" & Format(dtpCurrent.Value, "yyyy/MM/dd") & "', 0,0,0,0)"
        LineInsertAdapeter(gsSql)
        gsSql = "exec BbAtten..sp_TAt_EmpPrs"
        Dim gDsLtIn As New DataSet
        DataSet_Filling(gDsLtIn, gsSql)
        For Each DtRw As DataRow In gDsLtIn.Tables(0).Rows
            If DtRw("cCadre") <> "S" Then
                If DtRw("cStatus") = "A" Or DtRw("cStatus") = "L" Then
                    RowNo += 1
                    SCnt += 1
                    oSheet.Range("A" & RowNo).Value = SCnt
                    oSheet.Range("B" & RowNo).Value = DtRw("cTickNo")
                    oSheet.Range("C" & RowNo).Value = DtRw("cempname")
                    oSheet.Range("D" & RowNo).Value = DtRw("cdeptname")
                    oSheet.Range("E" & RowNo).Value = ""
                    'If DtRw("cLeavDay") = "T" Then
                    '    oSheet.Range("E" & RowNo).Value = "FULL DAY"
                    'ElseIf DtRw("cLeavDay") = "F" Then
                    '    oSheet.Range("E" & RowNo).Value = "FIRST HALF"
                    'Else
                    '    oSheet.Range("E" & RowNo).Value = "SECOND HALF"
                    'End If
                    oSheet.Range("F" & RowNo).Value = ""
                    oSheet.Range("G" & RowNo).Value = ""
                    oSheet.Range("H" & RowNo).Value = ""
                    oSheet.Range("I" & RowNo).Value = Format(DtRw("lSfStart"), "HH:mm")
                End If
            End If
        Next
        ''ABSENT
        'gsSql = "exec BbAtten..sp_TDt_Absent"
        'Dim gDsAbs As New DataSet
        'DataSet_Filling(gDsAbs, gsSql)
        'For Each DtRw As DataRow In gDsAbs.Tables(0).Rows
        '    If DtRw("cCadre") <> "S" Then
        '        RowNo += 1
        '        SCnt += 1
        '        oSheet.Range("A" & RowNo).Value = SCnt
        '        oSheet.Range("B" & RowNo).Value = DtRw("cTickNo")
        '        oSheet.Range("C" & RowNo).Value = DtRw("cempname")
        '        oSheet.Range("D" & RowNo).Value = DtRw("cdeptname")
        '        oSheet.Range("E" & RowNo).Value = ""
        '        oSheet.Range("F" & RowNo).Value = ""
        '        oSheet.Range("G" & RowNo).Value = ""
        '        oSheet.Range("H" & RowNo).Value = ""
        '    End If
        'Next
        oSheet.Range("A1:I" & RowNo + 1).EntireColumn.AutoFit()
        'try
        '    oSheet.Protect(Password:=RandomNumber)
        'Catch ex As Exception

        'End Try

        oBook.SaveAs(sSampleFolder)
        oSheet = Nothing
        oBook = Nothing
        oExcel.Quit()
        oExcel = Nothing
        GC.Collect()
        MessageBox.Show("Export Completed...")
        txtPath.Text = OutputPath
    End Sub

    Private Sub btnOverAll_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnOverAll.Click
        Dim sSampleFolder As String
        Dim oExcel As Object
        Dim oBook As Object
        Dim oSheet As Object

        DeptNm = ""
        sSampleFolder = txtPath.Text & "\OverAll_" & Format(dtpCurrent.Value, "yyyyMMdd") & ".xlsx"
        RandomNumber = RandomClass.Next()
        'Start a new workbook in Excel.
        oExcel = CreateObject("Excel.Application")
        oBook = oExcel.Workbooks.Add
        'Add data to cells of the first worksheet in the new workbook.
        oSheet = oBook.Worksheets(1)
        oSheet.Range("A1").Value = "OVERALL  STRENGTH  DETAILS AS ON " & Format(dtpCurrent.Value, "dd/MM/yyyy")
        oSheet.Range("A1:I1").MergeCells = True
        oSheet.Range("A1").Font.Bold = True
        oSheet.Range("A1").VerticalAlignment = Excel.Constants.xlCenter ' -4108
        RowNo = 2
        SCnt = 0
        oSheet.Range("A" & RowNo).Value = "CATEGORY"
        oSheet.Range("B" & RowNo).Value = "DEPARTMENT"
        oSheet.Range("C" & RowNo).Value = "CADRE"
        oSheet.Range("D" & RowNo).Value = "GENDER"
        oSheet.Range("E" & RowNo).Value = "PRESENT"
        oSheet.Range("A" & RowNo & ":I" & RowNo).Font.Bold = True
        gsSql = "Delete BbAtten..PrRepoDate "
        LineDeleteAdapeter(gsSql)
        gsSql = "insert into BbAtten..PrRepoDate values('" & Format(dtpCurrent.Value, "yyyy/MM/dd") & "', '" & Format(dtpCurrent.Value, "yyyy/MM/dd") & "', 0,0,0,0)"
        LineInsertAdapeter(gsSql)
        'LEAVE APPLIED
        gsSql = "exec BbAtten..sp_TAt_EmpPrs_OverAll"
        Dim gDsLtIn As New DataSet
        DataSet_Filling(gDsLtIn, gsSql)
        For Each DtRw As DataRow In gDsLtIn.Tables(0).Rows
            RowNo += 1
            SCnt += 1
            oSheet.Range("A" & RowNo).Value = DtRw("ccatgname")
            oSheet.Range("B" & RowNo).Value = DtRw("cDeptName")
            oSheet.Range("C" & RowNo).Value = IIf(DtRw("cCadre").ToString.ToUpper.Trim = "S", "STAFF", "WORKER")
            oSheet.Range("D" & RowNo).Value = IIf(DtRw("csex").ToString.ToUpper.Trim = "F", "FEMALE", "MALE")
            oSheet.Range("E" & RowNo).Value = DtRw("nTotNum")
        Next
        oSheet.Range("A1:I" & RowNo + 1).EntireColumn.AutoFit()
        oBook.SaveAs(sSampleFolder)
        oSheet = Nothing
        oBook = Nothing
        oExcel.Quit()
        oExcel = Nothing
        GC.Collect()
        MessageBox.Show("Export Completed...")
        txtPath.Text = OutputPath
    End Sub
End Class
