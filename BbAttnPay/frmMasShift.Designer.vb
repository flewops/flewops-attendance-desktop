<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmMasShift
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
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.grdShift = New System.Windows.Forms.DataGridView()
        Me.txtGroup = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.pnlData = New System.Windows.Forms.Panel()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.dtpSfSt01 = New System.Windows.Forms.DateTimePicker()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.ChkC = New System.Windows.Forms.CheckBox()
        Me.txtAliceA = New System.Windows.Forms.TextBox()
        Me.chkB = New System.Windows.Forms.CheckBox()
        Me.txtSfMin01 = New System.Windows.Forms.TextBox()
        Me.txtAliceB = New System.Windows.Forms.TextBox()
        Me.chkA = New System.Windows.Forms.CheckBox()
        Me.txtBkMin01 = New System.Windows.Forms.TextBox()
        Me.dtpBkEd03 = New System.Windows.Forms.DateTimePicker()
        Me.txtAliceC = New System.Windows.Forms.TextBox()
        Me.dtpBkEd02 = New System.Windows.Forms.DateTimePicker()
        Me.txtSfMin02 = New System.Windows.Forms.TextBox()
        Me.dtpBkEd01 = New System.Windows.Forms.DateTimePicker()
        Me.txtSfMin03 = New System.Windows.Forms.TextBox()
        Me.dtpSfEd03 = New System.Windows.Forms.DateTimePicker()
        Me.txtBkMin02 = New System.Windows.Forms.TextBox()
        Me.dtpSfEd02 = New System.Windows.Forms.DateTimePicker()
        Me.txtBkMin03 = New System.Windows.Forms.TextBox()
        Me.dtpSfEd01 = New System.Windows.Forms.DateTimePicker()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.dtpBkSt03 = New System.Windows.Forms.DateTimePicker()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.dtpBkSt02 = New System.Windows.Forms.DateTimePicker()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.dtpBkSt01 = New System.Windows.Forms.DateTimePicker()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.dtpSfSt03 = New System.Windows.Forms.DateTimePicker()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.dtpSfSt02 = New System.Windows.Forms.DateTimePicker()
        Me.chkOt = New System.Windows.Forms.CheckBox()
        Me.dtpEff = New System.Windows.Forms.DateTimePicker()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.txtOt = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        CType(Me.grdShift, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlData.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'grdShift
        '
        Me.grdShift.AllowUserToAddRows = False
        Me.grdShift.AllowUserToDeleteRows = False
        Me.grdShift.BackgroundColor = System.Drawing.Color.PeachPuff
        Me.grdShift.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Sunken
        Me.grdShift.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(CType(CType(53, Byte), Integer), CType(CType(123, Byte), Integer), CType(CType(118, Byte), Integer))
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.Color.Maroon
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(53, Byte), Integer), CType(CType(123, Byte), Integer), CType(CType(118, Byte), Integer))
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.ControlLightLight
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.grdShift.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.grdShift.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.grdShift.DefaultCellStyle = DataGridViewCellStyle2
        Me.grdShift.Dock = System.Windows.Forms.DockStyle.Fill
        Me.grdShift.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter
        Me.grdShift.GridColor = System.Drawing.Color.White
        Me.grdShift.Location = New System.Drawing.Point(0, 0)
        Me.grdShift.Name = "grdShift"
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(CType(CType(53, Byte), Integer), CType(CType(123, Byte), Integer), CType(CType(118, Byte), Integer))
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.Color.Maroon
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(53, Byte), Integer), CType(CType(123, Byte), Integer), CType(CType(118, Byte), Integer))
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.ControlLightLight
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.grdShift.RowHeadersDefaultCellStyle = DataGridViewCellStyle3
        Me.grdShift.RowHeadersVisible = False
        DataGridViewCellStyle4.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle4.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(53, Byte), Integer), CType(CType(123, Byte), Integer), CType(CType(118, Byte), Integer))
        DataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(53, Byte), Integer), CType(CType(123, Byte), Integer), CType(CType(118, Byte), Integer))
        Me.grdShift.RowsDefaultCellStyle = DataGridViewCellStyle4
        Me.grdShift.Size = New System.Drawing.Size(1100, 526)
        Me.grdShift.TabIndex = 5
        '
        'txtGroup
        '
        Me.txtGroup.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtGroup.ForeColor = System.Drawing.Color.PeachPuff
        Me.txtGroup.Location = New System.Drawing.Point(137, 21)
        Me.txtGroup.Name = "txtGroup"
        Me.txtGroup.Size = New System.Drawing.Size(363, 20)
        Me.txtGroup.TabIndex = 4
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.Maroon
        Me.Label1.Location = New System.Drawing.Point(16, 25)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(100, 16)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Shift Group Name"
        '
        'pnlData
        '
        Me.pnlData.BackColor = System.Drawing.Color.PeachPuff
        Me.pnlData.Controls.Add(Me.Panel1)
        Me.pnlData.Controls.Add(Me.txtGroup)
        Me.pnlData.Controls.Add(Me.Label1)
        Me.pnlData.Controls.Add(Me.chkOt)
        Me.pnlData.Controls.Add(Me.dtpEff)
        Me.pnlData.Controls.Add(Me.Label5)
        Me.pnlData.Controls.Add(Me.txtOt)
        Me.pnlData.Controls.Add(Me.Label2)
        Me.pnlData.Controls.Add(Me.Label3)
        Me.pnlData.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlData.Location = New System.Drawing.Point(0, 0)
        Me.pnlData.Name = "pnlData"
        Me.pnlData.Size = New System.Drawing.Size(1100, 526)
        Me.pnlData.TabIndex = 6
        '
        'Panel1
        '
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Panel1.Controls.Add(Me.dtpSfSt01)
        Me.Panel1.Controls.Add(Me.Label8)
        Me.Panel1.Controls.Add(Me.Label9)
        Me.Panel1.Controls.Add(Me.ChkC)
        Me.Panel1.Controls.Add(Me.txtAliceA)
        Me.Panel1.Controls.Add(Me.chkB)
        Me.Panel1.Controls.Add(Me.txtSfMin01)
        Me.Panel1.Controls.Add(Me.txtAliceB)
        Me.Panel1.Controls.Add(Me.chkA)
        Me.Panel1.Controls.Add(Me.txtBkMin01)
        Me.Panel1.Controls.Add(Me.dtpBkEd03)
        Me.Panel1.Controls.Add(Me.txtAliceC)
        Me.Panel1.Controls.Add(Me.dtpBkEd02)
        Me.Panel1.Controls.Add(Me.txtSfMin02)
        Me.Panel1.Controls.Add(Me.dtpBkEd01)
        Me.Panel1.Controls.Add(Me.txtSfMin03)
        Me.Panel1.Controls.Add(Me.dtpSfEd03)
        Me.Panel1.Controls.Add(Me.txtBkMin02)
        Me.Panel1.Controls.Add(Me.dtpSfEd02)
        Me.Panel1.Controls.Add(Me.txtBkMin03)
        Me.Panel1.Controls.Add(Me.dtpSfEd01)
        Me.Panel1.Controls.Add(Me.Label4)
        Me.Panel1.Controls.Add(Me.dtpBkSt03)
        Me.Panel1.Controls.Add(Me.Label6)
        Me.Panel1.Controls.Add(Me.dtpBkSt02)
        Me.Panel1.Controls.Add(Me.Label10)
        Me.Panel1.Controls.Add(Me.dtpBkSt01)
        Me.Panel1.Controls.Add(Me.Label7)
        Me.Panel1.Controls.Add(Me.dtpSfSt03)
        Me.Panel1.Controls.Add(Me.Label11)
        Me.Panel1.Controls.Add(Me.dtpSfSt02)
        Me.Panel1.Location = New System.Drawing.Point(19, 62)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(852, 137)
        Me.Panel1.TabIndex = 34
        '
        'dtpSfSt01
        '
        Me.dtpSfSt01.Format = System.Windows.Forms.DateTimePickerFormat.Time
        Me.dtpSfSt01.Location = New System.Drawing.Point(218, 33)
        Me.dtpSfSt01.Name = "dtpSfSt01"
        Me.dtpSfSt01.ShowUpDown = True
        Me.dtpSfSt01.Size = New System.Drawing.Size(89, 20)
        Me.dtpSfSt01.TabIndex = 10
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.ForeColor = System.Drawing.Color.Maroon
        Me.Label8.Location = New System.Drawing.Point(408, 10)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(81, 16)
        Me.Label8.TabIndex = 1
        Me.Label8.Text = "Shift Duration"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.ForeColor = System.Drawing.Color.Maroon
        Me.Label9.Location = New System.Drawing.Point(561, 10)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(79, 16)
        Me.Label9.TabIndex = 1
        Me.Label9.Text = "Break Minute"
        '
        'ChkC
        '
        Me.ChkC.AutoSize = True
        Me.ChkC.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ChkC.ForeColor = System.Drawing.Color.Maroon
        Me.ChkC.Location = New System.Drawing.Point(9, 107)
        Me.ChkC.Name = "ChkC"
        Me.ChkC.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.ChkC.Size = New System.Drawing.Size(61, 20)
        Me.ChkC.TabIndex = 24
        Me.ChkC.Text = "Shift C"
        Me.ChkC.UseVisualStyleBackColor = True
        '
        'txtAliceA
        '
        Me.txtAliceA.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAliceA.ForeColor = System.Drawing.Color.PeachPuff
        Me.txtAliceA.Location = New System.Drawing.Point(104, 33)
        Me.txtAliceA.MaxLength = 10
        Me.txtAliceA.Name = "txtAliceA"
        Me.txtAliceA.Size = New System.Drawing.Size(75, 20)
        Me.txtAliceA.TabIndex = 9
        '
        'chkB
        '
        Me.chkB.AutoSize = True
        Me.chkB.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkB.ForeColor = System.Drawing.Color.Maroon
        Me.chkB.Location = New System.Drawing.Point(9, 71)
        Me.chkB.Name = "chkB"
        Me.chkB.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.chkB.Size = New System.Drawing.Size(61, 20)
        Me.chkB.TabIndex = 16
        Me.chkB.Text = "Shift B"
        Me.chkB.UseVisualStyleBackColor = True
        '
        'txtSfMin01
        '
        Me.txtSfMin01.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSfMin01.ForeColor = System.Drawing.Color.PeachPuff
        Me.txtSfMin01.Location = New System.Drawing.Point(408, 33)
        Me.txtSfMin01.Name = "txtSfMin01"
        Me.txtSfMin01.Size = New System.Drawing.Size(85, 20)
        Me.txtSfMin01.TabIndex = 12
        '
        'txtAliceB
        '
        Me.txtAliceB.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAliceB.ForeColor = System.Drawing.Color.PeachPuff
        Me.txtAliceB.Location = New System.Drawing.Point(104, 69)
        Me.txtAliceB.MaxLength = 10
        Me.txtAliceB.Name = "txtAliceB"
        Me.txtAliceB.Size = New System.Drawing.Size(75, 20)
        Me.txtAliceB.TabIndex = 17
        '
        'chkA
        '
        Me.chkA.AutoSize = True
        Me.chkA.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkA.ForeColor = System.Drawing.Color.Maroon
        Me.chkA.Location = New System.Drawing.Point(9, 35)
        Me.chkA.Name = "chkA"
        Me.chkA.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.chkA.Size = New System.Drawing.Size(62, 20)
        Me.chkA.TabIndex = 8
        Me.chkA.Text = "Shift A"
        Me.chkA.UseVisualStyleBackColor = True
        '
        'txtBkMin01
        '
        Me.txtBkMin01.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtBkMin01.ForeColor = System.Drawing.Color.PeachPuff
        Me.txtBkMin01.Location = New System.Drawing.Point(561, 33)
        Me.txtBkMin01.Name = "txtBkMin01"
        Me.txtBkMin01.Size = New System.Drawing.Size(82, 20)
        Me.txtBkMin01.TabIndex = 13
        '
        'dtpBkEd03
        '
        Me.dtpBkEd03.Format = System.Windows.Forms.DateTimePickerFormat.Time
        Me.dtpBkEd03.Location = New System.Drawing.Point(745, 105)
        Me.dtpBkEd03.Name = "dtpBkEd03"
        Me.dtpBkEd03.ShowUpDown = True
        Me.dtpBkEd03.Size = New System.Drawing.Size(89, 20)
        Me.dtpBkEd03.TabIndex = 31
        '
        'txtAliceC
        '
        Me.txtAliceC.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAliceC.ForeColor = System.Drawing.Color.PeachPuff
        Me.txtAliceC.Location = New System.Drawing.Point(104, 105)
        Me.txtAliceC.MaxLength = 10
        Me.txtAliceC.Name = "txtAliceC"
        Me.txtAliceC.Size = New System.Drawing.Size(75, 20)
        Me.txtAliceC.TabIndex = 25
        '
        'dtpBkEd02
        '
        Me.dtpBkEd02.Format = System.Windows.Forms.DateTimePickerFormat.Time
        Me.dtpBkEd02.Location = New System.Drawing.Point(745, 69)
        Me.dtpBkEd02.Name = "dtpBkEd02"
        Me.dtpBkEd02.ShowUpDown = True
        Me.dtpBkEd02.Size = New System.Drawing.Size(89, 20)
        Me.dtpBkEd02.TabIndex = 23
        '
        'txtSfMin02
        '
        Me.txtSfMin02.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSfMin02.ForeColor = System.Drawing.Color.PeachPuff
        Me.txtSfMin02.Location = New System.Drawing.Point(408, 69)
        Me.txtSfMin02.Name = "txtSfMin02"
        Me.txtSfMin02.Size = New System.Drawing.Size(85, 20)
        Me.txtSfMin02.TabIndex = 20
        '
        'dtpBkEd01
        '
        Me.dtpBkEd01.Format = System.Windows.Forms.DateTimePickerFormat.Time
        Me.dtpBkEd01.Location = New System.Drawing.Point(745, 33)
        Me.dtpBkEd01.Name = "dtpBkEd01"
        Me.dtpBkEd01.ShowUpDown = True
        Me.dtpBkEd01.Size = New System.Drawing.Size(89, 20)
        Me.dtpBkEd01.TabIndex = 15
        '
        'txtSfMin03
        '
        Me.txtSfMin03.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSfMin03.ForeColor = System.Drawing.Color.PeachPuff
        Me.txtSfMin03.Location = New System.Drawing.Point(408, 105)
        Me.txtSfMin03.Name = "txtSfMin03"
        Me.txtSfMin03.Size = New System.Drawing.Size(85, 20)
        Me.txtSfMin03.TabIndex = 28
        '
        'dtpSfEd03
        '
        Me.dtpSfEd03.Format = System.Windows.Forms.DateTimePickerFormat.Time
        Me.dtpSfEd03.Location = New System.Drawing.Point(313, 105)
        Me.dtpSfEd03.Name = "dtpSfEd03"
        Me.dtpSfEd03.ShowUpDown = True
        Me.dtpSfEd03.Size = New System.Drawing.Size(89, 20)
        Me.dtpSfEd03.TabIndex = 27
        '
        'txtBkMin02
        '
        Me.txtBkMin02.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtBkMin02.ForeColor = System.Drawing.Color.PeachPuff
        Me.txtBkMin02.Location = New System.Drawing.Point(561, 69)
        Me.txtBkMin02.Name = "txtBkMin02"
        Me.txtBkMin02.Size = New System.Drawing.Size(82, 20)
        Me.txtBkMin02.TabIndex = 21
        '
        'dtpSfEd02
        '
        Me.dtpSfEd02.Format = System.Windows.Forms.DateTimePickerFormat.Time
        Me.dtpSfEd02.Location = New System.Drawing.Point(313, 69)
        Me.dtpSfEd02.Name = "dtpSfEd02"
        Me.dtpSfEd02.ShowUpDown = True
        Me.dtpSfEd02.Size = New System.Drawing.Size(89, 20)
        Me.dtpSfEd02.TabIndex = 19
        '
        'txtBkMin03
        '
        Me.txtBkMin03.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtBkMin03.ForeColor = System.Drawing.Color.PeachPuff
        Me.txtBkMin03.Location = New System.Drawing.Point(561, 105)
        Me.txtBkMin03.Name = "txtBkMin03"
        Me.txtBkMin03.Size = New System.Drawing.Size(82, 20)
        Me.txtBkMin03.TabIndex = 29
        '
        'dtpSfEd01
        '
        Me.dtpSfEd01.Format = System.Windows.Forms.DateTimePickerFormat.Time
        Me.dtpSfEd01.Location = New System.Drawing.Point(313, 33)
        Me.dtpSfEd01.Name = "dtpSfEd01"
        Me.dtpSfEd01.ShowUpDown = True
        Me.dtpSfEd01.Size = New System.Drawing.Size(89, 20)
        Me.dtpSfEd01.TabIndex = 11
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.Maroon
        Me.Label4.Location = New System.Drawing.Point(93, 10)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(95, 16)
        Me.Label4.TabIndex = 1
        Me.Label4.Text = "Shift Alice Name"
        '
        'dtpBkSt03
        '
        Me.dtpBkSt03.Format = System.Windows.Forms.DateTimePickerFormat.Time
        Me.dtpBkSt03.Location = New System.Drawing.Point(650, 105)
        Me.dtpBkSt03.Name = "dtpBkSt03"
        Me.dtpBkSt03.ShowUpDown = True
        Me.dtpBkSt03.Size = New System.Drawing.Size(89, 20)
        Me.dtpBkSt03.TabIndex = 30
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.ForeColor = System.Drawing.Color.Maroon
        Me.Label6.Location = New System.Drawing.Point(215, 10)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(89, 16)
        Me.Label6.TabIndex = 1
        Me.Label6.Text = "Shift Start Time"
        '
        'dtpBkSt02
        '
        Me.dtpBkSt02.Format = System.Windows.Forms.DateTimePickerFormat.Time
        Me.dtpBkSt02.Location = New System.Drawing.Point(650, 69)
        Me.dtpBkSt02.Name = "dtpBkSt02"
        Me.dtpBkSt02.ShowUpDown = True
        Me.dtpBkSt02.Size = New System.Drawing.Size(89, 20)
        Me.dtpBkSt02.TabIndex = 22
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.ForeColor = System.Drawing.Color.Maroon
        Me.Label10.Location = New System.Drawing.Point(643, 10)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(97, 16)
        Me.Label10.TabIndex = 1
        Me.Label10.Text = "Break Time Start"
        '
        'dtpBkSt01
        '
        Me.dtpBkSt01.Format = System.Windows.Forms.DateTimePickerFormat.Time
        Me.dtpBkSt01.Location = New System.Drawing.Point(650, 33)
        Me.dtpBkSt01.Name = "dtpBkSt01"
        Me.dtpBkSt01.ShowUpDown = True
        Me.dtpBkSt01.Size = New System.Drawing.Size(89, 20)
        Me.dtpBkSt01.TabIndex = 14
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.ForeColor = System.Drawing.Color.Maroon
        Me.Label7.Location = New System.Drawing.Point(312, 10)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(84, 16)
        Me.Label7.TabIndex = 1
        Me.Label7.Text = "Shift End Time"
        '
        'dtpSfSt03
        '
        Me.dtpSfSt03.Format = System.Windows.Forms.DateTimePickerFormat.Time
        Me.dtpSfSt03.Location = New System.Drawing.Point(218, 105)
        Me.dtpSfSt03.Name = "dtpSfSt03"
        Me.dtpSfSt03.ShowUpDown = True
        Me.dtpSfSt03.Size = New System.Drawing.Size(89, 20)
        Me.dtpSfSt03.TabIndex = 26
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.ForeColor = System.Drawing.Color.Maroon
        Me.Label11.Location = New System.Drawing.Point(741, 10)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(92, 16)
        Me.Label11.TabIndex = 1
        Me.Label11.Text = "Break Time End"
        '
        'dtpSfSt02
        '
        Me.dtpSfSt02.Format = System.Windows.Forms.DateTimePickerFormat.Time
        Me.dtpSfSt02.Location = New System.Drawing.Point(218, 69)
        Me.dtpSfSt02.Name = "dtpSfSt02"
        Me.dtpSfSt02.ShowUpDown = True
        Me.dtpSfSt02.Size = New System.Drawing.Size(89, 20)
        Me.dtpSfSt02.TabIndex = 18
        '
        'chkOt
        '
        Me.chkOt.AutoSize = True
        Me.chkOt.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkOt.ForeColor = System.Drawing.Color.Maroon
        Me.chkOt.Location = New System.Drawing.Point(562, 23)
        Me.chkOt.Name = "chkOt"
        Me.chkOt.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.chkOt.Size = New System.Drawing.Size(98, 20)
        Me.chkOt.TabIndex = 32
        Me.chkOt.Text = "O.T. Allowed"
        Me.chkOt.UseVisualStyleBackColor = True
        '
        'dtpEff
        '
        Me.dtpEff.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpEff.Location = New System.Drawing.Point(88, 205)
        Me.dtpEff.Name = "dtpEff"
        Me.dtpEff.Size = New System.Drawing.Size(89, 20)
        Me.dtpEff.TabIndex = 7
        Me.dtpEff.Visible = False
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.ForeColor = System.Drawing.Color.Maroon
        Me.Label5.Location = New System.Drawing.Point(17, 209)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(70, 16)
        Me.Label5.TabIndex = 1
        Me.Label5.Text = "Effect From"
        Me.Label5.Visible = False
        '
        'txtOt
        '
        Me.txtOt.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtOt.ForeColor = System.Drawing.Color.PeachPuff
        Me.txtOt.Location = New System.Drawing.Point(792, 21)
        Me.txtOt.MaxLength = 3
        Me.txtOt.Name = "txtOt"
        Me.txtOt.Size = New System.Drawing.Size(36, 20)
        Me.txtOt.TabIndex = 33
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.Maroon
        Me.Label2.Location = New System.Drawing.Point(827, 25)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(44, 16)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Minute"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.Maroon
        Me.Label3.Location = New System.Drawing.Point(709, 25)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(80, 16)
        Me.Label3.TabIndex = 1
        Me.Label3.Text = "Minimum O.T."
        '
        'frmMasShift
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.ClientSize = New System.Drawing.Size(1100, 526)
        Me.ControlBox = False
        Me.Controls.Add(Me.pnlData)
        Me.Controls.Add(Me.grdShift)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Name = "frmMasShift"
        Me.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        CType(Me.grdShift, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlData.ResumeLayout(False)
        Me.pnlData.PerformLayout()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents grdShift As System.Windows.Forms.DataGridView
    Friend WithEvents txtGroup As System.Windows.Forms.TextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents pnlData As System.Windows.Forms.Panel
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents txtAliceA As System.Windows.Forms.TextBox
    Friend WithEvents dtpSfSt01 As System.Windows.Forms.DateTimePicker
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents chkA As System.Windows.Forms.CheckBox
    Friend WithEvents dtpBkEd03 As System.Windows.Forms.DateTimePicker
    Friend WithEvents dtpBkEd02 As System.Windows.Forms.DateTimePicker
    Friend WithEvents dtpBkEd01 As System.Windows.Forms.DateTimePicker
    Friend WithEvents dtpSfEd03 As System.Windows.Forms.DateTimePicker
    Friend WithEvents dtpSfEd02 As System.Windows.Forms.DateTimePicker
    Friend WithEvents dtpSfEd01 As System.Windows.Forms.DateTimePicker
    Friend WithEvents dtpBkSt03 As System.Windows.Forms.DateTimePicker
    Friend WithEvents dtpBkSt02 As System.Windows.Forms.DateTimePicker
    Friend WithEvents dtpBkSt01 As System.Windows.Forms.DateTimePicker
    Friend WithEvents dtpSfSt03 As System.Windows.Forms.DateTimePicker
    Friend WithEvents dtpSfSt02 As System.Windows.Forms.DateTimePicker
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents txtBkMin03 As System.Windows.Forms.TextBox
    Friend WithEvents txtBkMin02 As System.Windows.Forms.TextBox
    Friend WithEvents txtSfMin03 As System.Windows.Forms.TextBox
    Friend WithEvents txtSfMin02 As System.Windows.Forms.TextBox
    Friend WithEvents txtAliceC As System.Windows.Forms.TextBox
    Friend WithEvents txtBkMin01 As System.Windows.Forms.TextBox
    Friend WithEvents txtAliceB As System.Windows.Forms.TextBox
    Friend WithEvents txtSfMin01 As System.Windows.Forms.TextBox
    Friend WithEvents ChkC As System.Windows.Forms.CheckBox
    Friend WithEvents chkB As System.Windows.Forms.CheckBox
    Friend WithEvents chkOt As System.Windows.Forms.CheckBox
    Friend WithEvents txtOt As System.Windows.Forms.TextBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents dtpEff As System.Windows.Forms.DateTimePicker
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Label2 As System.Windows.Forms.Label
End Class
