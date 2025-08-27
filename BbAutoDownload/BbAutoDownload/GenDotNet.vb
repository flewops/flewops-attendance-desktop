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
    Public glbAttn(21, 2) As String
    Public SingleUser As Boolean


    Public Function Next_Code(ByVal MaxCode As String, ByVal NoOfCharacters As Integer) As String
        
        Next_Code = ""
    End Function

    
    Public Sub DataSet_Filling(ByVal FillingDataSet As DataSet, ByVal QueryDetls As String)
        Dim gAdapterReal As New SqlDataAdapter(New SqlCommand(QueryDetls, gDbConnection))
        gAdapterReal.Fill(FillingDataSet, QueryDetls)
    End Sub
    Public Sub LineInsertAdapeter(ByVal QueryCd As String)
        Try
            Dim gAdapterInsertDetl As New SqlDataAdapter
            gAdapterInsertDetl.InsertCommand = New SqlCommand(QueryCd, gDbConnection)
            gAdapterInsertDetl.InsertCommand.ExecuteNonQuery()
        Catch ex As Exception
            'MessageBox.Show("Insert Failed Reason was(" & ex.Message & ")")
        End Try
    End Sub

    Public Sub LineUpdateAdapeter(ByVal QueryCd As String)
        Try
            Dim gAdapterUpdateDetl As New SqlDataAdapter
            gAdapterUpdateDetl.UpdateCommand = New SqlCommand(QueryCd, gDbConnection)
            gAdapterUpdateDetl.UpdateCommand.ExecuteNonQuery()
        Catch ex As Exception
            ' MessageBox.Show("Update Failed Reason was(" & ex.Message & ")")
        End Try
    End Sub

    Public Sub LineDeleteAdapeter(ByVal QueryCd As String)
        Try
            Dim gAdapterDeleteDetl As New SqlDataAdapter
            gAdapterDeleteDetl.DeleteCommand = New SqlCommand(QueryCd, gDbConnection)
            gAdapterDeleteDetl.DeleteCommand.ExecuteNonQuery()
        Catch ex As Exception
            ' MessageBox.Show("Delete Failed Reason was(" & ex.Message & ")")
        End Try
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
                oLv_control.CalendarTrailingForeColor = Color.PeachPuff
                oLv_control.Value = Format(Now, "dd/MM/yyyy") & " " & Format(Now, "HH:mm")
            ElseIf TypeOf oLv_control Is TextBox Then
                oLv_control.Text = ""
                oLv_control.Backcolor = Color.White
                oLv_control.Forecolor = Color.DarkGreen
            ElseIf TypeOf oLv_control Is CheckBox Then
                oLv_control.checked = False
                oLv_control.Forecolor = Color.DarkGreen
            ElseIf TypeOf oLv_control Is Label Then
                oLv_control.Forecolor = Color.DarkGreen
            ElseIf TypeOf oLv_control Is RadioButton Then
                oLv_control.checked = False
                oLv_control.Forecolor = Color.DarkGreen
            ElseIf TypeOf oLv_control Is ComboBox Then
                On Error Resume Next
                oLv_control.SelectedIndex = -1
                oLv_control.Text = ""
                oLv_control.Backcolor = Color.White
                oLv_control.Forecolor = Color.DarkGreen
            ElseIf TypeOf oLv_control Is RichTextBox Then
                oLv_control.Text = ""
            ElseIf TypeOf oLv_control Is ListBox Then
                'oLv_control.BackColor = -2147483624
            ElseIf TypeOf oLv_control Is CheckedListBox Then
                oLv_control.items.clear()
            ElseIf TypeOf oLv_control Is Panel Then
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
                oLv_control.BackgroundColor = Color.PeachPuff
                oLv_control.ColumnHeadersDefaultCellStyle.BackColor = Color.Chocolate
                oLv_control.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
                oLv_control.DefaultCellStyle.ForeColor = Color.DarkGreen
                oLv_control.DefaultCellStyle.BackColor = Color.White
                oLv_control.DefaultCellStyle.SelectionBackColor = Color.DarkGreen
                oLv_control.DefaultCellStyle.SelectionForeColor = Color.White
                oLv_control.RowsDefaultCellStyle.ForeColor = Color.DarkGreen
                oLv_control.RowsDefaultCellStyle.BackColor = Color.White
                oLv_control.RowsDefaultCellStyle.SelectionBackColor = Color.Chocolate
                oLv_control.RowsDefaultCellStyle.SelectionForeColor = Color.White
                oLv_control.AlternatingRowsDefaultCellStyle.BackColor = Color.AntiqueWhite
            End If
        Next oLv_control
    End Sub

    Public Function FileExists(ByVal FileName As String) As Boolean
        FileExists = (Dir(FileName, vbNormal Or vbReadOnly Or vbHidden Or vbSystem Or vbArchive) <> "")
    End Function
End Module