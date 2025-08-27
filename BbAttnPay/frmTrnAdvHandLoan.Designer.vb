<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmTrnAdvHandLoan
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
        Dim DataGridViewCellStyle9 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle10 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle11 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle12 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.pnlTop = New System.Windows.Forms.Panel()
        Me.grdIssued = New System.Windows.Forms.DataGridView()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.txtCard = New System.Windows.Forms.TextBox()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.dtpIssued = New System.Windows.Forms.DateTimePicker()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label17 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtPurpose = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.txtEmpl = New System.Windows.Forms.TextBox()
        Me.txtHandLoan = New System.Windows.Forms.TextBox()
        Me.txtDesg = New System.Windows.Forms.TextBox()
        Me.txtPendingAmt = New System.Windows.Forms.TextBox()
        Me.txtDept = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.grdEmpl = New System.Windows.Forms.DataGridView()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtAdvNo = New System.Windows.Forms.TextBox()
        Me.PanelCristal = New System.Windows.Forms.Panel()
        Me.CrView = New CrystalDecisions.Windows.Forms.CrystalReportViewer()
        Me.pnlTop.SuspendLayout()
        CType(Me.grdIssued, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        CType(Me.grdEmpl, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelCristal.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnlTop
        '
        Me.pnlTop.BackColor = System.Drawing.Color.PeachPuff
        Me.pnlTop.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlTop.Controls.Add(Me.grdIssued)
        Me.pnlTop.Controls.Add(Me.Panel1)
        Me.pnlTop.Dock = System.Windows.Forms.DockStyle.Left
        Me.pnlTop.Location = New System.Drawing.Point(0, 0)
        Me.pnlTop.Name = "pnlTop"
        Me.pnlTop.Size = New System.Drawing.Size(469, 565)
        Me.pnlTop.TabIndex = 0
        '
        'grdIssued
        '
        Me.grdIssued.AllowUserToAddRows = False
        Me.grdIssued.AllowUserToDeleteRows = False
        Me.grdIssued.BackgroundColor = System.Drawing.Color.PeachPuff
        DataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle9.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle9.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle9.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle9.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle9.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.grdIssued.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle9
        Me.grdIssued.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle10.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle10.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle10.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle10.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle10.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle10.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.grdIssued.DefaultCellStyle = DataGridViewCellStyle10
        Me.grdIssued.Dock = System.Windows.Forms.DockStyle.Fill
        Me.grdIssued.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnKeystroke
        Me.grdIssued.Location = New System.Drawing.Point(0, 214)
        Me.grdIssued.Name = "grdIssued"
        Me.grdIssued.RowHeadersVisible = False
        Me.grdIssued.Size = New System.Drawing.Size(467, 349)
        Me.grdIssued.TabIndex = 10
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.txtAdvNo)
        Me.Panel1.Controls.Add(Me.Label2)
        Me.Panel1.Controls.Add(Me.txtCard)
        Me.Panel1.Controls.Add(Me.Label15)
        Me.Panel1.Controls.Add(Me.Label8)
        Me.Panel1.Controls.Add(Me.dtpIssued)
        Me.Panel1.Controls.Add(Me.Label3)
        Me.Panel1.Controls.Add(Me.Label1)
        Me.Panel1.Controls.Add(Me.Label17)
        Me.Panel1.Controls.Add(Me.Label4)
        Me.Panel1.Controls.Add(Me.txtPurpose)
        Me.Panel1.Controls.Add(Me.Label7)
        Me.Panel1.Controls.Add(Me.txtEmpl)
        Me.Panel1.Controls.Add(Me.txtHandLoan)
        Me.Panel1.Controls.Add(Me.txtDesg)
        Me.Panel1.Controls.Add(Me.txtPendingAmt)
        Me.Panel1.Controls.Add(Me.txtDept)
        Me.Panel1.Controls.Add(Me.Label6)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(467, 214)
        Me.Panel1.TabIndex = 0
        '
        'txtCard
        '
        Me.txtCard.BackColor = System.Drawing.Color.White
        Me.txtCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCard.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCard.ForeColor = System.Drawing.Color.PeachPuff
        Me.txtCard.Location = New System.Drawing.Point(119, 56)
        Me.txtCard.Name = "txtCard"
        Me.txtCard.Size = New System.Drawing.Size(100, 20)
        Me.txtCard.TabIndex = 2
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.BackColor = System.Drawing.Color.PeachPuff
        Me.Label15.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label15.ForeColor = System.Drawing.Color.Maroon
        Me.Label15.Location = New System.Drawing.Point(8, 58)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(56, 16)
        Me.Label15.TabIndex = 17
        Me.Label15.Text = "Enroll No"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.ForeColor = System.Drawing.Color.Maroon
        Me.Label8.Location = New System.Drawing.Point(8, 127)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(102, 16)
        Me.Label8.TabIndex = 8
        Me.Label8.Text = "Pending Advance"
        '
        'dtpIssued
        '
        Me.dtpIssued.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpIssued.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpIssued.Location = New System.Drawing.Point(119, 171)
        Me.dtpIssued.Name = "dtpIssued"
        Me.dtpIssued.Size = New System.Drawing.Size(100, 20)
        Me.dtpIssued.TabIndex = 7
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.Maroon
        Me.Label3.Location = New System.Drawing.Point(8, 35)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(93, 16)
        Me.Label3.TabIndex = 7
        Me.Label3.Text = "Employee Name"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.Maroon
        Me.Label1.Location = New System.Drawing.Point(8, 173)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(69, 16)
        Me.Label1.TabIndex = 7
        Me.Label1.Text = "Issued Date"
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label17.ForeColor = System.Drawing.Color.Maroon
        Me.Label17.Location = New System.Drawing.Point(8, 104)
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
        Me.Label4.Location = New System.Drawing.Point(8, 81)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(71, 16)
        Me.Label4.TabIndex = 14
        Me.Label4.Text = "Department"
        '
        'txtPurpose
        '
        Me.txtPurpose.BackColor = System.Drawing.Color.White
        Me.txtPurpose.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPurpose.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPurpose.ForeColor = System.Drawing.Color.PeachPuff
        Me.txtPurpose.Location = New System.Drawing.Point(119, 148)
        Me.txtPurpose.Name = "txtPurpose"
        Me.txtPurpose.Size = New System.Drawing.Size(318, 20)
        Me.txtPurpose.TabIndex = 6
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.ForeColor = System.Drawing.Color.Maroon
        Me.Label7.Location = New System.Drawing.Point(8, 150)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(52, 16)
        Me.Label7.TabIndex = 9
        Me.Label7.Text = "Purpose"
        '
        'txtEmpl
        '
        Me.txtEmpl.BackColor = System.Drawing.Color.White
        Me.txtEmpl.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtEmpl.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtEmpl.ForeColor = System.Drawing.Color.PeachPuff
        Me.txtEmpl.Location = New System.Drawing.Point(119, 33)
        Me.txtEmpl.Name = "txtEmpl"
        Me.txtEmpl.Size = New System.Drawing.Size(318, 20)
        Me.txtEmpl.TabIndex = 1
        '
        'txtHandLoan
        '
        Me.txtHandLoan.BackColor = System.Drawing.Color.White
        Me.txtHandLoan.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtHandLoan.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtHandLoan.ForeColor = System.Drawing.Color.PeachPuff
        Me.txtHandLoan.Location = New System.Drawing.Point(371, 171)
        Me.txtHandLoan.Name = "txtHandLoan"
        Me.txtHandLoan.Size = New System.Drawing.Size(66, 20)
        Me.txtHandLoan.TabIndex = 8
        Me.txtHandLoan.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtDesg
        '
        Me.txtDesg.BackColor = System.Drawing.Color.White
        Me.txtDesg.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtDesg.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDesg.ForeColor = System.Drawing.Color.PeachPuff
        Me.txtDesg.Location = New System.Drawing.Point(119, 102)
        Me.txtDesg.Name = "txtDesg"
        Me.txtDesg.Size = New System.Drawing.Size(318, 20)
        Me.txtDesg.TabIndex = 4
        '
        'txtPendingAmt
        '
        Me.txtPendingAmt.BackColor = System.Drawing.Color.White
        Me.txtPendingAmt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPendingAmt.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPendingAmt.ForeColor = System.Drawing.Color.PeachPuff
        Me.txtPendingAmt.Location = New System.Drawing.Point(119, 125)
        Me.txtPendingAmt.Name = "txtPendingAmt"
        Me.txtPendingAmt.Size = New System.Drawing.Size(100, 20)
        Me.txtPendingAmt.TabIndex = 5
        Me.txtPendingAmt.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtDept
        '
        Me.txtDept.BackColor = System.Drawing.Color.White
        Me.txtDept.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtDept.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDept.ForeColor = System.Drawing.Color.PeachPuff
        Me.txtDept.Location = New System.Drawing.Point(119, 79)
        Me.txtDept.Name = "txtDept"
        Me.txtDept.Size = New System.Drawing.Size(318, 20)
        Me.txtDept.TabIndex = 3
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.ForeColor = System.Drawing.Color.Maroon
        Me.Label6.Location = New System.Drawing.Point(263, 173)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(110, 16)
        Me.Label6.TabIndex = 15
        Me.Label6.Text = "Hand Loan Amount"
        '
        'grdEmpl
        '
        Me.grdEmpl.AllowUserToAddRows = False
        Me.grdEmpl.AllowUserToDeleteRows = False
        Me.grdEmpl.BackgroundColor = System.Drawing.Color.PeachPuff
        DataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle11.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle11.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle11.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle11.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle11.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle11.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.grdEmpl.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle11
        Me.grdEmpl.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle12.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle12.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle12.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle12.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle12.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle12.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.grdEmpl.DefaultCellStyle = DataGridViewCellStyle12
        Me.grdEmpl.Dock = System.Windows.Forms.DockStyle.Fill
        Me.grdEmpl.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnKeystroke
        Me.grdEmpl.Location = New System.Drawing.Point(469, 0)
        Me.grdEmpl.Name = "grdEmpl"
        Me.grdEmpl.RowHeadersVisible = False
        Me.grdEmpl.Size = New System.Drawing.Size(478, 565)
        Me.grdEmpl.TabIndex = 9
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.Color.PeachPuff
        Me.Label2.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.Maroon
        Me.Label2.Location = New System.Drawing.Point(8, 13)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(77, 16)
        Me.Label2.TabIndex = 17
        Me.Label2.Text = "Voucher No."
        '
        'txtAdvNo
        '
        Me.txtAdvNo.BackColor = System.Drawing.Color.White
        Me.txtAdvNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtAdvNo.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAdvNo.ForeColor = System.Drawing.Color.PeachPuff
        Me.txtAdvNo.Location = New System.Drawing.Point(119, 11)
        Me.txtAdvNo.Name = "txtAdvNo"
        Me.txtAdvNo.Size = New System.Drawing.Size(100, 20)
        Me.txtAdvNo.TabIndex = 2
        '
        'PanelCristal
        '
        Me.PanelCristal.Controls.Add(Me.CrView)
        Me.PanelCristal.Location = New System.Drawing.Point(12, 226)
        Me.PanelCristal.Name = "PanelCristal"
        Me.PanelCristal.Size = New System.Drawing.Size(922, 112)
        Me.PanelCristal.TabIndex = 10
        '
        'CrView
        '
        Me.CrView.ActiveViewIndex = -1
        Me.CrView.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.CrView.Cursor = System.Windows.Forms.Cursors.Default
        Me.CrView.Dock = System.Windows.Forms.DockStyle.Fill
        Me.CrView.Location = New System.Drawing.Point(0, 0)
        Me.CrView.Name = "CrView"
        Me.CrView.Size = New System.Drawing.Size(922, 112)
        Me.CrView.TabIndex = 117
        Me.CrView.ToolPanelView = CrystalDecisions.Windows.Forms.ToolPanelViewType.None
        '
        'frmTrnAdvHandLoan
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(947, 565)
        Me.ControlBox = False
        Me.Controls.Add(Me.PanelCristal)
        Me.Controls.Add(Me.grdEmpl)
        Me.Controls.Add(Me.pnlTop)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Name = "frmTrnAdvHandLoan"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.pnlTop.ResumeLayout(False)
        CType(Me.grdIssued, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.grdEmpl, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelCristal.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents pnlTop As System.Windows.Forms.Panel
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents txtPurpose As System.Windows.Forms.TextBox
    Friend WithEvents txtPendingAmt As System.Windows.Forms.TextBox
    Friend WithEvents txtHandLoan As System.Windows.Forms.TextBox
    Friend WithEvents txtCard As System.Windows.Forms.TextBox
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents txtDept As System.Windows.Forms.TextBox
    Friend WithEvents Label15 As System.Windows.Forms.Label
    Friend WithEvents grdEmpl As System.Windows.Forms.DataGridView
    Friend WithEvents txtEmpl As System.Windows.Forms.TextBox
    Friend WithEvents Label17 As System.Windows.Forms.Label
    Friend WithEvents txtDesg As System.Windows.Forms.TextBox
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents dtpIssued As System.Windows.Forms.DateTimePicker
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents grdIssued As System.Windows.Forms.DataGridView
    Friend WithEvents txtAdvNo As System.Windows.Forms.TextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents PanelCristal As System.Windows.Forms.Panel
    Friend WithEvents CrView As CrystalDecisions.Windows.Forms.CrystalReportViewer
End Class
