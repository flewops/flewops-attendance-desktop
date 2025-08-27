Public Class MDI
    Public FrmNm As New Form
    Dim MdiSend As New Object
    Dim MdiE As New System.EventArgs
    Dim FileNm, DmNm As String
    Dim PosNo As Int16
    Dim BakupDateTime As String

    Private Sub MDI_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed
        Call Close_ActiveForm()
    End Sub

    Private Sub Close_ActiveForm()
        Try
            Dim ActFrm As Form = Me.ActiveMdiChild
            If Not ActFrm Is Nothing Then
                For Each currentForm As Form In Me.MdiChildren
                    If ActFrm.Name Is currentForm.Name Then
                        currentForm.Close()
                    End If
                Next
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

  

    Private Sub ExitToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ExitToolStripMenuItem.Click
        Dim ActFrm As Form = Me.ActiveMdiChild
        If Not ActFrm Is Nothing Then
            Call Close_ActiveForm()
        Else
            If MessageBox.Show("Are You Exit ?...", "Attendance & Payroll", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.Yes Then
                Me.Close()
                End
            End If
        End If
    End Sub

    Private Sub ToolStripMenuItem2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EmployeeMenuItem.Click
        Call Close_ActiveForm()
        frmMasEmp.Show()
    End Sub

    Private Sub ParameterMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ParameterMenuItem.Click
        Call Close_ActiveForm()
        frmMasParam.Show()
    End Sub

    Private Sub MDI_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        StatusStrip.Items(0).Text = Format(Now, "hh:mm tt")
        StatusStrip.Items(1).Text = "Login On: " & System.DateTime.Today.ToShortDateString
        StatusStrip.Items(2).Text = sUnitName & Space(50)
        Call Mdi_ToolBar_Ctrl(False, False, False, False, False, False, False, False, False, False, False, False)
        Mode = ""
        MenuStrip.Visible = False
        TsbExit.Enabled = False
        ToolStripLabel1.Text = ""
        ToolStripLabel3.Text = ""
        ToolStripButton1.Visible = False
        Dim ctl As Control
        Dim ctlMDI As MdiClient

        ' Loop through all of the form's controls looking
        ' for the control of type MdiClient.
        For Each ctl In Me.Controls
            Try
                ' Attempt to cast the control to type MdiClient.
                ctlMDI = CType(ctl, MdiClient)

                ' Set the BackColor of the MdiClient control.
                ctlMDI.BackColor = Me.BackColor

            Catch exc As InvalidCastException
                ' Catch and ignore the error if casting failed.
            End Try
        Next

        ' Display a child form to show this is still an MDI application.
        Dim frm As New Login
        frm.MdiParent = Me
        frm.Show()
    End Sub

    Private Sub ToolStripMenuItem9_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BranchMenuItem.Click
        Call Close_ActiveForm()
        frmMasBranch.Show()
    End Sub

    Private Sub DepartmentMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DepartmentMenuItem.Click
        Call Close_ActiveForm()
        frmMasDepartment.Show()
    End Sub

    Private Sub HolidayMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles HolidayMenuItem.Click
        Call Close_ActiveForm()
        frmMasNFH.Show()
    End Sub

    Private Sub LeaveHeadMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LeaveHeadMenuItem.Click
        Call Close_ActiveForm()
        frmMasLeaveHead.Show()
    End Sub


    Private Sub TsbNew_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TsbNew.Click
        Try
            Dim ActFrm As Form = Me.ActiveMdiChild
            If Not ActFrm Is Nothing Then
                For Each currentForm As Object In Me.MdiChildren
                    If ActFrm.Name Is currentForm.Name Then
                        Mode = "ADD"
                        currentForm.pprNew()
                    End If
                Next
            End If
        Catch ex As Exception
            MessageBox.Show("Illegal Operation")
        End Try
    End Sub

    Private Sub TsbModify_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TsbModify.Click
        Try
            Dim ActFrm As Form = Me.ActiveMdiChild
            If Not ActFrm Is Nothing Then
                For Each currentForm As Object In Me.MdiChildren
                    If ActFrm.Name Is currentForm.Name Then
                        Mode = "MOD"
                        currentForm.pprModify()
                    End If
                Next
            End If
        Catch ex As Exception
            MessageBox.Show("Illegal Operation")
        End Try
    End Sub

    Private Sub TsbDelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TsbDelete.Click
        Try
            Dim ActFrm As Form = Me.ActiveMdiChild
            If Not ActFrm Is Nothing Then
                For Each currentForm As Object In Me.MdiChildren
                    If ActFrm.Name Is currentForm.Name Then
                        Mode = "DEL"
                        currentForm.pprDelete()
                    End If
                Next
            End If
        Catch ex As Exception
            MessageBox.Show("Illegal Operation")
        End Try

    End Sub


    Private Sub TsbPlus_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TsbPlus.Click
        Try
            Dim ActFrm As Form = Me.ActiveMdiChild
            If Not ActFrm Is Nothing Then
                For Each currentForm As Object In Me.MdiChildren
                    If ActFrm.Name Is currentForm.Name Then
                        currentForm.pprPlus()
                    End If
                Next
            End If
        Catch ex As Exception
            MessageBox.Show("Illegal Operation")
        End Try

    End Sub

    Private Sub TsbMinus_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TsbMinus.Click
        Try
            Dim ActFrm As Form = Me.ActiveMdiChild
            If Not ActFrm Is Nothing Then
                For Each currentForm As Object In Me.MdiChildren
                    If ActFrm.Name Is currentForm.Name Then
                        currentForm.pprMinus()
                    End If
                Next
            End If
        Catch ex As Exception
            MessageBox.Show("Illegal Operation")
        End Try

    End Sub

    Private Sub TsbSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TsbSave.Click
        Try
            Dim ActFrm As Form = Me.ActiveMdiChild
            If Not ActFrm Is Nothing Then
                For Each currentForm As Object In Me.MdiChildren
                    If ActFrm.Name Is currentForm.Name Then
                        currentForm.pprSave()
                    End If
                Next
            End If
        Catch ex As Exception
            MessageBox.Show("Illegal Operation")
        End Try
    End Sub

    Private Sub TsbReset_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TsbReset.Click
        Try
            Dim ActFrm As Form = Me.ActiveMdiChild
            If Not ActFrm Is Nothing Then
                For Each currentForm As Object In Me.MdiChildren
                    If ActFrm.Name Is currentForm.Name Then
                        Mode = ""
                        currentForm.pprReset()
                    End If
                Next
            End If
        Catch ex As Exception
            MessageBox.Show("Illegal Operation")
        End Try
    End Sub

    Private Sub TsbFind_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TsbFind.Click
        Try
            Dim ActFrm As Form = Me.ActiveMdiChild
            If Not ActFrm Is Nothing Then
                For Each currentForm As Object In Me.MdiChildren
                    If ActFrm.Name Is currentForm.Name Then
                        Mode = "FIND"
                        currentForm.pprFind()
                    End If
                Next
            End If
        Catch ex As Exception
            MessageBox.Show("Illegal Operation")
        End Try

    End Sub

    Private Sub TsbFirst_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TsbFirst.Click
        Try
            Dim ActFrm As Form = Me.ActiveMdiChild
            If Not ActFrm Is Nothing Then
                For Each currentForm As Object In Me.MdiChildren
                    If ActFrm.Name Is currentForm.Name Then
                        Mode = "FIRST"
                        currentForm.pprNavi(Trim(Mode))
                    End If
                Next
            End If
        Catch ex As Exception
            MessageBox.Show("Illegal Operation")
        End Try
    End Sub

    Private Sub TsbPri_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TsbPri.Click
        Try
            Dim ActFrm As Form = Me.ActiveMdiChild
            If Not ActFrm Is Nothing Then
                For Each currentForm As Object In Me.MdiChildren
                    If ActFrm.Name Is currentForm.Name Then
                        Mode = "PREVIOUS"
                        currentForm.pprNavi(Trim(Mode))
                    End If
                Next
            End If
        Catch ex As Exception
            MessageBox.Show("Illegal Operation")
        End Try
    End Sub

    Private Sub TsbNext_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TsbNext.Click
        Try
            Dim ActFrm As Form = Me.ActiveMdiChild
            If Not ActFrm Is Nothing Then
                For Each currentForm As Object In Me.MdiChildren
                    If ActFrm.Name Is currentForm.Name Then
                        Mode = "NEXT"
                        currentForm.pprNavi(Trim(Mode))
                    End If
                Next
            End If
        Catch ex As Exception
            MessageBox.Show("Illegal Operation")
        End Try

    End Sub

    Private Sub TsbLast_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TsbLast.Click
        Try
            Dim ActFrm As Form = Me.ActiveMdiChild
            If Not ActFrm Is Nothing Then
                For Each currentForm As Object In Me.MdiChildren
                    If ActFrm.Name Is currentForm.Name Then
                        Mode = "LAST"
                        currentForm.pprNavi(Trim(Mode))
                    End If
                Next
            End If
        Catch ex As Exception
            MessageBox.Show("Illegal Operation")
        End Try
    End Sub

    Private Sub TsbExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TsbExit.Click
        Try
            Dim ActFrm As Form = Me.ActiveMdiChild
            If Not ActFrm Is Nothing Then
                For Each currentForm As Object In Me.MdiChildren
                    If ActFrm.Name Is currentForm.Name Then
                        currentForm.close()
                    End If
                Next
            Else
                Me.Close()
                End
            End If
        Catch ex As Exception
            MessageBox.Show("Illegal Operation")
        End Try
    End Sub

    Private Sub AddToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddToolStripMenuItem.Click
        If TsbNew.Enabled = True Then
            Call TsbNew_Click(MdiSend, MdiE)
        End If
    End Sub


    Private Sub ModifyToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ModifyToolStripMenuItem.Click
        If TsbModify.Enabled = True Then
            Call TsbModify_Click(MdiSend, MdiE)
        End If
    End Sub

    Private Sub DeleteToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DeleteToolStripMenuItem.Click
        If TsbDelete.Enabled = True Then
            Call TsbDelete_Click(MdiSend, MdiE)
        End If
    End Sub

    Private Sub AddRowToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddRowToolStripMenuItem.Click
        If TsbPlus.Enabled = True Then
            Call TsbPlus_Click(MdiSend, MdiE)
        End If
    End Sub

    Private Sub DeleteRowToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DeleteRowToolStripMenuItem.Click
        If TsbMinus.Enabled = True Then
            Call TsbMinus_Click(MdiSend, MdiE)
        End If
    End Sub

    Private Sub SaveToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SaveToolStripMenuItem.Click
        If TsbSave.Enabled = True Then
            Call TsbSave_Click(MdiSend, MdiE)
        End If
    End Sub

    Private Sub CancelToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CancelToolStripMenuItem.Click
        If TsbReset.Enabled = True Then
            Call TsbReset_Click(MdiSend, MdiE)
        End If
    End Sub

    Private Sub FindRecordToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles FindRecordToolStripMenuItem.Click
        If TsbFind.Enabled = True Then
            Call TsbFind_Click(MdiSend, MdiE)
        End If
    End Sub

    Private Sub ShiftToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ShiftMenuItem.Click
        Call Close_ActiveForm()
        frmMasShift.Show()
    End Sub

    Private Sub DatabaseBackupToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DatabaseBackupMenuItem.Click
        FolderBrowserDialog1.ShowDialog()
        If FolderBrowserDialog1.SelectedPath <> "" Then
            BakupDateTime = Format(Now, "yyMMdd_HHmm")
            'BbAtten
            FileNm = "BbAtten" & BakupDateTime
            gsSql = "EXEC sp_addumpdevice 'disk', '" & FileNm.Trim & "','" & FolderBrowserDialog1.SelectedPath & "\" & FileNm.Trim & ".bak" _
                    & "' " & Chr(13) & "BACKUP DATABASE BbAtten TO " & FileNm.Trim
            LineInsertAdapeter(gsSql)

            'BbPAGen
            FileNm = "BbPAGen" & BakupDateTime
            gsSql = "EXEC sp_addumpdevice 'disk', '" & FileNm.Trim & "','" & FolderBrowserDialog1.SelectedPath & "\" & FileNm.Trim & ".bak" _
                    & "' " & Chr(13) & "BACKUP DATABASE BbPAGen TO " & FileNm.Trim
            LineInsertAdapeter(gsSql)

            'BbPayRoll
            FileNm = "BbPayRoll" & BakupDateTime
            gsSql = "EXEC sp_addumpdevice 'disk', '" & FileNm.Trim & "','" & FolderBrowserDialog1.SelectedPath & "\" & FileNm.Trim & ".bak" _
                    & "' " & Chr(13) & "BACKUP DATABASE BbPayRoll TO " & FileNm.Trim
            LineInsertAdapeter(gsSql)

            MsgFlash("Database Backup Process is Complete...", Me)
        End If
    End Sub

    Public Sub pprReset()
        gsSql = ""
    End Sub

    Private Sub DeviceManagementToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DeviceManagementMenuItem.Click
        Call Close_ActiveForm()
        frmUtlDevice.Show()
    End Sub

    Private Sub LeaveCeilingToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LeaveCeilingMenuItem.Click
        Call Close_ActiveForm()
        frmMasLeaveAlowed.Show()
    End Sub

    Private Sub RotationShiftToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RotationShiftMenuItem.Click
        Call Close_ActiveForm()
        frmTrnShiftPlanning.Show()
    End Sub

    Private Sub OnDutyToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OnDutyMenuItem.Click
        Call Close_ActiveForm()
        frmTrnOnDuty.Show()
    End Sub

    Private Sub EmployeeDataUploadToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EmployeeDataUploadMenuItem.Click
        Call Close_ActiveForm()
        'If sUserId.Trim.ToLower = "soft" Then UtlDivyaDataConverter.Show()
    End Sub


    Private Sub EarningHeadToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EarningHeadMenuItem.Click
        Call Close_ActiveForm()
        frmMasEarn.Show()
    End Sub

    Private Sub DeductionHeadToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DeductionHeadMenuItem.Click
        Call Close_ActiveForm()
        frmMasDedu.Show()
    End Sub

    Private Sub BankToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BankMenuItem.Click
        Call Close_ActiveForm()
        frmSetBank.Show()
    End Sub


    Private Sub CategoryMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CategoryMenuItem.Click
        Call Close_ActiveForm()
        frmMasCategory.Show()
    End Sub

    Private Sub SalaryToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SalaryMenuItem.Click
        Call Close_ActiveForm()
        frmMasSalary.Show()
    End Sub

    Private Sub LeaveApplyToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LeaveApplyMenuItem.Click
        Call Close_ActiveForm()
        frmTrnLeaveApp.Show()
    End Sub

    Private Sub PayCalculationToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PayCalculationMenuItem.Click
        Call Close_ActiveForm()
        frmTrnPayCalcMon.Show()
    End Sub

    Private Sub AdvanceRequisitionToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AdvanceRequisitionMenuItem.Click
        Call Close_ActiveForm()
        frmTrnAdvReq.Show()
    End Sub

    Private Sub AdvanceSanctionToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AdvanceSanctionMenuItem.Click
        Call Close_ActiveForm()
        frmtrnAdvSanc.Show()
    End Sub

    Private Sub AdvanceCancelRejectToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AdvanceCancelRejectMenuItem.Click
        Call Close_ActiveForm()
        frmTrnAdvReqCancel.Show()
    End Sub

    Private Sub AdvanceRecoverThroughAcToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AdvanceRecoverThroughAcMenuItem.Click
        Call Close_ActiveForm()
        frmTrnAdvPreClose.Show()
    End Sub

    Private Sub DataFileUploadUSBModeToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DataFileUploadUSBModeMenuItem.Click
        Call Close_ActiveForm()
        frmUtlDataFileUpload.Show()
    End Sub

    Private Sub RegularToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RegularToolStripMenuItem.Click
        Call Close_ActiveForm()
        frmTrnManAttnRegular.Show()
    End Sub

    Public Sub AllTableFill()
        'CATEGORY INSERT
        gsSql = "select * from BbPAGen..PrCategory where cCatg = 'A0'"
        Dim gDataSetCatg As New DataSet
        Call DataSet_Filling(gDataSetCatg, gsSql)
        If gDataSetCatg.Tables(0).Rows.Count = 0 Then
            gsSql = "insert into BbPAGen..PrCategory(cCatg, cCatgName, cMonDly, nOtHrs, cWeek, cNhf) values('A0','NONE','M',0,'N','N') "
            LineInsertAdapeter(gsSql)
        End If

        'BRANCH INSERT
        gsSql = "select * from BbPAGen..PrBranMas where cBranCode = 'A0'"
        Dim gDataSetBran As New DataSet
        Call DataSet_Filling(gDataSetBran, gsSql)
        If gDataSetBran.Tables(0).Rows.Count = 0 Then
            gsSql = "insert into BbPAGen..PrBranMas(cBranCode, cBranName, cBranAdd, cBranCity, cBranState, cBranPfNo) values('A0','NONE', '', '', '', '') "
            LineInsertAdapeter(gsSql)
        End If
        If SingleUser Then
            'BRANCH INSERT
            gsSql = "select * from BbPAGen..PrBranMas where cBranCode = 'AA'"
            Dim gDataSetSin As New DataSet
            Call DataSet_Filling(gDataSetSin, gsSql)
            If gDataSetSin.Tables(0).Rows.Count = 0 Then
                gsSql = "insert into BbPAGen..PrBranMas(cBranCode, cBranName) values('AA','" & sUnitName & "', '', '', '', '') "
                LineInsertAdapeter(gsSql)
            Else
                gsSql = "Update BbPAGen..PrBranMas set cBranName = '" & sUnitName & "' where cBranCode = 'AA'"
                LineUpdateAdapeter(gsSql)
            End If
            gsSql = "update BBPAGen..PrEmpMas set cBranCode = 'AA'"
            LineUpdateAdapeter(gsSql)
            gsSql = "delete BbPAGen..PrBranMas  where cBranCode not in ('A0','AA')"
            LineDeleteAdapeter(gsSql)
        End If

        'DEPARTMENT INSERT
        gsSql = "select * from BbPAGen..PrDeptMas where cDeptCode = 'A0'"
        Dim gDataSetDept As New DataSet
        Call DataSet_Filling(gDataSetDept, gsSql)
        If gDataSetDept.Tables(0).Rows.Count = 0 Then
            gsSql = "insert into BbPAGen..PrDeptMas(cDeptCode, cDeptName, cDeptAbbr,nOrdNo) values('A0','NONE','NONE',1) "
            LineInsertAdapeter(gsSql)
        End If

        'LOSS OF PAY LEAVE INSERT
        gsSql = "select * from BbPAGen..PrLeavMas where cLeaveNo = 'A0'  "
        Dim gDataSetLeave As New DataSet
        Call DataSet_Filling(gDataSetLeave, gsSql)
        If gDataSetLeave.Tables(0).Rows.Count = 0 Then
            gsSql = "insert into BbPAGen..PrLeavMas(cLeaveNo, cLeavDesc, cLeavAbbr, nSeqNo, " _
                        & "bSalCalc, bPF, bEsi, nSalFactor, nPayRow, nPayCol) " _
                        & "values('A0', 'LOSS OF PAY','LSPAY',0,0,0,0,0,0,0)"
            LineInsertAdapeter(gsSql)
        End If

        'COMPANSATE LEAVE INSERT
        gsSql = "select * from BbPAGen..PrLeavMas where cLeaveNo = 'A1'  "
        Dim gDataSetComp As New DataSet
        Call DataSet_Filling(gDataSetComp, gsSql)
        If gDataSetComp.Tables(0).Rows.Count = 0 Then
            gsSql = "insert into BbPAGen..PrLeavMas(cLeaveNo, cLeavDesc, cLeavAbbr, nSeqNo, " _
                        & "bSalCalc, bPF, bEsi, nSalFactor, nPayRow, nPayCol) " _
                        & "values('A1', 'COMPANSATE','COMP',1,1,1,1,100,0,0)"
            LineInsertAdapeter(gsSql)
        End If
        If sUserId.ToUpper.Trim <> "SOFT" Then
            EmployeeDataUploadMenuItem.Visible = False
        End If
    End Sub

    Private Sub HoursToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles HoursToolStripMenuItem.Click
        Call Close_ActiveForm()
        'frmTrnManAttnHour.Show()
    End Sub

    Private Sub ManualToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ManualToolStripMenuItem.Click
        Call Close_ActiveForm()
        frmTrnManAttnManual.Show()
    End Sub

    Private Sub MONTHLYMUSTERToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MONTHLYMUSTERToolStripMenuItem.Click
        Call Close_ActiveForm()
        ReportRange.Show()
        ReportRange.lblRepoName.Text = sender.Text
        ReportRange.Object_Controls("ATTNATTNMUST")
    End Sub

    Private Sub SHIFTPLANNINGToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SHIFTPLANNINGToolStripMenuItem.Click
        Call Close_ActiveForm()
        ReportRange.Show()
        ReportRange.lblRepoName.Text = sender.Text
        ReportRange.Object_Controls("ATTNATTNROTSF")
    End Sub

    Private Sub ATTENDANCEREGISTERToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ATTENDANCEREGISTERToolStripMenuItem.Click
        Call Close_ActiveForm()
        ReportRange.Show()
        ReportRange.lblRepoName.Text = sender.Text
        ReportRange.Object_Controls("ATTNDATEATTNREG")
    End Sub

    Private Sub TOTALHOURToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TOTALHOURToolStripMenuItem.Click
        Call Close_ActiveForm()
        ReportRange.Show()
        ReportRange.lblRepoName.Text = sender.Text
        ReportRange.Object_Controls("ATTNDATETOTHR")
    End Sub

    Private Sub LATEARRIVALToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LATEARRIVALToolStripMenuItem.Click
        Call Close_ActiveForm()
        ReportRange.Show()
        ReportRange.lblRepoName.Text = sender.Text
        ReportRange.Object_Controls("ATTNDATELTIN")
    End Sub

    Private Sub LATEDToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LATEDToolStripMenuItem.Click
        Call Close_ActiveForm()
        ReportRange.Show()
        ReportRange.lblRepoName.Text = sender.Text
        ReportRange.Object_Controls("ATTNDATEOVERTM")
    End Sub

    Private Sub EARLYARRIVALToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EARLYARRIVALToolStripMenuItem.Click
        Call Close_ActiveForm()
        ReportRange.Show()
        ReportRange.lblRepoName.Text = sender.Text
        ReportRange.Object_Controls("ATTNDATEERLIN")
    End Sub

    Private Sub EARLYDESPATUREToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EARLYDESPATUREToolStripMenuItem.Click
        Call Close_ActiveForm()
        ReportRange.Show()
        ReportRange.lblRepoName.Text = sender.Text
        ReportRange.Object_Controls("ATTNDATEERLOUT")
    End Sub

    Private Sub MANUALPUNCHESToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MANUALPUNCHESToolStripMenuItem.Click
        Call Close_ActiveForm()
        ReportRange.Show()
        ReportRange.lblRepoName.Text = sender.Text
        ReportRange.Object_Controls("ATTNDATEMANPUN")
    End Sub

    Private Sub PERMISSIONToolStripMenuItem1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PERMISSIONToolStripMenuItem1.Click
        Call Close_ActiveForm()
        ReportRange.Show()
        ReportRange.lblRepoName.Text = sender.Text
        ReportRange.Object_Controls("ATTNDATEPERM")
    End Sub

    Private Sub ONDUTYToolStripMenuItem_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ONDUTYToolStripMenuItem.Click
        Call Close_ActiveForm()
        ReportRange.Show()
        ReportRange.lblRepoName.Text = sender.Text
        ReportRange.Object_Controls("ATTNDATEONDUTY")
    End Sub

    Private Sub LEAVEREGISTERToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LEAVEREGISTERToolStripMenuItem.Click
        Call Close_ActiveForm()
        ReportRange.Show()
        ReportRange.lblRepoName.Text = sender.Text
        ReportRange.Object_Controls("ATTNDATELEAVE")
    End Sub

    Private Sub ABSENTREGISTERToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ABSENTREGISTERToolStripMenuItem.Click
        Call Close_ActiveForm()
        ReportRange.Show()
        ReportRange.lblRepoName.Text = sender.Text
        ReportRange.Object_Controls("ATTNDATEABSENT")
    End Sub

    Private Sub ATTENDANCEToolStripMenuItem2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ATTENDANCEToolStripMenuItem2.Click
        Call Close_ActiveForm()
        ReportRange.Show()
        ReportRange.lblRepoName.Text = sender.Text
        ReportRange.Object_Controls("ATTNDATEOVERALL")
    End Sub

    Private Sub ATTENDANCEREGISTERToolStripMenuItem1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ATTENDANCEREGISTERToolStripMenuItem1.Click
        Call Close_ActiveForm()
        ReportRange.Show()
        ReportRange.lblRepoName.Text = sender.Text
        ReportRange.Object_Controls("ATTNEMPOVERALL")
    End Sub

    Private Sub PRESENTREGISTERToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PRESENTREGISTERToolStripMenuItem.Click
        Call Close_ActiveForm()
        ReportRange.Show()
        ReportRange.lblRepoName.Text = sender.Text
        ReportRange.Object_Controls("ATTNEMPPRES")
    End Sub

    Private Sub ABSENTREGISTERToolStripMenuItem1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ABSENTREGISTERToolStripMenuItem1.Click
        Call Close_ActiveForm()
        ReportRange.Show()
        ReportRange.lblRepoName.Text = sender.Text
        ReportRange.Object_Controls("ATTNEMAPSENT")
    End Sub

    Private Sub LEAVEREGISTERToolStripMenuItem1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LEAVEREGISTERToolStripMenuItem1.Click
        Call Close_ActiveForm()
        ReportRange.Show()
        ReportRange.lblRepoName.Text = sender.Text
        ReportRange.Object_Controls("ATTNEMLEAVE")
    End Sub

    Private Sub TOTALHOURSToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TOTALHOURSToolStripMenuItem.Click
        Call Close_ActiveForm()
        ReportRange.Show()
        ReportRange.lblRepoName.Text = sender.Text
        ReportRange.Object_Controls("ATTNEMPTOTHR")
    End Sub

    Private Sub LATEARRIVALToolStripMenuItem1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LATEARRIVALToolStripMenuItem1.Click
        Call Close_ActiveForm()
        ReportRange.Show()
        ReportRange.lblRepoName.Text = sender.Text
        ReportRange.Object_Controls("ATTNEMPLATEIN")
    End Sub

    Private Sub LATEDESPATUREOTToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LATEDESPATUREOTToolStripMenuItem.Click
        Call Close_ActiveForm()
        ReportRange.Show()
        ReportRange.lblRepoName.Text = sender.Text
        ReportRange.Object_Controls("ATTNEMPOTHR")
    End Sub

    Private Sub EARLYARRIVALToolStripMenuItem1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EARLYARRIVALToolStripMenuItem1.Click
        Call Close_ActiveForm()
        ReportRange.Show()
        ReportRange.lblRepoName.Text = sender.Text
        ReportRange.Object_Controls("ATTNEMPERLIN")
    End Sub

    Private Sub EARLYDESPATUREToolStripMenuItem1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EARLYDESPATUREToolStripMenuItem1.Click
        Call Close_ActiveForm()
        ReportRange.Show()
        ReportRange.lblRepoName.Text = sender.Text
        ReportRange.Object_Controls("ATTNEMPERLOUT")
    End Sub

    Private Sub MANUALPUNCHToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MANUALPUNCHToolStripMenuItem.Click
        Call Close_ActiveForm()
        ReportRange.Show()
        ReportRange.lblRepoName.Text = sender.Text
        ReportRange.Object_Controls("ATTNEMPMANPUN")
    End Sub

    Private Sub PERMISSIONToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PERMISSIONToolStripMenuItem.Click
        Call Close_ActiveForm()
        ReportRange.Show()
        ReportRange.lblRepoName.Text = sender.Text
        ReportRange.Object_Controls("ATTNEMPPERM")
    End Sub

    Private Sub ONDUTYToolStripMenuItem1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ONDUTYToolStripMenuItem1.Click
        Call Close_ActiveForm()
        ReportRange.Show()
        ReportRange.lblRepoName.Text = sender.Text
        ReportRange.Object_Controls("ATTNEMPONDUTY")
    End Sub

    Private Sub CATEGORYWISEToolStripMenuItem1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CATEGORYWISEToolStripMenuItem1.Click
        Call Close_ActiveForm()
        ReportRange.Show()
        ReportRange.lblRepoName.Text = sender.Text
        ReportRange.Object_Controls("PAYSALCATGLED")
    End Sub

    Private Sub DEPARTMENTWISEToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DEPARTMENTWISEToolStripMenuItem.Click
        Call Close_ActiveForm()
        ReportRange.Show()
        ReportRange.lblRepoName.Text = sender.Text
        ReportRange.Object_Controls("PAYSALDEPTLED")
    End Sub

    Private Sub LABELSIZEPAYSLIPToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LABELSIZEPAYSLIPToolStripMenuItem.Click
        Call Close_ActiveForm()
        ReportRange.Show()
        ReportRange.lblRepoName.Text = sender.Text
        ReportRange.Object_Controls("PAYSALLABEL")
    End Sub

    Private Sub PAYSLIPToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PAYSLIPToolStripMenuItem.Click
        Call Close_ActiveForm()
        ReportRange.Show()
        ReportRange.lblRepoName.Text = sender.Text
        ReportRange.Object_Controls("PAYSALPAySLIP")
    End Sub

    Private Sub MONTHLYSTATEMENTSToolStripMenuItem1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MONTHLYSTATEMENTSToolStripMenuItem1.Click
        Call Close_ActiveForm()
        ReportRange.Show()
        ReportRange.lblRepoName.Text = sender.Text
        ReportRange.Object_Controls("ESIMONTHLY")
    End Sub

    Private Sub LESSHOURWORKEDToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LESSHOURWORKEDToolStripMenuItem.Click
        Call Close_ActiveForm()
        ReportRange.Show()
        ReportRange.lblRepoName.Text = sender.Text
        ReportRange.Object_Controls("ATTNDATELESSHR")
    End Sub

    Private Sub LESSHOURWORKEDToolStripMenuItem1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LESSHOURWORKEDToolStripMenuItem1.Click
        Call Close_ActiveForm()
        ReportRange.Show()
        ReportRange.lblRepoName.Text = sender.Text
        ReportRange.Object_Controls("ATTNEMPLESSHR")
    End Sub

    Private Sub TOTALHOURSToolStripMenuItem1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TOTALHOURSToolStripMenuItem1.Click
        Call Close_ActiveForm()
        ReportRange.Show()
        ReportRange.lblRepoName.Text = sender.Text
        ReportRange.Object_Controls("MONHOURTOTHR")
    End Sub

    Private Sub EARLYARIVALToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EARLYARIVALToolStripMenuItem.Click
        Call Close_ActiveForm()
        ReportRange.Show()
        ReportRange.lblRepoName.Text = sender.Text
        ReportRange.Object_Controls("MONHOURERLIN")
    End Sub

    Private Sub BREAKTIMEToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BREAKTIMEToolStripMenuItem.Click
        Call Close_ActiveForm()
        ReportRange.Show()
        ReportRange.lblRepoName.Text = sender.Text
        ReportRange.Object_Controls("MONHOURBRKHR")
    End Sub

    Private Sub EARLYDESPATUREToolStripMenuItem2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EARLYDESPATUREToolStripMenuItem2.Click
        Call Close_ActiveForm()
        ReportRange.Show()
        ReportRange.lblRepoName.Text = sender.Text
        ReportRange.Object_Controls("MONHOURERLOUT")
    End Sub

    Private Sub LATEARRIVALToolStripMenuItem2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LATEARRIVALToolStripMenuItem2.Click
        Call Close_ActiveForm()
        ReportRange.Show()
        ReportRange.lblRepoName.Text = sender.Text
        ReportRange.Object_Controls("MONHOURLATEIN")
    End Sub

    Private Sub LESSHOURWORKEDToolStripMenuItem2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LESSHOURWORKEDToolStripMenuItem2.Click
        Call Close_ActiveForm()
        ReportRange.Show()
        ReportRange.lblRepoName.Text = sender.Text
        ReportRange.Object_Controls("MONHOURLESSHR")
    End Sub

    Private Sub LATEDESPATUREOTToolStripMenuItem1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles LATEDESPATUREOTToolStripMenuItem1.Click
        Call Close_ActiveForm()
        ReportRange.Show()
        ReportRange.lblRepoName.Text = sender.Text
        ReportRange.Object_Controls("MONHOUROTHR")
    End Sub

    Private Sub PERMISSIONToolStripMenuItem2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PERMISSIONToolStripMenuItem2.Click
        Call Close_ActiveForm()
        ReportRange.Show()
        ReportRange.lblRepoName.Text = sender.Text
        ReportRange.Object_Controls("MONHOURPERM")
    End Sub

    Private Sub OVERALLToolStripMenuItem2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OVERALLToolStripMenuItem2.Click
        Call Close_ActiveForm()
        ReportRange.Show()
        ReportRange.lblRepoName.Text = sender.Text
        ReportRange.Object_Controls("MONHOUROVERALL")
    End Sub

    Private Sub INOUTMISSEDPUNCHESToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles INOUTMISSEDPUNCHESToolStripMenuItem.Click
        Call Close_ActiveForm()
        ReportRange.Show()
        ReportRange.lblRepoName.Text = sender.Text
        ReportRange.Object_Controls("ATTNDATEMISPUN")
    End Sub

    Private Sub MONTHLYSTATEMENTSToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MONTHLYSTATEMENTSToolStripMenuItem.Click
        Call Close_ActiveForm()
        ReportRange.Show()
        ReportRange.lblRepoName.Text = sender.Text
        ReportRange.Object_Controls("PFMONTHLY")
    End Sub

    Private Sub FORM10ToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles FORM10ToolStripMenuItem.Click
        Call Close_ActiveForm()
        ReportRange.Show()
        ReportRange.lblRepoName.Text = sender.Text
        ReportRange.Object_Controls("PFFORM10")
    End Sub

    Private Sub FORM3AToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles FORM3AToolStripMenuItem.Click
        Call Close_ActiveForm()
        ReportRange.Show()
        ReportRange.lblRepoName.Text = sender.Text
        ReportRange.Object_Controls("PFFORM3A")
    End Sub

    Private Sub FORM5ToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles FORM5ToolStripMenuItem.Click
        Call Close_ActiveForm()
        ReportRange.Show()
        ReportRange.lblRepoName.Text = sender.Text
        ReportRange.Object_Controls("PFFORM5")
    End Sub

    Private Sub FORM6AToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles FORM6AToolStripMenuItem.Click
        Call Close_ActiveForm()
        ReportRange.Show()
        ReportRange.lblRepoName.Text = sender.Text
        ReportRange.Object_Controls("PFFORM6A")
    End Sub

    Private Sub BREAKTIMEToolStripMenuItem1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BREAKTIMEToolStripMenuItem1.Click
        Call Close_ActiveForm()
        ReportRange.Show()
        ReportRange.lblRepoName.Text = sender.Text
        ReportRange.Object_Controls("ATTNDATEBRKTM")
    End Sub

    Private Sub BREAKTIMEToolStripMenuItem2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BREAKTIMEToolStripMenuItem2.Click
        Call Close_ActiveForm()
        ReportRange.Show()
        ReportRange.lblRepoName.Text = sender.Text
        ReportRange.Object_Controls("ATTNEMPBRKTM")
    End Sub

    Private Sub CATEGORYWISESALARYREGISTERSIGNToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CATEGORYWISESALARYREGISTERSIGNToolStripMenuItem.Click
        Call Close_ActiveForm()
        ReportRange.Show()
        ReportRange.lblRepoName.Text = sender.Text
        ReportRange.Object_Controls("PAYSALCATGREGSIGN")
    End Sub

    Private Sub FINALSALARYLISTToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles FINALSALARYLISTToolStripMenuItem.Click
        Call Close_ActiveForm()
        ReportRange.Show()
        ReportRange.lblRepoName.Text = sender.Text
        ReportRange.Object_Controls("PAYSALCATGFINSAL")
    End Sub

    Private Sub EARNINGHEADSWISEToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EARNINGHEADSWISEToolStripMenuItem.Click
        Call Close_ActiveForm()
        ReportRange.Show()
        ReportRange.lblRepoName.Text = sender.Text
        ReportRange.Object_Controls("PAYEARNHEAD")
    End Sub

    Private Sub DEDUCTIONHEADSWISEToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DEDUCTIONHEADSWISEToolStripMenuItem.Click
        Call Close_ActiveForm()
        ReportRange.Show()
        ReportRange.lblRepoName.Text = sender.Text
        ReportRange.Object_Controls("PAYDEDUHEAD")
    End Sub

    Private Sub BANKSALARYSTATEMENTToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BANKSALARYSTATEMENTToolStripMenuItem.Click
        Call Close_ActiveForm()
        ReportRange.Show()
        ReportRange.lblRepoName.Text = sender.Text
        ReportRange.Object_Controls("PAYBANKSAL")
    End Sub

    Private Sub CASHSALARYSTATEMENTToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CASHSALARYSTATEMENTToolStripMenuItem.Click
        Call Close_ActiveForm()
        ReportRange.Show()
        ReportRange.lblRepoName.Text = sender.Text
        ReportRange.Object_Controls("PAYCASHSAL")
    End Sub

    Private Sub BRANCHToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BRANCHToolStripMenuItem.Click
        Call Close_ActiveForm()
        ReportRange.Show()
        ReportRange.lblRepoName.Text = sender.Text
        ReportRange.Object_Controls("MASBRANDETL")
    End Sub

    Private Sub DEPARTMENTSToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DEPARTMENTSToolStripMenuItem.Click
        Call Close_ActiveForm()
        ReportRange.Show()
        ReportRange.lblRepoName.Text = sender.Text
        ReportRange.Object_Controls("MASDEPTDETL")
    End Sub

    Private Sub CATEGORYToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CATEGORYToolStripMenuItem.Click
        Call Close_ActiveForm()
        ReportRange.Show()
        ReportRange.lblRepoName.Text = sender.Text
        ReportRange.Object_Controls("MASCATGDETL")
    End Sub

    Private Sub BANKToolStripMenuItem_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BANKToolStripMenuItem.Click
        Call Close_ActiveForm()
        ReportRange.Show()
        ReportRange.lblRepoName.Text = sender.Text
        ReportRange.Object_Controls("MASBANKDETL")
    End Sub

    Private Sub SHIFTToolStripMenuItem_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SHIFTToolStripMenuItem.Click
        Call Close_ActiveForm()
        ReportRange.Show()
        ReportRange.lblRepoName.Text = sender.Text
        ReportRange.Object_Controls("MASSHIFTDETL")
    End Sub

    Private Sub HOLIDAYSToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles HOLIDAYSToolStripMenuItem.Click
        Call Close_ActiveForm()
        ReportRange.Show()
        ReportRange.lblRepoName.Text = sender.Text
        ReportRange.Object_Controls("MASHOLYDETL")
    End Sub

    Private Sub NAMEWISEToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles NAMEWISEToolStripMenuItem.Click
        Call Close_ActiveForm()
        ReportRange.Show()
        ReportRange.lblRepoName.Text = sender.Text
        ReportRange.Object_Controls("EMPMASNAME")
    End Sub

    Private Sub BIRTHDAYToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BIRTHDAYToolStripMenuItem.Click
        Call Close_ActiveForm()
        ReportRange.Show()
        ReportRange.lblRepoName.Text = sender.Text
        ReportRange.Object_Controls("EMPMASBIRTH")
    End Sub

    Private Sub BRANCHDEPARToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BRANCHDEPARToolStripMenuItem.Click
        Call Close_ActiveForm()
        ReportRange.Show()
        ReportRange.lblRepoName.Text = sender.Text
        ReportRange.Object_Controls("EMPMASDEPT")
    End Sub

    Private Sub CATEGORYWISEToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CATEGORYWISEToolStripMenuItem.Click
        Call Close_ActiveForm()
        ReportRange.Show()
        ReportRange.lblRepoName.Text = sender.Text
        ReportRange.Object_Controls("EMPMASCATG")
    End Sub

    Private Sub ENROLLNUMBERWISEToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ENROLLNUMBERWISEToolStripMenuItem.Click
        Call Close_ActiveForm()
        ReportRange.Show()
        ReportRange.lblRepoName.Text = sender.Text
        ReportRange.Object_Controls("EMPMASENROLL")
    End Sub

    Private Sub DEVICEUSERIDWISEToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DEVICEUSERIDWISEToolStripMenuItem.Click
        Call Close_ActiveForm()
        ReportRange.Show()
        ReportRange.lblRepoName.Text = sender.Text
        ReportRange.Object_Controls("EMPMASCARD")
    End Sub

    Private Sub RELIEVEDToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RELIEVEDToolStripMenuItem.Click
        Call Close_ActiveForm()
        ReportRange.Show()
        ReportRange.lblRepoName.Text = sender.Text
        ReportRange.Object_Controls("EMPMASRESIGN")
    End Sub

    Private Sub EMPLOYEESPHOTOToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EMPLOYEESPHOTOToolStripMenuItem.Click
        Call Close_ActiveForm()
        ReportRange.Show()
        ReportRange.lblRepoName.Text = sender.Text
        ReportRange.Object_Controls("EMPMASPHOTO")
    End Sub

    Private Sub CURRENTSALARYToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CURRENTSALARYToolStripMenuItem.Click
        Call Close_ActiveForm()
        ReportRange.Show()
        ReportRange.lblRepoName.Text = sender.Text
        ReportRange.Object_Controls("EMPMASCURSAL")
    End Sub

    Private Sub PasswordChangeToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PasswordChangeToolStripMenuItem.Click
        Call Close_ActiveForm()
        'UtlPwdChg.Show()
    End Sub

    Private Sub ToolStripButton1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripButton1.Click
        Shell("Calc.exe", vbNormalFocus)
    End Sub

    Private Sub HandLoansToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles HandLoansToolStripMenuItem.Click
        'Call Close_ActiveForm()
        'frmTrnAdvHandLoan.Show()
    End Sub

    Private Sub BonusToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BonusToolStripMenuItem.Click
        Call Close_ActiveForm()
        frmTrnBonus.Show()
    End Sub

    Private Sub OTPAYABLEToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OTPAYABLEToolStripMenuItem.Click
        Call Close_ActiveForm()
        ReportRange.Show()
        ReportRange.lblRepoName.Text = sender.Text
        ReportRange.Object_Controls("PAYSALOTPAY")
    End Sub

    Private Sub EXPORTEXCELToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EXPORTEXCELToolStripMenuItem.Click
        Call Close_ActiveForm()
        Call ExcelDataExtractor.Show()
    End Sub

    Private Sub DEPARTMENTToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DEPARTMENTToolStripMenuItem.Click
        Call Close_ActiveForm()
        ReportRange.Show()
        ReportRange.lblRepoName.Text = sender.Text
        ReportRange.Object_Controls("ATTNATTNDLYPREDETL")
    End Sub

    Private Sub DEPARTMENTToolStripMenuItem1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DEPARTMENTToolStripMenuItem1.Click
        Call Close_ActiveForm()
        ReportRange.Show()
        ReportRange.lblRepoName.Text = sender.Text
        ReportRange.Object_Controls("ATTNATTNDLYPREABS")
    End Sub

    Private Sub CATEGORYToolStripMenuItem1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CATEGORYToolStripMenuItem1.Click
        Call Close_ActiveForm()
        ReportRange.Show()
        ReportRange.lblRepoName.Text = sender.Text
        ReportRange.Object_Controls("ATTNATTNDLYPREDETLCATG")
    End Sub

    Private Sub CATEGORYToolStripMenuItem2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CATEGORYToolStripMenuItem2.Click
        Call Close_ActiveForm()
        ReportRange.Show()
        ReportRange.lblRepoName.Text = sender.Text
        ReportRange.Object_Controls("ATTNATTNDLYPREABSCATG")
    End Sub

    Private Sub SalaryAdvanceToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SalaryAdvanceToolStripMenuItem.Click
        Call Close_ActiveForm()
        frmTrnAdvHandLoan.Show()
    End Sub

    Private Sub DETAILEDToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DETAILEDToolStripMenuItem.Click
        Call Close_ActiveForm()
        ReportRange.Show()
        ReportRange.lblRepoName.Text = sender.Text
        ReportRange.Object_Controls("HANDLOANPEND")
    End Sub

    Private Sub ABSTRACTToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ABSTRACTToolStripMenuItem.Click
        Call Close_ActiveForm()
        ReportRange.Show()
        ReportRange.lblRepoName.Text = sender.Text
        ReportRange.Object_Controls("HANDLOANPENDABS")
    End Sub

    Private Sub DETAILEDToolStripMenuItem1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DETAILEDToolStripMenuItem1.Click
        Call Close_ActiveForm()
        ReportRange.Show()
        ReportRange.lblRepoName.Text = sender.Text
        ReportRange.Object_Controls("HANDLOANDATE")
    End Sub

    Private Sub ABSTRACTToolStripMenuItem1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ABSTRACTToolStripMenuItem1.Click
        Call Close_ActiveForm()
        ReportRange.Show()
        ReportRange.lblRepoName.Text = sender.Text
        ReportRange.Object_Controls("HANDLOANDATEABS")
    End Sub

    Private Sub DETAILEDToolStripMenuItem2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DETAILEDToolStripMenuItem2.Click
        Call Close_ActiveForm()
        ReportRange.Show()
        ReportRange.lblRepoName.Text = sender.Text
        ReportRange.Object_Controls("HANDLOANEMPL")
    End Sub

    Private Sub ABSTRACTToolStripMenuItem2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ABSTRACTToolStripMenuItem2.Click
        Call Close_ActiveForm()
        ReportRange.Show()
        ReportRange.lblRepoName.Text = sender.Text
        ReportRange.Object_Controls("HANDLOANEMPLABS")

    End Sub
End Class
