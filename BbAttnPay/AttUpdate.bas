
Module AutoUpdate
    Public ParameterDs As New DataSet
    Dim TbPubShift As DataTable
    Dim PubRws As DataRow
    Dim SeekRow() As DataRow
    Dim PrmSeek() As DataRow
    Dim TotalMinuteAttn, SfSfMin As Integer
    Dim AcSt, AcEd As Date
    Dim ShiftCur As String
    Dim QryCd, ComSt As String
    Dim StDt, EdDt As Date
    Dim LateInFlag, EarlyOutFlag As String
    Dim ResAtt As String
    Dim DayType, LvDay As String
    Dim HlDay, WkDay, OdDay As String
    Dim LateInMin, LateOut_OTMin, OtMinMinute As Integer
    Dim EarlyInMin, EarlOutMin As Integer
    Dim PermisMin, ODutyMin As Integer
    Dim PermisFlag, ODutyFlag As String
    Dim DummyGssql As String
    Dim InMin, TotMin As Integer
    Dim InOutDocNo As Integer
    Dim pbEmpCd As String
    Dim SfCd, PnPn As String
    Dim AtDate As Date
    Dim InDate, OutDate As Date
    Dim DlyMaxDt, DlyTmpDt As Date
    Dim QrQr As String
    Dim ParamOutMax As Integer
    Dim GssqlResult As Integer
    Dim OtAllowedFlag, LunchBrkDeduction As Boolean
    Dim LunchBrkAlw, LunchBrkTake As Integer
    Dim LastOutTm As Date
    Dim AboveTwoPunch As Boolean
    Dim TmpOtMin As Single
    Dim BeetweenPunch As Integer
    Dim DlyBranCd As String
    Dim SeekShiftNearMinute, SeekPunchStartMin As Integer
    Dim SalHour, SalMin As Single
    Dim SalErIn, SalLtOut As Integer
    Dim SalInTime, SalOutTime As Date
    Dim AttnFrom As String
    Dim ShiftActHour As Single
    'Dim SbCnt As Integer


    Public Sub AttnShiftGridStucture()
        TbPubShift = New DataTable("ShiftMaster")
        TbPubShift.Columns.Add(New DataColumn("SfSfCode", GetType(String)))
        TbPubShift.Columns.Add(New DataColumn("SfSfFilter", GetType(String)))
        TbPubShift.Columns.Add(New DataColumn("SfSfName", GetType(String)))
        TbPubShift.Columns.Add(New DataColumn("SfStart", GetType(String)))
        TbPubShift.Columns.Add(New DataColumn("SfEnd", GetType(String)))
        TbPubShift.Columns.Add(New DataColumn("SfDuration", GetType(Single)))
        TbPubShift.Columns.Add(New DataColumn("SfLunBrkMin", GetType(Single)))
        TbPubShift.Columns.Add(New DataColumn("SfLunStart", GetType(String)))
        TbPubShift.Columns.Add(New DataColumn("SfLunEnd", GetType(String)))
        TbPubShift.Columns.Add(New DataColumn("SfDayCalc", GetType(String)))
        TbPubShift.Columns.Add(New DataColumn("SfAlice", GetType(String)))
        TbPubShift.Columns.Add(New DataColumn("SfOtAllowed", GetType(Boolean)))
        TbPubShift.Columns.Add(New DataColumn("SfOtMin", GetType(String)))
        TbPubShift.Columns.Add(New DataColumn("SfStartMin", GetType(Single)))
    End Sub

    Public Sub AttnGridFill()
        'PARAMETER INSALICE
        gsSql = "select * from BbAtten..PrAttParam where cDivCode = '" & DivCode & "' "
        Call DataSet_Filling(ParameterDs, gsSql)

        'CURRENT SHIFT TIMES    
        gsSql = "select * from BbAtten..PrShiftMas a order by a.cShift "
        Dim gDataSetSft As New DataSet
        Call DataSet_Filling(gDataSetSft, gsSql)
        For Each dSrow As DataRow In gDataSetSft.Tables(0).Rows
            PubRws = TbPubShift.NewRow()
            PubRws.Item("SfSfCode") = dSrow("cShift").ToString.Trim
            PubRws.Item("SfSfFilter") = Strings.Left(dSrow("cShift").ToString.Trim, 2)
            PubRws.Item("SfSfName") = dSrow("cShiftName").ToString.Trim
            PubRws.Item("SfStart") = dSrow("cStTime").ToString.Trim
            PubRws.Item("SfEnd") = dSrow("cEdTime").ToString.Trim
            PubRws.Item("SfDuration") = dSrow("nDurTime").ToString.Trim
            PubRws.Item("SfLunBrkMin") = dSrow("nMBrkTime").ToString.Trim
            PubRws.Item("SfLunStart") = dSrow("cMBrkFr").ToString.Trim
            PubRws.Item("SfLunEnd") = dSrow("cMBrkTo").ToString.Trim
            PubRws.Item("SfDayCalc") = dSrow("cDayCalc").ToString.Trim
            PubRws.Item("SfAlice") = dSrow("cAlice").ToString.Trim
            PubRws.Item("SfOtAllowed") = dSrow("cOtAllowed")
            PubRws.Item("SfOtMin") = dSrow("nOtMinimum")
            PubRws.Item("SfStartMin") = TimeConvertMinute(dSrow("cStTime").ToString.Trim)
            TbPubShift.Rows.Add(PubRws)
        Next
    End Sub

    Public Sub DailyAtt(ByVal EmpEmp As String, ByVal DlyAttnDate As Date)
        PrmSeek = ParameterDs.Tables(0).Select("cDivCode = '" & DivCode & "'")
        ShiftCur = ""
        DayType = ""
        LateInFlag = ""
        EarlyOutFlag = ""
        ResAtt = ""
        LvDay = ""
        HlDay = ""
        WkDay = ""
        OdDay = ""
        OtAllowedFlag = False
        ResAtt = "A"
        OtMinMinute = 0
        TotalMinuteAttn = 0
        LateInMin = 0
        LateOut_OTMin = 0
        EarlOutMin = 0
        EarlyInMin = 0
        PermisMin = 0
        ODutyMin = 0
        LunchBrkAlw = 0
        LunchBrkTake = 0
        PermisFlag = ""
        PermisMin = 0
        ODutyFlag = ""
        ODutyMin = 0
        DlyBranCd = ""
        SalMin = 0
        SalHour = 0
        SalErIn = 0
        SalLtOut = 0
        AttnFrom = "R"
        ShiftActHour = 8


        'EMPLOYEE'S IMPORTANT DATA READ
        gsSql = "exec BbAtten..sp_Daily_Frm '" & Format(DlyAttnDate, "yyyy/MM/dd") & "','" & EmpEmp & "' "
        Dim gDataSetEmpMas As New DataSet
        Call DataSet_Filling(gDataSetEmpMas, gsSql)
        For Each dSrow As DataRow In gDataSetEmpMas.Tables(0).Rows
            If Weekday(DlyAttnDate) = dSrow("nWeekOff") Then WkDay = "W"
            LunchBrkDeduction = dSrow("bLunchDedu")
            LunchBrkAlw = Val(dSrow("nLunchBrk"))    'LUNCH BREAK Minute
            OtMinMinute = Val(dSrow("nOtMin"))      'OT MINIMUM
            OtAllowedFlag = dSrow("bOtSalCalc")
            DlyBranCd = dSrow("cBranCode")
            'N.F.H.
            If dSrow("cHoliElig") = "Y" Then
                HlDay = "H"
            End If
            'LEAVE 
            LvDay = dSrow("cLeavDay").ToString.Trim
            'PERMISSION
            PermisFlag = dSrow("cPermCalc")
            PermisMin = dSrow("nPermMin")
            'ON DUTY ELIGIBLE
            If dSrow("cDoElig") = "Y" Then
                OdDay = "D"
            End If
            'ON DUTY
            ODutyFlag = dSrow("cOnDutyCalc")
            ODutyMin = dSrow("nOnDutyMin")
            ShiftCur = dSrow("nCurrShift")
            AttnFrom = dSrow("cAttnFrom")
            Exit For
        Next

        'SHIFT TIME OT, LUNCH BREAK TIME READ
        SeekRow = TbPubShift.Select("SfSfCode = '" & ShiftCur.Trim & "' ", "SfSfCode")                'SeekRow(0).Item("")
        If SeekRow.Length > 0 Then
            AcSt = CDate(Format(DlyAttnDate, "yyyy/MM/dd") & " " & SeekRow(0).Item("SfStart"))
            AcEd = CDate(Format(DlyAttnDate, "yyyy/MM/dd") & " " & SeekRow(0).Item("SfEnd"))
            If SeekRow(0).Item("SfDayCalc") = "N" Then
                AcSt = AcSt.AddDays(1)
                AcEd = AcEd.AddDays(1)
            End If
            If AcSt > AcEd Then AcEd = AcEd.AddDays(1)
            SfSfMin = SeekRow(0).Item("SfDuration")   'Ps("nDurTime")
            ShiftActHour = SfSfMin / 60.0
        Else
            Exit Sub
        End If


        'IN OUT PUNCH CHECKING
        AboveTwoPunch = False
        gsSql = "select * from BbAtten..PrInOutPun where cEmpCode = '" & EmpEmp _
                & "' and lAttDate = '" & Format(DlyAttnDate, "yyyy/MM/dd") & "' order by nDayPun "
        Dim gDataSetInOut As New DataSet
        Call DataSet_Filling(gDataSetInOut, gsSql)
        If gDataSetInOut.Tables(0).Rows.Count > 0 Then
            For Each dSrow As DataRow In gDataSetInOut.Tables(0).Rows
                If dSrow("nDayPun") = 1 Then
                    StDt = dSrow("cInTime")
                    EdDt = dSrow("cOutTime")
                    'LastOutTm = dSrow("cOutTime")
                Else
                    If StDt > dSrow("cInTime") Then StDt = dSrow("cInTime")
                    If EdDt < dSrow("cOutTime") Then EdDt = dSrow("cOutTime")
                    LunchBrkTake += DateDiff(DateInterval.Minute, LastOutTm, dSrow("cInTime"))
                    AboveTwoPunch = True
                End If
                LastOutTm = dSrow("cOutTime")   'PREVIOUS OUT PUNCH TAKEN FOR BRAKE TIME CALCULATION

                'ACTUAL SALARY TIME CALCULATE
                SalInTime = dSrow("cInTime")
                SalOutTime = dSrow("cOutTime")
                SalMin += DateDiff(DateInterval.Minute, SalInTime, SalOutTime)
                SalErIn = SalInTime.Minute
                SalLtOut = SalOutTime.Minute
                If SalErIn <= 10 Then
                    SalMin += SalErIn
                Else
                    SalMin -= (60 - SalErIn)
                End If
                If SalLtOut > 54 Then
                    SalMin += (60 - SalLtOut)
                Else
                    SalMin -= SalLtOut
                End If
            Next

            'ACTUAL BREAK TIME TAKEN - ALLOWED BREAK TIME MINUS
            If LunchBrkTake > LunchBrkAlw And LunchBrkAlw > 0 Then
                LunchBrkTake = LunchBrkTake - LunchBrkAlw
                'Else
                '    LunchBrkTake = 0
            End If

            If SalMin > LunchBrkTake Then
                SalMin -= LunchBrkTake
            End If

            If SalMin > 56 Then
                SalHour = Math.Round(SalMin / 60, 0)
            End If


            If PrmSeek(0).Item("cInCalc").ToString.Trim = "S" Then
                If StDt > AcSt Then
                    If DateDiff(DateInterval.Minute, AcSt, StDt) <= Val(PrmSeek(0).Item("nGraceIn")) Then StDt = AcSt
                End If
            End If



            'LATE IN CHECKING
            LateInFlag = "N"
            If StDt > AcSt Then
                LateInMin = DateDiff(DateInterval.Minute, AcSt, StDt)
                LateInFlag = "Y"
            ElseIf StDt < AcSt Then
                'If DateDiff(DateInterval.Minute, StDt, AcSt) < OtMinMinute Then
                '    StDt = AcSt
                'End If
                EarlyInMin = DateDiff(DateInterval.Minute, StDt, AcSt)
            End If

            'EARLY OUT CHECKING
            AcEd = AcEd.AddMinutes(-Val(PrmSeek(0).Item("nGraceOut")))
            EarlyOutFlag = "N"



            'TOAL MINUTE WORKING
            TotalMinuteAttn = DateDiff(DateInterval.Minute, StDt, EdDt)

            'If EdDt < AcEd Then
            '    EarlOutMin = DateDiff(DateInterval.Minute, EdDt, AcEd)
            '    EarlyOutFlag = "Y"
            'End If
            AcEd = AcEd.AddMinutes(Val(PrmSeek(0).Item("nGraceOut")))
            If (TotalMinuteAttn + LateInMin) < SfSfMin Then
                EarlOutMin = SfSfMin - (TotalMinuteAttn + LateInMin)
            End If

        End If

        'PERMISSION ADJUST
        If PermisFlag = "S" Then
            TotalMinuteAttn += PermisMin
            If LateInMin > PermisMin Then
                LateInMin -= PermisMin
            Else
                LateInMin = 0
            End If
        ElseIf PermisFlag = "E" Then
            TotalMinuteAttn += PermisMin
            If EarlOutMin > PermisMin Then
                EarlOutMin -= PermisMin
            Else
                EarlOutMin = 0
            End If
        ElseIf PermisFlag = "M" Then
            If LunchBrkTake > PermisMin Then
                LunchBrkTake -= PermisMin
            Else
                LunchBrkTake = 0
            End If
        End If

        'ONDUTY TIME BASIS ADJUSTMENT
        If ODutyFlag = "S" Then
            TotalMinuteAttn += ODutyMin
            If LateInMin > ODutyMin Then
                LateInMin -= ODutyMin
            Else
                LateInMin = 0
            End If
        ElseIf ODutyFlag = "E" Then
            TotalMinuteAttn += ODutyMin
            If EarlOutMin > ODutyMin Then
                EarlOutMin -= ODutyMin
            Else
                EarlOutMin = 0
            End If
        ElseIf ODutyFlag = "M" Then
            If LunchBrkTake > ODutyMin Then
                LunchBrkTake -= ODutyMin
            Else
                LunchBrkTake = 0
            End If
        End If

        
        'REGULAR TYPE ATTENDANCE DECESION OT, HALF DAY OT, LATE IN, EARLY OUT - CALCULATION
        If TotalMinuteAttn >= (SfSfMin - 60) Then 'minimum 400 minute for full day attendance
            ResAtt = "X"
            If OtMinMinute > 0 Then
                If WkDay = "W" Or HlDay = "H" Then
                    LateOut_OTMin = TotalMinuteAttn
                Else
                    If TotalMinuteAttn - SfSfMin > OtMinMinute Then
                        LateOut_OTMin = TotalMinuteAttn - SfSfMin
                    End If
                End If
            End If
            If LunchBrkTake > 75 Then
                LateOut_OTMin = LateOut_OTMin - LunchBrkTake
                If LateOut_OTMin < 0 Then LateOut_OTMin = 0
            End If
        ElseIf TotalMinuteAttn >= ((SfSfMin / 2) - 30) Then
            If LateInMin < EarlOutMin Then
                ResAtt = "XL"
                If (SfSfMin / 2) > (TotalMinuteAttn + LateInMin) Then
                    EarlOutMin = (SfSfMin / 2) - (TotalMinuteAttn + LateInMin)
                Else
                    EarlOutMin = 0
                End If
                If OtMinMinute > 0 Then 'above half day working time is OT
                    If WkDay = "W" Or HlDay = "H" Then
                        LateOut_OTMin = TotalMinuteAttn
                    Else
                        If TotalMinuteAttn - ((SfSfMin / 2) - 30) > OtMinMinute Then
                            LateOut_OTMin = TotalMinuteAttn - ((SfSfMin / 2))
                        End If
                    End If
                End If
            Else
                ResAtt = "LX"
                If (SfSfMin / 2) > (TotalMinuteAttn + EarlOutMin) Then
                    LateInMin = (SfSfMin / 2) - (TotalMinuteAttn + EarlOutMin)
                Else
                    LateInMin = 0
                End If
                If OtMinMinute > 0 Then 'above half day working time is OT
                    If WkDay = "W" Or HlDay = "H" Then
                        LateOut_OTMin = TotalMinuteAttn
                    Else
                        If TotalMinuteAttn - ((SfSfMin / 2) - 30) > OtMinMinute Then
                            LateOut_OTMin = TotalMinuteAttn - ((SfSfMin / 2))
                        End If
                    End If
                End If
            End If
        ElseIf ResAtt = "A" Then
            LateOut_OTMin = TotalMinuteAttn
        End If
        If LateOut_OTMin < 0 Then LateOut_OTMin = 0

        'OT REAL CALCULATE
        If ResAtt = "X" Or ResAtt = "XL" Or ResAtt = "LX" Then
            If OtAllowedFlag = True Then
                If OtMinMinute > 0 Then
                    If LateOut_OTMin >= OtMinMinute Then
                        TmpOtMin = Int(LateOut_OTMin / OtMinMinute)
                        TmpOtMin = OtMinMinute * TmpOtMin
                        If (LateOut_OTMin - TmpOtMin) >= (OtMinMinute - 6) Then
                            TmpOtMin += OtMinMinute
                        End If
                        LateOut_OTMin = TmpOtMin
                    Else
                        LateOut_OTMin = 0
                    End If
                End If
            Else
                LateOut_OTMin = 0
            End If
        ElseIf ResAtt = "A" Then
            If OtAllowedFlag = True Then
                If OtMinMinute > 0 Then
                    If LateOut_OTMin >= OtMinMinute Then
                        TmpOtMin = Int(LateOut_OTMin / OtMinMinute)
                        TmpOtMin = OtMinMinute * TmpOtMin
                        If (LateOut_OTMin - TmpOtMin) >= (OtMinMinute - 6) Then
                            TmpOtMin += OtMinMinute
                        End If
                        LateOut_OTMin = TmpOtMin
                    Else
                        LateOut_OTMin = 0
                    End If
                End If
            Else
                LateOut_OTMin = 0
            End If
        End If



        '--nattcalc = 1, 5, 8,9,10,11,16, 17, 19, 20
        '--nAttType = 1,2,3,4,6,7,8,9,10,11,12,13,14,15,16,17,8,19
        '--nDayValid = 0,1,2


        'VALIDATE and UPDATE RESULT'''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
        gsSql = "Update BbAtten..PrDlyAttn set "
        QryCd = ""
        ComSt = ""
        If ResAtt = "A" And TotalMinuteAttn <= 0 Then
            DayType = HlDay.Trim & WkDay.Trim & LvDay.Trim & OdDay.Trim
            DayType = DayType.Trim
            If DayType.Trim = "" Then
                QryCd = " nAttCalc = 10, nAttType = 10, nDayValid = 0, cLEStat = 'N'"
            ElseIf DayType.Trim = "H" Then     'HOLIDAY
                QryCd = " nAttCalc = 9, nAttType = 9, nDayValid = 0, cLEStat = 'N'"
            ElseIf DayType.Trim = "W" Then     'WEEKLY OFF
                QryCd = " nAttCalc = 8, nAttType = 8, nDayValid = 0, cLEStat = 'N'"
            ElseIf DayType.Trim = "T" Then     'FULLDAY LEAVE
                QryCd = " nAttCalc = 11, nAttType = 11, nDayValid = 0, cLEStat = 'N'"
            ElseIf DayType.Trim = "F" Then     'FIRST HALF LEAVE
                QryCd = " nAttCalc = 2, nAttType = 2, nDayValid = 0, cLEStat = 'N'"
            ElseIf DayType.Trim = "S" Then     'SECOND HALF LEAVE
                QryCd = " nAttCalc = 3, nAttType = 3, nDayValid = 0, cLEStat = 'N'"
            ElseIf DayType.Trim = "D" Then     'ON DYTY
                QryCd = " nAttCalc = 7, nAttType = 7, nDayValid = 2, cLEStat = 'N'"
            ElseIf DayType.Trim = "WT" Or DayType.Trim = "WF" Or DayType.Trim = "WS" Then     'LEAVE AND WEEKLY OFF
                If PrmSeek(0).Item("cSLWA") = "L" Then
                    QryCd = " nAttCalc = 11, nAttType = 11, nDayValid = 0, cLEStat = 'N'"
                Else
                    QryCd = " nAttCalc = 8, nAttType = 8, nDayValid = 0, cLEStat = 'N'"
                End If
            ElseIf DayType.Trim = "HT" Or DayType.Trim = "HF" Or DayType.Trim = "HS" Then     'LEAVE AND HOLIDAY
                If PrmSeek(0).Item("cSLHA") = "L" Then
                    QryCd = " nAttCalc = 11, nAttType = 11, nDayValid = 0, cLEStat = 'N'"
                Else
                    QryCd = " nAttCalc = 9, nAttType = 9, nDayValid = 0, cLEStat = 'N'"
                End If
            ElseIf DayType.Trim = "TD" Or DayType.Trim = "FD" Or DayType.Trim = "SD" Then     'LEAVE AND ON DUTY
                QryCd = " nAttCalc = 7, nAttType = 7, nDayValid = 2, cLEStat = 'N'"
            ElseIf DayType.Trim = "HWT" Or DayType.Trim = "HWF" Or DayType.Trim = "HWS" Then     'LEAVE AND HOLIDAY AND WEEKLY OFF
                If PrmSeek(0).Item("cSAA") = "L" Then
                    QryCd = " nAttCalc = 11, nAttType = 11, nDayValid = 0, cLEStat = 'N'"
                ElseIf PrmSeek(0).Item("cSAA") = "W" Then
                    QryCd = " nAttCalc = 8, nAttType = 8, nDayValid = 0, cLEStat = 'N'"
                Else
                    QryCd = " nAttCalc = 9, nAttType = 9, nDayValid = 0, cLEStat = 'N'"
                End If
            ElseIf DayType.Trim = "HW" Then     'HOLIDAY & WEEKLY OFF
                QryCd = " nAttCalc = 21, nAttType = 21, nDayValid = 0, cLEStat = 'N'"
            Else    'ALL CONDITION NOT SAFISTY
                If InStr(1, DayType.Trim, "D", vbBinaryCompare) > 0 Then   'ON DUTY
                    QryCd = " nAttCalc = 7, nAttType = 7, nDayValid = 2, cLEStat = 'N'"
                End If
            End If
            QryCd = QryCd & " "
        Else
            '-----------------------------------------------------------------------------------
            'PUCH ACCEPT MEAN
            DayType = HlDay.Trim & WkDay.Trim & LvDay.Trim
            DayType = DayType.Trim
            If DayType.Trim = "" Or DayType.Trim = "F" Or DayType.Trim = "S" Then
                If ResAtt = "X" Then
                    If LateInMin <= 300 Then
                        QryCd = " nAttCalc = 1, nAttType = 1, nDayValid = 2, cLEStat = 'N'"
                    Else
                        QryCd = " nAttCalc = 6, nAttType = 6, nDayValid = 0, cLEStat = 'Y'"
                    End If
                ElseIf ResAtt = "LX" Then
                    QryCd = " nAttCalc = 2, nAttType = 2, nDayValid = 1, cLEStat = 'Y'"
                ElseIf ResAtt = "XL" Then
                    QryCd = " nAttCalc = 3, nAttType = 3, nDayValid = 1, cLEStat = 'Y'"
                Else
                    QryCd = " nAttCalc = 10, nAttType = 4, nDayValid = 0, cLEStat = 'Y'"
                End If

            ElseIf DayType.Trim = "H" Then     'HOLIDAY
                If PrmSeek(0).Item("cSPH") = "P" Then
                    If ResAtt = "X" Then
                        If LateInMin <= 300 Then
                            QryCd = " nAttCalc = 1, nAttType = 14, nDayValid = 2, cLEStat = 'N'"
                        Else
                            QryCd = " nAttCalc = 6, nAttType = 14, nDayValid = 0, cLEStat = 'N'"
                        End If

                    ElseIf ResAtt = "LX" Then
                        QryCd = " nAttCalc = 2, nAttType = 14, nDayValid = 1, cLEStat = 'Y'"
                    ElseIf ResAtt = "XL" Then
                        QryCd = " nAttCalc = 3, nAttType = 14, nDayValid = 1, cLEStat = 'Y'"
                    Else
                        QryCd = " nAttCalc = 10, nAttType = 14, nDayValid = 0, cLEStat = 'Y'"
                    End If

                ElseIf PrmSeek(0).Item("cSPH") = "C" Then
                    QryCd = " nAttCalc = 19, nAttType = 14, nDayValid = 0, cLEStat = 'N'"
                    ComSt = ResAtt
                Else
                    QryCd = " nAttCalc = 9, nAttType = 14, nDayValid = 0, cLEStat = 'N'"
                End If
            ElseIf DayType.Trim = "W" Then     'WEEKLY OFF
                If PrmSeek(0).Item("cSPW") = "P" Then
                    If ResAtt = "X" Then
                        If LateInMin <= 300 Then
                            QryCd = " nAttCalc = 1, nAttType = 13, nDayValid = 2, cLEStat = 'N'"
                        Else
                            QryCd = " nAttCalc = 6, nAttType = 13, nDayValid = 0, cLEStat = 'N'"
                        End If

                    ElseIf ResAtt = "LX" Then
                        QryCd = " nAttCalc = 2, nAttType = 13, nDayValid = 1, cLEStat = 'Y'"
                    ElseIf ResAtt = "XL" Then
                        QryCd = " nAttCalc = 3, nAttType = 13, nDayValid = 1, cLEStat = 'Y'"
                    Else
                        QryCd = " nAttCalc = 10, nAttType = 13, nDayValid = 0, cLEStat = 'Y'"
                    End If

                ElseIf PrmSeek(0).Item("cSPW") = "C" Then
                    QryCd = " nAttCalc = 19, nAttType = 13, nDayValid = 0, cLEStat = 'N'"
                    ComSt = ResAtt
                Else
                    QryCd = " nAttCalc = 8, nAttType = 13, nDayValid = 0, cLEStat = 'N'"
                End If
            ElseIf DayType.Trim = "HW" Then     'HOLIDAY & WEEKLY OFF
                If PrmSeek(0).Item("cSPW") = "P" Then
                    If ResAtt = "X" Then
                        If LateInMin <= 300 Then
                            QryCd = " nAttCalc = 1, nAttType = 15, nDayValid = 2, cLEStat = 'N'"
                        Else
                            QryCd = " nAttCalc = 6, nAttType = 15, nDayValid = 0, cLEStat = 'N'"
                        End If

                    ElseIf ResAtt = "LX" Then
                        QryCd = " nAttCalc = 2, nAttType = 15, nDayValid = 1, cLEStat = 'Y'"
                    ElseIf ResAtt = "XL" Then
                        QryCd = " nAttCalc = 3, nAttType = 15, nDayValid = 1, cLEStat = 'Y'"
                    Else
                        QryCd = " nAttCalc = 10, nAttType = 15, nDayValid = 0, cLEStat = 'Y'"
                    End If

                ElseIf PrmSeek(0).Item("cSPW") = "C" Then
                    QryCd = " nAttCalc = 19, nAttType = 15, nDayValid = 0, cLEStat = 'N'"
                    ComSt = ResAtt
                Else
                    QryCd = " nAttCalc = 8, nAttType = 15, nDayValid = 0, cLEStat = 'N'"
                End If
            ElseIf DayType.Trim = "T" Then     'LEAVE DAY
                If PrmSeek(0).Item("cSPL") = "P" Then
                    If ResAtt = "X" Then
                        If LateInMin <= 300 Then
                            QryCd = " nAttCalc = 1, nAttType = 11, nDayValid = 2, cLEStat = 'N'"
                        Else
                            QryCd = " nAttCalc = 6, nAttType = 11, nDayValid = 0, cLEStat = 'N'"
                        End If
                    ElseIf ResAtt = "LX" Then
                        QryCd = " nAttCalc = 2, nAttType = 11, nDayValid = 1, cLEStat = 'Y'"
                    ElseIf ResAtt = "XL" Then
                        QryCd = " nAttCalc = 3, nAttType = 11, nDayValid = 1, cLEStat = 'Y'"
                    Else
                        QryCd = " nAttCalc = 10, nAttType = 11, nDayValid = 0, cLEStat = 'Y'"
                    End If

                ElseIf PrmSeek(0).Item("cSPL") = "C" Then
                    QryCd = " nAttCalc = 19, nAttType = 11, nDayValid = 0, cLEStat = 'N'"
                    ComSt = ResAtt
                Else
                    QryCd = " nAttCalc = 11, nAttType = 11, nDayValid = 0, cLEStat = 'N'"
                End If

            ElseIf DayType.Trim = "WT" Or DayType.Trim = "WF" Or DayType.Trim = "WS" Then     'LEAVE AND WEEKLY OFF
                If PrmSeek(0).Item("cSLWP") = "P" Then
                    If ResAtt = "X" Then
                        If LateInMin <= 300 Then
                            QryCd = " nAttCalc = 1, nAttType = 13, nDayValid = 2, cLEStat = 'N'"
                        Else
                            QryCd = " nAttCalc = 6, nAttType = 13, nDayValid = 0, cLEStat = 'N'"
                        End If

                    ElseIf ResAtt = "LX" Then
                        QryCd = " nAttCalc = 2, nAttType = 13, nDayValid = 1, cLEStat = 'Y'"
                    ElseIf ResAtt = "XL" Then
                        QryCd = " nAttCalc = 3, nAttType = 13, nDayValid = 1, cLEStat = 'Y'"
                    Else
                        QryCd = " nAttCalc = 10, nAttType = 13, nDayValid = 0, cLEStat = 'Y'"
                    End If

                ElseIf PrmSeek(0).Item("cSLWP") = "C" Then
                    QryCd = " nAttCalc = 19, nAttType = 13, nDayValid = 0, cLEStat = 'N'"
                    ComSt = ResAtt
                ElseIf PrmSeek(0).Item("cSLWP") = "L" Then
                    QryCd = " nAttCalc = 11, nAttType = 13, nDayValid = 0, cLEStat = 'N'"
                Else
                    QryCd = " nAttCalc = 8, nAttType = 13, nDayValid = 0, cLEStat = 'N'"
                End If

            ElseIf DayType.Trim = "HT" Or DayType.Trim = "HF" Or DayType.Trim = "HS" Then     'LEAVE AND HOLIDAY
                If PrmSeek(0).Item("cSLHP") = "P" Then
                    If ResAtt = "X" Then
                        If LateInMin <= 300 Then
                            QryCd = " nAttCalc = 1, nAttType = 14, nDayValid = 2, cLEStat = 'N'"
                        Else
                            QryCd = " nAttCalc = 6, nAttType = 14, nDayValid = 0, cLEStat = 'N'"
                        End If
                    ElseIf ResAtt = "LX" Then
                        QryCd = " nAttCalc = 2, nAttType = 14, nDayValid = 1, cLEStat = 'Y'"
                    ElseIf ResAtt = "XL" Then
                        QryCd = " nAttCalc = 3, nAttType = 14, nDayValid = 1, cLEStat = 'Y'"
                    Else
                        QryCd = " nAttCalc = 10, nAttType = 14, nDayValid = 0, cLEStat = 'Y'"
                    End If

                ElseIf PrmSeek(0).Item("cSLHP") = "C" Then
                    QryCd = " nAttCalc = 19, nAttType = 14, nDayValid = 0, cLEStat = 'N'"
                    ComSt = ResAtt
                ElseIf PrmSeek(0).Item("cSLHP") = "L" Then
                    QryCd = " nAttCalc = 11, nAttType = 14, nDayValid = 0, cLEStat = 'N'"
                Else
                    QryCd = " nAttCalc = 9, nAttType = 14, nDayValid = 0, cLEStat = 'N'"
                End If
            ElseIf DayType.Trim = "HWT" Or DayType.Trim = "HWF" Or DayType.Trim = "HWS" Then     'LEAVE AND HOLIDAY AND WEEKLY OFF
                If PrmSeek(0).Item("cSAP") = "P" Then
                    If ResAtt = "X" Then
                        If LateInMin <= 300 Then
                            QryCd = " nAttCalc = 1, nAttType = 15, nDayValid = 2, cLEStat = 'N'"
                        Else
                            QryCd = " nAttCalc = 6, nAttType = 15, nDayValid = 2, cLEStat = 'N'"
                        End If
                    ElseIf ResAtt = "LX" Then
                        QryCd = " nAttCalc = 2, nAttType = 15, nDayValid = 1, cLEStat = 'Y'"
                    ElseIf ResAtt = "XL" Then
                        QryCd = " nAttCalc = 3, nAttType = 15, nDayValid = 1, cLEStat = 'Y'"
                    Else
                        QryCd = " nAttCalc = 10, nAttType = 15, nDayValid = 0, cLEStat = 'Y'"
                    End If

                ElseIf PrmSeek(0).Item("cSAP") = "C" Then
                    QryCd = " nAttCalc = 19, nAttType = 15, nDayValid = 0, cLEStat = 'N'"
                    ComSt = ResAtt
                ElseIf PrmSeek(0).Item("cSAP") = "L" Then
                    QryCd = " nAttCalc = 11, nAttType = 15, nDayValid = 0, cLEStat = 'N'"
                ElseIf PrmSeek(0).Item("cSAP") = "W" Then
                    QryCd = " nAttCalc = 8, nAttType = 15, nDayValid = 0, cLEStat = 'N'"
                Else
                    QryCd = " nAttCalc = 9, nAttType = 15, nDayValid = 0, cLEStat = 'N'"
                End If
            End If
        End If

        'MISSING DATA INSERT 
        LineInsertAdapeter("EXEC BbAtten..sp_Daily_Att_MissedInsert '" & EmpEmp.Trim & "','" & Format(DlyAttnDate, "yyyy/MM/dd") & "'")


        'attendance update
        If QryCd.Trim <> "" Then
            gsSql = gsSql & QryCd & ", "
        End If

        If LunchBrkTake < 0 Then LunchBrkTake = 0
        gsSql = gsSql & " nTotMin = " & TotalMinuteAttn & ", nBrkTm = " & LunchBrkTake _
                & ", nErIn = " & EarlyInMin & ", nErOut = " & EarlOutMin & ", nLtIn = " & LateInMin _
                & ", nOtMin = " & LateOut_OTMin & ", nPermMin = " & PermisMin _
                & ", nOdMin = " & ODutyMin & ", nSalHour = " & SalHour _
                & " where cEmpCode = '" & EmpEmp & "' and lAttDate = '" & Format(DlyAttnDate, "yyyy/MM/dd") & "' "
        LineUpdateAdapeter(gsSql)
        gsSql = "update BbAtten..PrInOutPun set cPost = 'Y' where cEmpCode = '" & EmpEmp _
                & "' and lAttDate = '" & Format(DlyAttnDate, "yyyy/MM/dd") & "' "
        LineUpdateAdapeter(gsSql)
        GssqlResult = 0

        gsSql = "select isnull(lLeaveDate,'') from BbAtten..PrCompWork where cEmpCode = '" & EmpEmp & "' and lCompDate = '" & Format(DlyAttnDate, "yyyy/MM/dd") & "' "
        Dim gDataSetComp As New DataSet
        Call DataSet_Filling(gDataSetComp, gsSql)
        If gDataSetComp.Tables(0).Rows.Count > 0 Then
            If Year(gDataSetComp.Tables(0).Rows(0).Item(0)) > 2005 Then
                GssqlResult = 1
            End If
        End If
        If GssqlResult = 0 Then
            gsSql = "delete BbAtten..PrCompWork where cEmpCode = '" & EmpEmp & "' and lCompDate = '" _
                    & Format(DlyAttnDate, "yyyy/MM/dd") & "' and year(lLeaveDate) < 2005 "
            LineDeleteAdapeter(gsSql)
        End If
        If ComSt.Trim <> "" And GssqlResult = 0 Then
            gsSql = "Insert into BbAtten..PrCompWork(cEmpCode, lCompDate, cWork, lLeaveDate) values('" _
                    & EmpEmp & "','" & Format(DlyAttnDate, "yyyy/MM/dd") & "','"
            If ComSt.Trim = "X" Then
                gsSql = gsSql & "X', '' )"
            Else
                gsSql = gsSql & "H', '' )"
            End If
            LineInsertAdapeter(gsSql)
        End If
    End Sub

    Public Sub StgOne(ByVal EmpEmpCode As String)
        PrmSeek = ParameterDs.Tables(0).Select("cDivCode = '" & DivCode & "'")
        'parameter read
        ParamOutMax = 1501  'Maximum Punch Time
        BeetweenPunch = 2   'BETWEEN PUNCH TIME
        If PrmSeek.Length > 0 Then
            BeetweenPunch = PrmSeek(0).Item("nBetPunch")
            If PrmSeek(0).Item("nOutAcc") > 500 Then
                ParamOutMax = PrmSeek(0).Item("nOutAcc")
            End If
        End If

        'ALL - ALL EMPLOYEE DATE TAKEN ELSE PARTICULAR EMPLOYE'S GEN PUNCH TAKEN
        If EmpEmpCode.Trim = "ALL" Then
            QrQr = ""
        Else
            QrQr = " a.cEmpCode = '" & EmpEmpCode.Trim & "' and "
        End If
        pbEmpCd = ""
        PnPn = ""
        gsSql = "select distinct a.cEmpCode, a.lPunch, a.cInOutFlg, b.cGenCode from BbAtten..PrGenInOut a, BbPAGen..PrEmpMas b where " _
                    & QrQr & " a.cStatus = 'D' and a.lPunch > getdate()- 100 AND b.cEmpCode = a.cEmpCode order by a.cEmpCode, a.lPunch, a.cInOutFlg "
        Dim gDataSetStgOne As New DataSet
        Call DataSet_Filling(gDataSetStgOne, gsSql)
        For Each DtRow As DataRow In gDataSetStgOne.Tables(0).Rows
            If pbEmpCd.Trim <> DtRow("cEmpCode").ToString.Trim Then
                PnPn = "I"
                pbEmpCd = DtRow("cEmpCode").ToString.Trim
            End If
            If DtRow("cInOutFlg").ToString.Trim = "I" Then
                InDate = DtRow("lPunch")
                AtDate = Format(InDate, "yyyy/MM/dd")
                InMin = ((InDate.Hour * 60) + InDate.Minute)
                If InMin <= 200 Then    'UPTO MORNING 5'O CLOCK TO PREVIOUS DAY PUNCH
                    AtDate = AtDate.AddDays(-1)
                End If
                SeekRow = TbPubShift.Select("SfSfFilter = '" & Strings.Left(DtRow("cGenCode").ToString.Trim, 2) & "' ", "SfStartMin")
                If SeekRow.Length = 1 Then
                    SfCd = SeekRow(0).Item("SfSfCode")
                ElseIf SeekRow.Length > 1 Then
                    SeekShiftNearMinute = 10000
                    SeekPunchStartMin = InDate.Hour * 60
                    SeekPunchStartMin += InDate.Minute
                    For SbCnt = 0 To SeekRow.Length - 1
                        If SeekRow(SbCnt).Item("SfStartMin") >= SeekPunchStartMin Then
                            If (SeekRow(SbCnt).Item("SfStartMin") - SeekPunchStartMin) < SeekShiftNearMinute Then
                                SeekShiftNearMinute = (SeekRow(SbCnt).Item("SfStartMin") - SeekPunchStartMin)
                                SfCd = SeekRow(SbCnt).Item("SfSfCode")
                            End If
                        Else
                            If (SeekPunchStartMin - SeekRow(SbCnt).Item("SfStartMin")) < SeekShiftNearMinute Then
                                SeekShiftNearMinute = (SeekPunchStartMin - SeekRow(SbCnt).Item("SfStartMin"))
                                SfCd = SeekRow(SbCnt).Item("SfSfCode")
                            End If
                        End If
                    Next
                End If
                PnPn = "O"
            ElseIf DtRow("cInOutFlg").ToString.Trim = "O" And PnPn = "O" Then
                OutDate = DtRow("lPunch")
                TotMin = DateDiff(DateInterval.Minute, InDate, OutDate)
                If TotMin < ParamOutMax Then
                    InOutDocNo = 0
                    gsSql = "select isnull(max(nDayPun),0) from BbAtten..PrInOutPun where cEmpCode = '" & pbEmpCd & "' and lAttDate = '" & Format(AtDate, "yyyy/MM/dd") & "' "
                    Dim gDataSetInOutMax As New DataSet
                    Call DataSet_Filling(gDataSetInOutMax, gsSql)
                    If gDataSetInOutMax.Tables(0).Rows.Count > 0 Then
                        InOutDocNo = gDataSetInOutMax.Tables(0).Rows(0).Item(0)
                    End If
                    InOutDocNo = InOutDocNo + 1
                    gsSql = "insert into BbAtten..PrInOutPun (cEmpCode, lAttDate, nDayPun, cInTime, cOutTime, nMin, cSfType, cSfCode, cPost) values('" & pbEmpCd _
                            & "','" & Format(AtDate, "yyyy/MM/dd") & "'," & InOutDocNo & ",'" & Format(InDate, "yyyy/MM/dd HH:mm:ss") & "','" _
                            & Format(OutDate, "yyyy/MM/dd HH:mm:ss") & "'," & TotMin & ",'R','" & SfCd & "','N') "
                    LineInsertAdapeter(gsSql)
                    gsSql = "update BbAtten..PrGenInOut set cStatus = 'U' where cEmpCode = '" & pbEmpCd _
                            & "' and lPunch = '" & Format(InDate, "yyyy/MM/dd HH:mm:ss") & "' "
                    LineUpdateAdapeter(gsSql)
                    gsSql = "update BbAtten..PrGenInOut set cStatus = 'U' where cEmpCode = '" & pbEmpCd _
                            & "' and lPunch = '" & Format(OutDate, "yyyy/MM/dd HH:mm:ss") & "' "
                    LineUpdateAdapeter(gsSql)
                End If
                PnPn = "I"
            End If
        Next

        '''''''''''''''STAGE THREE '''''''''''''''''''
        gsSql = "exec BbAtten..sp_Daily_Upd "
        Dim gDataSetReguUpd As New DataSet
        Call DataSet_Filling(gDataSetReguUpd, gsSql)
        For Each MsRow As DataRow In gDataSetReguUpd.Tables(0).Rows
            Call DailyAtt(MsRow("cEmpCode"), MsRow("lDlyAttnDate"))
        Next

        ''Upadte Daily Attendance in ABSENT in Upto Date ...
        gsSql = "select max(lAttDate) from BbAtten..PrInOutPun "
        Dim gDataSetMaxInOut As New DataSet
        Call DataSet_Filling(gDataSetMaxInOut, gsSql)
        If gDataSetMaxInOut.Tables(0).Rows.Count > 0 Then
            If IsDBNull(gDataSetMaxInOut.Tables(0).Rows(0).Item(0)) Then Exit Sub
        End If
        DlyMaxDt = gDataSetMaxInOut.Tables(0).Rows(0).Item(0)

        gsSql = "select cEmpCode from BbPAGen..PrEmpMas a where " & QrQr & " bWorking = 1 order by cEmpCode "
        Dim gDsThreeStg As New DataSet
        DataSet_Filling(gDsThreeStg, gsSql)
        For Each DtThrRw As DataRow In gDsThreeStg.Tables(0).Rows
            Stage_Three(DtThrRw("cEmpCode"))
        Next


        '''''''''''''''STAGE FOUR '''''''''''''''''''
        'Some Inout Punch records missing in dly attn table so update the missing data.
        gsSql = "select distinct a.cEmpCode, a.lAttDate, a.cPost from BbAtten..PrInOutPun a where a.lAttDate not in " _
                & "(select b.lAttDate from BbAtten..PrDlyAttn b where b.cEmpcode = a.cEmpCode) order by a.cEmpCode, a.lAttDate "
        Dim gDataSetMisDly As New DataSet
        Call DataSet_Filling(gDataSetMisDly, gsSql)
        For Each DtRow As DataRow In gDataSetMisDly.Tables(0).Rows
            gsSql = "insert into BbAtten..PrDlyAttn(cEmpCode, lAttDate, nAttCalc, nAttType, nDayValid, " _
                    & "cLEStat, nOtMin, nTotMin, nLtIn, nErOut, nBrkTm, nErIn, nPermMin, nOdMin, nSalHour,cHoldFlg, cMonPay, " _
                    & "cWeekPay, cFortPay, cOtPay) values('" & DtRow("cEmpCode").ToString.Trim & "','" & Format(DtRow("lAttDate"), "yyyy/MM/dd") _
                    & "',10,10,0,'N',0,0,0,0,0,0,0,0,0,'N','','','','')"
            LineInsertAdapeter(gsSql)
        Next
        For Each MsRow As DataRow In gDataSetMisDly.Tables(0).Rows
            Call DailyAtt(MsRow("cEmpCode"), MsRow("lAttDate"))
        Next

        'Real Attendance
        gsSql = "select distinct cEmpCode, lAttDate from BbAtten..PrInOutPun a where cPost = 'N' order by cEmpCode, lAttDate "
        Dim gDataSetMisedUpd As New DataSet
        Call DataSet_Filling(gDataSetMisedUpd, gsSql)
        For Each MsRow As DataRow In gDataSetMisedUpd.Tables(0).Rows
            Call DailyAtt(MsRow("cEmpCode"), MsRow("lAttDate"))
        Next
    End Sub

    Private Sub Stage_Three(ByVal ThrEmpCd As String)
        DlyTmpDt = CDate("1990/01/01")
        gsSql = "select max(lAttDate) from BbAtten..PrDlyAttn where cEmpCode ='" & ThrEmpCd & "' "
        Dim gDsMaxFir As New DataSet
        DataSet_Filling(gDsMaxFir, gsSql)
        If gDsMaxFir.Tables(0).Rows.Count > 0 Then
            If Not IsDBNull(gDsMaxFir.Tables(0).Rows(0).Item(0)) Then
                DlyTmpDt = gDsMaxFir.Tables(0).Rows(0).Item(0)
                DlyTmpDt = DlyTmpDt.AddDays(1)
            End If
        End If

        If DlyTmpDt.Year < 1991 Then
            gsSql = "select min(lAttDate) from BbAtten..PrInOutPun where cEmpCode ='" & ThrEmpCd & "' "
            Dim gDsMinSec As New DataSet
            DataSet_Filling(gDsMinSec, gsSql)
            If gDsMinSec.Tables(0).Rows.Count > 0 Then
                If Not IsDBNull(gDsMinSec.Tables(0).Rows(0).Item(0)) Then
                    DlyTmpDt = gDsMinSec.Tables(0).Rows(0).Item(0)
                End If
            End If
        End If

        If DlyTmpDt.Year > 1991 Then
            If DateDiff(DateInterval.Day, DlyTmpDt, DlyMaxDt) > 65 Then
                DlyTmpDt = DlyMaxDt.AddDays(-65)
            End If
            gsSql = "select distinct a.lActDate from BbAtten..PrReal a where a.lActDate between '" & Format(DlyTmpDt, "yyyy/MM/dd") & "' and '" _
                    & Format(DlyMaxDt, "yyyy/MM/dd") & "' and a.lActDate not in (select lAttDate from BbAtten..PrDlyAttn where cEmpCode = '" _
                    & ThrEmpCd.ToString.Trim & "' and lAttDate between '" & Format(DlyTmpDt, "yyyy/MM/dd") & "' and '" _
                    & Format(DlyMaxDt, "yyyy/MM/dd") & "') "
            Dim gDsDumDay As New DataSet
            DataSet_Filling(gDsDumDay, gsSql)
            If gDsDumDay.Tables(0).Rows.Count > 0 Then
                gsSql = "insert into BbAtten..PrDlyAttn select distinct '" & ThrEmpCd.ToString.Trim & "',lActDate,10,10,0,'N',0,0,0,0,0,0,0,0,0,'N','','','','' " _
                        & "from BbAtten..PrReal where lActDate >= '" & Format(DlyTmpDt, "yyyy/MM/dd") & "' and lActDate <= '" & Format(DlyMaxDt, "yyyy/MM/dd") _
                        & "' and lActDate Not In (select lAttDate from BbAtten..PrDlyAttn where cEmpCode = '" & ThrEmpCd.ToString.Trim _
                        & "' and lAttDate between '" & Format(DlyTmpDt, "yyyy/MM/dd") & "' and '" & Format(DlyMaxDt, "yyyy/MM/dd") & "') "
                LineInsertAdapeter(gsSql)
                For Each DumRow As DataRow In gDsDumDay.Tables(0).Rows
                    Call DailyAtt(ThrEmpCd, DumRow("lActDate"))
                Next
            End If
        End If
    End Sub

End Module