Imports System.IO

Public Class UtlDataUpload
    Dim DtDob, DtJoin As Date
    Dim EmpCd As String

    Private Sub btnUpdate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnUpdate.Click
        Dim TabName As String
        TabName = "L2Apprentice"
        EmpCd = "AAAQJ"
        gsSql = "select a.*, (select isnull(MAX(cEmpCode),'') from BbPAGen..PrEmpMas where cCardNo = a.UserId) as cEmpCode from KrisImport.." & TabName & " a order by a.UserId"
        ''gsSql = "select * from KrisImport.." & TabName & " order by UserId"
        Dim gDsStaff As New DataSet
        DataSet_Filling(gDsStaff, gsSql)
        Using DataWrite As StreamWriter = New StreamWriter("E:\DotNet2010\KrishCorb_BbPayroll\" & TabName & ".sql", True)
            For Each DtRw As DataRow In gDsStaff.Tables(0).Rows
                If IsDBNull(DtRw("DOB")) Then
                    DtDob = CDate("1950/01/01")
                Else
                    DtDob = DtRw("DOB")
                    If DtDob.Year < 1900 Then
                        DtDob = CDate("1950/01/01")
                    End If
                End If
                If IsDBNull(DtRw("DOJ")) Then
                    DtJoin = CDate("1950/01/01")
                Else
                    DtJoin = DtRw("DOJ")
                    If DtJoin.Year < 1900 Then
                        DtJoin = CDate("1950/01/01")
                    End If
                End If
                If DtRw("cEmpCode").ToString.Trim = "" Then
                    EmpCd = Next_Code(EmpCd, 5)
                    gsSql = "insert into  BbPAGen..PrEmpMas(cDivCode, cEmpCode, cEmpName, ccatg, cDeptCode, cfhname, cDesgName, csex, lbirthdate, " _
                            & "ljoindate, cpfflag, cPfNo, besielig, cesino, cesilocat, cbkacno, nweekoff, bdaflag, cTickNo, cFPfNo, lresigndate, " _
                            & "creason, bWorking, cPayType, cBankCode, cShiftType, cGenCode, cEGrpCode, lPfdate, lEsiDate, cPanNo, cCardNo, cMailId, " _
                            & "cBranCode, cPhone, cMobile, cBankAcNm, cCadre, cNatWrk, cWrkCnCode, cAttnFrom, nEePfPer, nErPfper, nErFpfPer, nEeEsiPer, " _
                            & "nErEsiPer, nEePfCeil, nErPfCeil, bLunchDedu, nLunchBrk, nOtMin, bOtSalCalc) values ('01', '" & Trim(EmpCd) _
                            & "','" & DtRw("Name ") & "','A0','" & DtRw("cDeptCode") & "','" & DtRw("Father") & "','" & DtRw("Designation") _
                            & "','" & IIf(DtRw("Gender").ToString.ToUpper.Trim = "MALE", "M", "F") & "','" & Format(DtDob, "yyyy/MM/dd") _
                            & "','" & Format(DtJoin, "yyyy/MM/dd") & "','A','',0,'','','',1,1,'" _
                            & DtRw("Enroll") & "','','','',1,'C','','R','" & DtRw("cShift") & "', '','','','','" & DtRw("UserId") _
                            & "','','AA','','" & DtRw("Mobile") & "','','S', 'B', '','R', 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,0)"
                    LineInsertAdapeter(gsSql)
                    DataWrite.WriteLine(gsSql)
                    gsSql = "insert into BbPAGen..PrEmpPer(cEmpCode, cAdd1, cAdd2, cAdd3, cCityName, cPinCode, " _
                            & "cStateName, cQual, cBlood, nExpYear, nExpMonth, cConPerson, cPerMail, cPerMobile, " _
                            & "cComAdd1, cComAdd2, cComAdd3, cComCity, cComState, cComPin) values('" _
                            & Trim(EmpCd) & "','','','','','','','','',0,0,'','','','','','','','','') "
                    LineInsertAdapeter(gsSql)
                    DataWrite.WriteLine(gsSql)
                Else
                    gsSql = "Update BbPAGen..PrEmpMas set cEmpName = '" & DtRw("Name ") & "', cDeptCode = '" & DtRw("cDeptCode") _
                            & "', cfhname = '" & DtRw("Father") & "', cDesgName = '" & DtRw("Designation") _
                            & "', csex = '" & IIf(DtRw("Gender").ToString.ToUpper.Trim = "MALE", "M", "F") & "', lbirthdate = '" & Format(DtDob, "yyyy/MM/dd") _
                            & "', ljoindate = '" & Format(DtJoin, "yyyy/MM/dd") & "', cTickNo = '" & DtRw("Enroll") & "', cGenCode = '" & DtRw("cShift") _
                            & "', cCardNo = '" & DtRw("UserId") & "', cBranCode = 'AA', cMobile = '" & DtRw("Mobile") _
                            & "', cAttnFrom = 'R' where cEmpCode = '" & DtRw("cEmpCode").ToString.Trim & "'"
                    LineInsertAdapeter(gsSql)
                    DataWrite.WriteLine(gsSql)

                End If


                'gsSql = "Update KrisImport.." & TabName & " set cEmpCode = '" & EmpCd & "' where UserId = '" & DtRw("UserId") & "'"
                'LineUpdateAdapeter(gsSql)
            Next

        End Using
        MessageBox.Show("Successfully Inserted...")
    End Sub
End Class