<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmMasEarn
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
        Me.grdEarn = New System.Windows.Forms.DataGridView()
        Me.ContextMenuStrip1 = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.ATTENDANCEBASEDToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.FULLFIXEDToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.BOOSTERPERCENTAGEToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.CHANGEABLEToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.PERFOMANCEPERCENTAGEToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ContextMenuStrip2 = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.SALARYToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.OTHERSToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        CType(Me.grdEarn, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ContextMenuStrip1.SuspendLayout()
        Me.ContextMenuStrip2.SuspendLayout()
        Me.SuspendLayout()
        '
        'grdEarn
        '
        Me.grdEarn.AllowUserToAddRows = False
        Me.grdEarn.AllowUserToDeleteRows = False
        Me.grdEarn.BackgroundColor = System.Drawing.Color.PeachPuff
        Me.grdEarn.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Sunken
        Me.grdEarn.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(CType(CType(53, Byte), Integer), CType(CType(123, Byte), Integer), CType(CType(118, Byte), Integer))
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Trebuchet MS", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.Color.Maroon
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(53, Byte), Integer), CType(CType(123, Byte), Integer), CType(CType(118, Byte), Integer))
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.ControlLightLight
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.grdEarn.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.grdEarn.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.Color.Teal
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Trebuchet MS", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlLight
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.Tomato
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.grdEarn.DefaultCellStyle = DataGridViewCellStyle2
        Me.grdEarn.Dock = System.Windows.Forms.DockStyle.Fill
        Me.grdEarn.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter
        Me.grdEarn.GridColor = System.Drawing.Color.White
        Me.grdEarn.Location = New System.Drawing.Point(0, 0)
        Me.grdEarn.Name = "grdEarn"
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(CType(CType(53, Byte), Integer), CType(CType(123, Byte), Integer), CType(CType(118, Byte), Integer))
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.Color.Maroon
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.OrangeRed
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.grdEarn.RowHeadersDefaultCellStyle = DataGridViewCellStyle3
        Me.grdEarn.RowHeadersVisible = False
        DataGridViewCellStyle4.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle4.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(53, Byte), Integer), CType(CType(123, Byte), Integer), CType(CType(118, Byte), Integer))
        DataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(53, Byte), Integer), CType(CType(123, Byte), Integer), CType(CType(118, Byte), Integer))
        Me.grdEarn.RowsDefaultCellStyle = DataGridViewCellStyle4
        Me.grdEarn.Size = New System.Drawing.Size(840, 507)
        Me.grdEarn.TabIndex = 0
        '
        'ContextMenuStrip1
        '
        Me.ContextMenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ATTENDANCEBASEDToolStripMenuItem, Me.FULLFIXEDToolStripMenuItem, Me.BOOSTERPERCENTAGEToolStripMenuItem, Me.CHANGEABLEToolStripMenuItem, Me.PERFOMANCEPERCENTAGEToolStripMenuItem})
        Me.ContextMenuStrip1.Name = "ContextMenuStrip1"
        Me.ContextMenuStrip1.Size = New System.Drawing.Size(221, 114)
        '
        'ATTENDANCEBASEDToolStripMenuItem
        '
        Me.ATTENDANCEBASEDToolStripMenuItem.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ATTENDANCEBASEDToolStripMenuItem.Name = "ATTENDANCEBASEDToolStripMenuItem"
        Me.ATTENDANCEBASEDToolStripMenuItem.Size = New System.Drawing.Size(220, 22)
        Me.ATTENDANCEBASEDToolStripMenuItem.Text = "ATTENDANCE BASED"
        '
        'FULLFIXEDToolStripMenuItem
        '
        Me.FULLFIXEDToolStripMenuItem.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FULLFIXEDToolStripMenuItem.Name = "FULLFIXEDToolStripMenuItem"
        Me.FULLFIXEDToolStripMenuItem.Size = New System.Drawing.Size(220, 22)
        Me.FULLFIXEDToolStripMenuItem.Text = "FULL /FIXED"
        '
        'BOOSTERPERCENTAGEToolStripMenuItem
        '
        Me.BOOSTERPERCENTAGEToolStripMenuItem.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BOOSTERPERCENTAGEToolStripMenuItem.Name = "BOOSTERPERCENTAGEToolStripMenuItem"
        Me.BOOSTERPERCENTAGEToolStripMenuItem.Size = New System.Drawing.Size(220, 22)
        Me.BOOSTERPERCENTAGEToolStripMenuItem.Text = "BOOSTER PERCENTAGE"
        '
        'CHANGEABLEToolStripMenuItem
        '
        Me.CHANGEABLEToolStripMenuItem.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CHANGEABLEToolStripMenuItem.Name = "CHANGEABLEToolStripMenuItem"
        Me.CHANGEABLEToolStripMenuItem.Size = New System.Drawing.Size(220, 22)
        Me.CHANGEABLEToolStripMenuItem.Text = "CHANGEABLE"
        '
        'PERFOMANCEPERCENTAGEToolStripMenuItem
        '
        Me.PERFOMANCEPERCENTAGEToolStripMenuItem.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PERFOMANCEPERCENTAGEToolStripMenuItem.Name = "PERFOMANCEPERCENTAGEToolStripMenuItem"
        Me.PERFOMANCEPERCENTAGEToolStripMenuItem.Size = New System.Drawing.Size(220, 22)
        Me.PERFOMANCEPERCENTAGEToolStripMenuItem.Text = "PERFOMANCE PERCENTAGE"
        '
        'ContextMenuStrip2
        '
        Me.ContextMenuStrip2.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.SALARYToolStripMenuItem, Me.OTHERSToolStripMenuItem})
        Me.ContextMenuStrip2.Name = "ContextMenuStrip2"
        Me.ContextMenuStrip2.Size = New System.Drawing.Size(119, 48)
        '
        'SALARYToolStripMenuItem
        '
        Me.SALARYToolStripMenuItem.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SALARYToolStripMenuItem.ForeColor = System.Drawing.Color.Green
        Me.SALARYToolStripMenuItem.Name = "SALARYToolStripMenuItem"
        Me.SALARYToolStripMenuItem.Size = New System.Drawing.Size(118, 22)
        Me.SALARYToolStripMenuItem.Text = "SALARY"
        '
        'OTHERSToolStripMenuItem
        '
        Me.OTHERSToolStripMenuItem.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.OTHERSToolStripMenuItem.ForeColor = System.Drawing.Color.OrangeRed
        Me.OTHERSToolStripMenuItem.Name = "OTHERSToolStripMenuItem"
        Me.OTHERSToolStripMenuItem.Size = New System.Drawing.Size(118, 22)
        Me.OTHERSToolStripMenuItem.Text = "OTHERS"
        '
        'frmMasEarn
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.BackColor = System.Drawing.Color.Honeydew
        Me.ClientSize = New System.Drawing.Size(840, 507)
        Me.ControlBox = False
        Me.Controls.Add(Me.grdEarn)
        Me.ForeColor = System.Drawing.SystemColors.ControlLight
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Name = "frmMasEarn"
        Me.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        CType(Me.grdEarn, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ContextMenuStrip1.ResumeLayout(False)
        Me.ContextMenuStrip2.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents grdEarn As System.Windows.Forms.DataGridView
    Friend WithEvents ContextMenuStrip1 As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents ATTENDANCEBASEDToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents FULLFIXEDToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents BOOSTERPERCENTAGEToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents CHANGEABLEToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents PERFOMANCEPERCENTAGEToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents ContextMenuStrip2 As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents SALARYToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents OTHERSToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
End Class
