<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Dashbord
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
        Me.components = New System.ComponentModel.Container()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.Label68 = New System.Windows.Forms.Label()
        Me.Label97 = New System.Windows.Forms.Label()
        Me.Label67 = New System.Windows.Forms.Label()
        Me.PanelUtama = New System.Windows.Forms.Panel()
        Me.Guna2Elipse1 = New Guna.UI2.WinForms.Guna2Elipse(Me.components)
        Me.btn_thinning = New Guna.UI2.WinForms.Guna2Button()
        Me.btn_log_out = New Guna.UI2.WinForms.Guna2Button()
        Me.btn_risk = New Guna.UI2.WinForms.Guna2Button()
        Me.btn_cof_4 = New Guna.UI2.WinForms.Guna2Button()
        Me.btn_cof_3 = New Guna.UI2.WinForms.Guna2Button()
        Me.btn_cof_2 = New Guna.UI2.WinForms.Guna2Button()
        Me.Guna2Button2 = New Guna.UI2.WinForms.Guna2Button()
        Me.btn_cof_1 = New Guna.UI2.WinForms.Guna2Button()
        Me.Guna2Button1 = New Guna.UI2.WinForms.Guna2Button()
        Me.btn_cracking = New Guna.UI2.WinForms.Guna2Button()
        Me.Panel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.FromArgb(CType(CType(59, Byte), Integer), CType(CType(73, Byte), Integer), CType(CType(83, Byte), Integer))
        Me.Panel1.Controls.Add(Me.btn_thinning)
        Me.Panel1.Controls.Add(Me.btn_log_out)
        Me.Panel1.Controls.Add(Me.btn_risk)
        Me.Panel1.Controls.Add(Me.btn_cof_4)
        Me.Panel1.Controls.Add(Me.btn_cof_3)
        Me.Panel1.Controls.Add(Me.btn_cof_2)
        Me.Panel1.Controls.Add(Me.Guna2Button2)
        Me.Panel1.Controls.Add(Me.btn_cof_1)
        Me.Panel1.Controls.Add(Me.Guna2Button1)
        Me.Panel1.Controls.Add(Me.btn_cracking)
        Me.Panel1.Controls.Add(Me.Panel4)
        Me.Panel1.Controls.Add(Me.Label68)
        Me.Panel1.Controls.Add(Me.Label97)
        Me.Panel1.Controls.Add(Me.Label67)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Left
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(200, 680)
        Me.Panel1.TabIndex = 0
        '
        'Panel4
        '
        Me.Panel4.BackColor = System.Drawing.Color.White
        Me.Panel4.Location = New System.Drawing.Point(12, 62)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Size = New System.Drawing.Size(175, 3)
        Me.Panel4.TabIndex = 106
        '
        'Label68
        '
        Me.Label68.AutoSize = True
        Me.Label68.Font = New System.Drawing.Font("Segoe Print", 6.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label68.ForeColor = System.Drawing.Color.White
        Me.Label68.Location = New System.Drawing.Point(75, 31)
        Me.Label68.Name = "Label68"
        Me.Label68.Size = New System.Drawing.Size(60, 16)
        Me.Label68.TabIndex = 103
        Me.Label68.Text = "Application"
        '
        'Label97
        '
        Me.Label97.AutoSize = True
        Me.Label97.Font = New System.Drawing.Font("Segoe Print", 6.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label97.ForeColor = System.Drawing.Color.White
        Me.Label97.Location = New System.Drawing.Point(75, 15)
        Me.Label97.Name = "Label97"
        Me.Label97.Size = New System.Drawing.Size(104, 16)
        Me.Label97.TabIndex = 104
        Me.Label97.Text = "Risk Based Inpection"
        '
        'Label67
        '
        Me.Label67.AutoSize = True
        Me.Label67.Font = New System.Drawing.Font("Segoe Print", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label67.ForeColor = System.Drawing.Color.White
        Me.Label67.Location = New System.Drawing.Point(9, 4)
        Me.Label67.Name = "Label67"
        Me.Label67.Size = New System.Drawing.Size(69, 47)
        Me.Label67.TabIndex = 105
        Me.Label67.Text = "RBI"
        '
        'PanelUtama
        '
        Me.PanelUtama.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PanelUtama.Location = New System.Drawing.Point(200, 0)
        Me.PanelUtama.Name = "PanelUtama"
        Me.PanelUtama.Size = New System.Drawing.Size(980, 680)
        Me.PanelUtama.TabIndex = 1
        '
        'Guna2Elipse1
        '
        Me.Guna2Elipse1.TargetControl = Me
        '
        'btn_thinning
        '
        Me.btn_thinning.CheckedState.Parent = Me.btn_thinning
        Me.btn_thinning.CustomImages.Parent = Me.btn_thinning
        Me.btn_thinning.FillColor = System.Drawing.Color.Transparent
        Me.btn_thinning.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_thinning.ForeColor = System.Drawing.Color.White
        Me.btn_thinning.HoverState.Parent = Me.btn_thinning
        Me.btn_thinning.Image = Global.RBI.My.Resources.Resources.bx_atom
        Me.btn_thinning.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btn_thinning.ImageSize = New System.Drawing.Size(23, 23)
        Me.btn_thinning.Location = New System.Drawing.Point(-1, 91)
        Me.btn_thinning.Name = "btn_thinning"
        Me.btn_thinning.ShadowDecoration.Parent = Me.btn_thinning
        Me.btn_thinning.Size = New System.Drawing.Size(200, 45)
        Me.btn_thinning.TabIndex = 0
        Me.btn_thinning.Text = "Thinning"
        Me.btn_thinning.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btn_thinning.TextOffset = New System.Drawing.Point(5, 0)
        '
        'btn_log_out
        '
        Me.btn_log_out.CheckedState.Parent = Me.btn_log_out
        Me.btn_log_out.CustomImages.Parent = Me.btn_log_out
        Me.btn_log_out.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.btn_log_out.FillColor = System.Drawing.Color.Transparent
        Me.btn_log_out.Font = New System.Drawing.Font("Segoe UI", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_log_out.ForeColor = System.Drawing.Color.White
        Me.btn_log_out.HoverState.Parent = Me.btn_log_out
        Me.btn_log_out.Image = Global.RBI.My.Resources.Resources.logout
        Me.btn_log_out.ImageAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.btn_log_out.Location = New System.Drawing.Point(0, 635)
        Me.btn_log_out.Name = "btn_log_out"
        Me.btn_log_out.ShadowDecoration.Parent = Me.btn_log_out
        Me.btn_log_out.Size = New System.Drawing.Size(200, 45)
        Me.btn_log_out.TabIndex = 0
        Me.btn_log_out.Text = "Log Out"
        Me.btn_log_out.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'btn_risk
        '
        Me.btn_risk.CheckedState.Parent = Me.btn_risk
        Me.btn_risk.CustomImages.Parent = Me.btn_risk
        Me.btn_risk.FillColor = System.Drawing.Color.Transparent
        Me.btn_risk.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_risk.ForeColor = System.Drawing.Color.White
        Me.btn_risk.HoverState.Parent = Me.btn_risk
        Me.btn_risk.Image = Global.RBI.My.Resources.Resources.Risk_Vector_White
        Me.btn_risk.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btn_risk.Location = New System.Drawing.Point(-1, 397)
        Me.btn_risk.Name = "btn_risk"
        Me.btn_risk.ShadowDecoration.Parent = Me.btn_risk
        Me.btn_risk.Size = New System.Drawing.Size(200, 45)
        Me.btn_risk.TabIndex = 0
        Me.btn_risk.Text = "Risk"
        Me.btn_risk.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btn_risk.TextOffset = New System.Drawing.Point(5, 0)
        '
        'btn_cof_4
        '
        Me.btn_cof_4.CheckedState.Parent = Me.btn_cof_4
        Me.btn_cof_4.CustomImages.Parent = Me.btn_cof_4
        Me.btn_cof_4.FillColor = System.Drawing.Color.Transparent
        Me.btn_cof_4.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_cof_4.ForeColor = System.Drawing.Color.White
        Me.btn_cof_4.HoverState.Parent = Me.btn_cof_4
        Me.btn_cof_4.Image = Global.RBI.My.Resources.Resources.Vector_COF_white
        Me.btn_cof_4.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btn_cof_4.Location = New System.Drawing.Point(0, 346)
        Me.btn_cof_4.Name = "btn_cof_4"
        Me.btn_cof_4.ShadowDecoration.Parent = Me.btn_cof_4
        Me.btn_cof_4.Size = New System.Drawing.Size(200, 45)
        Me.btn_cof_4.TabIndex = 0
        Me.btn_cof_4.Text = "CoF-4"
        Me.btn_cof_4.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btn_cof_4.TextOffset = New System.Drawing.Point(5, 0)
        '
        'btn_cof_3
        '
        Me.btn_cof_3.CheckedState.Parent = Me.btn_cof_3
        Me.btn_cof_3.CustomImages.Parent = Me.btn_cof_3
        Me.btn_cof_3.FillColor = System.Drawing.Color.Transparent
        Me.btn_cof_3.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_cof_3.ForeColor = System.Drawing.Color.White
        Me.btn_cof_3.HoverState.Parent = Me.btn_cof_3
        Me.btn_cof_3.Image = Global.RBI.My.Resources.Resources.Vector_COF_white
        Me.btn_cof_3.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btn_cof_3.Location = New System.Drawing.Point(0, 295)
        Me.btn_cof_3.Name = "btn_cof_3"
        Me.btn_cof_3.ShadowDecoration.Parent = Me.btn_cof_3
        Me.btn_cof_3.Size = New System.Drawing.Size(200, 45)
        Me.btn_cof_3.TabIndex = 0
        Me.btn_cof_3.Text = "CoF-3"
        Me.btn_cof_3.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btn_cof_3.TextOffset = New System.Drawing.Point(5, 0)
        '
        'btn_cof_2
        '
        Me.btn_cof_2.CheckedState.Parent = Me.btn_cof_2
        Me.btn_cof_2.CustomImages.Parent = Me.btn_cof_2
        Me.btn_cof_2.FillColor = System.Drawing.Color.Transparent
        Me.btn_cof_2.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_cof_2.ForeColor = System.Drawing.Color.White
        Me.btn_cof_2.HoverState.Parent = Me.btn_cof_2
        Me.btn_cof_2.Image = Global.RBI.My.Resources.Resources.Vector_COF_white
        Me.btn_cof_2.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btn_cof_2.Location = New System.Drawing.Point(0, 244)
        Me.btn_cof_2.Name = "btn_cof_2"
        Me.btn_cof_2.ShadowDecoration.Parent = Me.btn_cof_2
        Me.btn_cof_2.Size = New System.Drawing.Size(200, 45)
        Me.btn_cof_2.TabIndex = 0
        Me.btn_cof_2.Text = "CoF-2"
        Me.btn_cof_2.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btn_cof_2.TextOffset = New System.Drawing.Point(5, 0)
        '
        'Guna2Button2
        '
        Me.Guna2Button2.CheckedState.Parent = Me.Guna2Button2
        Me.Guna2Button2.CustomImages.Parent = Me.Guna2Button2
        Me.Guna2Button2.FillColor = System.Drawing.Color.Transparent
        Me.Guna2Button2.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2Button2.ForeColor = System.Drawing.Color.White
        Me.Guna2Button2.HoverState.Parent = Me.Guna2Button2
        Me.Guna2Button2.Image = Global.RBI.My.Resources.Resources.bx_chart
        Me.Guna2Button2.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.Guna2Button2.ImageSize = New System.Drawing.Size(25, 25)
        Me.Guna2Button2.Location = New System.Drawing.Point(-3, 244)
        Me.Guna2Button2.Name = "Guna2Button2"
        Me.Guna2Button2.ShadowDecoration.Parent = Me.Guna2Button2
        Me.Guna2Button2.Size = New System.Drawing.Size(200, 45)
        Me.Guna2Button2.TabIndex = 0
        Me.Guna2Button2.Text = "CoF-2"
        Me.Guna2Button2.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.Guna2Button2.TextOffset = New System.Drawing.Point(5, 0)
        '
        'btn_cof_1
        '
        Me.btn_cof_1.CheckedState.Parent = Me.btn_cof_1
        Me.btn_cof_1.CustomImages.Parent = Me.btn_cof_1
        Me.btn_cof_1.FillColor = System.Drawing.Color.Transparent
        Me.btn_cof_1.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_cof_1.ForeColor = System.Drawing.Color.White
        Me.btn_cof_1.HoverState.Parent = Me.btn_cof_1
        Me.btn_cof_1.Image = Global.RBI.My.Resources.Resources.Vector_COF_white
        Me.btn_cof_1.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btn_cof_1.Location = New System.Drawing.Point(0, 193)
        Me.btn_cof_1.Name = "btn_cof_1"
        Me.btn_cof_1.ShadowDecoration.Parent = Me.btn_cof_1
        Me.btn_cof_1.Size = New System.Drawing.Size(200, 45)
        Me.btn_cof_1.TabIndex = 0
        Me.btn_cof_1.Text = "CoF-1"
        Me.btn_cof_1.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btn_cof_1.TextOffset = New System.Drawing.Point(5, 0)
        '
        'Guna2Button1
        '
        Me.Guna2Button1.CheckedState.Parent = Me.Guna2Button1
        Me.Guna2Button1.CustomImages.Parent = Me.Guna2Button1
        Me.Guna2Button1.FillColor = System.Drawing.Color.Transparent
        Me.Guna2Button1.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2Button1.ForeColor = System.Drawing.Color.White
        Me.Guna2Button1.HoverState.Parent = Me.Guna2Button1
        Me.Guna2Button1.Image = Global.RBI.My.Resources.Resources.bx_chart
        Me.Guna2Button1.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.Guna2Button1.ImageSize = New System.Drawing.Size(25, 25)
        Me.Guna2Button1.Location = New System.Drawing.Point(0, 193)
        Me.Guna2Button1.Name = "Guna2Button1"
        Me.Guna2Button1.ShadowDecoration.Parent = Me.Guna2Button1
        Me.Guna2Button1.Size = New System.Drawing.Size(200, 45)
        Me.Guna2Button1.TabIndex = 0
        Me.Guna2Button1.Text = "Cracking"
        Me.Guna2Button1.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.Guna2Button1.TextOffset = New System.Drawing.Point(5, 0)
        '
        'btn_cracking
        '
        Me.btn_cracking.CheckedState.Parent = Me.btn_cracking
        Me.btn_cracking.CustomImages.Parent = Me.btn_cracking
        Me.btn_cracking.FillColor = System.Drawing.Color.Transparent
        Me.btn_cracking.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_cracking.ForeColor = System.Drawing.Color.White
        Me.btn_cracking.HoverState.Parent = Me.btn_cracking
        Me.btn_cracking.Image = Global.RBI.My.Resources.Resources.bx_chart
        Me.btn_cracking.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btn_cracking.ImageSize = New System.Drawing.Size(25, 25)
        Me.btn_cracking.Location = New System.Drawing.Point(-3, 142)
        Me.btn_cracking.Name = "btn_cracking"
        Me.btn_cracking.ShadowDecoration.Parent = Me.btn_cracking
        Me.btn_cracking.Size = New System.Drawing.Size(200, 45)
        Me.btn_cracking.TabIndex = 0
        Me.btn_cracking.Text = "Cracking"
        Me.btn_cracking.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btn_cracking.TextOffset = New System.Drawing.Point(5, 0)
        '
        'Dashbord
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1180, 680)
        Me.Controls.Add(Me.PanelUtama)
        Me.Controls.Add(Me.Panel1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "Dashbord"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Form1"
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents PanelUtama As Panel
    Friend WithEvents btn_cracking As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents Panel4 As Panel
    Friend WithEvents Label68 As Label
    Friend WithEvents Label97 As Label
    Friend WithEvents Label67 As Label
    Friend WithEvents Guna2Elipse1 As Guna.UI2.WinForms.Guna2Elipse
    Friend WithEvents btn_thinning As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btn_log_out As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btn_cof_1 As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents Guna2Button1 As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btn_cof_3 As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btn_cof_2 As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents Guna2Button2 As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btn_cof_4 As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btn_risk As Guna.UI2.WinForms.Guna2Button
End Class
