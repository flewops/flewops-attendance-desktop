<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmMasDedu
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
        Me.grdDedu = New System.Windows.Forms.DataGridView()
        Me.ContextMenuStrip1 = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.PERCENTAGEToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ADVANCEToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.BANKLOANINSURENCEToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.FIXEDToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.CHANGEABLEToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        CType(Me.grdDedu, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ContextMenuStrip1.SuspendLayout()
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
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Trebuchet MS", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.Color.Maroon
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(53, Byte), Integer), CType(CType(123, Byte), Integer), CType(CType(118, Byte), Integer))
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.ControlLightLight
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.grdDedu.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.grdDedu.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.Color.Teal
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Trebuchet MS", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlLight
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.Tomato
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.grdDedu.DefaultCellStyle = DataGridViewCellStyle2
        Me.grdDedu.Dock = System.Windows.Forms.DockStyle.Fill
        Me.grdDedu.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter
        Me.grdDedu.GridColor = System.Drawing.Color.White
        Me.grdDedu.Location = New System.Drawing.Point(0, 0)
        Me.grdDedu.Name = "grdDedu"
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(CType(CType(53, Byte), Integer), CType(CType(123, Byte), Integer), CType(CType(118, Byte), Integer))
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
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
        Me.grdDedu.Size = New System.Drawing.Size(665, 415)
        Me.grdDedu.TabIndex = 0
        '
        'ContextMenuStrip1
        '
        Me.ContextMenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.PERCENTAGEToolStripMenuItem, Me.ADVANCEToolStripMenuItem, Me.BANKLOANINSURENCEToolStripMenuItem, Me.FIXEDToolStripMenuItem, Me.CHANGEABLEToolStripMenuItem})
        Me.ContextMenuStrip1.Name = "ContextMenuStrip1"
        Me.ContextMenuStrip1.Size = New System.Drawing.Size(203, 114)
        '
        'PERCENTAGEToolStripMenuItem
        '
        Me.PERCENTAGEToolStripMenuItem.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PERCENTAGEToolStripMenuItem.Name = "PERCENTAGEToolStripMenuItem"
        Me.PERCENTAGEToolStripMenuItem.Size = New System.Drawing.Size(202, 22)
        Me.PERCENTAGEToolStripMenuItem.Text = "PERCENTAGE"
        '
        'ADVANCEToolStripMenuItem
        '
        Me.ADVANCEToolStripMenuItem.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ADVANCEToolStripMenuItem.Name = "ADVANCEToolStripMenuItem"
        Me.ADVANCEToolStripMenuItem.Size = New System.Drawing.Size(202, 22)
        Me.ADVANCEToolStripMenuItem.Text = "ADVANCE"
        '
        'BANKLOANINSURENCEToolStripMenuItem
        '
        Me.BANKLOANINSURENCEToolStripMenuItem.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BANKLOANINSURENCEToolStripMenuItem.Name = "BANKLOANINSURENCEToolStripMenuItem"
        Me.BANKLOANINSURENCEToolStripMenuItem.Size = New System.Drawing.Size(202, 22)
        Me.BANKLOANINSURENCEToolStripMenuItem.Text = "BANK LOAN/INSURENCE"
        Me.BANKLOANINSURENCEToolStripMenuItem.Visible = False
        '
        'FIXEDToolStripMenuItem
        '
        Me.FIXEDToolStripMenuItem.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FIXEDToolStripMenuItem.Name = "FIXEDToolStripMenuItem"
        Me.FIXEDToolStripMenuItem.Size = New System.Drawing.Size(202, 22)
        Me.FIXEDToolStripMenuItem.Text = "FIXED"
        '
        'CHANGEABLEToolStripMenuItem
        '
        Me.CHANGEABLEToolStripMenuItem.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CHANGEABLEToolStripMenuItem.Name = "CHANGEABLEToolStripMenuItem"
        Me.CHANGEABLEToolStripMenuItem.Size = New System.Drawing.Size(202, 22)
        Me.CHANGEABLEToolStripMenuItem.Text = "CHANGEABLE"
        '
        'frmMasDedu
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.BackColor = System.Drawing.SystemColors.ButtonFace
        Me.ClientSize = New System.Drawing.Size(665, 415)
        Me.ControlBox = False
        Me.Controls.Add(Me.grdDedu)
        Me.ForeColor = System.Drawing.SystemColors.ControlLight
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Name = "frmMasDedu"
        Me.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        CType(Me.grdDedu, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ContextMenuStrip1.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents grdDedu As System.Windows.Forms.DataGridView
    Friend WithEvents ContextMenuStrip1 As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents PERCENTAGEToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents ADVANCEToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents BANKLOANINSURENCEToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents FIXEDToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents CHANGEABLEToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
End Class
