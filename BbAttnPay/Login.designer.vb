<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Login
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing Then
            If Not (components Is Nothing) Then
                components.Dispose()
            End If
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Login))
        Me.txtUName = New System.Windows.Forms.TextBox
        Me.txtPWord = New System.Windows.Forms.TextBox
        Me.dtpProc = New System.Windows.Forms.DateTimePicker
        Me.BtnConnect = New System.Windows.Forms.Button
        Me.BtnExit = New System.Windows.Forms.Button
        Me.Label3 = New System.Windows.Forms.Label
        Me.Label2 = New System.Windows.Forms.Label
        Me.Label1 = New System.Windows.Forms.Label
        Me.SuspendLayout()
        '
        'txtUName
        '
        Me.txtUName.BackColor = System.Drawing.Color.White
        Me.txtUName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtUName.CharacterCasing = System.Windows.Forms.CharacterCasing.Lower
        Me.txtUName.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtUName.ForeColor = System.Drawing.Color.Navy
        Me.txtUName.Location = New System.Drawing.Point(111, 13)
        Me.txtUName.Name = "txtUName"
        Me.txtUName.Size = New System.Drawing.Size(165, 20)
        Me.txtUName.TabIndex = 0
        '
        'txtPWord
        '
        Me.txtPWord.BackColor = System.Drawing.Color.White
        Me.txtPWord.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPWord.CharacterCasing = System.Windows.Forms.CharacterCasing.Lower
        Me.txtPWord.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPWord.ForeColor = System.Drawing.Color.Navy
        Me.txtPWord.Location = New System.Drawing.Point(111, 41)
        Me.txtPWord.Name = "txtPWord"
        Me.txtPWord.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtPWord.Size = New System.Drawing.Size(165, 20)
        Me.txtPWord.TabIndex = 1
        '
        'dtpProc
        '
        Me.dtpProc.CalendarForeColor = System.Drawing.Color.Navy
        Me.dtpProc.CalendarMonthBackground = System.Drawing.Color.PeachPuff
        Me.dtpProc.CalendarTitleBackColor = System.Drawing.Color.DarkGreen
        Me.dtpProc.CalendarTitleForeColor = System.Drawing.Color.Maroon
        Me.dtpProc.CustomFormat = "dd/MM/yyyy hh:mm:tt"
        Me.dtpProc.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpProc.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpProc.Location = New System.Drawing.Point(111, 69)
        Me.dtpProc.Name = "dtpProc"
        Me.dtpProc.Size = New System.Drawing.Size(165, 20)
        Me.dtpProc.TabIndex = 3
        '
        'BtnConnect
        '
        Me.BtnConnect.Font = New System.Drawing.Font("Trebuchet MS", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnConnect.ForeColor = System.Drawing.Color.Maroon
        Me.BtnConnect.Location = New System.Drawing.Point(56, 111)
        Me.BtnConnect.Name = "BtnConnect"
        Me.BtnConnect.Size = New System.Drawing.Size(90, 32)
        Me.BtnConnect.TabIndex = 19
        Me.BtnConnect.Text = "CONNECT"
        Me.BtnConnect.UseVisualStyleBackColor = True
        '
        'BtnExit
        '
        Me.BtnExit.Font = New System.Drawing.Font("Trebuchet MS", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnExit.ForeColor = System.Drawing.Color.Maroon
        Me.BtnExit.Location = New System.Drawing.Point(162, 111)
        Me.BtnExit.Name = "BtnExit"
        Me.BtnExit.Size = New System.Drawing.Size(90, 32)
        Me.BtnExit.TabIndex = 20
        Me.BtnExit.Text = "EXIT"
        Me.BtnExit.UseVisualStyleBackColor = True
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.Maroon
        Me.Label3.Location = New System.Drawing.Point(14, 17)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(47, 16)
        Me.Label3.TabIndex = 18
        Me.Label3.Text = "USER ID"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.Maroon
        Me.Label2.Location = New System.Drawing.Point(14, 73)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(85, 16)
        Me.Label2.TabIndex = 17
        Me.Label2.Text = "PROCESS DATE"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Trebuchet MS", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.Maroon
        Me.Label1.Location = New System.Drawing.Point(14, 45)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(67, 16)
        Me.Label1.TabIndex = 16
        Me.Label1.Text = "PASSWORD"
        '
        'Login
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.SandyBrown
        Me.ClientSize = New System.Drawing.Size(300, 160)
        Me.ControlBox = False
        Me.Controls.Add(Me.BtnConnect)
        Me.Controls.Add(Me.BtnExit)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.dtpProc)
        Me.Controls.Add(Me.txtPWord)
        Me.Controls.Add(Me.txtUName)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MinimizeBox = False
        Me.Name = "Login"
        Me.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents txtUName As System.Windows.Forms.TextBox
    Friend WithEvents txtPWord As System.Windows.Forms.TextBox
    Friend WithEvents dtpProc As System.Windows.Forms.DateTimePicker
    Friend WithEvents BtnConnect As System.Windows.Forms.Button
    Friend WithEvents BtnExit As System.Windows.Forms.Button
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label

End Class
