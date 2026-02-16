Public Class Dashbord
    Private thinning As Thinning
    Private cracking As Cracking
    Private cof1 As CoF1
    Private cof2 As CoF2
    Private cof3 As CoF3
    Private cof4 As CoF4
    Private risk As Risk



    Private Sub btn_log_out_Click(sender As Object, e As EventArgs) Handles btn_log_out.Click
        login.Show()
        Me.Close()
    End Sub

    Private Sub btn_log_out_MouseHover(sender As Object, e As EventArgs) Handles btn_log_out.MouseHover
        btn_log_out.Image = My.Resources.logout_green
        btn_log_out.ForeColor = Color.GreenYellow
    End Sub

    Private Sub btn_log_out_MouseLeave(sender As Object, e As EventArgs) Handles btn_log_out.MouseLeave
        btn_log_out.Image = My.Resources.logout
        btn_log_out.ForeColor = Color.White
    End Sub

    Private Sub Dashbord_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        PanelUtama.Controls.Clear()

        If thinning Is Nothing OrElse thinning.IsDisposed Then
            thinning = New Thinning()
            thinning.TopLevel = False
            thinning.FormBorderStyle = FormBorderStyle.None
            thinning.Dock = DockStyle.Fill
        End If

        PanelUtama.Controls.Add(thinning)

        thinning.Show()
        btn_thinning.ForeColor = Color.GreenYellow
        btn_thinning.Image = My.Resources.bx_atom_green

        btn_cracking.ForeColor = Color.White
        btn_cracking.Image = My.Resources.bx_chart

        btn_cof_1.ForeColor = Color.White
        btn_cof_1.Image = My.Resources.Vector_COF_white

        btn_cof_2.ForeColor = Color.White
        btn_cof_2.Image = My.Resources.Vector_COF_white

        btn_cof_3.ForeColor = Color.White
        btn_cof_3.Image = My.Resources.Vector_COF_white

        btn_cof_4.ForeColor = Color.White
        btn_cof_4.Image = My.Resources.Vector_COF_white


        btn_risk.ForeColor = Color.Wheat
        btn_risk.Image = My.Resources.Risk_Vector_White
    End Sub


    Private Sub btn_thinning_Click(sender As Object, e As EventArgs) Handles btn_thinning.Click
        PanelUtama.Controls.Clear()

        If thinning Is Nothing OrElse thinning.IsDisposed Then
            thinning = New Thinning()
            thinning.TopLevel = False
            thinning.FormBorderStyle = FormBorderStyle.None
            thinning.Dock = DockStyle.Fill
        End If

        PanelUtama.Controls.Add(thinning)
        thinning.Show()
        btn_thinning.ForeColor = Color.GreenYellow
        btn_thinning.Image = My.Resources.bx_atom_green

        btn_cracking.ForeColor = Color.White
        btn_cracking.Image = My.Resources.bx_chart

        btn_cof_1.ForeColor = Color.White
        btn_cof_1.Image = My.Resources.Vector_COF_white

        btn_cof_2.ForeColor = Color.White
        btn_cof_2.Image = My.Resources.Vector_COF_white

        btn_cof_3.ForeColor = Color.White
        btn_cof_3.Image = My.Resources.Vector_COF_white

        btn_cof_4.ForeColor = Color.White
        btn_cof_4.Image = My.Resources.Vector_COF_white


        btn_risk.ForeColor = Color.Wheat
        btn_risk.Image = My.Resources.Risk_Vector_White
    End Sub

    Private Sub btn_cracking_Click(sender As Object, e As EventArgs) Handles btn_cracking.Click
        PanelUtama.Controls.Clear()

        If cracking Is Nothing OrElse cracking.IsDisposed Then
            cracking = New Cracking()
            cracking.TopLevel = False
            cracking.FormBorderStyle = FormBorderStyle.None
            cracking.Dock = DockStyle.Fill
        End If

        PanelUtama.Controls.Add(cracking)
        cracking.Show()

        btn_cracking.ForeColor = Color.GreenYellow
        btn_cracking.Image = My.Resources.bx_chart_green

        btn_thinning.ForeColor = Color.White
        btn_thinning.Image = My.Resources.bx_atom

        btn_cof_1.ForeColor = Color.White
        btn_cof_1.Image = My.Resources.Vector_COF_white

        btn_cof_2.ForeColor = Color.White
        btn_cof_2.Image = My.Resources.Vector_COF_white

        btn_cof_3.ForeColor = Color.White
        btn_cof_3.Image = My.Resources.Vector_COF_white

        btn_cof_4.ForeColor = Color.White
        btn_cof_4.Image = My.Resources.Vector_COF_white


        btn_risk.ForeColor = Color.Wheat
        btn_risk.Image = My.Resources.Risk_Vector_White
    End Sub

    Private Sub btn_cof_Click(sender As Object, e As EventArgs) Handles btn_cof_1.Click
        PanelUtama.Controls.Clear()

        If cof1 Is Nothing OrElse cof1.IsDisposed Then
            cof1 = New CoF1()
            cof1.TopLevel = False
            cof1.FormBorderStyle = FormBorderStyle.None
            cof1.Dock = DockStyle.Fill

        End If


        PanelUtama.Controls.Add(cof1)
        cof1.Show()


        btn_cof_1.ForeColor = Color.GreenYellow
        btn_cof_1.Image = My.Resources.Vector_COF_green

        btn_thinning.ForeColor = Color.White
        btn_thinning.Image = My.Resources.bx_atom

        btn_cracking.ForeColor = Color.White
        btn_cracking.Image = My.Resources.bx_chart

        btn_cof_2.ForeColor = Color.White
        btn_cof_2.Image = My.Resources.Vector_COF_white

        btn_cof_3.ForeColor = Color.White
        btn_cof_3.Image = My.Resources.Vector_COF_white

        btn_cof_4.ForeColor = Color.White
        btn_cof_4.Image = My.Resources.Vector_COF_white


        btn_risk.ForeColor = Color.Wheat
        btn_risk.Image = My.Resources.Risk_Vector_White
    End Sub

    Private Sub btn_cof_2_Click(sender As Object, e As EventArgs) Handles btn_cof_2.Click
        PanelUtama.Controls.Clear()

        If cof2 Is Nothing OrElse cof2.IsDisposed Then
            cof2 = New CoF2()
            cof2.TopLevel = False
            cof2.FormBorderStyle = FormBorderStyle.None
            cof2.Dock = DockStyle.Fill
        End If

        PanelUtama.Controls.Add(cof2)
        cof2.Show()

        cof2.BeginInvoke(New Action(Sub()
                                        cof2.mass_inventory_piping.Focus()
                                    End Sub))


        btn_cof_2.ForeColor = Color.GreenYellow
        btn_cof_2.Image = My.Resources.Vector_COF_green

        btn_thinning.ForeColor = Color.White
        btn_thinning.Image = My.Resources.bx_atom

        btn_cracking.ForeColor = Color.White
        btn_cracking.Image = My.Resources.bx_chart

        btn_cof_1.ForeColor = Color.White
        btn_cof_1.Image = My.Resources.Vector_COF_white

        btn_cof_3.ForeColor = Color.White
        btn_cof_3.Image = My.Resources.Vector_COF_white

        btn_cof_4.ForeColor = Color.White
        btn_cof_4.Image = My.Resources.Vector_COF_white


        btn_risk.ForeColor = Color.Wheat
        btn_risk.Image = My.Resources.Risk_Vector_White
    End Sub

    Private Sub btn_cof_3_Click(sender As Object, e As EventArgs) Handles btn_cof_3.Click
        PanelUtama.Controls.Clear()

        If cof3 Is Nothing OrElse cof3.IsDisposed Then
            cof3 = New CoF3()
            cof3.TopLevel = False
            cof3.FormBorderStyle = FormBorderStyle.None
            cof3.Dock = DockStyle.Fill
        End If

        step13_ComponentDamage_AutoIgnitionNotLikely(cof3)

        PanelUtama.Controls.Add(cof3)
        cof3.Show()

        cof3.BeginInvoke(New Action(Sub()
                                        cof3.factmit.Focus()
                                    End Sub))

        btn_cof_3.ForeColor = Color.GreenYellow
        btn_cof_3.Image = My.Resources.Vector_COF_green

        btn_thinning.ForeColor = Color.White
        btn_thinning.Image = My.Resources.bx_atom

        btn_cracking.ForeColor = Color.White
        btn_cracking.Image = My.Resources.bx_chart

        btn_cof_1.ForeColor = Color.White
        btn_cof_1.Image = My.Resources.Vector_COF_white

        btn_cof_2.ForeColor = Color.White
        btn_cof_2.Image = My.Resources.Vector_COF_white

        btn_cof_4.ForeColor = Color.White
        btn_cof_4.Image = My.Resources.Vector_COF_white


        btn_risk.ForeColor = Color.Wheat
        btn_risk.Image = My.Resources.Risk_Vector_White

    End Sub

    Private Sub btn_cof_4_Click(sender As Object, e As EventArgs) Handles btn_cof_4.Click
        PanelUtama.Controls.Clear()

        If cof4 Is Nothing OrElse cof4.IsDisposed Then
            cof4 = New CoF4()
            cof4.TopLevel = False
            cof4.FormBorderStyle = FormBorderStyle.None
            cof4.Dock = DockStyle.Fill
        End If

        step17_BlendedIC(cof4)


        PanelUtama.Controls.Add(cof4)
        cof4.Show()


        btn_cof_4.ForeColor = Color.GreenYellow
        btn_cof_4.Image = My.Resources.Vector_COF_green

        btn_thinning.ForeColor = Color.White
        btn_thinning.Image = My.Resources.bx_atom

        btn_cracking.ForeColor = Color.White
        btn_cracking.Image = My.Resources.bx_chart

        btn_cof_1.ForeColor = Color.White
        btn_cof_1.Image = My.Resources.Vector_COF_white

        btn_cof_2.ForeColor = Color.White
        btn_cof_2.Image = My.Resources.Vector_COF_white

        btn_cof_3.ForeColor = Color.White
        btn_cof_3.Image = My.Resources.Vector_COF_white

        btn_risk.ForeColor = Color.Wheat
        btn_risk.Image = My.Resources.Risk_Vector_White
    End Sub

    Private Sub btn_risk_Click(sender As Object, e As EventArgs) Handles btn_risk.Click
        PanelUtama.Controls.Clear()

        If risk Is Nothing OrElse risk.IsDisposed Then
            risk = New Risk()
            risk.TopLevel = False
            risk.FormBorderStyle = FormBorderStyle.None
            risk.Dock = DockStyle.Fill
        End If

        PanelUtama.Controls.Add(risk)
        risk.Show()

        step1_Risk(risk)
        step2_Risk_category(risk)
        step3_Risk_Level(risk)


        btn_risk.ForeColor = Color.GreenYellow
        btn_risk.Image = My.Resources.Risk_Vector_Green

        btn_thinning.ForeColor = Color.White
        btn_thinning.Image = My.Resources.bx_atom

        btn_cracking.ForeColor = Color.White
        btn_cracking.Image = My.Resources.bx_chart

        btn_cof_1.ForeColor = Color.White
        btn_cof_1.Image = My.Resources.Vector_COF_white

        btn_cof_2.ForeColor = Color.White
        btn_cof_2.Image = My.Resources.Vector_COF_white

        btn_cof_3.ForeColor = Color.White
        btn_cof_3.Image = My.Resources.Vector_COF_white

        btn_cof_4.ForeColor = Color.White
        btn_cof_4.Image = My.Resources.Vector_COF_white
    End Sub


End Class

