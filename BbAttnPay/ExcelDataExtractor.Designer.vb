<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ExcelDataExtractor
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(ExcelDataExtractor))
        Me.Label1 = New System.Windows.Forms.Label()
        Me.dtpCurrent = New System.Windows.Forms.DateTimePicker()
        Me.BtnLateIn = New System.Windows.Forms.Button()
        Me.BrnExit = New System.Windows.Forms.Button()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtPath = New System.Windows.Forms.TextBox()
        Me.BtnPath = New System.Windows.Forms.Button()
        Me.FolderBrowserDialog1 = New System.Windows.Forms.FolderBrowserDialog()
        Me.btnStaffLeave = New System.Windows.Forms.Button()
        Me.btnWorkerLeave = New System.Windows.Forms.Button()
        Me.btnOnDuty = New System.Windows.Forms.Button()
        Me.btnOverAll = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Trebuchet MS", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(11, 28)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(74, 18)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Select Date"
        '
        'dtpCurrent
        '
        Me.dtpCurrent.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpCurrent.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpCurrent.Location = New System.Drawing.Point(112, 27)
        Me.dtpCurrent.Name = "dtpCurrent"
        Me.dtpCurrent.Size = New System.Drawing.Size(111, 20)
        Me.dtpCurrent.TabIndex = 1
        '
        'BtnLateIn
        '
        Me.BtnLateIn.BackColor = System.Drawing.Color.RoyalBlue
        Me.BtnLateIn.Font = New System.Drawing.Font("Trebuchet MS", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnLateIn.Location = New System.Drawing.Point(112, 106)
        Me.BtnLateIn.Name = "BtnLateIn"
        Me.BtnLateIn.Size = New System.Drawing.Size(140, 32)
        Me.BtnLateIn.TabIndex = 2
        Me.BtnLateIn.Text = "LATE IN"
        Me.BtnLateIn.UseVisualStyleBackColor = False
        '
        'BrnExit
        '
        Me.BrnExit.BackColor = System.Drawing.Color.RoyalBlue
        Me.BrnExit.Font = New System.Drawing.Font("Trebuchet MS", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BrnExit.Location = New System.Drawing.Point(553, 237)
        Me.BrnExit.Name = "BrnExit"
        Me.BrnExit.Size = New System.Drawing.Size(111, 32)
        Me.BrnExit.TabIndex = 2
        Me.BrnExit.Text = "EXIT"
        Me.BrnExit.UseVisualStyleBackColor = False
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Trebuchet MS", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(11, 68)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(103, 18)
        Me.Label2.TabIndex = 0
        Me.Label2.Text = "Output File Path"
        '
        'txtPath
        '
        Me.txtPath.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPath.Location = New System.Drawing.Point(112, 67)
        Me.txtPath.Name = "txtPath"
        Me.txtPath.Size = New System.Drawing.Size(428, 20)
        Me.txtPath.TabIndex = 3
        '
        'BtnPath
        '
        Me.BtnPath.BackColor = System.Drawing.Color.RoyalBlue
        Me.BtnPath.Font = New System.Drawing.Font("Trebuchet MS", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnPath.Location = New System.Drawing.Point(553, 61)
        Me.BtnPath.Name = "BtnPath"
        Me.BtnPath.Size = New System.Drawing.Size(111, 32)
        Me.BtnPath.TabIndex = 2
        Me.BtnPath.Text = "CHANGE PATH"
        Me.BtnPath.UseVisualStyleBackColor = False
        '
        'btnStaffLeave
        '
        Me.btnStaffLeave.BackColor = System.Drawing.Color.RoyalBlue
        Me.btnStaffLeave.Font = New System.Drawing.Font("Trebuchet MS", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnStaffLeave.Location = New System.Drawing.Point(112, 144)
        Me.btnStaffLeave.Name = "btnStaffLeave"
        Me.btnStaffLeave.Size = New System.Drawing.Size(140, 32)
        Me.btnStaffLeave.TabIndex = 2
        Me.btnStaffLeave.Text = "STAFF LEAVE"
        Me.btnStaffLeave.UseVisualStyleBackColor = False
        '
        'btnWorkerLeave
        '
        Me.btnWorkerLeave.BackColor = System.Drawing.Color.RoyalBlue
        Me.btnWorkerLeave.Font = New System.Drawing.Font("Trebuchet MS", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnWorkerLeave.Location = New System.Drawing.Point(112, 182)
        Me.btnWorkerLeave.Name = "btnWorkerLeave"
        Me.btnWorkerLeave.Size = New System.Drawing.Size(140, 32)
        Me.btnWorkerLeave.TabIndex = 2
        Me.btnWorkerLeave.Text = "WORKER LEAVE"
        Me.btnWorkerLeave.UseVisualStyleBackColor = False
        '
        'btnOnDuty
        '
        Me.btnOnDuty.BackColor = System.Drawing.Color.RoyalBlue
        Me.btnOnDuty.Font = New System.Drawing.Font("Trebuchet MS", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnOnDuty.Location = New System.Drawing.Point(112, 220)
        Me.btnOnDuty.Name = "btnOnDuty"
        Me.btnOnDuty.Size = New System.Drawing.Size(140, 32)
        Me.btnOnDuty.TabIndex = 2
        Me.btnOnDuty.Text = "ON DUTY"
        Me.btnOnDuty.UseVisualStyleBackColor = False
        '
        'btnOverAll
        '
        Me.btnOverAll.BackColor = System.Drawing.Color.RoyalBlue
        Me.btnOverAll.Font = New System.Drawing.Font("Trebuchet MS", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnOverAll.Location = New System.Drawing.Point(112, 258)
        Me.btnOverAll.Name = "btnOverAll"
        Me.btnOverAll.Size = New System.Drawing.Size(140, 32)
        Me.btnOverAll.TabIndex = 2
        Me.btnOverAll.Text = "STRENGTH"
        Me.btnOverAll.UseVisualStyleBackColor = False
        '
        'ExcelDataExtractor
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.DodgerBlue
        Me.ClientSize = New System.Drawing.Size(707, 314)
        Me.Controls.Add(Me.txtPath)
        Me.Controls.Add(Me.BtnPath)
        Me.Controls.Add(Me.BrnExit)
        Me.Controls.Add(Me.btnOverAll)
        Me.Controls.Add(Me.btnOnDuty)
        Me.Controls.Add(Me.btnWorkerLeave)
        Me.Controls.Add(Me.btnStaffLeave)
        Me.Controls.Add(Me.BtnLateIn)
        Me.Controls.Add(Me.dtpCurrent)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.ForeColor = System.Drawing.Color.White
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "ExcelDataExtractor"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "EXCEL SHEET - EXPORT"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents dtpCurrent As System.Windows.Forms.DateTimePicker
    Friend WithEvents BtnLateIn As System.Windows.Forms.Button
    Friend WithEvents BrnExit As System.Windows.Forms.Button
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents txtPath As System.Windows.Forms.TextBox
    Friend WithEvents BtnPath As System.Windows.Forms.Button
    Friend WithEvents FolderBrowserDialog1 As System.Windows.Forms.FolderBrowserDialog
    Friend WithEvents btnStaffLeave As System.Windows.Forms.Button
    Friend WithEvents btnWorkerLeave As System.Windows.Forms.Button
    Friend WithEvents btnOnDuty As System.Windows.Forms.Button
    Friend WithEvents btnOverAll As System.Windows.Forms.Button

End Class
