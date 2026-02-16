<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Risk
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.Label29 = New System.Windows.Forms.Label()
        Me.Label42 = New System.Windows.Forms.Label()
        Me.risk_1 = New Guna.UI2.WinForms.Guna2TextBox()
        Me.risk_2 = New Guna.UI2.WinForms.Guna2TextBox()
        Me.risk_3 = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.btn_reset = New Guna.UI2.WinForms.Guna2GradientButton()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = Global.RBI.My.Resources.Resources.Tabel_Risk
        Me.PictureBox1.Location = New System.Drawing.Point(12, 12)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(400, 300)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 0
        Me.PictureBox1.TabStop = False
        '
        'Label29
        '
        Me.Label29.AutoSize = True
        Me.Label29.Font = New System.Drawing.Font("News706 BT", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label29.Location = New System.Drawing.Point(444, 51)
        Me.Label29.Name = "Label29"
        Me.Label29.Size = New System.Drawing.Size(33, 14)
        Me.Label29.TabIndex = 267
        Me.Label29.Text = "Risk"
        '
        'Label42
        '
        Me.Label42.AutoSize = True
        Me.Label42.Font = New System.Drawing.Font("News706 BT", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label42.Location = New System.Drawing.Point(444, 9)
        Me.Label42.Name = "Label42"
        Me.Label42.Size = New System.Drawing.Size(202, 14)
        Me.Label42.TabIndex = 268
        Me.Label42.Text = "Output Determine The Risk At RBI "
        '
        'risk_1
        '
        Me.risk_1.BorderRadius = 6
        Me.risk_1.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.risk_1.DefaultText = ""
        Me.risk_1.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.risk_1.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.risk_1.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.risk_1.DisabledState.Parent = Me.risk_1
        Me.risk_1.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.risk_1.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.risk_1.FocusedState.Parent = Me.risk_1
        Me.risk_1.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.risk_1.HoverState.Parent = Me.risk_1
        Me.risk_1.Location = New System.Drawing.Point(537, 37)
        Me.risk_1.Name = "risk_1"
        Me.risk_1.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.risk_1.PlaceholderText = ""
        Me.risk_1.SelectedText = ""
        Me.risk_1.ShadowDecoration.Parent = Me.risk_1
        Me.risk_1.Size = New System.Drawing.Size(98, 36)
        Me.risk_1.TabIndex = 270
        '
        'risk_2
        '
        Me.risk_2.BorderRadius = 6
        Me.risk_2.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.risk_2.DefaultText = ""
        Me.risk_2.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.risk_2.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.risk_2.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.risk_2.DisabledState.Parent = Me.risk_2
        Me.risk_2.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.risk_2.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.risk_2.FocusedState.Parent = Me.risk_2
        Me.risk_2.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.risk_2.HoverState.Parent = Me.risk_2
        Me.risk_2.Location = New System.Drawing.Point(537, 79)
        Me.risk_2.Name = "risk_2"
        Me.risk_2.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.risk_2.PlaceholderText = ""
        Me.risk_2.SelectedText = ""
        Me.risk_2.ShadowDecoration.Parent = Me.risk_2
        Me.risk_2.Size = New System.Drawing.Size(98, 36)
        Me.risk_2.TabIndex = 270
        '
        'risk_3
        '
        Me.risk_3.BorderRadius = 6
        Me.risk_3.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.risk_3.DefaultText = ""
        Me.risk_3.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.risk_3.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.risk_3.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.risk_3.DisabledState.Parent = Me.risk_3
        Me.risk_3.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.risk_3.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.risk_3.FocusedState.Parent = Me.risk_3
        Me.risk_3.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.risk_3.HoverState.Parent = Me.risk_3
        Me.risk_3.Location = New System.Drawing.Point(537, 121)
        Me.risk_3.Name = "risk_3"
        Me.risk_3.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.risk_3.PlaceholderText = ""
        Me.risk_3.SelectedText = ""
        Me.risk_3.ShadowDecoration.Parent = Me.risk_3
        Me.risk_3.Size = New System.Drawing.Size(98, 36)
        Me.risk_3.TabIndex = 270
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("News706 BT", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(444, 91)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(83, 14)
        Me.Label1.TabIndex = 267
        Me.Label1.Text = "Risk Category"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("News706 BT", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(444, 133)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(33, 14)
        Me.Label2.TabIndex = 267
        Me.Label2.Text = "Risk"
        '
        'btn_reset
        '
        Me.btn_reset.BorderRadius = 6
        Me.btn_reset.CheckedState.Parent = Me.btn_reset
        Me.btn_reset.CustomImages.Parent = Me.btn_reset
        Me.btn_reset.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(59, Byte), Integer), CType(CType(73, Byte), Integer), CType(CType(83, Byte), Integer))
        Me.btn_reset.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_reset.ForeColor = System.Drawing.Color.White
        Me.btn_reset.HoverState.Parent = Me.btn_reset
        Me.btn_reset.Location = New System.Drawing.Point(537, 163)
        Me.btn_reset.Name = "btn_reset"
        Me.btn_reset.ShadowDecoration.Parent = Me.btn_reset
        Me.btn_reset.Size = New System.Drawing.Size(98, 45)
        Me.btn_reset.TabIndex = 271
        Me.btn_reset.Text = "Reset"
        '
        'Risk
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(984, 661)
        Me.Controls.Add(Me.btn_reset)
        Me.Controls.Add(Me.risk_3)
        Me.Controls.Add(Me.risk_2)
        Me.Controls.Add(Me.risk_1)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.Label29)
        Me.Controls.Add(Me.Label42)
        Me.Controls.Add(Me.PictureBox1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "Risk"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "risk"
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Label29 As Label
    Friend WithEvents Label42 As Label
    Friend WithEvents risk_1 As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents risk_2 As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents risk_3 As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents btn_reset As Guna.UI2.WinForms.Guna2GradientButton
End Class
