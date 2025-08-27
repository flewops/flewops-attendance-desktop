<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmTrnPayCalcMon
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
        Me.components = New System.ComponentModel.Container()
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle6 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle7 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle8 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle9 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle10 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle11 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.grdSalary = New System.Windows.Forms.DataGridView()
        Me.PanelEmployee = New System.Windows.Forms.Panel()
        Me.grdEmployee = New System.Windows.Forms.DataGridView()
        Me.ContextMenuStrip2 = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.SalaryToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.SelectToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.DeselectToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.PanelHeader = New System.Windows.Forms.Panel()
        Me.txtMonth = New System.Windows.Forms.TextBox()
        Me.txtYear = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtEmpName = New System.Windows.Forms.TextBox()
        Me.txtBranch = New System.Windows.Forms.TextBox()
        Me.ContBran = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.lblBran = New System.Windows.Forms.Label()
        Me.lblEmpName = New System.Windows.Forms.Label()
        Me.txtDept = New System.Windows.Forms.TextBox()
        Me.ContDept = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.lblDept = New System.Windows.Forms.Label()
        Me.txtCatg = New System.Windows.Forms.TextBox()
        Me.ContCatg = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.lblCatg = New System.Windows.Forms.Label()
        Me.grdMonthYear = New System.Windows.Forms.DataGridView()
        CType(Me.grdSalary, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelEmployee.SuspendLayout()
        CType(Me.grdEmployee, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ContextMenuStrip2.SuspendLayout()
        Me.PanelHeader.SuspendLayout()
        CType(Me.grdMonthYear, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'grdSalary
        '
        Me.grdSalary.AllowUserToAddRows = False
        Me.grdSalary.AllowUserToDeleteRows = False
        Me.grdSalary.BackgroundColor = System.Drawing.Color.PeachPuff
        Me.grdSalary.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.grdSalary.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Sunken
        Me.grdSalary.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(CType(CType(53, Byte), Integer), CType(CType(123, Byte), Integer), CType(CType(118, Byte), Integer))
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.Color.Maroon
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.White
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(53, Byte), Integer), CType(CType(123, Byte), Integer), CType(CType(118, Byte), Integer))
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.grdSalary.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.grdSalary.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.Color.Teal
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlLight
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.Tomato
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.grdSalary.DefaultCellStyle = DataGridViewCellStyle2
        Me.grdSalary.Dock = System.Windows.Forms.DockStyle.Fill
        Me.grdSalary.GridColor = System.Drawing.Color.White
        Me.grdSalary.Location = New System.Drawing.Point(0, 33)
        Me.grdSalary.Name = "grdSalary"
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(CType(CType(53, Byte), Integer), CType(CType(123, Byte), Integer), CType(CType(118, Byte), Integer))
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.Color.Maroon
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(53, Byte), Integer), CType(CType(123, Byte), Integer), CType(CType(118, Byte), Integer))
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.Maroon
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.grdSalary.RowHeadersDefaultCellStyle = DataGridViewCellStyle3
        Me.grdSalary.RowHeadersVisible = False
        DataGridViewCellStyle4.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle4.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(53, Byte), Integer), CType(CType(123, Byte), Integer), CType(CType(118, Byte), Integer))
        DataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(53, Byte), Integer), CType(CType(123, Byte), Integer), CType(CType(118, Byte), Integer))
        Me.grdSalary.RowsDefaultCellStyle = DataGridViewCellStyle4
        Me.grdSalary.Size = New System.Drawing.Size(1256, 552)
        Me.grdSalary.TabIndex = 0
        '
        'PanelEmployee
        '
        Me.PanelEmployee.BackColor = System.Drawing.Color.PeachPuff
        Me.PanelEmployee.Controls.Add(Me.grdEmployee)
        Me.PanelEmployee.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PanelEmployee.Location = New System.Drawing.Point(0, 33)
        Me.PanelEmployee.Name = "PanelEmployee"
        Me.PanelEmployee.Size = New System.Drawing.Size(1256, 552)
        Me.PanelEmployee.TabIndex = 16
        '
        'grdEmployee
        '
        Me.grdEmployee.AllowUserToAddRows = False
        Me.grdEmployee.AllowUserToDeleteRows = False
        Me.grdEmployee.BackgroundColor = System.Drawing.Color.PeachPuff
        DataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle5.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.grdEmployee.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle5
        Me.grdEmployee.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.grdEmployee.ContextMenuStrip = Me.ContextMenuStrip2
        Me.grdEmployee.Dock = System.Windows.Forms.DockStyle.Fill
        Me.grdEmployee.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter
        Me.grdEmployee.Location = New System.Drawing.Point(0, 0)
        Me.grdEmployee.Name = "grdEmployee"
        DataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle6.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.grdEmployee.RowHeadersDefaultCellStyle = DataGridViewCellStyle6
        Me.grdEmployee.RowHeadersVisible = False
        DataGridViewCellStyle7.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.grdEmployee.RowsDefaultCellStyle = DataGridViewCellStyle7
        Me.grdEmployee.Size = New System.Drawing.Size(1256, 552)
        Me.grdEmployee.TabIndex = 108
        '
        'ContextMenuStrip2
        '
        Me.ContextMenuStrip2.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.SalaryToolStripMenuItem, Me.SelectToolStripMenuItem, Me.DeselectToolStripMenuItem})
        Me.ContextMenuStrip2.Name = "ContextMenuStrip2"
        Me.ContextMenuStrip2.Size = New System.Drawing.Size(166, 70)
        '
        'SalaryToolStripMenuItem
        '
        Me.SalaryToolStripMenuItem.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold)
        Me.SalaryToolStripMenuItem.ForeColor = System.Drawing.Color.ForestGreen
        Me.SalaryToolStripMenuItem.Name = "SalaryToolStripMenuItem"
        Me.SalaryToolStripMenuItem.Size = New System.Drawing.Size(165, 22)
        Me.SalaryToolStripMenuItem.Text = "Salary Calculate"
        '
        'SelectToolStripMenuItem
        '
        Me.SelectToolStripMenuItem.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold)
        Me.SelectToolStripMenuItem.ForeColor = System.Drawing.Color.ForestGreen
        Me.SelectToolStripMenuItem.Name = "SelectToolStripMenuItem"
        Me.SelectToolStripMenuItem.Size = New System.Drawing.Size(165, 22)
        Me.SelectToolStripMenuItem.Text = "Select"
        '
        'DeselectToolStripMenuItem
        '
        Me.DeselectToolStripMenuItem.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold)
        Me.DeselectToolStripMenuItem.ForeColor = System.Drawing.Color.Red
        Me.DeselectToolStripMenuItem.Name = "DeselectToolStripMenuItem"
        Me.DeselectToolStripMenuItem.Size = New System.Drawing.Size(165, 22)
        Me.DeselectToolStripMenuItem.Text = "Deselect"
        '
        'PanelHeader
        '
        Me.PanelHeader.BackColor = System.Drawing.Color.PeachPuff
        Me.PanelHeader.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.PanelHeader.Controls.Add(Me.txtMonth)
        Me.PanelHeader.Controls.Add(Me.txtYear)
        Me.PanelHeader.Controls.Add(Me.Label2)
        Me.PanelHeader.Controls.Add(Me.Label1)
        Me.PanelHeader.Controls.Add(Me.txtEmpName)
        Me.PanelHeader.Controls.Add(Me.txtBranch)
        Me.PanelHeader.Controls.Add(Me.lblBran)
        Me.PanelHeader.Controls.Add(Me.lblEmpName)
        Me.PanelHeader.Controls.Add(Me.txtDept)
        Me.PanelHeader.Controls.Add(Me.lblDept)
        Me.PanelHeader.Controls.Add(Me.txtCatg)
        Me.PanelHeader.Controls.Add(Me.lblCatg)
        Me.PanelHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.PanelHeader.Location = New System.Drawing.Point(0, 0)
        Me.PanelHeader.Name = "PanelHeader"
        Me.PanelHeader.Size = New System.Drawing.Size(1256, 33)
        Me.PanelHeader.TabIndex = 16
        '
        'txtMonth
        '
        Me.txtMonth.BackColor = System.Drawing.Color.White
        Me.txtMonth.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtMonth.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtMonth.ForeColor = System.Drawing.Color.PeachPuff
        Me.txtMonth.Location = New System.Drawing.Point(132, 5)
        Me.txtMonth.Name = "txtMonth"
        Me.txtMonth.Size = New System.Drawing.Size(114, 20)
        Me.txtMonth.TabIndex = 138
        '
        'txtYear
        '
        Me.txtYear.BackColor = System.Drawing.Color.White
        Me.txtYear.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtYear.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtYear.ForeColor = System.Drawing.Color.PeachPuff
        Me.txtYear.Location = New System.Drawing.Point(40, 5)
        Me.txtYear.Name = "txtYear"
        Me.txtYear.Size = New System.Drawing.Size(48, 20)
        Me.txtYear.TabIndex = 137
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Trebuchet MS", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.Maroon
        Me.Label2.Location = New System.Drawing.Point(91, 6)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(44, 18)
        Me.Label2.TabIndex = 136
        Me.Label2.Text = "Month"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Trebuchet MS", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.Maroon
        Me.Label1.Location = New System.Drawing.Point(5, 6)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(34, 18)
        Me.Label1.TabIndex = 135
        Me.Label1.Text = "Year"
        '
        'txtEmpName
        '
        Me.txtEmpName.BackColor = System.Drawing.Color.White
        Me.txtEmpName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtEmpName.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtEmpName.ForeColor = System.Drawing.Color.PeachPuff
        Me.txtEmpName.Location = New System.Drawing.Point(317, 5)
        Me.txtEmpName.Name = "txtEmpName"
        Me.txtEmpName.Size = New System.Drawing.Size(123, 20)
        Me.txtEmpName.TabIndex = 89
        '
        'txtBranch
        '
        Me.txtBranch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtBranch.ContextMenuStrip = Me.ContBran
        Me.txtBranch.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtBranch.Location = New System.Drawing.Point(493, 5)
        Me.txtBranch.Name = "txtBranch"
        Me.txtBranch.Size = New System.Drawing.Size(227, 20)
        Me.txtBranch.TabIndex = 129
        '
        'ContBran
        '
        Me.ContBran.Name = "ContBran"
        Me.ContBran.Size = New System.Drawing.Size(61, 4)
        '
        'lblBran
        '
        Me.lblBran.AutoSize = True
        Me.lblBran.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblBran.ForeColor = System.Drawing.Color.Maroon
        Me.lblBran.Location = New System.Drawing.Point(446, 7)
        Me.lblBran.Name = "lblBran"
        Me.lblBran.Size = New System.Drawing.Size(52, 16)
        Me.lblBran.TabIndex = 126
        Me.lblBran.Text = "BRANCH"
        '
        'lblEmpName
        '
        Me.lblEmpName.AutoSize = True
        Me.lblEmpName.Font = New System.Drawing.Font("Trebuchet MS", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblEmpName.ForeColor = System.Drawing.Color.Maroon
        Me.lblEmpName.Location = New System.Drawing.Point(254, 6)
        Me.lblEmpName.Name = "lblEmpName"
        Me.lblEmpName.Size = New System.Drawing.Size(64, 18)
        Me.lblEmpName.TabIndex = 88
        Me.lblEmpName.Text = "Employee"
        '
        'txtDept
        '
        Me.txtDept.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtDept.ContextMenuStrip = Me.ContDept
        Me.txtDept.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDept.Location = New System.Drawing.Point(761, 5)
        Me.txtDept.Name = "txtDept"
        Me.txtDept.Size = New System.Drawing.Size(227, 20)
        Me.txtDept.TabIndex = 130
        '
        'ContDept
        '
        Me.ContDept.Name = "ContextMenuStrip5"
        Me.ContDept.Size = New System.Drawing.Size(61, 4)
        '
        'lblDept
        '
        Me.lblDept.AutoSize = True
        Me.lblDept.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDept.ForeColor = System.Drawing.Color.Maroon
        Me.lblDept.Location = New System.Drawing.Point(730, 7)
        Me.lblDept.Name = "lblDept"
        Me.lblDept.Size = New System.Drawing.Size(34, 16)
        Me.lblDept.TabIndex = 128
        Me.lblDept.Text = "DEPT"
        '
        'txtCatg
        '
        Me.txtCatg.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCatg.ContextMenuStrip = Me.ContCatg
        Me.txtCatg.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCatg.Location = New System.Drawing.Point(1047, 5)
        Me.txtCatg.Name = "txtCatg"
        Me.txtCatg.Size = New System.Drawing.Size(227, 20)
        Me.txtCatg.TabIndex = 131
        '
        'ContCatg
        '
        Me.ContCatg.Name = "ContShift"
        Me.ContCatg.Size = New System.Drawing.Size(61, 4)
        '
        'lblCatg
        '
        Me.lblCatg.AutoSize = True
        Me.lblCatg.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCatg.ForeColor = System.Drawing.Color.Maroon
        Me.lblCatg.Location = New System.Drawing.Point(994, 7)
        Me.lblCatg.Name = "lblCatg"
        Me.lblCatg.Size = New System.Drawing.Size(57, 16)
        Me.lblCatg.TabIndex = 127
        Me.lblCatg.Text = "Category"
        '
        'grdMonthYear
        '
        Me.grdMonthYear.AllowUserToAddRows = False
        Me.grdMonthYear.AllowUserToDeleteRows = False
        Me.grdMonthYear.BackgroundColor = System.Drawing.Color.PeachPuff
        DataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle8.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle8.Font = New System.Drawing.Font("Trebuchet MS", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle8.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.grdMonthYear.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle8
        Me.grdMonthYear.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.grdMonthYear.ContextMenuStrip = Me.ContextMenuStrip2
        DataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle9.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle9.Font = New System.Drawing.Font("Trebuchet MS", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle9.ForeColor = System.Drawing.SystemColors.ControlLight
        DataGridViewCellStyle9.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle9.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.grdMonthYear.DefaultCellStyle = DataGridViewCellStyle9
        Me.grdMonthYear.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter
        Me.grdMonthYear.Location = New System.Drawing.Point(0, 16)
        Me.grdMonthYear.Name = "grdMonthYear"
        DataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle10.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle10.Font = New System.Drawing.Font("Trebuchet MS", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle10.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle10.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle10.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle10.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.grdMonthYear.RowHeadersDefaultCellStyle = DataGridViewCellStyle10
        Me.grdMonthYear.RowHeadersVisible = False
        DataGridViewCellStyle11.Font = New System.Drawing.Font("Trebuchet MS", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.grdMonthYear.RowsDefaultCellStyle = DataGridViewCellStyle11
        Me.grdMonthYear.Size = New System.Drawing.Size(5, 552)
        Me.grdMonthYear.TabIndex = 110
        '
        'frmTrnPayCalcMon
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.BackColor = System.Drawing.Color.PeachPuff
        Me.ClientSize = New System.Drawing.Size(1256, 585)
        Me.ControlBox = False
        Me.Controls.Add(Me.grdMonthYear)
        Me.Controls.Add(Me.PanelEmployee)
        Me.Controls.Add(Me.grdSalary)
        Me.Controls.Add(Me.PanelHeader)
        Me.ForeColor = System.Drawing.SystemColors.ControlLight
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Name = "frmTrnPayCalcMon"
        Me.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        CType(Me.grdSalary, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelEmployee.ResumeLayout(False)
        CType(Me.grdEmployee, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ContextMenuStrip2.ResumeLayout(False)
        Me.PanelHeader.ResumeLayout(False)
        Me.PanelHeader.PerformLayout()
        CType(Me.grdMonthYear, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents grdSalary As System.Windows.Forms.DataGridView
    Friend WithEvents PanelEmployee As System.Windows.Forms.Panel
    Friend WithEvents PanelHeader As System.Windows.Forms.Panel
    Friend WithEvents grdEmployee As System.Windows.Forms.DataGridView
    Friend WithEvents ContextMenuStrip2 As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents SalaryToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents SelectToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents DeselectToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents txtEmpName As System.Windows.Forms.TextBox
    Friend WithEvents lblEmpName As System.Windows.Forms.Label
    Friend WithEvents txtBranch As System.Windows.Forms.TextBox
    Friend WithEvents ContBran As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents lblBran As System.Windows.Forms.Label
    Friend WithEvents txtDept As System.Windows.Forms.TextBox
    Friend WithEvents ContDept As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents lblDept As System.Windows.Forms.Label
    Friend WithEvents txtCatg As System.Windows.Forms.TextBox
    Friend WithEvents ContCatg As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents lblCatg As System.Windows.Forms.Label
    Friend WithEvents txtMonth As System.Windows.Forms.TextBox
    Friend WithEvents txtYear As System.Windows.Forms.TextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents grdMonthYear As System.Windows.Forms.DataGridView
End Class
