Imports System.IO
Imports System
Imports System.Configuration
Imports System.Web
Imports System.Data
Imports System.Data.SqlClient
'Imports Microsoft.Office.Interop

Module GenDotNet
    Public DivCode As String
    Public gsSql As String
    Public gDbConnection As New SqlConnection
    Public sUserId As String
    Public sUserPwd As String
    Public sServerName As String
    Public sDatabaseName As String
    Public sUnitName As String
    Public Mode As String
    Public tmpMode As String
    Public gdProcessDate As Date
    Public gsFinyear As String
    Public glbMonth(12, 2) As String
    Public glbAttn(23, 2) As String
    Public glbWeek(7) As String
    Public SingleUser As Boolean
    Public ExportMenu As String


    Public Function Next_Code(ByVal MaxCode As String, ByVal NoOfCharacters As Integer) As String
        Dim Tmp_Tmp, Chr_Chr As String
        Dim Count_Count As Integer
        Dim Flg_Flg As Boolean
        If NoOfCharacters <= 0 Then
            Next_Code = ""
            Exit Function
        End If
        'FIRST TIME CODE GENERATE
        If Trim(MaxCode) = "" Then
            Next_Code = Strings.Right("AAAAAAAAAAAAAAAAAAAA", NoOfCharacters)
            Exit Function
        End If

        MaxCode = UCase(MaxCode)
        Tmp_Tmp = ""
        For Count_Count = 1 To Strings.Len(MaxCode)
            If Asc(Mid$(MaxCode, Count_Count, 1)) >= 65 And Asc(Mid$(MaxCode, Count_Count, 1)) <= 90 Then 'CAPITAL LETTERS STOCK
                Tmp_Tmp = Tmp_Tmp & Mid$(MaxCode, Count_Count, 1)
            End If
        Next

        If Strings.Len(Tmp_Tmp) < NoOfCharacters Then
            Tmp_Tmp = Tmp_Tmp & Strings.Left("AAAAAAAAAAAAAAAAAAAA", NoOfCharacters - Strings.Len(Tmp_Tmp))
            Next_Code = Tmp_Tmp
            Exit Function
        End If

        MaxCode = Strings.Left(Tmp_Tmp, NoOfCharacters)
        Tmp_Tmp = ""
        Flg_Flg = True
        For Count_Count = Strings.Len(MaxCode) To 1 Step -1
            Chr_Chr = Mid$(MaxCode, Count_Count, 1)
            If Flg_Flg Then
                If Asc(Chr_Chr) = 90 Then
                    Flg_Flg = True
                    Chr_Chr = "A"
                Else
                    Chr_Chr = Chr(Asc(Chr_Chr) + 1)
                    Flg_Flg = False
                End If
            End If
            Tmp_Tmp = Chr_Chr & Tmp_Tmp
        Next
        Next_Code = Tmp_Tmp
    End Function


    Public Function Fun_GetString(ByVal fv_str As String, ByVal fv_reqidx As Integer, ByVal fv_sep As String) As String
        ' // PARAMETERS - 1)A STRING, 2)THE POSITION 3) DELIMETER OPTIONAL
        ' // RETURNS THE SPECIFIED WORD FROM THE SUPPLIED STRING
        ' // Default DELIMETER Is " - "

        Dim sLv_sep As String, iLv_opos As Integer ' // COMMENT
        Dim iLv_npos As Integer, sLv_str As String, iLv_curidx As Integer ' // COMMENT
        If Trim(fv_sep) = "" Then
            ' // COMMENT //
            sLv_sep = " ~ "
        Else
            ' // COMMENT //
            sLv_sep = fv_sep
        End If
        sLv_str = ""
        If Strings.Len(fv_str) = 0 Then GoTo Fun_GetStrExit

        ' // COMMENT //
        iLv_opos = 1
        iLv_curidx = 1

        If Strings.Right(fv_str, Strings.Len(sLv_sep)) <> sLv_sep Then fv_str = fv_str & sLv_sep
        ' // COMMENT //
        Do
            ' // COMMENT //
            iLv_npos = InStr(iLv_opos, fv_str, sLv_sep)
            If iLv_npos = 0 Then
                ' // COMMENT //
                sLv_str = ""
                Exit Do
            End If
            sLv_str = Trim(Mid$(fv_str, iLv_opos, (iLv_npos - iLv_opos)))
            If iLv_curidx = fv_reqidx Then
                ' // COMMENT //
                Exit Do
            End If
            iLv_curidx = iLv_curidx + 1
            iLv_opos = iLv_npos + Strings.Len(sLv_sep)
        Loop
Fun_GetStrExit:
        Fun_GetString = sLv_str

    End Function

   
    Public Sub Cbo_ItemFind(ByVal comboName As ComboBox, ByVal ItemPossition As Integer, ByVal FindItem As String)
        'coding design on 14/12/2005 by S.BAALACHANDAR
        Dim ListIndexNo As Integer
        ListIndexNo = 0
        For ListIndexNo = comboName.Items.Count - 1 To -1 Step -1
            comboName.SelectedIndex = ListIndexNo
            If ListIndexNo = -1 Then Exit For
            If Trim(Fun_GetString(comboName.Text, ItemPossition, " ~ ")) = Trim(FindItem) Then Exit For
        Next
    End Sub


    Public Function Numeric_Only(ByVal NmOy As String) As String
        If Not (NmOy > "/" And NmOy < ":" Or NmOy = Chr(8) Or NmOy = Chr(13)) Then
            If Not (NmOy = "," Or NmOy = " " Or NmOy = ".") Then
                Numeric_Only = ""
            Else
                Numeric_Only = NmOy
            End If
        Else
            Numeric_Only = NmOy
        End If
    End Function

    Public Sub Frm_Clear(ByVal Form_Name As Object)
        Dim oLv_control As Object
        For Each oLv_control In Form_Name.Controls
            oLv_control.Enabled = True
            If TypeOf oLv_control Is DateTimePicker Then
                On Error Resume Next
                oLv_control.CalendarForeColor = Color.Navy
                oLv_control.CalendarMonthBackground = Color.AliceBlue
                oLv_control.CalendarTitleBackColor = Color.Navy
                oLv_control.CalendarTitleForeColor = Color.AliceBlue
                oLv_control.CalendarTrailingForeColor = Color.Wheat
                oLv_control.Value = Format(Now, "dd/MM/yyyy") & " " & Format(Now, "HH:mm")
            ElseIf TypeOf oLv_control Is TextBox Then
                oLv_control.Text = ""
                oLv_control.Backcolor = Color.White
                oLv_control.Forecolor = Color.Black
            ElseIf TypeOf oLv_control Is CheckBox Then
                oLv_control.checked = False
                oLv_control.Forecolor = Color.Black
            ElseIf TypeOf oLv_control Is Label Then
                If oLv_control.Name.ToString.ToLower = "lbl" Then
                    oLv_control.Forecolor = Color.Maroon
                Else
                    oLv_control.Forecolor = Color.Black
                End If

            ElseIf TypeOf oLv_control Is RadioButton Then
                oLv_control.checked = False
                oLv_control.Forecolor = Color.Black
            ElseIf TypeOf oLv_control Is ComboBox Then
                On Error Resume Next
                oLv_control.SelectedIndex = -1
                oLv_control.Text = ""
                oLv_control.Backcolor = Color.White
                oLv_control.Forecolor = Color.Black
            ElseIf TypeOf oLv_control Is RichTextBox Then
                oLv_control.Text = ""
            ElseIf TypeOf oLv_control Is ListBox Then
                'oLv_control.BackColor = -2147483624
            ElseIf TypeOf oLv_control Is CheckedListBox Then
                oLv_control.items.clear()
            ElseIf TypeOf oLv_control Is Panel Then
                oLv_control.Backcolor = Color.Wheat
                Frm_Clear(oLv_control)
            ElseIf TypeOf oLv_control Is SplitContainer Then
                Frm_Clear(oLv_control)
            ElseIf TypeOf oLv_control Is TabControl Then
                Frm_Clear(oLv_control)
            ElseIf TypeOf oLv_control Is SplitterPanel Then
                Frm_Clear(oLv_control)
            ElseIf TypeOf oLv_control Is GroupBox Then
                Frm_Clear(oLv_control)
            ElseIf TypeOf oLv_control Is DataGridView Then
                oLv_control.BackgroundColor = Color.Wheat
                oLv_control.ColumnHeadersDefaultCellStyle.BackColor = Color.BurlyWood
                oLv_control.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
                oLv_control.DefaultCellStyle.ForeColor = Color.Black
                oLv_control.DefaultCellStyle.BackColor = Color.White
                oLv_control.DefaultCellStyle.SelectionBackColor = Color.Black
                oLv_control.DefaultCellStyle.SelectionForeColor = Color.White
                oLv_control.RowsDefaultCellStyle.ForeColor = Color.Black
                oLv_control.RowsDefaultCellStyle.BackColor = Color.White
                oLv_control.RowsDefaultCellStyle.SelectionBackColor = Color.Peru
                oLv_control.RowsDefaultCellStyle.SelectionForeColor = Color.White
                oLv_control.AlternatingRowsDefaultCellStyle.BackColor = Color.Wheat
                oLv_control.AlternatingRowsDefaultCellStyle.ForeColor = Color.Black
            End If
        Next oLv_control
    End Sub

    Public Sub Mdi_ToolBar_Ctrl(ByVal NewRec As Boolean, ByVal ModifyRec As Boolean, ByVal DeleteRec As Boolean, ByVal PlusRec As Boolean, ByVal MinusRec As Boolean, ByVal SaveRec As Boolean, ByVal ResetRec As Boolean, ByVal FindRec As Boolean, ByVal FirstRec As Boolean, ByVal PrevRec As Boolean, ByVal NextRec As Boolean, ByVal LastRec As Boolean)
        MDI.ToolStrip.Items(0).Enabled = NewRec
        MDI.ToolStrip.Items(1).Enabled = ModifyRec
        MDI.ToolStrip.Items(2).Enabled = DeleteRec
        MDI.ToolStrip.Items(4).Enabled = PlusRec
        MDI.ToolStrip.Items(5).Enabled = MinusRec
        MDI.ToolStrip.Items(7).Enabled = SaveRec
        MDI.ToolStrip.Items(8).Enabled = ResetRec
        MDI.ToolStrip.Items(10).Enabled = FindRec
        MDI.ToolStrip.Items(11).Enabled = FirstRec
        MDI.ToolStrip.Items(12).Enabled = PrevRec
        MDI.ToolStrip.Items(13).Enabled = NextRec
        MDI.ToolStrip.Items(14).Enabled = LastRec
    End Sub

    Public Sub Panel_Clear(ByVal Panel_Name As Object)
        Dim PnlTest01, PnlLp01 As Integer
        PnlTest01 = Panel_Name.Controls.Count - 1
        For PnlLp01 = 0 To PnlTest01
            If TypeOf Panel_Name.Controls.Item(PnlLp01) Is TextBox Then
                Panel_Name.Controls.Item(PnlLp01).Enabled = True
            End If
        Next
    End Sub

    Function Num_Valid(ByVal passkeyascii As Integer) As Integer
        Dim Code As Integer
        Code = passkeyascii
        If Not (Code >= 48 And Code <= 57 Or Code = 13 Or Code = 8) Then
            Code = 0
        End If
        Num_Valid = Code
    End Function

    Public Sub MsgFlash(ByVal MsgMsg As String, ByVal Me_CalledFormName As Object)
        frmSplashScreen.Show()
        Call frmSplashScreen.MsgDetail(Trim(MsgMsg), Me_CalledFormName)
    End Sub

    Public Sub glblMonth()
        glbMonth(1, 1) = "01"
        glbMonth(2, 1) = "02"
        glbMonth(3, 1) = "03"
        glbMonth(4, 1) = "04"
        glbMonth(5, 1) = "05"
        glbMonth(6, 1) = "06"
        glbMonth(7, 1) = "07"
        glbMonth(8, 1) = "08"
        glbMonth(9, 1) = "09"
        glbMonth(10, 1) = "10"
        glbMonth(11, 1) = "11"
        glbMonth(12, 1) = "12"

        glbMonth(1, 2) = "JANUARY"
        glbMonth(2, 2) = "FEBRUARY"
        glbMonth(3, 2) = "MARCH"
        glbMonth(4, 2) = "APRIL"
        glbMonth(5, 2) = "MAY"
        glbMonth(6, 2) = "JUNE"
        glbMonth(7, 2) = "JULY"
        glbMonth(8, 2) = "AUGUST"
        glbMonth(9, 2) = "SEPTEMBER"
        glbMonth(10, 2) = "OCTOBER"
        glbMonth(11, 2) = "NOVEMBER"
        glbMonth(12, 2) = "DECEMBER"
        'WEEK DAYS
        glbWeek(1) = "SUNDAY"
        glbWeek(2) = "MONDAY"
        glbWeek(3) = "TUESDAY"
        glbWeek(4) = "WEDNESDAY"
        glbWeek(5) = "THURSDAY"
        glbWeek(6) = "FRIDAY"
        glbWeek(7) = "SATURDAY"

    End Sub

    Public Function GetFileContents(ByVal FullPath As String, _
               Optional ByRef ErrInfo As String = "") As String

        Dim strContents As String
        Dim objReader As StreamReader
        Try

            objReader = New StreamReader(FullPath)
            strContents = objReader.ReadToEnd()
            objReader.Close()
            Return strContents
        Catch Ex As Exception
            ErrInfo = Ex.Message
        End Try
        Return "Err"
    End Function

    Public Function SaveTextToFile(ByVal strData As String, _
         ByVal FullPath As String, _
           Optional ByVal ErrInfo As String = "") As Boolean

        'Dim Contents As String
        Dim bAns As Boolean = False
        Dim objReader As StreamWriter
        Try
            objReader = New StreamWriter(FullPath)
            objReader.Write(strData)
            objReader.Close()
            bAns = True
        Catch Ex As Exception
            ErrInfo = Ex.Message

        End Try
        Return bAns
    End Function

    Function FirstCaps(ByVal passkeyascii As Char, ByVal txtboxName As TextBox) As Char
        'Dim LpNo As Integer
        'By Sundar
        If passkeyascii = Chr(39) Then FirstCaps = "" : Exit Function
        If txtboxName.Text = "" Then
            FirstCaps = UCase(passkeyascii)
        Else
            FirstCaps = passkeyascii
        End If
    End Function

    Public Function UC_Valid(ByVal passkeyascii As Char) As Char
        Dim LpNo As Integer
        'For converting lowercase to uppercase
        LpNo = Strings.Asc(passkeyascii)
        If LpNo = 39 Then
            UC_Valid = ""
        Else
            If (LpNo >= 97 And LpNo <= 122) Then
                UC_Valid = Chr(LpNo - 32)
            Else
                UC_Valid = Chr(LpNo)
            End If
        End If
    End Function

    Public Function LC_Valid(ByVal passkeyascii As Char) As Char
        Dim LpNo As Integer
        'For converting lowercase to uppercase
        LpNo = Strings.Asc(passkeyascii)
        If LpNo = 39 Then
            LC_Valid = ""
        Else
            If (LpNo >= 65 And LpNo <= 90) Then
                LC_Valid = Chr(LpNo + 32)
            Else
                LC_Valid = Chr(LpNo)
            End If
        End If
    End Function


    

    'Public Sub Mail_Detl(ByVal file As String, ByVal path As String, ByVal tomail As String)
    '    Try
    '        Dim oApp As Outlook._Application

    '        oApp = New Outlook.Application

    '        Dim oMsg As Outlook._MailItem

    '        oMsg = oApp.CreateItem(Outlook.OlItemType.olMailItem)

    '        oMsg.Subject = "Generating Mail in MS Outlook"

    '        oMsg.Body = " Message Body"

    '        oMsg.To = tomail

    '        'oMsg.CC = "admin@bullmachine.com"

    '        Dim sSource As String = path

    '        Dim sDisplayName As String = file

    '        Dim sBodyLen As Integer = oMsg.Body.Length

    '        Dim oAttachs As Outlook.Attachments = oMsg.Attachments

    '        Dim oAttach As Outlook.Attachment

    '        oAttach = oAttachs.Add(sSource, , sBodyLen + 1, sDisplayName)

    '        oMsg.Send()
    '    Catch ex As Exception
    '        MessageBox.Show("Error in send mail : " & ex.Message)
    '    End Try
    'End Sub

    Public Sub Grid_Focus(ByVal Grid_Name As DataGridView, ByVal Get_Obeject As Object, ByVal Top_Adjest As Integer, ByVal left_adjest As Integer)
        Get_Obeject.Visible = True
        Get_Obeject.top = (Grid_Name.Location.X + (Grid_Name.CurrentCellAddress.X / 15))
        Get_Obeject.left = Grid_Name.Location.Y + (Grid_Name.CurrentCellAddress.Y / 15)
        'Get_Obeject.Width = (Grid_Name.CellWidth / 15)
        'Get_Obeject.Height = (Grid_Name.CellHeight / 15)
        Get_Obeject.top = Get_Obeject.top + Top_Adjest
        Get_Obeject.left = Get_Obeject.left + left_adjest
        Get_Obeject.Focus()
        'MsgBox(Get_Obeject.top & "," & Get_Obeject.left)
        'MsgBox(Grid_Name.Location.X & "," & Grid_Name.Location.Y)
        'MsgBox(Grid_Name.CellTop & "," & Grid_Name.CellLeft)
        'MsgBox(Grid_Name.CellHeight & "," & Grid_Name.CellWidth)
    End Sub




    Public Function grd_Data_Duplication(ByVal GridName As DataGridView, ByVal gridColumnNumber As Integer, ByVal gridCurrentRowNumber As Integer, ByVal DataTypeNumerical_mean_giveTRUE As Boolean) As Boolean
        If GridName.Rows.Count <= 2 Then grd_Data_Duplication = False : Exit Function 'SINGLE ROW IN GRID
        Dim gridRowNumber As Integer
        Dim checkData As String
        GridName.CurrentCell = GridName.Rows(gridCurrentRowNumber).Cells(gridColumnNumber)
        If IsDBNull(GridName.CurrentCell.Value) Then
            checkData = ""
        Else
            checkData = GridName.CurrentCell.Value
        End If
        grd_Data_Duplication = False
        For gridRowNumber = 0 To GridName.Rows.Count - 1
            If gridRowNumber <> gridCurrentRowNumber Then
                'GridName.CurrentCell = GridName.Rows(I).Cells(gridColumnNumber)
                If DataTypeNumerical_mean_giveTRUE Then 'NUMERICAL DATA CHECKING
                    If Val(GridName.Rows(gridRowNumber).Cells(gridColumnNumber).Value) = Val(checkData) Then
                        grd_Data_Duplication = True
                        Exit For
                    End If
                Else        'CHARACTER DATA CHECKING
                    If Trim(GridName.Rows(gridRowNumber).Cells(gridColumnNumber).Value).ToUpper = Trim(checkData).ToUpper Then
                        grd_Data_Duplication = True
                        Exit For
                    End If
                End If
            End If
        Next
    End Function

    Public Function text_numeric_valid(ByVal txtboxName As TextBox, ByVal MODE_ADDorMOD As String, Optional ByVal MinimumValueChecking_Mean_GiveMinimumValue_Otherwise_Give_Null As Object = "", Optional ByVal MaximumValueChecking_Mean_GiveMaximumValue_Otherwise_Give_Null As Object = "", Optional ByVal MesssageForTextBoxLabelCaption As String = "Valid Data") As Boolean
        'Coding Design on 14/12/2005 by S.BAALACHANDAR
        'Attention Programmers
        If Trim(MinimumValueChecking_Mean_GiveMinimumValue_Otherwise_Give_Null) <> "" And Trim(MaximumValueChecking_Mean_GiveMaximumValue_Otherwise_Give_Null) <> "" Then
            If Val(MinimumValueChecking_Mean_GiveMinimumValue_Otherwise_Give_Null) > Val(MaximumValueChecking_Mean_GiveMaximumValue_Otherwise_Give_Null) Then
                MsgBox("Attention Programmer You Minimum Value > Maximum Value. Please Check it...")
                text_numeric_valid = False
                Exit Function
            End If
        End If
        'Function
        If txtboxName.Visible = False Or txtboxName.Enabled = False Then
            text_numeric_valid = False
        Else
            If MODE_ADDorMOD = "ADD" Or MODE_ADDorMOD = "MOD" Then
                If Trim(txtboxName.Text) = "" Then
                    MsgBox("Should Be Enter " & MesssageForTextBoxLabelCaption & " ...")
                    text_numeric_valid = True
                    Exit Function
                End If
                'MINIMUM CECKING
                If Trim(MinimumValueChecking_Mean_GiveMinimumValue_Otherwise_Give_Null) <> "" Then
                    If Val(txtboxName.Text) <= Val(MinimumValueChecking_Mean_GiveMinimumValue_Otherwise_Give_Null) Then
                        MsgBox("should be Enter " & MesssageForTextBoxLabelCaption & " > " & Val(MinimumValueChecking_Mean_GiveMinimumValue_Otherwise_Give_Null) & " ...")
                        text_numeric_valid = True
                        Exit Function
                    End If
                End If
                'MAXIMUM CHECKING
                If Trim(MaximumValueChecking_Mean_GiveMaximumValue_Otherwise_Give_Null) <> "" Then
                    If Val(txtboxName.Text) > Val(MaximumValueChecking_Mean_GiveMaximumValue_Otherwise_Give_Null) Then
                        MsgBox("should be Enter " & MesssageForTextBoxLabelCaption & " <= " & Val(MaximumValueChecking_Mean_GiveMaximumValue_Otherwise_Give_Null) & " ...")
                        text_numeric_valid = True
                        Exit Function
                    End If
                End If
                text_numeric_valid = False
            Else
                text_numeric_valid = False
            End If
        End If
    End Function

    Public Sub grd_Sort(ByVal GridName As DataGridView, ByVal SortingColumn As Integer, ByVal AssendingOrder_GiveTrue As Boolean)
        Dim FirstFirst, SecSec, ColLoop As Integer
        Dim SwapSwap As String
        For FirstFirst = 0 To GridName.Rows.Count - 2
            For SecSec = FirstFirst + 1 To GridName.Rows.Count - 1
                If AssendingOrder_GiveTrue Then     'ASSENDING ORDER
                    If Trim(GridName.Rows(FirstFirst).Cells(SortingColumn).Value) > Trim(GridName.Rows(SecSec).Cells(SortingColumn).Value) Then
                        For ColLoop = 1 To GridName.Columns.Count - 1
                            SwapSwap = Trim(GridName.Rows(FirstFirst).Cells(ColLoop).Value)
                            GridName.Rows(FirstFirst).Cells(ColLoop).Value = Trim(GridName.Rows(SecSec).Cells(ColLoop).Value)
                            GridName.Rows(SecSec).Cells(ColLoop).Value = SwapSwap
                        Next
                    End If
                Else                                'DESENDING ORDER
                    If Trim(GridName.Rows(FirstFirst).Cells(SortingColumn).Value) < Trim(GridName.Rows(SecSec).Cells(SortingColumn).Value) Then
                        For ColLoop = 1 To GridName.Columns.Count - 1
                            SwapSwap = Trim(GridName.Rows(FirstFirst).Cells(ColLoop).Value)
                            GridName.Rows(FirstFirst).Cells(ColLoop).Value = Trim(GridName.Rows(SecSec).Cells(ColLoop).Value)
                            GridName.Rows(SecSec).Cells(ColLoop).Value = SwapSwap
                        Next
                    End If
                End If
            Next
        Next
    End Sub

    Public Function TimeConvertMinute(ByVal TimeString As String) As Integer
        Dim HourHour, MinuMinu, SplitPos As Integer
        SplitPos = InStr(1, TimeString, ":", vbBinaryCompare)
        If SplitPos > 0 And HourHour >= 0 And HourHour < 24 Then
            HourHour = Strings.Left(TimeString, SplitPos - 1)
            MinuMinu = Mid(TimeString, SplitPos + 1, 2)
            TimeConvertMinute = ((HourHour * 60) + MinuMinu)
        Else
            TimeConvertMinute = 0
        End If
    End Function

    Public Function FileExists(ByVal FileName As String) As Boolean
        FileExists = (Dir(FileName, vbNormal Or vbReadOnly Or vbHidden Or vbSystem Or vbArchive) <> "")
    End Function



    Public Function MinuteConvertTime(ByVal MinuteInteger As Integer) As String
        Dim nHourHour, nMinuMinu As Integer
        nHourHour = Int(MinuteInteger / 60)
        nMinuMinu = MinuteInteger - (nHourHour * 60)
        MinuteConvertTime = Trim(Right(("00" & nHourHour), 2) & ":" & Strings.Right(("00" & nMinuMinu), 2) & ":00")
    End Function

    Public Function MinuteConvertHour(ByVal MinuteInteger As Integer) As Single
        Dim nHourHour, nMinuMinu As Single
        nHourHour = Int(MinuteInteger / 60)
        nMinuMinu = (MinuteInteger - (nHourHour * 60)) / 100
        MinuteConvertHour = nHourHour + nMinuMinu
    End Function

    Public Function HourConvertMinute(ByVal MinuteInteger As Single) As Integer
        Dim nHourMinute, nMinuteMinute As Integer
        nHourMinute = Int(MinuteInteger) * 60
        nMinuteMinute = (MinuteInteger - Int(MinuteInteger)) * 100
        HourConvertMinute = nHourMinute + nMinuteMinute
    End Function

    'Public Sub SaveEmpImage()
    '    Dim connection As SqlConnection = Nothing
    '    Try
    '        Dim img As FileUpload = CType(imgUpload, FileUpload)
    '        Dim imgByte As Byte() = Nothing
    '        If img.HasFile AndAlso Not img.PostedFile Is Nothing Then
    '            'To create a PostedFile
    '            Dim File As HttpPostedFile = imgUpload.PostedFile
    '            'Create byte Array with file len
    '            imgByte = New Byte(File.ContentLength - 1) {}
    '            'force the control to load data in array
    '            File.InputStream.Read(imgByte, 0, File.ContentLength)
    '        End If
    '        ' Insert the employee name and image into db
    '        Dim conn As String = ConfigurationManager.ConnectionStrings("EmployeeConnString").ConnectionString
    '        connection = New SqlConnection(conn)

    '        connection.Open()
    '        Dim sql As String = "INSERT INTO EmpDetails(empname,empimg) VALUES(@enm, @eimg) SELECT @@IDENTITY"
    '        Dim cmd As SqlCommand = New SqlCommand(sql, connection)
    '        cmd.Parameters.AddWithValue("@enm", txtEName.Text.Trim())
    '        cmd.Parameters.AddWithValue("@eimg", imgByte)
    '        Dim id As Integer = Convert.ToInt32(cmd.ExecuteScalar())
    '        lblResult.Text = String.Format("Employee ID is {0}", id)
    '    Catch
    '        lblResult.Text = "There was an error"
    '    Finally
    '        connection.Close()
    '    End Try
    'End Sub

    'Public Function ShowEmpImage(ByVal empno As Integer) As Stream
    '    Dim conn As String = ConfigurationManager.ConnectionStrings("EmployeeConnString").ConnectionString
    '    Dim connection As SqlConnection = New SqlConnection(conn)
    '    Dim sql As String = "SELECT empimg FROM EmpDetails WHERE empid = @ID"
    '    Dim cmd As SqlCommand = New SqlCommand(sql, connection)
    '    cmd.CommandType = CommandType.Text
    '    cmd.Parameters.AddWithValue("@ID", empno)
    '    connection.Open()
    '    Dim img As Object = cmd.ExecuteScalar()
    '    Try
    '        Return New MemoryStream(CType(img, Byte()))
    '    Catch
    '        Return Nothing
    '    Finally
    '        connection.Close()
    '    End Try
    'End Function


    Public Sub MonthYearFill()
        Dim Qry(23) As String
        Dim AtAt As Integer
        Dim TmpTmpDtDt As Date
        glbMonth(1, 1) = "01"
        glbMonth(2, 1) = "02"
        glbMonth(3, 1) = "03"
        glbMonth(4, 1) = "04"
        glbMonth(5, 1) = "05"
        glbMonth(6, 1) = "06"
        glbMonth(7, 1) = "07"
        glbMonth(8, 1) = "08"
        glbMonth(9, 1) = "09"
        glbMonth(10, 1) = "10"
        glbMonth(11, 1) = "11"
        glbMonth(12, 1) = "12"

        glbMonth(1, 2) = "JANUARY"
        glbMonth(2, 2) = "FEBRUARY"
        glbMonth(3, 2) = "MARCH"
        glbMonth(4, 2) = "APRIL"
        glbMonth(5, 2) = "MAY"
        glbMonth(6, 2) = "JUNE"
        glbMonth(7, 2) = "JULY"
        glbMonth(8, 2) = "AUGUST"
        glbMonth(9, 2) = "SEPTEMBER"
        glbMonth(10, 2) = "OCTOBER"
        glbMonth(11, 2) = "NOVEMBER"
        glbMonth(12, 2) = "DECEMBER"

        'ATTENDENCE ABBRIVATION
        glbAttn(1, 0) = 1
        glbAttn(1, 1) = "XX"
        glbAttn(1, 2) = "Full Day Present"
        glbAttn(2, 0) = 2
        glbAttn(2, 1) = "LX"
        glbAttn(2, 2) = "First Half Leave"
        glbAttn(3, 0) = 3
        glbAttn(3, 1) = "XL"
        glbAttn(3, 2) = "Second Half Leave"
        glbAttn(4, 0) = 4
        glbAttn(4, 1) = "LH"
        glbAttn(4, 2) = "Less Hours"
        glbAttn(5, 0) = 5
        glbAttn(5, 1) = "HD"
        glbAttn(5, 2) = "Half Day"
        glbAttn(6, 0) = 6
        glbAttn(6, 1) = "O"
        glbAttn(6, 2) = "Out Of Shift"
        glbAttn(7, 0) = 7
        glbAttn(7, 1) = "OD"
        glbAttn(7, 2) = "On Duty"
        glbAttn(8, 0) = 8
        glbAttn(8, 1) = "W"
        glbAttn(8, 2) = "Weekly Off"
        glbAttn(9, 0) = 9
        glbAttn(9, 1) = "H"
        glbAttn(9, 2) = "Holiday"
        glbAttn(10, 0) = 10
        glbAttn(10, 1) = "A"
        glbAttn(10, 2) = "Absent"
        glbAttn(11, 0) = 11
        glbAttn(11, 1) = "L "
        glbAttn(11, 2) = "Leave"
        glbAttn(12, 0) = 12
        glbAttn(12, 1) = "SPL"
        glbAttn(12, 2) = "Special Leave"
        glbAttn(13, 0) = 13
        glbAttn(13, 1) = "PW"
        glbAttn(13, 2) = "Present On WeekOff Day"
        glbAttn(14, 0) = 14
        glbAttn(14, 1) = "HP "
        glbAttn(14, 2) = "Holiday Present"
        glbAttn(15, 0) = 15
        glbAttn(15, 1) = "PHW"
        glbAttn(15, 2) = "Present On Holiday & WeekOff Day"
        glbAttn(16, 0) = 16
        glbAttn(16, 1) = "C"
        glbAttn(16, 2) = "COFF"
        glbAttn(17, 0) = 17
        glbAttn(17, 1) = "HC"
        glbAttn(17, 2) = "Half COFF"
        glbAttn(18, 0) = 18
        glbAttn(18, 1) = "HRC"
        glbAttn(18, 2) = "Hour Basis COFF"
        glbAttn(19, 0) = 19
        glbAttn(19, 1) = "CW"
        glbAttn(19, 2) = "Compensative Work"
        glbAttn(20, 0) = 20
        glbAttn(20, 1) = "OT"
        glbAttn(20, 2) = "Over Time Work"
        glbAttn(21, 1) = "HW"
        glbAttn(21, 2) = "Holiday & Weekly Off"
        glbAttn(22, 1) = "AL"
        glbAttn(22, 2) = "HALF ABSENT/HALF LEAVE"
        glbAttn(23, 1) = "LA"
        glbAttn(23, 2) = "HALFLEAVE/HALF ABSENT"


        Qry(1) = "insert into BbAtten..PrAttAbbr values(1,'X', 'Full Day Present')"
        Qry(2) = "insert into BbAtten..PrAttAbbr values(2,'LX', 'First Half Leave')"
        Qry(3) = "insert into BbAtten..PrAttAbbr values(3,'XL', 'Second Half Leave')"
        Qry(4) = "insert into BbAtten..PrAttAbbr values(4,'LH', 'Less Hours')"
        Qry(5) = "insert into BbAtten..PrAttAbbr values(5,'HD', 'Half Day')"
        Qry(6) = "insert into BbAtten..PrAttAbbr values(6,'O', 'Out Of Shift')"
        Qry(7) = "insert into BbAtten..PrAttAbbr values(7,'OD', 'On Duty')"
        Qry(8) = "insert into BbAtten..PrAttAbbr values(8,'W', 'Weekly Off')"
        Qry(9) = "insert into BbAtten..PrAttAbbr values(9,'H', 'Holiday')"
        Qry(10) = "insert into BbAtten..PrAttAbbr values(10,'A', 'Absent')"
        Qry(11) = "insert into BbAtten..PrAttAbbr values(11,'L', 'Leave')"
        Qry(12) = "insert into BbAtten..PrAttAbbr values(12,'SPL', 'Special Leave')"
        Qry(13) = "insert into BbAtten..PrAttAbbr values(13,'PW', 'Present On WeekOff Day')"
        Qry(14) = "insert into BbAtten..PrAttAbbr values(14,'HP', 'Holiday Present')"
        Qry(15) = "insert into BbAtten..PrAttAbbr values(15,'PHW', 'Present On Holiday & WeekOff Day')"
        Qry(16) = "insert into BbAtten..PrAttAbbr values(16,'C', 'Compensative OFF')"
        Qry(17) = "insert into BbAtten..PrAttAbbr values(17,'HC', 'Half Compensative OFF')"
        Qry(18) = "insert into BbAtten..PrAttAbbr values(18,'HRC', 'Hour Basis Compensative OFF')"
        Qry(19) = "insert into BbAtten..PrAttAbbr values(19,'CW', 'Compensative Work')"
        Qry(20) = "insert into BbAtten..PrAttAbbr values(20,'OT', 'Over Time Work')"
        Qry(21) = "insert into BbAtten..PrAttAbbr values(21,'HW', 'Holiday & Weekly Off')"
        Qry(22) = "insert into BbAtten..PrAttAbbr values(22,'AL', 'HALF ABSENT/HALF LEAVE')"
        Qry(23) = "insert into BbAtten..PrAttAbbr values(23,'LA', 'HALFLEAVE/HALF ABSENT')"
        gsSql = "select * from BbAtten..PrAttAbbr order by nAttCode "
        AtAt = 0
        Dim gDataSetMon As New DataSet
        Call DataSet_Filling(gDataSetMon, gsSql)
        For Each DtRow As DataRow In gDataSetMon.Tables(0).Rows
            Qry(DtRow("nAttCode")) = ""
        Next
        For AtAt = 1 To 23
            If Trim(Qry(AtAt)) <> "" Then
                LineInsertAdapeter(Qry(AtAt))
            End If
        Next

        'REAL DATE UPDATE
        Dim YearDaysCount As Integer
        Dim RlDay As Integer
        YearDaysCount = 365
        If IsDate((Year(gdProcessDate) & "/02/29")) Then
            YearDaysCount = 366
        End If
        gsSql = "select lActDate from BbAtten..PrReal where year(lActDate) = '" & Year(gdProcessDate) & "' order by lActDate "

        Dim gDataSetReal As New DataSet
        Call DataSet_Filling(gDataSetReal, gsSql)
        If gDataSetReal.Tables(0).Rows.Count < YearDaysCount Then
            gsSql = "delete BbAtten..PrReal where year(lActDate) = '" & Year(gdProcessDate) & "' "
            Dim gAdapterDeleteReal As New SqlDataAdapter
            gAdapterDeleteReal.DeleteCommand = New SqlCommand(gsSql, gDbConnection)
            gAdapterDeleteReal.DeleteCommand.ExecuteNonQuery()
            'INTIAL DATE
            TmpTmpDtDt = CDate(Year(gdProcessDate) & "/01/01")
            For RlDay = 1 To YearDaysCount
                LineInsertAdapeter("insert into BbAtten..PrReal values('" & Format(TmpTmpDtDt, "yyyy/MM/dd") & "') ")
                TmpTmpDtDt = TmpTmpDtDt.AddDays(1)
            Next
        End If

        Dim VarArray(9, 2) As String
        Dim Xb As Integer
        'CODE
        VarArray(0, 0) = "D001"
        VarArray(1, 0) = "D002"
        VarArray(2, 0) = "D003"
        VarArray(3, 0) = "E001"
        VarArray(4, 0) = "E002"
        VarArray(5, 0) = "E003"
        VarArray(6, 0) = "E004"
        VarArray(7, 0) = "D004"
        '    VarArray(8, 0) = "E006"
        'DESCRIPTION
        VarArray(0, 1) = "P.F."
        VarArray(1, 1) = "PROFESSIONAL TAX"
        VarArray(2, 1) = "E.S.I."
        VarArray(3, 1) = "BASIC"
        VarArray(4, 1) = "FDA"
        VarArray(5, 1) = "VDA"
        VarArray(6, 1) = "HRA"
        VarArray(7, 1) = "HAND LOAN"
        '    VarArray(8, 1) = "CONV. ALLOWANCE"
        'ABRIVATION
        VarArray(0, 2) = "P.F."
        VarArray(1, 2) = "PROTAX"
        VarArray(2, 2) = "ESI"
        VarArray(3, 2) = "BASIC"
        VarArray(4, 2) = "FDA"
        VarArray(5, 2) = "VDA"
        VarArray(6, 2) = "HRA"
        VarArray(7, 2) = "HANDLOAN"
        '    VarArray(8, 2) = "CNALW"

        gsSql = "select cVarCode from BbPAGen..PrVarMas where cVarCode in ("
        For Xb = 0 To 7
            If Xb = 0 Then
                gsSql = gsSql & "'" & Trim(VarArray(Xb, 0)) & "'"
            Else
                gsSql = gsSql & ",'" & Trim(VarArray(Xb, 0)) & "'"
            End If
        Next
        gsSql = gsSql & ") order by cVarCode "

        'EXISTING ITEM DOES NOT INSERT SO THE CODE VALUE IS REMOED
        Dim gDataSetVar As New DataSet
        Call DataSet_Filling(gDataSetVar, gsSql)
        For Each DtRow As DataRow In gDataSetVar.Tables(0).Rows
            For Xb = 0 To 7
                If DtRow("cVarCode").ToString.Trim = VarArray(Xb, 0).ToString.Trim Then
                    VarArray(Xb, 0) = ""
                End If
            Next
        Next


        For Xb = 0 To 7
            If VarArray(Xb, 0) <> "" Then
                If Strings.Left(VarArray(Xb, 0), 1) = "D" Then
                    gsSql = "insert into BbPAGen..PrVarMas( cVarCode, cVarName, cVarType, cabbrev, Nseqno, " _
                            & "bbonelig, bpfelig, besielig, cDeduType, cEarnType, nOutOff, bOtCalc, cSalOther) values('" _
                            & Trim(VarArray(Xb, 0)) & "','" & Trim(VarArray(Xb, 1)) & "','D','" _
                            & Trim(VarArray(Xb, 2)) & "'," & Strings.Right(Trim(VarArray(Xb, 0)), 2) _
                            & ",0,0,0,'" & IIf(Trim(VarArray(Xb, 0)) = "D002", "D", "A") & "','N',0,1,'O')"
                Else
                    gsSql = "insert into BbPAGen..PrVarMas( cVarCode, cVarName, cVarType, cabbrev, Nseqno, " _
                            & "bbonelig, bpfelig, besielig, cDeduType, cEarnType, nOutOff, bOtCalc, cSalOther) values('" _
                            & Trim(VarArray(Xb, 0)) & "','" & Trim(VarArray(Xb, 1)) & "','E','" _
                            & Trim(VarArray(Xb, 2)) & "'," & Strings.Right(Trim(VarArray(Xb, 0)), 2) _
                            & ",1," & IIf(Trim(VarArray(Xb, 0)) = "E001", 1, 0) & ",1,'N','A',0,1,'S')"
                End If
                LineInsertAdapeter(gsSql)
            End If
        Next

    End Sub

    Public Sub Grid_Coloum(ByVal GridName As DataGridView, ByVal ReadOnlyTrueOrFalse As Boolean, ByVal VisibleTrueOrFalse As Boolean, ByVal HeaderAlignment_Lef16_Cen32_Rig64 As DataGridViewContentAlignment, ByVal DefaulAlignment_Lef16_Cen32_Rig64 As DataGridViewContentAlignment, ByVal ColumnName As String, ByVal HeaderText As String, ByVal WidthSize As Int16, Optional ByVal NumericOrDateFormat As String = "", Optional ByVal Sorting_NotIs0_AutoIs1_ProgIs2 As Integer = 1)
        Try
            GridName.Columns(ColumnName).HeaderText = HeaderText
            GridName.Columns(ColumnName).Width = WidthSize
            GridName.Columns(ColumnName).ReadOnly = ReadOnlyTrueOrFalse
            GridName.Columns(ColumnName).Visible = VisibleTrueOrFalse
            GridName.Columns(ColumnName).HeaderCell.Style.Alignment = HeaderAlignment_Lef16_Cen32_Rig64
            GridName.Columns(ColumnName).DefaultCellStyle.Alignment = DefaulAlignment_Lef16_Cen32_Rig64
            If NumericOrDateFormat.Trim <> "" Then  'Optional
                GridName.Columns(ColumnName).DefaultCellStyle.Format = NumericOrDateFormat.Trim
            End If
            GridName.Columns(ColumnName).SortMode = Sorting_NotIs0_AutoIs1_ProgIs2
        Catch ex As Exception
            'Dim test As String
            'test = ex.Message
        End Try
    End Sub

    Public Sub LineInsertAdapeter(ByVal QueryCd As String)
        Try
            Dim gAdapterInsertDetl As New SqlDataAdapter
            gAdapterInsertDetl.InsertCommand = New SqlCommand(QueryCd, gDbConnection)
            gAdapterInsertDetl.InsertCommand.ExecuteNonQuery()
        Catch ex As Exception
            MessageBox.Show("Insert Failed Reason was(" & ex.Message & ")")
        End Try
    End Sub

    Public Sub LineUpdateAdapeter(ByVal QueryCd As String)
        Try
            Dim gAdapterUpdateDetl As New SqlDataAdapter
            gAdapterUpdateDetl.UpdateCommand = New SqlCommand(QueryCd, gDbConnection)
            gAdapterUpdateDetl.UpdateCommand.ExecuteNonQuery()
        Catch ex As Exception
            MessageBox.Show("Update Failed Reason was(" & ex.Message & ")")
        End Try
    End Sub

    Public Sub LineDeleteAdapeter(ByVal QueryCd As String)
        Try
            Dim gAdapterDeleteDetl As New SqlDataAdapter
            gAdapterDeleteDetl.DeleteCommand = New SqlCommand(QueryCd, gDbConnection)
            gAdapterDeleteDetl.DeleteCommand.ExecuteNonQuery()
        Catch ex As Exception
            MessageBox.Show("Delete Failed Reason was(" & ex.Message & ")")
        End Try
    End Sub

    Public Sub DataSet_Filling(ByVal FillingDataSet As DataSet, ByVal QueryDetls As String)
        Dim gAdapterReal As New SqlDataAdapter(New SqlCommand(QueryDetls, gDbConnection))
        gAdapterReal.Fill(FillingDataSet, QueryDetls)
    End Sub

End Module