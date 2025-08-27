<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmUtlDataFileUpload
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
        Me.txtPath = New System.Windows.Forms.TextBox
        Me.fraFind = New System.Windows.Forms.GroupBox
        Me.btnExit = New System.Windows.Forms.Button
        Me.btnSelect = New System.Windows.Forms.Button
        Me.btnUpload = New System.Windows.Forms.Button
        Me.lblFind = New System.Windows.Forms.Label
        Me.OpenFileDialog1 = New System.Windows.Forms.OpenFileDialog
        Me.fraFind.SuspendLayout()
        Me.SuspendLayout()
        '
        'txtPath
        '
        Me.txtPath.BackColor = System.Drawing.Color.White
        Me.txtPath.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPath.Font = New System.Drawing.Font("Trebuchet MS", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPath.ForeColor = System.Drawing.Color.DarkGreen
        Me.txtPath.Location = New System.Drawing.Point(116, 25)
        Me.txtPath.Name = "txtPath"
        Me.txtPath.Size = New System.Drawing.Size(475, 23)
        Me.txtPath.TabIndex = 14
        '
        'fraFind
        '
        Me.fraFind.BackColor = System.Drawing.Color.PeachPuff
        Me.fraFind.Controls.Add(Me.btnExit)
        Me.fraFind.Controls.Add(Me.btnSelect)
        Me.fraFind.Controls.Add(Me.btnUpload)
        Me.fraFind.Controls.Add(Me.txtPath)
        Me.fraFind.Controls.Add(Me.lblFind)
        Me.fraFind.Dock = System.Windows.Forms.DockStyle.Fill
        Me.fraFind.Location = New System.Drawing.Point(0, 0)
        Me.fraFind.Name = "fraFind"
        Me.fraFind.Size = New System.Drawing.Size(640, 236)
        Me.fraFind.TabIndex = 15
        Me.fraFind.TabStop = False
        '
        'btnExit
        '
        Me.btnExit.Font = New System.Drawing.Font("Trebuchet MS", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnExit.ForeColor = System.Drawing.Color.Red
        Me.btnExit.Location = New System.Drawing.Point(381, 113)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(126, 39)
        Me.btnExit.TabIndex = 15
        Me.btnExit.Text = "EXIT"
        Me.btnExit.UseVisualStyleBackColor = True
        '
        'btnSelect
        '
        Me.btnSelect.Font = New System.Drawing.Font("Trebuchet MS", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSelect.ForeColor = System.Drawing.Color.DarkGreen
        Me.btnSelect.Location = New System.Drawing.Point(594, 23)
        Me.btnSelect.Name = "btnSelect"
        Me.btnSelect.Size = New System.Drawing.Size(38, 26)
        Me.btnSelect.TabIndex = 15
        Me.btnSelect.Text = "..."
        Me.btnSelect.UseVisualStyleBackColor = True
        '
        'btnUpload
        '
        Me.btnUpload.Font = New System.Drawing.Font("Trebuchet MS", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnUpload.ForeColor = System.Drawing.Color.DarkGreen
        Me.btnUpload.Location = New System.Drawing.Point(134, 113)
        Me.btnUpload.Name = "btnUpload"
        Me.btnUpload.Size = New System.Drawing.Size(126, 39)
        Me.btnUpload.TabIndex = 15
        Me.btnUpload.Text = "UPLOAD"
        Me.btnUpload.UseVisualStyleBackColor = True
        '
        'lblFind
        '
        Me.lblFind.AutoSize = True
        Me.lblFind.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblFind.ForeColor = System.Drawing.Color.Maroon
        Me.lblFind.Location = New System.Drawing.Point(12, 30)
        Me.lblFind.Name = "lblFind"
        Me.lblFind.Size = New System.Drawing.Size(90, 16)
        Me.lblFind.TabIndex = 0
        Me.lblFind.Text = "Select Data File"
        '
        'OpenFileDialog1
        '
        Me.OpenFileDialog1.FileName = "OpenFileDialog1"
        '
        'frmUtlDataFileUpload
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(640, 236)
        Me.Controls.Add(Me.fraFind)
        Me.Name = "frmUtlDataFileUpload"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Data File Upload (USB mode)"
        Me.fraFind.ResumeLayout(False)
        Me.fraFind.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents txtPath As System.Windows.Forms.TextBox
    Friend WithEvents fraFind As System.Windows.Forms.GroupBox
    Friend WithEvents lblFind As System.Windows.Forms.Label
    Friend WithEvents btnExit As System.Windows.Forms.Button
    Friend WithEvents btnUpload As System.Windows.Forms.Button
    Friend WithEvents btnSelect As System.Windows.Forms.Button
    Friend WithEvents OpenFileDialog1 As System.Windows.Forms.OpenFileDialog
End Class
