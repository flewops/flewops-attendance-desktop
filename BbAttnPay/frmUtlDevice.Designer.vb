<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmUtlDevice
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
        Dim DataGridViewCellStyle12 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.grdUser = New System.Windows.Forms.DataGridView()
        Me.ContDeviceData = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.SelectToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.grdDevice = New System.Windows.Forms.DataGridView()
        Me.ContMain = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.ConnectDeviceToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.AddToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.EditToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.DeleteToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.btnViewDeviceData = New System.Windows.Forms.Button()
        Me.btnViewDatabaseData = New System.Windows.Forms.Button()
        Me.btnSetDate = New System.Windows.Forms.Button()
        Me.btnRestart = New System.Windows.Forms.Button()
        Me.btnClearAdmin = New System.Windows.Forms.Button()
        Me.btnClose = New System.Windows.Forms.Button()
        Me.btnSave = New System.Windows.Forms.Button()
        Me.txtVersion = New System.Windows.Forms.TextBox()
        Me.ContVersion = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.Version10ToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.Version9ToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.txtIP04 = New System.Windows.Forms.TextBox()
        Me.txtIP03 = New System.Windows.Forms.TextBox()
        Me.txtIp02 = New System.Windows.Forms.TextBox()
        Me.txtIP01 = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtDevi = New System.Windows.Forms.TextBox()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.chkAll = New System.Windows.Forms.CheckBox()
        Me.ProgressBar1 = New System.Windows.Forms.ProgressBar()
        Me.btnUploadDevice = New System.Windows.Forms.Button()
        Me.btnPrivilege = New System.Windows.Forms.Button()
        Me.btnDeleteUserData = New System.Windows.Forms.Button()
        Me.cmbPrivilege = New System.Windows.Forms.ComboBox()
        Me.lblHead = New System.Windows.Forms.Label()
        Me.lblPrivilege = New System.Windows.Forms.Label()
        Me.PanelEdit = New System.Windows.Forms.Panel()
        Me.txtReadType = New System.Windows.Forms.TextBox()
        Me.ContInOutType = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.INToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.OUTToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.COMMONToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.lblMode = New System.Windows.Forms.Label()
        Me.grdDelUser = New System.Windows.Forms.DataGridView()
        Me.SplitContainer1 = New System.Windows.Forms.SplitContainer()
        Me.PanelSetting = New System.Windows.Forms.Panel()
        Me.btnDownloadUserTmp = New System.Windows.Forms.Button()
        Me.btnDeviceDisconnect = New System.Windows.Forms.Button()
        Me.PanelMessage = New System.Windows.Forms.Panel()
        Me.lblMessage = New System.Windows.Forms.Label()
        CType(Me.grdUser, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ContDeviceData.SuspendLayout()
        CType(Me.grdDevice, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ContMain.SuspendLayout()
        Me.ContVersion.SuspendLayout()
        Me.PanelEdit.SuspendLayout()
        Me.ContInOutType.SuspendLayout()
        CType(Me.grdDelUser, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SplitContainer1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer1.Panel1.SuspendLayout()
        Me.SplitContainer1.Panel2.SuspendLayout()
        Me.SplitContainer1.SuspendLayout()
        Me.PanelSetting.SuspendLayout()
        Me.PanelMessage.SuspendLayout()
        Me.SuspendLayout()
        '
        'grdUser
        '
        Me.grdUser.AllowUserToAddRows = False
        Me.grdUser.AllowUserToDeleteRows = False
        Me.grdUser.BackgroundColor = System.Drawing.Color.PeachPuff
        Me.grdUser.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Sunken
        Me.grdUser.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(CType(CType(53, Byte), Integer), CType(CType(123, Byte), Integer), CType(CType(118, Byte), Integer))
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.Color.Maroon
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(53, Byte), Integer), CType(CType(123, Byte), Integer), CType(CType(118, Byte), Integer))
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.ControlLightLight
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.grdUser.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.grdUser.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.grdUser.DefaultCellStyle = DataGridViewCellStyle2
        Me.grdUser.Dock = System.Windows.Forms.DockStyle.Fill
        Me.grdUser.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter
        Me.grdUser.GridColor = System.Drawing.Color.White
        Me.grdUser.Location = New System.Drawing.Point(0, 0)
        Me.grdUser.Name = "grdUser"
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(CType(CType(53, Byte), Integer), CType(CType(123, Byte), Integer), CType(CType(118, Byte), Integer))
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.Color.Maroon
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(53, Byte), Integer), CType(CType(123, Byte), Integer), CType(CType(118, Byte), Integer))
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.ControlLightLight
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.grdUser.RowHeadersDefaultCellStyle = DataGridViewCellStyle3
        Me.grdUser.RowHeadersVisible = False
        DataGridViewCellStyle4.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle4.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(53, Byte), Integer), CType(CType(123, Byte), Integer), CType(CType(118, Byte), Integer))
        DataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(53, Byte), Integer), CType(CType(123, Byte), Integer), CType(CType(118, Byte), Integer))
        Me.grdUser.RowsDefaultCellStyle = DataGridViewCellStyle4
        Me.grdUser.Size = New System.Drawing.Size(749, 598)
        Me.grdUser.TabIndex = 12
        '
        'ContDeviceData
        '
        Me.ContDeviceData.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.SelectToolStripMenuItem})
        Me.ContDeviceData.Name = "ContextMenuStrip2"
        Me.ContDeviceData.Size = New System.Drawing.Size(110, 26)
        '
        'SelectToolStripMenuItem
        '
        Me.SelectToolStripMenuItem.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SelectToolStripMenuItem.ForeColor = System.Drawing.Color.DarkGreen
        Me.SelectToolStripMenuItem.Name = "SelectToolStripMenuItem"
        Me.SelectToolStripMenuItem.Size = New System.Drawing.Size(109, 22)
        Me.SelectToolStripMenuItem.Text = "Select"
        '
        'grdDevice
        '
        Me.grdDevice.AllowUserToAddRows = False
        Me.grdDevice.AllowUserToDeleteRows = False
        Me.grdDevice.BackgroundColor = System.Drawing.Color.PeachPuff
        Me.grdDevice.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.grdDevice.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Sunken
        Me.grdDevice.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken
        DataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(CType(CType(53, Byte), Integer), CType(CType(123, Byte), Integer), CType(CType(118, Byte), Integer))
        DataGridViewCellStyle5.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle5.ForeColor = System.Drawing.Color.Maroon
        DataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(53, Byte), Integer), CType(CType(123, Byte), Integer), CType(CType(118, Byte), Integer))
        DataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.ControlLightLight
        DataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.grdDevice.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle5
        Me.grdDevice.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.grdDevice.ContextMenuStrip = Me.ContMain
        DataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle6.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.grdDevice.DefaultCellStyle = DataGridViewCellStyle6
        Me.grdDevice.Dock = System.Windows.Forms.DockStyle.Fill
        Me.grdDevice.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter
        Me.grdDevice.GridColor = System.Drawing.Color.White
        Me.grdDevice.Location = New System.Drawing.Point(0, 0)
        Me.grdDevice.Name = "grdDevice"
        DataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle7.BackColor = System.Drawing.Color.FromArgb(CType(CType(53, Byte), Integer), CType(CType(123, Byte), Integer), CType(CType(118, Byte), Integer))
        DataGridViewCellStyle7.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle7.ForeColor = System.Drawing.Color.Maroon
        DataGridViewCellStyle7.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(53, Byte), Integer), CType(CType(123, Byte), Integer), CType(CType(118, Byte), Integer))
        DataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.ControlLightLight
        DataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.grdDevice.RowHeadersDefaultCellStyle = DataGridViewCellStyle7
        Me.grdDevice.RowHeadersVisible = False
        DataGridViewCellStyle8.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle8.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle8.ForeColor = System.Drawing.Color.FromArgb(CType(CType(53, Byte), Integer), CType(CType(123, Byte), Integer), CType(CType(118, Byte), Integer))
        DataGridViewCellStyle8.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(53, Byte), Integer), CType(CType(123, Byte), Integer), CType(CType(118, Byte), Integer))
        Me.grdDevice.RowsDefaultCellStyle = DataGridViewCellStyle8
        Me.grdDevice.Size = New System.Drawing.Size(500, 598)
        Me.grdDevice.TabIndex = 12
        '
        'ContMain
        '
        Me.ContMain.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ConnectDeviceToolStripMenuItem, Me.AddToolStripMenuItem, Me.EditToolStripMenuItem, Me.DeleteToolStripMenuItem})
        Me.ContMain.Name = "ContextMenuStrip1"
        Me.ContMain.Size = New System.Drawing.Size(196, 92)
        '
        'ConnectDeviceToolStripMenuItem
        '
        Me.ConnectDeviceToolStripMenuItem.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ConnectDeviceToolStripMenuItem.ForeColor = System.Drawing.Color.RoyalBlue
        Me.ConnectDeviceToolStripMenuItem.Name = "ConnectDeviceToolStripMenuItem"
        Me.ConnectDeviceToolStripMenuItem.Size = New System.Drawing.Size(195, 22)
        Me.ConnectDeviceToolStripMenuItem.Text = "Connect Device"
        '
        'AddToolStripMenuItem
        '
        Me.AddToolStripMenuItem.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.AddToolStripMenuItem.ForeColor = System.Drawing.Color.DarkGreen
        Me.AddToolStripMenuItem.Name = "AddToolStripMenuItem"
        Me.AddToolStripMenuItem.Size = New System.Drawing.Size(195, 22)
        Me.AddToolStripMenuItem.Text = "Add Device"
        '
        'EditToolStripMenuItem
        '
        Me.EditToolStripMenuItem.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.EditToolStripMenuItem.ForeColor = System.Drawing.Color.DarkGreen
        Me.EditToolStripMenuItem.Name = "EditToolStripMenuItem"
        Me.EditToolStripMenuItem.Size = New System.Drawing.Size(195, 22)
        Me.EditToolStripMenuItem.Text = "Edit Device Details"
        '
        'DeleteToolStripMenuItem
        '
        Me.DeleteToolStripMenuItem.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DeleteToolStripMenuItem.ForeColor = System.Drawing.Color.Red
        Me.DeleteToolStripMenuItem.Name = "DeleteToolStripMenuItem"
        Me.DeleteToolStripMenuItem.Size = New System.Drawing.Size(195, 22)
        Me.DeleteToolStripMenuItem.Text = "Delete Device Details"
        '
        'btnViewDeviceData
        '
        Me.btnViewDeviceData.BackColor = System.Drawing.Color.Maroon
        Me.btnViewDeviceData.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center
        Me.btnViewDeviceData.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnViewDeviceData.ForeColor = System.Drawing.Color.White
        Me.btnViewDeviceData.Location = New System.Drawing.Point(8, 3)
        Me.btnViewDeviceData.Name = "btnViewDeviceData"
        Me.btnViewDeviceData.Size = New System.Drawing.Size(122, 44)
        Me.btnViewDeviceData.TabIndex = 25
        Me.btnViewDeviceData.Text = "View Device Data"
        Me.btnViewDeviceData.UseVisualStyleBackColor = False
        '
        'btnViewDatabaseData
        '
        Me.btnViewDatabaseData.BackColor = System.Drawing.Color.Maroon
        Me.btnViewDatabaseData.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center
        Me.btnViewDatabaseData.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnViewDatabaseData.ForeColor = System.Drawing.Color.White
        Me.btnViewDatabaseData.Location = New System.Drawing.Point(8, 3)
        Me.btnViewDatabaseData.Name = "btnViewDatabaseData"
        Me.btnViewDatabaseData.Size = New System.Drawing.Size(86, 44)
        Me.btnViewDatabaseData.TabIndex = 25
        Me.btnViewDatabaseData.Text = "View Mater Template"
        Me.btnViewDatabaseData.UseVisualStyleBackColor = False
        '
        'btnSetDate
        '
        Me.btnSetDate.BackColor = System.Drawing.Color.Maroon
        Me.btnSetDate.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSetDate.ForeColor = System.Drawing.Color.White
        Me.btnSetDate.Location = New System.Drawing.Point(100, 3)
        Me.btnSetDate.Name = "btnSetDate"
        Me.btnSetDate.Size = New System.Drawing.Size(94, 44)
        Me.btnSetDate.TabIndex = 10
        Me.btnSetDate.Text = "Set System Date Time"
        Me.btnSetDate.UseVisualStyleBackColor = False
        '
        'btnRestart
        '
        Me.btnRestart.BackColor = System.Drawing.Color.Maroon
        Me.btnRestart.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRestart.ForeColor = System.Drawing.Color.White
        Me.btnRestart.Location = New System.Drawing.Point(200, 3)
        Me.btnRestart.Name = "btnRestart"
        Me.btnRestart.Size = New System.Drawing.Size(77, 44)
        Me.btnRestart.TabIndex = 10
        Me.btnRestart.Text = "Restart"
        Me.btnRestart.UseVisualStyleBackColor = False
        '
        'btnClearAdmin
        '
        Me.btnClearAdmin.BackColor = System.Drawing.Color.Maroon
        Me.btnClearAdmin.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnClearAdmin.ForeColor = System.Drawing.Color.White
        Me.btnClearAdmin.Location = New System.Drawing.Point(284, 3)
        Me.btnClearAdmin.Name = "btnClearAdmin"
        Me.btnClearAdmin.Size = New System.Drawing.Size(122, 44)
        Me.btnClearAdmin.TabIndex = 10
        Me.btnClearAdmin.Text = "Clear Administrator"
        Me.btnClearAdmin.UseVisualStyleBackColor = False
        '
        'btnClose
        '
        Me.btnClose.BackColor = System.Drawing.Color.Maroon
        Me.btnClose.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnClose.ForeColor = System.Drawing.Color.White
        Me.btnClose.Location = New System.Drawing.Point(401, 187)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(77, 30)
        Me.btnClose.TabIndex = 10
        Me.btnClose.Text = "Close"
        Me.btnClose.UseVisualStyleBackColor = False
        '
        'btnSave
        '
        Me.btnSave.BackColor = System.Drawing.Color.Maroon
        Me.btnSave.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSave.ForeColor = System.Drawing.Color.White
        Me.btnSave.Location = New System.Drawing.Point(318, 187)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(77, 30)
        Me.btnSave.TabIndex = 9
        Me.btnSave.Text = "Save"
        Me.btnSave.UseVisualStyleBackColor = False
        '
        'txtVersion
        '
        Me.txtVersion.BackColor = System.Drawing.Color.White
        Me.txtVersion.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtVersion.ContextMenuStrip = Me.ContVersion
        Me.txtVersion.Font = New System.Drawing.Font("Trebuchet MS", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtVersion.ForeColor = System.Drawing.Color.Navy
        Me.txtVersion.Location = New System.Drawing.Point(412, 108)
        Me.txtVersion.MaxLength = 3
        Me.txtVersion.Name = "txtVersion"
        Me.txtVersion.Size = New System.Drawing.Size(121, 23)
        Me.txtVersion.TabIndex = 9
        Me.txtVersion.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'ContVersion
        '
        Me.ContVersion.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.Version10ToolStripMenuItem, Me.Version9ToolStripMenuItem})
        Me.ContVersion.Name = "ContextMenuStrip3"
        Me.ContVersion.Size = New System.Drawing.Size(158, 56)
        '
        'Version10ToolStripMenuItem
        '
        Me.Version10ToolStripMenuItem.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Version10ToolStripMenuItem.ForeColor = System.Drawing.Color.OrangeRed
        Me.Version10ToolStripMenuItem.Name = "Version10ToolStripMenuItem"
        Me.Version10ToolStripMenuItem.Size = New System.Drawing.Size(157, 26)
        Me.Version10ToolStripMenuItem.Text = "Version 10"
        '
        'Version9ToolStripMenuItem
        '
        Me.Version9ToolStripMenuItem.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Version9ToolStripMenuItem.ForeColor = System.Drawing.Color.OrangeRed
        Me.Version9ToolStripMenuItem.Name = "Version9ToolStripMenuItem"
        Me.Version9ToolStripMenuItem.Size = New System.Drawing.Size(157, 26)
        Me.Version9ToolStripMenuItem.Text = "Version 9"
        '
        'txtIP04
        '
        Me.txtIP04.BackColor = System.Drawing.Color.White
        Me.txtIP04.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtIP04.Font = New System.Drawing.Font("Trebuchet MS", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtIP04.ForeColor = System.Drawing.Color.Navy
        Me.txtIP04.Location = New System.Drawing.Point(505, 75)
        Me.txtIP04.MaxLength = 3
        Me.txtIP04.Name = "txtIP04"
        Me.txtIP04.Size = New System.Drawing.Size(28, 23)
        Me.txtIP04.TabIndex = 8
        '
        'txtIP03
        '
        Me.txtIP03.BackColor = System.Drawing.Color.White
        Me.txtIP03.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtIP03.Font = New System.Drawing.Font("Trebuchet MS", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtIP03.ForeColor = System.Drawing.Color.Navy
        Me.txtIP03.Location = New System.Drawing.Point(474, 75)
        Me.txtIP03.MaxLength = 3
        Me.txtIP03.Name = "txtIP03"
        Me.txtIP03.Size = New System.Drawing.Size(28, 23)
        Me.txtIP03.TabIndex = 7
        '
        'txtIp02
        '
        Me.txtIp02.BackColor = System.Drawing.Color.White
        Me.txtIp02.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtIp02.Font = New System.Drawing.Font("Trebuchet MS", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtIp02.ForeColor = System.Drawing.Color.Navy
        Me.txtIp02.Location = New System.Drawing.Point(443, 75)
        Me.txtIp02.MaxLength = 3
        Me.txtIp02.Name = "txtIp02"
        Me.txtIp02.Size = New System.Drawing.Size(28, 23)
        Me.txtIp02.TabIndex = 6
        '
        'txtIP01
        '
        Me.txtIP01.BackColor = System.Drawing.Color.White
        Me.txtIP01.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtIP01.Font = New System.Drawing.Font("Trebuchet MS", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtIP01.ForeColor = System.Drawing.Color.Navy
        Me.txtIP01.Location = New System.Drawing.Point(412, 75)
        Me.txtIP01.MaxLength = 3
        Me.txtIP01.Name = "txtIP01"
        Me.txtIP01.Size = New System.Drawing.Size(28, 23)
        Me.txtIP01.TabIndex = 5
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Font = New System.Drawing.Font("Trebuchet MS", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.Maroon
        Me.Label1.Location = New System.Drawing.Point(292, 77)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(66, 18)
        Me.Label1.TabIndex = 24
        Me.Label1.Text = "IP Address"
        '
        'txtDevi
        '
        Me.txtDevi.BackColor = System.Drawing.Color.White
        Me.txtDevi.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtDevi.Font = New System.Drawing.Font("Trebuchet MS", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDevi.ForeColor = System.Drawing.Color.Navy
        Me.txtDevi.Location = New System.Drawing.Point(412, 42)
        Me.txtDevi.MaxLength = 50
        Me.txtDevi.Name = "txtDevi"
        Me.txtDevi.Size = New System.Drawing.Size(121, 23)
        Me.txtDevi.TabIndex = 4
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.BackColor = System.Drawing.Color.Transparent
        Me.Label13.Font = New System.Drawing.Font("Trebuchet MS", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label13.ForeColor = System.Drawing.Color.Maroon
        Me.Label13.Location = New System.Drawing.Point(292, 44)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(81, 18)
        Me.Label13.TabIndex = 24
        Me.Label13.Text = "Device Name"
        '
        'chkAll
        '
        Me.chkAll.AutoSize = True
        Me.chkAll.Location = New System.Drawing.Point(8, 20)
        Me.chkAll.Name = "chkAll"
        Me.chkAll.Size = New System.Drawing.Size(15, 14)
        Me.chkAll.TabIndex = 13
        Me.chkAll.UseVisualStyleBackColor = True
        '
        'ProgressBar1
        '
        Me.ProgressBar1.BackColor = System.Drawing.Color.White
        Me.ProgressBar1.ForeColor = System.Drawing.Color.DodgerBlue
        Me.ProgressBar1.Location = New System.Drawing.Point(110, 7)
        Me.ProgressBar1.Name = "ProgressBar1"
        Me.ProgressBar1.Size = New System.Drawing.Size(386, 18)
        Me.ProgressBar1.Style = System.Windows.Forms.ProgressBarStyle.Continuous
        Me.ProgressBar1.TabIndex = 26
        '
        'btnUploadDevice
        '
        Me.btnUploadDevice.BackColor = System.Drawing.Color.Maroon
        Me.btnUploadDevice.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnUploadDevice.ForeColor = System.Drawing.Color.White
        Me.btnUploadDevice.Location = New System.Drawing.Point(8, 30)
        Me.btnUploadDevice.Name = "btnUploadDevice"
        Me.btnUploadDevice.Size = New System.Drawing.Size(122, 44)
        Me.btnUploadDevice.TabIndex = 10
        Me.btnUploadDevice.Text = "User Template Upload to Device"
        Me.btnUploadDevice.UseVisualStyleBackColor = False
        '
        'btnPrivilege
        '
        Me.btnPrivilege.BackColor = System.Drawing.Color.Maroon
        Me.btnPrivilege.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnPrivilege.ForeColor = System.Drawing.Color.White
        Me.btnPrivilege.Location = New System.Drawing.Point(359, 83)
        Me.btnPrivilege.Name = "btnPrivilege"
        Me.btnPrivilege.Size = New System.Drawing.Size(130, 36)
        Me.btnPrivilege.TabIndex = 10
        Me.btnPrivilege.Text = "Set Privilege"
        Me.btnPrivilege.UseVisualStyleBackColor = False
        '
        'btnDeleteUserData
        '
        Me.btnDeleteUserData.BackColor = System.Drawing.Color.Maroon
        Me.btnDeleteUserData.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDeleteUserData.ForeColor = System.Drawing.Color.White
        Me.btnDeleteUserData.Location = New System.Drawing.Point(184, 57)
        Me.btnDeleteUserData.Name = "btnDeleteUserData"
        Me.btnDeleteUserData.Size = New System.Drawing.Size(129, 44)
        Me.btnDeleteUserData.TabIndex = 10
        Me.btnDeleteUserData.Text = "Delete  User Template in Device"
        Me.btnDeleteUserData.UseVisualStyleBackColor = False
        '
        'cmbPrivilege
        '
        Me.cmbPrivilege.BackColor = System.Drawing.Color.White
        Me.cmbPrivilege.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbPrivilege.ForeColor = System.Drawing.Color.Navy
        Me.cmbPrivilege.FormattingEnabled = True
        Me.cmbPrivilege.Location = New System.Drawing.Point(359, 57)
        Me.cmbPrivilege.Name = "cmbPrivilege"
        Me.cmbPrivilege.Size = New System.Drawing.Size(130, 24)
        Me.cmbPrivilege.TabIndex = 15
        '
        'lblHead
        '
        Me.lblHead.AutoSize = True
        Me.lblHead.BackColor = System.Drawing.Color.Transparent
        Me.lblHead.Font = New System.Drawing.Font("Times New Roman", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblHead.ForeColor = System.Drawing.Color.Maroon
        Me.lblHead.Location = New System.Drawing.Point(2, 5)
        Me.lblHead.Name = "lblHead"
        Me.lblHead.Size = New System.Drawing.Size(110, 22)
        Me.lblHead.TabIndex = 25
        Me.lblHead.Text = "Device Data"
        Me.lblHead.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblPrivilege
        '
        Me.lblPrivilege.AutoSize = True
        Me.lblPrivilege.BackColor = System.Drawing.Color.Transparent
        Me.lblPrivilege.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPrivilege.ForeColor = System.Drawing.Color.Maroon
        Me.lblPrivilege.Location = New System.Drawing.Point(397, 38)
        Me.lblPrivilege.Name = "lblPrivilege"
        Me.lblPrivilege.Size = New System.Drawing.Size(54, 16)
        Me.lblPrivilege.TabIndex = 24
        Me.lblPrivilege.Text = "Privilege"
        '
        'PanelEdit
        '
        Me.PanelEdit.BackColor = System.Drawing.Color.PeachPuff
        Me.PanelEdit.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.PanelEdit.Controls.Add(Me.btnClose)
        Me.PanelEdit.Controls.Add(Me.txtDevi)
        Me.PanelEdit.Controls.Add(Me.txtIp02)
        Me.PanelEdit.Controls.Add(Me.txtIP01)
        Me.PanelEdit.Controls.Add(Me.txtIP03)
        Me.PanelEdit.Controls.Add(Me.txtReadType)
        Me.PanelEdit.Controls.Add(Me.txtVersion)
        Me.PanelEdit.Controls.Add(Me.Label3)
        Me.PanelEdit.Controls.Add(Me.Label2)
        Me.PanelEdit.Controls.Add(Me.lblMode)
        Me.PanelEdit.Controls.Add(Me.Label13)
        Me.PanelEdit.Controls.Add(Me.Label1)
        Me.PanelEdit.Controls.Add(Me.txtIP04)
        Me.PanelEdit.Controls.Add(Me.btnSave)
        Me.PanelEdit.Location = New System.Drawing.Point(200, 135)
        Me.PanelEdit.Name = "PanelEdit"
        Me.PanelEdit.Size = New System.Drawing.Size(800, 250)
        Me.PanelEdit.TabIndex = 28
        '
        'txtReadType
        '
        Me.txtReadType.BackColor = System.Drawing.Color.White
        Me.txtReadType.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtReadType.ContextMenuStrip = Me.ContInOutType
        Me.txtReadType.Font = New System.Drawing.Font("Trebuchet MS", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtReadType.ForeColor = System.Drawing.Color.Navy
        Me.txtReadType.Location = New System.Drawing.Point(412, 137)
        Me.txtReadType.MaxLength = 50
        Me.txtReadType.Name = "txtReadType"
        Me.txtReadType.Size = New System.Drawing.Size(121, 23)
        Me.txtReadType.TabIndex = 4
        Me.txtReadType.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'ContInOutType
        '
        Me.ContInOutType.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.INToolStripMenuItem, Me.OUTToolStripMenuItem, Me.COMMONToolStripMenuItem})
        Me.ContInOutType.Name = "ContInOutType"
        Me.ContInOutType.Size = New System.Drawing.Size(131, 70)
        '
        'INToolStripMenuItem
        '
        Me.INToolStripMenuItem.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.INToolStripMenuItem.ForeColor = System.Drawing.Color.Blue
        Me.INToolStripMenuItem.Name = "INToolStripMenuItem"
        Me.INToolStripMenuItem.Size = New System.Drawing.Size(130, 22)
        Me.INToolStripMenuItem.Text = "IN"
        '
        'OUTToolStripMenuItem
        '
        Me.OUTToolStripMenuItem.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.OUTToolStripMenuItem.ForeColor = System.Drawing.Color.Blue
        Me.OUTToolStripMenuItem.Name = "OUTToolStripMenuItem"
        Me.OUTToolStripMenuItem.Size = New System.Drawing.Size(130, 22)
        Me.OUTToolStripMenuItem.Text = "OUT"
        '
        'COMMONToolStripMenuItem
        '
        Me.COMMONToolStripMenuItem.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.COMMONToolStripMenuItem.ForeColor = System.Drawing.Color.Red
        Me.COMMONToolStripMenuItem.Name = "COMMONToolStripMenuItem"
        Me.COMMONToolStripMenuItem.Size = New System.Drawing.Size(130, 22)
        Me.COMMONToolStripMenuItem.Text = "COMMON"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.BackColor = System.Drawing.Color.Transparent
        Me.Label3.Font = New System.Drawing.Font("Trebuchet MS", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.Maroon
        Me.Label3.Location = New System.Drawing.Point(292, 110)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(62, 18)
        Me.Label3.TabIndex = 24
        Me.Label3.Text = "Firmware"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.Color.Transparent
        Me.Label2.Font = New System.Drawing.Font("Trebuchet MS", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.Maroon
        Me.Label2.Location = New System.Drawing.Point(292, 139)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(122, 18)
        Me.Label2.TabIndex = 24
        Me.Label2.Text = "Read Type (In / Out)"
        '
        'lblMode
        '
        Me.lblMode.AutoSize = True
        Me.lblMode.BackColor = System.Drawing.Color.Transparent
        Me.lblMode.Font = New System.Drawing.Font("Trebuchet MS", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblMode.ForeColor = System.Drawing.Color.Maroon
        Me.lblMode.Location = New System.Drawing.Point(359, 7)
        Me.lblMode.Name = "lblMode"
        Me.lblMode.Size = New System.Drawing.Size(127, 24)
        Me.lblMode.TabIndex = 24
        Me.lblMode.Text = "Device Name"
        '
        'grdDelUser
        '
        Me.grdDelUser.AllowUserToAddRows = False
        Me.grdDelUser.AllowUserToDeleteRows = False
        Me.grdDelUser.BackgroundColor = System.Drawing.Color.PeachPuff
        Me.grdDelUser.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Sunken
        Me.grdDelUser.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken
        DataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle9.BackColor = System.Drawing.Color.FromArgb(CType(CType(53, Byte), Integer), CType(CType(123, Byte), Integer), CType(CType(118, Byte), Integer))
        DataGridViewCellStyle9.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle9.ForeColor = System.Drawing.Color.Maroon
        DataGridViewCellStyle9.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(53, Byte), Integer), CType(CType(123, Byte), Integer), CType(CType(118, Byte), Integer))
        DataGridViewCellStyle9.SelectionForeColor = System.Drawing.SystemColors.ControlLightLight
        DataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.grdDelUser.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle9
        Me.grdDelUser.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.grdDelUser.ContextMenuStrip = Me.ContDeviceData
        DataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle10.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle10.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle10.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle10.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle10.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle10.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.grdDelUser.DefaultCellStyle = DataGridViewCellStyle10
        Me.grdDelUser.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter
        Me.grdDelUser.GridColor = System.Drawing.Color.White
        Me.grdDelUser.Location = New System.Drawing.Point(412, 15)
        Me.grdDelUser.Name = "grdDelUser"
        DataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle11.BackColor = System.Drawing.Color.FromArgb(CType(CType(53, Byte), Integer), CType(CType(123, Byte), Integer), CType(CType(118, Byte), Integer))
        DataGridViewCellStyle11.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle11.ForeColor = System.Drawing.Color.Maroon
        DataGridViewCellStyle11.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(53, Byte), Integer), CType(CType(123, Byte), Integer), CType(CType(118, Byte), Integer))
        DataGridViewCellStyle11.SelectionForeColor = System.Drawing.SystemColors.ControlLightLight
        DataGridViewCellStyle11.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.grdDelUser.RowHeadersDefaultCellStyle = DataGridViewCellStyle11
        Me.grdDelUser.RowHeadersVisible = False
        DataGridViewCellStyle12.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle12.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle12.ForeColor = System.Drawing.Color.FromArgb(CType(CType(53, Byte), Integer), CType(CType(123, Byte), Integer), CType(CType(118, Byte), Integer))
        DataGridViewCellStyle12.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(53, Byte), Integer), CType(CType(123, Byte), Integer), CType(CType(118, Byte), Integer))
        Me.grdDelUser.RowsDefaultCellStyle = DataGridViewCellStyle12
        Me.grdDelUser.Size = New System.Drawing.Size(58, 17)
        Me.grdDelUser.TabIndex = 29
        Me.grdDelUser.Visible = False
        '
        'SplitContainer1
        '
        Me.SplitContainer1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SplitContainer1.Location = New System.Drawing.Point(0, 0)
        Me.SplitContainer1.Name = "SplitContainer1"
        '
        'SplitContainer1.Panel1
        '
        Me.SplitContainer1.Panel1.Controls.Add(Me.PanelSetting)
        Me.SplitContainer1.Panel1.Controls.Add(Me.grdDevice)
        '
        'SplitContainer1.Panel2
        '
        Me.SplitContainer1.Panel2.Controls.Add(Me.chkAll)
        Me.SplitContainer1.Panel2.Controls.Add(Me.grdUser)
        Me.SplitContainer1.Size = New System.Drawing.Size(1253, 598)
        Me.SplitContainer1.SplitterDistance = 500
        Me.SplitContainer1.TabIndex = 30
        '
        'PanelSetting
        '
        Me.PanelSetting.BackColor = System.Drawing.Color.PeachPuff
        Me.PanelSetting.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.PanelSetting.Controls.Add(Me.cmbPrivilege)
        Me.PanelSetting.Controls.Add(Me.grdDelUser)
        Me.PanelSetting.Controls.Add(Me.btnViewDatabaseData)
        Me.PanelSetting.Controls.Add(Me.btnDownloadUserTmp)
        Me.PanelSetting.Controls.Add(Me.btnDeleteUserData)
        Me.PanelSetting.Controls.Add(Me.btnPrivilege)
        Me.PanelSetting.Controls.Add(Me.btnClearAdmin)
        Me.PanelSetting.Controls.Add(Me.btnRestart)
        Me.PanelSetting.Controls.Add(Me.btnSetDate)
        Me.PanelSetting.Controls.Add(Me.lblHead)
        Me.PanelSetting.Controls.Add(Me.ProgressBar1)
        Me.PanelSetting.Controls.Add(Me.btnUploadDevice)
        Me.PanelSetting.Controls.Add(Me.btnDeviceDisconnect)
        Me.PanelSetting.Controls.Add(Me.btnViewDeviceData)
        Me.PanelSetting.Controls.Add(Me.lblPrivilege)
        Me.PanelSetting.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.PanelSetting.Location = New System.Drawing.Point(0, 402)
        Me.PanelSetting.Name = "PanelSetting"
        Me.PanelSetting.Size = New System.Drawing.Size(500, 196)
        Me.PanelSetting.TabIndex = 29
        '
        'btnDownloadUserTmp
        '
        Me.btnDownloadUserTmp.BackColor = System.Drawing.Color.Maroon
        Me.btnDownloadUserTmp.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDownloadUserTmp.ForeColor = System.Drawing.Color.White
        Me.btnDownloadUserTmp.Location = New System.Drawing.Point(8, 57)
        Me.btnDownloadUserTmp.Name = "btnDownloadUserTmp"
        Me.btnDownloadUserTmp.Size = New System.Drawing.Size(129, 44)
        Me.btnDownloadUserTmp.TabIndex = 10
        Me.btnDownloadUserTmp.Text = "Download User Template to Master"
        Me.btnDownloadUserTmp.UseVisualStyleBackColor = False
        '
        'btnDeviceDisconnect
        '
        Me.btnDeviceDisconnect.BackColor = System.Drawing.Color.Maroon
        Me.btnDeviceDisconnect.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center
        Me.btnDeviceDisconnect.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDeviceDisconnect.ForeColor = System.Drawing.Color.White
        Me.btnDeviceDisconnect.Location = New System.Drawing.Point(8, 138)
        Me.btnDeviceDisconnect.Name = "btnDeviceDisconnect"
        Me.btnDeviceDisconnect.Size = New System.Drawing.Size(122, 44)
        Me.btnDeviceDisconnect.TabIndex = 25
        Me.btnDeviceDisconnect.Text = "Device Disconnect"
        Me.btnDeviceDisconnect.UseVisualStyleBackColor = False
        '
        'PanelMessage
        '
        Me.PanelMessage.Controls.Add(Me.lblMessage)
        Me.PanelMessage.Location = New System.Drawing.Point(0, 50)
        Me.PanelMessage.Name = "PanelMessage"
        Me.PanelMessage.Size = New System.Drawing.Size(1224, 76)
        Me.PanelMessage.TabIndex = 30
        '
        'lblMessage
        '
        Me.lblMessage.AutoSize = True
        Me.lblMessage.BackColor = System.Drawing.Color.Transparent
        Me.lblMessage.Font = New System.Drawing.Font("Trebuchet MS", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblMessage.ForeColor = System.Drawing.Color.ForestGreen
        Me.lblMessage.Location = New System.Drawing.Point(3, 20)
        Me.lblMessage.Name = "lblMessage"
        Me.lblMessage.Size = New System.Drawing.Size(192, 35)
        Me.lblMessage.TabIndex = 5
        Me.lblMessage.Text = "Please Wait..."
        '
        'frmUtlDevice
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.ClientSize = New System.Drawing.Size(1253, 598)
        Me.ControlBox = False
        Me.Controls.Add(Me.PanelMessage)
        Me.Controls.Add(Me.PanelEdit)
        Me.Controls.Add(Me.SplitContainer1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Name = "frmUtlDevice"
        Me.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        CType(Me.grdUser, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ContDeviceData.ResumeLayout(False)
        CType(Me.grdDevice, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ContMain.ResumeLayout(False)
        Me.ContVersion.ResumeLayout(False)
        Me.PanelEdit.ResumeLayout(False)
        Me.PanelEdit.PerformLayout()
        Me.ContInOutType.ResumeLayout(False)
        CType(Me.grdDelUser, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer1.Panel1.ResumeLayout(False)
        Me.SplitContainer1.Panel2.ResumeLayout(False)
        Me.SplitContainer1.Panel2.PerformLayout()
        CType(Me.SplitContainer1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer1.ResumeLayout(False)
        Me.PanelSetting.ResumeLayout(False)
        Me.PanelSetting.PerformLayout()
        Me.PanelMessage.ResumeLayout(False)
        Me.PanelMessage.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents grdUser As System.Windows.Forms.DataGridView
    Friend WithEvents grdDevice As System.Windows.Forms.DataGridView
    Friend WithEvents txtDevi As System.Windows.Forms.TextBox
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents txtIP01 As System.Windows.Forms.TextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents btnClose As System.Windows.Forms.Button
    Friend WithEvents btnSave As System.Windows.Forms.Button
    Friend WithEvents txtIP04 As System.Windows.Forms.TextBox
    Friend WithEvents txtIP03 As System.Windows.Forms.TextBox
    Friend WithEvents txtIp02 As System.Windows.Forms.TextBox
    Friend WithEvents ContMain As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents AddToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents EditToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents DeleteToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents btnViewDatabaseData As System.Windows.Forms.Button
    Friend WithEvents btnViewDeviceData As System.Windows.Forms.Button
    Friend WithEvents btnSetDate As System.Windows.Forms.Button
    Friend WithEvents btnRestart As System.Windows.Forms.Button
    Friend WithEvents chkAll As System.Windows.Forms.CheckBox
    Friend WithEvents ContDeviceData As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents lblHead As System.Windows.Forms.Label
    Friend WithEvents lblPrivilege As System.Windows.Forms.Label
    Friend WithEvents btnDeleteUserData As System.Windows.Forms.Button
    Friend WithEvents cmbPrivilege As System.Windows.Forms.ComboBox
    Friend WithEvents btnPrivilege As System.Windows.Forms.Button
    Friend WithEvents btnClearAdmin As System.Windows.Forms.Button
    Friend WithEvents btnUploadDevice As System.Windows.Forms.Button
    Friend WithEvents ProgressBar1 As System.Windows.Forms.ProgressBar
    Friend WithEvents txtVersion As System.Windows.Forms.TextBox
    Friend WithEvents ContVersion As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents Version10ToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents Version9ToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents PanelEdit As System.Windows.Forms.Panel
    Friend WithEvents SelectToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents grdDelUser As System.Windows.Forms.DataGridView
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents txtReadType As System.Windows.Forms.TextBox
    Friend WithEvents ContInOutType As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents INToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents OUTToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents SplitContainer1 As System.Windows.Forms.SplitContainer
    Friend WithEvents PanelSetting As System.Windows.Forms.Panel
    Friend WithEvents ConnectDeviceToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents lblMode As System.Windows.Forms.Label
    Friend WithEvents COMMONToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents PanelMessage As System.Windows.Forms.Panel
    Friend WithEvents lblMessage As System.Windows.Forms.Label
    Friend WithEvents btnDeviceDisconnect As System.Windows.Forms.Button
    Friend WithEvents btnDownloadUserTmp As System.Windows.Forms.Button
End Class
