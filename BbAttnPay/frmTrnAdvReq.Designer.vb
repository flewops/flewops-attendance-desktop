<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmTrnAdvReq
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
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle6 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.pnlTop = New System.Windows.Forms.Panel()
        Me.dtpRePay = New System.Windows.Forms.DateTimePicker()
        Me.txtAppAmt = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtSanction = New System.Windows.Forms.TextBox()
        Me.Label16 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtCard = New System.Windows.Forms.TextBox()
        Me.txtEmi = New System.Windows.Forms.TextBox()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.txtNoOf = New System.Windows.Forms.TextBox()
        Me.txtDiff = New System.Windows.Forms.TextBox()
        Me.optLast = New System.Windows.Forms.RadioButton()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.optFir = New System.Windows.Forms.RadioButton()
        Me.dtpAdv = New System.Windows.Forms.DateTimePicker()
        Me.Label17 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtPur = New System.Windows.Forms.TextBox()
        Me.txtEmpl = New System.Windows.Forms.TextBox()
        Me.txtDesg = New System.Windows.Forms.TextBox()
        Me.txtDept = New System.Windows.Forms.TextBox()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.txtLast = New System.Windows.Forms.TextBox()
        Me.txtDoc = New System.Windows.Forms.TextBox()
        Me.txtPnd = New System.Windows.Forms.TextBox()
        Me.lblMsg = New System.Windows.Forms.Label()
        Me.txtAdv = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.grdEmpl = New System.Windows.Forms.DataGridView()
        Me.CrystalReportViewer1 = New CrystalDecisions.Windows.Forms.CrystalReportViewer()
        Me.pnlTop.SuspendLayout()
        CType(Me.grdEmpl, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pnlTop
        '
        Me.pnlTop.BackColor = System.Drawing.Color.PeachPuff
        Me.pnlTop.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlTop.Controls.Add(Me.dtpRePay)
        Me.pnlTop.Controls.Add(Me.txtAppAmt)
        Me.pnlTop.Controls.Add(Me.Label2)
        Me.pnlTop.Controls.Add(Me.txtSanction)
        Me.pnlTop.Controls.Add(Me.Label16)
        Me.pnlTop.Controls.Add(Me.Label1)
        Me.pnlTop.Controls.Add(Me.txtCard)
        Me.pnlTop.Controls.Add(Me.txtEmi)
        Me.pnlTop.Controls.Add(Me.Label12)
        Me.pnlTop.Controls.Add(Me.txtNoOf)
        Me.pnlTop.Controls.Add(Me.txtDiff)
        Me.pnlTop.Controls.Add(Me.optLast)
        Me.pnlTop.Controls.Add(Me.Label14)
        Me.pnlTop.Controls.Add(Me.Label15)
        Me.pnlTop.Controls.Add(Me.Label11)
        Me.pnlTop.Controls.Add(Me.optFir)
        Me.pnlTop.Controls.Add(Me.dtpAdv)
        Me.pnlTop.Controls.Add(Me.Label17)
        Me.pnlTop.Controls.Add(Me.Label4)
        Me.pnlTop.Controls.Add(Me.txtPur)
        Me.pnlTop.Controls.Add(Me.txtEmpl)
        Me.pnlTop.Controls.Add(Me.txtDesg)
        Me.pnlTop.Controls.Add(Me.txtDept)
        Me.pnlTop.Controls.Add(Me.Label13)
        Me.pnlTop.Controls.Add(Me.txtLast)
        Me.pnlTop.Controls.Add(Me.txtDoc)
        Me.pnlTop.Controls.Add(Me.txtPnd)
        Me.pnlTop.Controls.Add(Me.lblMsg)
        Me.pnlTop.Controls.Add(Me.txtAdv)
        Me.pnlTop.Controls.Add(Me.Label7)
        Me.pnlTop.Controls.Add(Me.Label9)
        Me.pnlTop.Controls.Add(Me.Label10)
        Me.pnlTop.Controls.Add(Me.Label3)
        Me.pnlTop.Controls.Add(Me.Label8)
        Me.pnlTop.Controls.Add(Me.Label5)
        Me.pnlTop.Controls.Add(Me.Label6)
        Me.pnlTop.Dock = System.Windows.Forms.DockStyle.Left
        Me.pnlTop.Location = New System.Drawing.Point(0, 0)
        Me.pnlTop.Name = "pnlTop"
        Me.pnlTop.Size = New System.Drawing.Size(469, 565)
        Me.pnlTop.TabIndex = 2
        '
        'dtpRePay
        '
        Me.dtpRePay.CustomFormat = "MMMM yyyy"
        Me.dtpRePay.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpRePay.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpRePay.Location = New System.Drawing.Point(116, 315)
        Me.dtpRePay.Name = "dtpRePay"
        Me.dtpRePay.Size = New System.Drawing.Size(154, 20)
        Me.dtpRePay.TabIndex = 15
        '
        'txtAppAmt
        '
        Me.txtAppAmt.BackColor = System.Drawing.Color.White
        Me.txtAppAmt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtAppAmt.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAppAmt.ForeColor = System.Drawing.Color.PeachPuff
        Me.txtAppAmt.Location = New System.Drawing.Point(116, 363)
        Me.txtAppAmt.Name = "txtAppAmt"
        Me.txtAppAmt.Size = New System.Drawing.Size(100, 20)
        Me.txtAppAmt.TabIndex = 17
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.Maroon
        Me.Label2.Location = New System.Drawing.Point(5, 367)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(100, 16)
        Me.Label2.TabIndex = 70
        Me.Label2.Text = "Approve Amount"
        '
        'txtSanction
        '
        Me.txtSanction.BackColor = System.Drawing.Color.White
        Me.txtSanction.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSanction.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSanction.ForeColor = System.Drawing.Color.PeachPuff
        Me.txtSanction.Location = New System.Drawing.Point(116, 340)
        Me.txtSanction.Name = "txtSanction"
        Me.txtSanction.Size = New System.Drawing.Size(100, 20)
        Me.txtSanction.TabIndex = 16
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label16.ForeColor = System.Drawing.Color.Maroon
        Me.Label16.Location = New System.Drawing.Point(5, 319)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(97, 16)
        Me.Label16.TabIndex = 68
        Me.Label16.Text = "Repayment Start"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.Maroon
        Me.Label1.Location = New System.Drawing.Point(5, 344)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(62, 16)
        Me.Label1.TabIndex = 68
        Me.Label1.Text = "Approved"
        '
        'txtCard
        '
        Me.txtCard.BackColor = System.Drawing.Color.White
        Me.txtCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCard.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCard.ForeColor = System.Drawing.Color.PeachPuff
        Me.txtCard.Location = New System.Drawing.Point(116, 59)
        Me.txtCard.Name = "txtCard"
        Me.txtCard.Size = New System.Drawing.Size(100, 20)
        Me.txtCard.TabIndex = 3
        '
        'txtEmi
        '
        Me.txtEmi.BackColor = System.Drawing.Color.White
        Me.txtEmi.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtEmi.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtEmi.ForeColor = System.Drawing.Color.PeachPuff
        Me.txtEmi.Location = New System.Drawing.Point(116, 220)
        Me.txtEmi.Name = "txtEmi"
        Me.txtEmi.Size = New System.Drawing.Size(100, 20)
        Me.txtEmi.TabIndex = 10
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.BackColor = System.Drawing.Color.PeachPuff
        Me.Label12.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label12.ForeColor = System.Drawing.Color.Maroon
        Me.Label12.Location = New System.Drawing.Point(5, 224)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(71, 16)
        Me.Label12.TabIndex = 14
        Me.Label12.Text = "Monthly EMI"
        '
        'txtNoOf
        '
        Me.txtNoOf.BackColor = System.Drawing.Color.White
        Me.txtNoOf.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtNoOf.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtNoOf.ForeColor = System.Drawing.Color.PeachPuff
        Me.txtNoOf.Location = New System.Drawing.Point(116, 243)
        Me.txtNoOf.Name = "txtNoOf"
        Me.txtNoOf.Size = New System.Drawing.Size(100, 20)
        Me.txtNoOf.TabIndex = 11
        '
        'txtDiff
        '
        Me.txtDiff.BackColor = System.Drawing.Color.White
        Me.txtDiff.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtDiff.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDiff.ForeColor = System.Drawing.Color.PeachPuff
        Me.txtDiff.Location = New System.Drawing.Point(116, 266)
        Me.txtDiff.Name = "txtDiff"
        Me.txtDiff.Size = New System.Drawing.Size(100, 20)
        Me.txtDiff.TabIndex = 12
        '
        'optLast
        '
        Me.optLast.AutoSize = True
        Me.optLast.BackColor = System.Drawing.Color.PeachPuff
        Me.optLast.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.optLast.ForeColor = System.Drawing.Color.Maroon
        Me.optLast.Location = New System.Drawing.Point(189, 291)
        Me.optLast.Name = "optLast"
        Me.optLast.Size = New System.Drawing.Size(50, 20)
        Me.optLast.TabIndex = 14
        Me.optLast.TabStop = True
        Me.optLast.Text = "Last "
        Me.optLast.UseVisualStyleBackColor = False
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.BackColor = System.Drawing.Color.PeachPuff
        Me.Label14.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label14.ForeColor = System.Drawing.Color.Maroon
        Me.Label14.Location = New System.Drawing.Point(5, 270)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(80, 16)
        Me.Label14.TabIndex = 16
        Me.Label14.Text = "Different Amt"
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.BackColor = System.Drawing.Color.PeachPuff
        Me.Label15.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label15.ForeColor = System.Drawing.Color.Maroon
        Me.Label15.Location = New System.Drawing.Point(5, 63)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(56, 16)
        Me.Label15.TabIndex = 17
        Me.Label15.Text = "Enroll No"
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.BackColor = System.Drawing.Color.PeachPuff
        Me.Label11.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.ForeColor = System.Drawing.Color.Maroon
        Me.Label11.Location = New System.Drawing.Point(5, 247)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(59, 16)
        Me.Label11.TabIndex = 17
        Me.Label11.Text = "No Of Ins."
        '
        'optFir
        '
        Me.optFir.AutoSize = True
        Me.optFir.BackColor = System.Drawing.Color.PeachPuff
        Me.optFir.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.optFir.ForeColor = System.Drawing.Color.Maroon
        Me.optFir.Location = New System.Drawing.Point(136, 291)
        Me.optFir.Name = "optFir"
        Me.optFir.Size = New System.Drawing.Size(49, 20)
        Me.optFir.TabIndex = 13
        Me.optFir.TabStop = True
        Me.optFir.Text = "First"
        Me.optFir.UseVisualStyleBackColor = False
        '
        'dtpAdv
        '
        Me.dtpAdv.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpAdv.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpAdv.Location = New System.Drawing.Point(335, 13)
        Me.dtpAdv.Name = "dtpAdv"
        Me.dtpAdv.Size = New System.Drawing.Size(100, 20)
        Me.dtpAdv.TabIndex = 3
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label17.ForeColor = System.Drawing.Color.Maroon
        Me.Label17.Location = New System.Drawing.Point(5, 109)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(70, 16)
        Me.Label17.TabIndex = 14
        Me.Label17.Text = "Designation"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.Maroon
        Me.Label4.Location = New System.Drawing.Point(5, 86)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(71, 16)
        Me.Label4.TabIndex = 14
        Me.Label4.Text = "Department"
        '
        'txtPur
        '
        Me.txtPur.BackColor = System.Drawing.Color.White
        Me.txtPur.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPur.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPur.ForeColor = System.Drawing.Color.PeachPuff
        Me.txtPur.Location = New System.Drawing.Point(116, 174)
        Me.txtPur.Name = "txtPur"
        Me.txtPur.Size = New System.Drawing.Size(318, 20)
        Me.txtPur.TabIndex = 8
        '
        'txtEmpl
        '
        Me.txtEmpl.BackColor = System.Drawing.Color.White
        Me.txtEmpl.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtEmpl.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtEmpl.ForeColor = System.Drawing.Color.PeachPuff
        Me.txtEmpl.Location = New System.Drawing.Point(116, 36)
        Me.txtEmpl.Name = "txtEmpl"
        Me.txtEmpl.Size = New System.Drawing.Size(318, 20)
        Me.txtEmpl.TabIndex = 4
        '
        'txtDesg
        '
        Me.txtDesg.BackColor = System.Drawing.Color.White
        Me.txtDesg.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtDesg.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDesg.ForeColor = System.Drawing.Color.PeachPuff
        Me.txtDesg.Location = New System.Drawing.Point(116, 105)
        Me.txtDesg.Name = "txtDesg"
        Me.txtDesg.Size = New System.Drawing.Size(318, 20)
        Me.txtDesg.TabIndex = 5
        '
        'txtDept
        '
        Me.txtDept.BackColor = System.Drawing.Color.White
        Me.txtDept.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtDept.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDept.ForeColor = System.Drawing.Color.PeachPuff
        Me.txtDept.Location = New System.Drawing.Point(116, 82)
        Me.txtDept.Name = "txtDept"
        Me.txtDept.Size = New System.Drawing.Size(318, 20)
        Me.txtDept.TabIndex = 5
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.BackColor = System.Drawing.Color.PeachPuff
        Me.Label13.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label13.ForeColor = System.Drawing.Color.Maroon
        Me.Label13.Location = New System.Drawing.Point(5, 293)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(125, 16)
        Me.Label13.TabIndex = 15
        Me.Label13.Text = "Different to be Adjust"
        '
        'txtLast
        '
        Me.txtLast.BackColor = System.Drawing.Color.White
        Me.txtLast.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtLast.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtLast.ForeColor = System.Drawing.Color.PeachPuff
        Me.txtLast.Location = New System.Drawing.Point(116, 128)
        Me.txtLast.Name = "txtLast"
        Me.txtLast.Size = New System.Drawing.Size(318, 20)
        Me.txtLast.TabIndex = 7
        '
        'txtDoc
        '
        Me.txtDoc.BackColor = System.Drawing.Color.White
        Me.txtDoc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtDoc.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDoc.ForeColor = System.Drawing.Color.PeachPuff
        Me.txtDoc.Location = New System.Drawing.Point(116, 13)
        Me.txtDoc.Name = "txtDoc"
        Me.txtDoc.Size = New System.Drawing.Size(100, 20)
        Me.txtDoc.TabIndex = 2
        '
        'txtPnd
        '
        Me.txtPnd.BackColor = System.Drawing.Color.White
        Me.txtPnd.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPnd.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPnd.ForeColor = System.Drawing.Color.PeachPuff
        Me.txtPnd.Location = New System.Drawing.Point(116, 151)
        Me.txtPnd.Name = "txtPnd"
        Me.txtPnd.Size = New System.Drawing.Size(100, 20)
        Me.txtPnd.TabIndex = 67
        '
        'lblMsg
        '
        Me.lblMsg.AutoSize = True
        Me.lblMsg.Font = New System.Drawing.Font("Trebuchet MS", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblMsg.ForeColor = System.Drawing.Color.Maroon
        Me.lblMsg.Location = New System.Drawing.Point(218, 244)
        Me.lblMsg.Name = "lblMsg"
        Me.lblMsg.Size = New System.Drawing.Size(220, 18)
        Me.lblMsg.TabIndex = 21
        Me.lblMsg.Text = "Press 'F2' Key for Auto Calculation"
        Me.lblMsg.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'txtAdv
        '
        Me.txtAdv.BackColor = System.Drawing.Color.White
        Me.txtAdv.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtAdv.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAdv.ForeColor = System.Drawing.Color.PeachPuff
        Me.txtAdv.Location = New System.Drawing.Point(116, 197)
        Me.txtAdv.Name = "txtAdv"
        Me.txtAdv.Size = New System.Drawing.Size(100, 20)
        Me.txtAdv.TabIndex = 9
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.ForeColor = System.Drawing.Color.Maroon
        Me.Label7.Location = New System.Drawing.Point(5, 178)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(52, 16)
        Me.Label7.TabIndex = 9
        Me.Label7.Text = "Purpose"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.ForeColor = System.Drawing.Color.Maroon
        Me.Label9.Location = New System.Drawing.Point(5, 17)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(85, 16)
        Me.Label9.TabIndex = 10
        Me.Label9.Text = "Requisition No"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.ForeColor = System.Drawing.Color.Maroon
        Me.Label10.Location = New System.Drawing.Point(232, 17)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(95, 16)
        Me.Label10.TabIndex = 7
        Me.Label10.Text = "Requisition Date"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.Maroon
        Me.Label3.Location = New System.Drawing.Point(5, 40)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(93, 16)
        Me.Label3.TabIndex = 7
        Me.Label3.Text = "Employee Name"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.ForeColor = System.Drawing.Color.Maroon
        Me.Label8.Location = New System.Drawing.Point(5, 155)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(102, 16)
        Me.Label8.TabIndex = 8
        Me.Label8.Text = "Pending Advance"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.ForeColor = System.Drawing.Color.Maroon
        Me.Label5.Location = New System.Drawing.Point(5, 132)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(99, 16)
        Me.Label5.TabIndex = 11
        Me.Label5.Text = "Last 3 mon Leave"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.ForeColor = System.Drawing.Color.Maroon
        Me.Label6.Location = New System.Drawing.Point(5, 201)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(101, 16)
        Me.Label6.TabIndex = 15
        Me.Label6.Text = "Advance Amount"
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
        Me.grdEmpl.Dock = System.Windows.Forms.DockStyle.Fill
        Me.grdEmpl.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnKeystroke
        Me.grdEmpl.Location = New System.Drawing.Point(469, 0)
        Me.grdEmpl.Name = "grdEmpl"
        Me.grdEmpl.RowHeadersVisible = False
        Me.grdEmpl.Size = New System.Drawing.Size(478, 565)
        Me.grdEmpl.TabIndex = 109
        '
        'CrystalReportViewer1
        '
        Me.CrystalReportViewer1.ActiveViewIndex = -1
        Me.CrystalReportViewer1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.CrystalReportViewer1.Cursor = System.Windows.Forms.Cursors.Default
        Me.CrystalReportViewer1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.CrystalReportViewer1.Location = New System.Drawing.Point(469, 0)
        Me.CrystalReportViewer1.Name = "CrystalReportViewer1"
        Me.CrystalReportViewer1.SelectionFormula = ""
        Me.CrystalReportViewer1.Size = New System.Drawing.Size(478, 565)
        Me.CrystalReportViewer1.TabIndex = 110
        Me.CrystalReportViewer1.ToolPanelView = CrystalDecisions.Windows.Forms.ToolPanelViewType.None
        Me.CrystalReportViewer1.ViewTimeSelectionFormula = ""
        '
        'frmTrnAdvReq
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(947, 565)
        Me.ControlBox = False
        Me.Controls.Add(Me.CrystalReportViewer1)
        Me.Controls.Add(Me.grdEmpl)
        Me.Controls.Add(Me.pnlTop)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Name = "frmTrnAdvReq"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.pnlTop.ResumeLayout(False)
        Me.pnlTop.PerformLayout()
        CType(Me.grdEmpl, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents pnlTop As System.Windows.Forms.Panel
    Friend WithEvents dtpAdv As System.Windows.Forms.DateTimePicker
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents txtPur As System.Windows.Forms.TextBox
    Friend WithEvents txtLast As System.Windows.Forms.TextBox
    Friend WithEvents txtDoc As System.Windows.Forms.TextBox
    Friend WithEvents txtPnd As System.Windows.Forms.TextBox
    Friend WithEvents txtAdv As System.Windows.Forms.TextBox
    Friend WithEvents txtCard As System.Windows.Forms.TextBox
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents txtDept As System.Windows.Forms.TextBox
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents txtNoOf As System.Windows.Forms.TextBox
    Friend WithEvents txtDiff As System.Windows.Forms.TextBox
    Friend WithEvents optLast As System.Windows.Forms.RadioButton
    Friend WithEvents Label14 As System.Windows.Forms.Label
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents optFir As System.Windows.Forms.RadioButton
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents lblMsg As System.Windows.Forms.Label
    Friend WithEvents txtEmi As System.Windows.Forms.TextBox
    Friend WithEvents Label12 As System.Windows.Forms.Label
    Friend WithEvents Label15 As System.Windows.Forms.Label
    Friend WithEvents txtAppAmt As System.Windows.Forms.TextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents txtSanction As System.Windows.Forms.TextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label16 As System.Windows.Forms.Label
    Friend WithEvents dtpRePay As System.Windows.Forms.DateTimePicker
    Friend WithEvents grdEmpl As System.Windows.Forms.DataGridView
    Friend WithEvents txtEmpl As System.Windows.Forms.TextBox
    Friend WithEvents Label17 As System.Windows.Forms.Label
    Friend WithEvents txtDesg As System.Windows.Forms.TextBox
    Friend WithEvents CrystalReportViewer1 As CrystalDecisions.Windows.Forms.CrystalReportViewer
End Class
