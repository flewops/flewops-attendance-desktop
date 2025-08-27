<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmtrnAdvSanc
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then
            components.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle6 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Me.grdDedu = New System.Windows.Forms.DataGridView
        Me.txtEmpl = New System.Windows.Forms.TextBox
        Me.optLast = New System.Windows.Forms.RadioButton
        Me.optFir = New System.Windows.Forms.RadioButton
        Me.dtpRef = New System.Windows.Forms.DateTimePicker
        Me.dtpRePay = New System.Windows.Forms.DateTimePicker
        Me.dtpIssue = New System.Windows.Forms.DateTimePicker
        Me.cmbHead = New System.Windows.Forms.ComboBox
        Me.txtNoOf = New System.Windows.Forms.TextBox
        Me.txtEmi = New System.Windows.Forms.TextBox
        Me.Label7 = New System.Windows.Forms.Label
        Me.txtRef = New System.Windows.Forms.TextBox
        Me.txtDiff = New System.Windows.Forms.TextBox
        Me.txtAdvAmt = New System.Windows.Forms.TextBox
        Me.Label6 = New System.Windows.Forms.Label
        Me.Label11 = New System.Windows.Forms.Label
        Me.Label13 = New System.Windows.Forms.Label
        Me.Label12 = New System.Windows.Forms.Label
        Me.txtReg = New System.Windows.Forms.TextBox
        Me.Label5 = New System.Windows.Forms.Label
        Me.Label10 = New System.Windows.Forms.Label
        Me.txtDept = New System.Windows.Forms.TextBox
        Me.Label9 = New System.Windows.Forms.Label
        Me.Label3 = New System.Windows.Forms.Label
        Me.Label8 = New System.Windows.Forms.Label
        Me.Label4 = New System.Windows.Forms.Label
        Me.Label2 = New System.Windows.Forms.Label
        Me.Label1 = New System.Windows.Forms.Label
        Me.lblApply = New System.Windows.Forms.Label
        Me.lblMsg = New System.Windows.Forms.Label
        Me.grdEmpl = New System.Windows.Forms.DataGridView
        Me.Panel1 = New System.Windows.Forms.Panel
        CType(Me.grdDedu, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.grdEmpl, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'grdDedu
        '
        Me.grdDedu.AllowUserToAddRows = False
        Me.grdDedu.AllowUserToDeleteRows = False
        Me.grdDedu.BackgroundColor = System.Drawing.Color.PeachPuff
        Me.grdDedu.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Sunken
        Me.grdDedu.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(CType(CType(53, Byte), Integer), CType(CType(123, Byte), Integer), CType(CType(118, Byte), Integer))
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.Color.Maroon
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(53, Byte), Integer), CType(CType(123, Byte), Integer), CType(CType(118, Byte), Integer))
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.ControlLightLight
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.grdDedu.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.grdDedu.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.Color.Teal
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.Tomato
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.grdDedu.DefaultCellStyle = DataGridViewCellStyle2
        Me.grdDedu.Dock = System.Windows.Forms.DockStyle.Fill
        Me.grdDedu.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnKeystroke
        Me.grdDedu.GridColor = System.Drawing.Color.White
        Me.grdDedu.Location = New System.Drawing.Point(0, 109)
        Me.grdDedu.Name = "grdDedu"
        Me.grdDedu.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(CType(CType(53, Byte), Integer), CType(CType(123, Byte), Integer), CType(CType(118, Byte), Integer))
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.Color.Maroon
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.OrangeRed
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.grdDedu.RowHeadersDefaultCellStyle = DataGridViewCellStyle3
        Me.grdDedu.RowHeadersVisible = False
        DataGridViewCellStyle4.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle4.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(53, Byte), Integer), CType(CType(123, Byte), Integer), CType(CType(118, Byte), Integer))
        DataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(53, Byte), Integer), CType(CType(123, Byte), Integer), CType(CType(118, Byte), Integer))
        Me.grdDedu.RowsDefaultCellStyle = DataGridViewCellStyle4
        Me.grdDedu.Size = New System.Drawing.Size(1179, 484)
        Me.grdDedu.TabIndex = 3
        '
        'txtEmpl
        '
        Me.txtEmpl.BackColor = System.Drawing.Color.White
        Me.txtEmpl.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtEmpl.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtEmpl.ForeColor = System.Drawing.Color.PeachPuff
        Me.txtEmpl.Location = New System.Drawing.Point(104, 3)
        Me.txtEmpl.Name = "txtEmpl"
        Me.txtEmpl.Size = New System.Drawing.Size(352, 20)
        Me.txtEmpl.TabIndex = 5
        '
        'optLast
        '
        Me.optLast.AutoSize = True
        Me.optLast.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.optLast.ForeColor = System.Drawing.Color.Maroon
        Me.optLast.Location = New System.Drawing.Point(711, 80)
        Me.optLast.Name = "optLast"
        Me.optLast.Size = New System.Drawing.Size(50, 20)
        Me.optLast.TabIndex = 17
        Me.optLast.TabStop = True
        Me.optLast.Text = "Last "
        Me.optLast.UseVisualStyleBackColor = True
        '
        'optFir
        '
        Me.optFir.AutoSize = True
        Me.optFir.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.optFir.ForeColor = System.Drawing.Color.Maroon
        Me.optFir.Location = New System.Drawing.Point(656, 80)
        Me.optFir.Name = "optFir"
        Me.optFir.Size = New System.Drawing.Size(49, 20)
        Me.optFir.TabIndex = 16
        Me.optFir.TabStop = True
        Me.optFir.Text = "First"
        Me.optFir.UseVisualStyleBackColor = True
        '
        'dtpRef
        '
        Me.dtpRef.Font = New System.Drawing.Font("Times New Roman", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpRef.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpRef.Location = New System.Drawing.Point(328, 78)
        Me.dtpRef.Name = "dtpRef"
        Me.dtpRef.Size = New System.Drawing.Size(128, 21)
        Me.dtpRef.TabIndex = 10
        '
        'dtpRePay
        '
        Me.dtpRePay.CustomFormat = "MMMM yyyy"
        Me.dtpRePay.Font = New System.Drawing.Font("Times New Roman", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpRePay.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpRePay.Location = New System.Drawing.Point(328, 53)
        Me.dtpRePay.Name = "dtpRePay"
        Me.dtpRePay.Size = New System.Drawing.Size(128, 21)
        Me.dtpRePay.TabIndex = 8
        '
        'dtpIssue
        '
        Me.dtpIssue.Font = New System.Drawing.Font("Times New Roman", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpIssue.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpIssue.Location = New System.Drawing.Point(104, 53)
        Me.dtpIssue.Name = "dtpIssue"
        Me.dtpIssue.Size = New System.Drawing.Size(103, 21)
        Me.dtpIssue.TabIndex = 7
        '
        'cmbHead
        '
        Me.cmbHead.BackColor = System.Drawing.Color.White
        Me.cmbHead.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cmbHead.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbHead.ForeColor = System.Drawing.Color.PeachPuff
        Me.cmbHead.FormattingEnabled = True
        Me.cmbHead.Location = New System.Drawing.Point(104, 27)
        Me.cmbHead.Name = "cmbHead"
        Me.cmbHead.Size = New System.Drawing.Size(352, 24)
        Me.cmbHead.Sorted = True
        Me.cmbHead.TabIndex = 6
        '
        'txtNoOf
        '
        Me.txtNoOf.BackColor = System.Drawing.Color.White
        Me.txtNoOf.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtNoOf.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtNoOf.ForeColor = System.Drawing.Color.PeachPuff
        Me.txtNoOf.Location = New System.Drawing.Point(933, 53)
        Me.txtNoOf.Name = "txtNoOf"
        Me.txtNoOf.Size = New System.Drawing.Size(71, 20)
        Me.txtNoOf.TabIndex = 14
        '
        'txtEmi
        '
        Me.txtEmi.BackColor = System.Drawing.Color.White
        Me.txtEmi.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtEmi.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtEmi.ForeColor = System.Drawing.Color.PeachPuff
        Me.txtEmi.Location = New System.Drawing.Point(656, 53)
        Me.txtEmi.Name = "txtEmi"
        Me.txtEmi.Size = New System.Drawing.Size(74, 20)
        Me.txtEmi.TabIndex = 13
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.ForeColor = System.Drawing.Color.Maroon
        Me.Label7.Location = New System.Drawing.Point(867, 57)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(59, 16)
        Me.Label7.TabIndex = 2
        Me.Label7.Text = "No Of Ins."
        '
        'txtRef
        '
        Me.txtRef.BackColor = System.Drawing.Color.White
        Me.txtRef.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtRef.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtRef.ForeColor = System.Drawing.Color.PeachPuff
        Me.txtRef.Location = New System.Drawing.Point(104, 78)
        Me.txtRef.Name = "txtRef"
        Me.txtRef.Size = New System.Drawing.Size(102, 20)
        Me.txtRef.TabIndex = 9
        '
        'txtDiff
        '
        Me.txtDiff.BackColor = System.Drawing.Color.White
        Me.txtDiff.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtDiff.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDiff.ForeColor = System.Drawing.Color.PeachPuff
        Me.txtDiff.Location = New System.Drawing.Point(933, 78)
        Me.txtDiff.Name = "txtDiff"
        Me.txtDiff.Size = New System.Drawing.Size(71, 20)
        Me.txtDiff.TabIndex = 15
        '
        'txtAdvAmt
        '
        Me.txtAdvAmt.BackColor = System.Drawing.Color.White
        Me.txtAdvAmt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtAdvAmt.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAdvAmt.ForeColor = System.Drawing.Color.PeachPuff
        Me.txtAdvAmt.Location = New System.Drawing.Point(656, 28)
        Me.txtAdvAmt.Name = "txtAdvAmt"
        Me.txtAdvAmt.Size = New System.Drawing.Size(74, 20)
        Me.txtAdvAmt.TabIndex = 12
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.ForeColor = System.Drawing.Color.Maroon
        Me.Label6.Location = New System.Drawing.Point(573, 57)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(71, 16)
        Me.Label6.TabIndex = 2
        Me.Label6.Text = "Monthly EMI"
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.ForeColor = System.Drawing.Color.Maroon
        Me.Label11.Location = New System.Drawing.Point(5, 82)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(75, 16)
        Me.Label11.TabIndex = 2
        Me.Label11.Text = "Adv. Ref. No"
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label13.ForeColor = System.Drawing.Color.Maroon
        Me.Label13.Location = New System.Drawing.Point(522, 82)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(125, 16)
        Me.Label13.TabIndex = 2
        Me.Label13.Text = "Different to be Adjust"
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label12.ForeColor = System.Drawing.Color.Maroon
        Me.Label12.Location = New System.Drawing.Point(851, 82)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(80, 16)
        Me.Label12.TabIndex = 2
        Me.Label12.Text = "Different Amt"
        '
        'txtReg
        '
        Me.txtReg.BackColor = System.Drawing.Color.White
        Me.txtReg.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtReg.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtReg.ForeColor = System.Drawing.Color.PeachPuff
        Me.txtReg.Location = New System.Drawing.Point(933, 3)
        Me.txtReg.Name = "txtReg"
        Me.txtReg.Size = New System.Drawing.Size(71, 20)
        Me.txtReg.TabIndex = 11
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.ForeColor = System.Drawing.Color.Maroon
        Me.Label5.Location = New System.Drawing.Point(573, 32)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(80, 16)
        Me.Label5.TabIndex = 2
        Me.Label5.Text = "Advance Amt"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.ForeColor = System.Drawing.Color.Maroon
        Me.Label10.Location = New System.Drawing.Point(213, 82)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(108, 16)
        Me.Label10.TabIndex = 0
        Me.Label10.Text = "Advance Ref. Date"
        '
        'txtDept
        '
        Me.txtDept.BackColor = System.Drawing.Color.White
        Me.txtDept.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtDept.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDept.ForeColor = System.Drawing.Color.PeachPuff
        Me.txtDept.Location = New System.Drawing.Point(656, 3)
        Me.txtDept.Name = "txtDept"
        Me.txtDept.Size = New System.Drawing.Size(212, 20)
        Me.txtDept.TabIndex = 11
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.ForeColor = System.Drawing.Color.Maroon
        Me.Label9.Location = New System.Drawing.Point(228, 57)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(97, 16)
        Me.Label9.TabIndex = 0
        Me.Label9.Text = "Repayment Start"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.Maroon
        Me.Label3.Location = New System.Drawing.Point(871, 7)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(56, 16)
        Me.Label3.TabIndex = 2
        Me.Label3.Text = "Enroll No"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.ForeColor = System.Drawing.Color.Maroon
        Me.Label8.Location = New System.Drawing.Point(5, 57)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(93, 16)
        Me.Label8.TabIndex = 0
        Me.Label8.Text = "Adv Issued Date"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.Maroon
        Me.Label4.Location = New System.Drawing.Point(5, 32)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(87, 16)
        Me.Label4.TabIndex = 0
        Me.Label4.Text = "Advance Head"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.Maroon
        Me.Label2.Location = New System.Drawing.Point(573, 7)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(71, 16)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Department"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.Maroon
        Me.Label1.Location = New System.Drawing.Point(5, 7)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(93, 16)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Employee Name"
        '
        'lblApply
        '
        Me.lblApply.AutoSize = True
        Me.lblApply.Font = New System.Drawing.Font("Trebuchet MS", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblApply.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.lblApply.Location = New System.Drawing.Point(736, 30)
        Me.lblApply.Name = "lblApply"
        Me.lblApply.Size = New System.Drawing.Size(37, 18)
        Me.lblApply.TabIndex = 7
        Me.lblApply.Text = "0.00"
        Me.lblApply.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblMsg
        '
        Me.lblMsg.Font = New System.Drawing.Font("Trebuchet MS", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblMsg.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.lblMsg.Location = New System.Drawing.Point(736, 42)
        Me.lblMsg.Name = "lblMsg"
        Me.lblMsg.Size = New System.Drawing.Size(125, 42)
        Me.lblMsg.TabIndex = 7
        Me.lblMsg.Text = "Press 'F2' Key to Auto Calculate"
        Me.lblMsg.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'grdEmpl
        '
        Me.grdEmpl.AllowUserToAddRows = False
        Me.grdEmpl.AllowUserToDeleteRows = False
        Me.grdEmpl.BackgroundColor = System.Drawing.Color.PeachPuff
        DataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle5.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.grdEmpl.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle5
        Me.grdEmpl.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle6.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.grdEmpl.DefaultCellStyle = DataGridViewCellStyle6
        Me.grdEmpl.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnKeystroke
        Me.grdEmpl.Location = New System.Drawing.Point(0, 27)
        Me.grdEmpl.Name = "grdEmpl"
        Me.grdEmpl.RowHeadersVisible = False
        Me.grdEmpl.Size = New System.Drawing.Size(1176, 564)
        Me.grdEmpl.TabIndex = 2
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.PeachPuff
        Me.Panel1.Controls.Add(Me.txtEmpl)
        Me.Panel1.Controls.Add(Me.optLast)
        Me.Panel1.Controls.Add(Me.optFir)
        Me.Panel1.Controls.Add(Me.lblApply)
        Me.Panel1.Controls.Add(Me.dtpRef)
        Me.Panel1.Controls.Add(Me.Label1)
        Me.Panel1.Controls.Add(Me.dtpRePay)
        Me.Panel1.Controls.Add(Me.Label2)
        Me.Panel1.Controls.Add(Me.dtpIssue)
        Me.Panel1.Controls.Add(Me.Label4)
        Me.Panel1.Controls.Add(Me.cmbHead)
        Me.Panel1.Controls.Add(Me.Label8)
        Me.Panel1.Controls.Add(Me.txtNoOf)
        Me.Panel1.Controls.Add(Me.Label3)
        Me.Panel1.Controls.Add(Me.txtEmi)
        Me.Panel1.Controls.Add(Me.Label9)
        Me.Panel1.Controls.Add(Me.Label7)
        Me.Panel1.Controls.Add(Me.txtDept)
        Me.Panel1.Controls.Add(Me.txtRef)
        Me.Panel1.Controls.Add(Me.Label10)
        Me.Panel1.Controls.Add(Me.txtDiff)
        Me.Panel1.Controls.Add(Me.Label5)
        Me.Panel1.Controls.Add(Me.txtAdvAmt)
        Me.Panel1.Controls.Add(Me.txtReg)
        Me.Panel1.Controls.Add(Me.Label6)
        Me.Panel1.Controls.Add(Me.Label12)
        Me.Panel1.Controls.Add(Me.Label11)
        Me.Panel1.Controls.Add(Me.Label13)
        Me.Panel1.Controls.Add(Me.lblMsg)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1179, 109)
        Me.Panel1.TabIndex = 4
        '
        'frmtrnAdvSanc
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ButtonFace
        Me.ClientSize = New System.Drawing.Size(1179, 593)
        Me.ControlBox = False
        Me.Controls.Add(Me.grdEmpl)
        Me.Controls.Add(Me.grdDedu)
        Me.Controls.Add(Me.Panel1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Name = "frmtrnAdvSanc"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        CType(Me.grdDedu, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.grdEmpl, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents txtReg As System.Windows.Forms.TextBox
    Friend WithEvents txtDept As System.Windows.Forms.TextBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents lblMsg As System.Windows.Forms.Label
    Friend WithEvents dtpIssue As System.Windows.Forms.DateTimePicker
    Friend WithEvents grdDedu As System.Windows.Forms.DataGridView
    Friend WithEvents cmbHead As System.Windows.Forms.ComboBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents txtNoOf As System.Windows.Forms.TextBox
    Friend WithEvents txtEmi As System.Windows.Forms.TextBox
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents txtAdvAmt As System.Windows.Forms.TextBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents dtpRef As System.Windows.Forms.DateTimePicker
    Friend WithEvents dtpRePay As System.Windows.Forms.DateTimePicker
    Friend WithEvents txtRef As System.Windows.Forms.TextBox
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents optLast As System.Windows.Forms.RadioButton
    Friend WithEvents optFir As System.Windows.Forms.RadioButton
    Friend WithEvents txtDiff As System.Windows.Forms.TextBox
    Friend WithEvents Label12 As System.Windows.Forms.Label
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents lblApply As System.Windows.Forms.Label
    Friend WithEvents grdEmpl As System.Windows.Forms.DataGridView
    Friend WithEvents txtEmpl As System.Windows.Forms.TextBox
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
End Class
