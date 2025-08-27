<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmMasLeaveAlowed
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
        Me.grdLeave = New System.Windows.Forms.DataGridView()
        Me.lblDays = New System.Windows.Forms.Label()
        Me.CmbYr = New System.Windows.Forms.ComboBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.txtFindEnroll = New System.Windows.Forms.TextBox()
        Me.Label21 = New System.Windows.Forms.Label()
        Me.txtFindCatg = New System.Windows.Forms.TextBox()
        Me.Label31 = New System.Windows.Forms.Label()
        Me.txtFindEmpl = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.txtFindBranch = New System.Windows.Forms.TextBox()
        Me.ContFindBran = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.lblBran = New System.Windows.Forms.Label()
        Me.txtFindDept = New System.Windows.Forms.TextBox()
        Me.ContFindDept = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.lblDept = New System.Windows.Forms.Label()
        Me.ContOverAllShift = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.ContAutoShift = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.AutoAssignShift = New System.Windows.Forms.ToolStripMenuItem()
        Me.CancelMenu = New System.Windows.Forms.ToolStripMenuItem()
        Me.ContFindCatg = New System.Windows.Forms.ContextMenuStrip(Me.components)
        CType(Me.grdLeave, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        Me.ContAutoShift.SuspendLayout()
        Me.SuspendLayout()
        '
        'grdLeave
        '
        Me.grdLeave.AllowUserToAddRows = False
        Me.grdLeave.AllowUserToDeleteRows = False
        Me.grdLeave.BackgroundColor = System.Drawing.Color.PeachPuff
        Me.grdLeave.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Sunken
        Me.grdLeave.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(CType(CType(53, Byte), Integer), CType(CType(123, Byte), Integer), CType(CType(118, Byte), Integer))
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.Color.Maroon
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.White
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(53, Byte), Integer), CType(CType(123, Byte), Integer), CType(CType(118, Byte), Integer))
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.grdLeave.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.grdLeave.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(53, Byte), Integer), CType(CType(123, Byte), Integer), CType(CType(118, Byte), Integer))
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.grdLeave.DefaultCellStyle = DataGridViewCellStyle2
        Me.grdLeave.Dock = System.Windows.Forms.DockStyle.Fill
        Me.grdLeave.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnKeystroke
        Me.grdLeave.GridColor = System.Drawing.Color.White
        Me.grdLeave.Location = New System.Drawing.Point(0, 35)
        Me.grdLeave.Name = "grdLeave"
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(CType(CType(53, Byte), Integer), CType(CType(123, Byte), Integer), CType(CType(118, Byte), Integer))
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.Color.Maroon
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(53, Byte), Integer), CType(CType(123, Byte), Integer), CType(CType(118, Byte), Integer))
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.Maroon
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.grdLeave.RowHeadersDefaultCellStyle = DataGridViewCellStyle3
        Me.grdLeave.RowHeadersVisible = False
        DataGridViewCellStyle4.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle4.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(53, Byte), Integer), CType(CType(123, Byte), Integer), CType(CType(118, Byte), Integer))
        DataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(53, Byte), Integer), CType(CType(123, Byte), Integer), CType(CType(118, Byte), Integer))
        DataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.Maroon
        Me.grdLeave.RowsDefaultCellStyle = DataGridViewCellStyle4
        Me.grdLeave.Size = New System.Drawing.Size(1259, 495)
        Me.grdLeave.TabIndex = 0
        '
        'lblDays
        '
        Me.lblDays.AutoSize = True
        Me.lblDays.Font = New System.Drawing.Font("Trebuchet MS", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDays.ForeColor = System.Drawing.Color.Maroon
        Me.lblDays.Location = New System.Drawing.Point(155, 9)
        Me.lblDays.Name = "lblDays"
        Me.lblDays.Size = New System.Drawing.Size(49, 18)
        Me.lblDays.TabIndex = 2
        Me.lblDays.Text = "Label4"
        '
        'CmbYr
        '
        Me.CmbYr.BackColor = System.Drawing.Color.White
        Me.CmbYr.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.CmbYr.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CmbYr.ForeColor = System.Drawing.Color.Navy
        Me.CmbYr.FormattingEnabled = True
        Me.CmbYr.Location = New System.Drawing.Point(44, 6)
        Me.CmbYr.Name = "CmbYr"
        Me.CmbYr.Size = New System.Drawing.Size(107, 24)
        Me.CmbYr.TabIndex = 3
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.Maroon
        Me.Label1.Location = New System.Drawing.Point(4, 10)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(34, 16)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Year"
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.txtFindEnroll)
        Me.Panel1.Controls.Add(Me.Label21)
        Me.Panel1.Controls.Add(Me.txtFindCatg)
        Me.Panel1.Controls.Add(Me.Label31)
        Me.Panel1.Controls.Add(Me.txtFindEmpl)
        Me.Panel1.Controls.Add(Me.lblDays)
        Me.Panel1.Controls.Add(Me.Label5)
        Me.Panel1.Controls.Add(Me.txtFindBranch)
        Me.Panel1.Controls.Add(Me.CmbYr)
        Me.Panel1.Controls.Add(Me.Label1)
        Me.Panel1.Controls.Add(Me.lblBran)
        Me.Panel1.Controls.Add(Me.txtFindDept)
        Me.Panel1.Controls.Add(Me.lblDept)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1259, 35)
        Me.Panel1.TabIndex = 2
        '
        'txtFindEnroll
        '
        Me.txtFindEnroll.BackColor = System.Drawing.Color.White
        Me.txtFindEnroll.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtFindEnroll.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtFindEnroll.ForeColor = System.Drawing.Color.PeachPuff
        Me.txtFindEnroll.Location = New System.Drawing.Point(473, 8)
        Me.txtFindEnroll.Name = "txtFindEnroll"
        Me.txtFindEnroll.Size = New System.Drawing.Size(65, 20)
        Me.txtFindEnroll.TabIndex = 140
        '
        'Label21
        '
        Me.Label21.AutoSize = True
        Me.Label21.Font = New System.Drawing.Font("Trebuchet MS", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label21.ForeColor = System.Drawing.Color.Maroon
        Me.Label21.Location = New System.Drawing.Point(411, 9)
        Me.Label21.Name = "Label21"
        Me.Label21.Size = New System.Drawing.Size(65, 18)
        Me.Label21.TabIndex = 139
        Me.Label21.Text = "Enroll No."
        '
        'txtFindCatg
        '
        Me.txtFindCatg.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtFindCatg.ContextMenuStrip = Me.ContFindCatg
        Me.txtFindCatg.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtFindCatg.Location = New System.Drawing.Point(1077, 8)
        Me.txtFindCatg.Name = "txtFindCatg"
        Me.txtFindCatg.Size = New System.Drawing.Size(170, 20)
        Me.txtFindCatg.TabIndex = 138
        '
        'Label31
        '
        Me.Label31.AutoSize = True
        Me.Label31.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label31.ForeColor = System.Drawing.Color.Maroon
        Me.Label31.Location = New System.Drawing.Point(1012, 10)
        Me.Label31.Name = "Label31"
        Me.Label31.Size = New System.Drawing.Size(68, 16)
        Me.Label31.TabIndex = 137
        Me.Label31.Text = "CATAGORY"
        '
        'txtFindEmpl
        '
        Me.txtFindEmpl.BackColor = System.Drawing.Color.White
        Me.txtFindEmpl.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtFindEmpl.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtFindEmpl.ForeColor = System.Drawing.Color.PeachPuff
        Me.txtFindEmpl.Location = New System.Drawing.Point(313, 8)
        Me.txtFindEmpl.Name = "txtFindEmpl"
        Me.txtFindEmpl.Size = New System.Drawing.Size(95, 20)
        Me.txtFindEmpl.TabIndex = 127
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Trebuchet MS", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.ForeColor = System.Drawing.Color.Maroon
        Me.Label5.Location = New System.Drawing.Point(249, 9)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(64, 18)
        Me.Label5.TabIndex = 126
        Me.Label5.Text = "Employee"
        '
        'txtFindBranch
        '
        Me.txtFindBranch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtFindBranch.ContextMenuStrip = Me.ContFindBran
        Me.txtFindBranch.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtFindBranch.Location = New System.Drawing.Point(592, 8)
        Me.txtFindBranch.Name = "txtFindBranch"
        Me.txtFindBranch.Size = New System.Drawing.Size(170, 20)
        Me.txtFindBranch.TabIndex = 131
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
        Me.lblBran.Location = New System.Drawing.Point(541, 10)
        Me.lblBran.Name = "lblBran"
        Me.lblBran.Size = New System.Drawing.Size(52, 16)
        Me.lblBran.TabIndex = 128
        Me.lblBran.Text = "BRANCH"
        '
        'txtFindDept
        '
        Me.txtFindDept.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtFindDept.ContextMenuStrip = Me.ContFindDept
        Me.txtFindDept.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtFindDept.Location = New System.Drawing.Point(841, 8)
        Me.txtFindDept.Name = "txtFindDept"
        Me.txtFindDept.Size = New System.Drawing.Size(170, 20)
        Me.txtFindDept.TabIndex = 132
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
        Me.lblDept.Location = New System.Drawing.Point(764, 10)
        Me.lblDept.Name = "lblDept"
        Me.lblDept.Size = New System.Drawing.Size(77, 16)
        Me.lblDept.TabIndex = 130
        Me.lblDept.Text = "DEPARTMENT"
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
        Me.ContAutoShift.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.AutoAssignShift, Me.CancelMenu})
        Me.ContAutoShift.Name = "ContextMenuStrip1"
        Me.ContAutoShift.Size = New System.Drawing.Size(185, 48)
        '
        'AutoAssignShift
        '
        Me.AutoAssignShift.ForeColor = System.Drawing.Color.Navy
        Me.AutoAssignShift.Name = "AutoAssignShift"
        Me.AutoAssignShift.Size = New System.Drawing.Size(184, 22)
        Me.AutoAssignShift.Text = "Auto assign (shifts)"
        '
        'CancelMenu
        '
        Me.CancelMenu.ForeColor = System.Drawing.Color.OrangeRed
        Me.CancelMenu.Name = "CancelMenu"
        Me.CancelMenu.Size = New System.Drawing.Size(184, 22)
        Me.CancelMenu.Text = "Cancel"
        '
        'ContFindCatg
        '
        Me.ContFindCatg.Name = "ContFindCatg"
        Me.ContFindCatg.Size = New System.Drawing.Size(61, 4)
        '
        'frmMasLeaveAlowed
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoSize = True
        Me.BackColor = System.Drawing.Color.PeachPuff
        Me.ClientSize = New System.Drawing.Size(1259, 530)
        Me.ControlBox = False
        Me.Controls.Add(Me.grdLeave)
        Me.Controls.Add(Me.Panel1)
        Me.ForeColor = System.Drawing.Color.FromArgb(CType(CType(53, Byte), Integer), CType(CType(123, Byte), Integer), CType(CType(118, Byte), Integer))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmMasLeaveAlowed"
        Me.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        CType(Me.grdLeave, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.ContAutoShift.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents grdLeave As System.Windows.Forms.DataGridView
    Friend WithEvents lblDays As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents CmbYr As System.Windows.Forms.ComboBox
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents txtFindBranch As System.Windows.Forms.TextBox
    Friend WithEvents ContFindBran As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents txtFindEmpl As System.Windows.Forms.TextBox
    Friend WithEvents lblBran As System.Windows.Forms.Label
    Friend WithEvents txtFindDept As System.Windows.Forms.TextBox
    Friend WithEvents ContFindDept As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents lblDept As System.Windows.Forms.Label
    Friend WithEvents ContOverAllShift As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents ContAutoShift As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents AutoAssignShift As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents CancelMenu As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents txtFindCatg As System.Windows.Forms.TextBox
    Friend WithEvents Label31 As System.Windows.Forms.Label
    Friend WithEvents txtFindEnroll As System.Windows.Forms.TextBox
    Friend WithEvents Label21 As System.Windows.Forms.Label
    Friend WithEvents ContFindCatg As System.Windows.Forms.ContextMenuStrip
End Class
