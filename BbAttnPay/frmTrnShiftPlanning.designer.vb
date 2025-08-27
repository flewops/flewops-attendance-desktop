<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmTrnShiftPlanning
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
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle6 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle7 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle8 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.cmbYear = New System.Windows.Forms.ComboBox()
        Me.txtEmpl = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.grdShiftPlan = New System.Windows.Forms.DataGridView()
        Me.ContOverAllShift = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.ContAutoShift = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.AutoAssignShift = New System.Windows.Forms.ToolStripMenuItem()
        Me.RECALCLATEATTENDANCEToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.CancelMenu = New System.Windows.Forms.ToolStripMenuItem()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.txtBranch = New System.Windows.Forms.TextBox()
        Me.ContFindBran = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.lblBran = New System.Windows.Forms.Label()
        Me.txtDept = New System.Windows.Forms.TextBox()
        Me.ContFindDept = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.lblDept = New System.Windows.Forms.Label()
        Me.txtShift = New System.Windows.Forms.TextBox()
        Me.ContShift = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.lblShift = New System.Windows.Forms.Label()
        Me.PanelWait = New System.Windows.Forms.Panel()
        Me.LabelWait = New System.Windows.Forms.Label()
        Me.lblEmpName = New System.Windows.Forms.Label()
        CType(Me.grdShiftPlan, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ContAutoShift.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.PanelWait.SuspendLayout()
        Me.SuspendLayout()
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Trebuchet MS", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.ForeColor = System.Drawing.Color.Maroon
        Me.Label5.Location = New System.Drawing.Point(207, 7)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(64, 18)
        Me.Label5.TabIndex = 88
        Me.Label5.Text = "Employee"
        '
        'cmbYear
        '
        Me.cmbYear.BackColor = System.Drawing.Color.White
        Me.cmbYear.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cmbYear.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbYear.ForeColor = System.Drawing.Color.Navy
        Me.cmbYear.FormattingEnabled = True
        Me.cmbYear.Location = New System.Drawing.Point(84, 3)
        Me.cmbYear.Name = "cmbYear"
        Me.cmbYear.Size = New System.Drawing.Size(115, 24)
        Me.cmbYear.TabIndex = 12
        '
        'txtEmpl
        '
        Me.txtEmpl.BackColor = System.Drawing.Color.White
        Me.txtEmpl.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtEmpl.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtEmpl.ForeColor = System.Drawing.Color.PeachPuff
        Me.txtEmpl.Location = New System.Drawing.Point(281, 4)
        Me.txtEmpl.Name = "txtEmpl"
        Me.txtEmpl.Size = New System.Drawing.Size(107, 20)
        Me.txtEmpl.TabIndex = 89
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.BackColor = System.Drawing.Color.PeachPuff
        Me.Label4.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.Maroon
        Me.Label4.Location = New System.Drawing.Point(11, 8)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(70, 16)
        Me.Label4.TabIndex = 13
        Me.Label4.Text = "Mon && Year"
        '
        'grdShiftPlan
        '
        Me.grdShiftPlan.AllowUserToAddRows = False
        Me.grdShiftPlan.AllowUserToDeleteRows = False
        Me.grdShiftPlan.BackgroundColor = System.Drawing.Color.PeachPuff
        Me.grdShiftPlan.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.grdShiftPlan.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Sunken
        Me.grdShiftPlan.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken
        DataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(CType(CType(53, Byte), Integer), CType(CType(123, Byte), Integer), CType(CType(118, Byte), Integer))
        DataGridViewCellStyle5.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle5.ForeColor = System.Drawing.Color.Maroon
        DataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.White
        DataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(53, Byte), Integer), CType(CType(123, Byte), Integer), CType(CType(118, Byte), Integer))
        DataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.grdShiftPlan.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle5
        Me.grdShiftPlan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle6.BackColor = System.Drawing.Color.Teal
        DataGridViewCellStyle6.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.ControlLight
        DataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.Tomato
        DataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.grdShiftPlan.DefaultCellStyle = DataGridViewCellStyle6
        Me.grdShiftPlan.Dock = System.Windows.Forms.DockStyle.Fill
        Me.grdShiftPlan.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnKeystroke
        Me.grdShiftPlan.GridColor = System.Drawing.Color.White
        Me.grdShiftPlan.Location = New System.Drawing.Point(0, 31)
        Me.grdShiftPlan.Name = "grdShiftPlan"
        DataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle7.BackColor = System.Drawing.Color.FromArgb(CType(CType(53, Byte), Integer), CType(CType(123, Byte), Integer), CType(CType(118, Byte), Integer))
        DataGridViewCellStyle7.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle7.ForeColor = System.Drawing.Color.Maroon
        DataGridViewCellStyle7.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(53, Byte), Integer), CType(CType(123, Byte), Integer), CType(CType(118, Byte), Integer))
        DataGridViewCellStyle7.SelectionForeColor = System.Drawing.Color.Maroon
        DataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.grdShiftPlan.RowHeadersDefaultCellStyle = DataGridViewCellStyle7
        Me.grdShiftPlan.RowHeadersVisible = False
        DataGridViewCellStyle8.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle8.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle8.ForeColor = System.Drawing.Color.FromArgb(CType(CType(53, Byte), Integer), CType(CType(123, Byte), Integer), CType(CType(118, Byte), Integer))
        DataGridViewCellStyle8.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(53, Byte), Integer), CType(CType(123, Byte), Integer), CType(CType(118, Byte), Integer))
        Me.grdShiftPlan.RowsDefaultCellStyle = DataGridViewCellStyle8
        Me.grdShiftPlan.Size = New System.Drawing.Size(1263, 529)
        Me.grdShiftPlan.TabIndex = 0
        '
        'ContOverAllShift
        '
        Me.ContOverAllShift.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ContOverAllShift.Name = "ContextMenuStrip1"
        Me.ContOverAllShift.Size = New System.Drawing.Size(61, 4)
        '
        'ContAutoShift
        '
        Me.ContAutoShift.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ContAutoShift.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.AutoAssignShift, Me.RECALCLATEATTENDANCEToolStripMenuItem, Me.CancelMenu})
        Me.ContAutoShift.Name = "ContextMenuStrip1"
        Me.ContAutoShift.Size = New System.Drawing.Size(223, 70)
        '
        'AutoAssignShift
        '
        Me.AutoAssignShift.ForeColor = System.Drawing.Color.Navy
        Me.AutoAssignShift.Name = "AutoAssignShift"
        Me.AutoAssignShift.Size = New System.Drawing.Size(222, 22)
        Me.AutoAssignShift.Text = "AUTO ASSIGN (shifts)"
        '
        'RECALCLATEATTENDANCEToolStripMenuItem
        '
        Me.RECALCLATEATTENDANCEToolStripMenuItem.ForeColor = System.Drawing.Color.DarkGreen
        Me.RECALCLATEATTENDANCEToolStripMenuItem.Name = "RECALCLATEATTENDANCEToolStripMenuItem"
        Me.RECALCLATEATTENDANCEToolStripMenuItem.Size = New System.Drawing.Size(222, 22)
        Me.RECALCLATEATTENDANCEToolStripMenuItem.Text = "RE-CALCLATE ATTENDANCE"
        '
        'CancelMenu
        '
        Me.CancelMenu.ForeColor = System.Drawing.Color.OrangeRed
        Me.CancelMenu.Name = "CancelMenu"
        Me.CancelMenu.Size = New System.Drawing.Size(222, 22)
        Me.CancelMenu.Text = "CANCEL"
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.Label5)
        Me.Panel1.Controls.Add(Me.txtBranch)
        Me.Panel1.Controls.Add(Me.cmbYear)
        Me.Panel1.Controls.Add(Me.Label4)
        Me.Panel1.Controls.Add(Me.txtEmpl)
        Me.Panel1.Controls.Add(Me.lblBran)
        Me.Panel1.Controls.Add(Me.txtDept)
        Me.Panel1.Controls.Add(Me.lblDept)
        Me.Panel1.Controls.Add(Me.txtShift)
        Me.Panel1.Controls.Add(Me.lblShift)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1263, 31)
        Me.Panel1.TabIndex = 90
        '
        'txtBranch
        '
        Me.txtBranch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtBranch.ContextMenuStrip = Me.ContFindBran
        Me.txtBranch.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtBranch.Location = New System.Drawing.Point(444, 4)
        Me.txtBranch.Name = "txtBranch"
        Me.txtBranch.Size = New System.Drawing.Size(227, 20)
        Me.txtBranch.TabIndex = 123
        '
        'ContFindBran
        '
        Me.ContFindBran.Name = "ContBran"
        Me.ContFindBran.Size = New System.Drawing.Size(61, 4)
        '
        'lblBran
        '
        Me.lblBran.AutoSize = True
        Me.lblBran.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblBran.ForeColor = System.Drawing.Color.Maroon
        Me.lblBran.Location = New System.Drawing.Point(388, 7)
        Me.lblBran.Name = "lblBran"
        Me.lblBran.Size = New System.Drawing.Size(52, 16)
        Me.lblBran.TabIndex = 120
        Me.lblBran.Text = "BRANCH"
        '
        'txtDept
        '
        Me.txtDept.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtDept.ContextMenuStrip = Me.ContFindDept
        Me.txtDept.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDept.Location = New System.Drawing.Point(707, 4)
        Me.txtDept.Name = "txtDept"
        Me.txtDept.Size = New System.Drawing.Size(227, 20)
        Me.txtDept.TabIndex = 124
        '
        'ContFindDept
        '
        Me.ContFindDept.Name = "ContextMenuStrip5"
        Me.ContFindDept.Size = New System.Drawing.Size(61, 4)
        '
        'lblDept
        '
        Me.lblDept.AutoSize = True
        Me.lblDept.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDept.ForeColor = System.Drawing.Color.Maroon
        Me.lblDept.Location = New System.Drawing.Point(669, 7)
        Me.lblDept.Name = "lblDept"
        Me.lblDept.Size = New System.Drawing.Size(34, 16)
        Me.lblDept.TabIndex = 122
        Me.lblDept.Text = "DEPT"
        '
        'txtShift
        '
        Me.txtShift.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtShift.ContextMenuStrip = Me.ContShift
        Me.txtShift.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtShift.Location = New System.Drawing.Point(981, 4)
        Me.txtShift.Name = "txtShift"
        Me.txtShift.Size = New System.Drawing.Size(279, 20)
        Me.txtShift.TabIndex = 125
        '
        'ContShift
        '
        Me.ContShift.Name = "ContShift"
        Me.ContShift.Size = New System.Drawing.Size(61, 4)
        '
        'lblShift
        '
        Me.lblShift.AutoSize = True
        Me.lblShift.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblShift.ForeColor = System.Drawing.Color.Maroon
        Me.lblShift.Location = New System.Drawing.Point(941, 7)
        Me.lblShift.Name = "lblShift"
        Me.lblShift.Size = New System.Drawing.Size(38, 16)
        Me.lblShift.TabIndex = 121
        Me.lblShift.Text = "SHIFT"
        '
        'PanelWait
        '
        Me.PanelWait.Controls.Add(Me.lblEmpName)
        Me.PanelWait.Controls.Add(Me.LabelWait)
        Me.PanelWait.Location = New System.Drawing.Point(233, 230)
        Me.PanelWait.Name = "PanelWait"
        Me.PanelWait.Size = New System.Drawing.Size(797, 101)
        Me.PanelWait.TabIndex = 119
        Me.PanelWait.Visible = False
        '
        'LabelWait
        '
        Me.LabelWait.AutoSize = True
        Me.LabelWait.Font = New System.Drawing.Font("Trebuchet MS", 36.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelWait.ForeColor = System.Drawing.Color.Maroon
        Me.LabelWait.Location = New System.Drawing.Point(228, 17)
        Me.LabelWait.Name = "LabelWait"
        Me.LabelWait.Size = New System.Drawing.Size(331, 61)
        Me.LabelWait.TabIndex = 51
        Me.LabelWait.Text = "Please Wait..."
        '
        'lblEmpName
        '
        Me.lblEmpName.AutoSize = True
        Me.lblEmpName.Font = New System.Drawing.Font("Trebuchet MS", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblEmpName.ForeColor = System.Drawing.Color.Maroon
        Me.lblEmpName.Location = New System.Drawing.Point(4, 76)
        Me.lblEmpName.Name = "lblEmpName"
        Me.lblEmpName.Size = New System.Drawing.Size(39, 18)
        Me.lblEmpName.TabIndex = 123
        Me.lblEmpName.Text = "DEPT"
        '
        'frmTrnShiftPlanning
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.BackColor = System.Drawing.Color.PeachPuff
        Me.ClientSize = New System.Drawing.Size(1263, 560)
        Me.ControlBox = False
        Me.Controls.Add(Me.PanelWait)
        Me.Controls.Add(Me.grdShiftPlan)
        Me.Controls.Add(Me.Panel1)
        Me.ForeColor = System.Drawing.SystemColors.ControlLight
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Name = "frmTrnShiftPlanning"
        Me.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        CType(Me.grdShiftPlan, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ContAutoShift.ResumeLayout(False)
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.PanelWait.ResumeLayout(False)
        Me.PanelWait.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents cmbYear As System.Windows.Forms.ComboBox
    Friend WithEvents grdShiftPlan As System.Windows.Forms.DataGridView
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents ContOverAllShift As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents ContAutoShift As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents AutoAssignShift As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents CancelMenu As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents txtEmpl As System.Windows.Forms.TextBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents txtShift As System.Windows.Forms.TextBox
    Friend WithEvents txtBranch As System.Windows.Forms.TextBox
    Friend WithEvents txtDept As System.Windows.Forms.TextBox
    Friend WithEvents lblShift As System.Windows.Forms.Label
    Friend WithEvents lblDept As System.Windows.Forms.Label
    Friend WithEvents lblBran As System.Windows.Forms.Label
    Friend WithEvents ContFindBran As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents ContShift As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents ContFindDept As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents PanelWait As System.Windows.Forms.Panel
    Friend WithEvents LabelWait As System.Windows.Forms.Label
    Friend WithEvents RECALCLATEATTENDANCEToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents lblEmpName As System.Windows.Forms.Label
End Class
